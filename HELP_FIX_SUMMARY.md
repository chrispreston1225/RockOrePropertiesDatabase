# Help File Location - FIXED

## Problem Identified

The help system was looking in the wrong folder due to confusion between:
- **Help_Source** - DrExplain PROJECT folder (source files)
- **Help** - DEPLOYED help folder (compiled/exported files)

## What Was Wrong

1. **Help files were in**: `Help_Source\` (incorrect location)
2. **Code was looking in**: `Help_Source\` (wrong for deployment)
3. **Help files should be in**: `Help\` (correct for deployment)

## What Was Fixed

### 1. Code Updated (`Form1.cs`)
Changed help path from:
```csharp
string helpPath = Path.Combine(Application.StartupPath, "Help_Source", "index.htm");
```

To:
```csharp
string helpPath = Path.Combine(Application.StartupPath, "Help", "index.htm");
```

### 2. Help Files Copied
Copied exported DrExplain files from `Help_Source\` to `Help\`:
- ✅ index.htm
- ✅ css\ folder
- ✅ js\ folder
- ✅ All .htm pages
- ✅ All .css files

### 3. Error Message Improved
Now shows helpful message if help not found:
```
Help file not found at: [path]

Please ensure the Help folder is in the application directory.

If you're using DrExplain, export the compiled help to the Help\ folder.
```

## Correct Folder Structure

```
RockOrePropertiesDatabase\
├── Help\                           ← DEPLOYED help (what users see)
│   ├── index.htm                   ← Main help file
│   ├── css\                        ← Stylesheets
│   ├── js\                         ← JavaScript
│   ├── *.htm                       ← Help pages
│   └── Images\                     ← Screenshots
│
├── Help_Source\                    ← AUTHORING folder (DrExplain project)
│   ├── YourProject.drexplain       ← DrExplain project file
│   ├── UPDATE_GUIDE.md             ← Update instructions
│   ├── NEW_CONTENT_SUMMARY.md      ← What to document
│   ├── FORMULA_REFERENCE.md        ← Formula quick reference
│   └── README.md                   ← Folder purpose
│
└── bin\Debug\
    └── Help\                       ← Help folder copied here on build
        └── index.htm               ← Available at runtime
```

## How It Works Now

1. **During Development**:
   - Edit help in DrExplain (files in `Help_Source\`)
   - Export from DrExplain to `Help\` folder
   - Application reads from `Help\` folder

2. **At Runtime**:
   - Application looks in `Help\` folder
   - `Application.StartupPath` = `bin\Debug\` or `bin\Release\`
   - Opens `bin\Debug\Help\index.htm` in default browser

3. **For Deployment**:
   - `Help\` folder is copied to output directory
   - `Help_Source\` stays in source control (optional)
   - Installer includes `Help\` folder

## DrExplain Export Settings

Configure your DrExplain project to export to the correct location:

1. Open your DrExplain project
2. Go to **File → Export** or **Build** settings
3. Set export path to: `..\Help\`
4. Export formats to include:
   - WebHelp (HTML) - for browser viewing
   - CHM (optional) - for Windows Help
   - PDF (optional) - for printable manual

## What to Include in Version Control (Git)

### ✅ Should Commit:
- `Help\` - Deployed help files (users need these)
- `Help_Source\UPDATE_GUIDE.md` - Update instructions
- `Help_Source\NEW_CONTENT_SUMMARY.md` - Content requirements
- `Help_Source\FORMULA_REFERENCE.md` - Formula reference
- `Help_Source\README.md` - Folder documentation

### ❓ Optional (Your Choice):
- `Help_Source\*.drexplain` - DrExplain project files
  - **Commit if**: Collaborating with team on documentation
  - **Exclude if**: Working solo, keep repo lean

### ❌ Should NOT Commit:
- `Help_Source\~*.dat` - DrExplain autosave files
- `Help_Source\*.tmp` - Temporary files
- `bin\` - Build output
- `obj\` - Build intermediate files

## Testing the Fix

1. **Build the application** ✅ (Done)
2. **Run the application**
3. **Click the Help button**
4. **Verify**: Help opens in your browser
5. **Verify**: Shows index.htm from Help\ folder

## Future Help Updates

When you update help documentation:

1. **Edit in DrExplain**:
   - Open project in `Help_Source\`
   - Update topics
   - Add screenshots

2. **Export**:
   - Export to `Help\` folder
   - Overwrite existing files

3. **Test**:
   - Build application
   - Click Help button
   - Verify new content appears

4. **Commit**:
```bash
git add Help/
git commit -m "Update help documentation"
```

## Troubleshooting

### Help button shows "File not found"
**Check**:
1. Does `Help\index.htm` exist in project?
2. Is `Help\` folder set to "Copy to Output Directory"?
3. Does `bin\Debug\Help\index.htm` exist after build?

### Help shows old content
**Fix**:
1. Delete contents of `Help\` folder
2. Re-export from DrExplain to `Help\`
3. Rebuild application

### DrExplain export fails
**Check**:
1. Export path is set to `..\Help\`
2. `Help\` folder exists
3. No files are read-only
4. No files are locked by other programs

## Files Modified

- ✅ `Form1.cs` - Changed help path from Help_Source to Help
- ✅ `Help\` folder - Now contains exported help files
- ✅ Build successful

## Summary

✅ **Problem**: Help button looked in wrong folder (Help_Source)
✅ **Solution**: Changed to look in Help folder (correct for deployment)
✅ **Files Copied**: Exported help now in Help\ folder
✅ **Build**: Successful
✅ **Status**: READY TO TEST

Click the Help button in your application - it should now open the help documentation correctly!

---

**Last Updated**: [Today]
**Issue**: Help files not found
**Status**: RESOLVED ✅
