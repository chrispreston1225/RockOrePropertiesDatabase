# Build AEGIS Rock/Ore Properties Analyzer Installer
# This script builds the installer using Inno Setup

param(
    [switch]$BuildRelease = $true,
    [switch]$CompileInstaller = $true,
    [string]$InnoSetupPath = "C:\Program Files (x86)\Inno Setup 6\ISCC.exe"
)

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "AEGIS Rock/Ore Properties Analyzer" -ForegroundColor Cyan
Write-Host "Installer Build Script" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Step 1: Build Release Configuration
if ($BuildRelease) {
    Write-Host "[1/3] Building Release configuration..." -ForegroundColor Yellow

    $msbuildPath = "msbuild"
    $projectFile = "RockOrePropertiesDatabase.csproj"

    & $msbuildPath $projectFile /p:Configuration=Release /v:minimal /t:Rebuild

    if ($LASTEXITCODE -eq 0) {
        Write-Host "✓ Release build successful" -ForegroundColor Green
    } else {
        Write-Host "✗ Release build failed" -ForegroundColor Red
        exit 1
    }
    Write-Host ""
}

# Step 2: Verify required files
Write-Host "[2/3] Verifying required files..." -ForegroundColor Yellow

$requiredFiles = @(
    "bin\Release\RockOrePropertiesDatabase.exe",
    "bin\Release\RockOrePropertiesDatabase.exe.config",
    "bin\Release\System.Data.SQLite.dll",
    "bin\Release\Help\index.htm",
    "USER_GUIDE.md",
    "LICENSE.txt",
    "INSTALLER_README.txt",
    "Installer\RockOrePropertiesDatabase.iss"
)

$allFilesExist = $true
foreach ($file in $requiredFiles) {
    if (Test-Path $file) {
        Write-Host "  ✓ $file" -ForegroundColor Green
    } else {
        Write-Host "  ✗ $file (MISSING)" -ForegroundColor Red
        $allFilesExist = $false
    }
}

if (-not $allFilesExist) {
    Write-Host ""
    Write-Host "✗ Some required files are missing. Please fix the issues above." -ForegroundColor Red
    exit 1
}

Write-Host "✓ All required files present" -ForegroundColor Green
Write-Host ""

# Step 3: Compile Installer with Inno Setup
if ($CompileInstaller) {
    Write-Host "[3/3] Compiling installer with Inno Setup..." -ForegroundColor Yellow

    # Check if Inno Setup is installed
    if (-not (Test-Path $InnoSetupPath)) {
        Write-Host ""
        Write-Host "✗ Inno Setup not found at: $InnoSetupPath" -ForegroundColor Red
        Write-Host ""
        Write-Host "Please install Inno Setup 6 from:" -ForegroundColor Yellow
        Write-Host "https://jrsoftware.org/isdl.php" -ForegroundColor Cyan
        Write-Host ""
        Write-Host "Or specify the correct path using:" -ForegroundColor Yellow
        Write-Host "  .\BuildInstaller.ps1 -InnoSetupPath 'C:\Path\To\ISCC.exe'" -ForegroundColor Cyan
        exit 1
    }

    $issFile = "Installer\RockOrePropertiesDatabase.iss"

    & $InnoSetupPath $issFile

    if ($LASTEXITCODE -eq 0) {
        Write-Host "✓ Installer compiled successfully" -ForegroundColor Green
    } else {
        Write-Host "✗ Installer compilation failed" -ForegroundColor Red
        exit 1
    }
    Write-Host ""
}

# Step 4: Show results
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Build Complete!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

$outputDir = "Output"
if (Test-Path $outputDir) {
    $installerFiles = Get-ChildItem $outputDir -Filter "*.exe"

    if ($installerFiles.Count -gt 0) {
        Write-Host "Installer created:" -ForegroundColor Green
        foreach ($file in $installerFiles) {
            $sizeInMB = [math]::Round($file.Length / 1MB, 2)
            Write-Host "  [INSTALLER] $($file.Name)" -ForegroundColor Cyan
            Write-Host "     Size: $sizeInMB MB" -ForegroundColor Gray
            Write-Host "     Path: $($file.FullName)" -ForegroundColor Gray
        }
    }
}

Write-Host ""
Write-Host "Next steps:" -ForegroundColor Yellow
Write-Host "  1. Test the installer on a clean machine" -ForegroundColor White
Write-Host "  2. Verify all features work correctly" -ForegroundColor White
Write-Host "  3. Check Help system opens properly" -ForegroundColor White
Write-Host "  4. Test database operations" -ForegroundColor White
Write-Host "  5. Test Excel export functionality" -ForegroundColor White
Write-Host ""
