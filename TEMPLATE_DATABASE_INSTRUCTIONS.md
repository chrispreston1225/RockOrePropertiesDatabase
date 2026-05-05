# Instructions to Create Template Database

Since file locks prevent automated creation, follow these manual steps:

## Option 1: Using the Application
1. Close Visual Studio completely
2. Build the project: `msbuild RockOrePropertiesDatabase.csproj /p:Configuration=Release /p:Platform=x64 /t:Rebuild`
3. Run the application once: `.\bin\x64\Release\RockOrePropertiesDatabase.exe`
4. Close the application
5. Copy the created database:
   - Source: `%APPDATA%\RockOrePropertiesDatabase\RockData.db`
   - Destination: Project root as `RockData_Template.db`
6. Run `.\BuildInstaller.ps1`

## Option 2: Using SQLite Command Line
1. Download SQLite command line tools from https://sqlite.org/download.html
2. Extract sqlite3.exe to project root
3. Run: `sqlite3 RockData_Template.db < create_template.sql`
4. Run `.\BuildInstaller.ps1`

## What the Template Database Does
- Provides a pre-initialized database schema
- Application copies it to %APPDATA%\RockOrePropertiesDatabase\ on first run if no database exists
- If template doesn't exist, application creates database from scratch (same result)

## Current Status
- DatabaseHelper updated to copy template if available (falls back to creating new database)
- Installer configured to include RockData_Template.db (optional, won't fail if missing)
- Application will work with or without the template

