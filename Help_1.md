# Complete Help Manual

**Rock/Ore Properties Database Analyzer**  
**Combined Complete Guide**  
**Last Updated:** 2026-12-01

This consolidated help file combines the application user guide, formula reference, and knowledge-based technical manual.

---

# Source: USER_GUIDE.md

# Rock/Ore Properties Analyzer - How to Use

## Getting Started

### Opening the Application

1. Double-click the Rock/Ore Properties Analyzer icon
2. The main window will open showing input fields for rock properties
3. Click the **Help** button at any time to access this guide and rock mechanics definitions

---

## Basic Usage

### Adding a New Rock or Ore

1. **Enter Basic Information**
   
   - Type the rock or ore name in the **Rock/Ore Name** field (required)
   - Optionally add an **Other Alias** for alternative names
   - Select the **Rock/Ore Type** from the dropdown (Igneous, Metamorphic, Sedimentary, Ore)
   - Add an **Information Source** if desired

2. **Use the Rock Type Estimator** (Optional but Recommended)
   
   - After entering the rock name, click **Estimate Values**
   - The system will suggest typical values for RMR, RQD, and JRC based on the rock type
   - Review the suggested values in the grid
   - Click **Apply Values** to automatically fill in the geology fields

3. **Enter or Verify Geology Parameters** (Required)
   
   - **RMR** (Rock Mass Rating): Enter a value from 0-100
   - **RQD** (Rock Quality Designation): Enter a percentage from 0-100
   - **JRC** (Joint Roughness Coefficient): Enter a value from 0-20
   - All three fields are required before you can save the record

4. **Enter Physical Properties**
   
   - **Bulk Density**: The density of the rock in kg/mÂ³
   - **Specific Density**: The ratio of rock density to water density
   - Enter either value; the other will calculate automatically

5. **Enter Strength Values** (if known)
   
   - **Static Tensile Strength**: Laboratory tensile test result (MPa)
   - **Static Compressive Strength**: Laboratory compression test result (MPa)
   - The system will calculate dynamic and in-situ strengths automatically

6. **Enter Elastic Properties** (if known)
   
   - **Young's Modulus**: Rock stiffness (GPa)
   - **Poisson's Ratio**: Lateral strain ratio (typically 0.1 to 0.5)
   - **Bulk Modulus**: Resistance to uniform compression (GPa)
   - **Shear Modulus**: Resistance to shear (GPa)

7. **Enter Wave Properties** (if available)
   
   - **P-Wave Velocity**: Primary wave speed (m/s)
   - **S-Wave Velocity**: Secondary wave speed (m/s)
   - The system can calculate wave velocities from elastic properties and vice versa

8. **Save the Record**
   
   - Click **Add to Database** (or **Update** if editing an existing record)
   - The system will verify that RMR, RQD, and JRC are filled in
   - Your record is now saved

---

## Database Actions Guide

### Understanding the Database Buttons

The application uses four main buttons to manage your rock and ore data:

- **New** - Clears all fields to start a fresh record
- **Add** - Saves a new record to the database
- **Update** - Modifies an existing record
- **Delete** - Removes a record from the database

### Viewing Saved Records

**Using the Dropdown**

- At the top of the form, you'll see a dropdown menu
- Click the dropdown to view all saved rocks and ores
- Select any item to load its complete data
- All fields automatically populate when you select a record

**What Gets Loaded**
When you select a saved record, the system loads:

- Rock identification (name, alias, type, source)
- Geology parameters (RMR, RQD, JRC, density)
- Strength values (static, dynamic, in-situ)
- Elastic properties (Young's Modulus, Poisson's Ratio, etc.)
- Wave properties (P-wave and S-wave velocities)
- All calculated results

### Adding a New Record

**Step-by-Step Process**

1. Click **New** to clear all fields and start fresh
2. Fill in the required fields:
   - Rock/Ore Name (must be unique)
   - RMR, RQD, and JRC values
3. Add any optional data (strengths, elastic properties, etc.)
4. Click **Add to Database**

**Validation Rules**
Before the record is saved, the system checks:

- Rock name is not empty
- Rock name doesn't already exist in the database
- RMR, RQD, and JRC fields are filled in
- If validation fails, you'll see an error message explaining what's needed

**What Happens on Save**

- A progress bar appears showing save status
- The new record is written to the SQLite database
- The dropdown refreshes to include your new record
- Your new record automatically becomes the selected item

### Updating an Existing Record

**When to Update**
Use Update when you need to:

- Correct data entry errors
- Add newly measured properties
- Refine estimated values with actual test results
- Update source information

**Update Process**

1. Select the record from the dropdown
2. Make your changes to any fields
3. Click **Update**
4. The changes are immediately saved to the database

**Important Notes**

- You can change any field except the Rock/Ore Name
- To rename a rock, you must delete and recreate the record
- Updated records maintain their position in the dropdown
- All recalculations happen automatically

### Deleting a Record

**Deletion Process**

1. Select the record you want to remove from the dropdown
2. Click **Delete**
3. A confirmation dialog appears
4. Click **Yes** to permanently delete or **No** to cancel

**What Gets Deleted**

- The entire record is removed from the database
- This action cannot be undone
- The dropdown list refreshes immediately
- If other records exist, the first one becomes selected

**Safety Tips**

- Double-check you've selected the correct record before deleting
- Consider exporting important records to Excel before deletion
- The confirmation dialog shows the rock name - verify it's correct

### Starting Fresh

**Using the New Button**

- Click **New** to clear all input fields
- This does NOT delete any database records
- Use this to prepare for entering a new rock or ore
- Any unsaved changes in the current form are lost

**When to Use New vs. Clear**

- Use **New** when starting a completely new record
- The **Clear** buttons in the calculator groups only clear their specific sections
- **New** clears everything except the dropdown selection

---

## Using Calculations

### Automatic Calculations

The system automatically calculates many properties for you:

- **Dynamic strengths** are calculated from static strengths
- **In-situ strengths** are calculated using RMR, RQD, and JRC values
- **Fracture Index** is calculated from RQD and JRC
- **Wave velocities** can be calculated from elastic properties
- **Elastic properties** can be calculated from wave velocities

### Triggering Calculations

Most calculations happen automatically when you:

- Enter or change values in related fields
- Apply estimated values from the Rock Type Estimator
- Select a saved record from the dropdown

### Understanding Color Codes

- **Black text**: Normal values
- **Orange text**: Warning - value may be outside expected range
- **Red text**: Error - value violates a physical constraint or is invalid

---

## Exporting Data

### Excel Export

1. Enter or select the rock data you want to export
2. Click **Export to Excel**
3. A new Excel worksheet will be created with all the data
4. Multiple exports will add new sheets to the same Excel workbook
5. Each sheet is named after the rock/ore name

---

## Tips and Best Practices

### Required Fields

Before saving, you must provide:

- Rock/Ore Name
- RMR (Rock Mass Rating)
- RQD (Rock Quality Designation)  
- JRC (Joint Roughness Coefficient)

The system will remind you if these are missing.

### Using the Rock Type Estimator

- The estimator provides typical values based on rock type
- These are starting points - adjust based on your specific samples
- The "Most Likely" column shows the recommended middle value
- Min and Max show the typical range for that rock type

### Data Entry Order

Recommended order for best results:

1. Rock name and type
2. Use Estimate Values â†’ Apply Values
3. Verify geology parameters (RMR, RQD, JRC)
4. Add physical properties (density)
5. Add strength values
6. Add elastic and wave properties
7. Review calculated results
8. Save to database

### Field Dependencies

Some fields affect others:

- Bulk Density and Specific Density sync with each other
- Young's Modulus affects wave velocity calculations
- RMR, RQD, and JRC affect in-situ strength calculations
- Static strengths affect dynamic strength calculations

## Troubleshooting Database Actions

### Common Error Messages

**"Rock name already exists in the database"**

- You're trying to add a record with a name that's already saved
- Solution: Use a different name or select the existing record and click Update

**"Please fill in all required fields"**

- RMR, RQD, or JRC is empty
- Solution: Enter values for all three geology parameters before saving

**"Rock name cannot be empty"**

- The Rock/Ore Name field is blank
- Solution: Enter a name for your rock or ore

**"No record selected"**

- You clicked Update or Delete without selecting a record
- Solution: Choose a record from the dropdown first

### Database File Location

**Where Your Data Is Stored**

- The database file is named `RockOreProperties.db`
- It's located in the same folder as the application
- This is a SQLite database file

**Backing Up Your Data**
To create a backup:

1. Close the application
2. Navigate to the application folder
3. Copy `RockOreProperties.db` to a safe location
4. To restore, replace the file with your backup copy

**Moving the Database**
If you need to transfer your data:

1. Close the application on both computers
2. Copy `RockOreProperties.db` from the source
3. Paste it in the application folder on the destination
4. Restart the application

### Performance Tips

**Keeping the Dropdown Responsive**

- The dropdown loads all records on startup
- With many records (100+), initial load may take a moment
- Once loaded, switching between records is instant

**Database Maintenance**

- The SQLite database file grows as you add records
- Deleting records frees up space
- The database self-maintains; no manual optimization needed

**Data Integrity**

- Each save operation is a complete transaction
- If the application crashes, your last completed save is preserved
- Partial saves don't corrupt the database

### Database Best Practices

**Naming Conventions**

- Use descriptive, consistent names (e.g., "Granite - Pink Coarse")
- Include location if relevant (e.g., "Basalt - Nevada Site 1")
- Avoid special characters that may cause issues: \ / : * ? " < > |
- Keep names under 100 characters for readability

**Using the Alias Field**

- Add alternative names or common misspellings
- Include mineralogical names (e.g., alias "Chalcopyrite" for "Copper Ore")
- Separate multiple aliases with commas
- This helps when searching or referencing rocks later

**Data Quality**

- Enter measured values when available rather than estimates
- Use the Rock Type Estimator as a starting point, not final values
- Document your information source for traceability
- Update records when you get better data from testing

**Organization Strategies**

- Group related rocks by adding prefixes (e.g., "Site-A: Sandstone")
- Use the Rock Type field consistently
- Regular exports to Excel provide searchable archives
- Consider deleting test/practice records periodically

**Workflow Recommendations**

1. Start with basic identification (name, type)
2. Add geology parameters (RMR, RQD, JRC)
3. Save the record early - you can update it later
4. Add detailed properties as testing provides data
5. Update rather than delete and recreate when correcting data

---

## Getting Help

### Built-in Help

Click the **Help** button to access:

- This usage guide
- Rock mechanics term definitions
- Quick reference information

---

## Understanding Error Messages

If you see a warning or error:

- Read the message carefully
- Check that required fields are filled in
- Verify values are within reasonable ranges
- Check color-coded fields for validation hints

---

## Closing the Application

When you close the application:

- The system checks for unsaved changes
- If changes exist, you'll be prompted to save
- Your data is stored locally in a SQLite database
- The database file is in the same folder as the application

---

## Need More Information?

For detailed definitions of rock mechanics terms (RMR, RQD, JRC, Young's Modulus, etc.), select **"Rock Mechanics Terms"** from the help topics dropdown.



---

# Source: Help_Source\FORMULA_REFERENCE.md

# Formula Quick Reference Card

## Rock Ore Properties Database - Help Documentation

---

## Wave Velocity Formulas

### S-Wave Velocity (from Modulus)

```
Vs = âˆš(E / (2Ï(1+Î½)))
```

- **E** = Young's Modulus (Pa)
- **Ï** = Bulk Density (kg/mÂ³)
- **Î½** = Poisson's Ratio

### P-Wave Velocity (from Modulus)

```
Vp = âˆš(E(1-Î½) / (Ï(1+Î½)(1-2Î½)))
```

---

## Elastic Moduli Formulas

### Bulk Modulus

```
K = E / (3(1-2Î½))
```

### Shear Modulus

```
G = E / (2(1+Î½))
```

**OR** (from S-Wave):

```
G = Ï Ã— VsÂ²
```

### Young's Modulus (from Shear)

```
E = 2G(1 + Î½)
```

### LamÃ©'s First Parameter

```
Î» = EÎ½ / ((1+Î½)(1-2Î½))
```

### P-Wave Modulus

```
M = Î» + 2G = K + 4/3G
```

---

## Poisson's Ratio (from Velocities)

```
Î½ = (VpÂ² - 2VsÂ²) / (2(VpÂ² - VsÂ²))
```

---

## Fracture Index âš ï¸ CORRECTED FORMULA

```
FractureIndex = [1 - e^(-1/(3(1-2Î½)))] Ã— e^(E/K)
```

**Note**: Second term uses POSITIVE exponent (not negative)

**Term Breakdown**:

- **Term 1**: `1 - e^(-1/(3(1-2Î½)))`
- **Term 2**: `e^(E/K)` â† Positive exponent

---

## Specific Volume

```
Specific Volume = 1000 / Bulk Density
```

- Units: mL/gm when Density in kg/mÂ³

---

## Break Rate

```
BreakRate = e^(1 - FractureIndex) / e^(1 - PoissonsRatio)
```

---

## Decay Factors

### Decay Factor PP

```
DF_PP = e^(1-Î½) / e^(1+Î½)
```

### Decay Factor PT

```
DF_PT = e^(1-FractureIndex) / e^(1+FractureIndex)
```

### Decay Factor FI

```
DF_FI = FractureIndex
```

---

## Strength Calculations

### Dynamic Tensile Strength

```
DTS = (StaticTensile Ã— e^(1-Î½)) / âˆš(DF_PP + DF_PT)
```

### Dynamic Compressive Strength

```
DCS = (StaticCompressive Ã— e^(1-Î½)) / âˆš(DF_PP + DF_PT)
```

### In-Situ Dynamic Tensile Strength

```
InSituTS = StaticTensile Ã— (e^(1-FI) / e^(1+Î½)) Ã— 
           âˆš((JRC/20)Â² + (RMR/100)Â² + (RQD/100)Â²) Ã— 
           ln(BR + EI)
```

Where:

- **FI** = Fracture Index
- **BR** = Break Rate
- **EI** = Elasticity Index (E/K)

### In-Situ Dynamic Compressive Strength

```
InSituCS = StaticCompressive Ã— (e^(1-FI) / e^(1+Î½)) Ã— 
           âˆš((JRC/20)Â² + (RMR/100)Â² + (RQD/100)Â²) Ã— 
           ln(BR + EI)
```

---

## In-Situ Crack Velocity âš ï¸ UPDATED FORMULA

```
CrackVelocity = SWaveVelocity Ã— (1/DecayFactor_FI) Ã— 
                (InSituTS/InSituCS) Ã— e^(1-Î½) Ã— BreakRate
```

**Where**:

- **SWaveVelocity** = S-Wave Velocity (m/s)
- **DecayFactor_FI** = FractureIndex
- **InSituTS** = In-Situ Dynamic Tensile Strength (MPa)
- **InSituCS** = In-Situ Dynamic Compressive Strength (MPa)
- **Î½** = Poisson's Ratio
- **BreakRate** = `e^(1-FractureIndex) / e^(1-PoissonsRatio)`

---

## Travel Time Calculations

### Single Trip Time

```
t_single = Distance / Velocity
```

### Round Trip Time

```
t_round = (2 Ã— Distance) / Velocity
```

**Where**:

- Distance in meters (m)
- Velocity in meters/second (m/s)
- Time in seconds (s)

---

## Vp/Vs Ratio

```
Vp/Vs = âˆš((2(1-Î½)) / (1-2Î½))
```

**Typical Values**:

- Most rocks: 1.4 - 2.0
- Granite: ~1.7
- Sandstone: ~1.5 - 1.8

---

## Stiffness Factor S-Wave

```
StiffnessFactor = E / G
```

(Young's Modulus / Shear Modulus)

---

## Elasticity Index

```
ElasticityIndex = E / K
```

(Young's Modulus / Bulk Modulus)

---

## Units Reference

| Parameter                | Units         | Typical Range |
| ------------------------ | ------------- | ------------- |
| Young's Modulus (E)      | GPa           | 10-120        |
| Bulk Modulus (K)         | GPa           | 5-80          |
| Shear Modulus (G)        | GPa           | 5-50          |
| Poisson's Ratio (Î½)     | dimensionless | 0.05-0.40     |
| Bulk Density (Ï)        | kg/mÂ³        | 1500-3500     |
| P-Wave Velocity (Vp)     | m/s           | 2000-7000     |
| S-Wave Velocity (Vs)     | m/s           | 1500-5500     |
| Fracture Index           | dimensionless | varies        |
| RMR                      | dimensionless | 0-100         |
| RQD                      | %             | 0-100         |
| JRC                      | dimensionless | 0-20          |
| Static Tensile (UTS)     | MPa           | 1-30          |
| Static Compressive (UCS) | MPa           | 20-400        |
| Crack Velocity           | m/s           | varies        |

---

## Constants

### Mathematical Constants

- **e** (Euler's number) â‰ˆ 2.71828

### Conversion Factors

- 1 GPa = 1Ã—10â¹ Pa
- 1 MPa = 1Ã—10â¶ Pa
- 1 kg/mÂ³ = 0.001 g/cmÂ³

---

## Formula Notes

### âš ï¸ Critical Corrections

1. **Fracture Index**: Now uses **positive** exponent in second term
2. **Crack Velocity**: New formula with different terms

### ðŸ”„ Auto-Calculated Fields

- Specific Volume (from Bulk Density)
- All elastic moduli (from E and Î½)
- Fracture Index (from E, K, Î½)
- Dynamic strengths (from Static + elastic properties)
- In-Situ strengths (from Dynamic + geological properties)
- Crack Velocity (from multiple parameters)

### ðŸ“Š Read-Only Fields (Display Only)

- P-Wave Velocity (in Dynamic Characteristics)
- S-Wave Velocity (in Dynamic Characteristics)
- Specific Volume
- Dynamic Tensile Strength
- Dynamic Compressive Strength
- In-Situ Crack Velocity

---

**For Full Documentation**: See main help topics
**For Detailed Procedures**: See workflow guides
**For Troubleshooting**: See troubleshooting section

---

**Version**: 1.0
**Last Updated**: [Date]



---

# Source: KNOWLEDGE_BASE_MANUAL.md

## Weight Strength (WS - 100)

**Weight Strength (WS - 100)** is available in the **Geology and Structure** group box. Enter a numeric unitless value for the rock or ore weight-strength parameter. The value is included in unsaved-change tracking, saved database records, record loading, clear operations, and Excel export.

---

# Rock/Ore Properties Database - Knowledge-Based Manual

**Complete Technical & User Reference Guide**  
**Version 2.1.0 - January 2026**

---

## ðŸ“– Manual Navigation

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
   
   - **Start Menu**: `Rock Properties Database`
   - **Desktop**: Double-click icon (if created during installation)
   - **Direct**: Navigate to `C:\Program Files (x86)\Rock Properties Database\RockOrePropertiesDatabase.exe`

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
â”Œâ”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”
â”‚ Rock/Ore Properties Database                              â”‚
â”œâ”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”¤
â”‚ â”Œâ”€ Rock/Ore Information â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”                â”‚
â”‚ â”‚ Name: [____________] [A]  Alias: [________] â”‚                â”‚
â”‚ â”‚ Type: [____________]  Source: [___________] â”‚                â”‚
â”‚ â””â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”˜                â”‚
â”‚                                                                  â”‚
â”‚ â”Œâ”€ Geology and Structure â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”                â”‚
â”‚ â”‚ RMR: [__] RQD: [__] JRC: [__]               â”‚                â”‚
â”‚ â”‚ Porosity: [__] Density: [______]            â”‚                â”‚
â”‚ â”‚ [Estimate Values] [Apply Values]            â”‚                â”‚
â”‚ â””â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”˜                â”‚
â”‚                                                                  â”‚
â”‚ â”Œâ”€ Calculate Wave Velocities â”€â” â”Œâ”€ Calculate Modulus â”€â”€â”€â”€â”   â”‚
â”‚ â”‚ Young's Modulus: [______]    â”‚ â”‚ P-Wave Vel: [_______]  â”‚   â”‚
â”‚ â”‚ Poisson's Ratio: [______]    â”‚ â”‚ S-Wave Vel: [_______]  â”‚   â”‚
â”‚ â”‚ Density: [______]            â”‚ â”‚ Density: [__________]  â”‚   â”‚
â”‚ â”‚ Distance: [______]           â”‚ â”‚ [Calculate] [Clear]    â”‚   â”‚
â”‚ â”‚ [Calculate] [Clear]          â”‚ â””â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”˜   â”‚
â”‚ â””â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”˜                               â”‚
â”‚                                                                  â”‚
â”‚ â”Œâ”€ Dynamic Characteristics â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”                â”‚
â”‚ â”‚ Young's Modulus: [______] GPa               â”‚                â”‚
â”‚ â”‚ Poisson's Ratio: [______]                   â”‚                â”‚
â”‚ â”‚ Bulk Modulus: [______] GPa                  â”‚                â”‚
â”‚ â”‚ Shear Modulus: [______] GPa                 â”‚                â”‚
â”‚ â”‚ P-Wave Velocity: [______] m/s               â”‚                â”‚
â”‚ â”‚ S-Wave Velocity: [______] m/s               â”‚                â”‚
â”‚ â”‚ Fracture Index: [______]                    â”‚                â”‚
â”‚ â””â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”˜                â”‚
â”‚                                                                  â”‚
â”‚ â”Œâ”€ Local Strengths â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”                â”‚
â”‚ â”‚          Static    Dynamic    In-Situ       â”‚                â”‚
â”‚ â”‚ Tensile: [_____]  [_______]  [_______] MPa â”‚                â”‚
â”‚ â”‚ Comprs:  [_____]  [_______]  [_______] MPa â”‚                â”‚
â”‚ â””â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”˜                â”‚
â”‚                                                                  â”‚
â”‚ â”Œâ”€ Results â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”                â”‚
â”‚ â”‚ [Scrollable grid with parameters & values]  â”‚                â”‚
â”‚ â””â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”˜                â”‚
â”‚                                                                  â”‚
â”‚ [Saved Records â–¼] [Add] [Update] [Delete] [Refresh] [Export]  â”‚
â”‚ [â– â– â– â– â– â– â– â– â– â– ] [Help]                                            â”‚
â””â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”˜
```

### Control Reference

#### Input Fields

| Field         | Type   | Format     | Validation | Description                 |
| ------------- | ------ | ---------- | ---------- | --------------------------- |
| **Rock Name** | Text   | UPPERCASE  | Required   | Primary identifier          |
| **Alias**     | Text   | Mixed case | Optional   | Alternative name            |
| **Rock Type** | Text   | UPPERCASE  | Optional   | Classification              |
| **Source**    | Text   | Mixed case | Optional   | Data provenance             |
| **RMR**       | Number | 0-100      | Required   | Rock Mass Rating            |
| **RQD**       | Number | 0-100      | Required   | Rock Quality Designation    |
| **JRC**       | Number | 0-20       | Required   | Joint Roughness Coefficient |
| **Porosity**  | Number | 0-50%      | Optional   | Rock porosity               |
| **Density**   | Number | kg/mÂ³     | Optional   | Bulk density                |

#### Calculation Inputs

| Section             | Field           | Range     | Units  | Purpose             |
| ------------------- | --------------- | --------- | ------ | ------------------- |
| **Wave Velocities** | Young's Modulus | 10-120    | GPa    | Forward calculation |
|                     | Poisson's Ratio | 0.04-0.50 | -      | Forward calculation |
|                     | Density         | 1500-4800 | kg/mÂ³ | Both calculations   |
|                     | Distance        | >0        | m      | Travel time calc    |
| **From Velocities** | P-Wave Velocity | 2000-7300 | m/s    | Inverse calculation |
|                     | S-Wave Velocity | 1000-5500 | m/s    | Inverse calculation |

#### Buttons

| Button              | Location                | Function                           | Shortcut |
| ------------------- | ----------------------- | ---------------------------------- | -------- |
| **[A]** (AI)        | Rock Name               | Opens Rock Properties Selector     | -        |
| **Estimate Values** | Geology section         | AI rock type estimation            | -        |
| **Apply Values**    | Estimate Results dialog | Applies AI estimates to form       | -        |
| **Calculate**       | Wave Velocities section | Forward calculation (E,Î½â†’Vp,Vs) | -        |
| **Clear**           | Wave Velocities section | Clear section inputs               | -        |
| **Calculate**       | From Velocities section | Inverse calculation (Vp,Vsâ†’E,Î½) | -        |
| **Clear**           | From Velocities section | Clear section inputs               | -        |
| **Add**             | Database controls       | Save new record                    | -        |
| **Update**          | Database controls       | Update existing record             | -        |
| **Delete**          | Database controls       | Delete selected record             | -        |
| **Refresh**         | Database controls       | Reload dropdown list               | -        |
| **Export to Excel** | Database controls       | Export current record to Excel     | -        |
| **Help**            | Bottom right            | Open help system                   | -        |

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
   
   ðŸ’¡ **Tip**: Use "Estimate Values" for AI-suggested ranges

3. **Perform Calculations**
   
   - **Option A - From Moduli**:
     
     ```
     Young's Modulus: 60 GPa
     Poisson's Ratio: 0.25
     Density: 2650 kg/mÂ³
     â†’ Click [Calculate]
     ```
   
   - **Option B - From Velocities**:
     
     ```
     P-Wave Velocity: 5250 m/s
     S-Wave Velocity: 3000 m/s
     Density: 2650 kg/mÂ³
     â†’ Click [Calculate]
     ```

4. **Review Results**
   
   - Check calculated values in Dynamic Characteristics section
   - Review complete results in grid
   - Verify color coding (black=OK, orange=warning, red=error)

5. **Save Record**
   
   ```
   Click [Add]
   â†’ System validates RMR, RQD, JRC
   â†’ Checks for duplicates
   â†’ Saves to database
   â†’ Updates dropdown list
   ```

**Validation Errors**:

- âŒ **"Required Fields Missing"**: Fill in RMR, RQD, JRC
- âš ï¸ **"Duplicate Record Detected"**: Record with same name exists
- âš ï¸ **"Value Outside Range"**: Input exceeds valid range

### 2. Loading an Existing Record

**Method 1 - Dropdown Selection**:

1. Click dropdown at bottom: `[Saved Records â–¼]`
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
  âš ï¸ Unsaved Changes Detected
  
  Do you want to save changes to [ROCK NAME]?
  
  [Yes] [No] [Cancel]
  ```

### 4. Deleting a Record

1. **Select Record** (via dropdown)

2. **Click [Delete]**

3. **Confirm Deletion**:
   
   ```
   âš ï¸ Delete Record?
   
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
ðŸ“Š Excel Export Options

Excel is already open with a workbook.

â—‹ Add to existing workbook
   (Adds worksheet to current file)

â—‹ Create new workbook
   (Opens new Excel window)

[OK] [Cancel]
```

**Exported Data Sections**:

1. **Rock Information**: Name, Type, Alias, Source
2. **Geology**: RMR, RQD, JRC, Porosity, Density
3. **Dynamic Properties**: E, Î½, K, G, Vp, Vs, FI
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
   â”Œâ”€ Rock Type Estimation Results â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”
   â”‚                                                 â”‚
   â”‚ Detected Rock Type: Granite                    â”‚
   â”‚ Category: Hard Igneous Rock                    â”‚
   â”‚ Confidence: 100%                               â”‚
   â”‚                                                 â”‚
   â”‚ â”Œâ”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”   â”‚
   â”‚ â”‚ Parameter â”‚ Min â”‚ Max â”‚ Most Likely      â”‚   â”‚
   â”‚ â”œâ”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”¼â”€â”€â”€â”€â”€â”¼â”€â”€â”€â”€â”€â”¼â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”¤   â”‚
   â”‚ â”‚ RMR       â”‚  75 â”‚  90 â”‚      82         â”‚   â”‚
   â”‚ â”‚ RQD       â”‚  85 â”‚ 100 â”‚      92         â”‚   â”‚
   â”‚ â”‚ JRC       â”‚   8 â”‚  12 â”‚      10         â”‚   â”‚
   â”‚ â””â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”˜   â”‚
   â”‚                                                 â”‚
   â”‚ Quality Descriptions:                          â”‚
   â”‚ â€¢ RMR 82: Very Good Rock Mass                 â”‚
   â”‚ â€¢ RQD 92: Excellent Quality                   â”‚
   â”‚ â€¢ JRC 10: Slightly Rough Joints               â”‚
   â”‚                                                 â”‚
   â”‚ [Apply Values] [Cancel]                        â”‚
   â””â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”˜
   ```

4. **Click [Apply Values]**
   
   - RMR, RQD, JRC fields populated with "Most Likely" values
   - Ready for further calculations

**Supported Rock Types** (22):

| Category        | Rock Types                                                     |
| --------------- | -------------------------------------------------------------- |
| **Igneous**     | Granite, Basalt, Diorite, Gabbro, Rhyolite, Andesite           |
| **Metamorphic** | Gneiss, Schist, Slate, Marble, Quartzite                       |
| **Sedimentary** | Limestone, Sandstone, Shale, Mudstone, Conglomerate, Siltstone |
| **Ores**        | Iron Ore, Hematite, Magnetite, Coal, Bauxite                   |

**Estimation Logic**:

| Rock Category                | RMR Range | RQD Range | JRC Range |
| ---------------------------- | --------- | --------- | --------- |
| **Hard Igneous/Metamorphic** | 75-90     | 85-100    | 8-12      |
| **Hard Sedimentary**         | 65-85     | 75-95     | 6-10      |
| **Medium Rocks**             | 50-70     | 60-80     | 10-14     |
| **Soft Rocks**               | 25-50     | 30-60     | 14-20     |
| **Ores**                     | 60-80     | 70-90     | 8-12      |
| **Unknown**                  | 40-70     | 50-80     | 10-15     |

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
   Rock Type: [IGNEOUS â–¼]
   Category: [HARD â–¼]
   ```

3. **Select Rock from List**
   
   ```
   Available Rocks:
   â€¢ GRANITE
   â€¢ BASALT
   â€¢ GABBRO
   â€¢ DOLERITE
   ```

4. **Choose Value Range**
   
   ```
   â—‹ Minimum values
   â— Typical values (recommended)
   â—‹ Maximum values
   ```

5. **Click [OK]**

6. **Result**: Form auto-populated with:
   
   ```
   Rock Name: GRANITE
   Alias: GRANITIC ROCK
   Rock Type: IGNEOUS
   Density: 2650 kg/mÂ³
   P-Wave Velocity: 5250 m/s
   S-Wave Velocity: 3000 m/s
   Static Tensile: 9 MPa
   Static Compressive: 100 MPa
   Dynamic Tensile: 15 MPa
   Dynamic Compressive: 170 MPa
   + Calculated E, Î½, K, G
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

- **Iron Ore (Hematite)**: Feâ‚‚Oâ‚ƒ Ore

- **Copper Ore (Chalcopyrite)**: CuFeSâ‚‚ Ore

- **Gold Ore (Quartz Hosted)**: Au Quartz Vein

- **Nickel Ore (Pentlandite)**: (Fe,Ni)â‚‰Sâ‚ˆ Ore

- **Coal**: Bituminous Coal

- **Bauxite**: Aluminum Ore

- **Zinc Ore (Sphalerite)**: ZnS Ore

- **Lead Ore (Galena)**: PbS Ore

- **Uranium Ore (Uraninite)**: UOâ‚‚ Ore

- **Silver Ore (Argentite)**: Agâ‚‚S Ore

- **Phosphate Rock**: Apatite Ore

- **Potash**: Sylvite Ore

- **Salt (Halite)**: Rock Salt
  
  </details>

### In-Situ Strength Calculations

**Purpose**: Calculate field-adjusted strengths accounting for rock mass conditions

**Requirements**:

- âœ… Young's Modulus (from calculations)
- âœ… Bulk Modulus (from calculations)
- âœ… Poisson's Ratio (from calculations)
- âœ… Fracture Index (from calculations)
- âœ… RMR (user input)
- âœ… RQD (user input)
- âœ… JRC (user input)
- âœ… Static Tensile OR Dynamic Tensile
- âœ… Static Compressive OR Dynamic Compressive

**Automatic Calculation**:

- Triggers automatically after wave velocity or modulus calculations
- Updates whenever any dependent parameter changes
- Uses default values for missing RMR/RQD/JRC (50/50/10) if not provided

**Fallback Logic**:

```
IF Static Tensile exists:
    Use Static Tensile
ELSE IF Dynamic Tensile exists:
    Estimate Static = Dynamic Ã— âˆš(DF_PP + DF_PT) / e^(1-Î½)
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

  In-Situ Tensile = 9 Ã— e^((1-0.25)Ã—0.6/100) Ã— 
                    âˆš((85Ã—95)/(100Ã—100)) Ã— (10/20) Ã— 
                    logâ‚â‚€(1.5+1)
                  = 9 Ã— 1.0045 Ã— 0.898 Ã— 0.5 Ã— 0.398
                  â‰ˆ 1.62 MPa
```

### Validation & Error Checking

**Real-Time Validation**:

1. **Input Range Checks**
   
   ```
   Young's Modulus: 10-120 GPa
   âš ï¸ Warning if outside range
   
   Poisson's Ratio: 0.04-0.50
   âš ï¸ Warning if outside range
   
   Density: 1500-4800 kg/mÂ³
   âš ï¸ Warning if outside range
   ```

2. **Physical Consistency**
   
   ```
   Vp > Vs (always required)
   âŒ Error if Vp â‰¤ Vs
   
   Poisson's ratio: 0 < Î½ < 0.5
   âŒ Error if Î½ â‰¥ 0.5 (incompressible)
   ```

3. **Crack Velocity Validation**
   
   ```
   V_crack = 0.38 Ã— Vs
   
   IF V_crack < 0.9 Ã— Vs:
       Display in BLACK (normal)
   
   ELSE IF 0.9Ã—Vs â‰¤ V_crack < Vs:
       Display in ORANGE (warning)
       âš ï¸ "Crack velocity is approaching S-wave velocity"
   
   ELSE IF V_crack â‰¥ Vs:
       Display in RED (error)
       âŒ "Crack velocity exceeds S-wave velocity - physically impossible"
   ```

**Color Coding System**:

| Color        | Meaning        | Action Required                     |
| ------------ | -------------- | ----------------------------------- |
| **Black**    | Normal value   | None                                |
| **Orange**   | Warning        | Review value, may be acceptable     |
| **Red**      | Error          | Correct input or check calculations |
| **Red Bold** | Unsaved change | Save or discard changes             |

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

- âœ… **Review input values**: Check Young's Modulus, Poisson's Ratio, Density
- âœ… **Verify units**: Ensure GPa, not Pa; kg/mÂ³, not g/cmÂ³
- âœ… **Check rock type**: Some ores have higher velocities
- âœ… **Accept if reasonable**: Click OK to proceed if values are correct for your material

---

#### 3. Excel Export Not Working

**Problem**: Excel doesn't open or error occurs

**Solutions**:

**A. Microsoft Excel Not Installed**

```
âŒ "Excel not installed or not accessible"

Solution: Install Microsoft Office with Excel
```

**B. Excel Already Open with Unsaved Changes**

```
âš ï¸ Excel has unsaved changes

Solution: 
1. Save or close current Excel workbook
2. Try export again
```

**C. Insufficient Permissions**

```
âŒ "Cannot create Excel instance"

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
C:\Program Files (x86)\Rock Properties Database\Help\index.htm

Solution:
1. Reinstall application
2. Or manually copy Help folder from installation source
```

**B. Browser not associated**

```
âš ï¸ "No default program is associated with HTML files"

Solution:
1. Right-click any .htm file
2. Open With â†’ Choose Another App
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

- âœ… RMR, RQD, JRC filled in?
- âœ… Static OR Dynamic strengths entered?
- âœ… Calculations performed (E, Î½, K, etc. populated)?
- âœ… Fracture Index calculated?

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

| Error Code   | Message                        | Cause                 | Solution                 |
| ------------ | ------------------------------ | --------------------- | ------------------------ |
| **VAL-001**  | "Required Fields Missing"      | RMR/RQD/JRC empty     | Fill in all three fields |
| **VAL-002**  | "Invalid numeric value"        | Non-numeric input     | Enter valid number       |
| **VAL-003**  | "Value outside expected range" | Input exceeds limits  | Check input and units    |
| **DB-001**   | "Database not initialized"     | Missing database file | Restart application      |
| **DB-002**   | "Duplicate record detected"    | Name already exists   | Use different name       |
| **CALC-001** | "Vp must be greater than Vs"   | Invalid velocities    | Check input values       |
| **CALC-002** | "Poisson's ratio invalid"      | Î½ â‰¥ 0.5            | Review inputs            |
| **EXP-001**  | "Excel not installed"          | Missing MS Office     | Install Excel            |
| **EXP-002**  | "Cannot create Excel instance" | COM error             | Run as Admin             |
| **HELP-001** | "Help file not found"          | Missing Help folder   | Reinstall application    |

---

# PART II: TECHNICAL REFERENCE

## Calculation Formulas

### Wave Velocity Calculations

#### Forward Calculation: E, Î½ â†’ Vp, Vs

**S-Wave Velocity**:

```
       ___________
      /     E
Vs = / â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
    âˆš  2Ï(1 + Î½)

where:
  E  = Young's Modulus (Pa)
  Ï  = Density (kg/mÂ³)
  Î½  = Poisson's Ratio (dimensionless)
```

**P-Wave Velocity**:

```
       ____________________
      /    E(1 - Î½)
Vp = / â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
    âˆš  Ï(1 + Î½)(1 - 2Î½)
```

**Vp/Vs Ratio**:

```
Vp       _______________
â”€â”€ =    /  2(1 - Î½)
Vs    âˆš   â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
          (1 - 2Î½)

Typical ranges:
  Vp/Vs = 1.4-1.6 for granite
  Vp/Vs = 1.7-1.9 for limestone
  Vp/Vs = 2.0-2.5 for soft rocks
```

#### Inverse Calculation: Vp, Vs â†’ E, Î½

**Poisson's Ratio**:

```
     VpÂ² - 2VsÂ²
Î½ = â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
    2(VpÂ² - VsÂ²)

Note: Requires Vp > Vs (always)
```

**Shear Modulus**:

```
Î¼ = ÏVsÂ²  (in Pa)

Convert to GPa:
Î¼(GPa) = ÏVsÂ² / 10â¹
```

**Young's Modulus**:

```
E = 2Î¼(1 + Î½)

In GPa:
E(GPa) = 2Î¼(GPa)(1 + Î½)
```

**Bulk Modulus**:

```
     E
K = â”€â”€â”€â”€â”€â”€â”€â”€
    3(1 - 2Î½)

Note: Undefined if Î½ â†’ 0.5 (incompressible)
```

### Elastic Moduli Relationships

**LamÃ©'s First Parameter**:

```
      EÎ½
Î» = â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
    (1 + Î½)(1 - 2Î½)

Interpretation:
  Î» relates to volumetric deformation
```

**P-Wave Modulus**:

```
M = Î» + 2Î¼

Also:
M = K + (4/3)Î¼

Relationship to Vp:
Vp = âˆš(M/Ï)
```

**Shear Modulus (alternative)**:

```
     E
Î¼ = â”€â”€â”€â”€â”€â”€â”€
    2(1 + Î½)

Also known as G (shear modulus)
```

### Fracture Index

**Formula**:

```
     3K - E
FI = â”€â”€â”€â”€â”€â”€â”€â”€
     3K + E

where:
  K = Bulk Modulus
  E = Young's Modulus
```

**Interpretation**:

| FI Range         | Rock Behavior      | Typical Rocks           |
| ---------------- | ------------------ | ----------------------- |
| FI < 0.2         | Brittle            | Quartzite, fresh basalt |
| 0.2 â‰¤ FI < 0.4 | Moderately brittle | Granite, limestone      |
| 0.4 â‰¤ FI < 0.6 | Transitional       | Sandstone, schist       |
| FI â‰¥ 0.6       | Ductile            | Shale, salt, coal       |

**Physical Meaning**:

- FI â†’ 0: Material resists volumetric strain (brittle)
- FI â†’ 1: Material allows volumetric strain (ductile)
- Related to Poisson effect and compressibility

### Decay Factors

**Poisson Decay Factor (DF_PP)**:

```
           e^(1-Î½)
DF_PP = â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
         e^(1+Î½)

Range: ~0.13 to ~0.75
```

**Fracture Decay Factor (DF_PT)**:

```
         1 - FI
DF_PT = â”€â”€â”€â”€â”€â”€â”€â”€
         1 + FI

Range: 0 to 1
```

### Dynamic Strength Calculations

#### Dynamic Tensile Strength

**Formula**:

```
                          e^(1-Î½)
DTS = Static_Tensile Ã— â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
                        âˆš(DF_PP + DF_PT)

Expanded:
                          e^(1-Î½)
DTS = Static_Tensile Ã— â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
                        ___________________________
                       /  e^(1-Î½)     1 - FI
                      âˆš   â”€â”€â”€â”€â”€â”€â”€ + â”€â”€â”€â”€â”€â”€â”€
                          e^(1+Î½)    1 + FI
```

**Typical Ratio**:

```
DTS / Static â‰ˆ 1.5 to 2.5

Interpretation:
  Dynamic loading increases apparent strength
  due to inertial effects and strain rate
```

#### Dynamic Compressive Strength

**Formula**:

```
                                e^(1-Î½_dyn)
DCS = Static_Compressive Ã— â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
                            âˆš(DF_PP + DF_PT)

Note: Uses Dynamic Poisson's Ratio (Î½_dyn)
      from wave velocity measurements
```

**Typical Ratio**:

```
DCS / Static â‰ˆ 1.6 to 2.8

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
BR = â”€â”€â”€â”€â”€â”€â”€â”€â”€
       1 + Î½

Range: ~0.3 to ~1.5

Physical meaning:
  - Relates fracture tendency to Poisson effect
  - Higher BR = more fracture-prone
```

#### Elasticity Index

**Formula**:

```
     E
EI = â”€â”€â”€
     K

Range: ~1.5 to ~3.0

Interpretation:
  EI = 1.5  â†’ High compressibility
  EI = 2.25 â†’ Typical
  EI = 3.0  â†’ Low compressibility
```

#### In-Situ Dynamic Tensile Strength

**Complete Formula**:

```
InSitu_Tensile = Static_Tensile Ã— 
                 e^((1-Î½)Ã—BR/100) Ã— 
                 _______________
                âˆš (RMR Ã— RQD)      JRC
                  â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€  Ã— â”€â”€â”€â”€â”€  Ã— logâ‚â‚€(EI + 1)
                   (100 Ã— 100)     20
```

**Components**:

1. **Base Strength**: Static_Tensile
2. **Rate Effect**: e^((1-Î½)Ã—BR/100)
3. **Rock Mass Quality**: âˆš((RMRÃ—RQD)/10000)
4. **Joint Roughness**: JRC/20
5. **Elasticity Effect**: logâ‚â‚€(EI+1)

**Typical Ratio**:

```
InSitu / Static â‰ˆ 0.4 to 0.8

Reduction due to:
  - Rock mass discontinuities
  - Weathering effects
  - Scale effects
```

#### In-Situ Dynamic Compressive Strength

**Complete Formula**:

```
InSitu_Compressive = Static_Compressive Ã— 
                     e^((1-Î½)Ã—BR/100) Ã— 
                     _______________
                    âˆš (RMR Ã— RQD)        JRC
                      â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€  Ã— (1 + â”€â”€â”€â”€) Ã— logâ‚â‚€(EI + 10)
                       (100 Ã— 100)        20
```

**Difference from Tensile**:

- Uses (1 + JRC/20) instead of (JRC/20)
  â†’ Joints have less effect in compression
- Uses logâ‚â‚€(EI + 10) instead of logâ‚â‚€(EI + 1)
  â†’ Different elasticity scaling

**Typical Ratio**:

```
InSitu / Static â‰ˆ 0.5 to 0.9

Better preservation than tensile due to:
  - Joint closure under compression
  - Friction mobilization
```

### In-Situ Crack Velocity

**Formula**:

```
V_crack = 0.38 Ã— Vs

Rayleigh wave velocity approximation
```

**Validation Logic**:

```
IF V_crack < 0.9 Ã— Vs:
    Status = NORMAL (black)

ELSE IF 0.9Ã—Vs â‰¤ V_crack < Vs:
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
  V_crack â‰¤ 0.577 Ã— Vp  (Longitudinal limit)
  V_crack â‰¤ 0.934 Ã— Vs  (Shear limit)
  V_crack â‰¤ VR          (Rayleigh limit)

where VR â‰ˆ 0.92Ã—Vs for most rocks
```

### Travel Time Calculations

**Single Trip Time**:

```
         Distance
t_single = â”€â”€â”€â”€â”€â”€â”€â”€â”€
           Velocity

For P-wave: t_P = D / Vp
For S-wave: t_S = D / Vs
```

**Round Trip Time**:

```
             2 Ã— Distance
t_roundtrip = â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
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

| Column                   | Data Type | Constraints                 | Units  | Range     | Description                  |
| ------------------------ | --------- | --------------------------- | ------ | --------- | ---------------------------- |
| **Id**                   | INTEGER   | PRIMARY KEY, AUTO INCREMENT | -      | 1+        | Unique identifier            |
| **RockName**             | TEXT      | NOT NULL                    | -      | -         | Rock/ore name (UPPERCASE)    |
| **Alias**                | TEXT      | NULLABLE                    | -      | -         | Alternative name             |
| **RockType**             | TEXT      | NULLABLE                    | -      | -         | Classification               |
| **InformationSource**    | TEXT      | NULLABLE                    | -      | -         | Data provenance              |
| **RMR**                  | REAL      | NULLABLE                    | -      | 0-100     | Rock Mass Rating             |
| **RQD**                  | REAL      | NULLABLE                    | %      | 0-100     | Rock Quality Designation     |
| **JRC**                  | REAL      | NULLABLE                    | -      | 0-20      | Joint Roughness Coefficient  |
| **Porosity**             | REAL      | NULLABLE                    | %      | 0-50      | Porosity                     |
| **GeologyDensity**       | REAL      | NULLABLE                    | kg/mÂ³ | 1000-8000 | Bulk density                 |
| **DynamicYoungsModulus** | REAL      | NULLABLE                    | GPa    | 10-120    | Young's modulus              |
| **DynamicPoissonsRatio** | REAL      | NULLABLE                    | -      | 0.04-0.50 | Poisson's ratio              |
| **DynamicBulkModulus**   | REAL      | NULLABLE                    | GPa    | 5-80      | Bulk modulus                 |
| **DynamicShearModulus**  | REAL      | NULLABLE                    | GPa    | 5-60      | Shear modulus                |
| **DynamicPWaveVelocity** | REAL      | NULLABLE                    | m/s    | 2000-7300 | P-wave velocity              |
| **DynamicSWaveVelocity** | REAL      | NULLABLE                    | m/s    | 1000-5500 | S-wave velocity              |
| **StaticTensile**        | REAL      | NULLABLE                    | MPa    | 0.5-20    | Static tensile strength      |
| **StaticCompressive**    | REAL      | NULLABLE                    | MPa    | 5-350     | Static compressive strength  |
| **DynamicTensile**       | REAL      | NULLABLE                    | MPa    | 1-35      | Dynamic tensile strength     |
| **DynamicCompressive**   | REAL      | NULLABLE                    | MPa    | 10-500    | Dynamic compressive strength |
| **InSituTensile**        | REAL      | NULLABLE                    | MPa    | 0.2-15    | In-situ tensile strength     |
| **InSituCompressive**    | REAL      | NULLABLE                    | MPa    | 5-300     | In-situ compressive strength |
| **FractureIndex**        | REAL      | NULLABLE                    | -      | 0-1       | Fracture index               |
| **InSituCrackVelocity**  | REAL      | NULLABLE                    | m/s    | 400-2000  | Crack propagation velocity   |
| **BreakRate**            | REAL      | NULLABLE                    | -      | 0-2       | Break rate parameter         |
| **ElasticityIndex**      | REAL      | NULLABLE                    | -      | 1-4       | E/K ratio                    |
| **DateCreated**          | TEXT      | NOT NULL                    | -      | -         | ISO 8601 timestamp           |
| **DateModified**         | TEXT      | NOT NULL                    | -      | -         | ISO 8601 timestamp           |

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
  C:\Program Files (x86)\Rock Properties Database\RockOreProperties.db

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
3. Return best match if similarity â‰¥ 60%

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
   Welcome Screen â†’ Click [Next]
   License Agreement â†’ Accept and [Next]
   Install Location â†’ Default: C:\Program Files (x86)\Rock Properties Database\
   Start Menu Folder â†’ Default: Rock Properties Database
   Additional Tasks:
     â˜‘ Create desktop icon
     â˜‘ Launch application after installation
   Click [Install]
   ```

4. **Completion**
   
   ```
   Installation complete!
   â˜‘ Launch Rock Properties Database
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
\\server\software\RockOreProperties\RockOrePropertiesDatabase_Setup.exe

# Execute from network
\\server\software\RockOreProperties\RockOrePropertiesDatabase_Setup.exe /SILENT /DIR="C:\Program Files (x86)\RockOreProperties"
```

### Uninstallation

#### Method 1: Windows Settings

```
Settings â†’ Apps â†’ Apps & features
Search: RockOreProperties
Click: Rock Properties Database
Click: Uninstall
```

#### Method 2: Control Panel

```
Control Panel â†’ Programs â†’ Programs and Features
Select: Rock Properties Database
Click: Uninstall
```

#### Method 3: Silent Uninstall

```powershell
# Find uninstall string in registry
$uninstallPath = Get-ItemProperty "HKLM:\Software\Microsoft\Windows\CurrentVersion\Uninstall\*" | 
    Where-Object DisplayName -like "*RockOreProperties*" | 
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
%APPDATA%\Rock Properties Database\Logs\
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

$sourceDb = "C:\Program Files (x86)\Rock Properties Database\RockOreProperties.db"
$backupDir = "C:\Backups\RockOreProperties"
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

Register-ScheduledTask -TaskName "Database Backup" -Action $action -Trigger $trigger -Principal $principal -Settings $settings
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
$backupFile = "C:\Backups\RockOreProperties\RockOreProperties_20260115_140000.db"

# 3. Replace current database
$currentDb = "C:\Program Files (x86)\Rock Properties Database\RockOreProperties.db"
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

| Shortcut   | Action             | Context           |
| ---------- | ------------------ | ----------------- |
| **Ctrl+N** | New Record         | Main form         |
| **Ctrl+S** | Save/Update Record | Main form         |
| **Ctrl+E** | Export to Excel    | Main form         |
| **F1**     | Help               | Anywhere (future) |
| **F5**     | Refresh List       | Main form         |
| **Delete** | Delete Record      | Main form         |
| **Escape** | Cancel             | Dialogs           |
| **Enter**  | OK / Accept        | Dialogs           |

---

## Appendix B: File Locations

| File/Folder     | Location                                           | Purpose                |
| --------------- | -------------------------------------------------- | ---------------------- |
| **Application** | `C:\Program Files (x86)\Rock Properties Database\` | Installation directory |
| **Executable**  | `RockOrePropertiesDatabase.exe`                    | Main application       |
| **Database**    | `RockOreProperties.db`                             | User data              |
| **Template DB** | `RockOreProperties_Template.db`                    | Empty database schema  |
| **Help System** | `Help\` folder                                     | HTML help files        |
| **Icon**        | `AEGIS.ico`                                        | Application icon       |
| **License**     | `LICENSE.txt`                                      | License agreement      |
| **Backups**     | User-defined                                       | Database backups       |

---

## Appendix C: Support Resources

### Documentation

- **User Guide**: This manual
- **Help System**: Built-in HTML help (F1 or Help button)
- **Formula Reference**: Help â†’ Calculation Formulas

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
