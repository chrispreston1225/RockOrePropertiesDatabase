# AEGIS Rock/Ore Properties Database - Complete Solution Summary

**Version**: 2.1.0  
**Last Updated**: January 2026  
**Framework**: .NET Framework 4.7.2  
**Platform**: Windows Desktop Application  
**Database**: SQLite (Local Storage)

---

## 📋 Table of Contents

1. [Executive Summary](#executive-summary)
2. [System Architecture](#system-architecture)
3. [Core Components](#core-components)
4. [Feature Overview](#feature-overview)
5. [Technical Implementation](#technical-implementation)
6. [Database Schema](#database-schema)
7. [Calculation Formulas](#calculation-formulas)
8. [Data Flow](#data-flow)
9. [Deployment & Installation](#deployment--installation)
10. [Development History](#development-history)

---

## 📊 Executive Summary

### Purpose
The AEGIS Rock/Ore Properties Database is a comprehensive desktop application designed for geological engineers, mining professionals, and geotechnical researchers to analyze, calculate, and manage rock and ore mechanical properties.

### Key Capabilities
- **AI-Powered Rock Classification**: Intelligent rock type estimation with fuzzy matching
- **Advanced Calculations**: Dynamic and static strength calculations, wave velocity analysis, in-situ properties
- **Integrated Database**: SQLite-based storage with full CRUD operations
- **Excel Integration**: Multi-tab export with smart worksheet management
- **Comprehensive Help System**: DrExplain-powered HTML help with 50+ topics
- **Professional Installer**: Inno Setup-based installer with auto-uninstall

### Target Users
- Geological Engineers
- Mining Engineers
- Geotechnical Researchers
- Rock Mechanics Specialists
- Mine Planning Professionals

---

## 🏗 System Architecture

### Application Structure

```
RockOrePropertiesDatabase/
├── Core Forms
│   ├── Form1.cs (Main Application Form)
│   ├── Form2.cs (Rock Properties Range Selector)
│   ├── RockEstimateResults.cs (AI Estimation Results)
│   ├── RMRCorrelationResults.cs (RMR Correlation Display)
│   └── GraphicsValues.cs (Graphics Visualization)
│
├── Data Layer
│   ├── DatabaseHelper.cs (SQLite operations)
│   ├── RockData.cs (Data model)
│   ├── RockPropertiesDatabase.cs (Reference database with 26 rock/ore types)
│   └── CreateTemplateDb.cs (Database initialization)
│
├── Business Logic
│   ├── RockTypeEstimator.cs (AI fuzzy matching)
│   └── RockPropertyAI.cs (Property estimation logic)
│
├── UI Components
│   └── CustomProgressBar.cs (Custom progress indicator)
│
├── Help System
│   ├── Help/ (HTML help files from DrExplain)
│   └── Help_Source/ (Markdown documentation)
│
└── Installation
	├── Installer/ (Inno Setup scripts)
	└── Build scripts (PowerShell & Batch)
```

### Technology Stack

| Component | Technology | Purpose |
|-----------|------------|---------|
| **Framework** | .NET Framework 4.7.2 | Application runtime |
| **UI** | Windows Forms | User interface |
| **Database** | SQLite via System.Data.SQLite | Data persistence |
| **Excel Export** | Microsoft.Office.Interop.Excel | Excel integration |
| **Help System** | DrExplain HTML | User documentation |
| **Installer** | Inno Setup 6+ | Application installer |
| **Version Control** | Git/GitHub | Source control |

---

## 🔧 Core Components

### 1. **Form1.cs - Main Application**
**Lines of Code**: ~3,990  
**Purpose**: Primary application interface and calculation engine

**Key Sections**:
- **Rock/Ore Information**: Name, alias, type, source
- **Geology & Structure**: RMR, RQD, JRC, density, porosity
- **Calculate Wave Velocities**: Forward calculation (E,ν → Vp,Vs)
- **Calculate Modulus from Wave Velocities**: Inverse calculation (Vp,Vs → E,ν)
- **Dynamic Characteristics**: Auto-calculated moduli and velocities
- **Local Strengths**: Static and dynamic tensile/compressive strengths
- **Results Grid**: Tabular display of all calculated properties
- **Database Controls**: Add, Update, Delete, Refresh, Export

**Key Methods**:
```csharp
// Calculation Methods
btnCalculate_Click()                  // Forward: E,ν → Vp,Vs
btnCalculateFromVelocity_Click()      // Inverse: Vp,Vs → E,ν
TryCalculateDynamicTensileStrength()  // Dynamic from static
TryCalculateInSituDynamicTensileStrength()  // In-situ calculations

// Database Methods
btnAddRecord_Click()                  // Save new record (with validation)
btnUpdateRecord_Click()               // Update existing record
LoadRecord(int id)                    // Load record from database

// AI Methods
btnEstimateValues_Click()             // Rock type estimation
btnAIRockOreType_Click()              // Rock properties selector (Form2)
```

### 2. **Form2.cs - Rock Properties Range Selector**
**Purpose**: Modal dialog for selecting rock/ore properties from reference database

**Features**:
- Filter by rock type (IGNEOUS, SEDIMENTARY, METAMORPHIC, ORE)
- Filter by category (HARD, MEDIUM, SOFT)
- Select value range (MIN, TYPICAL, MAX)
- Auto-populates main form with selected properties

**Database Integration**:
- Uses `RockPropertiesDatabase.cs` for reference data
- Returns selected rock and range to Form1

### 3. **RockPropertiesDatabase.cs - Reference Database**
**Purpose**: In-memory reference database of rock/ore properties

**Contains 26 Rock/Ore Types**:

#### Igneous (4)
- Granite, Basalt, Gabbro, Dolerite

#### Sedimentary (6)
- Limestone, Dolomite, Sandstone, Siltstone, Shale, Mudstone

#### Metamorphic (4)
- Quartzite, Gneiss, Schist, Slate

#### Ores & Minerals (12)
- Iron Ore (Hematite)
- Copper Ore (Chalcopyrite)
- Gold Ore (Quartz Hosted)
- Nickel Ore (Pentlandite)
- Coal (Bituminous)
- Bauxite (Aluminum)
- Zinc Ore (Sphalerite)
- Lead Ore (Galena)
- Uranium Ore (Uraninite)
- Silver Ore (Argentite)
- Phosphate Rock (Apatite)
- Potash (Sylvite)
- Salt (Halite)

**Each Entry Includes**:
- Rock name and alias
- Rock type and category
- P-wave velocity range (m/s)
- S-wave velocity range (m/s)
- Density range (kg/m³)
- Static tensile strength (MPa)
- Static compressive strength (MPa)
- Dynamic tensile strength (MPa)
- Dynamic compressive strength (MPa)

### 4. **DatabaseHelper.cs - SQLite Operations**
**Purpose**: Complete database abstraction layer

**Key Methods**:
```csharp
AddRockData(RockData data)           // INSERT
UpdateRockData(RockData data)        // UPDATE
DeleteRockData(int id)               // DELETE
GetAllRockData()                     // SELECT all
GetRockDataById(int id)              // SELECT by ID
FindDuplicates(string name, string alias)  // Duplicate detection
```

**Connection Management**:
- Connection string: `Data Source=RockOreProperties.db;Version=3;`
- Automatic table creation if not exists
- Proper resource disposal (using statements)

### 5. **RockTypeEstimator.cs - AI Classification**
**Purpose**: Fuzzy string matching for rock type recognition

**Algorithm**:
1. Levenshtein distance calculation
2. Similarity scoring (0-100%)
3. Best match selection (threshold: 60%)
4. Fallback to "Unknown" if no match

**Supported Rock Types** (22):
- Igneous: Granite, Basalt, Diorite, Gabbro, Rhyolite, Andesite
- Metamorphic: Gneiss, Schist, Slate, Marble, Quartzite
- Sedimentary: Limestone, Sandstone, Shale, Mudstone, Conglomerate, Siltstone
- Ores: Iron Ore, Hematite, Magnetite, Coal, Bauxite

### 6. **RockData.cs - Data Model**
**Purpose**: Entity class for database records

**Properties**:
```csharp
// Identity
int Id
string RockName
string Alias
string RockType
string InformationSource

// Geology
double? RMR, RQD, JRC
double? Porosity
double? GeologyDensity

// Dynamic Properties
double? DynamicYoungsModulus
double? DynamicPoissonsRatio
double? DynamicBulkModulus
double? DynamicShearModulus
double? DynamicPWaveVelocity
double? DynamicSWaveVelocity

// Strengths
double? StaticTensile, StaticCompressive
double? DynamicTensile, DynamicCompressive
double? InSituTensile, InSituCompressive

// Additional Properties
double? FractureIndex
double? InSituCrackVelocity
double? BreakRate
double? ElasticityIndex

// Metadata
DateTime DateCreated
DateTime DateModified
```

---

## ⚡ Feature Overview

### 1. **Wave Velocity Calculations**

#### Forward Calculation (E,ν → Vp,Vs)
**Inputs**: Young's Modulus (GPa), Poisson's Ratio, Density (kg/m³)

**Formulas**:
```
Vs = √(E / (2ρ(1 + ν)))
Vp = √(E(1 - ν) / (ρ(1 + ν)(1 - 2ν)))
```

**Outputs**:
- S-wave velocity (m/s)
- P-wave velocity (m/s)
- Vp/Vs ratio
- Travel times (optional)

#### Inverse Calculation (Vp,Vs → E,ν)
**Inputs**: P-wave velocity, S-wave velocity, Density

**Formulas**:
```
ν = (Vp² - 2Vs²) / (2(Vp² - Vs²))
μ = ρVs²
E = 2μ(1 + ν)
K = E / (3(1 - 2ν))
```

**Outputs**:
- Poisson's ratio
- Young's modulus (GPa)
- Bulk modulus (GPa)
- Shear modulus (GPa)

### 2. **Strength Calculations**

#### Dynamic Tensile Strength
**Formula**:
```
DTS = (Static_Tensile × e^(1-ν)) / √(DF_PP + DF_PT)

where:
  DF_PP = e^(1-ν) / e^(1+ν)  [Poisson decay]
  DF_PT = (1 - FI) / (1 + FI)  [Fracture decay]
```

#### Dynamic Compressive Strength
**Formula**:
```
DCS = (Static_Compressive × e^(1-ν)) / √(DF_PP + DF_PT)
```

#### In-Situ Dynamic Tensile Strength
**Formula**:
```
InSitu_Tensile = Static_Tensile × e^((1-ν)×BR/100) × 
				 √((RMR×RQD)/(100×100)) × (JRC/20) × 
				 log10(EI+1)

where:
  BR = Break Rate = (1-FI)/(1+ν)
  EI = Elasticity Index = E/K
```

#### In-Situ Dynamic Compressive Strength
**Formula**:
```
InSitu_Compressive = Static_Compressive × e^((1-ν)×BR/100) × 
					 √((RMR×RQD)/(100×100)) × 
					 (1 + JRC/20) × log10(EI+10)
```

### 3. **Fracture Index**
**Formula**:
```
FI = (3K - E) / (3K + E)

Interpretation:
  FI < 0.2  → Brittle rock
  0.2 ≤ FI < 0.4 → Moderately brittle
  0.4 ≤ FI < 0.6 → Transitional
  FI ≥ 0.6  → Ductile rock
```

### 4. **In-Situ Crack Velocity**
**Formula**:
```
V_crack = 0.38 × Vs

Validation:
  V_crack < 0.9×Vs  → Normal (black text)
  0.9×Vs ≤ V_crack < Vs → Warning (orange text)
  V_crack ≥ Vs → Error (red text)
```

### 5. **AI Rock Type Estimation**

**Process**:
1. User enters rock name (e.g., "granite")
2. System performs fuzzy matching against known rock types
3. Estimates RMR, RQD, JRC based on rock category:
   - **Hard Igneous/Metamorphic**: RMR 75-90, RQD 85-100, JRC 8-12
   - **Hard Sedimentary**: RMR 65-85, RQD 75-95, JRC 6-10
   - **Medium Rocks**: RMR 50-70, RQD 60-80, JRC 10-14
   - **Soft Rocks**: RMR 25-50, RQD 30-60, JRC 14-20
   - **Ores**: RMR 60-80, RQD 70-90, JRC 8-12
4. Displays results in grid with Min/Max/Most Likely values
5. User can apply values directly to form

### 6. **Excel Export**

**Features**:
- **Single Instance Management**: All exports use same Excel window
- **Multi-Tab Support**: Each export creates new worksheet
- **Active Workbook Detection**: Option to add to open workbook
- **Smart Naming**: Auto-generates unique worksheet names
- **Comprehensive Data**: All parameters and calculations included

**Export Sections**:
1. **Rock Information**: Name, type, alias, source
2. **Geology**: RMR, RQD, JRC, porosity, density
3. **Dynamic Properties**: E, ν, K, G, Vp, Vs
4. **Strengths**: Static, Dynamic, In-Situ (Tensile & Compressive)
5. **Additional**: Fracture Index, Break Rate, Elasticity Index, Crack Velocity
6. **Metadata**: Date created, date modified

### 7. **Database Management**

**Operations**:
- **Add Record**: Validates required fields (Name, RMR, RQD, JRC)
- **Update Record**: Modifies existing record, updates DateModified
- **Delete Record**: Removes record with confirmation
- **Refresh**: Reloads dropdown list from database
- **Load Record**: Populates form from selected record
- **Change Detection**: Tracks modifications with visual feedback

**Validation Rules**:
- Rock Name: Required, converted to UPPERCASE
- RMR: Required (0-100)
- RQD: Required (0-100)
- JRC: Required (0-20)
- Duplicate Detection: Warns if name/alias already exists

---

## 💾 Database Schema

### Table: `RockData`

| Column | Type | Nullable | Description |
|--------|------|----------|-------------|
| `Id` | INTEGER | PRIMARY KEY | Auto-increment |
| `RockName` | TEXT | NOT NULL | Rock/ore name (UPPERCASE) |
| `Alias` | TEXT | NULL | Alternative name |
| `RockType` | TEXT | NULL | Classification (Igneous/Sedimentary/Metamorphic/Ore) |
| `InformationSource` | TEXT | NULL | Data provenance |
| `RMR` | REAL | NULL | Rock Mass Rating (0-100) |
| `RQD` | REAL | NULL | Rock Quality Designation (0-100) |
| `JRC` | REAL | NULL | Joint Roughness Coefficient (0-20) |
| `Porosity` | REAL | NULL | Porosity (%) |
| `GeologyDensity` | REAL | NULL | Bulk density (kg/m³) |
| `DynamicYoungsModulus` | REAL | NULL | Young's modulus (GPa) |
| `DynamicPoissonsRatio` | REAL | NULL | Poisson's ratio (dimensionless) |
| `DynamicBulkModulus` | REAL | NULL | Bulk modulus (GPa) |
| `DynamicShearModulus` | REAL | NULL | Shear modulus (GPa) |
| `DynamicPWaveVelocity` | REAL | NULL | P-wave velocity (m/s) |
| `DynamicSWaveVelocity` | REAL | NULL | S-wave velocity (m/s) |
| `StaticTensile` | REAL | NULL | Static tensile strength (MPa) |
| `StaticCompressive` | REAL | NULL | Static compressive strength (MPa) |
| `DynamicTensile` | REAL | NULL | Dynamic tensile strength (MPa) |
| `DynamicCompressive` | REAL | NULL | Dynamic compressive strength (MPa) |
| `InSituTensile` | REAL | NULL | In-situ tensile strength (MPa) |
| `InSituCompressive` | REAL | NULL | In-situ compressive strength (MPa) |
| `FractureIndex` | REAL | NULL | Fracture index (0-1) |
| `InSituCrackVelocity` | REAL | NULL | Crack velocity (m/s) |
| `BreakRate` | REAL | NULL | Break rate (dimensionless) |
| `ElasticityIndex` | REAL | NULL | E/K ratio (dimensionless) |
| `DateCreated` | TEXT | NOT NULL | Creation timestamp (ISO 8601) |
| `DateModified` | TEXT | NOT NULL | Last modified timestamp (ISO 8601) |

**Storage Location**: `RockOreProperties.db` (SQLite file in application directory)

---

## 🔄 Data Flow

### 1. **User Input → Calculation → Display**
```
User enters E, ν, ρ
	↓
btnCalculate_Click()
	↓
Calculate Vs, Vp
	↓
Populate txtDynamicPWaveVelocity, txtDynamicSWaveVelocity
	↓
Calculate K, G, λ, M
	↓
Calculate Fracture Index
	↓
TryCalculateInSituDynamicTensileStrength()
TryCalculateInSituDynamicCompressiveStrength()
	↓
Display results in gridResults
```

### 2. **Database Save Flow**
```
User clicks Add Record
	↓
Validate: RockName, RMR, RQD, JRC
	↓
Check for duplicates
	↓
GetRockDataFromForm() → RockData object
	↓
dbHelper.AddRockData(record)
	↓
SQLite INSERT
	↓
Refresh dropdown list
	↓
Clear change tracking
```

### 3. **AI Estimation Flow**
```
User enters rock name → clicks Estimate Values
	↓
RockTypeEstimator.EstimateRockType(name)
	↓
Fuzzy matching (Levenshtein distance)
	↓
Determine rock category
	↓
Generate RMR, RQD, JRC ranges
	↓
Show RockEstimateResults form
	↓
User clicks Apply Values
	↓
Populate txtRMR, txtRQD, txtJRC
```

### 4. **Rock Properties Selector Flow**
```
User clicks AI button (btnAIRockOreType)
	↓
Open Form2 with current rock name
	↓
Load filters (rock types, categories)
	↓
Populate rock list from RockPropertiesDatabase
	↓
User selects rock and range (MIN/TYPICAL/MAX)
	↓
Return to Form1 with SelectedRock and SelectedRange
	↓
GetValueByRange() for each property
	↓
Populate all form fields:
  - txtRockType, txtAlias
  - txtGeologyDensity
  - txtStaticTensile, txtStaticCompressive
  - txtDynamicTensile, txtDynamicCompressive
  - txtDynamicPWaveVelocity, txtDynamicSWaveVelocity
  - Calculate and populate E, ν
```

---

## 📦 Deployment & Installation

### Build Process

**Prerequisites**:
- Visual Studio 2019+
- .NET Framework 4.7.2 SDK
- Inno Setup 6+
- DrExplain (for help file updates)

**Build Steps**:
1. **Clean Build**
   ```powershell
   Clean-Solution
   ```

2. **Restore NuGet Packages**
   ```powershell
   nuget restore RockOrePropertiesDatabase.sln
   ```

3. **Build Release Configuration**
   ```powershell
   msbuild RockOrePropertiesDatabase.sln /p:Configuration=Release
   ```

4. **Copy Help Files** (automatic via PostBuildEvent)
   ```batch
   xcopy "$(ProjectDir)Help\*" "$(TargetDir)Help\" /E /I /Y
   ```

5. **Create Template Database**
   ```powershell
   .\CreateTemplateDatabase.ps1
   ```

6. **Build Installer**
   ```powershell
   .\Installer\BuildInstaller.ps1
   ```
   or
   ```batch
   BuildCompleteInstaller.bat
   ```

### Installer Features (Inno Setup)

**Components Installed**:
- Main application executable (`RockOrePropertiesDatabase.exe`)
- Template database (`RockOreProperties_Template.db`)
- Help system (`Help\` folder with 50+ HTML files)
- Application icon (`AEGIS.ico`)
- License file (`LICENSE.txt`)
- Uninstaller

**Installation Locations**:
- **Program Files**: `C:\Program Files (x86)\AEGIS Rock Properties Database\`
- **Start Menu**: `AEGIS Rock Properties Database`
- **Desktop Icon**: Optional (user choice)

**Registry Entries**:
- Uninstall information in `HKLM\Software\Microsoft\Windows\CurrentVersion\Uninstall`

**Auto-Uninstall Feature**:
- Detects previous installations
- Automatically uninstalls before new installation
- Silent uninstall (no user interaction)
- Handles multiple versions correctly

### Distribution

**Output File**: `RockOrePropertiesDatabase_Setup.exe`  
**Typical Size**: ~15-20 MB (includes Help files)

**System Requirements**:
- **OS**: Windows 7 SP1+ / Windows 10 / Windows 11
- **.NET Framework**: 4.7.2 or higher
- **RAM**: 512 MB minimum, 1 GB recommended
- **Disk Space**: 50 MB for installation
- **Display**: 1024x768 minimum resolution

---

## 📚 Help System

### DrExplain Integration

**Help File Structure**:
```
Help/
├── index.htm (main entry point)
├── topics/
│   ├── rock_ore_parameter_summary.htm
│   ├── geology_structure_summary.htm
│   ├── calculate_wave_velocities.htm
│   ├── calculate_modulus_from_velocities.htm
│   ├── dynamic_characteristics.htm
│   ├── local_strengths.htm
│   ├── ai_estimation.htm
│   ├── excel_export.htm
│   └── ... (50+ topics)
├── css/ (stylesheets)
├── js/ (JavaScript)
└── images/ (screenshots, diagrams)
```

**Access Methods**:
- **Help Button**: Opens `Help\index.htm` in default browser
- **F1 Key**: Context-sensitive help (future enhancement)
- **Menu**: Help → User Guide

**Content Coverage**:
- Getting started guide
- Field-by-field descriptions
- Calculation formulas with derivations
- Troubleshooting guides
- Keyboard shortcuts
- Database management
- Excel export instructions

---

## 📈 Development History

### Version 2.1.0 (Current)
**Date**: January 2026

**Major Features**:
- ✅ Expanded rock database to 26 types with static strengths and aliases
- ✅ Added validation for RMR, RQD, JRC fields on record save
- ✅ Rock Properties Range Selector (Form2) with filtering
- ✅ Corrected Young's Modulus unit conversion (Pa → GPa)
- ✅ In-situ strength calculations now work with dynamic values as fallback
- ✅ Auto-populate txtRockType and txtAlias from database
- ✅ Added 8 new ore minerals (Bauxite, Zinc, Lead, Uranium, Silver, Phosphate, Potash, Salt)

### Version 2.0.0
**Date**: May 2026

**Major Features**:
- ✅ Complete Help System (DrExplain HTML)
- ✅ Professional Installer (Inno Setup)
- ✅ Auto-Uninstall Feature
- ✅ Excel Multi-Tab Export
- ✅ AI Rock Type Estimation
- ✅ In-Situ Strength Calculations
- ✅ Fracture Index Calculation (corrected formula)
- ✅ In-Situ Crack Velocity Validation
- ✅ Change Detection & Unsaved Data Prompts
- ✅ Custom Progress Bar
- ✅ Database Template System

### Version 1.0.0
**Date**: Early 2026

**Initial Features**:
- Basic wave velocity calculations
- SQLite database integration
- Rock data CRUD operations
- Simple Excel export
- Windows Forms UI

---

## 🔒 Code Quality & Best Practices

### Error Handling
- Try-catch blocks around all database operations
- User-friendly error messages with actionable guidance
- Logging of critical errors (future enhancement)

### Input Validation
- Range checks on all numeric inputs
- Required field validation
- Data type validation (double.TryParse)
- Warning messages for out-of-range values

### Performance Optimization
- Cached fonts to avoid repeated creation
- Single Excel instance for multiple exports
- Efficient database queries
- Lazy loading where appropriate

### Code Organization
- Clear method naming conventions
- XML documentation comments
- Separation of concerns (UI, Business Logic, Data)
- Consistent indentation and formatting

### Testing Strategy
- Manual testing of all calculation formulas
- Database operation verification
- Excel export validation
- Installer testing on clean systems
- Cross-version upgrade testing

---

## 🚀 Future Enhancements

### Planned Features
1. **Multi-User Support**: Network database with concurrent access
2. **Advanced Reporting**: PDF report generation
3. **Graphing**: Visual plots of rock properties
4. **Import from Excel**: Bulk data import
5. **Cloud Sync**: Azure SQL Database option
6. **Mobile Companion**: iOS/Android viewer app
7. **API Integration**: REST API for external systems
8. **Advanced AI**: Machine learning for property prediction
9. **3D Visualization**: Rock mass visualization
10. **Real-Time Collaboration**: Multi-user editing

### Technical Debt
- Refactor Form1 into smaller, more maintainable classes
- Implement unit testing framework
- Add application logging framework (e.g., NLog)
- Migrate to .NET 6+ (long-term)
- Implement MVVM pattern for better testability

---

## 📞 Support & Contact

### Documentation
- **User Guide**: `USER_GUIDE.md`
- **Help Files**: `Help\index.htm`
- **Formula Reference**: `Help_Source\FORMULA_REFERENCE.md`

### Repository
- **GitHub**: https://github.com/chrispreston1225/RockOrePropertiesDatabase_01032026

### Issues & Bug Reports
- File issues on GitHub repository
- Include version number, error message, and steps to reproduce

---

## 📄 License

**License Type**: (Specify your license)  
**License File**: `LICENSE.txt`

---

## 🙏 Acknowledgments

- **DrExplain**: Help authoring tool
- **Inno Setup**: Installer creation
- **SQLite**: Database engine
- **Microsoft**: .NET Framework and Office Interop

---

**Document Version**: 1.0  
**Last Updated**: January 2026  
**Maintained By**: Development Team
