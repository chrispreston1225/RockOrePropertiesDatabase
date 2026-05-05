# Enhanced Build Script with Help Files
# Ensures DrExplain help files are included in the installer

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Rock Ore Properties Database - Build with Help Files" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Step 1: Check for Help files
Write-Host "[1/5] Checking Help files..." -ForegroundColor Yellow
Write-Host ""

$sourceHelpPath = "bin\Release\Help"
$targetHelpPath = "bin\x64\Release\Help"

if (Test-Path $sourceHelpPath) {
    $sourceHelpCount = (Get-ChildItem $sourceHelpPath -Recurse -File).Count
    Write-Host "  Source Help files found: $sourceHelpCount files" -ForegroundColor Green
} else {
    Write-Host "  WARNING: Source Help folder not found at $sourceHelpPath" -ForegroundColor Yellow
}

# Step 2: Ensure database files exist
Write-Host ""
Write-Host "[2/5] Checking database files..." -ForegroundColor Yellow
Write-Host ""

$dbFiles = @("RockData.db", "RockData_Template.db")
foreach ($dbFile in $dbFiles) {
    if (Test-Path $dbFile) {
        $fileInfo = Get-Item $dbFile
        Write-Host "  Found: $dbFile ($($fileInfo.Length) bytes)" -ForegroundColor Green
    } else {
        Write-Host "  Missing: $dbFile" -ForegroundColor Yellow
    }
}

# Step 3: Build Release version
Write-Host ""
Write-Host "[3/5] Building Release configuration..." -ForegroundColor Yellow
Write-Host ""

$msbuildPath = & "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe" `
    -latest -requires Microsoft.Component.MSBuild -find MSBuild\**\Bin\MSBuild.exe `
    -prerelease | Select-Object -First 1

if (-not $msbuildPath) {
    Write-Host "ERROR: MSBuild not found!" -ForegroundColor Red
    Read-Host "Press Enter to exit"
    exit 1
}

Write-Host "Using MSBuild: $msbuildPath" -ForegroundColor Gray
Write-Host ""

& $msbuildPath RockOrePropertiesDatabase.csproj /p:Configuration=Release /p:Platform=x64 /t:Rebuild /v:m

if ($LASTEXITCODE -ne 0) {
    Write-Host ""
    Write-Host "ERROR: Build failed!" -ForegroundColor Red
    Read-Host "Press Enter to exit"
    exit 1
}

Write-Host ""
Write-Host "Build completed successfully!" -ForegroundColor Green
Write-Host ""

# Step 4: Copy Help files and database files to Release folder
Write-Host "[4/5] Copying files to Release folder..." -ForegroundColor Yellow
Write-Host ""

# Copy Help files
if (Test-Path $sourceHelpPath) {
    if (-not (Test-Path $targetHelpPath)) {
        New-Item -ItemType Directory -Path $targetHelpPath -Force | Out-Null
    }

    Copy-Item "$sourceHelpPath\*" -Destination $targetHelpPath -Recurse -Force
    $copiedHelpCount = (Get-ChildItem $targetHelpPath -Recurse -File).Count
    Write-Host "  ✓ Copied $copiedHelpCount Help files" -ForegroundColor Green
} else {
    Write-Host "  ⚠ Skipped Help files (source not found)" -ForegroundColor Yellow
}

# Copy database files
$releaseDir = "bin\x64\Release"
foreach ($dbFile in $dbFiles) {
    if (Test-Path $dbFile) {
        Copy-Item $dbFile -Destination $releaseDir -Force
        Write-Host "  ✓ Copied $dbFile" -ForegroundColor Green
    }
}

Write-Host ""

# Step 5: Compile Inno Setup installer
Write-Host "[5/5] Compiling Inno Setup installer..." -ForegroundColor Yellow
Write-Host ""

$isccPaths = @(
    "${env:ProgramFiles}\Inno Setup 7\ISCC.exe",
    "${env:ProgramFiles(x86)}\Inno Setup 7\ISCC.exe",
    "${env:ProgramFiles}\Inno Setup 6\ISCC.exe",
    "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe"
)

$isccPath = $null
foreach ($path in $isccPaths) {
    if (Test-Path $path) {
        $isccPath = $path
        break
    }
}

if (-not $isccPath) {
    Write-Host "ERROR: Inno Setup compiler not found!" -ForegroundColor Red
    Read-Host "Press Enter to exit"
    exit 1
}

Write-Host "Using Inno Setup: $isccPath" -ForegroundColor Gray
Write-Host ""

& $isccPath RockOrePropertiesDatabase_Setup.iss

if ($LASTEXITCODE -ne 0) {
    Write-Host ""
    Write-Host "ERROR: Installer compilation failed!" -ForegroundColor Red
    Read-Host "Press Enter to exit"
    exit 1
}

Write-Host ""
Write-Host "========================================" -ForegroundColor Green
Write-Host "BUILD COMPLETE!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Green
Write-Host ""

# Display summary
$installerFile = Get-ChildItem "Installer\RockOrePropertiesDatabase_Setup_v1.0.0.exe" -ErrorAction SilentlyContinue
if ($installerFile) {
    Write-Host "Installer Created:" -ForegroundColor Cyan
    Write-Host "  Location: .\Installer\RockOrePropertiesDatabase_Setup_v1.0.0.exe" -ForegroundColor White
    Write-Host "  Size: $([math]::Round($installerFile.Length / 1MB, 2)) MB" -ForegroundColor White
    Write-Host ""

    Write-Host "Included Components:" -ForegroundColor Cyan
    Write-Host "  ✓ Application executable" -ForegroundColor White
    Write-Host "  ✓ SQLite dependencies (x64 & x86)" -ForegroundColor White
    Write-Host "  ✓ Database files (2 files)" -ForegroundColor White

    if (Test-Path $targetHelpPath) {
        $finalHelpCount = (Get-ChildItem $targetHelpPath -Recurse -File).Count
        Write-Host "  ✓ DrExplain Help files ($finalHelpCount files)" -ForegroundColor White
    }

    Write-Host ""
    Write-Host "Start Menu Items:" -ForegroundColor Cyan
    Write-Host "  • Rock Ore Properties Database (application)" -ForegroundColor White
    Write-Host "  • Help (opens help documentation)" -ForegroundColor White
    Write-Host "  • Uninstall" -ForegroundColor White
    Write-Host ""
}

Read-Host "Press Enter to exit"
