@echo off
echo ========================================
echo  COMPLETE INSTALLER BUILD SCRIPT
echo ========================================
echo.

echo [1/4] Cleaning solution...
rmdir /s /q "bin\x64\Release" 2>nul
rmdir /s /q "obj" 2>nul

echo [2/4] Building solution in Release x64...
msbuild "RockOrePropertiesDatabase.csproj" /t:Rebuild /p:Configuration=Release /p:Platform=x64 /v:minimal /nologo
if errorlevel 1 (
    echo ERROR: Build failed!
    pause
    exit /b 1
)

echo [3/4] Copying database files to Release folder...
copy /Y "RockData.db" "bin\x64\Release\RockData.db"
copy /Y "RockData_Template.db" "bin\x64\Release\RockData_Template.db"
if errorlevel 1 (
    echo ERROR: Database copy failed!
    pause
    exit /b 1
)

echo [4/4] Building installer with Inno Setup...
"C:\Program Files\Inno Setup 7\ISCC.exe" "RockOrePropertiesDatabase_Setup.iss"
if errorlevel 1 (
    echo ERROR: Installer build failed!
    pause
    exit /b 1
)

echo.
echo ========================================
echo  BUILD COMPLETE!
echo ========================================
echo.
echo Installer location: Installer\RockOrePropertiesDatabase_Setup_v2.0.4.exe
echo.
pause
