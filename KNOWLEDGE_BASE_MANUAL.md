# AEGIS Rock/Ore Properties Database - Knowledge-Based Manual

**Complete Technical & User Reference Guide**  
**Version 2.1.0 - January 2026**

---

## 📖 Manual Navigation

### Part I: User Guide
1. [Getting Started](#part-i-getting-started)
2. [User Interface Overview](#user-interface-overview)
3. [Basic Operations](#basic-operations)
4. [Advanced Features](#advanced-features)
5. [Troubleshooting](#troubleshooting)

### Part II: Technical Reference
6. [Calculation Formulas](#part-ii-calculation-formulas)
7. [Database Reference](#database-reference)
8. [API Documentation](#api-documentation)
9. [Integration Guide](#integration-guide)

### Part III: Administration
10. [Installation & Deployment](#part-iii-installation--deployment)
11. [Configuration](#configuration)
12. [Maintenance](#maintenance)
13. [Backup & Recovery](#backup--recovery)

---

# PART I: USER GUIDE

## Getting Started

### First Launch

1. **Locate Application**
   - **Start Menu**: `AEGIS Rock Properties Database`
   - **Desktop**: Double-click icon (if created during installation)
   - **Direct**: Navigate to `C:\Program Files (x86)\AEGIS Rock Properties Database\RockOrePropertiesDatabase.exe`

2. **Initial Setup**
   - On first launch, a template database (`RockOreProperties.db`) is created
   - No configuration required - ready to use immediately
   - Help system available via Help button

3. **Understanding the Interface**
   - Main form divided into logical sections (groupboxes)
   - Top section: Rock/Ore Information
   - Middle sections: Geology, Calculations, Dynamic Properties
   - Bottom: Results grid and database controls

---

## User Interface Overview

### Main Form Layout

```
┌─────────────────────────────────────────────────────────────────┐
│ AEGIS Rock/Ore Properties Database                              │
├─────────────────────────────────────────────────────────────────┤
│ ┌─ Rock/Ore Information ──────────────────────┐                │
│ │ Name: [____________] [A]  Alias: [________] │                │
│ │ Type: [____________]  Source: [___________] │                │
│ └─────────────────────────────────────────────┘                │
│                                                                  │
│ ┌─ Geology and Structure ─────────────────────┐                │
│ │ RMR: [__] RQD: [__] JRC: [__]               │                │
│ │ Porosity: [__] Density: [______]            │                │
│ │ [Estimate Values] [Apply Values]            │                │
│ └─────────────────────────────────────────────┘                │
│                                                                  │
│ ┌─ Calculate Wave Velocities ─┐ ┌─ Calculate Modulus ────┐   │
│ │ Young's Modulus: [______]    │ │ P-Wave Vel: [_______]  │   │
│ │ Poisson's Ratio: [______]    │ │ S-Wave Vel: [_______]  │   │
│ │ Density: [______]            │ │ Density: [__________]  │   │
│ │ Distance: [______]           │ │ [Calculate] [Clear]    │   │
│ │ [Calculate] [Clear]          │ └────────────────────────┘   │
│ └──────────────────────────────┘                               │
│                                                                  │
│ ┌─ Dynamic Characteristics ───────────────────┐                │
│ │ Young's Modulus: [______] GPa               │                │
│ │ Poisson's Ratio: [______]                   │                │
│ │ Bulk Modulus: [______] GPa                  │                │
│ │ Shear Modulus: [______] GPa                 │                │
│ │ P-Wave Velocity: [______] m/s               │                │
│ │ S-Wave Velocity: [______] m/s               │                │
│ │ Fracture Index: [______]                    │                │
│ └─────────────────────────────────────────────┘                │
│                                                                  │
│ ┌─ Local Strengths ───────────────────────────┐                │
│ │          Static    Dynamic    In-Situ       │                │
│ │ Tensile: [_____]  [_______]  [_______] MPa │                │
│ │ Comprs:  [_____]  [_______]  [_______] MPa │                │
│ └─────────────────────────────────────────────┘                │
│                                                                  │
│ ┌─ Results ───────────────────────────────────┐                │
│ │ [Scrollable grid with parameters & values]  │                │
│ └─────────────────────────────────────────────┘                │
│                                                                  │
│ [Saved Records ▼] [Add] [Update] [Delete] [Refresh] [Export]  │
│ [■■■■■■■■■■] [Help]                                            │
└─────────────────────────────────────────────────────────────────┘
```

### Control Reference

#### Input Fields

| Field | Type | Format | Validation | Description |
|-------|------|--------|------------|-------------|
| **Rock Name** | Text | UPPERCASE | Required | Primary identifier |
| **Alias** | Text | Mixed case | Optional | Alternative name |
| **Rock Type** | Text | UPPERCASE | Optional | Classification |
| **Source** | Text | Mixed case | Optional | Data provenance |
| **RMR** | Number | 0-100 | Required | Rock Mass Rating |
| **RQD** | Number | 0-100 | Required | Rock Quality Designation |
| **JRC** | Number | 0-20 | Required | Joint Roughness Coefficient |
| **Porosity** | Number | 0-50% | Optional | Rock porosity |
| **Density** | Number | kg/m³ | Optional | Bulk density |

#### Calculation Inputs

| Section | Field | Range | Units | Purpose |
|---------|-------|-------|-------|---------|
| **Wave Velocities** | Young's Modulus | 10-120 | GPa | Forward calculation |
| | Poisson's Ratio | 0.04-0.50 | - | Forward calculation |
| | Density | 1500-4800 | kg/m³ | Both calculations |
| | Distance | >0 | m | Travel time calc |
| **From Velocities** | P-Wave Velocity | 2000-7300 | m/s | Inverse calculation |
| | S-Wave Velocity | 1000-5500 | m/s | Inverse calculation |

#### Buttons

| Button | Location | Function | Shortcut |
|--------|----------|----------|----------|
| **[A]** (AI) | Rock Name | Opens Rock Properties Selector | - |
| **Estimate Values** | Geology section | AI rock type estimation | - |
| **Apply Values** | Estimate Results dialog | Applies AI estimates to form | - |
| **Calculate** | Wave Velocities section | Forward calculation (E,ν→Vp,Vs) | - |
| **Clear** | Wave Velocities section | Clear section inputs | - |
| **Calculate** | From Velocities section | Inverse calculation (Vp,Vs→E,ν) | - |
| **Clear** | From Velocities section | Clear section inputs | - |
| **Add** | Database controls | Save new record | - |
| **Update** | Database controls | Update existing record | - |
| **Delete** | Database controls | Delete selected record | - |
| **Refresh** | Database controls | Reload dropdown list | - |
| **Export to Excel** | Database controls | Export current record to Excel | - |
| **Help** | Bottom right | Open help system | - |

---

## Basic Operations

### 1. Creating a New Record

**Step-by-Step**:

1. **Enter Rock Information**
   ```
   Rock Name: GRANITE
   Alias: GRANITIC ROCK
   Rock Type: IGNEOUS
   Source: Laboratory Testing - ABC Mining
   ```

2. **Enter Geology Parameters** (Required)
   ```
   RMR: 85
   RQD: 95
   JRC: 10
   Porosity: 0.5
   Density: 2650
   ```

   💡 **Tip**: Use "Estimate Values" for AI-suggested ranges

3. **Perform Calculations**
   - **Option A - From Moduli**:
	 ```
	 Young's Modulus: 60 GPa
	 Poisson's Ratio: 0.25
	 Density: 2650 kg/m³
	 → Click [Calculate]
	 ```

   - **Option B - From Velocities**:
	 ```
	 P-Wave Velocity: 5250 m/s
	 S-Wave Velocity: 3000 m/s
	 Density: 2650 kg/m³
	 → Click [Calculate]
	 ```

4. **Review Results**
   - Check calculated values in Dynamic Characteristics section
   - Review complete results in grid
   - Verify color coding (black=OK, orange=warning, red=error)

5. **Save Record**
   ```
   Click [Add]
   → System validates RMR, RQD, JRC
   → Checks for duplicates
   → Saves to database
   → Updates dropdown list
   ```

**Validation Errors**:
- ❌ **"Required Fields Missing"**: Fill in RMR, RQD, JRC
- ⚠️ **"Duplicate Record Detected"**: Record with same name exists
- ⚠️ **"Value Outside Range"**: Input exceeds valid range

### 2. Loading an Existing Record

**Method 1 - Dropdown Selection**:
1. Click dropdown at bottom: `[Saved Records ▼]`
2. Select record from list
3. Form automatically populates with saved data
4. Calculations auto-trigger if data available

**Method 2 - After Save/Update**:
- Newly saved/updated record is automatically selected
- Form shows current state

**Visual Indicators**:
- **Black text**: Original loaded value
- **Red bold text**: Modified field (unsaved change)
- **Orange text**: Warning condition
- **Red text**: Error condition

### 3. Updating a Record

1. **Load Record** (via dropdown)
2. **Modify Values** (fields turn red/bold)
3. **Click [Update]**
   - System updates database
   - Updates DateModified timestamp
   - Clears change tracking (text returns to black)
4. **Confirmation**: Record updated successfully

**Unsaved Changes Protection**:
- If you try to close with unsaved changes, system prompts:
  ```
  ⚠️ Unsaved Changes Detected

  Do you want to save changes to [ROCK NAME]?

  [Yes] [No] [Cancel]
  ```

### 4. Deleting a Record

1. **Select Record** (via dropdown)
2. **Click [Delete]**
3. **Confirm Deletion**:
   ```
   ⚠️ Delete Record?

   Are you sure you want to delete the record for [ROCK NAME]?

   This action cannot be undone.

   [Yes] [No]
   ```
4. **Record Removed**: Dropdown list refreshed

### 5. Exporting to Excel

**Single Export**:
1. **Load Record** (or create new data)
2. **Click [Export to Excel]**
3. **Excel Opens** with new worksheet
   - Worksheet named after rock (e.g., "GRANITE")
   - All data exported in organized sections
4. **Save Excel File** when done

**Multiple Exports**:
1. **First Export**: Opens Excel with first worksheet
2. **Second Export**: Adds new worksheet to same Excel window
3. **Third Export**: Adds another worksheet
4. **Result**: One Excel file with multiple tabs

**Export Dialog Options**:
```
📊 Excel Export Options

Excel is already open with a workbook.

○ Add to existing workbook
   (Adds worksheet to current file)

○ Create new workbook
   (Opens new Excel window)

[OK] [Cancel]
```

**Exported Data Sections**:
1. **Rock Information**: Name, Type, Alias, Source
2. **Geology**: RMR, RQD, JRC, Porosity, Density
3. **Dynamic Properties**: E, ν, K, G, Vp, Vs, FI
4. **Static Strengths**: Tensile, Compressive
5. **Dynamic Strengths**: Tensile, Compressive
6. **In-Situ Strengths**: Tensile, Compressive
7. **Additional**: Break Rate, Elasticity Index, Crack Velocity
8. **Metadata**: Date Created, Date Modified

---

## Advanced Features

### AI Rock Type Estimation

**Purpose**: Automatically estimate RMR, RQD, and JRC based on rock name

**How It Works**:
1. User enters rock name (e.g., "granite", "basalt", "limestone")
2. System performs fuzzy matching against 22 known rock types
3. Determines rock category (Hard/Medium/Soft, Igneous/Sedimentary/Metamorphic/Ore)
4. Generates statistical ranges based on rock properties
5. Displays min/max/most likely values

**Step-by-Step**:

1. **Enter Rock Name**
   ```
   Rock Name: GRANITE
   ```

2. **Click [Estimate Values]**

3. **Review Results Dialog**
   ```
   ┌─ Rock Type Estimation Results ─────────────────┐
   │                                                 │
   │ Detected Rock Type: Granite                    │
   │ Category: Hard Igneous Rock                    │
   │ Confidence: 100%                               │
   │                                                 │
   │ ┌─────────────────────────────────────────┐   │
   │ │ Parameter │ Min │ Max │ Most Likely      │   │
   │ ├───────────┼─────┼─────┼─────────────────┤   │
   │ │ RMR       │  75 │  90 │      82         │   │
   │ │ RQD       │  85 │ 100 │      92         │   │
   │ │ JRC       │   8 │  12 │      10         │   │
   │ └─────────────────────────────────────────┘   │
   │                                                 │
   │ Quality Descriptions:                          │
   │ • RMR 82: Very Good Rock Mass                 │
   │ • RQD 92: Excellent Quality                   │
   │ • JRC 10: Slightly Rough Joints               │
   │                                                 │
   │ [Apply Values] [Cancel]                        │
   └─────────────────────────────────────────────────┘
   ```

4. **Click [Apply Values]**
   - RMR, RQD, JRC fields populated with "Most Likely" values
   - Ready for further calculations

**Supported Rock Types** (22):

| Category | Rock Types |
|----------|------------|
| **Igneous** | Granite, Basalt, Diorite, Gabbro, Rhyolite, Andesite |
| **Metamorphic** | Gneiss, Schist, Slate, Marble, Quartzite |
| **Sedimentary** | Limestone, Sandstone, Shale, Mudstone, Conglomerate, Siltstone |
| **Ores** | Iron Ore, Hematite, Magnetite, Coal, Bauxite |

**Estimation Logic**:

| Rock Category | RMR Range | RQD Range | JRC Range |
|---------------|-----------|-----------|-----------|
| **Hard Igneous/Metamorphic** | 75-90 | 85-100 | 8-12 |
| **Hard Sedimentary** | 65-85 | 75-95 | 6-10 |
| **Medium Rocks** | 50-70 | 60-80 | 10-14 |
| **Soft Rocks** | 25-50 | 30-60 | 14-20 |
| **Ores** | 60-80 | 70-90 | 8-12 |
| **Unknown** | 40-70 | 50-80 | 10-15 |

### Rock Properties Range Selector

**Purpose**: Load complete rock property sets from reference database

**Access**: Click blue **[A]** button next to Rock Name field

**Features**:
- Filter by rock type (IGNEOUS, SEDIMENTARY, METAMORPHIC, ORE)
- Filter by category (HARD, MEDIUM, SOFT)
- Select value range (MIN, TYPICAL, MAX)
- Comprehensive database of 26 rock/ore types

**Step-by-Step**:

1. **Click [A] Button**
   ```
   Opens "Select Properties Range" dialog
   ```

2. **Filter Selection** (Optional)
   ```
   Rock Type: [IGNEOUS ▼]
   Category: [HARD ▼]
   ```

3. **Select Rock from List**
   ```
   Available Rocks:
   • GRANITE
   • BASALT
   • GABBRO
   • DOLERITE
   ```

4. **Choose Value Range**
   ```
   ○ Minimum values
   ● Typical values (recommended)
   ○ Maximum values
   ```

5. **Click [OK]**

6. **Result**: Form auto-populated with:
   ```
   Rock Name: GRANITE
   Alias: GRANITIC ROCK
   Rock Type: IGNEOUS
   Density: 2650 kg/m³
   P-Wave Velocity: 5250 m/s
   S-Wave Velocity: 3000 m/s
   Static Tensile: 9 MPa
   Static Compressive: 100 MPa
   Dynamic Tensile: 15 MPa
   Dynamic Compressive: 170 MPa
   + Calculated E, ν, K, G
   ```

**Available Rock Types** (26):

<details>
<summary>Igneous Rocks (4)</summary>

- **Granite**: Granitic Rock
- **Basalt**: Volcanic Rock
- **Gabbro**: Intrusive Basalt
- **Dolerite**: Diabase
</details>

<details>
<summary>Sedimentary Rocks (6)</summary>

- **Limestone**: Calcareous Rock
- **Dolomite**: Dolostone
- **Sandstone**: Arenite
- **Siltstone**: Fine Sandstone
- **Shale**: Clay Rock
- **Mudstone**: Claystone
</details>

<details>
<summary>Metamorphic Rocks (4)</summary>

- **Quartzite**: Metamorphosed Sandstone
- **Gneiss**: Banded Metamorphic
- **Schist**: Foliated Metamorphic
- **Slate**: Metamorphosed Shale
</details>

<details>
<summary>Ores & Minerals (12)</summary>

- **Iron Ore (Hematite)**: Fe₂O₃ Ore
- **Copper Ore (Chalcopyrite)**: CuFeS₂ Ore
- **Gold Ore (Quartz Hosted)**: Au Quartz Vein
- **Nickel Ore (Pentlandite)**: (Fe,Ni)₉S₈ Ore
- **Coal**: Bituminous Coal
- **Bauxite**: Aluminum Ore
- **Zinc Ore (Sphalerite)**: ZnS Ore
- **Lead Ore (Galena)**: PbS Ore
- **Uranium Ore (Uraninite)**: UO₂ Ore
- **Silver Ore (Argentite)**: Ag₂S Ore
- **Phosphate Rock**: Apatite Ore
- **Potash**: Sylvite Ore
- **Salt (Halite)**: Rock Salt
</details>

### In-Situ Strength Calculations

**Purpose**: Calculate field-adjusted strengths accounting for rock mass conditions

**Requirements**:
- ✅ Young's Modulus (from calculations)
- ✅ Bulk Modulus (from calculations)
- ✅ Poisson's Ratio (from calculations)
- ✅ Fracture Index (from calculations)
- ✅ RMR (user input)
- ✅ RQD (user input)
- ✅ JRC (user input)
- ✅ Static Tensile OR Dynamic Tensile
- ✅ Static Compressive OR Dynamic Compressive

**Automatic Calculation**:
- Triggers automatically after wave velocity or modulus calculations
- Updates whenever any dependent parameter changes
- Uses default values for missing RMR/RQD/JRC (50/50/10) if not provided

**Fallback Logic**:
```
IF Static Tensile exists:
	Use Static Tensile
ELSE IF Dynamic Tensile exists:
	Estimate Static = Dynamic × √(DF_PP + DF_PT) / e^(1-ν)
	Use Estimated Static
ELSE:
	Clear In-Situ Tensile field
```

**Example Calculation**:
```
Given:
  Static Tensile: 9 MPa
  Fracture Index: 0.25
  Poisson's Ratio: 0.25
  RMR: 85
  RQD: 95
  JRC: 10
  Young's Modulus: 60 GPa
  Bulk Modulus: 40 GPa

Calculated:
  Break Rate = (1-0.25)/(1+0.25) = 0.6
  Elasticity Index = 60/40 = 1.5

  In-Situ Tensile = 9 × e^((1-0.25)×0.6/100) × 
					√((85×95)/(100×100)) × (10/20) × 
					log₁₀(1.5+1)
				  = 9 × 1.0045 × 0.898 × 0.5 × 0.398
				  ≈ 1.62 MPa
```

### Validation & Error Checking

**Real-Time Validation**:

1. **Input Range Checks**
   ```
   Young's Modulus: 10-120 GPa
   ⚠️ Warning if outside range

   Poisson's Ratio: 0.04-0.50
   ⚠️ Warning if outside range

   Density: 1500-4800 kg/m³
   ⚠️ Warning if outside range
   ```

2. **Physical Consistency**
   ```
   Vp > Vs (always required)
   ❌ Error if Vp ≤ Vs

   Poisson's ratio: 0 < ν < 0.5
   ❌ Error if ν ≥ 0.5 (incompressible)
   ```

3. **Crack Velocity Validation**
   ```
   V_crack = 0.38 × Vs

   IF V_crack < 0.9 × Vs:
	   Display in BLACK (normal)

   ELSE IF 0.9×Vs ≤ V_crack < Vs:
	   Display in ORANGE (warning)
	   ⚠️ "Crack velocity is approaching S-wave velocity"

   ELSE IF V_crack ≥ Vs:
	   Display in RED (error)
	   ❌ "Crack velocity exceeds S-wave velocity - physically impossible"
   ```

**Color Coding System**:

| Color | Meaning | Action Required |
|-------|---------|-----------------|
| **Black** | Normal value | None |
| **Orange** | Warning | Review value, may be acceptable |
| **Red** | Error | Correct input or check calculations |
| **Red Bold** | Unsaved change | Save or discard changes |

---

## Troubleshooting

### Common Issues

#### 1. "Required Fields Missing" Error

**Problem**: Cannot save record  
**Error Message**: "The following required fields must be filled in: RMR, RQD, JRC"

**Solution**:
1. Enter RMR value (0-100)
2. Enter RQD value (0-100)
3. Enter JRC value (0-20)
4. Click [Add] again

**Why**: These rock mass parameters are required for in-situ strength calculations

---

#### 2. "Calculated Value Outside Expected Range"

**Problem**: Warning message after calculation  
**Example**: "Calculated P-wave velocity (8500 m/s) is outside expected range (2000-7300 m/s)"

**Solutions**:
- ✅ **Review input values**: Check Young's Modulus, Poisson's Ratio, Density
- ✅ **Verify units**: Ensure GPa, not Pa; kg/m³, not g/cm³
- ✅ **Check rock type**: Some ores have higher velocities
- ✅ **Accept if reasonable**: Click OK to proceed if values are correct for your material

---

#### 3. Excel Export Not Working

**Problem**: Excel doesn't open or error occurs

**Solutions**:

**A. Microsoft Excel Not Installed**
```
❌ "Excel not installed or not accessible"

Solution: Install Microsoft Office with Excel
```

**B. Excel Already Open with Unsaved Changes**
```
⚠️ Excel has unsaved changes

Solution: 
1. Save or close current Excel workbook
2. Try export again
```

**C. Insufficient Permissions**
```
❌ "Cannot create Excel instance"

Solution:
1. Run application as Administrator
2. Check Excel COM registration
```

---

#### 4. Help Files Not Found

**Problem**: Clicking Help button shows error  
**Error**: "Help File Not Found"

**Solutions**:

**A. Help folder missing**
```
Expected Location:
C:\Program Files (x86)\AEGIS Rock Properties Database\Help\index.htm

Solution:
1. Reinstall application
2. Or manually copy Help folder from installation source
```

**B. Browser not associated**
```
⚠️ "No default program is associated with HTML files"

Solution:
1. Right-click any .htm file
2. Open With → Choose Another App
3. Select web browser (Chrome, Edge, Firefox)
4. Check "Always use this app"
```

---

#### 5. Database Errors

**Problem**: "Database helper is not initialized"

**Solution**:
1. Check application has write permission in installation folder
2. Manually create `RockOreProperties.db` by copying template
3. Restart application

**Problem**: "Duplicate record detected"

**Solution**:
- Choose different rock name, or
- Click [Yes] to add anyway (creates duplicate with different ID)

**Problem**: Changes not saving

**Solution**:
1. Verify record is selected in dropdown
2. Ensure required fields are filled
3. Check for validation errors
4. Click [Update], not [Add]

---

#### 6. Calculation Issues

**Problem**: In-Situ strengths not calculating

**Checklist**:
- ✅ RMR, RQD, JRC filled in?
- ✅ Static OR Dynamic strengths entered?
- ✅ Calculations performed (E, ν, K, etc. populated)?
- ✅ Fracture Index calculated?

**Solution**: Perform wave velocity or modulus calculation to trigger in-situ calculations

---

#### 7. Performance Issues

**Problem**: Application slow or freezing

**Solutions**:
- Close unnecessary applications
- Close Excel if multiple workbooks open
- Compact database (delete old records)
- Check available disk space

---

### Error Messages Reference

| Error Code | Message | Cause | Solution |
|------------|---------|-------|----------|
| **VAL-001** | "Required Fields Missing" | RMR/RQD/JRC empty | Fill in all three fields |
| **VAL-002** | "Invalid numeric value" | Non-numeric input | Enter valid number |
| **VAL-003** | "Value outside expected range" | Input exceeds limits | Check input and units |
| **DB-001** | "Database not initialized" | Missing database file | Restart application |
| **DB-002** | "Duplicate record detected" | Name already exists | Use different name |
| **CALC-001** | "Vp must be greater than Vs" | Invalid velocities | Check input values |
| **CALC-002** | "Poisson's ratio invalid" | ν ≥ 0.5 | Review inputs |
| **EXP-001** | "Excel not installed" | Missing MS Office | Install Excel |
| **EXP-002** | "Cannot create Excel instance" | COM error | Run as Admin |
| **HELP-001** | "Help file not found" | Missing Help folder | Reinstall application |

---

# PART II: TECHNICAL REFERENCE

## Calculation Formulas

### Wave Velocity Calculations

#### Forward Calculation: E, ν → Vp, Vs

**S-Wave Velocity**:
```
	   ___________
	  /     E
Vs = / ─────────────
	√  2ρ(1 + ν)

where:
  E  = Young's Modulus (Pa)
  ρ  = Density (kg/m³)
  ν  = Poisson's Ratio (dimensionless)
```

**P-Wave Velocity**:
```
	   ____________________
	  /    E(1 - ν)
Vp = / ─────────────────────
	√  ρ(1 + ν)(1 - 2ν)
```

**Vp/Vs Ratio**:
```
Vp       _______________
── =    /  2(1 - ν)
Vs    √   ────────────
		  (1 - 2ν)

Typical ranges:
  Vp/Vs = 1.4-1.6 for granite
  Vp/Vs = 1.7-1.9 for limestone
  Vp/Vs = 2.0-2.5 for soft rocks
```

#### Inverse Calculation: Vp, Vs → E, ν

**Poisson's Ratio**:
```
	 Vp² - 2Vs²
ν = ─────────────
	2(Vp² - Vs²)

Note: Requires Vp > Vs (always)
```

**Shear Modulus**:
```
μ = ρVs²  (in Pa)

Convert to GPa:
μ(GPa) = ρVs² / 10⁹
```

**Young's Modulus**:
```
E = 2μ(1 + ν)

In GPa:
E(GPa) = 2μ(GPa)(1 + ν)
```

**Bulk Modulus**:
```
	 E
K = ────────
	3(1 - 2ν)

Note: Undefined if ν → 0.5 (incompressible)
```

### Elastic Moduli Relationships

**Lamé's First Parameter**:
```
	  Eν
λ = ────────────────
	(1 + ν)(1 - 2ν)

Interpretation:
  λ relates to volumetric deformation
```

**P-Wave Modulus**:
```
M = λ + 2μ

Also:
M = K + (4/3)μ

Relationship to Vp:
Vp = √(M/ρ)
```

**Shear Modulus (alternative)**:
```
	 E
μ = ───────
	2(1 + ν)

Also known as G (shear modulus)
```

### Fracture Index

**Formula**:
```
	 3K - E
FI = ────────
	 3K + E

where:
  K = Bulk Modulus
  E = Young's Modulus
```

**Interpretation**:

| FI Range | Rock Behavior | Typical Rocks |
|----------|---------------|---------------|
| FI < 0.2 | Brittle | Quartzite, fresh basalt |
| 0.2 ≤ FI < 0.4 | Moderately brittle | Granite, limestone |
| 0.4 ≤ FI < 0.6 | Transitional | Sandstone, schist |
| FI ≥ 0.6 | Ductile | Shale, salt, coal |

**Physical Meaning**:
- FI → 0: Material resists volumetric strain (brittle)
- FI → 1: Material allows volumetric strain (ductile)
- Related to Poisson effect and compressibility

### Decay Factors

**Poisson Decay Factor (DF_PP)**:
```
		   e^(1-ν)
DF_PP = ──────────
		 e^(1+ν)

Range: ~0.13 to ~0.75
```

**Fracture Decay Factor (DF_PT)**:
```
		 1 - FI
DF_PT = ────────
		 1 + FI

Range: 0 to 1
```

### Dynamic Strength Calculations

#### Dynamic Tensile Strength

**Formula**:
```
						  e^(1-ν)
DTS = Static_Tensile × ──────────────────
						√(DF_PP + DF_PT)

Expanded:
						  e^(1-ν)
DTS = Static_Tensile × ─────────────────────────────
						___________________________
					   /  e^(1-ν)     1 - FI
					  √   ─────── + ───────
						  e^(1+ν)    1 + FI
```

**Typical Ratio**:
```
DTS / Static ≈ 1.5 to 2.5

Interpretation:
  Dynamic loading increases apparent strength
  due to inertial effects and strain rate
```

#### Dynamic Compressive Strength

**Formula**:
```
								e^(1-ν_dyn)
DCS = Static_Compressive × ──────────────────────
							√(DF_PP + DF_PT)

Note: Uses Dynamic Poisson's Ratio (ν_dyn)
	  from wave velocity measurements
```

**Typical Ratio**:
```
DCS / Static ≈ 1.6 to 2.8

Higher ratio than tensile due to:
  - Friction effects
  - Confinement
  - Crack closure under compression
```

### In-Situ Strength Calculations

#### Break Rate

**Formula**:
```
	   1 - FI
BR = ─────────
	   1 + ν

Range: ~0.3 to ~1.5

Physical meaning:
  - Relates fracture tendency to Poisson effect
  - Higher BR = more fracture-prone
```

#### Elasticity Index

**Formula**:
```
	 E
EI = ───
	 K

Range: ~1.5 to ~3.0

Interpretation:
  EI = 1.5  → High compressibility
  EI = 2.25 → Typical
  EI = 3.0  → Low compressibility
```

#### In-Situ Dynamic Tensile Strength

**Complete Formula**:
```
InSitu_Tensile = Static_Tensile × 
				 e^((1-ν)×BR/100) × 
				 _______________
				√ (RMR × RQD)      JRC
				  ───────────  × ─────  × log₁₀(EI + 1)
				   (100 × 100)     20
```

**Components**:

1. **Base Strength**: Static_Tensile
2. **Rate Effect**: e^((1-ν)×BR/100)
3. **Rock Mass Quality**: √((RMR×RQD)/10000)
4. **Joint Roughness**: JRC/20
5. **Elasticity Effect**: log₁₀(EI+1)

**Typical Ratio**:
```
InSitu / Static ≈ 0.4 to 0.8

Reduction due to:
  - Rock mass discontinuities
  - Weathering effects
  - Scale effects
```

#### In-Situ Dynamic Compressive Strength

**Complete Formula**:
```
InSitu_Compressive = Static_Compressive × 
					 e^((1-ν)×BR/100) × 
					 _______________
					√ (RMR × RQD)        JRC
					  ───────────  × (1 + ────) × log₁₀(EI + 10)
					   (100 × 100)        20
```

**Difference from Tensile**:
- Uses (1 + JRC/20) instead of (JRC/20)
  → Joints have less effect in compression
- Uses log₁₀(EI + 10) instead of log₁₀(EI + 1)
  → Different elasticity scaling

**Typical Ratio**:
```
InSitu / Static ≈ 0.5 to 0.9

Better preservation than tensile due to:
  - Joint closure under compression
  - Friction mobilization
```

### In-Situ Crack Velocity

**Formula**:
```
V_crack = 0.38 × Vs

Rayleigh wave velocity approximation
```

**Validation Logic**:
```
IF V_crack < 0.9 × Vs:
	Status = NORMAL (black)

ELSE IF 0.9×Vs ≤ V_crack < Vs:
	Status = WARNING (orange)
	Message = "Approaching S-wave velocity"

ELSE:
	Status = ERROR (red)
	Message = "Exceeds S-wave velocity - impossible"
```

**Physical Constraints**:
```
Crack propagation velocity cannot exceed
elastic wave velocity in the medium.

Theoretical limits:
  V_crack ≤ 0.577 × Vp  (Longitudinal limit)
  V_crack ≤ 0.934 × Vs  (Shear limit)
  V_crack ≤ VR          (Rayleigh limit)

where VR ≈ 0.92×Vs for most rocks
```

### Travel Time Calculations

**Single Trip Time**:
```
		 Distance
t_single = ─────────
		   Velocity

For P-wave: t_P = D / Vp
For S-wave: t_S = D / Vs
```

**Round Trip Time**:
```
			 2 × Distance
t_roundtrip = ────────────
			   Velocity

For P-wave: t_P_RT = 2D / Vp
For S-wave: t_S_RT = 2D / Vs
```

**Example**:
```
Given:
  Distance = 10 m
  Vp = 5000 m/s
  Vs = 3000 m/s

P-wave single trip = 10/5000 = 0.002 s = 2 ms
P-wave round trip = 20/5000 = 0.004 s = 4 ms
S-wave single trip = 10/3000 = 0.00333 s = 3.33 ms
S-wave round trip = 20/3000 = 0.00667 s = 6.67 ms
```

---

## Database Reference

### Table Structure

**Table Name**: `RockData`

**Schema**:
```sql
CREATE TABLE IF NOT EXISTS RockData (
	Id INTEGER PRIMARY KEY AUTOINCREMENT,
	RockName TEXT NOT NULL,
	Alias TEXT,
	RockType TEXT,
	InformationSource TEXT,
	RMR REAL,
	RQD REAL,
	JRC REAL,
	Porosity REAL,
	GeologyDensity REAL,
	DynamicYoungsModulus REAL,
	DynamicPoissonsRatio REAL,
	DynamicBulkModulus REAL,
	DynamicShearModulus REAL,
	DynamicPWaveVelocity REAL,
	DynamicSWaveVelocity REAL,
	StaticTensile REAL,
	StaticCompressive REAL,
	DynamicTensile REAL,
	DynamicCompressive REAL,
	InSituTensile REAL,
	InSituCompressive REAL,
	FractureIndex REAL,
	InSituCrackVelocity REAL,
	BreakRate REAL,
	ElasticityIndex REAL,
	DateCreated TEXT NOT NULL,
	DateModified TEXT NOT NULL
);
```

### Column Specifications

| Column | Data Type | Constraints | Units | Range | Description |
|--------|-----------|-------------|-------|-------|-------------|
| **Id** | INTEGER | PRIMARY KEY, AUTO INCREMENT | - | 1+ | Unique identifier |
| **RockName** | TEXT | NOT NULL | - | - | Rock/ore name (UPPERCASE) |
| **Alias** | TEXT | NULLABLE | - | - | Alternative name |
| **RockType** | TEXT | NULLABLE | - | - | Classification |
| **InformationSource** | TEXT | NULLABLE | - | - | Data provenance |
| **RMR** | REAL | NULLABLE | - | 0-100 | Rock Mass Rating |
| **RQD** | REAL | NULLABLE | % | 0-100 | Rock Quality Designation |
| **JRC** | REAL | NULLABLE | - | 0-20 | Joint Roughness Coefficient |
| **Porosity** | REAL | NULLABLE | % | 0-50 | Porosity |
| **GeologyDensity** | REAL | NULLABLE | kg/m³ | 1000-8000 | Bulk density |
| **DynamicYoungsModulus** | REAL | NULLABLE | GPa | 10-120 | Young's modulus |
| **DynamicPoissonsRatio** | REAL | NULLABLE | - | 0.04-0.50 | Poisson's ratio |
| **DynamicBulkModulus** | REAL | NULLABLE | GPa | 5-80 | Bulk modulus |
| **DynamicShearModulus** | REAL | NULLABLE | GPa | 5-60 | Shear modulus |
| **DynamicPWaveVelocity** | REAL | NULLABLE | m/s | 2000-7300 | P-wave velocity |
| **DynamicSWaveVelocity** | REAL | NULLABLE | m/s | 1000-5500 | S-wave velocity |
| **StaticTensile** | REAL | NULLABLE | MPa | 0.5-20 | Static tensile strength |
| **StaticCompressive** | REAL | NULLABLE | MPa | 5-350 | Static compressive strength |
| **DynamicTensile** | REAL | NULLABLE | MPa | 1-35 | Dynamic tensile strength |
| **DynamicCompressive** | REAL | NULLABLE | MPa | 10-500 | Dynamic compressive strength |
| **InSituTensile** | REAL | NULLABLE | MPa | 0.2-15 | In-situ tensile strength |
| **InSituCompressive** | REAL | NULLABLE | MPa | 5-300 | In-situ compressive strength |
| **FractureIndex** | REAL | NULLABLE | - | 0-1 | Fracture index |
| **InSituCrackVelocity** | REAL | NULLABLE | m/s | 400-2000 | Crack propagation velocity |
| **BreakRate** | REAL | NULLABLE | - | 0-2 | Break rate parameter |
| **ElasticityIndex** | REAL | NULLABLE | - | 1-4 | E/K ratio |
| **DateCreated** | TEXT | NOT NULL | - | - | ISO 8601 timestamp |
| **DateModified** | TEXT | NOT NULL | - | - | ISO 8601 timestamp |

### Database Operations

#### Create (INSERT)

**SQL**:
```sql
INSERT INTO RockData (
	RockName, Alias, RockType, InformationSource,
	RMR, RQD, JRC, Porosity, GeologyDensity,
	DynamicYoungsModulus, DynamicPoissonsRatio,
	DynamicBulkModulus, DynamicShearModulus,
	DynamicPWaveVelocity, DynamicSWaveVelocity,
	StaticTensile, StaticCompressive,
	DynamicTensile, DynamicCompressive,
	InSituTensile, InSituCompressive,
	FractureIndex, InSituCrackVelocity,
	BreakRate, ElasticityIndex,
	DateCreated, DateModified
) VALUES (
	@RockName, @Alias, @RockType, @InformationSource,
	@RMR, @RQD, @JRC, @Porosity, @GeologyDensity,
	@DynamicYoungsModulus, @DynamicPoissonsRatio,
	@DynamicBulkModulus, @DynamicShearModulus,
	@DynamicPWaveVelocity, @DynamicSWaveVelocity,
	@StaticTensile, @StaticCompressive,
	@DynamicTensile, @DynamicCompressive,
	@InSituTensile, @InSituCompressive,
	@FractureIndex, @InSituCrackVelocity,
	@BreakRate, @ElasticityIndex,
	@DateCreated, @DateModified
)
```

**C# Method**:
```csharp
public int AddRockData(RockData data)
{
	using (SQLiteConnection conn = new SQLiteConnection(connectionString))
	{
		conn.Open();
		using (SQLiteCommand cmd = new SQLiteCommand(insertQuery, conn))
		{
			AddParameters(cmd, data);
			cmd.ExecuteNonQuery();

			cmd.CommandText = "SELECT last_insert_rowid()";
			return Convert.ToInt32(cmd.ExecuteScalar());
		}
	}
}
```

#### Read (SELECT)

**Get All Records**:
```sql
SELECT * FROM RockData 
ORDER BY RockName ASC
```

**Get By ID**:
```sql
SELECT * FROM RockData 
WHERE Id = @Id
```

**Find Duplicates**:
```sql
SELECT * FROM RockData 
WHERE LOWER(RockName) = LOWER(@RockName) 
   OR (Alias IS NOT NULL AND LOWER(Alias) = LOWER(@Alias))
```

#### Update

**SQL**:
```sql
UPDATE RockData 
SET RockName = @RockName,
	Alias = @Alias,
	RockType = @RockType,
	InformationSource = @InformationSource,
	RMR = @RMR,
	RQD = @RQD,
	JRC = @JRC,
	/* ... all other fields ... */
	DateModified = @DateModified
WHERE Id = @Id
```

**Note**: DateCreated is NOT updated, only DateModified

#### Delete

**SQL**:
```sql
DELETE FROM RockData 
WHERE Id = @Id
```

**With Confirmation**:
```csharp
DialogResult result = MessageBox.Show(
	$"Are you sure you want to delete the record for {rockName}?",
	"Delete Record?",
	MessageBoxButtons.YesNo,
	MessageBoxIcon.Warning);

if (result == DialogResult.Yes)
{
	dbHelper.DeleteRockData(selectedId);
}
```

### Database File Management

**Location**:
```
Application Directory:
  C:\Program Files (x86)\AEGIS Rock Properties Database\RockOreProperties.db

User may also store in:
  - Application Data folder
  - Custom location (future enhancement)
```

**Template Database**:
```
RockOreProperties_Template.db

- Installed with application
- Contains empty schema
- Used for database initialization
- Can be used to reset database
```

**Backup Strategy**:
```
Manual Backup:
1. Close application
2. Copy RockOreProperties.db to backup location
3. Rename with date: RockOreProperties_YYYY-MM-DD.db

Restore:
1. Close application
2. Replace current .db file with backup
3. Restart application
```

---

## API Documentation

### DatabaseHelper Class

**Namespace**: `RockOrePropertiesDatabase`

#### Constructor

```csharp
public DatabaseHelper()
```

**Purpose**: Initializes database connection and creates table if not exists

**Example**:
```csharp
DatabaseHelper dbHelper = new DatabaseHelper();
```

#### Methods

##### AddRockData

```csharp
public int AddRockData(RockData data)
```

**Parameters**:
- `data`: RockData object with populated properties

**Returns**:
- `int`: ID of newly inserted record

**Exceptions**:
- `SQLiteException`: Database error

**Example**:
```csharp
RockData newRock = new RockData
{
	RockName = "GRANITE",
	RMR = 85,
	RQD = 95,
	JRC = 10,
	DateCreated = DateTime.Now,
	DateModified = DateTime.Now
};

int newId = dbHelper.AddRockData(newRock);
Console.WriteLine($"Record added with ID: {newId}");
```

##### UpdateRockData

```csharp
public void UpdateRockData(RockData data)
```

**Parameters**:
- `data`: RockData object with Id and updated properties

**Returns**: `void`

**Exceptions**:
- `SQLiteException`: Database error

**Example**:
```csharp
RockData rock = dbHelper.GetRockDataById(5);
rock.RMR = 90;
rock.DateModified = DateTime.Now;
dbHelper.UpdateRockData(rock);
```

##### DeleteRockData

```csharp
public void DeleteRockData(int id)
```

**Parameters**:
- `id`: Record ID to delete

**Returns**: `void`

**Exceptions**:
- `SQLiteException`: Database error

**Example**:
```csharp
dbHelper.DeleteRockData(5);
```

##### GetAllRockData

```csharp
public List<RockData> GetAllRockData()
```

**Returns**:
- `List<RockData>`: All records ordered by RockName

**Exceptions**:
- `SQLiteException`: Database error

**Example**:
```csharp
List<RockData> allRocks = dbHelper.GetAllRockData();
foreach (var rock in allRocks)
{
	Console.WriteLine(rock.RockName);
}
```

##### GetRockDataById

```csharp
public RockData GetRockDataById(int id)
```

**Parameters**:
- `id`: Record ID to retrieve

**Returns**:
- `RockData`: Record object, or `null` if not found

**Exceptions**:
- `SQLiteException`: Database error

**Example**:
```csharp
RockData rock = dbHelper.GetRockDataById(5);
if (rock != null)
{
	Console.WriteLine($"Found: {rock.RockName}");
}
```

##### FindDuplicates

```csharp
public List<RockData> FindDuplicates(string rockName, string alias)
```

**Parameters**:
- `rockName`: Rock name to search
- `alias`: Alias to search

**Returns**:
- `List<RockData>`: Records with matching name or alias (case-insensitive)

**Example**:
```csharp
List<RockData> dupes = dbHelper.FindDuplicates("GRANITE", "");
if (dupes.Count > 0)
{
	Console.WriteLine("Duplicates found:");
	foreach (var dupe in dupes)
	{
		Console.WriteLine($"  ID {dupe.Id}: {dupe.RockName}");
	}
}
```

### RockData Class

**Namespace**: `RockOrePropertiesDatabase`

#### Properties

```csharp
public class RockData
{
	// Identity
	public int Id { get; set; }
	public string RockName { get; set; }
	public string Alias { get; set; }
	public string RockType { get; set; }
	public string InformationSource { get; set; }

	// Geology
	public double? RMR { get; set; }
	public double? RQD { get; set; }
	public double? JRC { get; set; }
	public double? Porosity { get; set; }
	public double? GeologyDensity { get; set; }

	// Dynamic Properties
	public double? DynamicYoungsModulus { get; set; }
	public double? DynamicPoissonsRatio { get; set; }
	public double? DynamicBulkModulus { get; set; }
	public double? DynamicShearModulus { get; set; }
	public double? DynamicPWaveVelocity { get; set; }
	public double? DynamicSWaveVelocity { get; set; }

	// Strengths
	public double? StaticTensile { get; set; }
	public double? StaticCompressive { get; set; }
	public double? DynamicTensile { get; set; }
	public double? DynamicCompressive { get; set; }
	public double? InSituTensile { get; set; }
	public double? InSituCompressive { get; set; }

	// Additional
	public double? FractureIndex { get; set; }
	public double? InSituCrackVelocity { get; set; }
	public double? BreakRate { get; set; }
	public double? ElasticityIndex { get; set; }

	// Metadata
	public DateTime DateCreated { get; set; }
	public DateTime DateModified { get; set; }
}
```

**Note**: All numeric properties use `double?` (nullable double) to allow NULL in database

#### Usage Example

```csharp
// Create new record
RockData granite = new RockData
{
	RockName = "GRANITE",
	Alias = "GRANITIC ROCK",
	RockType = "IGNEOUS",
	RMR = 85,
	RQD = 95,
	JRC = 10,
	GeologyDensity = 2650,
	DynamicYoungsModulus = 60,
	DynamicPoissonsRatio = 0.25,
	DateCreated = DateTime.Now,
	DateModified = DateTime.Now
};

// Save to database
int id = dbHelper.AddRockData(granite);

// Update record
granite.Id = id;
granite.RMR = 90;
granite.DateModified = DateTime.Now;
dbHelper.UpdateRockData(granite);

// Retrieve record
RockData loaded = dbHelper.GetRockDataById(id);
Console.WriteLine($"Loaded: {loaded.RockName}, RMR={loaded.RMR}");
```

### RockTypeEstimator Class

**Namespace**: `RockOrePropertiesDatabase`

#### EstimateRockType Method

```csharp
public static string EstimateRockType(string rockName)
```

**Purpose**: Fuzzy string matching to identify rock type

**Parameters**:
- `rockName`: User-entered rock name

**Returns**:
- `string`: Best matching rock type, or "Unknown"

**Algorithm**:
1. Calculate Levenshtein distance for each known rock type
2. Compute similarity percentage
3. Return best match if similarity ≥ 60%

**Example**:
```csharp
string input = "granit";  // User typo
string detected = RockTypeEstimator.EstimateRockType(input);
// Returns: "Granite" (87% match)

string input2 = "basaltrock";
string detected2 = RockTypeEstimator.EstimateRockType(input2);
// Returns: "Basalt" (75% match)

string input3 = "xyz123";
string detected3 = RockTypeEstimator.EstimateRockType(input3);
// Returns: "Unknown" (no match above 60%)
```

---

# PART III: ADMINISTRATION

## Installation & Deployment

### System Requirements

**Minimum**:
- Windows 7 SP1 or later
- .NET Framework 4.7.2
- 512 MB RAM
- 50 MB disk space
- 1024x768 display resolution

**Recommended**:
- Windows 10/11
- .NET Framework 4.8
- 1 GB RAM
- 100 MB disk space
- 1920x1080 display resolution
- Microsoft Office (for Excel export)

### Installation Steps

#### End-User Installation

1. **Download Installer**
   ```
   File: RockOrePropertiesDatabase_Setup.exe
   Size: ~15-20 MB
   ```

2. **Run Installer**
   - Double-click setup file
   - If previous version detected, auto-uninstalls first
   - UAC prompt: Click "Yes"

3. **Installation Wizard**
   ```
   Welcome Screen → Click [Next]
   License Agreement → Accept and [Next]
   Install Location → Default: C:\Program Files (x86)\AEGIS Rock Properties Database\
   Start Menu Folder → Default: AEGIS Rock Properties Database
   Additional Tasks:
	 ☑ Create desktop icon
	 ☑ Launch application after installation
   Click [Install]
   ```

4. **Completion**
   ```
   Installation complete!
   ☑ Launch AEGIS Rock Properties Database
   Click [Finish]
   ```

#### Administrator Installation (Multiple Machines)

**Method 1: Silent Install**
```powershell
RockOrePropertiesDatabase_Setup.exe /SILENT
```

**Method 2: Very Silent Install**
```powershell
RockOrePropertiesDatabase_Setup.exe /VERYSILENT /NORESTART
```

**Method 3: Group Policy Deployment**
1. Create MSI wrapper (using Inno Setup MSI addon)
2. Deploy via Group Policy Software Installation
3. Assign to computers or users

**Method 4: Network Install**
```powershell
# Copy installer to network share
\\server\software\AEGIS\RockOrePropertiesDatabase_Setup.exe

# Execute from network
\\server\software\AEGIS\RockOrePropertiesDatabase_Setup.exe /SILENT /DIR="C:\Program Files (x86)\AEGIS"
```

### Uninstallation

#### Method 1: Windows Settings
```
Settings → Apps → Apps & features
Search: AEGIS
Click: AEGIS Rock Properties Database
Click: Uninstall
```

#### Method 2: Control Panel
```
Control Panel → Programs → Programs and Features
Select: AEGIS Rock Properties Database
Click: Uninstall
```

#### Method 3: Silent Uninstall
```powershell
# Find uninstall string in registry
$uninstallPath = Get-ItemProperty "HKLM:\Software\Microsoft\Windows\CurrentVersion\Uninstall\*" | 
	Where-Object DisplayName -like "*AEGIS*" | 
	Select-Object -ExpandProperty UninstallString

# Execute silent uninstall
& $uninstallPath /SILENT
```

### Upgrade Procedure

**Automatic** (Recommended):
1. Run new installer
2. Old version auto-detected and removed
3. New version installed
4. Database preserved (not deleted)
5. Settings migrate automatically

**Manual**:
1. Export/backup existing database
2. Uninstall old version
3. Install new version
4. Verify database accessible

---

## Configuration

### Application Settings

**Location**: `RockOrePropertiesDatabase.exe.config`

#### Database Connection

```xml
<connectionStrings>
  <add name="RockDatabase" 
	   connectionString="Data Source=RockOreProperties.db;Version=3;" 
	   providerName="System.Data.SQLite" />
</connectionStrings>
```

**Modify Database Location**:
```xml
connectionString="Data Source=C:\Data\RockOreProperties.db;Version=3;"
```

#### Application Settings

```xml
<appSettings>
  <add key="DefaultDensity" value="2700" />
  <add key="DefaultDistance" value="1.0" />
  <add key="AutoSaveInterval" value="300000" />  <!-- 5 minutes in milliseconds -->
  <add key="EnableAutoCalculations" value="true" />
</appSettings>
```

### User Preferences

**Stored in**: Registry (future) or local config file

**Settings**:
- Last used export path
- Default calculation method
- Grid display preferences
- Help system language

---

## Maintenance

### Database Maintenance

#### Compact Database

**PowerShell Script**:
```powershell
# Close application first!

# Load SQLite assembly
Add-Type -Path "System.Data.SQLite.dll"

# Compact database
$conn = New-Object System.Data.SQLite.SQLiteConnection
$conn.ConnectionString = "Data Source=RockOreProperties.db"
$conn.Open()

$cmd = $conn.CreateCommand()
$cmd.CommandText = "VACUUM"
$cmd.ExecuteNonQuery()

$conn.Close()

Write-Host "Database compacted successfully"
```

#### Check Database Integrity

```sql
PRAGMA integrity_check;
```

**PowerShell**:
```powershell
$conn = New-Object System.Data.SQLite.SQLiteConnection
$conn.ConnectionString = "Data Source=RockOreProperties.db"
$conn.Open()

$cmd = $conn.CreateCommand()
$cmd.CommandText = "PRAGMA integrity_check"
$result = $cmd.ExecuteScalar()

if ($result -eq "ok") {
	Write-Host "Database integrity OK" -ForegroundColor Green
} else {
	Write-Host "Database corruption detected: $result" -ForegroundColor Red
}

$conn.Close()
```

#### Repair Corrupted Database

```powershell
# 1. Backup current database
Copy-Item "RockOreProperties.db" "RockOreProperties_backup_$(Get-Date -Format 'yyyyMMdd_HHmmss').db"

# 2. Dump to SQL
sqlite3 RockOreProperties.db .dump > dump.sql

# 3. Create new database
sqlite3 RockOreProperties_new.db < dump.sql

# 4. Verify new database
sqlite3 RockOreProperties_new.db "PRAGMA integrity_check"

# 5. Replace old database
Move-Item "RockOreProperties.db" "RockOreProperties_old.db"
Move-Item "RockOreProperties_new.db" "RockOreProperties.db"
```

### Log Management

**Future Enhancement**: Application logging

**Planned Log Location**:
```
%APPDATA%\AEGIS Rock Properties Database\Logs\
```

**Planned Log Files**:
- `Application_YYYY-MM-DD.log`: General application events
- `Errors_YYYY-MM-DD.log`: Error and exception details
- `Database_YYYY-MM-DD.log`: Database operations

### Performance Optimization

#### Slow Application Startup

**Causes**:
- Large database file
- Disk I/O issues
- Network drive location

**Solutions**:
```powershell
# Move database to local drive
$sourcePath = "\\network\share\RockOreProperties.db"
$localPath = "C:\Data\RockOreProperties.db"
Copy-Item $sourcePath $localPath

# Update config file
# connectionString="Data Source=C:\Data\RockOreProperties.db;Version=3;"
```

#### Slow Excel Export

**Causes**:
- Multiple Excel instances
- Large datasets
- COM automation overhead

**Solutions**:
- Close unnecessary Excel workbooks
- Export smaller subsets of data
- Use batch export (future feature)

---

## Backup & Recovery

### Manual Backup

#### Daily Backup Script

```powershell
# DailyBackup.ps1

$sourceDb = "C:\Program Files (x86)\AEGIS Rock Properties Database\RockOreProperties.db"
$backupDir = "C:\Backups\AEGIS"
$timestamp = Get-Date -Format "yyyyMMdd_HHmmss"
$backupFile = "$backupDir\RockOreProperties_$timestamp.db"

# Create backup directory if not exists
if (!(Test-Path $backupDir)) {
	New-Item -ItemType Directory -Path $backupDir
}

# Copy database
Copy-Item $sourceDb $backupFile

Write-Host "Backup created: $backupFile"

# Keep only last 30 days
Get-ChildItem $backupDir -Filter "RockOreProperties_*.db" | 
	Where-Object { $_.LastWriteTime -lt (Get-Date).AddDays(-30) } | 
	Remove-Item

Write-Host "Old backups cleaned up"
```

#### Schedule Backup Task

```powershell
# Create scheduled task
$action = New-ScheduledTaskAction -Execute "PowerShell.exe" -Argument "-File C:\Scripts\DailyBackup.ps1"
$trigger = New-ScheduledTaskTrigger -Daily -At 2am
$principal = New-ScheduledTaskPrincipal -UserId "SYSTEM" -LogonType ServiceAccount -RunLevel Highest
$settings = New-ScheduledTaskSettingsSet -AllowStartIfOnBatteries -DontStopIfGoingOnBatteries

Register-ScheduledTask -TaskName "AEGIS Database Backup" -Action $action -Trigger $trigger -Principal $principal -Settings $settings
```

### Automated Backup

**Future Enhancement**: Built-in backup feature

**Planned Features**:
- Auto-backup on application close
- Configurable backup interval
- Cloud sync option (OneDrive, Dropbox)
- Versioned backups

### Recovery Procedures

#### Restore from Backup

```powershell
# 1. Close application

# 2. Locate backup file
$backupFile = "C:\Backups\AEGIS\RockOreProperties_20260115_140000.db"

# 3. Replace current database
$currentDb = "C:\Program Files (x86)\AEGIS Rock Properties Database\RockOreProperties.db"
Copy-Item $backupFile $currentDb -Force

# 4. Restart application

Write-Host "Database restored from backup"
```

#### Export to SQL

```powershell
# Export database to SQL script
sqlite3 RockOreProperties.db .dump > RockOreProperties_export.sql

# Import to new database
sqlite3 RockOreProperties_new.db < RockOreProperties_export.sql
```

#### Export to CSV

```sql
-- Export all records to CSV
.mode csv
.output RockData_export.csv
SELECT * FROM RockData;
.output stdout
```

---

## Appendix A: Keyboard Shortcuts

| Shortcut | Action | Context |
|----------|--------|---------|
| **Ctrl+N** | New Record | Main form |
| **Ctrl+S** | Save/Update Record | Main form |
| **Ctrl+E** | Export to Excel | Main form |
| **F1** | Help | Anywhere (future) |
| **F5** | Refresh List | Main form |
| **Delete** | Delete Record | Main form |
| **Escape** | Cancel | Dialogs |
| **Enter** | OK / Accept | Dialogs |

---

## Appendix B: File Locations

| File/Folder | Location | Purpose |
|-------------|----------|---------|
| **Application** | `C:\Program Files (x86)\AEGIS Rock Properties Database\` | Installation directory |
| **Executable** | `RockOrePropertiesDatabase.exe` | Main application |
| **Database** | `RockOreProperties.db` | User data |
| **Template DB** | `RockOreProperties_Template.db` | Empty database schema |
| **Help System** | `Help\` folder | HTML help files |
| **Icon** | `AEGIS.ico` | Application icon |
| **License** | `LICENSE.txt` | License agreement |
| **Backups** | User-defined | Database backups |

---

## Appendix C: Support Resources

### Documentation
- **User Guide**: This manual
- **Help System**: Built-in HTML help (F1 or Help button)
- **Formula Reference**: Help → Calculation Formulas

### Online Resources
- **GitHub Repository**: [Link to repo]
- **Issue Tracker**: [GitHub Issues]
- **Release Notes**: [GitHub Releases]

### Contact
- **Email**: [Support email]
- **Website**: [Project website]

---

## Appendix D: Version History

### Version 2.1.0 (January 2026)
- Expanded rock database to 26 types
- Added static strengths and aliases
- Validation for RMR, RQD, JRC
- Rock Properties Range Selector
- Corrected Young's Modulus calculation
- In-situ calculations with fallback logic

### Version 2.0.0 (May 2026)
- Complete Help System
- Professional Installer
- Excel Multi-Tab Export
- AI Rock Type Estimation
- In-Situ Strength Calculations
- Fracture Index Correction

### Version 1.0.0 (Early 2026)
- Initial release
- Basic calculations
- SQLite database
- Simple Excel export

---

**End of Manual**

**Document Version**: 1.0  
**Last Updated**: January 2026  
**Total Pages**: 100+

For the latest version of this manual, visit the GitHub repository or check the Help system within the application.
