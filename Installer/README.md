# Inno Setup Installer - Quick Start Summary

## ✅ Files Created Successfully

All necessary files for building an Inno Setup installer have been created:

### Installer Files
1. **`Installer\RockOrePropertiesDatabase.iss`** - Main Inno Setup script
2. **`Installer\BuildInstaller.ps1`** - PowerShell build automation script  
3. **`Installer\INNO_SETUP_GUIDE.md`** - Complete setup and usage guide

### Supporting Files
4. **`LICENSE.txt`** - MIT License for the application
5. **`INSTALLER_README.txt`** - Installation guide shown during setup
6. **`USER_GUIDE.md`** - Comprehensive user documentation
7. **`HELP_SYSTEM_STATUS.md`** - Help system status and configuration

---

## 📦 What You Need To Do Next

### Step 1: Install Inno Setup

**Download Inno Setup 6** from: https://jrsoftware.org/isdl.php

**Recommended Version**: Inno Setup 6.2.2 or later

**Default Installation Path**: `C:\Program Files (x86)\Inno Setup 6\`

### Step 2: Build the Installer

#### Option A: Automated Build (PowerShell)

```powershell
cd Installer
.\BuildInstaller.ps1
```

This script will:
- ✅ Build Release configuration
- ✅ Verify all required files
- ✅ Compile installer with Inno Setup
- ✅ Report results

#### Option B: Manual Build (Inno Setup GUI)

1. Open **Inno Setup Compiler**
2. File → Open → Select `Installer\RockOrePropertiesDatabase.iss`
3. Build → Compile (or press F9)
4. Installer will be created in `Installer\Output\`

#### Option C: Command Line

```powershell
& "C:\Program Files (x86)\Inno Setup 6\ISCC.exe" Installer\RockOrePropertiesDatabase.iss
```

---

## 📝 Installer Script Details

### What Gets Installed

**Installation Location**: `C:\Program Files\AEGIS Rock/Ore Properties Analyzer\`

**Files Included**:
- `RockOrePropertiesDatabase.exe` - Main application
- `RockOrePropertiesDatabase.exe.config` - Configuration
- `System.Data.SQLite.dll` - SQLite database engine
- `Help\` folder - Complete DrExplain help system (HTML)
- `Documentation\` folder - User guides and formula references

**User Data Location**: `C:\Users\[Username]\AppData\Roaming\AEGIS Rock/Ore Properties Analyzer\`
- Database folder (created on first save)
- User-specific settings

### Features

✅ **.NET Framework Check** - Validates .NET 4.7.2 or later is installed  
✅ **Desktop Icon** - Optional desktop shortcut  
✅ **Start Menu** - Program group with shortcuts to app, help, and documentation  
✅ **Uninstaller** - Clean removal (preserves user database)  
✅ **64-bit Support** - Optimized for x64 systems  
✅ **Silent Install** - Supports `/SILENT` and `/VERYSILENT` flags for automation

---

## 🎯 Quick Reference

### File Locations

| File | Purpose | Location |
|------|---------|----------|
| `RockOrePropertiesDatabase.iss` | Inno Setup script | `Installer\` |
| `BuildInstaller.ps1` | Build automation | `Installer\` |
| `INNO_SETUP_GUIDE.md` | Complete guide | `Installer\` |
| Output installer (`.exe`) | Final installer | `Installer\Output\` |

### Build Commands

```powershell
# Full automated build
cd Installer
.\BuildInstaller.ps1

# Build Release only (no installer)
msbuild ..\RockOrePropertiesDatabase.csproj /p:Configuration=Release /t:Rebuild

# Compile installer only (if Release already built)
& "C:\Program Files (x86)\Inno Setup 6\ISCC.exe" RockOrePropertiesDatabase.iss
```

### Customization

To change version number, edit `RockOrePropertiesDatabase.iss`:
```ini
#define MyAppVersion "2.1"
```

To change company/publisher:
```ini
#define MyAppPublisher "Your Company Name"
```

---

## ✅ Pre-Build Checklist

Before building the installer, ensure:

- [x] ✅ Release build completed (`bin\Release\RockOrePropertiesDatabase.exe` exists)
- [x] ✅ Help files copied to output (`bin\Release\Help\index.htm` exists)
- [x] ✅ LICENSE.txt created
- [x] ✅ INSTALLER_README.txt created
- [x] ✅ USER_GUIDE.md created
- [ ] ⚠️ **Inno Setup 6 installed** (required - see Step 1 above)
- [ ] ⬜ Custom app icon created (optional: `Resources\app_icon.ico`)

---

## 🧪 Testing Checklist

After building the installer:

### Installation Testing
- [ ] Installer runs without errors
- [ ] .NET Framework check works (test on machine without .NET 4.7.2)
- [ ] Files copied to correct locations
- [ ] Start Menu shortcuts created
- [ ] Desktop icon created (if selected)

### Application Testing
- [ ] Application launches successfully
- [ ] Help button opens help documentation
- [ ] Help system displays correctly (images, CSS, navigation)
- [ ] Database operations work (save, load, update, delete)
- [ ] AI estimation feature works
- [ ] Calculations perform correctly
- [ ] Excel export functions properly
- [ ] All groupboxes and features operational

### Uninstall Testing
- [ ] Uninstaller runs successfully
- [ ] Program Files folder removed
- [ ] Start Menu shortcuts removed
- [ ] User database preserved in AppData

---

## 📚 Documentation

### For End Users
- **Installation Guide**: `INSTALLER_README.txt` (shown during installation)
- **User Guide**: `USER_GUIDE.md` (comprehensive application guide)
- **Help System**: DrExplain HTML help (accessible via Help button in app)

### For Developers
- **Inno Setup Guide**: `Installer\INNO_SETUP_GUIDE.md` (complete setup instructions)
- **Build Script**: `Installer\BuildInstaller.ps1` (automated build)
- **Help System Status**: `HELP_SYSTEM_STATUS.md` (help file configuration)

---

## 🚀 Next Steps

1. **Install Inno Setup 6** from https://jrsoftware.org/isdl.php

2. **Build the Installer**:
   ```powershell
   cd Installer
   .\BuildInstaller.ps1
   ```

3. **Test the Installer** on a clean machine or VM

4. **Distribute** - Installer will be in `Installer\Output\`:
   ```
   AEGIS_RockOrePropertiesAnalyzer_v2.0_Setup.exe
   ```

---

## 📧 Support

For detailed instructions, see:
- **Complete Guide**: `Installer\INNO_SETUP_GUIDE.md`
- **Troubleshooting**: Section in INNO_SETUP_GUIDE.md
- **Customization**: Examples in INNO_SETUP_GUIDE.md

---

**Application**: AEGIS Rock/Ore Properties Analyzer  
**Version**: 2.0  
**Framework**: .NET Framework 4.7.2  
**Installer Tool**: Inno Setup 6  
**Created**: May 5, 2026

**All files are ready - you just need to install Inno Setup and run the build!**
