# PowerShell script to create a template SQLite database using sqlite3.exe
# This creates RockData.db with the proper schema

Write-Host "Creating template database..." -ForegroundColor Cyan

# Path for the template database
$templateDbPath = "RockData_Template.db"

# Remove existing template if it exists
if (Test-Path $templateDbPath) {
    Remove-Item $templateDbPath -Force
    Write-Host "Removed existing template database" -ForegroundColor Yellow
}

# Path to sqlite3.exe
$sqlite3Path = "bin\x64\Release\sqlite3.exe"

if (-not (Test-Path $sqlite3Path)) {
    Write-Host "ERROR: sqlite3.exe not found at $sqlite3Path" -ForegroundColor Red
    exit 1
}

# Create the SQL script
$sqlScript = @"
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
    DynamicPWaveVelocity REAL,
    DynamicSWaveVelocity REAL,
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
);
"@

# Save SQL script to temporary file
$tempSqlFile = "temp_create_db.sql"
$sqlScript | Out-File -FilePath $tempSqlFile -Encoding ASCII

# Execute sqlite3 to create the database
& $sqlite3Path $templateDbPath ".read $tempSqlFile"

# Clean up temp file
Remove-Item $tempSqlFile -Force

if (Test-Path $templateDbPath) {
    Write-Host "Template database created successfully: $templateDbPath" -ForegroundColor Green
    Write-Host "File size: $((Get-Item $templateDbPath).Length) bytes" -ForegroundColor Gray
} else {
    Write-Host "ERROR: Failed to create template database" -ForegroundColor Red
    exit 1
}

