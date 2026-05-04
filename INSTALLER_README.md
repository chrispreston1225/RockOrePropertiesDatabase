# Rock Ore Properties Database - Installer Creation Guide

## Overview
This directory contains Inno Setup scripts and build automation for creating a professional Windows installer for the Rock Ore Properties Database application.

## Files Created

### 1. `setup.iss`
The main Inno Setup script that defines:
- Application metadata (name, version, publisher)
- Installation directories and file copying
- Desktop and Start Menu shortcuts
- Uninstaller with database preservation option
- Modern wizard UI
- x64 architecture support

### 2. `BuildInstaller.bat`
Batch script that automates:
- Building the Release configuration
- Compiling the Inno Setup installer
- Opening the output directory

### 3. `BuildInstaller.ps1`
PowerShell script (recommended) that automates:
- Building the Release configuration using Visual Studio's MSBuild
- Compiling the Inno Setup installer
- Displaying installer file information
- Opening the output directory

## Prerequisites

1. **Inno Setup** must be installed
   - Download from: https://jrsoftware.org/isdl.php
   - Recommended version: 6.x or later
   - Install to default location for automatic detection

2. **Visual Studio** with MSBuild tools
   - Already installed (detected: Visual Studio Professional 2026)

3. **Release Build** of the application
   - The scripts will automatically build it
   - Or build manually: Right-click project → Build in Release mode

## How to Create the Installer

### Option 1: PowerShell Script (Recommended)
```powershell
.\BuildInstaller.ps1
```

### Option 2: Batch Script
```batch
.\BuildInstaller.bat
```

### Option 3: Manual Compilation
1. Build the Release version:
   ```
   MSBuild RockOrePropertiesDatabase.csproj /p:Configuration=Release
   ```

2. Compile the installer:
   ```
   "C:\Program Files (x86)\Inno Setup 6\ISCC.exe" setup.iss
   ```

## Output

The installer will be created in the `.\Installer\` directory:
- Filename: `RockOrePropertiesDatabase_Setup_v1.0.0.0.exe`
- Format: Single executable installer
- Compression: LZMA2 (maximum compression)

## Installer Features

### Installation
- ✅ Modern wizard-style UI
- ✅ Customizable installation directory
- ✅ Desktop shortcut option (optional)
- ✅ Quick Launch icon option (optional)
- ✅ Start Menu shortcuts
- ✅ Administrator privileges support
- ✅ x64 architecture optimized

### What Gets Installed
- Main application executable
- Application icon
- Database file (with overwrite confirmation)
- SQLite dependencies (System.Data.SQLite.dll, SQLite.Interop.dll)
- Complete Help documentation
- All required configuration files

### Uninstallation
- ✅ Clean uninstaller through Windows Settings/Control Panel
- ✅ Option to preserve database file during uninstall
- ✅ Removes all program files and directories
- ✅ Removes registry entries
- ✅ Removes shortcuts

## Customization

### Changing Version Number
Edit `setup.iss`, line 6:
```pascal
#define MyAppVersion "1.0.0.0"
```

### Changing Publisher/Company Name
Edit `setup.iss`, line 7:
```pascal
#define MyAppPublisher "AEGIS"
```

### Adding License File
1. Create a `LICENSE.txt` file in the project root
2. Edit `setup.iss`, line 23:
```pascal
LicenseFile=LICENSE.txt
```

### Adding Readme
1. Create a `README.txt` file
2. Edit `setup.iss`, line 24 or 25:
```pascal
InfoBeforeFile=README.txt
```

### Modifying Installed Files
Edit the `[Files]` section in `setup.iss` to add/remove files

## Testing the Installer

1. **Build the installer** using one of the methods above
2. **Test installation**:
   - Run the installer
   - Choose custom directory
   - Verify shortcuts are created
   - Launch the application
3. **Test uninstallation**:
   - Go to Windows Settings → Apps
   - Find "Rock Ore Properties Database"
   - Click Uninstall
   - Verify database preservation option works
   - Verify clean removal

## Troubleshooting

### "Inno Setup not found"
- Ensure Inno Setup is installed
- Check installation path matches script detection paths
- Update the script with your Inno Setup path if different

### "Build failed"
- Open the solution in Visual Studio
- Build manually to see compilation errors
- Fix errors and try again

### "Missing files" error during compilation
- Ensure Release build was successful
- Check that `bin\Release\` contains all required files
- Verify Help documentation exists in `Help\` directory

### Files not included in installer
- Edit `setup.iss` [Files] section
- Add missing file patterns
- Rebuild the installer

## Distribution

Once created, you can distribute the single `.exe` installer file:
- Upload to GitHub Releases
- Share via email or cloud storage
- Host on your website
- The installer is fully self-contained

## Version History

- **v1.0.0.0** - Initial installer release (2026-04-30)
  - Full application installation
  - Uninstaller with database preservation
  - Help documentation included
  - Modern UI with icons

## Support

For issues or questions:
- GitHub: https://github.com/chrispreston1225/RockOrePropertiesDatabase_01032026
- Check Inno Setup documentation: https://jrsoftware.org/ishelp/

---
*Generated: 2026-04-30*
