# AUTO-UNINSTALL FEATURE ADDED - v2.1.0

## ✅ PROBLEM SOLVED

**Issue:** Installing a new version over an old version can cause problems:
- Old database files in AppData might not get replaced
- Old binaries might conflict with new ones
- Registry entries from old versions can cause issues
- **Result:** Empty combobox, missing records, installation failures

**Solution:** Added automatic uninstall capability to the installer

---

## 🆕 NEW FEATURES IN v2.1.0

### 1. Automatic Previous Version Detection
When you run the installer, it now:
- ✅ Checks if a previous version is installed
- ✅ Reads the uninstall registry key
- ✅ Finds the existing installation path
- ✅ Prompts user with upgrade options

### 2. Smart Uninstall Prompt
If a previous version is detected, the installer shows:

```
A previous version of Rock Ore Properties Database is already installed.

⚠️  IMPORTANT: To avoid installation issues, it is STRONGLY RECOMMENDED
to uninstall the old version first.

What would you like to do?

✓ YES    = Uninstall old version first (RECOMMENDED)
   NO     = Install over existing version (may cause issues)
   CANCEL = Cancel installation

Note: Your saved rock/ore database will NOT be deleted.
```

### 3. User Options

#### Option 1: YES - Automatic Uninstall (RECOMMENDED)
- Shows confirmation dialog explaining what will happen
- Runs the old version's uninstaller silently
- Waits for uninstallation to complete
- **Preserves user database** in AppData folder
- Shows success message
- Continues with new installation

**User sees:**
```
The existing installation will now be removed.

✓ Your rock/ore database (AppData folder) will be PRESERVED
✓ All saved records will remain intact
✓ Only the program files will be removed

Click OK to continue with uninstallation.
```

Then:
```
✓ Previous version successfully removed!

Your database and saved records are safe.

Click Next to install the new version.
```

#### Option 2: NO - Install Over Existing (Not Recommended)
- Shows warning about potential issues
- Lists possible problems
- Provides troubleshooting steps if issues occur
- Allows installation to proceed

**User sees:**
```
⚠️  WARNING: Installing over an existing version may cause issues!

Possible problems:
• Database files may not update properly
• Old program files may conflict with new ones
• Settings may not migrate correctly

If you experience issues after installation, please:
1. Uninstall the application
2. Delete folder: C:\Program Files\Rock Ore Properties Database\
3. Run this installer again

Click OK to continue with installation over existing version.
```

#### Option 3: CANCEL
- Exits installer
- Nothing is changed
- User can uninstall manually first

---

## 🔧 HOW IT WORKS

### Detection Process
```pascal
1. Check registry: HKEY_LOCAL_MACHINE\Software\...\Uninstall\{AppId}_is1
2. Check registry: HKEY_CURRENT_USER\Software\...\Uninstall\{AppId}_is1
3. If found → previous version exists
4. Read "UninstallString" value → path to uninstaller
```

### Uninstall Process
```pascal
1. Get uninstaller path from registry
2. Remove quotes from path if present
3. Execute: uninstall.exe /SILENT /NORESTART
4. Wait for uninstaller to complete (SW_HIDE mode)
5. Sleep 1 second for cleanup
6. Check exit code (0 = success)
7. Continue with new installation
```

### Database Preservation
The uninstaller **DOES NOT** delete:
- `%AppData%\RockOrePropertiesDatabase\RockData.db` ✓
- User-created records ✓
- User settings ✓

The uninstaller **DOES** delete:
- `C:\Program Files\Rock Ore Properties Database\` (program files)
- Start menu shortcuts
- Desktop icons
- Registry entries

---

## 📋 TESTING THE AUTO-UNINSTALL

### Test Scenario 1: Fresh Install (No Previous Version)
**Expected:**
- Installer proceeds normally
- No uninstall prompt shown
- Application installs to Program Files

### Test Scenario 2: Upgrade from Previous Version
**Expected:**
1. Installer detects existing version
2. Shows upgrade prompt with 3 options
3. User clicks YES (recommended)
4. Shows confirmation dialog
5. Runs silent uninstall
6. Shows success message
7. Continues to installation wizard
8. New version installs
9. **Database with 11 records is preserved**

### Test Scenario 3: User Chooses "Install Over"
**Expected:**
1. Installer detects existing version
2. User clicks NO
3. Shows warning about potential issues
4. Allows installation to proceed
5. May encounter file-in-use errors
6. May have database synchronization issues

---

## 🎯 RECOMMENDED WORKFLOW

### For End Users:
1. Download new installer (`RockOrePropertiesDatabase_Setup_v2.1.0.exe`)
2. Run installer as Administrator
3. When prompted, click **YES** to uninstall old version
4. Click OK to confirm
5. Wait for uninstallation (takes ~10 seconds)
6. Click Next through installation wizard
7. Launch application
8. **All 11 rock/ore records will be present** ✓

### For Developers:
When releasing a new version:
1. Increment version number in `RockOrePropertiesDatabase_Setup.iss`
2. Build new installer
3. Test on a machine with previous version installed
4. Verify auto-uninstall works
5. Verify database is preserved
6. Verify new binaries are installed
7. Release installer

---

## ⚙️ INSTALLER CONFIGURATION

### Version Information
```inno
#define MyAppVersion "2.1.0"
```

### AppId (Important!)
```inno
AppId={{121AAB15-FBA4-44EF-A93C-126176A9B29B}
```
**This MUST remain the same** across all versions for detection to work!

### Uninstall Behavior
```inno
[Setup]
UninstallDisplayIcon={app}\{#MyAppExeName}
UninstallDisplayName={#MyAppName}
CreateUninstallRegKey=yes
```

---

## 🐛 TROUBLESHOOTING

### Issue: Uninstall fails
**Symptoms:** "Failed to uninstall the existing version automatically"

**Causes:**
- Uninstaller file missing or corrupted
- Application is currently running
- Insufficient permissions

**Solutions:**
1. Close all instances of the application
2. Run installer as Administrator
3. Manually uninstall from Windows Settings → Apps & Features
4. Run new installer again

### Issue: Database still empty after upgrade
**Symptoms:** Combobox has no entries after clean install

**Diagnosis:**
- Old AppData database was deleted
- New installer didn't copy database files

**Solutions:**
1. Check: `%AppData%\RockOrePropertiesDatabase\RockData.db` exists
2. If missing, manually copy from `C:\Program Files\Rock Ore Properties Database\RockData.db`
3. Restart application

### Issue: "File in use" during installation
**Symptoms:** Installer can't replace files

**Solutions:**
1. Close the application completely
2. Check Task Manager for lingering processes
3. Reboot computer
4. Run installer again

---

## 📦 INSTALLER DETAILS

**File:** `Installer\RockOrePropertiesDatabase_Setup_v2.1.0.exe`  
**Size:** ~16 MB  
**Version:** 2.1.0  
**Features:**
- ✅ Auto-detect previous versions
- ✅ Silent uninstall capability
- ✅ Database preservation
- ✅ User-friendly prompts
- ✅ Error handling and recovery
- ✅ Comprehensive warnings

---

## ✅ SUMMARY

### What Changed:
- ✅ Added `InitializeSetup()` function with enhanced prompts
- ✅ Added `UninstallExistingVersion()` function
- ✅ Added `GetUninstallerPath()` function
- ✅ Added `IsAppInstalled()` detection
- ✅ Improved user messaging with warnings and recommendations
- ✅ Added database preservation guarantees

### Benefits:
- ✅ **Prevents installation issues** from version conflicts
- ✅ **Preserves user data** during upgrades
- ✅ **Simplifies upgrade process** (one-click)
- ✅ **Reduces support requests** from failed upgrades
- ✅ **Professional installer experience**

### Impact:
- ✅ **Users won't experience empty combobox** after upgrade
- ✅ **Database files will update properly**
- ✅ **No more "install over old version" problems**

---

**The auto-uninstall feature is now active in v2.1.0!** 🎉

Next time you or a user installs over an existing version, the installer will handle it properly and preserve all data.

