@echo off
REM Post-build script to copy Help_Source folder to output directory

echo Copying Help_Source folder to output directory...

set SOURCE_DIR=%1Help_Source
set TARGET_DIR=%2Help_Source

if not exist "%SOURCE_DIR%" (
    echo ERROR: Source directory not found: %SOURCE_DIR%
    exit /b 1
)

if not exist "%TARGET_DIR%" (
    mkdir "%TARGET_DIR%"
)

xcopy "%SOURCE_DIR%\*.*" "%TARGET_DIR%\" /E /Y /I

if %ERRORLEVEL% EQU 0 (
    echo Help_Source folder copied successfully!
) else (
    echo ERROR: Failed to copy Help_Source folder
    exit /b 1
)

exit /b 0
