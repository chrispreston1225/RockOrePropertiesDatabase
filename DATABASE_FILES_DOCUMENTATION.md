# Database Files in Build and Installer

## Overview

The Rock Ore Properties Database solution now includes **both** SQLite database files in all builds and installers:

1. **RockData.db** - Main database file
2. **RockData_Template.db** - Template database file

## File Locations

### Project Root
- `RockData.db` (12,288 bytes)
- `RockData_Template.db` (12,288 bytes)

### Build Output (bin\x64\Release)
Both database files are copied to the Release output directory during build.

### Installer
Both database files are included in the Inno Setup installer and deployed to:
- `C:\Program Files\Rock Ore Properties Database\RockData.db`
- `C:\Program Files\Rock Ore Properties Database\RockData_Template.db`

### User Data (Runtime)
The application copies one of the database files to:
- `%APPDATA%\RockOrePropertiesDatabase\RockData.db`

## How It Works

### Database Initialization Priority

When the application runs for the first time (no database in AppData):

1. **First Priority**: Checks for `RockData.db` in installation directory
   - If found, copies it to `%APPDATA%\RockOrePropertiesDatabase\`

2. **Second Priority**: Checks for `RockData_Template.db` in installation directory
   - If found, copies it to `%APPDATA%\RockOrePropertiesDatabase\`

3. **Fallback**: Creates a new empty database with schema from code

### Code Implementation (DatabaseHelper.cs)

```csharp
public DatabaseHelper()
{
    string appDataPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), 
        "RockOrePropertiesDatabase"
    );
    Directory.CreateDirectory(appDataPath);
    dbPath = Path.Combine(appDataPath, "RockData.db");

    // Copy database from installation directory if user database doesn't exist
    if (!File.Exists(dbPath))
    {
        string baseDir = AppDomain.CurrentDomain.BaseDirectory;

        // Try RockData.db first, then fall back to RockData_Template.db
        string rockDataPath = Path.Combine(baseDir, "RockData.db");
        string templateDbPath = Path.Combine(baseDir, "RockData_Template.db");

        if (File.Exists(rockDataPath))
        {
            File.Copy(rockDataPath, dbPath, false);
        }
        else if (File.Exists(templateDbPath))
        {
            File.Copy(templateDbPath, dbPath, false);
        }
    }

    connectionString = $"Data Source={dbPath};Version=3;";
    InitializeDatabase();
}
```

## Installer Configuration

### RockOrePropertiesDatabase_Setup.iss

```ini
[Files]
Source: "RockData.db"; DestDir: "{app}"; Flags: ignoreversion skipifsourcedoesntexist
Source: "RockData_Template.db"; DestDir: "{app}"; Flags: ignoreversion skipifsourcedoesntexist
```

### setup.iss

```ini
[Files]
; SQLite databases
Source: "RockData.db"; DestDir: "{app}"; Flags: ignoreversion skipifsourcedoesntexist
Source: "RockData_Template.db"; DestDir: "{app}"; Flags: ignoreversion skipifsourcedoesntexist
```

The `skipifsourcedoesntexist` flag ensures the installer won't fail if either file is missing from the project root.

## Build Process

### Standard Build (BuildInstaller.ps1)
The standard build script may not automatically copy database files to the Release folder.

### Enhanced Build (BuildInstallerWithDB.ps1) - **RECOMMENDED**
This script ensures database files are always included:

1. Checks for database files in project root
2. Builds the Release configuration
3. **Copies both database files to Release folder**
4. Compiles the Inno Setup installer
5. Verifies files are included

**Usage:**
```powershell
.\BuildInstallerWithDB.ps1
```

## Manual Steps (if needed)

If database files are not in the project root:

1. **Get RockData.db from AppData:**
   ```powershell
   Copy-Item "$env:APPDATA\RockOrePropertiesDatabase\RockData.db" -Destination "."
   ```

2. **RockData_Template.db is already in project root**
   - Created during initial setup
   - Should be 12,288 bytes

3. **Copy to Release folder:**
   ```powershell
   Copy-Item "RockData.db" -Destination "bin\x64\Release\"
   Copy-Item "RockData_Template.db" -Destination "bin\x64\Release\"
   ```

## Project File Configuration

**Note:** The .csproj file should include these items, but Visual Studio must be closed to edit it:

```xml
<ItemGroup>
  <None Include="RockData.db">
    <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
  </None>
  <None Include="RockData_Template.db">
    <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
  </None>
</ItemGroup>
```

To add this:
1. Close Visual Studio
2. Edit `RockOrePropertiesDatabase.csproj` in a text editor
3. Add the ItemGroup section before `<Import Project="$(MSBuildToolsPath)\Microsoft.CSharp.targets" />`
4. Save and reopen in Visual Studio

## Verification

### Check Release Folder
```powershell
Get-ChildItem "bin\x64\Release\" -Filter "*.db"
```

Expected output:
```
Name                 Length
----                 ------
RockData.db           12288
RockData_Template.db  12288
```

### Check Installer Includes Files
After building the installer, the compilation log should show:
```
Compressing: ...\RockData.db
Compressing: ...\RockData_Template.db
```

## Database Schema

Both database files contain the same schema:

**Table: RockData**
- Id (INTEGER PRIMARY KEY AUTOINCREMENT)
- RockName (TEXT)
- Alias (TEXT)
- RockType (TEXT)
- InfoSource (TEXT)
- GeologyDensity (REAL)
- RMR (REAL)
- RQD (REAL)
- SpecificDensity (REAL)
- JRC (REAL)
- DynamicYoungsModulus (REAL)
- DynamicBulkModulus (REAL)
- DynamicShearModulus (REAL)
- DynamicPoissonsRatio (REAL)
- DynamicPWaveVelocity (REAL)
- DynamicSWaveVelocity (REAL)
- FractureIndex (REAL)
- InSituCrackVelocity (REAL)
- StaticTensile (REAL)
- StaticCompressive (REAL)
- DynamicTensile (REAL)
- DynamicCompressive (REAL)
- InSituTensile (REAL)
- InSituCompressive (REAL)
- DateCreated (DATETIME)
- DateModified (DATETIME)

## Benefits

### Why Include Both Files?

1. **RockData.db**: Can contain pre-populated data or custom configurations
2. **RockData_Template.db**: Clean template for fallback
3. **Flexibility**: Allows different initialization strategies
4. **Redundancy**: If one file is corrupt or missing, the other serves as backup

### User Data Safety

- User data is **always** stored in `%APPDATA%\RockOrePropertiesDatabase\`
- Installing a new version **does not overwrite** user data
- User can reset to defaults by deleting their AppData database and restarting the application

## Troubleshooting

### Database files not in installer

**Solution:** Use `BuildInstallerWithDB.ps1` instead of `BuildInstaller.ps1`

### Database files missing from project root

**Solution:**
```powershell
# Copy from AppData
Copy-Item "$env:APPDATA\RockOrePropertiesDatabase\RockData.db" -Destination "."

# Verify template exists
Test-Path "RockData_Template.db"
```

### Application creates empty database instead of using template

**Check:**
1. Database files are in installation directory
2. DatabaseHelper.cs has correct logic
3. Application has read permissions for installation directory

## Summary

✅ Both `RockData.db` and `RockData_Template.db` are included in:
- Project root
- Build output (when using BuildInstallerWithDB.ps1)
- Installer package
- Installation directory (C:\Program Files\...)

✅ Application automatically initializes user database on first run

✅ User data is safely stored in AppData and persists across updates

