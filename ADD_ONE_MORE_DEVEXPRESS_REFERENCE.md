# Add One More DevExpress Reference

## ⚠️ Missing Reference Found!

We need to add one more DevExpress DLL for the controls to work properly.

---

## Quick Fix - Add This Reference

1. **Right-click** the project `RockOrePropertiesDatabase` in Solution Explorer

2. Click **Add** → **Reference...**

3. Click **Browse...** button (bottom right)

4. Navigate to: `C:\Program Files\DevExpress 26.1\Components\Bin\Framework`

5. **Select this file**:
   - ☑ `DevExpress.Data.Desktop.v26.1.dll`

6. Click **Add**, then click **OK**

7. **Build** the solution (Ctrl+Shift+B)

---

## Exact File Location

```
C:\Program Files\DevExpress 26.1\Components\Bin\Framework\DevExpress.Data.Desktop.v26.1.dll
```

---

## After Adding This Reference

The build should succeed and you'll have:
- ✅ DevExpress.Data.v26.1
- ✅ DevExpress.Utils.v26.1
- ✅ DevExpress.XtraEditors.v26.1
- ✅ DevExpress.Data.Desktop.v26.1 ← NEW

---

**Add this one reference, rebuild, and let me know when it builds successfully!**
