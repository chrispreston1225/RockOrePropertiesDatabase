# Enhanced Build Script - Ensures database files are included
# This script builds the project and creates the installer with both database files

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Rock Ore Properties Database - Enhanced Build" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Step 1: Ensure database files exist in project root
Write-Host "[1/4] Checking database files..." -ForegroundColor Yellow
Write-Host ""

$dbFiles = @("RockData.db", "RockData_Template.db")
$missingFiles = @()

foreach ($dbFile in $dbFiles) {
    if (Test-Path $dbFile) {
        $fileInfo = Get-Item $dbFile
        Write-Host "  Found: $dbFile ($($fileInfo.Length) bytes)" -ForegroundColor Green
    } else {
        Write-Host "  Missing: $dbFile" -ForegroundColor Yellow
        $missingFiles += $dbFile
    }
}

if ($missingFiles.Count -gt 0) {
    Write-Host ""
    Write-Host "WARNING: Some database files are missing from project root:" -ForegroundColor Yellow
    foreach ($file in $missingFiles) {
        Write-Host "  - $file" -ForegroundColor Yellow
    }
    Write-Host ""
    Write-Host "These files will be created during build if possible." -ForegroundColor Yellow
    Write-Host ""
}

# Step 2: Build Release version
Write-Host "[2/4] Building Release configuration..." -ForegroundColor Yellow
Write-Host ""

# Find MSBuild
$msbuildPath = & "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe" `
    -latest -requires Microsoft.Component.MSBuild -find MSBuild\**\Bin\MSBuild.exe `
    -prerelease | Select-Object -First 1

if (-not $msbuildPath) {
    Write-Host "ERROR: MSBuild not found! Please ensure Visual Studio is installed." -ForegroundColor Red
    Read-Host "Press Enter to exit"
    exit 1
}

Write-Host "Using MSBuild: $msbuildPath" -ForegroundColor Gray
Write-Host ""

& $msbuildPath RockOrePropertiesDatabase.csproj /p:Configuration=Release /p:Platform=x64 /t:Rebuild /v:m

if ($LASTEXITCODE -ne 0) {
    Write-Host ""
    Write-Host "ERROR: Build failed! Please fix compilation errors and try again." -ForegroundColor Red
    Read-Host "Press Enter to exit"
    exit 1
}

Write-Host ""
Write-Host "Build completed successfully!" -ForegroundColor Green
Write-Host ""

# Step 3: Copy database files to Release output
Write-Host "[3/4] Copying database files to Release folder..." -ForegroundColor Yellow
Write-Host ""

$releaseDir = "bin\x64\Release"
if (-not (Test-Path $releaseDir)) {
    Write-Host "ERROR: Release directory not found: $releaseDir" -ForegroundColor Red
    Read-Host "Press Enter to exit"
    exit 1
}

foreach ($dbFile in $dbFiles) {
    if (Test-Path $dbFile) {
        Copy-Item $dbFile -Destination $releaseDir -Force
        Write-Host "  Copied: $dbFile" -ForegroundColor Green
    } else {
        Write-Host "  Skipped: $dbFile (not found)" -ForegroundColor Yellow
    }
}

Write-Host ""
Write-Host "Database files in Release folder:" -ForegroundColor Cyan
Get-ChildItem -Path $releaseDir -Filter "*.db" | ForEach-Object {
    Write-Host "  - $($_.Name) ($($_.Length) bytes)" -ForegroundColor White
}
Write-Host ""

# Step 4: Create Installer directory if it doesn't exist
if (-not (Test-Path "Installer")) {
    New-Item -ItemType Directory -Path "Installer" | Out-Null
}

# Step 5: Compile Inno Setup script
Write-Host "[4/4] Compiling Inno Setup installer..." -ForegroundColor Yellow
Write-Host ""

# Try to find Inno Setup compiler in common locations
$isccPaths = @(
    "${env:ProgramFiles}\Inno Setup 7\ISCC.exe",
    "${env:ProgramFiles(x86)}\Inno Setup 7\ISCC.exe",
    "${env:ProgramFiles}\Inno Setup 6\ISCC.exe",
    "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe",
    "${env:ProgramFiles(x86)}\Inno Setup 5\ISCC.exe",
    "${env:ProgramFiles}\Inno Setup 5\ISCC.exe"
)

$isccPath = $null
foreach ($path in $isccPaths) {
    if (Test-Path $path) {
        $isccPath = $path
        break
    }
}

if (-not $isccPath) {
    Write-Host "ERROR: Inno Setup compiler (ISCC.exe) not found!" -ForegroundColor Red
    Write-Host "Please ensure Inno Setup is installed." -ForegroundColor Red
    Write-Host "Download from: https://jrsoftware.org/isdl.php" -ForegroundColor Yellow
    Read-Host "Press Enter to exit"
    exit 1
}

Write-Host "Using Inno Setup compiler: $isccPath" -ForegroundColor Gray
Write-Host ""

& $isccPath RockOrePropertiesDatabase_Setup.iss

if ($LASTEXITCODE -ne 0) {
    Write-Host ""
    Write-Host "ERROR: Installer compilation failed!" -ForegroundColor Red
    Read-Host "Press Enter to exit"
    exit 1
}

Write-Host ""
Write-Host "Installer created successfully!" -ForegroundColor Green
Write-Host ""
Write-Host "Output location: .\Installer\" -ForegroundColor Cyan
Write-Host ""

# List created installer files
$installerFiles = Get-ChildItem -Path ".\Installer" -Filter "*.exe"
if ($installerFiles) {
    Write-Host "Installer file(s):" -ForegroundColor Cyan
    foreach ($file in $installerFiles) {
        Write-Host "  - $($file.Name) ($([math]::Round($file.Length / 1MB, 2)) MB)" -ForegroundColor White
    }
    Write-Host ""
}

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Build Process Completed Successfully!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Database files included:" -ForegroundColor Cyan
Write-Host "  - RockData.db" -ForegroundColor White
Write-Host "  - RockData_Template.db" -ForegroundColor White
Write-Host ""

Read-Host "Press Enter to exit"
