# DevExpress Setup Instructions

## You Have DevExpress Installed! ✓

Your system has DevExpress 25.2.6 installed via NuGet. Now we need to add the references to your project.

---

## Option 1: Using Visual Studio Package Manager Console (EASIEST)

1. **Open Package Manager Console**:
   - In Visual Studio, go to: `Tools` → `NuGet Package Manager` → `Package Manager Console`

2. **Run this command**:
   ```powershell
   Install-Package DevExpress.Win.Editors -Version 25.2.6
   ```

3. **Wait for installation** to complete (it will also install dependencies)

4. **Rebuild the solution**

---

## Option 2: Using NuGet Package Manager UI

1. **Right-click** on the `RockOrePropertiesDatabase` project in Solution Explorer

2. Select **"Manage NuGet Packages..."**

3. Click on the **"Browse"** tab

4. Search for: **`DevExpress.Win.Editors`**

5. Select version **25.2.6**

6. Click **"Install"**

7. **Accept** the license agreement

8. **Rebuild** the solution

---

## Option 3: Manually Edit Project File (If Visual Studio is closed)

1. **Close Visual Studio completely**

2. **Edit** `RockOrePropertiesDatabase.csproj` in a text editor

3. **Add** these references inside the `<ItemGroup>` section:

```xml
<Reference Include="DevExpress.Data.v25.2">
  <HintPath>$(UserProfile)\.nuget\packages\devexpress.data\25.2.6\lib\net462\DevExpress.Data.v25.2.dll</HintPath>
  <Private>True</Private>
</Reference>
<Reference Include="DevExpress.Utils.v25.2">
  <HintPath>$(UserProfile)\.nuget\packages\devexpress.utils\25.2.6\lib\net462\DevExpress.Utils.v25.2.dll</HintPath>
  <Private>True</Private>
</Reference>
<Reference Include="DevExpress.XtraEditors.v25.2">
  <HintPath>$(UserProfile)\.nuget\packages\devexpress.win.editors\25.2.6\lib\net462\DevExpress.XtraEditors.v25.2.dll</HintPath>
  <Private>True</Private>
</Reference>
```

4. **Save** the file

5. **Reopen** Visual Studio

6. **Rebuild** the solution

---

## What Happens Next?

After adding the DevExpress references:

1. ✓ The project will have access to DevExpress controls
2. ✓ DevExpress controls will appear in the Toolbox
3. ✓ I can then **revert** the changes I made to Form2 to restore DevExpress controls
4. ✓ Your forms will have the modern DevExpress UI

---

## Recommended: Option 1 (Package Manager Console)

**This is the easiest and safest method** because:
- ✓ Handles all dependencies automatically
- ✓ Updates packages.config correctly
- ✓ Updates project file correctly
- ✓ No manual XML editing required

---

## After Installing DevExpress Package

**Let me know when you've completed the installation**, and I'll:

1. ✅ Revert Form2.Designer.cs to use DevExpress controls
2. ✅ Restore DevExpress using statements
3. ✅ Update Form2.cs to use DevExpress API
4. ✅ Verify the build works with DevExpress

---

## Quick Command Reference

**Package Manager Console Command**:
```powershell
Install-Package DevExpress.Win.Editors -Version 25.2.6
```

**Verify Installation**:
```powershell
Get-Package | Where-Object { $_.Id -like "*DevExpress*" }
```

---

**Ready?** Choose one of the options above and let me know when you're done!
