# Quick Git Commit Guide

## Ready to Commit All Changes

### What Changed:

1. ✅ **Help System Fixed**
   - Form1.cs - Help button now looks in Help\ folder
   - PostBuildEvent added to .csproj
   - Help files copied to correct location

2. ✅ **Excel Export Fixed**
   - Single instance behavior
   - Multiple exports to same workbook

3. ✅ **Formulas Updated**
   - Fracture Index (corrected)
   - Crack Velocity (new equation)

4. ✅ **Progress Bar**
   - CustomProgressBar.cs - Navy blue color

5. ✅ **Documentation**
   - Help update guides
   - Formula reference
   - Fix summaries

---

## Commit Commands

### Option 1: Commit Everything (Recommended)

```bash
# Add all changes
git add .

# Commit with comprehensive message
git commit -m "Major update: Help system, formulas, Excel export, and documentation

FEATURES:
- Help system now properly configured with auto-deploy
- Excel export uses single instance for multiple exports
- Custom navy blue progress bar

FIXES:
- Help button now looks in Help\ folder (not Help_Source\)
- Fracture Index formula corrected (positive exponent)
- Crack Velocity formula updated with new equation
- PostBuildEvent auto-copies Help folder to output

DOCUMENTATION:
- Comprehensive help update guides added
- Formula reference created
- Complete parameter documentation
- DrExplain workflow documented

HELP TOPICS:
- Rock/Ore Information
- Geology and Structure
- Dynamic Characteristics
- Wave Velocities calculations
- Modulus calculations"

# Push to GitHub
git push origin master
```

---

### Option 2: Commit by Category

```bash
# 1. Help System
git add Form1.cs
git add RockOrePropertiesDatabase.csproj
git add Help/
git commit -m "Fix help system - now looks in Help\ folder with auto-deploy"

# 2. Progress Bar
git add CustomProgressBar.cs
git add Form1.Designer.cs
git commit -m "Add custom navy blue progress bar"

# 3. Documentation
git add Help_Source/UPDATE_GUIDE.md
git add Help_Source/NEW_CONTENT_SUMMARY.md
git add Help_Source/FORMULA_REFERENCE.md
git add HELP_FIX_SUMMARY.md
git add HELP_SYSTEM_COMPLETE.md
git commit -m "Add comprehensive help documentation guides"

# 4. Push all
git push origin master
```

---

### Option 3: Review First, Then Commit

```bash
# See what changed
git status

# See detailed changes
git diff Form1.cs
git diff RockOrePropertiesDatabase.csproj

# Add selectively
git add Form1.cs
git add RockOrePropertiesDatabase.csproj
git add CustomProgressBar.cs
git add Help/
git add Help_Source/*.md
git add *.md

# Commit
git commit -m "Help system fixes and comprehensive documentation"

# Push
git push origin master
```

---

## Verify Before Commit

```bash
# Check what will be committed
git status

# Should show:
# Modified:
#   Form1.cs
#   RockOrePropertiesDatabase.csproj
#   Form1.Designer.cs
#
# New files:
#   CustomProgressBar.cs
#   Help/ (folder)
#   Help_Source/UPDATE_GUIDE.md
#   Help_Source/NEW_CONTENT_SUMMARY.md
#   Help_Source/FORMULA_REFERENCE.md
#   HELP_FIX_SUMMARY.md
#   HELP_SYSTEM_COMPLETE.md
#   GIT_COMMIT_GUIDE.md
```

---

## After Commit

```bash
# Verify commit
git log -1

# Verify push
git status
# Should say: "Your branch is up to date with 'origin/master'"

# View on GitHub
# Visit: https://github.com/chrispreston1225/RockOrePropertiesDatabase_01032026
```

---

## Important Notes

### Files to Include:
✅ Form1.cs (help button fix)
✅ RockOrePropertiesDatabase.csproj (PostBuildEvent)
✅ CustomProgressBar.cs (new file)
✅ Form1.Designer.cs (progress bar change)
✅ Help/ folder (all help content)
✅ Help_Source/*.md (documentation)
✅ HELP_*.md (summaries)

### Files to Exclude:
❌ bin/ (build output)
❌ obj/ (intermediate files)
❌ .vs/ (Visual Studio settings)
❌ Help_Source/*.drexplain (optional - your choice)
❌ Help_Source/*.dat (DrExplain autosave)

---

## .gitignore Check

Your .gitignore should exclude:
```
bin/
obj/
.vs/
*.user
*.suo
*.tmp
*.dat
~*
```

---

## Quick Start

**Just want to commit everything?**

```bash
git add .
git commit -m "Major update: Help system, Excel export, formulas, and docs"
git push origin master
```

Done! ✅

---

**File**: GIT_COMMIT_GUIDE.md
**Status**: Ready to commit
**Action**: Run the commands above
