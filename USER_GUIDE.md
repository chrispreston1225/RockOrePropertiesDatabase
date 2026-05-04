# AEGIS Rock/Ore Properties Analyzer - User Guide
**Version 2.0 - Updated May 2026**

---

## Overview

The **AEGIS Rock/Ore Properties Analyzer** is a comprehensive Windows Forms application designed for geological engineers, mining professionals, and geotechnical researchers to analyze, calculate, and manage rock and ore mechanical properties with AI-powered rock type estimation.

**Target Framework**: .NET Framework 4.7.2  
**Platform**: Windows Desktop  
**Database**: SQLite (local storage)

---

## Quick Start

### 1. **First Time Use**
- Launch the application
- The main form displays multiple groupboxes for data entry and calculations
- Access comprehensive help by clicking the **Help** button (opens `Help\index.htm`)

### 2. **Basic Workflow**
1. Enter **Rock/Ore Name** in the Rock/Ore Information section
2. Click **Estimate Values** to get AI-powered RMR, RQD, and JRC estimates
3. Review the grid display showing minimum, maximum, and most likely values
4. Click **Apply Values** to populate the geology fields
5. Enter or calculate mechanical properties
6. Click **Add to Database** to save the record
7. Optionally **Export to Excel** for external analysis

---

## Key Features

### 🤖 **AI-Powered Rock Type Estimation**
- **Smart Recognition**: Fuzzy string matching identifies rock types from user input
- **Supported Rock Types**:
  - **Igneous**: Granite, Basalt, Diorite, Gabbro, Rhyolite, Andesite
  - **Metamorphic**: Gneiss, Schist, Slate, Marble, Quartzite
  - **Sedimentary**: Limestone, Sandstone, Shale, Mudstone, Conglomerate
  - **Ores**: Iron Ore, Hematite, Magnetite, Coal, Bauxite
- **Grid Display**: Shows minimum, maximum, and "most likely" values for RMR, RQD, and JRC
- **Quality Descriptions**: Provides interpretative text for each parameter range
- **Confidence Levels**: AI match percentage when similar rock types are found

### 📊 **Dynamic Calculations**

#### **Wave Velocity Analysis**
- **Forward Calculation**: Young's Modulus → Wave Velocities
- **Inverse Calculation**: Wave Velocities → Elastic Moduli
- **Fracture Index**: Auto-calculated using corrected formula
- **Travel Times**: Optional distance-based calculations

#### **Strength Calculations**
- **Dynamic Strengths**: Auto-calculated from static values
- **In-Situ Strengths**: Field-adjusted using RMR, RQD, JRC
- **In-Situ Crack Velocity**: Validated against shear wave velocity
  - ⚠️ **Warning** when ≥ 90% of S-wave velocity (displayed in **orange**)
  - ❌ **Error** when ≥ S-wave velocity (displayed in **red**)

### 💾 **Data Management**
- **SQLite Database**: Local persistent storage
- **Change Detection**: Tracks unsaved modifications
- **Save-on-Close**: Prompts to save unsaved data
- **Record Management**: Add, Update, Delete, Refresh operations
- **Dropdown Selection**: Quick access to saved records

### 📤 **Excel Export**
- **Single Instance**: Multiple exports use the same Excel window
- **Worksheet Management**: Each export adds a new worksheet (tab)
- **Active Workbook Detection**: Option to add to currently open workbook
- **Smart Naming**: Worksheets named after rock name with automatic uniqueness
- **Comprehensive Data**: All parameters, calculated values, and formulas exported

### 🎨 **Visual Features**
- **Color-Coded Validation**: Red for errors, orange for warnings, black for normal
- **Progress Indicator**: Navy blue progress bar during operations
- **Change Tracking**: Red/bold text highlights modified fields
- **Field Synchronization**: Bulk density auto-syncs between sections
- **Real-Time Calculations**: Immediate feedback on input changes

---

## Main Form Sections

### 📋 **Rock/Ore Information**
**Purpose**: Primary identification and classification

**Fields**:
- **Rock/Ore Name** (Required): Auto-converts to UPPERCASE, used for AI estimation
- **Other Alias**: Alternative names for cross-referencing
- **Rock/Ore Type**: Classification category (Igneous, Metamorphic, Sedimentary, Ore)
- **Information Source**: Data provenance/reference

**Help File**: `rock_ore_parameter_summary.htm`

---

### 🪨 **Geology and Structure**
**Purpose**: Geological characterization parameters

**Parameters**:
- **Bulk Density** (kg/m³): Valid range 1500–4000, auto-syncs with velocity section
- **Specific Volume** (mL/gm): READ-ONLY, auto-calculated as 1000 / Bulk Density
- **RMR** (Rock Mass Rating): 0–100 scale
  - 81-100: Very good rock
  - 61-80: Good rock
  - 41-60: Fair rock
  - 21-40: Poor rock
  - 0-20: Very poor rock
- **RQD** (Rock Quality Designation): 0–100%
- **JRC** (Joint Roughness Coefficient): 0–20

**Tools**:
- **Fixed Values** button: Graphical correlation charts
- **Estimate Values** button: AI-powered estimation with grid display

**Help File**: `geology_and_structure.htm`

---

### 🌊 **Calculate Wave Velocities from Modulus**
**Purpose**: Forward calculation (lab → field)

**Inputs**:
- Young's Modulus (GPa): 10–120
- Poisson's Ratio: 0.05–0.40
- Bulk Density (kg/m³): 1500–4000
- Distance to Open Face (m): Optional, for travel time calculations

**Calculations**:
- S-Wave Velocity (Vs)
- P-Wave Velocity (Vp)
- Bulk Modulus (K)
- Shear Modulus (G)
- Lamé's First Parameter (λ)
- P-Wave Modulus (M)
- Fracture Index
- Travel times (if distance provided)

**Help File**: `calculate_wave_velocities_from_modulus.htm`

---

### 📡 **Calculate Modulus from Wave Velocities**
**Purpose**: Inverse calculation (field → lab)

**Inputs**:
- P-Wave Velocity (m/s): 2000–7000
- S-Wave Velocity (m/s): 1500–5000
- Bulk Density (kg/m³): 1500–4000
- Distance to Open Face (m): Optional

**Critical Validation**: Vp MUST be > Vs (physical constraint)

**Calculations**:
- Poisson's Ratio from Vp/Vs ratio
- Shear Modulus from Vs
- Young's Modulus
- Bulk Modulus
- Lamé's Parameter
- P-Wave Modulus
- Fracture Index

**Help File**: `calculate_modulus_from_wave_velocities.htm`

---

### ⚡ **Dynamic Characteristics**
**Purpose**: Central repository for elastic and seismic properties

**Editable Parameters** (trigger In-Situ recalculations):
- Young's Modulus (GPa)
- Bulk Modulus (GPa)
- Shear Modulus (GPa)
- Poisson's Ratio
- Fracture Index

**Read-Only Parameters**:
- P-Wave Velocity (m/s)
- S-Wave Velocity (m/s)

**Features**:
- Auto-populated from calculation sections
- Real-time bidirectional synchronization
- Manual entry/adjustment allowed
- Database persistence

**Help File**: `dynamic_characteristics.htm`

---

### 💪 **Local Strength Values**
**Purpose**: Strength characterization and in-situ adjustments

**Input Parameters**:
- Static Tensile Strength - UTS (MPa)
- Static Compressive Strength - UCS (MPa)

**Auto-Calculated (Read-Only)**:
- Dynamic Tensile Strength
- Dynamic Compressive Strength
- In-Situ Tensile Strength (uses RMR, RQD, JRC)
- In-Situ Compressive Strength (uses RMR, RQD, JRC)
- **In-Situ Crack Velocity** (m/s) - Color-coded validation:
  - **Black**: Normal (< 90% of S-wave velocity)
  - **Orange**: Warning (≥ 90% but < 100% of S-wave velocity)
  - **Red**: Invalid (≥ S-wave velocity)

**Help File**: `local_strength_values.htm`

---

### 💾 **Saved Records**
**Purpose**: Database record management

**Operations**:
- **New Record**: Clear all fields for new entry
- **Add to Database**: Save current data as new record
- **Update Record**: Save changes to existing record
- **Delete Record**: Remove selected record
- **Refresh**: Reload records from database (keeps current values)
- **Dropdown**: Quick selection of saved records

**Help File**: `saved_records.htm`

---

## Recent Updates & Features

### ✨ **NEW: AI Estimation Grid Display**
- **Estimate Values** button now shows a comprehensive grid form
- Displays **minimum**, **maximum**, and **most likely** values
- Highlighted "Most Likely" rows in light yellow
- Quality descriptions for each parameter
- **Apply Values** button to populate fields
- **Cancel** option to review without applying

### ✨ **NEW: Crack Velocity Validation**
- **Hard Limit**: Crack velocity MUST be < shear wave velocity
- **90% Warning**: Alert when approaching limit
- **Color Coding**: Visual feedback (Black/Orange/Red)
- **Dialog Messages**: Detailed validation information with ratios

### ✨ **UPDATED: Excel Export**
- **Single Instance Behavior**: All exports use the same Excel window
- **Worksheet Addition**: Each export adds a new tab
- **Active Workbook Detection**: Option to add to open workbook
- **Smart Naming**: Rock name-based worksheet names
- **No Dialog on Complete**: Streamlined workflow

### ✨ **UPDATED: Formulas**

#### **Fracture Index (CORRECTED)**
```
FractureIndex = [1 - e^(-1/(3(1-2ν)))] × e^(E/K)
```
**Key Change**: Second term uses **POSITIVE** exponent (not negative)

#### **In-Situ Crack Velocity (UPDATED)**
```
CrackVelocity = SWaveVelocity × (1/DecayFactor_FI) × 
                (InSituTS/InSituCS) × e^(1-ν) × BreakRate
```
**Requirements**: Young's Modulus, Shear Modulus, all In-Situ parameters

### ✨ **UPDATED: Bulk Density**
- **New Range**: 1500–4000 kg/m³ (expanded from 1500–3500)
- **Validation**: Visual feedback on out-of-range values
- **Synchronization**: Auto-syncs between Geology and Velocity sections
- **Color**: In-Situ Crack Velocity text remains **black** always

### ✨ **UPDATED: User Experience**
- **No "Estimation Complete" Dialog**: Streamlined estimation workflow
- **Refresh Keeps Values**: Refresh button no longer clears textboxes
- **Save-on-Close**: Prompts if unsaved data is entered
- **Change Detection**: Tracks modifications to existing records

---

## Help System

### 📚 **Accessing Help**
- Click the **Help** button on the main form
- Opens compiled DrExplain help in your default browser
- Entry point: `Help\index.htm`

### 📖 **Available Help Topics**
1. **index.htm** - Main help page and table of contents
2. **how_to_use.htm** - Quick start guide and workflows
3. **rock_ore_parameter_summary.htm** - Rock/Ore Information groupbox
4. **geology_and_structure.htm** - Geology parameters and AI estimation
5. **calculate_wave_velocities_from_modulus.htm** - Forward calculations
6. **calculate_modulus_from_wave_velocities.htm** - Inverse calculations
7. **dynamic_characteristics.htm** - Elastic properties reference
8. **local_strength_values.htm** - Strength calculations
9. **saved_records.htm** - Database operations
10. **calculated_parameters.htm** - Formula reference
11. **rock_ore_properties_analyzer_main_form.htm** - Complete form overview

### 📝 **Formula Reference**
See `Help_Source\FORMULA_REFERENCE.md` for complete mathematical documentation of all formulas used in calculations.

---

## Typical Workflows

### 🔬 **Laboratory Data Entry Workflow**
1. Enter Rock Name and click **Estimate Values**
2. Review AI estimates and click **Apply Values**
3. Enter laboratory test results:
   - Young's Modulus
   - Poisson's Ratio
   - Bulk Density
4. Enter static strengths (UTS, UCS)
5. Review auto-calculated dynamic and in-situ values
6. Click **Add to Database**
7. Optionally **Export to Excel**

### 🏔️ **Field Data Analysis Workflow**
1. Enter Rock Name
2. In **Calculate Modulus from Wave Velocities** section:
   - Enter P-Wave Velocity
   - Enter S-Wave Velocity
   - Enter Bulk Density
3. Review auto-calculated elastic moduli
4. Check Dynamic Characteristics auto-population
5. Enter static strengths if available
6. Review in-situ adjusted values
7. Save to database

### 🔄 **Update Existing Record Workflow**
1. Select record from **Saved Records** dropdown
2. Fields auto-populate with saved data
3. Modify desired fields (changed fields highlighted in red/bold)
4. Click **Update Record** to save changes
5. Or click **Add to Database** to save as new record

### 📊 **Excel Export Workflow**
1. Load or create a record
2. Click **Export to Excel** button
3. Choose file location or add to active workbook
4. Each export creates a new worksheet
5. Multiple records can be exported to the same workbook

---

## Technical Details

### 🗄️ **Database Schema**
- **Engine**: SQLite
- **Location**: Local application directory
- **Table**: RockData
- **Fields**: All input and calculated parameters
- **Primary Key**: Auto-increment ID
- **Indexing**: Rock Name (for fast lookup)

### 🔧 **Calculation Dependencies**

#### **Auto-Calculation Triggers**:
- **Bulk Density** changes → Specific Volume
- **Young's Modulus, Poisson's Ratio, Density** → Wave Velocities
- **P-Wave, S-Wave Velocities, Density** → Elastic Moduli
- **Elastic Moduli** → Fracture Index
- **Static Strengths** → Dynamic Strengths
- **Dynamic Strengths + RMR/RQD/JRC** → In-Situ Strengths
- **All Dynamic Params + In-Situ Strengths** → Crack Velocity

#### **Validation Ranges**:
| Parameter | Min | Max | Units | Warning Level |
|-----------|-----|-----|-------|---------------|
| Bulk Density | 1500 | 4000 | kg/m³ | Out of range |
| Young's Modulus | 10 | 120 | GPa | Out of range |
| Poisson's Ratio | 0.05 | 0.40 | - | Out of range |
| P-Wave Velocity | 2000 | 7000 | m/s | Out of range |
| S-Wave Velocity | 1500 | 5500 | m/s | Out of range |
| Crack Velocity | 0 | < Vs | m/s | ≥0.9×Vs (orange), ≥Vs (red) |
| RMR | 0 | 100 | - | N/A |
| RQD | 0 | 100 | % | N/A |
| JRC | 0 | 20 | - | N/A |

### 📐 **Key Formulas**

#### **Wave Velocities**
```
Vs = √(E / (2ρ(1+ν)))
Vp = √(E(1-ν) / (ρ(1+ν)(1-2ν)))
```

#### **Elastic Moduli**
```
K = E / (3(1-2ν))
G = E / (2(1+ν))  OR  G = ρ × Vs²
λ = Eν / ((1+ν)(1-2ν))
M = λ + 2G
```

#### **Poisson's Ratio from Velocities**
```
ν = (Vp² - 2Vs²) / (2(Vp² - Vs²))
```

#### **Fracture Index (CORRECTED)**
```
FractureIndex = [1 - e^(-1/(3(1-2ν)))] × e^(E/K)
```

#### **Break Rate**
```
BreakRate = e^(1 - FractureIndex) / e^(1 - PoissonsRatio)
```

#### **Dynamic Strengths**
```
DTS = (StaticTensile × e^(1-ν)) / √(DF_PP + DF_PT)
DCS = (StaticCompressive × e^(1-ν)) / √(DF_PP + DF_PT)
```
Where:
- DF_PP = e^(1-ν) / e^(1+ν)
- DF_PT = e^(1-FractureIndex) / e^(1+FractureIndex)

#### **In-Situ Strengths**
```
InSituTS = StaticTensile × (e^(1-FI) / e^(1+ν)) × 
           √((JRC/20)² + (RMR/100)² + (RQD/100)²) × 
           ln(BR + EI)

InSituCS = StaticCompressive × (e^(1-FI) / e^(1+ν)) × 
           √((JRC/20)² + (RMR/100)² + (RQD/100)²) × 
           ln(BR + EI)
```
Where:
- FI = Fracture Index
- BR = Break Rate
- EI = Elasticity Index (E/K)

#### **In-Situ Crack Velocity (UPDATED)**
```
CrackVelocity = SWaveVelocity × (1/DecayFactor_FI) × 
                (InSituTS/InSituCS) × e^(1-ν) × BreakRate
```

---

## Troubleshooting

### ❓ **Common Issues**

#### **"Rock Name Required" Warning**
- **Cause**: Estimate Values clicked without entering rock name
- **Solution**: Enter a rock name before clicking Estimate Values

#### **"Unknown Rock Type - No AI Match"**
- **Cause**: Rock name not recognized by AI system
- **Solution**: 
  - Check spelling
  - Use common rock type names
  - Accept conservative estimates
  - Or enter values manually

#### **"Vp must be greater than Vs"**
- **Cause**: P-Wave velocity less than or equal to S-Wave velocity
- **Solution**: This violates physical constraints; check input data

#### **Crack Velocity in Red**
- **Cause**: Calculated crack velocity ≥ shear wave velocity
- **Solution**: Review input parameters; this is physically invalid

#### **Crack Velocity in Orange**
- **Cause**: Crack velocity approaching 90% of shear wave velocity
- **Solution**: Caution advised; approaching theoretical limit

#### **Fields Not Auto-Calculating**
- **Cause**: Missing required parameters
- **Solution**: Ensure all dependent fields are filled
  - For crack velocity: need Vs, FI, In-Situ TS, In-Situ CS, ν, E, G

#### **Excel Export Error**
- **Cause**: Excel not installed or COM interop issues
- **Solution**: Ensure Microsoft Excel is installed and accessible

---

## Best Practices

### ✅ **Data Entry**
- Always enter Rock Name first for AI estimation benefits
- Use consistent naming conventions (UPPERCASE auto-applied)
- Fill in Information Source for traceability
- Review AI estimates before accepting
- Validate calculated values against expected ranges

### ✅ **Calculations**
- Enter laboratory data in appropriate section (modulus or velocities)
- Allow auto-calculations to complete before saving
- Review color-coded warnings (orange/red)
- Cross-validate forward and inverse calculations
- Check crack velocity remains below S-wave velocity

### ✅ **Database Management**
- Use descriptive rock names
- Update existing records rather than creating duplicates
- Regularly export important records to Excel
- Use Refresh to reload after external database changes
- Respond to save-on-close prompts

### ✅ **Excel Export**
- Export multiple records to same workbook for comparison
- Use worksheet names (rock names) for organization
- Close workbook before re-exporting to same file
- Or keep Excel open and add to active workbook

---

## Support and Documentation

### 📚 **Documentation Files**
- **USER_GUIDE.md** (this file) - Comprehensive user guide
- **Help\index.htm** - DrExplain compiled help system
- **Help_Source\FORMULA_REFERENCE.md** - Mathematical formulas
- **Help_Source\UPDATE_GUIDE.md** - Documentation maintenance guide
- **Help_Source\NEW_CONTENT_SUMMARY.md** - Recent features summary

### 🛠️ **For Developers**
- **Source Code**: Available in project repository
- **GitHub**: https://github.com/chrispreston1225/RockOrePropertiesDatabase_01032026
- **Framework**: .NET Framework 4.7.2
- **IDE**: Visual Studio 2022 or later
- **Database**: SQLite via Entity Framework or ADO.NET

### 📧 **Contact**
For technical support, feature requests, or bug reports:
- Submit issues via GitHub repository
- Refer to DrExplain help files for detailed UI guidance
- Review FORMULA_REFERENCE.md for calculation questions

---

## Version History

### **Version 2.0 (May 2026)**
- ✨ NEW: AI estimation grid display with min/max/most-likely values
- ✨ NEW: Crack velocity validation with 90% warning threshold
- ✨ NEW: Excel single-instance export with worksheet management
- ✨ NEW: Save-on-close prompt for unsaved data
- 🔧 UPDATED: Fracture Index formula (corrected exponent)
- 🔧 UPDATED: In-Situ Crack Velocity formula
- 🔧 UPDATED: Bulk density range expanded to 1500-4000 kg/m³
- 🔧 UPDATED: Density field synchronization between sections
- 🔧 UPDATED: Removed unnecessary "Estimation Complete" dialogs
- 🔧 UPDATED: Refresh button preserves current values
- 🔧 UPDATED: In-Situ Crack Velocity text color always black
- 📚 UPDATED: DrExplain help system regenerated

### **Version 1.0 (April 2026)**
- Initial release
- Basic rock property database functionality
- Wave velocity and modulus calculations
- Static and dynamic strength calculations
- SQLite database integration
- Basic Excel export

---

## License and Credits

**AEGIS Rock/Ore Properties Analyzer**  
Copyright © 2026  

Developed for geological engineering, mining operations, and geotechnical research.

**Technologies Used**:
- .NET Framework 4.7.2
- Windows Forms
- SQLite Database
- Microsoft Excel COM Interop
- DrExplain Help Authoring Tool

**Formulas and Methods**:
Based on standard geomechanical principles and rock mechanics theory.

---

**For complete help documentation, click the Help button in the application or open `Help\index.htm` in your browser.**
