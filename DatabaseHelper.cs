using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Linq;

namespace RockOrePropertiesDatabase
{
    public class DatabaseHelper
    {
        private string connectionString;
        private string dbPath;

        public ExplosiveCatalogSyncSummary LastExplosiveCatalogSyncSummary { get; private set; } = new ExplosiveCatalogSyncSummary();

        public DatabaseHelper()
        {
            string appDataPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "RockOrePropertiesDatabase");
            Directory.CreateDirectory(appDataPath);
            dbPath = Path.Combine(appDataPath, "RockData.db");

            // Copy database from installation directory if user database doesn't exist
            if (!File.Exists(dbPath))
            {
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;

                // Try RockData.db first, then fall back to RockData_Template.db
                string rockDataPath = Path.Combine(baseDir, "RockData.db");
                string templateDbPath = Path.Combine(baseDir, "RockData_Template.db");

                bool databaseCopied = false;

                if (File.Exists(rockDataPath))
                {
                    try
                    {
                        File.Copy(rockDataPath, dbPath, false);
                        databaseCopied = true;
                        System.Diagnostics.Debug.WriteLine($"DatabaseHelper: Copied RockData.db from {rockDataPath} to {dbPath}");
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"DatabaseHelper: Error copying RockData.db: {ex.Message}");
                    }
                }

                if (!databaseCopied && File.Exists(templateDbPath))
                {
                    try
                    {
                        File.Copy(templateDbPath, dbPath, false);
                        databaseCopied = true;
                        System.Diagnostics.Debug.WriteLine($"DatabaseHelper: Copied RockData_Template.db from {templateDbPath} to {dbPath}");
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"DatabaseHelper: Error copying RockData_Template.db: {ex.Message}");
                    }
                }

                if (!databaseCopied)
                {
                    // Log the paths we checked for debugging
                    System.Diagnostics.Debug.WriteLine($"DatabaseHelper: WARNING - No database file found!");
                    System.Diagnostics.Debug.WriteLine($"DatabaseHelper: Checked for RockData.db at: {rockDataPath}");
                    System.Diagnostics.Debug.WriteLine($"DatabaseHelper: Checked for RockData_Template.db at: {templateDbPath}");
                    System.Diagnostics.Debug.WriteLine($"DatabaseHelper: BaseDir = {baseDir}");

                    // Show message to user
                    System.Windows.Forms.MessageBox.Show(
                        $"Warning: Database files not found in installation directory.\n\n" +
                        $"Expected location: {baseDir}\n\n" +
                        $"Looking for:\n" +
                        $"  - RockData.db\n" +
                        $"  - RockData_Template.db\n\n" +
                        $"A new empty database will be created at:\n{dbPath}",
                        "Database Not Found",
                        System.Windows.Forms.MessageBoxButtons.OK,
                        System.Windows.Forms.MessageBoxIcon.Warning);
                }
            }
            else
            {
                System.Diagnostics.Debug.WriteLine($"DatabaseHelper: Using existing database at {dbPath}");
            }

            connectionString = $"Data Source={dbPath};Version=3;";
            InitializeDatabase();
            EnsureExplosiveCatalogTable();
            SyncExplosiveCatalogFromExplosivesDatabaseAnalyzer();

            // DIAGNOSTIC: Verify database has records
            VerifyDatabaseContents();
        }

        private void VerifyDatabaseContents()
        {
            try
            {
                using (SQLiteConnection conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    string countQuery = "SELECT COUNT(*) FROM RockData";
                    using (SQLiteCommand cmd = new SQLiteCommand(countQuery, conn))
                    {
                        int recordCount = Convert.ToInt32(cmd.ExecuteScalar());
                        System.Diagnostics.Debug.WriteLine($"DatabaseHelper: Database verification - Found {recordCount} records in RockData table");

                        if (recordCount == 0)
                        {
                            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                            string rockDataPath = Path.Combine(baseDir, "RockData.db");
                            string templateDbPath = Path.Combine(baseDir, "RockData_Template.db");

                            System.Diagnostics.Debug.WriteLine($"DatabaseHelper: WARNING - Database is EMPTY!");
                            System.Diagnostics.Debug.WriteLine($"DatabaseHelper: Database location: {dbPath}");

                            // Check if source files exist in install directory
                            bool sourceExists = File.Exists(rockDataPath);
                            bool templateExists = File.Exists(templateDbPath);

                            System.Diagnostics.Debug.WriteLine($"DatabaseHelper: RockData.db exists in install dir: {sourceExists}");
                            System.Diagnostics.Debug.WriteLine($"DatabaseHelper: RockData_Template.db exists in install dir: {templateExists}");

                            // Show detailed error to user
                            string message = $"DATABASE IS EMPTY - No Rock/Ore Records Found!\n\n" +
                                           $"Current database location:\n{dbPath}\n\n" +
                                           $"Installation directory:\n{baseDir}\n\n" +
                                           $"Source files status:\n" +
                                           $"  • RockData.db: {(sourceExists ? "EXISTS" : "NOT FOUND")}\n" +
                                           $"  • RockData_Template.db: {(templateExists ? "EXISTS" : "NOT FOUND")}\n\n";

                            if (sourceExists || templateExists)
                            {
                                message += "Database files exist in installation but appear to be empty.\n" +
                                          "Please contact support with this information.";
                            }
                            else
                            {
                                message += "⚠️ DATABASE FILES NOT FOUND IN INSTALLATION FOLDER!\n\n" +
                                          "This means the installer did not include the database files.\n" +
                                          "The application cannot load saved rock/ore records.";
                            }

                            System.Windows.Forms.MessageBox.Show(
                                message,
                                "Database Empty - Critical Issue",
                                System.Windows.Forms.MessageBoxButtons.OK,
                                System.Windows.Forms.MessageBoxIcon.Error);
                        }
                        else
                        {
                            System.Diagnostics.Debug.WriteLine($"DatabaseHelper: ✓ Database verified OK with {recordCount} records");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"DatabaseHelper: Error verifying database: {ex.Message}");
            }
        }

        private void InitializeDatabase()
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string createTableQuery = @"
                    CREATE TABLE IF NOT EXISTS RockData (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        RockName TEXT,
                        Alias TEXT,
                        RockType TEXT,
                        RelativeStrength TEXT,
                        InfoSource TEXT,
                        Country TEXT,
                        GeologyDensity REAL,
                        RMR REAL,
                        RQD REAL,
                        SpecificDensity REAL,
                        JRC REAL,
                        WeightStrength REAL,
                        BulkStrength REAL,
                        Distance REAL,
                        ExplosiveName TEXT,
                        ExplosiveWeight REAL,
                        Diameter REAL,
                        Length REAL,
                        LDRatio REAL,
                        TotalQ REAL,
                        TotalMass REAL,
                        DetonationVelocity REAL,
                        DetonationPressure REAL,
                        GasPressure REAL,
                        ExplosiveImpedance REAL,
                        KIntercept REAL,
                        MSlope REAL,
                        DynamicYoungsModulus REAL,
                        DynamicBulkModulus REAL,
                        DynamicShearModulus REAL,
                        DynamicPoissonsRatio REAL,
                        DynamicPWaveVelocity REAL,
                        DynamicSWaveVelocity REAL,
                        PredictedPPV REAL,
                        FractureIndex REAL,
                        StaticTensile REAL,
                        StaticCompressive REAL,
                        DynamicTensile REAL,
                        DynamicCompressive REAL,
                        InSituTensile REAL,
                        InSituCompressive REAL,
                        DateCreated DATETIME,
                        DateModified DATETIME
                    )";

                using (SQLiteCommand cmd = new SQLiteCommand(createTableQuery, conn))
                {
                    cmd.ExecuteNonQuery();
                }

                // Migrate existing databases to add new columns if they don't exist
                MigrateDatabase(conn);
            }
        }

        private void MigrateDatabase(SQLiteConnection conn)
        {
            try
            {
                // Check if DynamicPWaveVelocity column exists
                string checkColumnQuery = "PRAGMA table_info(RockData)";
                bool hasDynamicPWaveVelocity = false;
                bool hasDynamicSWaveVelocity = false;
                bool hasPredictedPPV = false;
                bool hasWeightStrength = false;
                bool hasBulkStrength = false;
                bool hasDistance = false;
                bool hasExplosiveName = false;
                bool hasExplosiveWeight = false;
                bool hasDiameter = false;
                bool hasLength = false;
                bool hasLDRatio = false;
                bool hasTotalQ = false;
                bool hasTotalMass = false;
                bool hasDetonationVelocity = false;
                bool hasDetonationPressure = false;
                bool hasGasPressure = false;
                bool hasExplosiveImpedance = false;
                bool hasKIntercept = false;
                bool hasMSlope = false;
                bool hasRelativeStrength = false;
                bool hasCountry = false;

                using (SQLiteCommand cmd = new SQLiteCommand(checkColumnQuery, conn))
                using (SQLiteDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string columnName = reader.GetString(1); // Column name is in index 1
                        if (columnName == "DynamicPWaveVelocity")
                            hasDynamicPWaveVelocity = true;
                        if (columnName == "DynamicSWaveVelocity")
                            hasDynamicSWaveVelocity = true;
                        if (columnName == "PredictedPPV")
                            hasPredictedPPV = true;
                        if (columnName == "WeightStrength")
                            hasWeightStrength = true;
                        if (columnName == "BulkStrength")
                            hasBulkStrength = true;
                        if (columnName == "Distance")
                            hasDistance = true;
                        if (columnName == "ExplosiveName")
                            hasExplosiveName = true;
                        if (columnName == "ExplosiveWeight")
                            hasExplosiveWeight = true;
                        if (columnName == "Diameter")
                            hasDiameter = true;
                        if (columnName == "Length")
                            hasLength = true;
                        if (columnName == "LDRatio")
                            hasLDRatio = true;
                        if (columnName == "TotalQ")
                            hasTotalQ = true;
                        if (columnName == "TotalMass")
                            hasTotalMass = true;
                        if (columnName == "DetonationVelocity")
                            hasDetonationVelocity = true;
                        if (columnName == "DetonationPressure")
                            hasDetonationPressure = true;
                        if (columnName == "GasPressure")
                            hasGasPressure = true;
                        if (columnName == "ExplosiveImpedance")
                            hasExplosiveImpedance = true;
                        if (columnName == "KIntercept")
                            hasKIntercept = true;
                        if (columnName == "MSlope")
                            hasMSlope = true;
                        if (columnName == "RelativeStrength")
                            hasRelativeStrength = true;
                        if (columnName == "Country")
                            hasCountry = true;
                    }
                }

                // Add missing columns
                if (!hasDynamicPWaveVelocity)
                {
                    using (SQLiteCommand cmd = new SQLiteCommand("ALTER TABLE RockData ADD COLUMN DynamicPWaveVelocity REAL", conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }

                if (!hasDynamicSWaveVelocity)
                {
                    using (SQLiteCommand cmd = new SQLiteCommand("ALTER TABLE RockData ADD COLUMN DynamicSWaveVelocity REAL", conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }

                if (!hasPredictedPPV)
                {
                    using (SQLiteCommand cmd = new SQLiteCommand("ALTER TABLE RockData ADD COLUMN PredictedPPV REAL", conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }

                if (!hasWeightStrength)
                {
                    using (SQLiteCommand cmd = new SQLiteCommand("ALTER TABLE RockData ADD COLUMN WeightStrength REAL", conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }

                if (!hasBulkStrength)
                {
                    using (SQLiteCommand cmd = new SQLiteCommand("ALTER TABLE RockData ADD COLUMN BulkStrength REAL", conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }

                if (!hasDistance)
                    using (SQLiteCommand cmd = new SQLiteCommand("ALTER TABLE RockData ADD COLUMN Distance REAL", conn)) cmd.ExecuteNonQuery();
                if (!hasExplosiveName)
                    using (SQLiteCommand cmd = new SQLiteCommand("ALTER TABLE RockData ADD COLUMN ExplosiveName TEXT", conn)) cmd.ExecuteNonQuery();
                if (!hasExplosiveWeight)
                    using (SQLiteCommand cmd = new SQLiteCommand("ALTER TABLE RockData ADD COLUMN ExplosiveWeight REAL", conn)) cmd.ExecuteNonQuery();
                if (!hasDiameter)
                    using (SQLiteCommand cmd = new SQLiteCommand("ALTER TABLE RockData ADD COLUMN Diameter REAL", conn)) cmd.ExecuteNonQuery();
                if (!hasLength)
                    using (SQLiteCommand cmd = new SQLiteCommand("ALTER TABLE RockData ADD COLUMN Length REAL", conn)) cmd.ExecuteNonQuery();
                if (!hasLDRatio)
                    using (SQLiteCommand cmd = new SQLiteCommand("ALTER TABLE RockData ADD COLUMN LDRatio REAL", conn)) cmd.ExecuteNonQuery();
                if (!hasTotalQ)
                    using (SQLiteCommand cmd = new SQLiteCommand("ALTER TABLE RockData ADD COLUMN TotalQ REAL", conn)) cmd.ExecuteNonQuery();
                if (!hasTotalMass)
                    using (SQLiteCommand cmd = new SQLiteCommand("ALTER TABLE RockData ADD COLUMN TotalMass REAL", conn)) cmd.ExecuteNonQuery();
                if (!hasDetonationVelocity)
                    using (SQLiteCommand cmd = new SQLiteCommand("ALTER TABLE RockData ADD COLUMN DetonationVelocity REAL", conn)) cmd.ExecuteNonQuery();
                if (!hasDetonationPressure)
                    using (SQLiteCommand cmd = new SQLiteCommand("ALTER TABLE RockData ADD COLUMN DetonationPressure REAL", conn)) cmd.ExecuteNonQuery();
                if (!hasGasPressure)
                    using (SQLiteCommand cmd = new SQLiteCommand("ALTER TABLE RockData ADD COLUMN GasPressure REAL", conn)) cmd.ExecuteNonQuery();
                if (!hasExplosiveImpedance)
                    using (SQLiteCommand cmd = new SQLiteCommand("ALTER TABLE RockData ADD COLUMN ExplosiveImpedance REAL", conn)) cmd.ExecuteNonQuery();
                if (!hasKIntercept)
                    using (SQLiteCommand cmd = new SQLiteCommand("ALTER TABLE RockData ADD COLUMN KIntercept REAL", conn)) cmd.ExecuteNonQuery();
                if (!hasMSlope)
                    using (SQLiteCommand cmd = new SQLiteCommand("ALTER TABLE RockData ADD COLUMN MSlope REAL", conn)) cmd.ExecuteNonQuery();
                if (!hasRelativeStrength)
                    using (SQLiteCommand cmd = new SQLiteCommand("ALTER TABLE RockData ADD COLUMN RelativeStrength TEXT", conn)) cmd.ExecuteNonQuery();
                if (!hasCountry)
                    using (SQLiteCommand cmd = new SQLiteCommand("ALTER TABLE RockData ADD COLUMN Country TEXT", conn)) cmd.ExecuteNonQuery();
            }
            catch (Exception)
            {
                // If migration fails, it's likely because columns already exist or database is new
                // Safe to ignore
            }
        }

        private void EnsureExplosiveCatalogTable()
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string createTableQuery = @"
                    CREATE TABLE IF NOT EXISTS ExplosiveCatalog (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        TradeName TEXT NOT NULL COLLATE NOCASE UNIQUE,
                        Manufacturer TEXT,
                        ExplosiveType TEXT,
                        ProductForm TEXT,
                        DensityOfExplosive REAL,
                        DetonationVelocity REAL,
                        WeightStrength REAL,
                        Source TEXT,
                        DateImported DATETIME
                    )";

                using (SQLiteCommand cmd = new SQLiteCommand(createTableQuery, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<ExplosiveCatalogItem> GetExplosiveCatalogItems()
        {
            var items = new List<ExplosiveCatalogItem>();
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                const string query = @"
                    SELECT Id, TradeName, Manufacturer, ExplosiveType, ProductForm,
                           DensityOfExplosive, DetonationVelocity, WeightStrength,
                           Source, DateImported
                    FROM ExplosiveCatalog
                    ORDER BY ProductForm, TradeName";

                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                using (SQLiteDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(new ExplosiveCatalogItem
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            TradeName = reader["TradeName"]?.ToString(),
                            Manufacturer = reader["Manufacturer"] == DBNull.Value ? null : reader["Manufacturer"].ToString(),
                            ExplosiveType = reader["ExplosiveType"] == DBNull.Value ? null : reader["ExplosiveType"].ToString(),
                            ProductForm = reader["ProductForm"] == DBNull.Value ? null : reader["ProductForm"].ToString(),
                            DensityOfExplosive = reader["DensityOfExplosive"] == DBNull.Value ? (double?)null : Convert.ToDouble(reader["DensityOfExplosive"]),
                            DetonationVelocity = reader["DetonationVelocity"] == DBNull.Value ? (double?)null : Convert.ToDouble(reader["DetonationVelocity"]),
                            WeightStrength = reader["WeightStrength"] == DBNull.Value ? (double?)null : Convert.ToDouble(reader["WeightStrength"]),
                            Source = reader["Source"] == DBNull.Value ? null : reader["Source"].ToString(),
                            DateImported = reader["DateImported"] == DBNull.Value ? DateTime.Now : Convert.ToDateTime(reader["DateImported"])
                        });
                    }
                }
            }

            return items;
        }

        public int SyncExplosiveCatalogFromExplosivesDatabaseAnalyzer()
        {
            var summary = new ExplosiveCatalogSyncSummary();

            try
            {
                string sourceDbPath = ResolveExplosivesAnalyzerDatabasePath();
                summary.SourceDatabasePath = sourceDbPath;
                summary.SourceDatabaseFound = !string.IsNullOrWhiteSpace(sourceDbPath) && File.Exists(sourceDbPath);

                if (!summary.SourceDatabaseFound)
                {
                    LastExplosiveCatalogSyncSummary = summary;
                    return 0;
                }

                using (var sourceConn = new SQLiteConnection($"Data Source={sourceDbPath};Version=3;"))
                using (var targetConn = new SQLiteConnection(connectionString))
                {
                    sourceConn.Open();
                    targetConn.Open();

                    const string sourceQuery = @"
                        SELECT TradeName, Manufacturer, ExplosiveType, DensityOfExplosive,
                               CriticalDetonationVelocity, IdealDetonationVelocity,
                               WeightStrength, BulkProduct
                        FROM ExplosiveProducts
                        WHERE TradeName IS NOT NULL";

                    using (var tx = targetConn.BeginTransaction())
                    using (var sourceCmd = new SQLiteCommand(sourceQuery, sourceConn))
                    using (var sourceReader = sourceCmd.ExecuteReader())
                    using (var removeExcludedCmd = new SQLiteCommand("DELETE FROM ExplosiveCatalog WHERE TradeName = @TradeName", targetConn, tx))
                    using (var upsertCmd = new SQLiteCommand(@"
                        INSERT INTO ExplosiveCatalog
                            (TradeName, Manufacturer, ExplosiveType, ProductForm,
                             DensityOfExplosive, DetonationVelocity, WeightStrength,
                             Source, DateImported)
                        VALUES
                            (@TradeName, @Manufacturer, @ExplosiveType, @ProductForm,
                             @DensityOfExplosive, @DetonationVelocity, @WeightStrength,
                             @Source, @DateImported)
                        ON CONFLICT(TradeName) DO UPDATE SET
                            Manufacturer = excluded.Manufacturer,
                            ExplosiveType = excluded.ExplosiveType,
                            ProductForm = excluded.ProductForm,
                            DensityOfExplosive = excluded.DensityOfExplosive,
                            DetonationVelocity = excluded.DetonationVelocity,
                            WeightStrength = excluded.WeightStrength,
                            Source = excluded.Source,
                            DateImported = excluded.DateImported;", targetConn, tx))
                    {
                        int upserted = 0;

                        while (sourceReader.Read())
                        {
                            summary.TotalProductsRead++;

                            string tradeName = NormalizeText(sourceReader["TradeName"]?.ToString());
                            string manufacturer = NormalizeText(sourceReader["Manufacturer"]?.ToString());
                            string explosiveType = NormalizeText(sourceReader["ExplosiveType"]?.ToString());

                            if (string.IsNullOrWhiteSpace(tradeName))
                                continue;

                            if (IsMilitaryExplosive(tradeName, explosiveType))
                            {
                                summary.ExcludedMilitaryCount++;
                                removeExcludedCmd.Parameters.Clear();
                                removeExcludedCmd.Parameters.AddWithValue("@TradeName", tradeName.ToUpperInvariant());
                                removeExcludedCmd.ExecuteNonQuery();
                                continue;
                            }

                            if (IsExcludedInitiatingType(tradeName, explosiveType))
                            {
                                summary.ExcludedInitiatingCount++;
                                removeExcludedCmd.Parameters.Clear();
                                removeExcludedCmd.Parameters.AddWithValue("@TradeName", tradeName.ToUpperInvariant());
                                removeExcludedCmd.ExecuteNonQuery();
                                continue;
                            }

                            bool bulkProduct = sourceReader["BulkProduct"] != DBNull.Value && Convert.ToInt32(sourceReader["BulkProduct"]) == 1;
                            string productForm = bulkProduct ? "BULK" : "PACKAGED";

                            double? criticalVelocity = sourceReader["CriticalDetonationVelocity"] == DBNull.Value ? (double?)null : Convert.ToDouble(sourceReader["CriticalDetonationVelocity"]);
                            double? idealVelocity = sourceReader["IdealDetonationVelocity"] == DBNull.Value ? (double?)null : Convert.ToDouble(sourceReader["IdealDetonationVelocity"]);
                            double? detonationVelocity = idealVelocity ?? criticalVelocity;

                            upsertCmd.Parameters.Clear();
                            upsertCmd.Parameters.AddWithValue("@TradeName", tradeName.ToUpperInvariant());
                            upsertCmd.Parameters.AddWithValue("@Manufacturer", (object)manufacturer ?? DBNull.Value);
                            upsertCmd.Parameters.AddWithValue("@ExplosiveType", (object)explosiveType ?? DBNull.Value);
                            upsertCmd.Parameters.AddWithValue("@ProductForm", productForm);
                            upsertCmd.Parameters.AddWithValue("@DensityOfExplosive", sourceReader["DensityOfExplosive"] == DBNull.Value ? (object)DBNull.Value : Convert.ToDouble(sourceReader["DensityOfExplosive"]));
                            upsertCmd.Parameters.AddWithValue("@DetonationVelocity", detonationVelocity.HasValue ? (object)detonationVelocity.Value : DBNull.Value);
                            upsertCmd.Parameters.AddWithValue("@WeightStrength", sourceReader["WeightStrength"] == DBNull.Value ? (object)DBNull.Value : Convert.ToDouble(sourceReader["WeightStrength"]));
                            upsertCmd.Parameters.AddWithValue("@Source", "GLOBAL EXPLOSIVES CATALOG");
                            upsertCmd.Parameters.AddWithValue("@DateImported", DateTime.Now);

                            if (upsertCmd.ExecuteNonQuery() > 0)
                                upserted++;
                        }

                        tx.Commit();
                        summary.ImportedOrUpdatedCount = upserted;
                        LastExplosiveCatalogSyncSummary = summary;
                        return upserted;
                    }
                }
            }
            catch (Exception ex)
            {
                summary.ErrorMessage = ex.Message;
                LastExplosiveCatalogSyncSummary = summary;
                System.Diagnostics.Debug.WriteLine($"DatabaseHelper: Explosive catalog sync failed: {ex.Message}");
                return 0;
            }
        }

        private static string ResolveExplosivesAnalyzerDatabasePath()
        {
            string root = @"C:\Users\chris\source\repos\chrispreston1225\ExplosivesDatabaseAnalyzer";
            string[] candidates =
            {
                Path.Combine(root, "ExplosivesDatabase.db"),
                Path.Combine(root, "bin", "Debug", "net8.0-windows", "ExplosivesDatabase.db"),
                Path.Combine(root, "bin", "Debug", "ExplosivesDatabase.db"),
                Path.Combine(root, "bin", "Release", "net8.0-windows", "ExplosivesDatabase.db"),
                Path.Combine(root, "bin", "Release", "ExplosivesDatabase.db")
            };

            return candidates.FirstOrDefault(File.Exists);
        }

        private static string NormalizeText(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            return value.Trim();
        }

        private static bool IsExcludedInitiatingType(string tradeName, string explosiveType)
        {
            string combined = ((tradeName ?? string.Empty) + " " + (explosiveType ?? string.Empty)).ToUpperInvariant();

            return combined.Contains("DETONATOR") ||
                   combined.Contains("PRIMER") ||
                   combined.Contains("BOOSTER") ||
                   combined.Contains("INITIATION") ||
                   combined.Contains("SHOCK TUBE") ||
                   combined.Contains("NONEL") ||
                   System.Text.RegularExpressions.Regex.IsMatch(combined, @"\bRELAYS?\b") ||
                   System.Text.RegularExpressions.Regex.IsMatch(combined, @"\bCORDS?\b");
        }

        private static bool IsMilitaryExplosive(string tradeName, string explosiveType)
        {
            string combined = ((tradeName ?? string.Empty) + " " + (explosiveType ?? string.Empty)).ToUpperInvariant();
            string[] militaryTerms =
            {
                "MILITARY", "RDX", "HMX", "C4", "C-4", "SEM TEX", "SEMTEX",
                "TNT", "PETN", "COMPOSITION B", "TRITONAL", "TORPEX", "PBX"
            };

            return militaryTerms.Any(combined.Contains);
        }

        public int AddRockData(RockData data)
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string query = @"
                    INSERT INTO RockData (
                        RockName, Alias, RockType, RelativeStrength, InfoSource, Country,
                        GeologyDensity, RMR, RQD, SpecificDensity, JRC, WeightStrength, BulkStrength,
                        Distance, ExplosiveName, ExplosiveWeight, Diameter, Length, LDRatio,
                        TotalQ, TotalMass, DetonationVelocity, DetonationPressure, GasPressure,
                        ExplosiveImpedance, KIntercept, MSlope,
                        DynamicYoungsModulus, DynamicBulkModulus, DynamicShearModulus,
                        DynamicPoissonsRatio, DynamicPWaveVelocity, DynamicSWaveVelocity, PredictedPPV,
                        FractureIndex,
                        StaticTensile, StaticCompressive, DynamicTensile,
                        DynamicCompressive, InSituTensile, InSituCompressive,
                        DateCreated, DateModified
                    ) VALUES (
                        @RockName, @Alias, @RockType, @RelativeStrength, @InfoSource, @Country,
                        @GeologyDensity, @RMR, @RQD, @SpecificDensity, @JRC, @WeightStrength, @BulkStrength,
                        @Distance, @ExplosiveName, @ExplosiveWeight, @Diameter, @Length, @LDRatio,
                        @TotalQ, @TotalMass, @DetonationVelocity, @DetonationPressure, @GasPressure,
                        @ExplosiveImpedance, @KIntercept, @MSlope,
                        @DynamicYoungsModulus, @DynamicBulkModulus, @DynamicShearModulus,
                        @DynamicPoissonsRatio, @DynamicPWaveVelocity, @DynamicSWaveVelocity, @PredictedPPV,
                        @FractureIndex,
                        @StaticTensile, @StaticCompressive, @DynamicTensile,
                        @DynamicCompressive, @InSituTensile, @InSituCompressive,
                        @DateCreated, @DateModified
                    )";

                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    AddParameters(cmd, data);
                    cmd.ExecuteNonQuery();

                    // Get the last inserted ID
                    cmd.CommandText = "SELECT last_insert_rowid()";
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public bool UpdateRockData(RockData data)
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string query = @"
                    UPDATE RockData SET
                        RockName = @RockName, Alias = @Alias, RockType = @RockType, RelativeStrength = @RelativeStrength, InfoSource = @InfoSource, Country = @Country,
                        GeologyDensity = @GeologyDensity, RMR = @RMR, RQD = @RQD, 
                        SpecificDensity = @SpecificDensity, JRC = @JRC, WeightStrength = @WeightStrength, BulkStrength = @BulkStrength,
                        Distance = @Distance, ExplosiveName = @ExplosiveName, ExplosiveWeight = @ExplosiveWeight,
                        Diameter = @Diameter, Length = @Length, LDRatio = @LDRatio,
                        TotalQ = @TotalQ, TotalMass = @TotalMass,
                        DetonationVelocity = @DetonationVelocity, DetonationPressure = @DetonationPressure,
                        GasPressure = @GasPressure, ExplosiveImpedance = @ExplosiveImpedance,
                        KIntercept = @KIntercept, MSlope = @MSlope,
                        DynamicYoungsModulus = @DynamicYoungsModulus, DynamicBulkModulus = @DynamicBulkModulus,
                        DynamicShearModulus = @DynamicShearModulus, DynamicPoissonsRatio = @DynamicPoissonsRatio,
                        DynamicPWaveVelocity = @DynamicPWaveVelocity, DynamicSWaveVelocity = @DynamicSWaveVelocity,
                        PredictedPPV = @PredictedPPV, FractureIndex = @FractureIndex,
                        StaticTensile = @StaticTensile, StaticCompressive = @StaticCompressive,
                        DynamicTensile = @DynamicTensile, DynamicCompressive = @DynamicCompressive,
                        InSituTensile = @InSituTensile, InSituCompressive = @InSituCompressive,
                        DateModified = @DateModified
                    WHERE Id = @Id";

                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", data.Id);
                    AddParameters(cmd, data);
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
        }

        public bool DeleteRockData(int id)
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE FROM RockData WHERE Id = @Id";

                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
        }

        public List<RockData> GetAllRockData()
        {
            List<RockData> list = new List<RockData>();

            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM RockData ORDER BY DateModified DESC";

                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                using (SQLiteDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(ReadRockData(reader));
                    }
                }
            }

            return list;
        }

        public RockData GetRockDataById(int id)
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM RockData WHERE Id = @Id";

                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    using (SQLiteDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return ReadRockData(reader);
                        }
                    }
                }
            }

            return null;
        }

        /// <summary>
        /// Checks if a record with the same Rock Name already exists in the database.
        /// Optionally checks other key fields to determine if it's truly a duplicate.
        /// </summary>
        /// <param name="rockName">Rock/Ore name to check</param>
        /// <param name="alias">Optional alias to check</param>
        /// <returns>True if a duplicate exists, false otherwise</returns>
        public bool CheckDuplicateExists(string rockName, string alias = null)
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string query = @"
                    SELECT COUNT(*) 
                    FROM RockData 
                    WHERE LOWER(TRIM(RockName)) = LOWER(TRIM(@RockName))";

                // If alias is provided, also check for alias match
                if (!string.IsNullOrWhiteSpace(alias))
                {
                    query += " OR LOWER(TRIM(Alias)) = LOWER(TRIM(@Alias))";
                }

                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@RockName", rockName ?? "");
                    if (!string.IsNullOrWhiteSpace(alias))
                    {
                        cmd.Parameters.AddWithValue("@Alias", alias);
                    }

                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                    return count > 0;
                }
            }
        }

        /// <summary>
        /// Gets existing records that match the given Rock Name or Alias.
        /// </summary>
        /// <param name="rockName">Rock/Ore name to search</param>
        /// <param name="alias">Optional alias to search</param>
        /// <returns>List of matching records</returns>
        public List<RockData> FindDuplicates(string rockName, string alias = null)
        {
            List<RockData> duplicates = new List<RockData>();

            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string query = @"
                    SELECT * 
                    FROM RockData 
                    WHERE LOWER(TRIM(RockName)) = LOWER(TRIM(@RockName))";

                if (!string.IsNullOrWhiteSpace(alias))
                {
                    query += " OR LOWER(TRIM(Alias)) = LOWER(TRIM(@Alias))";
                }

                query += " ORDER BY DateModified DESC";

                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@RockName", rockName ?? "");
                    if (!string.IsNullOrWhiteSpace(alias))
                    {
                        cmd.Parameters.AddWithValue("@Alias", alias);
                    }

                    using (SQLiteDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            duplicates.Add(ReadRockData(reader));
                        }
                    }
                }
            }

            return duplicates;
        }

        private void AddParameters(SQLiteCommand cmd, RockData data)
        {
            string sanitizedRockName = RockNameSanitizer.SanitizeRockOrMineralText(data.RockName);
            string sanitizedRockType = RockNameSanitizer.SanitizeRockOrMineralText(data.RockType);

            cmd.Parameters.AddWithValue("@RockName", sanitizedRockName ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Alias", data.Alias ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@RockType", sanitizedRockType ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@RelativeStrength", data.RelativeStrength ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@InfoSource", data.InfoSource ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Country", data.Country ?? (object)DBNull.Value);

            cmd.Parameters.AddWithValue("@GeologyDensity", data.GeologyDensity ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@RMR", data.RMR ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@RQD", data.RQD ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@SpecificDensity", data.SpecificDensity ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@JRC", data.JRC ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@WeightStrength", data.WeightStrength ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@BulkStrength", data.BulkStrength ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Distance", data.Distance ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@ExplosiveName", data.ExplosiveName ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@ExplosiveWeight", data.ExplosiveWeight ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Diameter", data.Diameter ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Length", data.Length ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@LDRatio", data.LDRatio ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@TotalQ", data.TotalQ ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@TotalMass", data.TotalMass ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@DetonationVelocity", data.DetonationVelocity ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@DetonationPressure", data.DetonationPressure ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@GasPressure", data.GasPressure ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@ExplosiveImpedance", data.ExplosiveImpedance ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@KIntercept", data.KIntercept ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@MSlope", data.MSlope ?? (object)DBNull.Value);

            cmd.Parameters.AddWithValue("@DynamicYoungsModulus", data.DynamicYoungsModulus ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@DynamicBulkModulus", data.DynamicBulkModulus ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@DynamicShearModulus", data.DynamicShearModulus ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@DynamicPoissonsRatio", data.DynamicPoissonsRatio ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@DynamicPWaveVelocity", data.DynamicPWaveVelocity ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@DynamicSWaveVelocity", data.DynamicSWaveVelocity ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@PredictedPPV", data.PredictedPPV ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@FractureIndex", data.FractureIndex ?? (object)DBNull.Value);

            cmd.Parameters.AddWithValue("@StaticTensile", data.StaticTensile ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@StaticCompressive", data.StaticCompressive ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@DynamicTensile", data.DynamicTensile ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@DynamicCompressive", data.DynamicCompressive ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@InSituTensile", data.InSituTensile ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@InSituCompressive", data.InSituCompressive ?? (object)DBNull.Value);

            cmd.Parameters.AddWithValue("@DateCreated", data.DateCreated);
            cmd.Parameters.AddWithValue("@DateModified", data.DateModified);
        }

        private RockData ReadRockData(SQLiteDataReader reader)
        {
            return new RockData
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                RockName = reader.IsDBNull(reader.GetOrdinal("RockName")) ? null : RockNameSanitizer.SanitizeRockOrMineralText(reader.GetString(reader.GetOrdinal("RockName"))),
                Alias = reader.IsDBNull(reader.GetOrdinal("Alias")) ? null : reader.GetString(reader.GetOrdinal("Alias")),
                RockType = reader.IsDBNull(reader.GetOrdinal("RockType")) ? null : RockNameSanitizer.SanitizeRockOrMineralText(reader.GetString(reader.GetOrdinal("RockType"))),
                RelativeStrength = reader.IsDBNull(reader.GetOrdinal("RelativeStrength")) ? null : reader.GetString(reader.GetOrdinal("RelativeStrength")),
                InfoSource = reader.IsDBNull(reader.GetOrdinal("InfoSource")) ? null : reader.GetString(reader.GetOrdinal("InfoSource")),
                Country = reader.IsDBNull(reader.GetOrdinal("Country")) ? null : reader.GetString(reader.GetOrdinal("Country")), 

                GeologyDensity = reader.IsDBNull(reader.GetOrdinal("GeologyDensity")) ? (double?)null : reader.GetDouble(reader.GetOrdinal("GeologyDensity")),
                RMR = reader.IsDBNull(reader.GetOrdinal("RMR")) ? (double?)null : reader.GetDouble(reader.GetOrdinal("RMR")),
                RQD = reader.IsDBNull(reader.GetOrdinal("RQD")) ? (double?)null : reader.GetDouble(reader.GetOrdinal("RQD")),
                SpecificDensity = reader.IsDBNull(reader.GetOrdinal("SpecificDensity")) ? (double?)null : reader.GetDouble(reader.GetOrdinal("SpecificDensity")),
                JRC = reader.IsDBNull(reader.GetOrdinal("JRC")) ? (double?)null : reader.GetDouble(reader.GetOrdinal("JRC")),
                WeightStrength = reader.IsDBNull(reader.GetOrdinal("WeightStrength")) ? (double?)null : reader.GetDouble(reader.GetOrdinal("WeightStrength")),
                BulkStrength = reader.IsDBNull(reader.GetOrdinal("BulkStrength")) ? (double?)null : reader.GetDouble(reader.GetOrdinal("BulkStrength")),
                Distance = reader.IsDBNull(reader.GetOrdinal("Distance")) ? (double?)null : reader.GetDouble(reader.GetOrdinal("Distance")),
                ExplosiveName = reader.IsDBNull(reader.GetOrdinal("ExplosiveName")) ? null : reader.GetString(reader.GetOrdinal("ExplosiveName")),
                ExplosiveWeight = reader.IsDBNull(reader.GetOrdinal("ExplosiveWeight")) ? (double?)null : reader.GetDouble(reader.GetOrdinal("ExplosiveWeight")),
                Diameter = reader.IsDBNull(reader.GetOrdinal("Diameter")) ? (double?)null : reader.GetDouble(reader.GetOrdinal("Diameter")),
                Length = reader.IsDBNull(reader.GetOrdinal("Length")) ? (double?)null : reader.GetDouble(reader.GetOrdinal("Length")),
                LDRatio = reader.IsDBNull(reader.GetOrdinal("LDRatio")) ? (double?)null : reader.GetDouble(reader.GetOrdinal("LDRatio")),
                TotalQ = reader.IsDBNull(reader.GetOrdinal("TotalQ")) ? (double?)null : reader.GetDouble(reader.GetOrdinal("TotalQ")),
                TotalMass = reader.IsDBNull(reader.GetOrdinal("TotalMass")) ? (double?)null : reader.GetDouble(reader.GetOrdinal("TotalMass")),
                DetonationVelocity = reader.IsDBNull(reader.GetOrdinal("DetonationVelocity")) ? (double?)null : reader.GetDouble(reader.GetOrdinal("DetonationVelocity")),
                DetonationPressure = reader.IsDBNull(reader.GetOrdinal("DetonationPressure")) ? (double?)null : reader.GetDouble(reader.GetOrdinal("DetonationPressure")),
                GasPressure = reader.IsDBNull(reader.GetOrdinal("GasPressure")) ? (double?)null : reader.GetDouble(reader.GetOrdinal("GasPressure")),
                ExplosiveImpedance = reader.IsDBNull(reader.GetOrdinal("ExplosiveImpedance")) ? (double?)null : reader.GetDouble(reader.GetOrdinal("ExplosiveImpedance")),
                KIntercept = reader.IsDBNull(reader.GetOrdinal("KIntercept")) ? (double?)null : reader.GetDouble(reader.GetOrdinal("KIntercept")), 
                MSlope = reader.IsDBNull(reader.GetOrdinal("MSlope")) ? (double?)null : reader.GetDouble(reader.GetOrdinal("MSlope")),

                DynamicYoungsModulus = reader.IsDBNull(reader.GetOrdinal("DynamicYoungsModulus")) ? (double?)null : reader.GetDouble(reader.GetOrdinal("DynamicYoungsModulus")),
                DynamicBulkModulus = reader.IsDBNull(reader.GetOrdinal("DynamicBulkModulus")) ? (double?)null : reader.GetDouble(reader.GetOrdinal("DynamicBulkModulus")),
                DynamicShearModulus = reader.IsDBNull(reader.GetOrdinal("DynamicShearModulus")) ? (double?)null : reader.GetDouble(reader.GetOrdinal("DynamicShearModulus")),
                DynamicPoissonsRatio = reader.IsDBNull(reader.GetOrdinal("DynamicPoissonsRatio")) ? (double?)null : reader.GetDouble(reader.GetOrdinal("DynamicPoissonsRatio")),
                DynamicPWaveVelocity = reader.IsDBNull(reader.GetOrdinal("DynamicPWaveVelocity")) ? (double?)null : reader.GetDouble(reader.GetOrdinal("DynamicPWaveVelocity")),
                DynamicSWaveVelocity = reader.IsDBNull(reader.GetOrdinal("DynamicSWaveVelocity")) ? (double?)null : reader.GetDouble(reader.GetOrdinal("DynamicSWaveVelocity")),
                PredictedPPV = reader.IsDBNull(reader.GetOrdinal("PredictedPPV")) ? (double?)null : reader.GetDouble(reader.GetOrdinal("PredictedPPV")),
                FractureIndex = reader.IsDBNull(reader.GetOrdinal("FractureIndex")) ? (double?)null : reader.GetDouble(reader.GetOrdinal("FractureIndex")),

                StaticTensile = reader.IsDBNull(reader.GetOrdinal("StaticTensile")) ? (double?)null : reader.GetDouble(reader.GetOrdinal("StaticTensile")),
                StaticCompressive = reader.IsDBNull(reader.GetOrdinal("StaticCompressive")) ? (double?)null : reader.GetDouble(reader.GetOrdinal("StaticCompressive")),
                DynamicTensile = reader.IsDBNull(reader.GetOrdinal("DynamicTensile")) ? (double?)null : reader.GetDouble(reader.GetOrdinal("DynamicTensile")),
                DynamicCompressive = reader.IsDBNull(reader.GetOrdinal("DynamicCompressive")) ? (double?)null : reader.GetDouble(reader.GetOrdinal("DynamicCompressive")),
                InSituTensile = reader.IsDBNull(reader.GetOrdinal("InSituTensile")) ? (double?)null : reader.GetDouble(reader.GetOrdinal("InSituTensile")),
                InSituCompressive = reader.IsDBNull(reader.GetOrdinal("InSituCompressive")) ? (double?)null : reader.GetDouble(reader.GetOrdinal("InSituCompressive")),

                DateCreated = reader.GetDateTime(reader.GetOrdinal("DateCreated")),
                DateModified = reader.GetDateTime(reader.GetOrdinal("DateModified"))
            };
        }
    }
}
