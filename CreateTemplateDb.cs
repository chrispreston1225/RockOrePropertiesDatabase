using System;
using System.Data.SQLite;
using System.IO;

class CreateTemplateDb
{
    static void Main()
    {
        string templateDbPath = "RockData_Template.db";

        // Remove existing template if it exists
        if (File.Exists(templateDbPath))
        {
            File.Delete(templateDbPath);
            Console.WriteLine("Removed existing template database");
        }

        // Create connection string
        string connectionString = $"Data Source={templateDbPath};Version=3;";

        // Create database and table
        using (var conn = new SQLiteConnection(connectionString))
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
                    WeightStrength REAL,
                    BulkStrength REAL,
                    Distance REAL,
                    ExplosiveName TEXT,
                    ExplosiveWeight REAL,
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

            using (var cmd = new SQLiteCommand(createTableQuery, conn))
            {
                cmd.ExecuteNonQuery();
            }
        }

        Console.WriteLine($"Template database created successfully: {templateDbPath}");
        Console.WriteLine($"File size: {new FileInfo(templateDbPath).Length} bytes");
    }
}
