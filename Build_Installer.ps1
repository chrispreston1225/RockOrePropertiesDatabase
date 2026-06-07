# PowerShell Build Script for Rock Ore Properties Database Installer
# This script builds the Release version and compiles the INNO Setup installer

Write-Host "========================================"  -ForegroundColor Cyan
Write-Host "Rock Ore Properties Database - Installer Build" -ForegroundColor Cyan
Write-Host "========================================"  -ForegroundColor Cyan
Write-Host ""

# Configuration
$InnoCompiler = "C:\Program Files\Inno Setup 7\ISCC.exe"
$InnoScript = "RockOrePropertiesDatabase_Setup.iss"
$SolutionFile = Get-ChildItem -Filter "*.sln" | Select-Object -First 1
$ProjectFile = "RockOrePropertiesDatabase.csproj"
$ReleasePath = "bin\x64\Release\RockOrePropertiesDatabase.exe"
$InstallerOutput = "Installer\RockOrePropertiesDatabase_Setup_v2.1.1.exe"

# Step 1: Check if INNO Setup 7 is installed
Write-Host "Step 1: Checking INNO Setup 7 installation..." -ForegroundColor Yellow
if (-not (Test-Path $InnoCompiler)) {
    Write-Host "ERROR: INNO Setup 7 compiler not found!" -ForegroundColor Red
    Write-Host "Expected location: $InnoCompiler" -ForegroundColor Red
    Write-Host ""
    Write-Host "Please install INNO Setup 7 from: https://jrsoftware.org/isdl.php" -ForegroundColor Yellow
    exit 1
}
Write-Host "✓ INNO Setup 7 found at: $InnoCompiler" -ForegroundColor Green
Write-Host ""

# Step 2: Check if Release build exists (optional - will build if missing)
Write-Host "Step 2: Checking Release build..." -ForegroundColor Yellow
if (Test-Path $ReleasePath) {
    Write-Host "✓ Release build found at: $ReleasePath" -ForegroundColor Green

    $rebuild = Read-Host "Do you want to rebuild the project? (y/N)"
    if ($rebuild -eq 'y' -or $rebuild -eq 'Y') {
        $shouldBuild = $true
    } else {
        $shouldBuild = $false
    }
} else {
    Write-Host "⚠ Release build not found. Will build now..." -ForegroundColor Yellow
    $shouldBuild = $true
}
Write-Host ""

# Step 3: Build the project if needed
if ($shouldBuild) {
    Write-Host "Step 3: Building project in Release mode (x64)..." -ForegroundColor Yellow

    # Try using MSBuild
    $msbuild = "C:\Program Files\Microsoft Visual Studio\2022\Professional\MSBuild\Current\Bin\MSBuild.exe"

    # Check for different Visual Studio versions
    if (-not (Test-Path $msbuild)) {
        $msbuild = "C:\Program Files (x86)\Microsoft Visual Studio\2019\Professional\MSBuild\Current\Bin\MSBuild.exe"
    }

    if (Test-Path $msbuild) {
        Write-Host "Using MSBuild: $msbuild" -ForegroundColor Cyan

        if ($SolutionFile) {
            & $msbuild $SolutionFile.FullName /p:Configuration=Release /p:Platform=x64 /v:minimal
        } else {
            & $msbuild $ProjectFile /p:Configuration=Release /p:Platform=x64 /v:minimal
        }

        if ($LASTEXITCODE -ne 0) {
            Write-Host ""
            Write-Host "ERROR: Build failed!" -ForegroundColor Red
            Write-Host "Please fix build errors and try again." -ForegroundColor Yellow
            exit 1
        }
        Write-Host "✓ Build completed successfully" -ForegroundColor Green
    } else {
        Write-Host "WARNING: MSBuild not found. Please build manually in Visual Studio." -ForegroundColor Yellow
        Write-Host "1. Open the solution in Visual Studio" -ForegroundColor Cyan
        Write-Host "2. Set Configuration to 'Release' and Platform to 'x64'" -ForegroundColor Cyan
        Write-Host "3. Build the solution (Ctrl+Shift+B)" -ForegroundColor Cyan
        Write-Host ""

        $continue = Read-Host "Have you built the project manually? (y/N)"
        if ($continue -ne 'y' -and $continue -ne 'Y') {
            Write-Host "Build cancelled." -ForegroundColor Yellow
            exit 1
        }
    }
    Write-Host ""
}

# Step 4: Verify Release build exists
Write-Host "Step 4: Verifying Release build..." -ForegroundColor Yellow
if (-not (Test-Path $ReleasePath)) {
    Write-Host "ERROR: Release build not found at: $ReleasePath" -ForegroundColor Red
    Write-Host "Please ensure the project builds successfully." -ForegroundColor Yellow
    exit 1
}
Write-Host "✓ Release build verified" -ForegroundColor Green
Write-Host ""

# Step 5: Compile the installer
Write-Host "Step 5: Compiling INNO Setup installer..." -ForegroundColor Yellow
Write-Host "Using script: $InnoScript" -ForegroundColor Cyan
Write-Host ""

& $InnoCompiler $InnoScript

if ($LASTEXITCODE -ne 0) {
    Write-Host ""
    Write-Host "========================================"  -ForegroundColor Red
    Write-Host "ERROR: Installer compilation failed!" -ForegroundColor Red
    Write-Host "========================================"  -ForegroundColor Red
    Write-Host ""
    Write-Host "Please check the error messages above." -ForegroundColor Yellow
    exit 1
}

# Step 6: Verify installer was created
Write-Host ""
Write-Host "Step 6: Verifying installer output..." -ForegroundColor Yellow
if (Test-Path $InstallerOutput) {
    $installerInfo = Get-Item $InstallerOutput
    Write-Host "✓ Installer created successfully!" -ForegroundColor Green
    Write-Host ""
    Write-Host "Installer Details:" -ForegroundColor Cyan
    Write-Host "  File: $($installerInfo.Name)" -ForegroundColor White
    Write-Host "  Size: $([math]::Round($installerInfo.Length / 1MB, 2)) MB" -ForegroundColor White
    Write-Host "  Path: $($installerInfo.FullName)" -ForegroundColor White
    Write-Host "  Created: $($installerInfo.LastWriteTime)" -ForegroundColor White
} else {
    Write-Host "WARNING: Installer file not found at expected location." -ForegroundColor Yellow
    Write-Host "Expected: $InstallerOutput" -ForegroundColor Yellow
}
Write-Host ""

# Step 7: Summary
Write-Host "========================================"  -ForegroundColor Green
Write-Host "SUCCESS! Build Complete" -ForegroundColor Green
Write-Host "========================================"  -ForegroundColor Green
Write-Host ""
Write-Host "The installer is ready for distribution." -ForegroundColor White
Write-Host ""

# Ask if user wants to open the output folder
$openFolder = Read-Host "Open Installer folder? (Y/n)"
if ($openFolder -ne 'n' -and $openFolder -ne 'N') {
    if (Test-Path "Installer") {
        explorer.exe "Installer"
    }
}

Write-Host ""
Write-Host "Installation Features:" -ForegroundColor Cyan
Write-Host "  ✓ Start Menu shortcuts (searchable in Windows)" -ForegroundColor White
Write-Host "  ✓ Desktop shortcut (optional)" -ForegroundColor White
Write-Host "  ✓ Taskbar pin ready" -ForegroundColor White
Write-Host "  ✓ Automatic upgrade detection" -ForegroundColor White
Write-Host "  ✓ Help documentation included" -ForegroundColor White
Write-Host ""
