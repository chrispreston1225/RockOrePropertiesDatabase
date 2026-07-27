# btnClear and btnClearVelocity - Selective Clear Implementation ✅

## Summary
Both `btnClear_Click` and `btnClearVelocity_Click` handlers have been updated to clear **only the specified groupboxes** while **preserving Rock/Ore Information**.

## Changes Made

### Updated Both Button Handlers
Both buttons now perform the **same selective clear operation**:

#### ✅ Groupboxes That ARE Cleared:
1. **grpGeology** (Geology and Structure)
   - txtGeologyDensity
   - txtRMR
   - txtRQD
   - txtSpecificDensity
   - txtJRC

2. **grpInput** (Calculate Wave Velocities)
   - txtYoungsModulus
   - txtPoissonsRatio
   - txtDensity
   - txtDistance (reset to "1.0")

3. **grpVelocityInput** (Calculate Modulus from Wave Velocities)
   - txtPWaveVelocity
   - txtSWaveVelocity
   - txtVelocityDensity
   - txtDistanceToFace (reset to "1.0")

4. **grpDynamicChar** (Dynamic Characteristics)
   - txtDynamicYoungsModulus
   - txtDynamicBulkModulus
   - txtDynamicShearModulus
   - txtDynamicPoissonsRatio
   - txtFractureIndex
   - txtDynamicPWaveVelocity
   - txtDynamicSWaveVelocity

5. **grpLocalStrengths** (Local Strengths)
   - txtStaticTensile
   - txtStaticCompressive
   - txtDynamicTensile
   - txtDynamicCompressive
   - txtInSituTensile
   - txtInSituCompressive

6. **grpResults** (Results Grid)
   - resultsData.Clear()

#### 🔒 Groupbox That is PRESERVED:
**grpRockInfo** (Rock/Ore Information)
- txtRockName - **NOT cleared**
- txtAlias - **NOT cleared**
- txtRockType - **NOT cleared**
- txtInfoSource - **NOT cleared**

## User Experience

### Confirmation Dialog
Both buttons now show an improved confirmation dialog:

```
Do you want to clear all calculation and geology fields?

This will clear:
• Geology and Structure (Density, RMR, RQD, JRC, etc.)
• Calculate Wave Velocities section
• Calculate Modulus from Wave Velocities section
• Dynamic Characteristics
• Local Strengths
• Results

Rock/Ore Information will be preserved.
```

### Button Behavior
- **btnClear**: Clears all specified groupboxes, then focuses on `txtGeologyDensity`
- **btnClearVelocity**: Clears all specified groupboxes, then focuses on `txtPWaveVelocity`

## Debug Logging
Both handlers now include debug logging:

**btnClear:**
```
=== btnClear - Clearing specified groupboxes ===
=== btnClear - Clear complete, Rock/Ore Info preserved ===
```

**btnClearVelocity:**
```
=== btnClearVelocity - Clearing specified groupboxes ===
=== btnClearVelocity - Clear complete, Rock/Ore Info preserved ===
```

## Use Case
This implementation is designed for workflows where users want to:
1. Enter Rock/Ore Name and basic information
2. Try different calculations and property values
3. Clear all calculated/entered properties **without losing the rock identity**
4. Keep working with the same rock/ore record

## Differences from ClearAllFields()
The existing `ClearAllFields()` method (used elsewhere in the app):
- Clears **ALL** fields including Rock/Ore Information
- Sets `currentRecord = null`
- Used when starting completely fresh

The new `btnClear_Click` and `btnClearVelocity_Click`:
- Clear **calculation and property fields only**
- Preserve Rock/Ore Information
- Do NOT set `currentRecord = null`
- Used when resetting properties for the same rock

## Testing
To test the implementation:

1. **Fill in Rock/Ore Information:**
   - Enter Rock Name (e.g., "Granite")
   - Enter Alias, Type, Source

2. **Fill in other fields:**
   - Enter Geology values (Density, RMR, RQD, JRC)
   - Enter Dynamic Characteristics
   - Enter Local Strengths
   - Run calculations

3. **Click btnClear or btnClearVelocity:**
   - Confirm "Yes" in the dialog
   - Verify Rock/Ore Information is still there
   - Verify all other fields are cleared

4. **Check Debug Output:**
   - Open Output Window (View → Output, select "Debug")
   - You should see the clear logging messages

## Code Locations
- **btnClear_Click**: Form1.cs, line ~1043
- **btnClearVelocity_Click**: Form1.cs, line ~1248

## Fields Summary

### Total Fields in Form: 32
- **4 fields** in Rock/Ore Information (PRESERVED)
- **28 fields** in other groupboxes (CLEARED)
  - 5 in Geology and Structure
  - 4 in Calculate Wave Velocities
  - 4 in Calculate Modulus from Wave Velocities
  - 7 in Dynamic Characteristics
  - 6 in Local Strengths
  - 2 distance fields (reset to "1.0")
  - Results grid

## Build Status
✅ **Build Successful**

## Summary
✅ Both clear buttons now clear **only the specified groupboxes**  
✅ Rock/Ore Information is **preserved**  
✅ Confirmation dialog updated with clear instructions  
✅ Debug logging added for verification  
✅ Focus set appropriately after clearing
