# Visual Layout: Decay Parameters in Geology and Structure Group Box

---

## Complete Group Box Layout (After Addition)

```
┌───────────────────────────────────────────────────────────────────────┐
│  GEOLOGY AND STRUCTURE                                    [400 x 170] │
├───────────────────────────────────────────────────────────────────────┤
│                                                                        │
│  Y=26-29                                                               │
│  Bulk Density (kg/m³): [_________________________________]            │
│  └─ (20, 29)            └─ (150, 26) TextEdit [230 x 20]             │
│                                                                        │
│  Y=52-55                                                               │
│  Specific Volume (mL/gm): [_________________________________]         │
│  └─ (20, 55)               └─ (150, 52) TextEdit [230 x 20] ReadOnly │
│                                                                        │
│                                                                        │
│  Y=107-111                                                             │
│  RMR: [____] [A]    RQD: [____] [A]    JRC: [____] [A]               │
│  ││    ││     ││     ││    ││     ││     ││    ││     ││              │
│  ││    ││     ││     ││    ││     ││     ││    ││     ││              │
│  22   61,108 118    142   181    238    262   298    355             │
│  108  [55x20] [18]  111  [55x20] [18]   110  [55x20] [18]            │
│                                                                        │
│  Y=137-140  ◄─── NEW ROW ADDED                                        │
│  Decay Parameters: [k Intercept____] [m Slope____]                    │
│  │                  │                 │                                │
│  │                  │                 │                                │
│  (20, 140)          (150, 137)       (280, 137)                       │
│  Label              TextEdit         TextEdit                         │
│                     [100 x 20]       [100 x 20]                       │
│                                                                        │
└───────────────────────────────────────────────────────────────────────┘
```

---

## New Controls Detail

### lblDecayParameters (Label)
```
┌─────────────────┐
│ Decay Parameters: │
└─────────────────┘
  Position: (20, 140)
  Size: ~93 x 13 (auto-sized)
  Alignment: Left-aligned with other labels
```

### txtKIntercept (TextBox 1)
```
┌──────────────────────┐
│ k Intercept          │  ← ToolTip
│ ┌──────────────────┐ │
│ │                  │ │
│ └──────────────────┘ │
└──────────────────────┘
  Position: (150, 137)
  Size: 100 x 20
  Background: White
  Purpose: k (Intercept) parameter
```

### txtmSlope (TextBox 2)
```
┌──────────────────────┐
│ m Slope              │  ← ToolTip
│ ┌──────────────────┐ │
│ │                  │ │
│ └──────────────────┘ │
└──────────────────────┘
  Position: (280, 137)
  Size: 100 x 20
  Background: White
  Purpose: m (Slope) parameter
```

---

## Spacing Measurements

### Horizontal Spacing
```
Label                    TextBox 1         Gap      TextBox 2
[Decay Parameters:]      [k Intercept]   <-30px->  [m Slope]
└─ X: 20                 └─ X: 150                 └─ X: 280
   Width: ~93               Width: 100                Width: 100
   End: ~113                End: 250                  End: 380

Total width used: 360 pixels (out of 400 available)
Left margin: 20 pixels
Right margin: 20 pixels
```

### Vertical Spacing
```
Row 1 (Bulk Density):         Y = 26-29
	   ↓ (23px gap)
Row 2 (Specific Volume):      Y = 52-55
	   ↓ (52px gap)
Row 3 (RMR/RQD/JRC):          Y = 107-111
	   ↓ (27px gap)
Row 4 (Decay Parameters):     Y = 137-140  ◄─── NEW ROW
	   ↓
Bottom margin: ~30px

Total height: 170 pixels (increased from 137)
Height increase: +33 pixels
```

---

## Alignment Reference Points

### Left-Aligned Labels (X = 20-22)
```
X Position  Control
─────────────────────────────────────
20          lblGeologyDensity
20          lblSpecificDensity
22          lblRMR
20          lblDecayParameters  ◄─── NEW
```

### Label-Aligned TextBoxes (X = 150)
```
X Position  Control
─────────────────────────────────────
150         txtGeologyDensity
150         txtSpecificDensity
150         txtKIntercept       ◄─── NEW
```

### Centered/Right TextBoxes
```
X Position  Control           Purpose
───────────────────────────────────────────────
61          txtRMR            Left third
181         txtRQD            Middle third
298         txtJRC            Right third
280         txtmSlope         Right side  ◄─── NEW
```

---

## Control Order (Top to Bottom)

```
1. txtGeologyDensity      (Y: 26)   - Input field
2. txtSpecificDensity     (Y: 52)   - Read-only calculated
3. [Empty space for future controls]
4. txtRMR                 (Y: 108)  - Auto-populated
5. txtRQD                 (Y: 107)  - Auto-populated
6. txtJRC                 (Y: 107)  - Auto-populated
7. txtKIntercept          (Y: 137)  - NEW INPUT FIELD
8. txtmSlope              (Y: 137)  - NEW INPUT FIELD
```

---

## TabIndex Order

```
TabIndex  Control                Notes
─────────────────────────────────────────────────────
11        lblGeologyDensity      Label
12        txtGeologyDensity      Input
13        lblSpecificDensity     Label
14        txtSpecificDensity     Read-only
17        lblRMR                 Label
18        txtRMR                 Input
19        btnRMR                 Button
20        txtRQD                 Input
21        btnRQD                 Button
21        lblJRC                 Label
22        txtJRC                 Input
23        btnJRC                 Button
24        lblDecayParameters     Label  ◄─── NEW
25        txtKIntercept          Input  ◄─── NEW
26        txtmSlope              Input  ◄─── NEW
```

---

## Pixel-Perfect Layout Coordinates

### Row 4 (Decay Parameters) - NEW
```
┌─────────────────────────────────────────────────────────────┐
│                                                              │
│  20                150               280                     │
│  ↓                 ↓                 ↓                       │
│  [Decay Parameters:] [k Intercept____] [m Slope____]       │
│   ←  93px  →         ←   100px   →     ←  100px  →         │
│                                                              │
│  Y: 140 (label)     Y: 137 (textbox)  Y: 137 (textbox)     │
│                                                              │
└─────────────────────────────────────────────────────────────┘

Distances:
- Label to TextBox1 gap: 150 - 20 - 93 = 37 pixels
- TextBox1 to TextBox2 gap: 280 - 250 = 30 pixels
- TextBox2 to right edge: 400 - 380 = 20 pixels (margin)
```

---

## Color Scheme

### Labels
- **Font:** Tahoma, 8pt, Regular
- **Color:** System default (black)

### TextBoxes
- **Background:** White
- **Font:** Tahoma, 8pt, Regular
- **Border:** DevExpress default

### Group Box
- **Caption Font:** Tahoma, 8.25pt, Bold
- **Border Color:** Gainsboro
- **Background:** Default (light gray)

---

## Responsive Behavior

The layout is designed with:
- **Fixed positions:** Ensures consistent alignment
- **Fixed sizes:** TextBoxes are equal width (100px)
- **Equal spacing:** 30px gap between textboxes
- **Proper margins:** 20px left/right margins

---

## Comparison: Before vs After

### Before (Height: 137px)
```
┌────────────────────────┐
│  Geology and Structure │
│  [Density fields]      │
│  [RMR/RQD/JRC row]     │
│                        │
└────────────────────────┘
```

### After (Height: 170px)
```
┌────────────────────────┐
│  Geology and Structure │
│  [Density fields]      │
│  [RMR/RQD/JRC row]     │
│  [Decay Params row] ◄─ NEW
└────────────────────────┘
```

**Height Difference:** +33 pixels

---

## Example with Sample Data

```
┌───────────────────────────────────────────────────────────────────────┐
│  GEOLOGY AND STRUCTURE                                                 │
├───────────────────────────────────────────────────────────────────────┤
│                                                                        │
│  Bulk Density (kg/m³): [2650_____________________________]            │
│                                                                        │
│  Specific Volume (mL/gm): [0.000377____________________]              │
│                                                                        │
│                                                                        │
│  RMR: [75__] [A]    RQD: [85__] [A]    JRC: [11__] [A]               │
│                                                                        │
│  Decay Parameters: [150.5________] [1.65_________]                    │
│                     ↑               ↑                                  │
│                     k (Intercept)   m (Slope)                          │
│                                                                        │
└───────────────────────────────────────────────────────────────────────┘
```

---

**Visual Guide Version:** 1.0  
**Last Updated:** January 15, 2026  
**Status:** ✅ Implementation Complete
