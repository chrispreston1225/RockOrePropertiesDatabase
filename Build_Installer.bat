@echo off
REM Build Script for Rock Ore Properties Database Installer
REM This script compiles the INNO Setup installer script

echo ========================================
echo Rock Ore Properties Database - Installer Build
echo ========================================
echo.

REM Set the path to INNO Setup 7 compiler
set INNO_COMPILER="C:\Program Files\Inno Setup 7\ISCC.exe"

REM Check if INNO Setup 7 is installed
if not exist %INNO_COMPILER% (
    echo ERROR: INNO Setup 7 compiler not found!
    echo Expected location: %INNO_COMPILER%
    echo.
    echo Please verify INNO Setup 7 is installed at the correct location.
    echo You may need to update the INNO_COMPILER path in this script.
    pause
    exit /b 1
)

echo Found INNO Setup 7 compiler at: %INNO_COMPILER%
echo.

REM Check if the Release build exists
if not exist "bin\x64\Release\RockOrePropertiesDatabase.exe" (
    echo WARNING: Release build not found!
    echo Expected: bin\x64\Release\RockOrePropertiesDatabase.exe
    echo.
    echo Please build your project in Release mode (x64) before running this script.
    echo.
    pause
    exit /b 1
)

echo Building installer from: RockOrePropertiesDatabase_Setup.iss
echo.

REM Compile the installer
%INNO_COMPILER% "RockOrePropertiesDatabase_Setup.iss"

if %ERRORLEVEL% EQU 0 (
    echo.
    echo ========================================
    echo SUCCESS! Installer built successfully.
    echo ========================================
    echo.
    echo The installer has been created in the "Installer" folder.
    echo.
) else (
    echo.
    echo ========================================
    echo ERROR! Installer build failed.
    echo ========================================
    echo.
    echo Please check the error messages above.
    echo.
)

pause
