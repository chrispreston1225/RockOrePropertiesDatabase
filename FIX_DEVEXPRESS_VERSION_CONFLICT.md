# DevExpress Version Conflict - Quick Fix Guide

## Problem
Your project references **both DevExpress v25.2 AND v26.1** simultaneously, causing 220+ CS0433 compiler errors.

## Solution: Use v26.1 Only

### Option 1: Automated Fix (Recommended)

**Close Visual Studio first**, then run:

```powershell
.\Fix-DevExpressVersions.ps1
```

This script will:
- Backup your .csproj file
- Remove all v25.2 references
- Keep only v26.1 references
- Update the project file

Then reopen Visual Studio and rebuild.

---

### Option 2: Manual Fix in Visual Studio

1. **Close the solution** in Visual Studio
2. Open `RockOrePropertiesDatabase.csproj` in a text editor (Notepad++)
3. **Find and DELETE** these lines (around line 82-92):

```xml
<Reference Include="DevExpress.Data.Desktop.v25.2, Version=25.2.6.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" />
<Reference Include="DevExpress.Data.v25.2, Version=25.2.6.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" />
<Reference Include="DevExpress.Drawing.v25.2, Version=25.2.6.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" />
<Reference Include="DevExpress.Printing.v25.2.Core, Version=25.2.6.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" />
<Reference Include="DevExpress.Sparkline.v25.2.Core, Version=25.2.6.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" />
<Reference Include="DevExpress.Utils.v25.2, Version=25.2.6.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" />
<Reference Include="DevExpress.XtraEditors.v25.2, Version=25.2.6.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a, processorArchitecture=MSIL" />
```

4. **Keep ONLY** the v26.1 references
5. Save the file
6. Reopen Visual Studio
7. Rebuild the solution

---

### Option 3: Visual Studio UI Fix

1. In Visual Studio, **Solution Explorer** → Right-click **References**
2. Find and **Remove** all DevExpress v25.2 references:
   - DevExpress.Data.Desktop.v25.2
   - DevExpress.Data.v25.2
   - DevExpress.Drawing.v25.2
   - DevExpress.Printing.v25.2.Core
   - DevExpress.Sparkline.v25.2.Core
   - DevExpress.Utils.v25.2
   - DevExpress.XtraEditors.v25.2

3. **Keep** all v26.1 references
4. **Clean Solution** (Build → Clean Solution)
5. **Rebuild Solution** (Build → Rebuild Solution)

---

## What This Will Fix

✅ All 220+ CS0433 "The type exists in both v25.2 and v26.1" errors  
✅ Form1 compilation errors  
✅ Form2 compilation errors  
✅ DevExpress control type resolution  

## Your New Code Will Work

Once the version conflict is resolved:
- ✅ Seismic attenuation constants (K and m) will populate automatically
- ✅ Rock name lookup will work for all geological properties
- ✅ All UI controls will function correctly

---

## Verification

After the fix, run:
```powershell
# In Visual Studio, or:
msbuild RockOrePropertiesDatabase.sln /t:Rebuild
```

You should see: **Build succeeded. 0 errors.**

---

## Backup Location

The PowerShell script creates: `RockOrePropertiesDatabase.csproj.backup`

To restore if needed:
```powershell
Copy-Item RockOrePropertiesDatabase.csproj.backup RockOrePropertiesDatabase.csproj -Force
```

---

## Why This Happened

At some point, DevExpress was upgraded from v25.2 to v26.1, but the old v25.2 references were not removed from the project file. Both versions cannot coexist in the same project.

---

**Estimated fix time: 2 minutes**
