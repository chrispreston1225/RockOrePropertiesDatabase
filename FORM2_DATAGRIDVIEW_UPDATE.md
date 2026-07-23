# Form2 Properties DataGridView Update

## Summary
Updated the "Select Properties Range" form (Form2) to include a DataGridView control that displays key rock properties for each selected rock, ore, or mineable mineral.

## Changes Made

### 1. Form2.Designer.cs
- **Added DataGridView Control**: Added `dgvProperties` DataGridView control to display property values
- **Position**: Located at coordinates (20, 310) with size 580x150 pixels
- **Configuration**: 
  - ReadOnly mode
  - FullRowSelect selection mode
  - AutoSizeColumnsMode set to Fill
  - RowHeaders hidden
  - No user add/delete rows allowed

### 2. Form2.cs

#### New Method: InitializePropertiesGrid()
- Creates four columns in the DataGridView:
  1. **Property** - Name of the property (200px width)
  2. **Minimum** - Minimum value (120px width)
  3. **Typical** - Typical/average value (120px width)
  4. **Maximum** - Maximum value (120px width)
- Sets column header styling with bold Tahoma font and light blue background

#### Updated Method: lstRocks_SelectedIndexChanged()
- Now calls `PopulatePropertiesGrid()` when a rock is selected
- Displays property data in the grid

#### New Method: PopulatePropertiesGrid(RockPropertyData rock)
- Clears and populates the grid with four rows of data:
  1. **P-Wave Velocity (m/s)** - Compressional wave velocity
  2. **S-Wave Velocity (m/s)** - Shear wave velocity
  3. **Poisson's Ratio** - Calculated from wave velocities using the formula: ν = (Vp²/Vs² - 2) / (2 * (Vp²/Vs² - 1))
  4. **Density (kg/m³)** - Rock density
- Highlights the "Typical" column with light yellow background and bold font
- Shows Min, Typical, and Max values for each property

#### New Method: CalculatePoissonsRatio(double vp, double vs)
- Calculates Poisson's ratio from P-wave and S-wave velocities
- Uses the standard rock mechanics formula
- Validates results to ensure they fall within physically realistic range (0.0 to 0.5)
- Returns null for invalid calculations

#### Updated Method: FormatValue(double? value, int decimals = 2)
- Formats numeric values with specified decimal places
- Returns "N/A" for null or zero values
- Default formatting is 2 decimal places (3 for Poisson's ratio)

## Data Display

The grid displays the following properties for each rock/ore/mineable mineral:

| Property | Minimum | Typical | Maximum |
|----------|---------|---------|---------|
| P-Wave Velocity (m/s) | Min value | Typical value | Max value |
| S-Wave Velocity (m/s) | Min value | Typical value | Max value |
| Poisson's Ratio | Calculated | Calculated | Calculated |
| Density (kg/m³) | Min value | Typical value | Max value |

**Note**: The "Typical" column is highlighted with a light yellow background and bold font to emphasize the most commonly used values.

## Poisson's Ratio Calculation

Since Poisson's ratio is not stored directly in the database, it is calculated dynamically from the P-wave and S-wave velocities using the standard formula:

```
ν = (Vp²/Vs² - 2) / (2 * (Vp²/Vs² - 1))
```

Where:
- ν = Poisson's ratio
- Vp = P-wave velocity
- Vs = S-wave velocity

The calculation ensures results are within the physically realistic range for rocks (0.0 to 0.5).

## Visual Design

- **Column Headers**: Bold Tahoma 8.25pt font with light blue background
- **Cell Content**: Regular Tahoma 8.25pt font
- **Typical Column**: Light yellow background with bold font
- **Selection Mode**: Full row selection
- **Grid Appearance**: Clean, professional look matching the existing application style

## Build Status

✅ **Build Successful** - All changes compile without errors.
