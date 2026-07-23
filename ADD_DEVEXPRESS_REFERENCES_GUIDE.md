# How to Add DevExpress References to Your Project

## Required References

You need to add these **3 DevExpress assemblies**:

1. ✅ **DevExpress.Data.v24.1.dll**
2. ✅ **DevExpress.Utils.v24.1.dll**
3. ✅ **DevExpress.XtraEditors.v24.1.dll**

---

## Step-by-Step Instructions

### Method 1: Using Visual Studio Reference Manager (RECOMMENDED)

#### Step 1: Open Add Reference Dialog
1. In **Solution Explorer** (right side), locate your project: `RockOrePropertiesDatabase`
2. **Right-click** on the project name
3. Select **"Add"** → **"Reference..."**
4. The **Reference Manager** window opens

#### Step 2: Browse for DevExpress DLLs
1. In Reference Manager, click the **"Browse..."** button (bottom right)
2. Navigate to DevExpress installation folder:

**Common locations:**
```
C:\Program Files\DevExpress 24.1\Components\Bin\Framework\
```
OR
```
C:\Program Files (x86)\DevExpress 24.1\Components\Bin\Framework\
```
OR
```
C:\Program Files\DevExpress 23.2\Components\Bin\Framework\  (if you have older version)
```

#### Step 3: Select the Required DLLs
In the file browser, hold **Ctrl** and click to select these 3 files:
- ✅ `DevExpress.Data.v24.1.dll`
- ✅ `DevExpress.Utils.v24.1.dll`
- ✅ `DevExpress.XtraEditors.v24.1.dll`

Click **"Add"** button

#### Step 4: Confirm and Close
1. You'll see the 3 assemblies appear in the Reference Manager with checkmarks
2. Click **"OK"** to close the dialog
3. In Solution Explorer, expand **"References"** node - you should see the 3 new references

---

### Method 2: Using NuGet Package Manager (Alternative)

#### Step 1: Open NuGet Package Manager
1. Right-click on `RockOrePropertiesDatabase` project
2. Select **"Manage NuGet Packages..."**
3. Click **"Browse"** tab

#### Step 2: Search and Install
1. In search box, type: `DevExpress.Win.Design`
2. Look for package from **DevExpress** (official)
3. Select the package
4. Click **"Install"** button on the right
5. Accept license agreement
6. Wait for installation to complete

**Note:** This requires:
- ✅ Internet connection
- ✅ DevExpress license (package may not be available publicly)
- ✅ NuGet.org or DevExpress feed configured

---

## Don't Have DevExpress Installed?

If you don't see the DevExpress folder or DLLs, you need to install DevExpress first:

### Check if DevExpress is Installed
1. Open **File Explorer**
2. Navigate to: `C:\Program Files\`
3. Look for folders starting with `DevExpress`

### If Not Installed:

**Option A: You Have a DevExpress License**
1. Go to: https://www.devexpress.com/
2. Log in with your account
3. Download DevExpress WinForms installer
4. Run the installer
5. Come back and follow Method 1 above

**Option B: You Don't Have a License**
1. DevExpress is a commercial product requiring a license
2. Free trial available at: https://www.devexpress.com/downloads/
3. **OR** I can revert the code back to standard WinForms controls (no cost)

---

## Verifying References Were Added

After adding references, verify they appear in your project:

### In Solution Explorer:
1. Expand the **"References"** folder
2. You should see:
   - ✅ DevExpress.Data.v24.1
   - ✅ DevExpress.Utils.v24.1
   - ✅ DevExpress.XtraEditors.v24.1

### Visual Confirmation:
- References show a small icon (looks like a building block)
- Version number matches (v24.1, v23.2, etc.)
- No yellow warning triangle ⚠️

---

## Version Compatibility

The code I created uses **v24.1**, but it will work with:
- ✅ v24.1 (exact match - no changes needed)
- ✅ v24.2 (newer - no changes needed)
- ✅ v23.2 (older - needs version update in code)
- ✅ v23.1 (older - needs version update in code)

### If You Have a Different Version:

**Example:** You have DevExpress v23.2 installed

You need to update the version numbers in `Form2.Designer.cs`:

**Find and Replace:**
- Find: `v24.1`
- Replace with: `v23.2` (or whatever version you have)

**Locations to update:**
- Line 273: `private DevExpress.XtraEditors.GroupControl grpFilters;`
- Line 274: `private DevExpress.XtraEditors.ComboBoxEdit cmbRockType;`
- Line 275: `private DevExpress.XtraEditors.ComboBoxEdit cmbCategory;`
- Line 276: `private DevExpress.XtraEditors.LabelControl lblRockType;`
- Line 277: `private DevExpress.XtraEditors.LabelControl lblCategory;`

**OR** just add the references - Visual Studio will automatically use the correct version!

---

## After Adding References

### 1. Clean the Solution
```
Build → Clean Solution
```
**OR** press: `Ctrl+Shift+B` then select Clean

### 2. Rebuild
```
Build → Rebuild Solution
```
**OR** press: `Ctrl+Shift+B`

### 3. Expected Output
You should see in the **Output** window:
```
========== Rebuild All: 1 succeeded, 0 failed, 0 skipped ==========
```

✅ **Success!** No errors related to DevExpress

---

## Troubleshooting

### Error: "Could not find DevExpress folder"

**Cause:** DevExpress not installed on your machine

**Solutions:**
1. Install DevExpress (see "Don't Have DevExpress Installed?" above)
2. OR ask me to revert to standard WinForms controls
3. OR check if DevExpress is in different location:
   - Search your C: drive for "DevExpress"
   - Look in both Program Files and Program Files (x86)

---

### Error: "Assembly version mismatch"

**Cause:** Code uses v24.1 but you have different version

**Solution:**
1. Check your DevExpress version (look at folder name)
2. Update code to match (see "Version Compatibility" above)
3. OR I can update the code to match your version - just tell me which version you have

---

### Error: "Could not load file or assembly"

**Cause:** References added but not found at runtime

**Solution:**
1. Remove the references from Solution Explorer
2. Add them again using Method 1
3. Make sure to select from the correct DevExpress folder
4. Rebuild solution

---

### Warning: "Package requires NuGet 2.12 or higher"

**Cause:** Old NuGet version if using Method 2

**Solution:**
1. Update NuGet Package Manager:
   - Go to: Tools → Extensions and Updates
   - Update NuGet Package Manager
2. OR use Method 1 (manual reference) instead

---

## Quick Reference Card

| Task | Action |
|------|--------|
| **Where to add references** | Right-click project → Add → Reference → Browse |
| **Where to find DLLs** | `C:\Program Files\DevExpress 24.1\Components\Bin\Framework\` |
| **How many DLLs** | 3 (Data, Utils, XtraEditors) |
| **After adding** | Build → Rebuild Solution |
| **If missing DevExpress** | Install from devexpress.com OR revert code |
| **If version mismatch** | Tell me your version, I'll update code |

---

## Still Having Issues?

Just tell me:
1. ❓ What error message you see
2. 🔍 Whether DevExpress is installed (and which version)
3. 📸 Screenshot of References folder (if helpful)

**I can:**
- ✅ Help troubleshoot specific errors
- ✅ Update code to match your DevExpress version
- ✅ Revert to standard WinForms controls (if needed)
- ✅ Provide more detailed instructions

---

## Alternative: Revert to Standard WinForms

If you don't want to deal with DevExpress at all, just say:

> "Revert Form2 back to standard controls"

I'll immediately change everything back to:
- `System.Windows.Forms.GroupBox`
- `System.Windows.Forms.ComboBox`
- `System.Windows.Forms.Label`

No DevExpress needed! The form will work exactly as before.

---

**Next:** Once you've added the 3 references, build the solution and let me know if you get any errors!
