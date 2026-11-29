# Rock/Ore Properties Analyzer - Installation Guide

## Welcome!

Thank you for installing the Rock/Ore Properties Analyzer.

## System Requirements

### Minimum Requirements:
- **Operating System**: Windows 10 / Windows 11 (64-bit)
- **Framework**: Microsoft .NET 8 Windows Desktop Runtime (x64)
- **Processor**: 1 GHz or faster
- **RAM**: 2 GB minimum (4 GB recommended)
- **Hard Disk**: 100 MB free space
- **Display**: 1024 x 768 or higher resolution
- **Optional**: Microsoft Excel 2010 or later (for Excel export feature)

### .NET 8 Windows Desktop Runtime

This application requires the .NET 8 Windows Desktop Runtime (x64). If you don't have it installed:

1. The installer will detect this and notify you
2. Download the Windows x64 Desktop Runtime from: https://dotnet.microsoft.com/download/dotnet/8.0
3. Install the runtime
4. Re-run this installer

## Installation Process

### Step 1: Accept License Agreement
Read and accept the license terms to continue.

### Step 2: Choose Installation Location
- **Default**: `C:\Program Files\Rock/Ore Properties Analyzer\`
- You may choose a different location if desired

### Step 3: Select Additional Tasks
- **Desktop Icon**: Creates a shortcut on your desktop (optional)
- **Quick Launch Icon**: Creates a quick launch icon (Windows 7 and earlier)

### Step 4: Installation
The installer will copy all necessary files:
- Main application executable
- SQLite database engine
- Help documentation (DrExplain HTML help system)
- User guides and formula references
- Supporting libraries and resources

### Step 5: Complete Installation
Choose whether to launch the application immediately after installation.

## What Gets Installed

### Application Files
Location: `C:\Program Files\Rock/Ore Properties Analyzer\`

- `RockOrePropertiesDatabase.exe` - Main application launcher
- `RockOrePropertiesDatabase.dll.config` - Configuration file
- `RockOrePropertiesDatabase.runtimeconfig.json` - .NET runtime manifest
- `RockOrePropertiesDatabase.deps.json` - Dependency manifest
- `System.Data.SQLite.dll` - SQLite database engine
- `Help\` folder - Complete DrExplain help system (HTML)
- `Documentation\` folder - User guides and references

### User Data
Location: `C:\Users\[YourName]\AppData\Roaming\Rock/Ore Properties Analyzer\`

- `Database\` folder - Your rock/ore property records (SQLite database)
- This folder is created when you first save a record

## First Time Use

### 1. Launch the Application
- Double-click the desktop icon, or
- Start Menu → Rock/Ore Properties Analyzer

### 2. Getting Started
The application will open with an empty form. To begin:

1. **Enter Rock Name** in the Rock/Ore Information section
2. **Click "Estimate Values"** to get AI-powered estimates
3. **Review the grid** showing RMR, RQD, and JRC values
4. **Click "Apply Values"** to populate fields
5. Enter additional properties as needed
6. **Click "Add to Database"** to save your first record

### 3. Access Help
- Click the **Help** button on the main form
- Opens comprehensive DrExplain help documentation
- Or use Start Menu → Rock/Ore Properties Analyzer → Help Documentation

### 4. Read User Guide
- Comprehensive guide located in: `[Install Dir]\Documentation\USER_GUIDE.md`
- Or Start Menu → Rock/Ore Properties Analyzer → User Guide
- Contains detailed workflows, formulas, and best practices

## Features Overview

### 🤖 AI-Powered Rock Type Estimation
- Smart recognition of rock types from user input
- Supports Igneous, Metamorphic, Sedimentary, and Ore types
- Shows minimum, maximum, and most likely values
- Confidence percentage for AI matches

### 📊 Dynamic Calculations
- Forward calculation: Young's Modulus → Wave Velocities
- Inverse calculation: Wave Velocities → Elastic Moduli
- Auto-calculated dynamic and in-situ strengths
- Real-time validation and color-coded warnings

### 💾 Database Management
- SQLite local database for persistent storage
- Add, Update, Delete, and Refresh operations
- Change detection and save-on-close prompts
- Quick access dropdown for saved records

### 📤 Excel Export
- Single-instance Excel integration
- Multiple exports to same workbook (separate tabs)
- Active workbook detection
- Comprehensive data export with formulas

### 📚 Complete Help System
- DrExplain-generated HTML help
- Searchable, printable documentation
- Formula reference and calculation guides
- Step-by-step workflows

## Troubleshooting

### Application Won't Start
**Issue**: Error message on launch or application crashes immediately

**Solutions**:
1. Verify the .NET 8 Windows Desktop Runtime is installed:
   - Open PowerShell and run `dotnet --list-runtimes`
   - Confirm a `Microsoft.WindowsDesktop.App 8.x.x` entry is listed
2. Run Windows Update to get the latest Windows patches
3. Try running as Administrator (right-click → Run as Administrator)
4. Check Windows Event Viewer for error details

### "Help File Not Found" Error
**Issue**: Clicking Help button shows error message

**Solutions**:
1. Verify installation: Check `[Install Dir]\Help\index.htm` exists
2. Reinstall application (Help files may be missing)
3. Ensure Help folder permissions allow read access

### Excel Export Not Working
**Issue**: Export to Excel fails or shows error

**Solutions**:
1. Ensure Microsoft Excel is installed
2. Close Excel completely before exporting
3. Check file permissions in target directory
4. Try exporting to a different location
5. Run application as Administrator if needed

### Database Access Error
**Issue**: Cannot save or load records

**Solutions**:
1. Check user data folder permissions:
   `C:\Users\[YourName]\AppData\Roaming\Rock/Ore Properties Analyzer\Database\`
2. Ensure folder is not read-only
3. Close any other programs that might be accessing the database
4. Restart the application

## Updating the Application

To update to a newer version:

1. **Option A - Install Over Existing**:
   - Run the new installer
   - It will detect the existing installation
   - Choose to install to the same location
   - Your database will be preserved

2. **Option B - Clean Install**:
   - Backup your database first:
     Copy `C:\Users\[YourName]\AppData\Roaming\Rock/Ore Properties Analyzer\Database\`
   - Uninstall the old version
   - Install the new version
   - Your database is preserved automatically

## Uninstalling

To remove the application:

1. **Start Menu Method**:
   - Start Menu → Rock/Ore Properties Analyzer → Uninstall

2. **Control Panel Method**:
   - Control Panel → Programs → Programs and Features
   - Select "Rock/Ore Properties Analyzer"
   - Click Uninstall

**Note**: Uninstallation will:
- ✅ Remove all application files from Program Files
- ✅ Remove Start Menu shortcuts
- ✅ Remove Desktop icon (if created)
- ⚠️ **Preserve** your database in AppData (your records are safe)

To completely remove all data including your database:
- Manually delete: `C:\Users\[YourName]\AppData\Roaming\Rock/Ore Properties Analyzer\`

## Additional Resources

### Documentation
- **User Guide**: `[Install Dir]\Documentation\USER_GUIDE.md`
- **Help System**: Click Help button in application or `[Install Dir]\Help\index.htm`
- **Formula Reference**: `[Install Dir]\Documentation\FORMULA_REFERENCE.md`
- **Help System Status**: `[Install Dir]\Documentation\HELP_SYSTEM_STATUS.md`

### Online Resources
- **GitHub Repository**: https://github.com/chrispreston1225/RockOrePropertiesDatabase_01032026
- **Issues/Support**: Submit issues via GitHub
- **Documentation**: README.md in Documentation folder

## Contact & Support

For technical support, feature requests, or bug reports:
- Visit the GitHub repository
- Submit issues with detailed descriptions
- Include error messages and steps to reproduce

## License

See LICENSE.txt in the installation directory for license terms and conditions.

---

**Thank you for using Rock/Ore Properties Analyzer!**

Version 2.0 - May 2026
