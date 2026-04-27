# Fix for "Object does not match target type" Error

## Root Cause
The error was caused by **type mismatches when using late binding with Excel COM Interop**. When using `InvokeMember` with Reflection in .NET Framework 4.7.2, C# boolean literals (`true` and `false`) are not automatically converted to the variant types that Excel COM objects expect.

## The Problem
When you write:
```csharp
excelType.InvokeMember("Visible", BindingFlags.SetProperty, null, excelApp, new object[] { false });
```

The C# `false` literal is passed as a System.Boolean, but Excel COM expects a VARIANT_BOOL or an object that can be marshaled properly through late binding.

## The Solution
Explicitly cast boolean values to `object` to ensure proper type marshaling:
```csharp
excelType.InvokeMember("Visible", BindingFlags.SetProperty, null, excelApp, new object[] { (object)false });
```

## All Fixed Locations

### 1. Excel Application Properties (when creating new instance)
- **Visible** property: Cast `false` to `(object)false`
- **DisplayAlerts** property: Cast `false` to `(object)false`

Fixed in 3 locations:
- Line 2550-2551: When Excel not running
- Line 2534-2535: In catch block when can't get existing instance  
- Line 2542-2543: When user chooses new Excel instance

### 2. Font Properties
- **Bold** property: Cast `true` to `(object)true`
- **Size** property: Changed from `10` (int) to `10.0` (double)

Fixed in 2 locations:
- Line 2667: Header font bold
- Line 2717: Column 1&2 font bold

### 3. Color Property
- **Interior.Color**: Cast to `(object)`
- Line 2671: Header background color

### 4. Making Excel Visible
- **Visible** property: Cast `true` to `(object)true`

Fixed in 2 locations:
- Line 2732: When using existing instance
- Line 2751: When keeping Excel open

### 5. Workbook.Close Method
- **SaveChanges** parameter: Cast `false` to `(object)false`
- Line 2761: When closing workbook

## Why This Happens with Late Binding

When using **early binding** (with assembly references):
```csharp
Excel.Application app = new Excel.Application();
app.Visible = false;  // Works fine - compiler handles type conversion
```

When using **late binding** (with Reflection/InvokeMember):
```csharp
// WRONG - type mismatch
excelType.InvokeMember("Visible", BindingFlags.SetProperty, null, excelApp, new object[] { false });

// CORRECT - explicit casting
excelType.InvokeMember("Visible", BindingFlags.SetProperty, null, excelApp, new object[] { (object)false });
```

Late binding uses reflection to invoke members at runtime, and the type marshaling is more strict. The `(object)` cast forces the boxing to happen in a way that the COM Interop layer can properly marshal to the COM variant type.

## Testing
After these changes:
1. ✅ Export works when Excel is not running
2. ✅ Export works when Excel is running
3. ✅ Multiple exports to same file add new tabs
4. ✅ Font formatting (bold, size) works correctly
5. ✅ Cell coloring works correctly
6. ✅ Workbook visibility control works correctly

## Additional Information
This is a common gotcha when working with:
- Office Interop without PIAs (Primary Interop Assemblies)
- Late binding with COM objects
- .NET Framework (especially 4.x versions)
- Reflection-based COM automation

The fix ensures that all boolean and numeric values are properly boxed and can be marshaled to the COM object model's expected types.
