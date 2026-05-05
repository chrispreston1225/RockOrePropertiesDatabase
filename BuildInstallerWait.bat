@echo off
echo Waiting for file locks to release...
timeout /t 5 /nobreak >nul

echo Building solution...
powershell -File BuildInstaller.ps1

pause
