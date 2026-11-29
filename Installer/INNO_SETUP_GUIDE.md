# Inno Setup Installer - Complete Guide

## Overview

This guide provides complete instructions for building the Rock/Ore Properties Analyzer installer using Inno Setup.

**Installer Script**: `Installer\RockOrePropertiesDatabase.iss`  
**Build Script**: `Installer\BuildInstaller.ps1`  
**Output Location**: `Installer\Output\`

---

## Prerequisites

### 1. Install Inno Setup 6

Download and install Inno Setup from: https://jrsoftware.org/isdl.php

**Recommended Version**: Inno Setup 6.2.2 or later

**Installation Path** (default): `C:\Program Files (x86)\Inno Setup 6\`

### 2. Install the .NET 8 SDK

Ensure the .NET 8 SDK and Windows Desktop targeting components are installed. Building the installer requires the SDK; installing the application requires the .NET 8 Windows Desktop Runtime (x64).

Download the SDK and runtime from: https://dotnet.microsoft.com/download/dotnet/8.0

---

## Quick Build (Automated)

### Option 1: PowerShell Script (Recommended)

```powershell
cd Installer
.\BuildInstaller.ps1
```

This will:
1. ✅ Build Release configuration
2. ✅ Verify all required files
3. ✅ Compile installer with Inno Setup
4. ✅ Report results and output location

### Option 2: Custom Inno Setup Path

If Inno Setup is installed in a different location:

```powershell
.\BuildInstaller.ps1 -InnoSetupPath "D:\Tools\InnoSetup\ISCC.exe"
```

### Option 3: Build Only (No Installer)

```powershell
.\BuildInstaller.ps1 -CompileInstaller:$false
```

---

## Manual Build (Step-by-Step)

### Step 1: Build Release Configuration

```powershell
# From project root directory
msbuild RockOrePropertiesDatabase.csproj /p:Configuration=Release /t:Rebuild
```

**Verify Output**:
- Check `bin\Release\` folder contains:
  - `RockOrePropertiesDatabase.exe`
  - `RockOrePropertiesDatabase.dll.config`
  - `RockOrePropertiesDatabase.runtimeconfig.json`
  - `RockOrePropertiesDatabase.deps.json`
  - `System.Data.SQLite.dll`
  - `Help\` folder with all HTML files

### Step 2: Verify Supporting Files

Ensure these files exist in the project root:
- `LICENSE.txt`
- `INSTALLER_README.txt`
- `USER_GUIDE.md`
- `README.md`
- `Help_Source\FORMULA_REFERENCE.md`
- `HELP_SYSTEM_STATUS.md`

### Step 3: Open Inno Setup

1. Launch **Inno Setup Compiler**
2. File → Open → Select `Installer\RockOrePropertiesDatabase.iss`

### Step 4: Compile Installer

**Method A - Inno Setup GUI**:
1. Click **Build → Compile** (or press F9)
2. Watch the compilation progress
3. Check for errors or warnings
4. Installer will be created in `Installer\Output\`

**Method B - Command Line**:
```powershell
& "C:\Program Files (x86)\Inno Setup 6\ISCC.exe" Installer\RockOrePropertiesDatabase.iss
```

### Step 5: Verify Output

Check `Installer\Output\` for:
```
RockOrePropertiesAnalyzer_v2.0_Setup.exe
```

**Typical Size**: 15-20 MB (includes Help system with images)

---

## Installer Script Overview

### Key Sections

#### [Setup]
- **AppId**: Unique identifier for the application
- **AppVersion**: 2.0 (update this for new versions)
- **DefaultDirName**: `C:\Program Files\Rock/Ore Properties Analyzer\`
- **OutputDir**: `Installer\Output`
- **Compression**: LZMA2 maximum compression
- **PrivilegesRequired**: admin (for Program Files installation)

#### [Files]
- **Main EXE**: `RockOrePropertiesDatabase.exe`
- **.NET manifests**: `RockOrePropertiesDatabase.runtimeconfig.json` and `.deps.json`
- **Config**: `RockOrePropertiesDatabase.dll.config`
- **SQLite**: `System.Data.SQLite.dll` and `.xml`
- **Help System**: Entire `Help\` folder (recursive, all subdirectories)
- **Documentation**: User guides, formulas, README files

#### [Dirs]
- Creates `AppData\Roaming\Rock/Ore Properties Analyzer\` for user database
- Sets proper permissions for user-specific data

#### [Icons]
- Start Menu shortcuts
- Desktop icon (optional)
- Quick Launch icon (Windows 7 and earlier)
- Links to Help and Documentation

#### [Code]
- **IsDotNet8DesktopInstalled()**: Checks for the .NET 8 Windows Desktop Runtime
- **InitializeSetup()**: Validates prerequisites before installation
- Prevents installation if the .NET 8 Windows Desktop Runtime is missing

---

## Customization

### Change Version Number

Edit `Installer\RockOrePropertiesDatabase.iss`:

```ini
#define MyAppVersion "2.1"
```

This updates:
- Installer filename
- Version info in application properties
- Start Menu folder structure (if desired)

### Change Publisher/Company

```ini
#define MyAppPublisher "Your Company Name"
```

### Add/Remove Files

In the `[Files]` section:

```ini
; Add a new file
Source: "..\bin\Release\MyNewFile.dll"; DestDir: "{app}"; Flags: ignoreversion

; Add entire folder
Source: "..\MyFolder\*"; DestDir: "{app}\MyFolder"; Flags: ignoreversion recursesubdirs
```

### Custom Icon

Replace the setup icon:
```ini
SetupIconFile=..\Resources\app_icon.ico
```

**Note**: You'll need to create `Resources\app_icon.ico` with your custom icon.

### Install Location

Change default installation directory:
```ini
DefaultDirName={autopf}\MyCustomFolder
```

Options:
- `{autopf}` = Program Files (auto-detects 32/64-bit)
- `{pf}` = Program Files (x86)
- `{pf64}` = Program Files (64-bit only)
- `{localappdata}` = User's AppData\Local
- `{sd}` = System drive (C:\)

---

## Testing the Installer

### Pre-Release Testing Checklist

#### 1. Build and Install
- [ ] Build succeeds without errors
- [ ] Installer compiles without warnings
- [ ] Installer runs on development machine
- [ ] All files copied correctly
- [ ] Help folder structure preserved

#### 2. .NET Framework Check
- [ ] Test on machine **without** .NET 4.7.2 (should show error and exit)
- [ ] Test on machine **with** .NET 4.7.2+ (should install successfully)

#### 3. Application Launch
- [ ] Desktop icon created (if selected)
- [ ] Start Menu shortcuts created
- [ ] Application launches from desktop icon
- [ ] Application launches from Start Menu
- [ ] No errors on first launch

#### 4. Help System
- [ ] Click Help button in application
- [ ] Help opens in default browser
- [ ] All images load correctly
- [ ] CSS styling applies correctly
- [ ] Navigation links work
- [ ] Can navigate between help topics

#### 5. Database Operations
- [ ] Can create new records
- [ ] Can save to database
- [ ] Can load saved records
- [ ] Can update existing records
- [ ] Can delete records
- [ ] Database file created in AppData

#### 6. AI Estimation
- [ ] Estimate Values button works
- [ ] Grid displays with min/max/most-likely values
- [ ] Apply Values populates fields
- [ ] AI recognition works for known rock types
- [ ] Unknown rock types show conservative estimates

#### 7. Calculations
- [ ] Wave velocity calculations work
- [ ] Modulus calculations work
- [ ] Dynamic strengths calculate correctly
- [ ] In-situ strengths calculate correctly
- [ ] Crack velocity calculates with validation

#### 8. Excel Export
- [ ] Export to Excel button works
- [ ] Creates new workbook correctly
- [ ] Adds to existing workbook correctly
- [ ] Adds to active workbook (if Excel open)
- [ ] Worksheet naming works
- [ ] All data exported correctly

#### 9. Uninstall
- [ ] Uninstaller runs successfully
- [ ] Program Files folder removed
- [ ] Start Menu shortcuts removed
- [ ] Desktop icon removed
- [ ] User database preserved in AppData

### Test Environments

**Recommended Test Platforms**:
- ✅ Windows 10 (64-bit) - Clean VM
- ✅ Windows 11 (64-bit) - Clean VM

**Virtual Machine Testing**:
1. Create clean Windows VM snapshot
2. Install the .NET 8 Windows Desktop Runtime (x64)
3. Install application
4. Run through test checklist
5. Revert VM to clean snapshot
6. Repeat for different scenarios

---

## Troubleshooting

### Compilation Errors

#### Error: "Cannot find file: bin\Release\..."
**Cause**: Release build not completed or failed  
**Solution**: Build Release configuration first
```powershell
msbuild RockOrePropertiesDatabase.csproj /p:Configuration=Release /t:Rebuild
```

#### Error: "Cannot find Inno Setup compiler"
**Cause**: Inno Setup not installed or wrong path  
**Solution**: Install Inno Setup or update path in build script

#### Error: "License file not found"
**Cause**: LICENSE.txt missing  
**Solution**: Create LICENSE.txt in project root

#### Warning: "Icon file not found"
**Cause**: SetupIconFile path incorrect  
**Solution**: Comment out the line or create the icon file
```ini
; SetupIconFile=..\Resources\app_icon.ico
```

### Installation Issues

#### Installer won't run on target machine
**Possible Causes**:
1. Antivirus blocking unsigned installer
2. User doesn't have admin rights
3. Windows SmartScreen blocking

**Solutions**:
1. Code-sign the installer (requires code-signing certificate)
2. Right-click → Run as Administrator
3. Click "More info" → "Run anyway" on SmartScreen

#### "Setup failed to install the application"
**Check**:
1. Target directory permissions
2. Existing installation conflicts
3. Windows Event Viewer for details
4. Ensure all dependencies are included

### Post-Installation Issues

#### Help button shows "File not found"
**Cause**: Help folder not copied correctly  
**Check**:
1. `[Install Dir]\Help\index.htm` exists
2. PostBuildEvent in .csproj working
3. Reinstall application

#### Database errors on first run
**Cause**: AppData folder permissions  
**Solution**: Run installer as Administrator (already required)

---

## Distribution

### Creating Distribution Package

Once testing is complete:

1. **Rename Installer** (if desired):
   ```
   RockOrePropertiesAnalyzer_v2.0_Setup.exe
   ```

2. **Create ZIP Archive** (optional portable version):
   - Copy `bin\Release\*` to a folder
   - Include `README.md` and `LICENSE.txt`
   - Zip the folder

3. **Calculate Checksums**:
   ```powershell
   Get-FileHash -Algorithm SHA256 RockOrePropertiesAnalyzer_v2.0_Setup.exe
   ```

4. **Create Release Notes**:
   - List new features
   - Bug fixes
   - Known issues
   - System requirements

### Uploading to GitHub Releases

1. Go to GitHub repository
2. Click "Releases" → "Draft a new release"
3. Tag version: `v2.0`
4. Release title: `Rock/Ore Properties Analyzer v2.0`
5. Upload installer EXE
6. Add release notes
7. Publish release

### Code Signing (Recommended for Production)

For production releases, code-sign the installer:

1. Obtain code-signing certificate
2. Add to Inno Setup script:
   ```ini
   SignTool=signtool sign /f "C:\Path\To\Certificate.pfx" /p "password" $f
   ```
3. Recompile installer

Benefits:
- No SmartScreen warnings
- Users trust the installer
- Professional appearance

---

## Maintenance

### Updating for New Versions

1. **Update Version Number**:
   - Edit `#define MyAppVersion` in `.iss` file
   - Update version in `AssemblyInfo.cs` (if present)

2. **Update Release Notes**:
   - Modify `INSTALLER_README.txt` with changes
   - Update `USER_GUIDE.md` version history

3. **Rebuild**:
   ```powershell
   .\BuildInstaller.ps1
   ```

4. **Test Upgrade Path**:
   - Install old version
   - Create test data
   - Install new version over it
   - Verify data preserved
   - Check new features work

### Keeping Dependencies Updated

Monitor and update:
- SQLite NuGet package
- .NET Framework target (if migrating to .NET Core/.NET 6+)
- Inno Setup version (for new features/security)

---

## Additional Resources

### Inno Setup Documentation
- Official Help: Included with Inno Setup (F1 key)
- Online: http://www.jrsoftware.org/ishelp/
- Examples: `C:\Program Files (x86)\Inno Setup 6\Examples\`

### PowerShell Build Automation
- See `BuildInstaller.ps1` for automation example
- Integrate with CI/CD pipelines
- Add MSBuild, testing, signing steps

### Inno Setup Script Examples
```ini
; Conditional installation
Source: "OptionalFile.dll"; DestDir: "{app}"; Check: SomeConditionFunction

; Registry entries
[Registry]
Root: HKLM; Subkey: "Software\MyApp"; ValueType: string; ValueName: "InstallPath"; ValueData: "{app}"

; Custom install pages
[Code]
function NextButtonClick(CurPageID: Integer): Boolean;
begin
  // Custom validation logic
  Result := True;
end;
```

---

## Summary

✅ **Installer Created**: `Installer\RockOrePropertiesDatabase.iss`  
✅ **Build Script**: `Installer\BuildInstaller.ps1`  
✅ **Supporting Files**: LICENSE.txt, INSTALLER_README.txt  
✅ **Output Location**: `Installer\Output\`

**To Build Installer**:
```powershell
cd Installer
.\BuildInstaller.ps1
```

**Test thoroughly** before distributing to end users!

---

**Last Updated**: May 5, 2026  
**Inno Setup Version**: 6.2.2  
**Application Version**: 2.0
