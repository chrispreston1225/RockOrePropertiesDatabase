# Visual Guide: Auto-Population Feature Location

---

## UI Layout Overview

```
┌─────────────────────────────────────────────────────────────────┐
│  Rock & Ore Properties Database Application                     │
├─────────────────────────────────────────────────────────────────┤
│                                                                  │
│  ┌──────────────────────────────────────────────────────────┐  │
│  │  ROCK INFORMATION GROUP BOX                               │  │
│  │  ┌────────────────────────────────────────────────────┐  │  │
│  │  │  Rock/Ore Name:  [GRANITE________________] ◄─────  │  │  │
│  │  │                   ↑                               │  │  │
│  │  │                   │  1. USER TYPES HERE           │  │  │
│  │  │                   └───────────────────────────────┘  │  │
│  │  │  Alias:          [INTRUSIVE IGNEOUS ROCK_______]  │  │  │
│  │  │  Rock Type:      [IGNEOUS___________________]      │  │  │
│  │  │  Info Source:    [_________________________]       │  │  │
│  │  └────────────────────────────────────────────────────┘  │  │
│  └──────────────────────────────────────────────────────────┘  │
│                                                                  │
│  ┌──────────────────────────────────────────────────────────┐  │
│  │  GEOLOGY AND STRUCTURE GROUP BOX                         │  │
│  │  ┌────────────────────────────────────────────────────┐  │  │
│  │  │                                                     │  │  │
│  │  │  RMR:  [75_____] ◄─── 2. AUTO-POPULATED           │  │  │
│  │  │  RQD:  [85_____] ◄─── 2. AUTO-POPULATED           │  │  │
│  │  │  JRC:  [11_____] ◄─── 2. AUTO-POPULATED           │  │  │
│  │  │                                                     │  │  │
│  │  │  Density:        [2650__________________]          │  │  │
│  │  │  Specific Dens:  [_______________________]         │  │  │
│  │  │                                                     │  │  │
│  │  └────────────────────────────────────────────────────┘  │  │
│  └──────────────────────────────────────────────────────────┘  │
│                                                                  │
└─────────────────────────────────────────────────────────────────┘
```

---

## Step-by-Step Flow

### Step 1: User Types Rock Name
```
┌───────────────────────────┐
│  Rock/Ore Name:           │
│  [G|_____________________]│  ← User starts typing
└───────────────────────────┘
```

### Step 2: User Completes Name
```
┌───────────────────────────┐
│  Rock/Ore Name:           │
│  [GRANITE________________]│  ← User finishes typing
└───────────────────────────┘
		 │
		 │ EditValueChanged Event Fires
		 ↓
	System searches database for "GRANITE"
```

### Step 3: System Populates Fields
```
┌────────────────────────────────────────┐
│  GEOLOGY AND STRUCTURE                 │
│  ┌──────────────────────────────────┐  │
│  │  RMR:  [75_____] ✓ Populated    │  │
│  │  RQD:  [85_____] ✓ Populated    │  │
│  │  JRC:  [11_____] ✓ Populated    │  │
│  └──────────────────────────────────┘  │
└────────────────────────────────────────┘
```

---

## Field Locations (DevExpress Controls)

### Source Field (Trigger)
- **Control Name:** `txtRockName`
- **Type:** `DevExpress.XtraEditors.TextEdit`
- **Location:** Rock Information group box
- **Event:** `EditValueChanged`

### Target Fields (Auto-Populated)
- **Control Name:** `txtRMR`
  - **Type:** `DevExpress.XtraEditors.TextEdit`
  - **Location:** Geology and Structure group box
  - **Populated With:** Rock Mass Rating (0-100)

- **Control Name:** `txtRQD`
  - **Type:** `DevExpress.XtraEditors.TextEdit`
  - **Location:** Geology and Structure group box
  - **Populated With:** Rock Quality Designation (0-100%)

- **Control Name:** `txtJRC`
  - **Type:** `DevExpress.XtraEditors.TextEdit`
  - **Location:** Geology and Structure group box
  - **Populated With:** Joint Roughness Coefficient (0-20)

### Additional Fields (Also Auto-Populated)
- **Control Name:** `txtRockType`
  - **Populated With:** Rock type (IGNEOUS, SEDIMENTARY, METAMORPHIC, ORE)

- **Control Name:** `txtAlias`
  - **Populated With:** Alternative name for the rock

---

## Visual Example: Complete Flow

### Before User Input
```
┌──────────────────────────────────────────────────────┐
│  Rock/Ore Name:  [_________________________] EMPTY   │
└──────────────────────────────────────────────────────┘
		 ↓
┌──────────────────────────────────────────────────────┐
│  RMR:  [_____] EMPTY                                 │
│  RQD:  [_____] EMPTY                                 │
│  JRC:  [_____] EMPTY                                 │
└──────────────────────────────────────────────────────┘
```

### After User Types "GRANITE"
```
┌──────────────────────────────────────────────────────┐
│  Rock/Ore Name:  [GRANITE__________________] FILLED  │
└──────────────────────────────────────────────────────┘
		 ↓ ✨ AUTOMATIC MAGIC HAPPENS
┌──────────────────────────────────────────────────────┐
│  RMR:  [75___] ✓ FILLED (Good rock quality)         │
│  RQD:  [85___] ✓ FILLED (Excellent quality)         │
│  JRC:  [11___] ✓ FILLED (Rough joints)              │
└──────────────────────────────────────────────────────┘
```

---

## Rock Category Examples

### HARD Rocks (High Values)
```
Rock Name: BASALT
	↓
RMR: 75  ← Good rock quality
RQD: 85  ← Excellent
JRC: 11  ← Rough, undulating
```

### MEDIUM Rocks (Medium Values)
```
Rock Name: LIMESTONE
	↓
RMR: 55  ← Fair rock quality
RQD: 62  ← Good
JRC: 9   ← Smooth, undulating
```

### SOFT Rocks (Low Values)
```
Rock Name: SHALE
	↓
RMR: 35  ← Poor rock quality
RQD: 38  ← Fair
JRC: 7   ← Smooth, planar
```

---

## User Interaction Patterns

### Pattern 1: Simple Entry
```
User: Types "COPPER ORE"
	↓
System: Searches database
	↓
System: Finds match (Chalcopyrite)
	↓
System: Populates RMR=75, RQD=85, JRC=11
	↓
User: Sees filled fields, continues work
```

### Pattern 2: Case Insensitive
```
User: Types "granite" (lowercase)
	↓
System: Converts to uppercase internally
	↓
System: Finds "GRANITE" in database
	↓
System: Populates fields normally
```

### Pattern 3: Unknown Rock
```
User: Types "UNKNOWN ROCK"
	↓
System: Searches database
	↓
System: No match found
	↓
System: Leaves fields empty (no error)
	↓
User: Can manually enter values
```

### Pattern 4: Manual Override
```
User: Types "GRANITE"
	↓
System: Populates RMR=75
	↓
User: Changes RMR to 80 manually
	↓
User: Types "BASALT"
	↓
System: Updates RMR back to 75 (BASALT's value)
```

---

## Button Locations (For Reference)

```
┌────────────────────────────────────────────────────┐
│  GEOLOGY AND STRUCTURE                             │
│  ┌──────────────────────────────────────────────┐ │
│  │  RMR:  [75___] [?] ← RMR Info Button         │ │
│  │  RQD:  [85___] [?] ← RQD Info Button         │ │
│  │  JRC:  [11___] [?] ← JRC Info Button         │ │
│  │                                               │ │
│  │  [btnRMR] [btnRQD] [btnJRC]                  │ │
│  │   ↑        ↑        ↑                         │ │
│  │   Existing help buttons (not modified)       │ │
│  └──────────────────────────────────────────────┘ │
└────────────────────────────────────────────────────┘
```

---

## Form Designer Hierarchy

```
Form1
└── grpGeology (GroupControl)
	├── txtGeologyDensity (TextEdit)
	├── txtRMR (TextEdit) ◄── Auto-populated
	├── txtRQD (TextEdit) ◄── Auto-populated
	├── txtSpecificDensity (TextEdit)
	├── txtJRC (TextEdit) ◄── Auto-populated
	├── btnRMR (SimpleButton)
	├── btnRQD (SimpleButton)
	├── btnJRC (SimpleButton)
	└── [Labels...]

Form1
└── grpRockInfo (GroupControl)
	├── txtRockName (TextEdit) ◄── Trigger field
	├── txtAlias (TextEdit)
	├── txtRockType (TextEdit)
	├── txtInfoSource (TextEdit)
	└── btnAIRockOreType (SimpleButton)
```

---

## Event Wire-Up Location

**File:** Form1.cs  
**Method:** Form1 Constructor  
**Line:** After InitializeComponent()

```csharp
public Form1()
{
	InitializeComponent();

	// ... other initialization code ...

	// Wire up rock name field event
	this.txtRockName.EditValueChanged += TxtRockName_EditValueChanged;
										 ↑
									Event handler
}
```

---

## Data Flow Diagram

```
┌──────────────┐
│ User Types   │
│ Rock Name    │
└──────┬───────┘
	   │
	   ↓
┌──────────────────────┐
│ EditValueChanged     │
│ Event Fires          │
└──────┬───────────────┘
	   │
	   ↓
┌──────────────────────────────┐
│ TxtRockName_EditValueChanged │
│ Method Executes              │
└──────┬───────────────────────┘
	   │
	   ↓
┌──────────────────────┐
│ Search Database      │
│ rockPropsDb.GetByName│
└──────┬───────────────┘
	   │
	   ↓
┌──────────────────────┐     ┌──────────────────┐
│ Rock Found?          ├─YES─→ Use Rock Values  │
└──────┬───────────────┘     └────────┬─────────┘
	   │                              │
	   NO                             ↓
	   ↓                    ┌─────────────────────┐
┌──────────────────────┐   │ Populate Fields:    │
│ Leave Fields Empty   │   │ - txtRMR.Text = 75  │
└──────────────────────┘   │ - txtRQD.Text = 85  │
						   │ - txtJRC.Text = 11  │
						   └─────────────────────┘
```

---

## Quick Reference: Where Things Are

| What | Where | Group Box |
|------|-------|-----------|
| **Trigger Field** | txtRockName | Rock Information |
| **Target Field 1** | txtRMR | Geology and Structure |
| **Target Field 2** | txtRQD | Geology and Structure |
| **Target Field 3** | txtJRC | Geology and Structure |
| **Event Handler** | Form1.cs | TxtRockName_EditValueChanged |
| **Database** | RockPropertiesDatabase.cs | InitializeDatabase() |

---

**Visual Guide Version:** 1.0  
**Last Updated:** January 15, 2026
