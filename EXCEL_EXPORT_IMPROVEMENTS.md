# Excel Export Improvements

## Summary
The Excel export functionality has been enhanced to add new worksheets (tabs) to existing workbooks instead of always creating new files. This allows users to consolidate multiple rock property exports into a single workbook.

## Changes Made

### 1. **Smart Workbook Handling**
- The export now checks if the selected file already exists
- If the file exists, it opens the existing workbook and adds a new worksheet
- If the file doesn't exist, it creates a new workbook as before

### 2. **Unique Worksheet Naming**
- Each exported record gets its own uniquely named worksheet
- The worksheet name is based on the rock name (e.g., "Granite", "Basalt")
- If a worksheet with the same name already exists, a counter is appended (e.g., "Granite_1", "Granite_2")
- Sheet names are sanitized to comply with Excel's naming rules:
  - Invalid characters (\ / ? * [ ] :) are replaced with underscores
  - Names are truncated to Excel's 31-character limit

### 3. **Enhanced User Experience**
- **File Selection**: Dialog title updated to "Export to Excel - Select or Create Workbook"
- **Confirmation**: When selecting an existing file, users are asked to confirm adding a new worksheet
- **Feedback**: Success messages now indicate whether a worksheet was added or a new file was created

### 4. **Bug Fixes**
- Fixed "Object does not match target type" error by using correct data types:
  - Font size now uses `double` (10.0) instead of `int` (10)
  - Color values now explicitly cast to `double`

## Usage

### First Export
1. Click the Export to Excel button
2. Choose a file name (e.g., "RockProperties.xlsx")
3. The file is created with the first worksheet

### Subsequent Exports
1. Click Export to Excel button
2. Select the **same file** you used before (or a different one)
3. Confirm you want to add a new worksheet
4. A new tab is added with a unique name based on the rock name

### Result
You now have a single Excel workbook with multiple tabs, each containing different rock property data:
- Sheet 1: "Granite"
- Sheet 2: "Basalt"
- Sheet 3: "Limestone"
- Sheet 4: "Granite_1" (if you export Granite again)

## Technical Details

### New Helper Methods
1. **`SanitizeSheetName(string name)`**
   - Removes/replaces invalid characters
   - Enforces 31-character limit
   - Ensures sheet name compliance with Excel rules

2. **`GetUniqueSheetName(object worksheets, string baseName)`**
   - Checks existing worksheet names
   - Appends counter if name already exists
   - Ensures uniqueness across all sheets

### Modified Logic
- Lines 2528-2560: Workbook creation/opening logic
- Lines 2368-2415: User confirmation and feedback messages
- Lines 2774-2831: New helper methods for sheet name management

## Benefits
✅ **Organization**: Keep all rock exports in one file  
✅ **Flexibility**: Can still create separate files if desired  
✅ **User-Friendly**: Clear prompts and feedback  
✅ **Reliable**: Proper error handling and validation  
✅ **Excel-Compliant**: Follows all Excel naming and structure rules
