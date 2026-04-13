using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.IO;

namespace RockOrePropertiesDatabase
{
    public class DatabaseHelper
    {
        private string connectionString;
        private string dbPath;

        public DatabaseHelper()
        {
            string appDataPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "RockOrePropertiesDatabase");
            Directory.CreateDirectory(appDataPath);
            dbPath = Path.Combine(appDataPath, "RockData.db");
            connectionString = $"Data Source={dbPath};Version=3;";
            InitializeDatabase();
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
                        InfoSource TEXT,
                        GeologyDensity REAL,
                        RMR REAL,
                        RQD REAL,
                        SpecificDensity REAL,
                        JRC REAL,
                        DynamicYoungsModulus REAL,
                        DynamicBulkModulus REAL,
                        DynamicShearModulus REAL,
                        DynamicPoissonsRatio REAL,
                        FractureIndex REAL,
                        InSituCrackVelocity REAL,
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
            }
        }

        public int AddRockData(RockData data)
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string query = @"
                    INSERT INTO RockData (
                        RockName, Alias, RockType, InfoSource,
                        GeologyDensity, RMR, RQD, SpecificDensity, JRC,
                        DynamicYoungsModulus, DynamicBulkModulus, DynamicShearModulus, 
                        DynamicPoissonsRatio, FractureIndex, InSituCrackVelocity,
                        StaticTensile, StaticCompressive, DynamicTensile, 
                        DynamicCompressive, InSituTensile, InSituCompressive,
                        DateCreated, DateModified
                    ) VALUES (
                        @RockName, @Alias, @RockType, @InfoSource,
                        @GeologyDensity, @RMR, @RQD, @SpecificDensity, @JRC,
                        @DynamicYoungsModulus, @DynamicBulkModulus, @DynamicShearModulus,
                        @DynamicPoissonsRatio, @FractureIndex, @InSituCrackVelocity,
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
                        RockName = @RockName, Alias = @Alias, RockType = @RockType, InfoSource = @InfoSource,
                        GeologyDensity = @GeologyDensity, RMR = @RMR, RQD = @RQD, 
                        SpecificDensity = @SpecificDensity, JRC = @JRC,
                        DynamicYoungsModulus = @DynamicYoungsModulus, DynamicBulkModulus = @DynamicBulkModulus,
                        DynamicShearModulus = @DynamicShearModulus, DynamicPoissonsRatio = @DynamicPoissonsRatio,
                        FractureIndex = @FractureIndex, InSituCrackVelocity = @InSituCrackVelocity,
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

        private void AddParameters(SQLiteCommand cmd, RockData data)
        {
            cmd.Parameters.AddWithValue("@RockName", data.RockName ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Alias", data.Alias ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@RockType", data.RockType ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@InfoSource", data.InfoSource ?? (object)DBNull.Value);

            cmd.Parameters.AddWithValue("@GeologyDensity", data.GeologyDensity ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@RMR", data.RMR ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@RQD", data.RQD ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@SpecificDensity", data.SpecificDensity ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@JRC", data.JRC ?? (object)DBNull.Value);

            cmd.Parameters.AddWithValue("@DynamicYoungsModulus", data.DynamicYoungsModulus ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@DynamicBulkModulus", data.DynamicBulkModulus ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@DynamicShearModulus", data.DynamicShearModulus ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@DynamicPoissonsRatio", data.DynamicPoissonsRatio ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@FractureIndex", data.FractureIndex ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@InSituCrackVelocity", data.InSituCrackVelocity ?? (object)DBNull.Value);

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
                RockName = reader.IsDBNull(reader.GetOrdinal("RockName")) ? null : reader.GetString(reader.GetOrdinal("RockName")),
                Alias = reader.IsDBNull(reader.GetOrdinal("Alias")) ? null : reader.GetString(reader.GetOrdinal("Alias")),
                RockType = reader.IsDBNull(reader.GetOrdinal("RockType")) ? null : reader.GetString(reader.GetOrdinal("RockType")),
                InfoSource = reader.IsDBNull(reader.GetOrdinal("InfoSource")) ? null : reader.GetString(reader.GetOrdinal("InfoSource")),

                GeologyDensity = reader.IsDBNull(reader.GetOrdinal("GeologyDensity")) ? (double?)null : reader.GetDouble(reader.GetOrdinal("GeologyDensity")),
                RMR = reader.IsDBNull(reader.GetOrdinal("RMR")) ? (double?)null : reader.GetDouble(reader.GetOrdinal("RMR")),
                RQD = reader.IsDBNull(reader.GetOrdinal("RQD")) ? (double?)null : reader.GetDouble(reader.GetOrdinal("RQD")),
                SpecificDensity = reader.IsDBNull(reader.GetOrdinal("SpecificDensity")) ? (double?)null : reader.GetDouble(reader.GetOrdinal("SpecificDensity")),
                JRC = reader.IsDBNull(reader.GetOrdinal("JRC")) ? (double?)null : reader.GetDouble(reader.GetOrdinal("JRC")),

                DynamicYoungsModulus = reader.IsDBNull(reader.GetOrdinal("DynamicYoungsModulus")) ? (double?)null : reader.GetDouble(reader.GetOrdinal("DynamicYoungsModulus")),
                DynamicBulkModulus = reader.IsDBNull(reader.GetOrdinal("DynamicBulkModulus")) ? (double?)null : reader.GetDouble(reader.GetOrdinal("DynamicBulkModulus")),
                DynamicShearModulus = reader.IsDBNull(reader.GetOrdinal("DynamicShearModulus")) ? (double?)null : reader.GetDouble(reader.GetOrdinal("DynamicShearModulus")),
                DynamicPoissonsRatio = reader.IsDBNull(reader.GetOrdinal("DynamicPoissonsRatio")) ? (double?)null : reader.GetDouble(reader.GetOrdinal("DynamicPoissonsRatio")),
                FractureIndex = reader.IsDBNull(reader.GetOrdinal("FractureIndex")) ? (double?)null : reader.GetDouble(reader.GetOrdinal("FractureIndex")),
                InSituCrackVelocity = reader.IsDBNull(reader.GetOrdinal("InSituCrackVelocity")) ? (double?)null : reader.GetDouble(reader.GetOrdinal("InSituCrackVelocity")),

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
