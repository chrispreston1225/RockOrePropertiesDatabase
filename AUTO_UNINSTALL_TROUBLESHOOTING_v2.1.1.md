# AUTO-UNINSTALL TROUBLESHOOTING - v2.1.1

## 🔍 DIAGNOSIS: Why Auto-Uninstall Might Not Trigger

### Issue Reported:
"It doesn't appear that a previous installation is being checked. It just goes ahead and installs the solution."

---

## 🎯 HOW AUTO-UNINSTALL DETECTION WORKS

### 1. Detection Criteria
The installer checks for a previous installation by looking for a **registry key**, NOT by version number.

**Registry Key Checked:**
```
HKEY_LOCAL_MACHINE\Software\Microsoft\Windows\CurrentVersion\Uninstall\{121AAB15-FBA4-44EF-A93C-126176A9B29B}_is1
  OR
HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Uninstall\{121AAB15-FBA4-44EF-A93C-126176A9B29B}_is1
```

**AppId:** `{121AAB15-FBA4-44EF-A93C-126176A9B29B}`

### 2. When Detection Triggers
- ✅ Previous version was installed with the **SAME AppId**
- ✅ Registry key exists in either HKLM or HKCU
- ✅ Uninstaller is registered

### 3. When Detection DOES NOT Trigger
- ❌ Previous version used a **DIFFERENT AppId**
- ❌ Previous version was installed manually (xcopy deployment)
- ❌ Registry key was manually deleted
- ❌ Previous installation was incomplete
- ❌ Using a different installer script (e.g., `setup.iss` instead of `RockOrePropertiesDatabase_Setup.iss`)

---

## 📊 ENHANCED LOGGING IN v2.1.1

I've added comprehensive debug logging that writes to the installer log file.

### What Gets Logged:
```
IsAppInstalled: Checking registry key: Software\Microsoft\Windows\...\{AppId}_is1
IsAppInstalled: Found in HKEY_LOCAL_MACHINE: True/False
IsAppInstalled: Found in HKEY_CURRENT_USER: True/False
IsAppInstalled: Result = True/False
InitializeSetup: Checking for previous installation...
InitializeSetup: Previous installation FOUND at: C:\...\unins000.exe
  OR
InitializeSetup: No previous installation detected. Proceeding with fresh install.
```

### How to View the Log:
1. Run the installer
2. After installation, open:
   ```
   %TEMP%\Setup Log YYYY-MM-DD #NNN.txt
   ```
   (Check the installer's final screen for exact log path)

3. Search for:
   - `IsAppInstalled`
   - `InitializeSetup`

4. You'll see whether previous installation was detected

---

## 🧪 TESTING AUTO-UNINSTALL

### Test Scenario 1: No Previous Installation
**Steps:**
1. Fresh Windows machine (or VM)
2. No previous version installed
3. Run installer v2.1.1

**Expected Behavior:**
- No prompt about previous version
- Installer proceeds directly to installation wizard
- Log shows: `No previous installation detected`

### Test Scenario 2: Previous Installation EXISTS (Same AppId)
**Steps:**
1. Install v2.0.7 or v2.1.0 first
2. Run installer v2.1.1

**Expected Behavior:**
- ✅ Installer stops before wizard
- ✅ Shows prompt: "A previous version... is already installed"
- ✅ Offers YES/NO/CANCEL options
- ✅ Log shows: `Previous installation FOUND at: ...`

### Test Scenario 3: Previous Installation (Different AppId)
**Steps:**
1. Install old version with different AppId (e.g., very old version)
2. Run installer v2.1.1

**Expected Behavior:**
- ❌ No prompt (different AppId = different app)
- Installer proceeds as fresh install
- May have issues from conflicting files
- Log shows: `No previous installation detected`

---

## 🔧 MANUAL VERIFICATION

### Check if Previous Installation is Registered:

**Method 1: Registry Editor**
1. Open Registry Editor (regedit)
2. Navigate to:
   ```
   HKEY_LOCAL_MACHINE\Software\Microsoft\Windows\CurrentVersion\Uninstall\
   ```
3. Look for key:
   ```
   {121AAB15-FBA4-44EF-A93C-126176A9B29B}_is1
   ```
4. If found → Auto-uninstall should trigger
5. If not found → Auto-uninstall will NOT trigger

**Method 2: PowerShell**
```powershell
# Check HKLM
$key = "HKLM:\Software\Microsoft\Windows\CurrentVersion\Uninstall\{121AAB15-FBA4-44EF-A93C-126176A9B29B}_is1"
Test-Path $key

# Check HKCU
$key = "HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall\{121AAB15-FBA4-44EF-A93C-126176A9B29B}_is1"
Test-Path $key

# Get uninstaller path
$key = "HKLM:\Software\Microsoft\Windows\CurrentVersion\Uninstall\{121AAB15-FBA4-44EF-A93C-126176A9B29B}_is1"
if (Test-Path $key) {
    Get-ItemProperty $key | Select-Object DisplayName, DisplayVersion, UninstallString
}
```

**Expected Output if installed:**
```
DisplayName      : Rock Ore Properties Database
DisplayVersion   : 2.0.7
UninstallString  : "C:\Program Files\Rock Ore Properties Database\unins000.exe"
```

### Check Installed Programs:

**Method 3: Apps & Features**
1. Open Windows Settings
2. Go to Apps & Features
3. Search for "Rock Ore Properties Database"
4. If found with same name → Should be detected
5. Note the version number

---

## ⚠️ COMMON REASONS WHY DETECTION FAILS

### 1. **Wrong Installer Script Used**
**Problem:** You have TWO installer scripts:
- `RockOrePropertiesDatabase_Setup.iss` ← Has auto-uninstall ✓
- `setup.iss` ← Does NOT have auto-uninstall ❌

**Solution:** Always build using `RockOrePropertiesDatabase_Setup.iss`

**Check:**
```powershell
# Recent installers - verify which script was used
Get-ChildItem "Installer" -Filter "*.exe" | Sort-Object LastWriteTime -Descending | Select-Object -First 3
```

Look for: `RockOrePropertiesDatabase_Setup_vX.X.X.exe`

### 2. **Previous Version Had Different AppId**
**Problem:** Very old installers might have used a different AppId

**Solution:** Check old installer script for AppId value

### 3. **Manual Installation (No Registry Entry)**
**Problem:** Files copied manually without installer

**Solution:** Installer won't detect manual installations

### 4. **Registry Cleaned**
**Problem:** CCleaner or similar tools removed registry entries

**Solution:** Re-run installer to register properly

### 5. **Installed as Different User**
**Problem:** Previous install in HKCU, new install checking HKLM

**Solution:** Install with same user account or admin

---

## 🎯 RECOMMENDATIONS

### For Current Installation Issue:

**Step 1: Verify Previous Installation**
```powershell
# Run this on the machine where auto-uninstall didn't trigger
Get-ItemProperty "HKLM:\Software\Microsoft\Windows\CurrentVersion\Uninstall\*" | 
    Where-Object { $_.DisplayName -like "*Rock Ore*" } | 
    Select-Object DisplayName, DisplayVersion, Publisher, InstallDate
```

**Step 2: Check Installer Log**
1. Run installer v2.1.1
2. Let it proceed (even if no prompt)
3. Find log file in %TEMP%
4. Search for "IsAppInstalled"
5. Report what it says

**Step 3: Manual Uninstall If Needed**
If auto-uninstall doesn't work:
1. Open Apps & Features
2. Find "Rock Ore Properties Database"
3. Click Uninstall
4. Run new installer

### For Future Installations:

**Always use the same AppId across versions:**
```inno
AppId={{121AAB15-FBA4-44EF-A93C-126176A9B29B}
```
**Never change this value** - it's how Inno Setup tracks the app!

**Version number does NOT affect detection:**
- v1.0.0 with AppId {121AA...} → Detects
- v2.1.1 with AppId {121AA...} → Detects
- v99.0.0 with AppId {DIFFERENT} → Does NOT detect

---

## 📦 INSTALLER v2.1.1 FEATURES

**File:** `Installer\RockOrePropertiesDatabase_Setup_v2.1.1.exe`

**New Features:**
- ✅ Debug logging for detection process
- ✅ Logs registry key checks
- ✅ Logs detection results
- ✅ Logs uninstaller paths
- ✅ Helper function for boolean to string conversion

**To Debug:**
1. Run installer
2. Check installation log in %TEMP%
3. Search for detection messages
4. Report findings

---

## 🔍 NEXT STEPS

**Please run the following PowerShell commands on your test machine:**

```powershell
# 1. Check if previous installation is registered
Write-Host "=== Checking Registry ===" -ForegroundColor Cyan
$appId = "{121AAB15-FBA4-44EF-A93C-126176A9B29B}_is1"
$keyLM = "HKLM:\Software\Microsoft\Windows\CurrentVersion\Uninstall\$appId"
$keyCU = "HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall\$appId"

Write-Host "HKLM key exists: $(Test-Path $keyLM)"
Write-Host "HKCU key exists: $(Test-Path $keyCU)"

if (Test-Path $keyLM) {
    Write-Host "`nHKLM Details:"
    Get-ItemProperty $keyLM | Format-List DisplayName, DisplayVersion, InstallLocation, UninstallString
}

if (Test-Path $keyCU) {
    Write-Host "`nHKCU Details:"
    Get-ItemProperty $keyCU | Format-List DisplayName, DisplayVersion, InstallLocation, UninstallString
}

# 2. Check installed programs
Write-Host "`n=== Installed Programs ===" -ForegroundColor Cyan
Get-ItemProperty "HKLM:\Software\Microsoft\Windows\CurrentVersion\Uninstall\*" | 
    Where-Object { $_.DisplayName -like "*Rock*" } | 
    Select-Object DisplayName, DisplayVersion, Publisher

# 3. Check installation folder
Write-Host "`n=== Installation Folder ===" -ForegroundColor Cyan
$installPath = "C:\Program Files\Rock Ore Properties Database"
if (Test-Path $installPath) {
    Write-Host "Installation folder exists: Yes"
    Get-ChildItem $installPath -Filter "*.exe" | Select-Object Name, LastWriteTime
} else {
    Write-Host "Installation folder exists: No"
}
```

**Report back the output of these commands - it will tell us exactly why detection isn't working!**

