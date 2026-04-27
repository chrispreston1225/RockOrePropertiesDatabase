# New Content Summary for Help Documentation

## Recent Application Changes Requiring Help Updates

This document summarizes all new content that needs to be added to the DrExplain help system.

---

## 1. Excel Export Feature (NEW)

### Overview
Users can now export rock data records to Microsoft Excel workbooks with intelligent worksheet management.

### Key Features to Document:
- **Single Instance Behavior**: Multiple exports use the same Excel application window
- **Worksheet Addition**: Each export adds a new worksheet (tab) to the workbook
- **Active Workbook Detection**: Option to add to currently open workbook
- **Smart Worksheet Naming**: Based on rock name with automatic uniqueness
- **File Creation**: Can create new workbooks or add to existing ones

### User Procedures:
1. **Export to New Workbook**
2. **Export to Existing Workbook**
3. **Export to Active Workbook** (if Excel is already open)
4. **Multiple Exports to Same Workbook**

### Screenshots Needed:
- Export to Excel button location
- File save dialog
- Active workbook prompt dialog
- Excel with multiple worksheets from exports

---

## 2. Updated Formulas (CORRECTED)

### Fracture Index Formula - CORRECTED
**Old (Incorrect)**:
```
FractureIndex = [1 - e^(-(1/(3(1-2ν))))] × e^(-(E/K))
```

**New (Correct)**:
```
FractureIndex = [1 - e^(-(1/(3(1-2ν))))] × e^(E/K)
```

**Key Change**: Second term now uses POSITIVE exponent (not negative)

**Impact**: Significantly different calculated values; higher E/K ratio now increases Fracture Index

### In-Situ Crack Velocity Formula - UPDATED
**New Formula**:
```
CrackVelocity = SWaveVelocity × (1/DecayFactor_FI) × (InSituTS/InSituCS) × e^(1-ν) × BreakRate
```

**Where**:
- DecayFactor_FI = FractureIndex
- BreakRate = e^(1 - FractureIndex) / e^(1 - PoissonsRatio)

**Requirements**: Now requires Young's Modulus, Shear Modulus in addition to previous parameters

---

## 3. Groupbox Documentation (DETAILED)

### Rock/Ore Information Groupbox

**Parameters**:
1. **Rock/Ore Name**
   - Primary identifier
   - Auto-converted to UPPERCASE
   - Required for AI estimation
   - Used in dropdown display
   - Change tracking enabled

2. **Other Alias**
   - Optional alternative names
   - UPPERCASE
   - For cross-referencing

3. **Rock/Ore Type**
   - Classification category
   - UPPERCASE
   - Optional

4. **Information Source**
   - Data provenance/reference
   - UPPERCASE
   - Optional but recommended

**Features**:
- Change tracking (red/bold highlights)
- Database integration
- Auto-focus after calculations

---

### Geology and Structure Groupbox

**Parameters**:
1. **Bulk Density (kg/m³)**
   - Input: 1500-3500 kg/m³
   - Auto-syncs with other sections
   - Auto-calculates Specific Volume

2. **Specific Volume (mL/gm)**
   - **READ-ONLY**
   - Auto-calculated from Bulk Density
   - Formula: 1000 / Bulk Density
   - 6 decimal places

3. **RMR (Rock Mass Rating)**
   - Range: 0-100
   - Manual entry or AI estimation
   - Classification:
     * 81-100: Very good rock
     * 61-80: Good rock
     * 41-60: Fair rock
     * 21-40: Poor rock
     * 0-20: Very poor rock

4. **RQD (Rock Quality Designation)**
   - Range: 0-100%
   - Manual entry or AI estimation
   - Classification:
     * 90-100%: Excellent
     * 75-90%: Good
     * 50-75%: Fair
     * 25-50%: Poor
     * 0-25%: Very poor

5. **JRC (Joint Roughness Coefficient)**
   - Range: 0-20
   - Manual entry or AI estimation
   - Classification:
     * 0-5: Smooth/planar
     * 5-10: Slightly rough
     * 10-15: Rough
     * 15-20: Very rough/irregular

**Helper Tools**:

1. **"Fixed Values" Button**
   - Opens graphical correlation tool
   - Requires Rock Name
   - Visual parameter selection
   - Correlation charts

2. **"Estimate Values" Button**
   - AI-powered rock type recognition
   - Requires Rock Name
   - Supported rock types:
     * Igneous: Granite, Basalt, Diorite, Gabbro, Rhyolite, Andesite
     * Metamorphic: Gneiss, Schist, Slate, Marble, Quartzite
     * Sedimentary: Limestone, Sandstone, Shale, Mudstone, Conglomerate
     * Ores: Iron Ore, Hematite, Magnetite, Coal, Bauxite
   - Shows confidence percentage
   - Conservative estimates for unknown types

**Auto-Triggers**:
All three (RMR, RQD, JRC) trigger recalculation of:
- In-Situ Dynamic Tensile Strength
- In-Situ Dynamic Compressive Strength
- In-Situ Crack Velocity

---

### Calculate Wave Velocities from Modulus Groupbox

**Purpose**: Forward calculation - derive seismic velocities from mechanical properties

**Inputs**:
1. Young's Modulus (GPa): 10-120
2. Poisson's Ratio: 0.05-0.40
3. Bulk Density (kg/m³): 1500-3500
4. Distance to Open Face (m): ≥0 (optional)

**Calculations**:
- S-Wave Velocity: `Vs = √(E / (2ρ(1+ν)))`
- P-Wave Velocity: `Vp = √(E(1-ν) / (ρ(1+ν)(1-2ν)))`
- Bulk Modulus: `K = E / (3(1-2ν))`
- Shear Modulus: `G = E / (2(1+ν))`
- Lamé's Parameter: `λ = Eν / ((1+ν)(1-2ν))`
- P-Wave Modulus: `M = λ + 2G`
- Fracture Index: `[1 - e^(-1/(3(1-2ν)))] × e^(E/K)`
- Travel times (if distance > 0)

**Validation**:
- Vp range: 2000-7000 m/s (warning)
- Vs range: 1500-5500 m/s (warning)

**Auto-Propagation**:
- To Calculate Modulus section
- To Dynamic Characteristics
- To Geology and Structure (density)

---

### Calculate Modulus From Wave Velocities Groupbox

**Purpose**: Inverse calculation - derive mechanical properties from seismic measurements

**Inputs**:
1. P-Wave Velocity (m/s): 2000-7000
2. S-Wave Velocity (m/s): 1500-5000
3. Bulk Density (kg/m³): 1500-3500
4. Distance to Open Face (m): ≥0 (optional)

**Critical Validation**: Vp MUST be > Vs (physical constraint)

**Calculations**:
- Poisson's Ratio: `ν = (Vp² - 2Vs²) / (2(Vp² - Vs²))`
- Shear Modulus: `G = ρ × Vs²`
- Young's Modulus: `E = 2G(1 + ν)`
- Bulk Modulus: `K = E / (3(1-2ν))`
- Lamé's Parameter: `λ = Eν / ((1+ν)(1-2ν))`
- P-Wave Modulus: `M = λ + 2G`
- Fracture Index
- Travel times (if distance > 0)

**Validation**:
- E range: 10-120 GPa (warning)
- ν range: 0.05-0.40 (warning)

**Auto-Propagation**:
- To Calculate Wave Velocities section
- To Dynamic Characteristics
- To Geology and Structure (density)

**Use Cases**:
- Field seismic data interpretation
- Geotechnical site characterization
- Cross-validation with lab tests
- Non-destructive testing

---

### Dynamic Characteristics Groupbox

**Purpose**: Central repository for all elastic and seismic properties

**Editable Parameters**:
1. Young's Modulus (GPa) - triggers In-Situ recalcs
2. Bulk Modulus (GPa) - triggers In-Situ recalcs
3. Shear Modulus (GPa) - reference only
4. Poisson's Ratio - triggers In-Situ recalcs
5. Fracture Index - triggers In-Situ recalcs + crack velocity

**Read-Only Parameters**:
6. P-Wave Velocity (m/s) - display only
7. S-Wave Velocity (m/s) - display only

**Data Sources**:
- Auto-populated from both calculation sections
- Real-time sync from input fields
- Manual entry/adjustment allowed
- Database loaded values

**Auto-Calculation Triggers**:
When editable parameters change:
- In-Situ Dynamic Tensile Strength (recalculated)
- In-Situ Dynamic Compressive Strength (recalculated)
- In-Situ Crack Velocity (recalculated if all params available)

**Key Features**:
- Change tracking (red/bold when editing records)
- Bidirectional sync with calculation sections
- Database persistence
- Excel export inclusion

---

### Local Strength Values Groupbox

**Input Parameters**:
1. Static Tensile Strength - UTS (MPa)
2. Static Compressive Strength - UCS (MPa)

**Auto-Calculated (Read-Only)**:
3. Dynamic Tensile Strength (MPa)
   - Calculated from Static Tensile
   - Formula uses Poisson's Ratio and Fracture Index

4. Dynamic Compressive Strength (MPa)
   - Calculated from Static Compressive
   - Formula uses Poisson's Ratio and Fracture Index

5. In-Situ Tensile Strength (MPa)
   - Calculated from Dynamic Tensile
   - Uses RMR, RQD, JRC, Break Rate, Elasticity Index

6. In-Situ Compressive Strength (MPa)
   - Calculated from Dynamic Compressive
   - Uses RMR, RQD, JRC, Break Rate, Elasticity Index

7. In-Situ Crack Velocity (m/s)
   - **READ-ONLY, AUTO-CALCULATED**
   - New formula (documented above)
   - Requires: S-Wave, Fracture Index, In-Situ strengths, Poisson's Ratio

**Calculation Chain**:
```
Static → Dynamic → In-Situ
  ↓        ↓         ↓
UTS →  Dynamic TS → In-Situ TS
UCS →  Dynamic CS → In-Situ CS
                ↓
         In-Situ Crack Velocity
```

---

## 4. Visual Updates

### Progress Bar
- **Color**: Navy Blue (#000080)
- **Appears During**:
  - Adding records
  - Saving records
  - Excel export operations
- **Behavior**: Fills left-to-right showing progress percentage

---

## 5. Workflows to Document

### Complete Rock Characterization Workflow
1. Enter Rock/Ore Information
2. Enter Geology parameters (or use AI estimation)
3. Run calculations (Wave Velocities OR Modulus)
4. Review Dynamic Characteristics (auto-populated)
5. Enter Static Strengths
6. Review auto-calculated In-Situ values
7. Save to database
8. Export to Excel (optional)

### Cross-Validation Workflow
1. Run lab tests → Calculate Wave Velocities
2. Run field survey → Calculate Modulus
3. Compare calculated vs measured values
4. Assess differences (scale effects, rock mass quality)
5. Document both in database

### AI-Assisted Entry Workflow
1. Enter Rock Name
2. Click "Estimate Values"
3. Review AI suggestions
4. Accept or modify estimates
5. Complete other fields
6. Save

---

## 6. Troubleshooting Section

### Common Issues:

**Excel Export**
- Excel not installed → Shows error with link to download
- Multiple instances opening → Fixed (now uses single instance)
- Worksheet naming conflicts → Auto-appends counter

**Calculations**
- Missing parameters → Fields remain empty, no error
- Out of range values → Warning shown but calculation proceeds
- Vp ≤ Vs → Error, calculation blocked (physical impossibility)

**Auto-Calculations**
- In-Situ values not calculating → Check all required parameters present
- Crack velocity empty → Verify S-Wave, Fracture Index, strengths available

**Database**
- Save fails → Check rock name is entered
- Record not found → Refresh records list

---

## DrExplain Topic Structure Recommendation

```
📁 Rock Ore Properties Database Help
  📄 Welcome
  📄 Getting Started
    📄 Installation
    📄 First Run
    📄 User Interface Overview
  📁 Data Entry
    📄 Rock/Ore Information
    📄 Geology and Structure
      📄 Using Fixed Values
      📄 Using AI Estimation
    📄 Dynamic Characteristics
    📄 Local Strength Values
  📁 Calculations
    📄 Wave Velocities from Modulus
      📄 Input Parameters
      📄 Understanding Results
      📄 Travel Time Calculations
    📄 Modulus from Wave Velocities
      📄 Input Parameters
      📄 Understanding Results
      📄 Cross-Validation
    📄 Auto-Calculations Explained
      📄 Dynamic Strengths
      📄 In-Situ Strengths
      📄 Crack Velocity
  📁 Features
    📄 Database Management
      📄 Adding Records
      📄 Saving Records
      📄 Loading Records
      📄 Deleting Records
    📄 Excel Export (NEW)
      📄 Export to New Workbook
      📄 Export to Existing Workbook
      📄 Managing Multiple Exports
    📄 AI Rock Type Estimation (NEW)
  📁 Reference
    📄 Formulas and Equations
      📄 Elastic Moduli
      📄 Wave Velocities
      📄 Fracture Index (UPDATED)
      📄 Strength Calculations
      📄 Crack Velocity (UPDATED)
    📄 Field Descriptions
      📄 Units and Ranges
      📄 Typical Values by Rock Type
    📄 Validation Rules
  📁 Troubleshooting
    📄 Common Issues
    📄 Error Messages
    📄 Getting Support
  📄 Index
```

---

## Priority for Updates

### Must Update (Critical):
1. ✅ Excel Export - New feature
2. ✅ Fracture Index formula - Correction
3. ✅ Crack Velocity formula - Major change
4. ✅ Dynamic Characteristics - Central hub

### Should Update (Important):
5. ✅ Both calculation sections - Core functionality
6. ✅ Geology and Structure - AI features
7. ✅ Local Strength Values - Updated calculations

### Nice to Update (Enhancement):
8. ✅ Screenshots refresh
9. ✅ Workflows examples
10. ✅ Troubleshooting expansion

---

**Next Steps**:
1. Open DrExplain project in `Help_Source\`
2. Create/update topics based on this content
3. Capture new screenshots
4. Export to `Help\` folder
5. Test help system
6. Commit changes to Git

---

**Document Version**: 1.0
**Date**: [Today's Date]
**Covers App Version**: Current
