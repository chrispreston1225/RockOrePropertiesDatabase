# Rock Ore Properties Database - Installer Documentation

## ✅ Installer Successfully Created

**Date:** April 30, 2026  
**Version:** 1.0.0  
**File:** `Installer\RockOrePropertiesDatabase_Setup_v1.0.0.exe`  
**Size:** 4.42 MB  
**Type:** Windows x64 Installer

---

## 📦 What's Included in the Installer

### Application Files
- **RockOrePropertiesDatabase.exe** - Main application (x64)
- **System.Data.SQLite.dll** - SQLite database library
- **SQLite.Interop.dll** - SQLite native interop (x64 and x86)
- **sqlite3.dll** - SQLite core library
- **Configuration files** - Application settings

### Features
- ✅ **Full Uninstaller** - Clean removal via Windows Settings/Control Panel
- ✅ **Upgrade Detection** - Automatically detects and handles previous installations
- ✅ **Smart Upgrade Options** - Users can choose to uninstall first or install over
- ✅ **Desktop Shortcut** - Optional desktop icon
- ✅ **Start Menu Integration** - Program shortcuts in Start Menu
- ✅ **Uninstall Shortcut** - Quick access to uninstaller
- ✅ **Admin Rights** - Requests administrator privileges when needed
- ✅ **x64 Optimized** - Built specifically for 64-bit Windows
- ✅ **Modern UI** - Clean, professional wizard interface
- ✅ **Silent Install Support** - Can be deployed via `/SILENT` parameter

---

## 🚀 Building the Installer

### Quick Build (Recommended)
Run the PowerShell script:
```powershell
.\BuildInstaller.ps1
```

This will:
1. Build the Release x64 version
2. Compile the Inno Setup installer
3. Open the output directory
4. Display file information

### Manual Build
If you prefer to build manually:

1. **Build Release Version**
   ```
   MSBuild RockOrePropertiesDatabase.csproj /p:Configuration=Release /p:Platform=x64
   ```

2. **Compile Installer**
   ```
   "C:\Program Files\Inno Setup 7\ISCC.exe" RockOrePropertiesDatabase_Setup.iss
   ```

3. **Find Output**
   - Location: `.\Installer\`
   - File: `RockOrePropertiesDatabase_Setup_v1.0.0.exe`

---

## 📋 Installer Features Explained

### 1. Installation Process
- **Welcome Screen** - Introduction to the installer
- **License Agreement** - (Optional - can be added)
- **Destination Selection** - Choose installation folder
- **Task Selection** - Create desktop icon (optional)
- **Installation Progress** - Real-time progress bar
- **Completion** - Option to launch application

### 2. Upgrade Handling
When a previous version is detected, users get three options:

**YES** - Uninstall existing version first (RECOMMENDED)
- Cleanly removes the old version
- Prevents file conflicts
- Ensures fresh installation

**NO** - Install over existing version
- Overwrites old files
- Keeps existing settings
- Faster upgrade process

**CANCEL** - Cancel installation
- Keeps current version
- No changes made

### 3. Uninstallation
Access uninstaller via:
- Windows Settings → Apps → Rock Ore Properties Database → Uninstall
- Control Panel → Programs and Features
- Start Menu → Rock Ore Properties Database → Uninstall
- Run: `C:\Program Files\Rock Ore Properties Database\unins000.exe`

Uninstaller removes:
- All program files
- Desktop shortcuts
- Start Menu shortcuts
- Registry entries
- Installation directory (if empty)

---

## 🛠️ Customizing the Installer

### Change Version Number
Edit `RockOrePropertiesDatabase_Setup.iss`, line 6:
```pascal
#define MyAppVersion "1.0.0"
```

### Change Publisher Name
Edit line 7:
```pascal
#define MyAppPublisher "Chris Preston P.Eng., MCP"
```

### Add License File
1. Create `LICENSE.txt` in project root
2. Add to `[Setup]` section:
   ```pascal
   LicenseFile=LICENSE.txt
   ```

### Add Pre-Install Information
1. Create `README.txt` in project root
2. Add to `[Setup]` section:
   ```pascal
   InfoBeforeFile=README.txt
   ```

### Include Additional Files
Add to `[Files]` section:
```pascal
Source: "YourFile.txt"; DestDir: "{app}"; Flags: ignoreversion
```

### Change Installation Directory
Edit line 29:
```pascal
DefaultDirName={commonpf}\YourNewFolderName
```

---

## 🧪 Testing the Installer

### Pre-Distribution Testing Checklist

#### ✅ Fresh Installation Test
1. Run installer on clean system (or VM)
2. Verify all files are installed
3. Check desktop shortcut (if selected)
4. Check Start Menu shortcuts
5. Launch application
6. Verify database connectivity
7. Test all major features

#### ✅ Upgrade Test
1. Install previous version
2. Run new installer
3. Test "Uninstall first" option
4. Verify clean upgrade
5. Test "Install over" option
6. Verify settings preserved

#### ✅ Uninstall Test
1. Install application
2. Run uninstaller via Windows Settings
3. Verify all files removed
4. Check Start Menu cleared
5. Check desktop icon removed
6. Verify registry entries removed

#### ✅ Silent Installation Test
```cmd
RockOrePropertiesDatabase_Setup_v1.0.0.exe /SILENT
```

#### ✅ Silent Uninstall Test
```cmd
"C:\Program Files\Rock Ore Properties Database\unins000.exe" /SILENT
```

---

## 📤 Distribution

### Distribution Methods

#### 1. GitHub Release
```bash
# Create a new release
git tag v1.0.0
git push origin v1.0.0

# Upload installer to GitHub Releases
# Include release notes with:
# - New features
# - Bug fixes
# - System requirements
# - Installation instructions
```

#### 2. Direct Download
- Upload to your website
- Share via cloud storage (Dropbox, OneDrive, Google Drive)
- Email to specific users

#### 3. Enterprise Deployment
```cmd
# Silent install for IT deployment
RockOrePropertiesDatabase_Setup_v1.0.0.exe /SILENT /SUPPRESSMSGBOXES /NORESTART

# Install to specific directory
RockOrePropertiesDatabase_Setup_v1.0.0.exe /DIR="C:\CustomPath\RockOrePropertiesDatabase" /SILENT
```

### Installer Command-Line Options

```cmd
# Silent installation
/SILENT

# Very silent (no progress window)
/VERYSILENT

# Suppress message boxes
/SUPPRESSMSGBOXES

# Don't restart computer
/NORESTART

# Custom install directory
/DIR="x:\dirname"

# Create desktop icon
/TASKS="desktopicon"

# Don't create desktop icon
/TASKS="!desktopicon"

# Create log file
/LOG="C:\InstallLog.txt"
```

---

## 🔧 Troubleshooting

### Issue: "Inno Setup not found"
**Solution:** 
- Download from https://jrsoftware.org/isdl.php
- Install Inno Setup 7
- Or update `BuildInstaller.ps1` with your Inno Setup path

### Issue: "Build failed"
**Solution:**
- Open solution in Visual Studio
- Build → Rebuild Solution
- Fix any compilation errors
- Run BuildInstaller.ps1 again

### Issue: "Missing files" error
**Solution:**
- Ensure `bin\x64\Release\` contains all files
- Build in Release mode for x64 platform
- Check file paths in RockOrePropertiesDatabase_Setup.iss

### Issue: Installer won't run on target machine
**Solution:**
- Verify target is 64-bit Windows
- Check Windows version compatibility
- Ensure .NET Framework 4.7.2 is installed
- Try running as Administrator

### Issue: Application won't launch after install
**Solution:**
- Check if all SQLite DLLs were installed
- Verify x64 platform compatibility
- Check Event Viewer for errors
- Ensure .NET Framework 4.7.2 is present

---

## 📋 System Requirements

### For Building the Installer
- Windows 10/11 (x64)
- Visual Studio 2019 or later
- .NET Framework 4.7.2 SDK
- Inno Setup 7 (or 5/6)
- MSBuild tools

### For Running the Installer
- Windows 10/11 (x64)
- .NET Framework 4.7.2 or later
- 50 MB free disk space
- Administrator rights (recommended)

### For Running the Application
- Windows 10/11 (x64)
- .NET Framework 4.7.2
- 20 MB free disk space
- SQLite support (included)

---

## 📝 Version History

### v1.0.0 (April 30, 2026)
- ✅ Initial installer release
- ✅ Full uninstaller support
- ✅ Upgrade detection and handling
- ✅ Desktop shortcut option
- ✅ Start Menu integration
- ✅ x64 optimized build
- ✅ SQLite dependencies included
- ✅ Modern wizard UI
- ✅ Silent install support

---

## 📞 Support

### Resources
- **GitHub Repository:** https://github.com/chrispreston1225/RockOrePropertiesDatabase_01032026
- **Inno Setup Documentation:** https://jrsoftware.org/ishelp/
- **Issue Tracker:** GitHub Issues

### Contact
- **Developer:** Chris Preston P.Eng., MCP
- **GitHub:** @chrispreston1225

---

## 📜 License

Copyright © 2026 Chris Preston P.Eng., MCP

---

## 🎯 Quick Reference

### Build Commands
```powershell
# Build and create installer
.\BuildInstaller.ps1

# Build only
MSBuild RockOrePropertiesDatabase.csproj /p:Configuration=Release /p:Platform=x64

# Compile installer only
& "C:\Program Files\Inno Setup 7\ISCC.exe" RockOrePropertiesDatabase_Setup.iss
```

### Install Commands
```cmd
# Interactive install
RockOrePropertiesDatabase_Setup_v1.0.0.exe

# Silent install
RockOrePropertiesDatabase_Setup_v1.0.0.exe /SILENT

# Silent install with log
RockOrePropertiesDatabase_Setup_v1.0.0.exe /SILENT /LOG="C:\install.log"
```

### Uninstall Commands
```cmd
# Interactive uninstall
"C:\Program Files\Rock Ore Properties Database\unins000.exe"

# Silent uninstall
"C:\Program Files\Rock Ore Properties Database\unins000.exe" /SILENT
```

---

*Last Updated: April 30, 2026*
