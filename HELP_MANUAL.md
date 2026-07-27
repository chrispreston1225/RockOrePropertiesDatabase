# Rock & Ore Properties Database - Help Manual

**Version:** 1.0  
**Last Updated:** January 2026  
**Application:** RockOrePropertiesDatabase

---

## Table of Contents

1. [Overview](#1-overview)
2. [Getting Started](#2-getting-started)
3. [Input Fields](#3-input-fields)
4. [Output Results](#4-output-results)
5. [Rock Properties Database](#5-rock-properties-database)
6. [Troubleshooting](#6-troubleshooting)
7. [Formulas Reference](#7-formulas-reference)

---

## 1. Overview

### Purpose
Rock & Ore Properties Database is a specialized engineering tool for calculating rock mechanical properties and wave velocities based on geological and seismic parameters. The application combines theoretical calculations with an extensive database of rock and ore properties to support geotechnical engineering, mining, and geological assessments.

### Key Features
- **Automatic Calculations**: Real-time computation as you type
- **Extensive Database**: 50+ rock types with complete property sets
- **Wave Velocity Analysis**: P-wave and S-wave calculations
- **Modulus Calculations**: Young's, Bulk, and Shear modulus computation
- **DevExpress Interface**: Modern, professional UI controls

### Target Users
- Geotechnical Engineers
- Mining Engineers
- Geologists
- Rock Mechanics Specialists
- Seismic Analysts

---

## 2. Getting Started

### System Requirements
- Windows 7 or later
- .NET Framework 4.7.2 or higher
- 50 MB available disk space
- 1024x768 minimum screen resolution

### First Launch
1. Start the application
2. The main window displays two input sections:
   - **Input Parameters**: Density and velocity inputs
   - **Velocity Input**: Seismic wave velocity parameters
3. All calculations run automatically when valid data is entered
4. Click **Help** button for this documentation

### Quick Start Example
**Try these sample values:**
- Density (kg/m³): 2650
- P-Wave Velocity (m/s): 5500
- S-Wave Velocity (m/s): 3200

**Expected Results:**
- Dynamic Young's Modulus: ~72 GPa
- Poisson's Ratio: ~0.24
- Rock Type Estimate: Granite (medium quality)

---

## 3. Input Fields

### Input Parameters Group

#### Density (kg/m³)
**Purpose:** Rock bulk density  
**Range:** 1500 - 8000 kg/m³  
**Typical Values:**
- Sedimentary rocks: 2200-2700 kg/m³
- Igneous rocks: 2500-3000 kg/m³
- Metamorphic rocks: 2600-3100 kg/m³
- Metal ores: 3500-8000 kg/m³

#### P-Wave Velocity (m/s)
**Purpose:** Longitudinal wave velocity (compression wave)  
**Range:** 1500 - 8000 m/s  
**Typical Values:**
- Weathered rock: 1500-3000 m/s
- Good quality rock: 4000-6000 m/s
- Massive crystalline rock: 6000-8000 m/s

#### S-Wave Velocity (m/s)
**Purpose:** Transverse wave velocity (shear wave)  
**Range:** 800 - 4500 m/s  
**Typical Values:**
- Generally 55-65% of P-wave velocity
- Weathered rock: 800-1800 m/s
- Good quality rock: 2200-3500 m/s

### Velocity Input Group

#### Seismic P-Wave Velocity (m/s)
**Purpose:** Field-measured longitudinal wave velocity  
**Range:** 1500 - 8000 m/s  
**Use:** Alternative input for P-wave velocity from seismic surveys

#### Seismic S-Wave Velocity (m/s)
**Purpose:** Field-measured transverse wave velocity  
**Range:** 800 - 4500 m/s  
**Use:** Alternative input for S-wave velocity from seismic surveys

### Input Validation
- All fields accept numeric values only
- Decimal values supported (use period as separator)
- Invalid entries are highlighted
- Calculations run automatically when all required fields are filled

---

## 4. Output Results

### Calculated Properties

#### Dynamic Young's Modulus (GPa)
**Formula:** E = ρ × Vs² × (3Vp² - 4Vs²) / (Vp² - Vs²)  
**Description:** Elastic modulus under dynamic loading  
**Typical Range:**
- Soft rock: 5-25 GPa
- Medium rock: 25-50 GPa
- Hard rock: 50-100 GPa

#### Dynamic Poisson's Ratio
**Formula:** ν = (Vp² - 2Vs²) / (2(Vp² - Vs²))  
**Description:** Ratio of lateral to axial strain  
**Typical Range:** 0.15 - 0.35
- Low: 0.15-0.20 (competent rock)
- Medium: 0.20-0.30 (average rock)
- High: 0.30-0.35 (weak/weathered rock)

#### Dynamic Bulk Modulus (GPa)
**Formula:** K = ρ × (Vp² - 4Vs²/3)  
**Description:** Resistance to volume change under pressure  
**Typical Range:**
- Soft rock: 10-40 GPa
- Medium rock: 40-70 GPa
- Hard rock: 70-120 GPa

#### Dynamic Shear Modulus (GPa)
**Formula:** G = ρ × Vs²  
**Description:** Resistance to shear deformation  
**Typical Range:**
- Soft rock: 2-15 GPa
- Medium rock: 15-35 GPa
- Hard rock: 35-60 GPa

### Rock Type Estimation
Based on calculated properties, the application estimates:
- **Rock Type**: Best match from database
- **Quality Level**: Strength/weathering classification
- **Confidence**: Match accuracy indicator

### Interactive Features
- Real-time calculation updates
- Clear button to reset all fields
- Copy/paste support in all fields
- Tab navigation between fields

---

## 5. Rock Properties Database

### Database Coverage
The application includes comprehensive data for:

#### Igneous Rocks
- Granite (soft, medium, hard)
- Basalt (soft, medium, hard)
- Gabbro (soft, medium, hard)
- Diorite (soft, medium, hard)
- Andesite (soft, medium, hard)
- Rhyolite (soft, medium, hard)
- Peridotite (soft, medium, hard)
- Norite (soft, medium, hard)

#### Sedimentary Rocks
- Sandstone (soft, medium, hard)
- Limestone (soft, medium, hard)
- Dolomite (soft, medium, hard)
- Shale (soft, medium, hard)
- Mudstone (soft, medium, hard)
- Siltstone (soft, medium, hard)

#### Metamorphic Rocks
- Quartzite (soft, medium, hard)
- Marble (soft, medium, hard)
- Schist (soft, medium, hard)
- Gneiss (soft, medium, hard)
- Slate (medium, hard)
- Amphibolite (soft, medium, hard)

#### Metal Ores
- Iron Ore (Hematite, Magnetite)
- Copper Ore (Chalcopyrite, Bornite, Chalcocite)
- Lead Ore (Galena)
- Zinc Ore (Sphalerite)
- Gold Ore
- Silver Ore
- Nickel Ore
- Bauxite (Aluminum Ore)
- Chromite
- Manganese Ore

#### Industrial Minerals
- Phosphate Rock
- Potash
- Salt
- Gypsum

### Property Data Included
For each rock type:
- Density range (kg/m³)
- P-wave velocity range (m/s)
- S-wave velocity range (m/s)
- Young's modulus (GPa)
- Poisson's ratio
- Tensile strength (MPa)
- Compressive strength (MPa)
- Hardness classification

---

## 6. Troubleshooting

### Problem: Outputs Blank
**Solution:** Ensure all input fields contain valid numeric values - calculations run automatically when complete data is entered

### Problem: Unrealistic Modulus Values
**Solution:**
- Verify density units (kg/m³, not g/cm³)
- Check velocity units (m/s, not km/s)
- Ensure S-wave < P-wave velocity

### Problem: Negative Poisson's Ratio
**Solution:** Check that Vp > √2 × Vs (physical requirement)

### Problem: Cannot Enter Decimal Values
**Solution:** Use period (.) as decimal separator, not comma

### Problem: Input Fields Disabled
**Solution:** Restart application - DevExpress controls may need reinitialization

### Problem: Clear Button Not Working
**Solution:** Click Clear, then manually verify all fields are empty - some fields may retain focus

### Problem: No Rock Type Estimation
**Solution:** Ensure all three inputs (density, Vp, Vs) are within valid ranges for database matching

### Problem: Application Hangs
**Solution:**
- Check for extremely large input values (>100,000)
- Restart application
- Verify .NET Framework 4.7.2 is installed

---

## 7. Formulas Reference

### Dynamic Young's Modulus
```
E = ρ × Vs² × (3Vp² - 4Vs²) / (Vp² - Vs²)
```
Where:
- E = Young's modulus (GPa when ρ in g/cm³ and V in km/s)
- ρ = Density
- Vp = P-wave velocity
- Vs = S-wave velocity

### Dynamic Poisson's Ratio
```
ν = (Vp² - 2Vs²) / (2(Vp² - Vs²))
```
Where:
- ν = Poisson's ratio (dimensionless)
- Vp = P-wave velocity
- Vs = S-wave velocity

### Dynamic Bulk Modulus
```
K = ρ × (Vp² - 4Vs²/3)
```
Where:
- K = Bulk modulus (GPa)
- ρ = Density (g/cm³)
- Vp = P-wave velocity (km/s)
- Vs = S-wave velocity (km/s)

### Dynamic Shear Modulus
```
G = ρ × Vs²
```
Where:
- G = Shear modulus (GPa)
- ρ = Density (g/cm³)
- Vs = S-wave velocity (km/s)

### Relationship Between Moduli
```
E = 2G(1 + ν)
E = 3K(1 - 2ν)
```

### Vp/Vs Ratio
```
Vp/Vs = √((2 - 2ν) / (1 - 2ν))
```
Typical values:
- Competent rock: 1.6-1.8
- Average rock: 1.8-2.0
- Weak rock: 2.0-2.5

---

## Quick Reference

**Default Test Values:** Density 2650 kg/m³, Vp 5500 m/s, Vs 3200 m/s (Granite medium)

**Expected Result:** E ~72 GPa, ν ~0.24, K ~56 GPa, G ~27 GPa

**Units Summary:**
- Density: kg/m³ (kilograms per cubic meter)
- Velocity: m/s (meters per second)
- Modulus: GPa (gigapascals)
- Strength: MPa (megapascals)

**Workflow:** Input data → Auto-calculate → Review results → Clear for new calculation

**More Help:** Contact support or consult geotechnical engineering references for property interpretation

---

**End of Help Manual**
