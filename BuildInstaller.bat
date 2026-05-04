@echo off
REM Build and Create Installer Script for Rock Ore Properties Database
REM Generated: 2026-04-30

echo ========================================
echo Rock Ore Properties Database - Build and Install
echo ========================================
echo.

REM Step 1: Build Release version
echo [1/3] Building Release configuration...
echo.
MSBuild.exe RockOrePropertiesDatabase.csproj /p:Configuration=Release /p:Platform=AnyCPU /t:Rebuild /v:m

if %ERRORLEVEL% NEQ 0 (
    echo.
    echo ERROR: Build failed! Please fix compilation errors and try again.
    pause
    exit /b 1
)

echo.
echo Build completed successfully!
echo.

REM Step 2: Create Installer directory if it doesn't exist
if not exist "Installer" mkdir Installer

REM Step 3: Compile Inno Setup script
echo [2/3] Compiling Inno Setup installer...
echo.

REM Try to find Inno Setup compiler in common locations
set ISCC_PATH=""

if exist "C:\Program Files (x86)\Inno Setup 6\ISCC.exe" (
    set ISCC_PATH="C:\Program Files (x86)\Inno Setup 6\ISCC.exe"
) else if exist "C:\Program Files\Inno Setup 6\ISCC.exe" (
    set ISCC_PATH="C:\Program Files\Inno Setup 6\ISCC.exe"
) else if exist "C:\Program Files (x86)\Inno Setup 5\ISCC.exe" (
    set ISCC_PATH="C:\Program Files (x86)\Inno Setup 5\ISCC.exe"
) else if exist "C:\Program Files\Inno Setup 5\ISCC.exe" (
    set ISCC_PATH="C:\Program Files\Inno Setup 5\ISCC.exe"
) else (
    echo ERROR: Inno Setup compiler (ISCC.exe) not found!
    echo Please ensure Inno Setup is installed.
    echo Download from: https://jrsoftware.org/isdl.php
    pause
    exit /b 1
)

echo Using Inno Setup compiler: %ISCC_PATH%
echo.

%ISCC_PATH% setup.iss

if %ERRORLEVEL% NEQ 0 (
    echo.
    echo ERROR: Installer compilation failed!
    pause
    exit /b 1
)

echo.
echo [3/3] Installer created successfully!
echo.
echo Output location: .\Installer\
echo.

REM Open the Installer folder
explorer.exe Installer

echo ========================================
echo Process completed successfully!
echo ========================================
pause
