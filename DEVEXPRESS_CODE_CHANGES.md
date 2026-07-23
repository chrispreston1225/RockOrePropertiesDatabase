# DevExpress Conversion - Code Changes

## Form1.cs - Add Using Statements

Add these at the top of Form1.cs:

```csharp
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
```

---

## Form1.Designer.cs - Variable Declarations

### **FIND (around line 71-78):**
```csharp
this.grpRockInfo = new System.Windows.Forms.GroupBox();
this.txtRockName = new System.Windows.Forms.TextBox();
this.txtAlias = new System.Windows.Forms.TextBox();
this.txtRockType = new System.Windows.Forms.TextBox();
this.txtInfoSource = new System.Windows.Forms.TextBox();
```

### **REPLACE WITH:**
```csharp
this.grpRockInfo = new DevExpress.XtraEditors.GroupControl();
this.txtRockName = new DevExpress.XtraEditors.TextEdit();
this.txtAlias = new DevExpress.XtraEditors.TextEdit();
this.txtRockType = new DevExpress.XtraEditors.TextEdit();
this.txtInfoSource = new DevExpress.XtraEditors.TextEdit();
```

---

## Form1.Designer.cs - Field Declarations (at bottom)

### **FIND (around line 1300+):**
```csharp
private System.Windows.Forms.GroupBox grpRockInfo;
private System.Windows.Forms.TextBox txtRockName;
private System.Windows.Forms.TextBox txtAlias;
private System.Windows.Forms.TextBox txtRockType;
private System.Windows.Forms.TextBox txtInfoSource;
```

### **REPLACE WITH:**
```csharp
private DevExpress.XtraEditors.GroupControl grpRockInfo;
private DevExpress.XtraEditors.TextEdit txtRockName;
private DevExpress.XtraEditors.TextEdit txtAlias;
private DevExpress.XtraEditors.TextEdit txtRockType;
private DevExpress.XtraEditors.TextEdit txtInfoSource;
```

---

## Form1.Designer.cs - Control Configuration

### **grpRockInfo Configuration**

DevExpress GroupControl has slightly different properties. The initialization will change from:

```csharp
// OLD - System.Windows.Forms.GroupBox
this.grpRockInfo.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
this.grpRockInfo.Location = new System.Drawing.Point(12, 82);
this.grpRockInfo.Name = "grpRockInfo";
this.grpRockInfo.Size = new System.Drawing.Size(400, 133);
this.grpRockInfo.TabIndex = 1;
this.grpRockInfo.TabStop = false;
this.grpRockInfo.Text = "Rock/Ore Information";
```

To:

```csharp
// NEW - DevExpress.XtraEditors.GroupControl
this.grpRockInfo.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
this.grpRockInfo.Appearance.Options.UseFont = true;
this.grpRockInfo.Location = new System.Drawing.Point(12, 82);
this.grpRockInfo.Name = "grpRockInfo";
this.grpRockInfo.Size = new System.Drawing.Size(400, 133);
this.grpRockInfo.TabIndex = 1;
this.grpRockInfo.Text = "Rock/Ore Information";
```

### **TextEdit Controls Configuration**

For each TextEdit, the properties change slightly. Example for txtRockName:

```csharp
// OLD - System.Windows.Forms.TextBox
this.txtRockName.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
this.txtRockName.Font = new System.Drawing.Font("Tahoma", 8F);
this.txtRockName.ForeColor = System.Drawing.Color.Black;
this.txtRockName.Location = new System.Drawing.Point(150, 19);
this.txtRockName.Name = "txtRockName";
this.txtRockName.Size = new System.Drawing.Size(230, 20);
this.txtRockName.TabIndex = 2;
this.txtRockName.TextChanged += new System.EventHandler(this.txtRockName_TextChanged);
```

To:

```csharp
// NEW - DevExpress.XtraEditors.TextEdit
this.txtRockName.Location = new System.Drawing.Point(150, 19);
this.txtRockName.Name = "txtRockName";
this.txtRockName.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
this.txtRockName.Properties.Appearance.Options.UseFont = true;
this.txtRockName.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
this.txtRockName.Size = new System.Drawing.Size(230, 20);
this.txtRockName.TabIndex = 2;
this.txtRockName.EditValueChanged += new System.EventHandler(this.txtRockName_TextChanged);
```

**Key Differences:**
- Font → `Properties.Appearance.Font` + `Properties.Appearance.Options.UseFont = true`
- CharacterCasing → `Properties.CharacterCasing`
- TextChanged → `EditValueChanged` (though TextChanged still works)

---

## Important Notes

1. **Event Handlers**: DevExpress TextEdit uses `EditValueChanged` instead of `TextChanged`, but `TextChanged` is also available for compatibility

2. **Text Property**: Both `.Text` and `.EditValue` work, but `.EditValue` returns `object` and is more DevExpress-native

3. **Validation**: DevExpress controls support built-in validation through `Properties.ValidateOnEnter` and error providers

4. **Appearance**: All appearance settings go through `Properties.Appearance` sub-properties

---

## Next Steps After Manual Changes

If you prefer, I can make these changes automatically once you:
1. Add the DevExpress references through Visual Studio
2. Close and reopen the solution (so the toolbox recognizes DevExpress controls)
3. Let me know, and I'll make all the code changes
