# Help Documentation Update Guide

## Overview
This document outlines how to update the help documentation for the Rock Ore Properties Database application using DrExplain.

---

## Recent Application Updates Requiring Help Documentation

The following new features and changes have been added and need to be documented in the help system:

### 1. **Excel Export Functionality**
- **Location**: Export to Excel button in main form
- **What to Document**:
  - How to export rock data to Excel
  - Single instance Excel behavior (multiple exports go to same workbook)
  - Adding worksheets to existing workbooks
  - Adding worksheets to active workbooks
  - Worksheet naming based on rock name
  - Handling existing files

### 2. **Updated Fracture Index Calculation**
- **Formula Changed**: Now uses POSITIVE exponent: `e^(E/K)` instead of `e^-(E/K)`
- **What to Document**:
  - New formula: `FractureIndex = [1 - e^(-1/(3(1-2ν)))] × e^(E/K)`
  - Impact on calculations
  - When it's automatically calculated
  - Where it appears (Dynamic Characteristics groupbox)

### 3. **Updated In-Situ Crack Velocity Calculation**
- **Formula Changed**: New equation using different terms
- **What to Document**:
  - New formula: `CrackVelocity = SWaveVelocity × (1/DecayFactor_FI) × (InSituTS/InSituCS) × e^(1-ν) × BreakRate`
  - Required parameters (now includes Young's Modulus and Shear Modulus)
  - Auto-calculation triggers
  - Where result appears (Local Strength Values groupbox)

### 4. **Progress Bar Updates**
- **What Changed**: Progress bar now displays in Navy Blue
- **What to Document**:
  - Visual appearance during operations
  - When it appears (saving, adding records, Excel export)

### 5. **Help Folder Structure**
- **Folders Created**:
  - `Help\` - Compiled help files for deployment
  - `Help_Source\` - DrExplain project files
- **What to Document**:
  - How to access help (Help button)
  - Help system structure

---

## Groupbox Documentation Requirements

Based on the detailed summaries created, the following sections need comprehensive documentation:

### **Rock/Ore Information Groupbox**
- Purpose and overview
- Each parameter:
  - Rock/Ore Name (required, UPPERCASE, primary identifier)
  - Other Alias (optional, alternative names)
  - Rock/Ore Type (classification category)
  - Information Source (data provenance)
- Workflow examples
- Change tracking features
- Database integration

### **Geology and Structure Groupbox**
- Purpose and overview
- Parameters:
  - Bulk Density (kg/m³) with auto-calculation to Specific Volume
  - Specific Volume (mL/gm) - read-only, auto-calculated
  - RMR (Rock Mass Rating) 0-100 scale
  - RQD (Rock Quality Designation) 0-100%
  - JRC (Joint Roughness Coefficient) 0-20
- Helper Tools:
  - "Fixed Values" button (graphical correlation tool)
  - "Estimate Values" button (AI-powered estimation)
- Auto-calculation triggers
- AI rock type recognition
- Workflow examples

### **Calculate Wave Velocities from Modulus Groupbox**
- Purpose: Forward calculation (lab to field)
- Input parameters:
  - Young's Modulus (GPa)
  - Poisson's Ratio
  - Bulk Density (kg/m³)
  - Distance to Open Face (m)
- Calculations performed:
  - S-Wave Velocity (Vs)
  - P-Wave Velocity (Vp)
  - Bulk Modulus (K)
  - Shear Modulus (G)
  - Lamé's First Parameter (λ)
  - P-Wave Modulus (M)
  - Fracture Index
  - Travel times (if distance provided)
- Validation ranges
- Auto-propagation to other sections
- Workflow examples

### **Calculate Modulus From Wave Velocities Groupbox**
- Purpose: Inverse calculation (field to lab)
- Input parameters:
  - P-Wave Velocity (m/s) 2000-7000 range
  - S-Wave Velocity (m/s) 1500-5000 range
  - Bulk Density (kg/m³)
  - Distance to Open Face (m)
- Critical validation: Vp > Vs
- Calculations performed:
  - Poisson's Ratio from Vp/Vs
  - Shear Modulus from Vs
  - Young's Modulus
  - Bulk Modulus
  - Lamé's First Parameter
  - P-Wave Modulus
  - Fracture Index
- Auto-propagation
- Cross-validation with laboratory methods
- Workflow examples

### **Dynamic Characteristics Groupbox**
- Purpose: Central data repository
- Editable parameters:
  - Young's Modulus (GPa)
  - Bulk Modulus (GPa)
  - Shear Modulus (GPa)
  - Poisson's Ratio
  - Fracture Index
- Read-only parameters:
  - P-Wave Velocity (m/s)
  - S-Wave Velocity (m/s)
- Auto-population from calculation sections
- Real-time synchronization
- Auto-calculation triggers for In-Situ values
- Manual entry/adjustment capabilities
- Database storage

### **Local Strength Values Groupbox**
- Static strength inputs (UTS, UCS)
- Auto-calculated dynamic strengths
- Auto-calculated In-Situ strengths
- In-Situ Crack Velocity (auto-calculated, read-only)
- Calculation chain and dependencies

---

## How to Update Help Using DrExplain

### Step 1: Open Your DrExplain Project
1. Navigate to `Help_Source\` folder
2. Open your DrExplain project file (`.drexplain`)

### Step 2: Update/Add Topics
For each section above:
1. Create or update the corresponding help topic
2. Include:
   - **Overview**: What the section does
   - **Parameters**: Detailed description of each field
   - **Procedures**: Step-by-step workflows
   - **Screenshots**: Capture relevant UI sections
   - **Formulas**: Document calculation equations
   - **Tips**: Best practices and notes
   - **Related Topics**: Cross-reference to related help

### Step 3: Add New Topics for Recent Features

#### Excel Export Topic
- Title: "Exporting Data to Excel"
- Content:
  - How to click Export to Excel button
  - Choosing file location
  - Adding to existing workbooks
  - Adding to active workbooks
  - Worksheet naming conventions
  - Multiple export behavior (same instance)
  - Troubleshooting

#### Updated Formulas Topic
- Title: "Calculation Formulas"
- Content:
  - List all formulas with explanations
  - Fracture Index formula (with correction note)
  - In-Situ Crack Velocity formula (with parameters)
  - When each calculation occurs
  - Dependencies between calculations

#### Progress Indicator Topic
- Title: "Progress Indicator"
- Content:
  - What the navy blue progress bar indicates
  - Operations that show progress
  - Normal behavior

### Step 4: Update Screenshots
- Capture new screenshots showing:
  - Excel Export button and dialogs
  - Progress bar appearance
  - Updated groupboxes with current data
  - All calculation sections

### Step 5: Update Table of Contents
- Ensure new topics appear in TOC
- Organize logically:
  - Getting Started
  - User Interface Overview
  - Data Entry
    - Rock/Ore Information
    - Geology and Structure
    - Dynamic Characteristics
    - Local Strength Values
  - Calculations
    - Wave Velocities from Modulus
    - Modulus from Wave Velocities
    - Automatic Calculations
  - Features
    - Database Management
    - Excel Export
    - AI Rock Type Estimation
  - Reference
    - Formulas
    - Field Descriptions
    - Troubleshooting

### Step 6: Export from DrExplain
1. In DrExplain, go to **File → Export**
2. Choose export format (WebHelp, CHM, PDF, etc.)
3. Set export location to: `..\Help\`
4. Export all formats needed
5. Verify exported files in `Help\` folder

### Step 7: Test Help System
1. Build and run the application
2. Click the **Help** button
3. Verify:
   - Help opens correctly
   - New topics appear
   - Screenshots are current
   - Links work
   - Search functions properly
   - Navigation is intuitive

### Step 8: Update Help README
- Update `Help\README.md` with:
  - List of available help formats
  - What's new in this version
  - How to access help from application

---

## Key Topics That MUST Be Updated

### High Priority:
1. ✅ **Excel Export** - New feature
2. ✅ **Fracture Index Formula** - Corrected formula
3. ✅ **Crack Velocity Formula** - Changed equation
4. ✅ **Dynamic Characteristics Groupbox** - Central hub documentation
5. ✅ **Calculation Sections** - Both forward and inverse

### Medium Priority:
6. ✅ **Geology and Structure** - AI estimation features
7. ✅ **Rock/Ore Information** - Database integration
8. ✅ **Progress Indicator** - Visual feedback

### Low Priority:
9. ✅ **General UI updates** - Screenshots refresh
10. ✅ **Troubleshooting** - Common issues

---

## Content Templates

### Template: Parameter Description
```
**[Parameter Name]**

**Purpose**: [What this parameter represents]

**Type**: [Input/Output/Calculated]

**Units**: [m/s, GPa, MPa, etc.]

**Range**: [Acceptable values]

**Usage**:
- [How to use this parameter]
- [When it's populated]
- [What it affects]

**Example**: [Typical value for common rock]

**Related**: [Links to related topics]
```

### Template: Procedure
```
**How to [Perform Task]**

1. [Step 1 with details]
2. [Step 2 with details]
3. [Step 3 with details]

**Result**: [What happens]

**Tips**:
- [Helpful tip 1]
- [Helpful tip 2]

**See Also**: [Related topics]
```

---

## Version Control

After updating help documentation:

1. **Commit DrExplain Project**:
```bash
git add Help_Source/
git commit -m "Update help documentation with new features"
```

2. **Commit Exported Help**:
```bash
git add Help/
git commit -m "Export updated help files"
```

3. **Tag Release** (if appropriate):
```bash
git tag -a v1.x.x -m "Release with updated help"
git push origin v1.x.x
```

---

## Deployment Checklist

Before deploying application with new help:

- [ ] All new features documented
- [ ] All formulas updated and verified
- [ ] Screenshots are current
- [ ] All links work
- [ ] Search index updated
- [ ] TOC is logical and complete
- [ ] Help opens from application
- [ ] Exported to all required formats
- [ ] README files updated
- [ ] Changes committed to Git

---

## Maintenance Notes

- **DrExplain Project**: `Help_Source\[YourProject].drexplain`
- **Export Destination**: `Help\`
- **Help Button Code**: `Form1.cs` line 3032-3064
- **Help Path**: Application looks for `Help_Source\index.htm`

---

## Contact & Support

If you need assistance with DrExplain or help authoring:
- DrExplain Documentation: https://www.drexplain.com/help/
- Application Help Issues: Check Form1.cs btnHelp_Click method

---

**Last Updated**: [Date]
**Version**: [App Version]
**Author**: [Your Name]
