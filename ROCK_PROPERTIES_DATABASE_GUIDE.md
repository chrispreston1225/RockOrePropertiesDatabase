# Rock Properties Database Feature

## Overview
The Rock Properties Database feature allows users to select from a comprehensive database of rock and ore types and automatically populate material properties into the Rock/Ore Properties Analyzer.

## Features

### Database Contents
The database includes properties for the following rock types:

#### Igneous Rocks (Hard)
- Granite
- Basalt
- Gabbro
- Dolerite

#### Sedimentary Rocks
- **Hard**: Limestone, Dolomite
- **Medium**: Sandstone, Siltstone
- **Soft**: Shale, Mudstone

#### Metamorphic Rocks
- **Hard**: Quartzite, Gneiss
- **Medium**: Schist, Slate

#### Ore Bodies
- Iron Ore (Hematite) - Hard
- Copper Ore (Chalcopyrite) - Hard
- Gold Ore (Quartz Hosted) - Hard
- Nickel Ore (Pentlandite) - Hard
- Coal - Soft

### Properties Included
For each rock/ore type, the database contains:
1. **P-Wave Velocity** (m/s) - Min, Typical, Max
2. **S-Wave Velocity** (m/s) - Min, Typical, Max
3. **Bulk Density** (kg/m³) - Min, Typical, Max
4. **Dynamic Tensile Strength** (MPa) - Min, Typical, Max
5. **Dynamic Compressive Strength** (MPa) - Min, Typical, Max

### Calculated Properties
The system automatically calculates:
- **Young's Modulus** (GPa) - Calculated from wave velocities and density
  - Formula: E = ρ × Vs² × (3Vp² - 4Vs²) / (Vp² - Vs²)
- **Poisson's Ratio** - Calculated from P-wave and S-wave velocities
  - Formula: ν = (Vp² - 2Vs²) / (2(Vp² - Vs²))

## How to Use

### Step 1: Access the Database
1. Enter a rock name in the "Rock/Ore Name" field (optional)
2. Click the blue "A" button next to the Rock/Ore Name field
3. The "Select Properties Range" dialog will open

### Step 2: Filter and Select
1. **Filter by Rock Type**: Choose from ALL, IGNEOUS, SEDIMENTARY, METAMORPHIC, or ORE
2. **Filter by Category**: Choose from ALL, HARD, MEDIUM, or SOFT
3. **Select a Rock**: Click on a rock type from the filtered list

### Step 3: Choose Value Range
Select one of three ranges:
- **Minimum (Conservative)**: Lower bound values, suitable for conservative designs
- **Typical (Recommended)**: Average values, most commonly used
- **Maximum (Optimistic)**: Upper bound values, optimistic scenarios

### Step 4: Apply
1. Click "OK" to apply the selected properties
2. The following fields will be automatically populated:
   - Bulk Density (Geology section)
   - P-Wave Velocity (Dynamic Characteristics)
   - S-Wave Velocity (Dynamic Characteristics)
   - Dynamic Tensile Strength (Local Strengths)
   - Dynamic Compressive Strength (Local Strengths)
   - Young's Modulus (calculation inputs)
   - Poisson's Ratio (calculation inputs)

## Example Usage

### Example 1: Granite Properties
1. Click the "A" button
2. Filter: Rock Type = "IGNEOUS", Category = "HARD"
3. Select "GRANITE (IGNEOUS - HARD)"
4. Choose "Typical (Recommended)"
5. Click OK

**Result:**
- P-Wave Velocity: 5250 m/s
- S-Wave Velocity: 3000 m/s
- Density: 2650 kg/m³
- Young's Modulus: ~72 GPa (calculated)
- Poisson's Ratio: ~0.26 (calculated)
- Dynamic Tensile: 15 MPa
- Dynamic Compressive: 170 MPa

### Example 2: Coal Properties
1. Click the "A" button
2. Filter: Rock Type = "ORE", Category = "SOFT"
3. Select "COAL (ORE - SOFT)"
4. Choose "Typical (Recommended)"
5. Click OK

**Result:**
- P-Wave Velocity: 2000 m/s
- S-Wave Velocity: 1150 m/s
- Density: 1350 kg/m³
- Young's Modulus: ~1.5 GPa (calculated)
- Poisson's Ratio: ~0.29 (calculated)
- Dynamic Tensile: 3 MPa
- Dynamic Compressive: 30 MPa

## Technical Notes

### Wave Velocity Relationships
The relationship between P-wave (Vp) and S-wave (Vs) velocities is governed by:
- Vp/Vs ratio typically ranges from 1.5 to 2.0 for rocks
- Higher ratios indicate higher Poisson's ratios
- Lower ratios indicate more competent, brittle materials

### Density Ranges
- Igneous rocks: 2600-3050 kg/m³
- Sedimentary rocks: 2000-2900 kg/m³
- Metamorphic rocks: 2500-2900 kg/m³
- Ore bodies: 1200-5300 kg/m³ (highly variable)

### Strength Categories
- **Hard**: Compressive strength > 100 MPa
- **Medium**: Compressive strength 30-120 MPa
- **Soft**: Compressive strength < 80 MPa

## Data Sources
The typical values in this database are based on:
- Engineering rock mechanics literature
- ISRM (International Society for Rock Mechanics) standards
- Mining industry standard references
- Geotechnical engineering handbooks

## Customization
To add or modify rock types:
1. Open `RockPropertiesDatabase.cs`
2. Add new entries in the `InitializeDatabase()` method
3. Follow the existing format with Range objects for Min, Max, and Typical values
4. Rebuild the project

## Benefits
- **Quick Data Entry**: Populate multiple fields with a single selection
- **Consistency**: Ensures related properties (velocities, density, moduli) are physically consistent
- **Reference Values**: Provides industry-standard typical values
- **Flexibility**: Choose conservative, typical, or optimistic values based on project requirements
- **Education**: Learn typical property ranges for different rock types

## Version History
- **v1.0** (Current): Initial release with 20 rock/ore types
  - 4 Igneous rocks
  - 6 Sedimentary rocks
  - 4 Metamorphic rocks
  - 5 Ore types
  - Full property ranges for all types
