# Fix: Multiple Exports Not Adding New Worksheets

## Problem
When exporting additional database files after the first export:
- Excel was running with the first export open
- The code would try to add to the active workbook
- But it would try to OPEN the active workbook again (which is already open)
- This could cause the worksheet not to be added properly

## Root Cause
The code was checking if the file exists on disk, then trying to open it:
```csharp
bool fileExists = File.Exists(filePath);
if (fileExists)
{
    workbook = workbooks.Open(filePath);  // Tries to open already-open file!
}
```

## Solution
When using an existing Excel instance, the code now:

1. **First checks if there's an active workbook already open**
   ```csharp
   workbook = excelApp.ActiveWorkbook;
   ```

2. **Compares the active workbook's path with the requested path**
   ```csharp
   string activeWbPath = workbook.FullName;
   if (activeWbPath.Equals(filePath))
   {
       // Use the already-open workbook
   }
   else
   {
       // Open the different file requested
   }
   ```

3. **Uses the already-open workbook instead of trying to open it again**

## Flow Chart

### Scenario 1: Excel Already Running with Active Workbook
```
Click Export
  ↓
"Add to active workbook?" → Yes
  ↓
Get active workbook from Excel (already open!)
  ↓
Check if it's the right workbook
  ↓
Add new worksheet to it
  ✓ Success
```

### Scenario 2: Excel Running but Different File Selected
```
Click Export
  ↓
"Add to active workbook?" → No
  ↓
File dialog → Select different file
  ↓
Open that file
  ↓
Add new worksheet to it
  ✓ Success
```

### Scenario 3: Excel Not Running
```
Click Export
  ↓
File dialog → Select/Create file
  ↓
Create new Excel instance
  ↓
Create new workbook
  ↓
Add worksheet
  ✓ Success
```

## Key Changes in Code

### Before (WRONG):
```csharp
// Always checked file system
bool fileExists = File.Exists(filePath);
if (fileExists)
{
    workbook = workbooks.Open(filePath);  // Opens already-open file!
}
```

### After (CORRECT):
```csharp
if (useExistingInstance)
{
    // Get the workbook that's ALREADY OPEN in Excel
    workbook = excelApp.ActiveWorkbook;

    // Verify it's the right one
    if (workbook.FullName == filePath)
    {
        // Perfect! Use it as-is
    }
    else
    {
        // Different file requested, open it
        workbook = workbooks.Open(filePath);
    }
}
else
{
    // Excel not running, standard file handling
    if (File.Exists(filePath))
        workbook = workbooks.Open(filePath);
    else
        workbook = workbooks.Add();
}
```

## Testing Scenarios

### Test 1: Multiple Exports to Same Workbook
1. ✅ Export first rock → Creates workbook (Excel opens with it)
2. ✅ Export second rock → Prompted to add to active workbook
3. ✅ Click Yes → Should add new tab (Granite, Basalt, etc.)
4. ✅ Export third rock → Prompted again
5. ✅ Click Yes → Should add another tab

**Expected Result**: One workbook with multiple tabs (Granite, Basalt, Limestone, etc.)

### Test 2: Export to Different Workbook While One is Open
1. ✅ Export first rock → Creates "Rocks1.xlsx" (Excel opens with it)
2. ✅ Export second rock → Prompted to add to active workbook
3. ✅ Click No → File dialog opens
4. ✅ Choose "Rocks2.xlsx" → Creates new workbook
5. ✅ Both workbooks now open in Excel

**Expected Result**: Two separate workbooks, each with its own tab

### Test 3: Excel Not Running
1. ✅ Close Excel
2. ✅ Export rock → File dialog opens
3. ✅ Choose file → Creates workbook, closes Excel

**Expected Result**: File created, Excel closed

## Error Handling

Added fallback logic in case getting ActiveWorkbook fails:
```csharp
try
{
    workbook = excelApp.ActiveWorkbook;
    // ... use it
}
catch
{
    // Fallback to standard file handling
    if (File.Exists(filePath))
        workbook = workbooks.Open(filePath);
    else
        workbook = workbooks.Add();
}
```

## Build Status
✅ **Build Successful** - Ready to test

## Summary
The fix ensures that when Excel is running with an active workbook, we **use the already-open workbook instance** instead of trying to open it again from disk. This allows multiple exports to properly add new worksheets to the same workbook.
