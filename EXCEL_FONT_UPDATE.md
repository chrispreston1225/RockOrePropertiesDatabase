# Excel Export Font Update: Calibri 10pt

## Changes Made

### **Font Style Updated**
Changed from **Aptos** to **Calibri** for all cells in the exported Excel worksheets.

### **Font Specifications**

#### ✅ **Header Row (Row 1)**
- **Font**: Calibri
- **Size**: 10pt
- **Style**: **Bold**
- **Applies to**: Columns "#", "Parameter", "Value"

#### ✅ **Data Rows (Row 2 onwards)**
- **Font**: Calibri
- **Size**: 10pt
- **Style**: Regular (NOT bold)
- **Applies to**: All columns (1, 2, and 3)

### **Previous Behavior (Removed)**
- ❌ Columns 1 and 2 (# and Parameter) were bold in data rows
- ❌ Font was Aptos instead of Calibri

### **New Behavior**
- ✅ Only header row is bold
- ✅ All data cells use regular (non-bold) Calibri 10pt
- ✅ Consistent formatting across all columns

---

## Visual Comparison

### **Before:**
```
┌─────┬────────────────────┬────────┐
│  #  │    Parameter       │ Value  │ ← Bold Aptos 10pt
├─────┼────────────────────┼────────┤
│  1  │ Rock Name          │ Granite│ ← #1 and #2 were Bold Aptos
│  2  │ Specific Density   │ 2.65   │ ← #1 and #2 were Bold Aptos
│  3  │ RMR                │ 75     │ ← #1 and #2 were Bold Aptos
└─────┴────────────────────┴────────┘
```

### **After:**
```
┌─────┬────────────────────┬────────┐
│  #  │    Parameter       │ Value  │ ← Bold Calibri 10pt (only row bold)
├─────┼────────────────────┼────────┤
│  1  │ Rock Name          │ Granite│ ← Regular Calibri 10pt
│  2  │ Specific Density   │ 2.65   │ ← Regular Calibri 10pt
│  3  │ RMR                │ 75     │ ← Regular Calibri 10pt
└─────┴────────────────────┴────────┘
```

---

## Code Changes

### **Header Formatting**
```csharp
// Changed font from Aptos to Calibri
headerFont.InvokeMember("Name", ..., new object[] { "Calibri" });
headerFont.InvokeMember("Size", ..., new object[] { 10.0 });
headerFont.InvokeMember("Bold", ..., new object[] { true });
```

### **Data Formatting**
```csharp
// Changed font from Aptos to Calibri
allDataFont.InvokeMember("Name", ..., new object[] { "Calibri" });
allDataFont.InvokeMember("Size", ..., new object[] { 10.0 });

// NEW: Explicitly set to regular (not bold)
allDataFont.InvokeMember("Bold", ..., new object[] { false });
```

### **Removed Code**
```csharp
// OLD: Made columns 1 and 2 bold (no longer needed)
// object col1And2Range = GetRange(worksheet, 2, 1, row - 1, 2);
// object col1And2Font = col1And2Range.GetType().InvokeMember("Font", ...);
// col1And2Font.GetType().InvokeMember("Bold", ..., new object[] { true });
// ^^^ THIS CODE WAS REMOVED
```

---

## Benefits

### **Consistency** 📊
- All data cells have identical formatting
- Only headers stand out with bold
- Professional, clean appearance

### **Readability** 📖
- Calibri is a standard, highly readable font
- 10pt is optimal for data tables
- Bold headers provide clear visual hierarchy

### **Excel Standard** ✅
- Calibri is Excel's default font (since Excel 2007)
- Matches user expectations
- Familiar to all Excel users

---

## Testing Checklist

✅ **Header Row**
- Font: Calibri
- Size: 10pt
- Style: Bold

✅ **Column 1 (# numbers)**
- Font: Calibri
- Size: 10pt
- Style: Regular (not bold)

✅ **Column 2 (Parameter names)**
- Font: Calibri
- Size: 10pt
- Style: Regular (not bold)

✅ **Column 3 (Values)**
- Font: Calibri
- Size: 10pt
- Style: Regular (not bold)

✅ **Background Color**
- Header row: Light gray (unchanged)
- Data rows: White (unchanged)

---

## Build Status
✅ **Build Successful** - Ready to test

## Files Modified
- `Form1.cs` (lines 2770-2845)
  - Updated header font to Calibri
  - Updated data font to Calibri
  - Removed bold formatting from columns 1 and 2
  - Added explicit `Bold = false` for all data cells

---

## Summary
Excel exports now use **Calibri 10pt** for all content, with **bold applied only to headers**. This provides a clean, professional, and standard Excel appearance with clear visual hierarchy.
