# Decay Parameters Addition to Geology and Structure Group Box

**Date:** January 15, 2026  
**Feature:** Added Decay Parameters label and two textboxes (k Intercept and m Slope)  
**Status:** ✅ COMPLETED

---

## Overview

Added a new row to the "Geology and Structure" group box containing:
- One label: **lblDecayParameters** ("Decay Parameters:")
- Two textboxes: **txtKIntercept** (k Intercept) and **txtmSlope** (m Slope)

The controls are horizontally aligned and equally spaced on the bottom row of the group box.

---

## Changes Made

### 1. Form1.Designer.cs

#### Field Declarations Added (Lines 1482-1484)
```csharp
private DevExpress.XtraEditors.LabelControl lblDecayParameters;
private DevExpress.XtraEditors.TextEdit txtKIntercept;
private DevExpress.XtraEditors.TextEdit txtmSlope;
```

#### Control Instantiation Added (Lines 95-97)
```csharp
this.lblDecayParameters = new DevExpress.XtraEditors.LabelControl();
this.txtKIntercept = new DevExpress.XtraEditors.TextEdit();
this.txtmSlope = new DevExpress.XtraEditors.TextEdit();
```

#### Controls Added to grpGeology (Lines 716-718)
```csharp
this.grpGeology.Controls.Add(this.lblDecayParameters);
this.grpGeology.Controls.Add(this.txtKIntercept);
this.grpGeology.Controls.Add(this.txtmSlope);
```

#### Group Box Size Increased
- **Before:** Size = (400, 137)
- **After:** Size = (400, 170)
- **Increase:** +33 pixels in height to accommodate new row

---

## Control Properties

### lblDecayParameters (Label)
- **Type:** DevExpress.XtraEditors.LabelControl
- **Location:** (20, 140)
- **Text:** "Decay Parameters:"
- **Font:** Tahoma, 8pt
- **Size:** Auto (approximately 93 x 13)
- **TabIndex:** 24

### txtKIntercept (TextBox)
- **Type:** DevExpress.XtraEditors.TextEdit
- **Location:** (150, 137)
- **Size:** (100, 20)
- **Background:** White
- **Font:** Tahoma, 8pt
- **ToolTip:** "k (Intercept)"
- **TabIndex:** 25
- **Purpose:** Input field for k (intercept) decay parameter

### txtmSlope (TextBox)
- **Type:** DevExpress.XtraEditors.TextEdit
- **Location:** (280, 137)
- **Size:** (100, 20)
- **Background:** White
- **Font:** Tahoma, 8pt
- **ToolTip:** "m (Slope)"
- **TabIndex:** 26
- **Purpose:** Input field for m (slope) decay parameter

---

## Layout Diagram

```
┌────────────────────────────────────────────────────────────────┐
│  GEOLOGY AND STRUCTURE GROUP BOX (400 x 170)                   │
├────────────────────────────────────────────────────────────────┤
│                                                                 │
│  Bulk Density (kg/m³):  [________________________]  (26)       │
│                                                                 │
│  Specific Volume (mL/gm): [________________________]  (52)     │
│                                                                 │
│  (Space for other controls)                                    │
│                                                                 │
│  RMR: [___] [A]   RQD: [___] [A]   JRC: [___] [A]  (107-111)  │
│                                                                 │
│  Decay Parameters:  [k Intercept___]  [m Slope___]  (137-140) │
│   ↑                      ↑ (150)         ↑ (280)               │
│   Label (20)             TextBox 1       TextBox 2             │
│                          100px wide      100px wide            │
│                                                                 │
└────────────────────────────────────────────────────────────────┘
```

---

## Spacing and Alignment

### Horizontal Layout
- **Label Start:** X = 20
- **TextBox 1 (txtKIntercept):**
  - Start: X = 150
  - Width: 100px
  - End: X = 250
- **Gap:** 30px
- **TextBox 2 (txtmSlope):**
  - Start: X = 280
  - Width: 100px
  - End: X = 380

### Vertical Layout
- **Label Y:** 140 (centered with textboxes)
- **TextBox Y:** 137
- **Row Height:** ~20px
- **Spacing from previous row (RMR/RQD/JRC):** ~27px

---

## Purpose

These decay parameters are typically used in rock mechanics and geotechnical engineering for:

### k (Intercept)
- Represents the initial value or y-intercept in decay models
- Common in rock strength decay functions
- Used in weathering and deterioration calculations

### m (Slope)
- Represents the rate of decay or slope parameter
- Indicates how quickly properties degrade over time or distance
- Used in attenuation models for rock properties

### Common Applications
1. **Blast Wave Attenuation:**
   - Peak Particle Velocity (PPV) decay
   - Pressure decay with distance

2. **Rock Strength Degradation:**
   - Weathering effects over time
   - Strength reduction with distance from intact rock

3. **Hoek-Brown Criterion:**
   - m is a material constant
   - k can be related to the geological strength index

4. **Wave Propagation:**
   - Seismic wave attenuation
   - Stress wave decay

---

## Formula Examples

### General Decay Formula
```
y = k * x^(-m)
or
y = k * e^(-m*x)
```

Where:
- y = Property value (PPV, stress, strength, etc.)
- k = Intercept (initial value or scaling factor)
- m = Slope (decay rate)
- x = Distance or time

### PPV Decay (Common in Blasting)
```
PPV = k * (SD)^(-m)
```

Where:
- PPV = Peak Particle Velocity (mm/s)
- k = Site constant (intercept)
- SD = Scaled Distance (m/kg^0.5)
- m = Attenuation exponent (slope)

---

## Integration Points

### Future Development Opportunities

1. **Automatic Calculation:**
   - Calculate decay at specific distances
   - Generate decay curves
   - Plot attenuation profiles

2. **Database Integration:**
   - Store typical k and m values for rock types
   - Auto-populate based on selected rock
   - Lookup from literature values

3. **Validation:**
   - Input validation (k > 0, m > 0)
   - Typical range checking
   - Unit conversion support

4. **Visualization:**
   - Plot decay curve
   - Compare with measured data
   - Show confidence intervals

5. **Export:**
   - Include in saved records
   - Export to Excel with formulas
   - Generate reports with decay analysis

---

## Typical Values by Application

### Blast Wave Attenuation
- **k:** 100-500 (depends on explosive and rock type)
- **m:** 1.3-2.0 (typically 1.5-1.8)

### Rock Strength Decay
- **k:** 0.5-2.0 (strength ratio)
- **m:** 0.1-0.5 (decay rate)

### Seismic Wave Attenuation
- **k:** 50-200 (velocity scaling)
- **m:** 0.8-1.5 (attenuation coefficient)

---

## Code Access

### Read Values
```csharp
// Get k intercept value
if (double.TryParse(txtKIntercept.Text, out double k))
{
	// Use k value
}

// Get m slope value
if (double.TryParse(txtmSlope.Text, out double m))
{
	// Use m value
}
```

### Set Values
```csharp
// Set k intercept
txtKIntercept.Text = "150.5";

// Set m slope
txtmSlope.Text = "1.65";
```

### Calculate Decay
```csharp
double k = double.Parse(txtKIntercept.Text);
double m = double.Parse(txtmSlope.Text);
double distance = 10.0; // meters

// Power law decay
double result = k * Math.Pow(distance, -m);

// Or exponential decay
double resultExp = k * Math.Exp(-m * distance);
```

---

## Testing Recommendations

1. **Visual Testing:**
   - Verify controls are visible and aligned
   - Check spacing is equal between textboxes
   - Confirm group box resized correctly

2. **Data Entry:**
   - Test numeric input
   - Test decimal values
   - Test negative values (should validate)

3. **Tab Order:**
   - Verify tab order flows correctly
   - Check TabIndex values are sequential

4. **Tooltips:**
   - Hover over txtKIntercept to see "k (Intercept)"
   - Hover over txtmSlope to see "m (Slope)"

5. **Integration:**
   - Test saving/loading records with decay parameters
   - Test database storage
   - Test export functionality

---

## Build Status

✅ **Build Successful** - No errors or warnings

---

## Next Steps (Optional)

1. Add event handlers for text validation
2. Add calculation methods using k and m
3. Add database fields for storing decay parameters
4. Implement auto-population from rock database
5. Add units label (if applicable)
6. Create visualization/plotting feature
7. Add help button with formula explanations

---

**Implementation Complete** ✅

The Decay Parameters label and textboxes have been successfully added to the Geology and Structure group box with proper horizontal alignment and equal spacing.

---

**File Modified:** Form1.Designer.cs  
**Lines Added:** ~50 lines  
**Controls Added:** 3 (1 label + 2 textboxes)  
**Build Status:** ✅ SUCCESSFUL  
**Implementation Date:** January 15, 2026
