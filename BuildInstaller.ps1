# Build and Create Installer Script for Rock Ore Properties Database
# PowerShell Version
# Generated: 2026-04-30

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Rock Ore Properties Database - Build and Install" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Step 1: Build Release version
Write-Host "[1/3] Building Release configuration..." -ForegroundColor Yellow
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

# Step 2: Create Installer directory if it doesn't exist
if (-not (Test-Path "Installer")) {
    New-Item -ItemType Directory -Path "Installer" | Out-Null
}

# Step 3: Compile Inno Setup script
Write-Host "[2/3] Compiling Inno Setup installer..." -ForegroundColor Yellow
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
Write-Host "[3/3] Installer created successfully!" -ForegroundColor Green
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

# Open the Installer folder
Start-Process explorer.exe -ArgumentList (Resolve-Path ".\Installer")

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Process completed successfully!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
Read-Host "Press Enter to exit"
