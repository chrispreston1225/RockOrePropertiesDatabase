# DATABASE DEPLOYMENT TROUBLESHOOTING GUIDE v2.0.6

## ✅ CONFIRMED: Database Files ARE in the Installer

### Build Verification (May 6, 2026 14:XX PM)
```
Compressing: ...\bin\x64\Release\RockData.db ✓
Compressing: ...\bin\x64\Release\RockData_Template.db ✓
Successful compile ✓
```

**Both database files (RockData.db and RockData_Template.db) are CONFIRMED inside the installer package.**

---

## 🔍 DIAGNOSTIC IMPROVEMENTS IN v2.0.6

### Added Error Detection and Logging
The `DatabaseHelper` constructor now:

1. **Logs all file operations** to debug output
2. **Shows a warning message** if database files aren't found during installation
3. **Reports exact paths** where it's looking for database files
4. **Catches and logs exceptions** during file copy operations

### What the Warning Will Show
If database files are missing on the target machine, the user will see:

```
Warning: Database files not found in installation directory.

Expected location: C:\Program Files\Rock Ore Properties Database\

Looking for:
  - RockData.db
  - RockData_Template.db

A new empty database will be created at:
C:\Users\[Username]\AppData\Roaming\RockOrePropertiesDatabase\RockData.db
```

---

## 📋 TESTING ON TARGET MACHINE

### Step 1: Install the Application
1. Copy `Installer\RockOrePropertiesDatabase_Setup_v2.0.6.exe` to target machine
2. Run installer **as Administrator**
3. Complete installation to default location: `C:\Program Files\Rock Ore Properties Database\`

### Step 2: Verify Database Files Were Installed
**Before launching the application**, check if files exist:

```powershell
# Check Program Files installation
Get-ChildItem "C:\Program Files\Rock Ore Properties Database" -Filter "*.db"
```

**Expected output:**
```
Name                 
----                 
RockData.db         
RockData_Template.db
```

❌ **If files are missing** → The installer did NOT extract them (file corruption or incomplete download)
✅ **If files exist** → Continue to Step 3

### Step 3: Launch Application
1. Launch "Rock Ore Properties Database" from Start Menu or desktop icon
2. Watch for any warning messages

### Step 4: Check Runtime Database Location
After launching, check if database was copied to AppData:

```powershell
# Check AppData location
Get-ChildItem "$env:APPDATA\RockOrePropertiesDatabase" -Filter "*.db"
```

**Expected output:**
```
Name        
----        
RockData.db
```

### Step 5: Verify Database Has Records
Open the database and check record count:

```powershell
# Load SQLite assembly (if available)
Add-Type -Path "C:\Program Files\Rock Ore Properties Database\System.Data.SQLite.dll"

# Connect and count records
$conn = New-Object System.Data.SQLite.SQLiteConnection("Data Source=$env:APPDATA\RockOrePropertiesDatabase\RockData.db;Version=3;")
$conn.Open()
$cmd = $conn.CreateCommand()
$cmd.CommandText = "SELECT COUNT(*) FROM RockData"
$count = $cmd.ExecuteScalar()
$conn.Close()

Write-Host "Records in database: $count"
```

**Expected:** `Records in database: 11`

---

## 🐛 COMMON ISSUES AND SOLUTIONS

### Issue 1: Database Files Missing from Program Files
**Symptom:** After installation, `C:\Program Files\Rock Ore Properties Database\` doesn't contain `.db` files

**Possible Causes:**
- Incomplete installer download (file corruption)
- Antivirus blocked file extraction
- Disk space issues during installation

**Solutions:**
1. Re-download installer from a clean source
2. Temporarily disable antivirus during installation
3. Run installer as Administrator
4. Check Windows Event Viewer for installation errors

### Issue 2: Warning Message Appears on First Launch
**Symptom:** Application shows "Database files not found in installation directory" warning

**Diagnosis:**
- The installer extracted files, but they're missing from the installation folder
- Or the application is looking in the wrong directory

**Debugging:**
1. Note the "Expected location" path shown in the warning
2. Manually check that folder for `.db` files
3. If files are there but app can't see them → permissions issue
4. If files are missing → installer problem

**Solutions:**
- Manually copy `RockData.db` and `RockData_Template.db` from the build machine to the installation folder shown in the warning
- Reinstall application
- Check folder permissions

### Issue 3: Combobox is Empty (No Records)
**Symptom:** Application launches but dropdown has no saved records

**Possible Causes:**
1. Database file is empty (no records were ever added)
2. Database file is corrupt
3. Application created a NEW empty database instead of copying the pre-populated one

**Diagnosis:**
Check the database record count (see Step 5 above)

**If count is 0:**
- The database exists but has no records
- This means the application created a new empty database instead of copying the pre-populated one
- Database files were NOT in the installation folder when the app first launched

**Solutions:**
1. Delete the database from AppData:
   ```powershell
   Remove-Item "$env:APPDATA\RockOrePropertiesDatabase\RockData.db"
   ```

2. Manually copy the pre-populated database to Program Files:
   ```powershell
   # Copy from build machine
   Copy-Item "C:\path\to\source\RockData.db" "C:\Program Files\Rock Ore Properties Database\RockData.db"
   ```

3. Launch application again - it will now copy the pre-populated database

### Issue 4: "File in Use" or Permission Errors
**Symptom:** Installation fails or files can't be copied

**Solutions:**
- Close all instances of the application
- Run installer as Administrator
- Install to a user-writable location instead of Program Files (not recommended for production)

---

## 🔧 MANUAL DATABASE INSTALLATION (Workaround)

If automated installation continues to fail:

### On Target Machine:
1. Create installation folder:
   ```powershell
   New-Item -ItemType Directory -Force -Path "C:\Program Files\Rock Ore Properties Database"
   ```

2. Copy all files from build machine's `bin\x64\Release\` folder to target machine's `C:\Program Files\Rock Ore Properties Database\`

3. Ensure these files are present:
   - `RockOrePropertiesDatabase.exe`
   - `RockData.db` ← **CRITICAL**
   - `RockData_Template.db` ← **CRITICAL**
   - `System.Data.SQLite.dll`
   - `sqlite3.dll`
   - `x64\SQLite.Interop.dll`
   - `x86\SQLite.Interop.dll`
   - `Help\` folder

4. Launch `RockOrePropertiesDatabase.exe`

---

## 📦 INSTALLER CONTENTS VERIFICATION

### Files That MUST Be in the Installer:
- ✅ RockOrePropertiesDatabase.exe (620 KB)
- ✅ RockData.db (12 KB, 11 records)
- ✅ RockData_Template.db (12 KB, backup)
- ✅ System.Data.SQLite.dll
- ✅ sqlite3.dll
- ✅ Help folder (103 files)
- ✅ SQLite native libraries (x64/x86 folders)

### Installer Size Check:
**Current installer:** ~16 MB

**If installer is significantly smaller** (< 10 MB):
- Database files or Help files may be missing
- Rebuild installer using `BuildCompleteInstaller.bat`

---

## 🚀 DEPLOYMENT CHECKLIST

Before deploying to production:

✅ Verify installer size is approximately 16 MB
✅ Test installation on a **clean Windows machine** (VM recommended)
✅ Confirm database files exist in Program Files after installation
✅ Launch application and verify combobox has 11 records
✅ Check AppData folder has database copy
✅ Test creating/updating/deleting records
✅ Test Help documentation opens correctly

---

## 📞 TROUBLESHOOTING CONTACT INFORMATION

If database is still not deploying after following this guide:

1. **Capture diagnostic information:**
   - Screenshot of any warning messages
   - Contents of `C:\Program Files\Rock Ore Properties Database\` (directory listing)
   - Contents of `%APPDATA%\RockOrePropertiesDatabase\` (directory listing)
   - Installer file size
   - Windows version of target machine

2. **Check Debug Output:**
   - Run application from Visual Studio on target machine (if possible)
   - Check Output window for DatabaseHelper debug messages
   - Messages will show exact paths being checked

3. **Try clean reinstall:**
   - Uninstall application completely
   - Delete `%APPDATA%\RockOrePropertiesDatabase\` folder
   - Delete `C:\Program Files\Rock Ore Properties Database\` folder
   - Reinstall using new v2.0.6 installer

---

## ✅ CURRENT STATUS (v2.0.6)

**Installer:** `Installer\RockOrePropertiesDatabase_Setup_v2.0.6.exe`  
**Built:** May 6, 2026  
**Database Files:** CONFIRMED in installer package  
**Diagnostic Logging:** ENABLED  
**Status:** Ready for deployment testing

**The installer INCLUDES the database files. If they're not appearing on the target machine, v2.0.6 will now show you exactly where and why the copy operation is failing.**

