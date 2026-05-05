# Update Record Functionality

## Overview
The `btnUpdateRecord` button provides comprehensive functionality to update any or all fields in an existing database record.

## Features

### **Update Button Location**
- Located in the **Saved Records** group box
- Positioned between the **Add** and **Delete** buttons
- Accessible via keyboard shortcut: `Alt+U`

### **How It Works**

#### **1. Validation Checks**
Before updating, the system validates:
- ✅ Database helper is initialized
- ✅ A record is currently loaded (not a new/blank record)
- ✅ Rock Name field is not empty

#### **2. Change Detection**
The update handler automatically detects which fields have been modified:
- Compares current form values against the loaded database record
- Identifies all changed fields across all sections:
  - Rock/Ore Information
  - Geology and Structure
  - Dynamic Characteristics
  - Local Strengths

#### **3. Confirmation Dialog**
Before saving, displays a detailed confirmation showing:
- Record name and ID
- Number of fields being updated
- Complete list of changed field names
- "Do you want to save these changes?" prompt

Example:
```
Update Record: Granite
Record ID: 42

The following 5 field(s) will be updated:

  • Rock/Ore Name
  • RMR
  • Dynamic Young's Modulus
  • Dynamic Poisson's Ratio
  • Static Compressive Strength

Do you want to save these changes to the database?
[Yes] [No]
```

#### **4. Database Update**
If confirmed:
- Shows progress bar during update
- Preserves `Id` and `DateCreated` fields
- Updates `DateModified` to current timestamp
- Calls `DatabaseHelper.UpdateRockData()`

#### **5. Success Feedback**
On successful update:
- Clears red/bold highlighting from changed fields
- Shows success message with:
  - ✅ Checkmark confirmation
  - Record ID
  - Rock/Ore name
  - Number of fields updated
  - New modification timestamp
- Refreshes the saved records dropdown
- Re-selects the updated record

Example:
```
✅ Record Updated Successfully!

Record ID: 42
Rock/Ore: Granite
Fields Updated: 5
Last Modified: 2026-04-15 14:32:18
```

## Usage Scenarios

### **Scenario 1: Update Single Field**
1. Select existing record from dropdown
2. Modify one field (e.g., change RMR from 70 to 75)
3. Click **Update** button
4. Confirm the change
5. Record updated with new value

### **Scenario 2: Update Multiple Fields**
1. Load an existing record
2. Modify multiple fields across different sections
3. Fields turn **bold red** to indicate changes
4. Click **Update** button
5. Review list of all changed fields
6. Confirm to save all changes at once

### **Scenario 3: Update All Fields**
1. Select a record to use as template
2. Modify all fields as needed
3. Click **Update** button
4. All changed fields are updated simultaneously
5. Complete record refresh in one operation

### **Scenario 4: No Changes Detected**
1. Load a record
2. Click **Update** without making changes
3. System displays: "No changes detected"
4. Update operation is skipped (no unnecessary database write)

## Error Handling

### **No Record Selected**
```
No record is currently loaded for update.

Please select an existing record from the dropdown 
or use the 'Add' button to create a new record.
```

### **Missing Rock Name**
```
Please enter a Rock/Ore Name before updating the record.
```

### **Update Failed**
```
Failed to update the record in the database.

The record may have been deleted by another process.

Please refresh and try again.
```

### **Database Error**
```
Error updating record:

[Detailed error message]
[Stack trace]
```

## Technical Implementation

### **Method Signature**
```csharp
private void btnUpdateRecord_Click(object sender, EventArgs e)
```

### **Key Functions Used**
1. `DetectChangedFields()` - Identifies modified fields
2. `GetRockDataFromForm()` - Extracts current form values
3. `dbHelper.UpdateRockData()` - Performs database update
4. `ClearFieldHighlights()` - Removes red/bold formatting
5. `LoadSavedRecords()` - Refreshes dropdown list

### **Update SQL Query**
The `DatabaseHelper.UpdateRockData()` method executes:
```sql
UPDATE RockData SET
    RockName = @RockName, 
    Alias = @Alias, 
    RockType = @RockType, 
    InfoSource = @InfoSource,
    GeologyDensity = @GeologyDensity, 
    RMR = @RMR, 
    RQD = @RQD, 
    SpecificDensity = @SpecificDensity, 
    JRC = @JRC,
    DynamicYoungsModulus = @DynamicYoungsModulus, 
    DynamicBulkModulus = @DynamicBulkModulus,
    DynamicShearModulus = @DynamicShearModulus, 
    DynamicPoissonsRatio = @DynamicPoissonsRatio,
    DynamicPWaveVelocity = @DynamicPWaveVelocity, 
    DynamicSWaveVelocity = @DynamicSWaveVelocity,
    FractureIndex = @FractureIndex,
    StaticTensile = @StaticTensile, 
    StaticCompressive = @StaticCompressive,
    DynamicTensile = @DynamicTensile, 
    DynamicCompressive = @DynamicCompressive,
    InSituTensile = @InSituTensile, 
    InSituCompressive = @InSituCompressive,
    DateModified = @DateModified
WHERE Id = @Id
```

### **Fields Updated**
All fields can be updated individually or together:

**Rock/Ore Information:**
- Rock Name
- Alias
- Rock Type
- Info Source

**Geology and Structure:**
- Bulk Density (GeologyDensity)
- RMR (Rock Mass Rating)
- RQD (Rock Quality Designation)
- Specific Density
- JRC (Joint Roughness Coefficient)

**Dynamic Characteristics:**
- Young's Modulus
- Bulk Modulus
- Shear Modulus
- Poisson's Ratio
- P-Wave Velocity
- S-Wave Velocity
- Fracture Index

**Local Strengths:**
- Static Tensile Strength
- Static Compressive Strength
- Dynamic Tensile Strength
- Dynamic Compressive Strength
- In-Situ Tensile Strength
- In-Situ Compressive Strength

## Button States & Behavior

### **Enabled State**
- Always enabled when form is active
- Keyboard shortcut `Alt+U` works at any time

### **Recommended Workflow**
1. **New** - Clear fields for new record entry
2. **Add** - Save new record to database
3. **Update** - Modify and save changes to existing record
4. **Delete** - Remove record from database

## Comparison: Add vs Update

| Feature | Add Button | Update Button |
|---------|-----------|---------------|
| **Purpose** | Create new record | Modify existing record |
| **Record Requirement** | None (creates new) | Must have loaded record |
| **ID Assignment** | Auto-generated | Preserves existing ID |
| **DateCreated** | Set to current time | Preserved from original |
| **DateModified** | Set to current time | Set to current time |
| **Duplicate Check** | Yes | No |
| **Change Detection** | N/A | Yes |

## Benefits

1. **Safety**: Confirms changes before saving
2. **Transparency**: Shows exactly what will be updated
3. **Efficiency**: Updates only modified fields
4. **Validation**: Prevents invalid updates
5. **Feedback**: Clear success/error messages
6. **Audit Trail**: Updates modification timestamp

## Files Modified

- ✅ **Form1.Designer.cs** - Added btnUpdateRecord button control
- ✅ **Form1.cs** - Added btnUpdateRecord_Click handler

## Version
**Added**: 2026-04-15  
**Status**: ✅ Build Successful  
**Integration**: Fully integrated with existing database operations

---

**Note**: The Update button integrates seamlessly with the existing change detection system that highlights modified fields in bold red, providing visual feedback before saving.
