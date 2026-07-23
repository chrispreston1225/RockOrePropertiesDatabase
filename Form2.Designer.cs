using System.Windows.Forms;
using System.Drawing;
using DevExpress.XtraEditors;

namespace RockOrePropertiesDatabase
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblRockName = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.grpFilters = new DevExpress.XtraEditors.GroupControl();
            this.cmbRockType = new DevExpress.XtraEditors.ComboBoxEdit();
            this.cmbCategory = new DevExpress.XtraEditors.ComboBoxEdit();
            this.lblRockType = new DevExpress.XtraEditors.LabelControl();
            this.lblCategory = new DevExpress.XtraEditors.LabelControl();
            this.lstRocks = new System.Windows.Forms.ListBox();
            this.grpRangeSelection = new System.Windows.Forms.GroupBox();
            this.rbMin = new System.Windows.Forms.RadioButton();
            this.rbTypical = new System.Windows.Forms.RadioButton();
            this.rbMax = new System.Windows.Forms.RadioButton();
            this.dgvProperties = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.grpFilters)).BeginInit();
            this.grpFilters.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmbRockType.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbCategory.Properties)).BeginInit();
            this.grpRangeSelection.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProperties)).BeginInit();
            this.SuspendLayout();
            // 
            // lblRockName
            // 
            this.lblRockName.AutoSize = true;
            this.lblRockName.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRockName.Location = new System.Drawing.Point(20, 50);
            this.lblRockName.Name = "lblRockName";
            this.lblRockName.Size = new System.Drawing.Size(86, 13);
            this.lblRockName.TabIndex = 0;
            this.lblRockName.Text = "Rock/Ore Name:";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(191, 17);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Select Properties Range";
            // 
            // btnOK
            // 
            this.btnOK.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnOK.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOK.Location = new System.Drawing.Point(420, 480);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(85, 28);
            this.btnOK.TabIndex = 2;
            this.btnOK.Text = "OK";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.Location = new System.Drawing.Point(515, 480);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(85, 28);
            this.btnCancel.TabIndex = 3;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // grpFilters
            // 
            this.grpFilters.Controls.Add(this.lblCategory);
            this.grpFilters.Controls.Add(this.lblRockType);
            this.grpFilters.Controls.Add(this.cmbCategory);
            this.grpFilters.Controls.Add(this.cmbRockType);
            this.grpFilters.Location = new System.Drawing.Point(20, 80);
            this.grpFilters.Name = "grpFilters";
            this.grpFilters.Size = new System.Drawing.Size(580, 80);
            this.grpFilters.TabIndex = 4;
            this.grpFilters.Text = "Filters";
            // 
            // cmbRockType
            // 
            this.cmbRockType.Location = new System.Drawing.Point(90, 30);
            this.cmbRockType.Name = "cmbRockType";
            this.cmbRockType.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbRockType.Properties.Appearance.Options.UseFont = true;
            this.cmbRockType.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cmbRockType.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.cmbRockType.Size = new System.Drawing.Size(200, 20);
            this.cmbRockType.TabIndex = 0;
            this.cmbRockType.SelectedIndexChanged += new System.EventHandler(this.cmbRockType_SelectedIndexChanged);
            // 
            // cmbCategory
            // 
            this.cmbCategory.Location = new System.Drawing.Point(370, 30);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbCategory.Properties.Appearance.Options.UseFont = true;
            this.cmbCategory.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cmbCategory.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.cmbCategory.Size = new System.Drawing.Size(200, 20);
            this.cmbCategory.TabIndex = 1;
            this.cmbCategory.SelectedIndexChanged += new System.EventHandler(this.cmbCategory_SelectedIndexChanged);
            // 
            // lblRockType
            // 
            this.lblRockType.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRockType.Appearance.Options.UseFont = true;
            this.lblRockType.Location = new System.Drawing.Point(20, 33);
            this.lblRockType.Name = "lblRockType";
            this.lblRockType.Size = new System.Drawing.Size(56, 13);
            this.lblRockType.TabIndex = 2;
            this.lblRockType.Text = "Rock Type:";
            // 
            // lblCategory
            // 
            this.lblCategory.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCategory.Appearance.Options.UseFont = true;
            this.lblCategory.Location = new System.Drawing.Point(310, 33);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(50, 13);
            this.lblCategory.TabIndex = 3;
            this.lblCategory.Text = "Category:";
            // 
            // lstRocks
            // 
            this.lstRocks.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstRocks.FormattingEnabled = true;
            this.lstRocks.Location = new System.Drawing.Point(20, 170);
            this.lstRocks.Name = "lstRocks";
            this.lstRocks.Size = new System.Drawing.Size(580, 160);
            this.lstRocks.TabIndex = 5;
            this.lstRocks.SelectedIndexChanged += new System.EventHandler(this.lstRocks_SelectedIndexChanged);
            // 
            // grpRangeSelection
            // 
            this.grpRangeSelection.Controls.Add(this.rbMax);
            this.grpRangeSelection.Controls.Add(this.rbTypical);
            this.grpRangeSelection.Controls.Add(this.rbMin);
            this.grpRangeSelection.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpRangeSelection.Location = new System.Drawing.Point(20, 340);
            this.grpRangeSelection.Name = "grpRangeSelection";
            this.grpRangeSelection.Size = new System.Drawing.Size(580, 120);
            this.grpRangeSelection.TabIndex = 6;
            this.grpRangeSelection.TabStop = false;
            this.grpRangeSelection.Text = "Value Range Selection";
            // 
            // rbMin
            // 
            this.rbMin.AutoSize = true;
            this.rbMin.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbMin.Location = new System.Drawing.Point(30, 35);
            this.rbMin.Name = "rbMin";
            this.rbMin.Size = new System.Drawing.Size(161, 17);
            this.rbMin.TabIndex = 0;
            this.rbMin.Text = "Minimum (Conservative)";
            this.rbMin.UseVisualStyleBackColor = true;
            // 
            // rbTypical
            // 
            this.rbTypical.AutoSize = true;
            this.rbTypical.Checked = true;
            this.rbTypical.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbTypical.Location = new System.Drawing.Point(30, 60);
            this.rbTypical.Name = "rbTypical";
            this.rbTypical.Size = new System.Drawing.Size(186, 17);
            this.rbTypical.TabIndex = 1;
            this.rbTypical.TabStop = true;
            this.rbTypical.Text = "Typical (Recommended)";
            this.rbTypical.UseVisualStyleBackColor = true;
            // 
            // rbMax
            // 
            this.rbMax.AutoSize = true;
            this.rbMax.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbMax.Location = new System.Drawing.Point(30, 85);
            this.rbMax.Name = "rbMax";
            this.rbMax.Size = new System.Drawing.Size(148, 17);
            this.rbMax.TabIndex = 2;
            this.rbMax.Text = "Maximum (Optimistic)";
            this.rbMax.UseVisualStyleBackColor = true;
            // 
            // dgvProperties
            // 
            this.dgvProperties.AllowUserToAddRows = false;
            this.dgvProperties.AllowUserToDeleteRows = false;
            this.dgvProperties.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProperties.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProperties.Location = new System.Drawing.Point(20, 310);
            this.dgvProperties.Name = "dgvProperties";
            this.dgvProperties.ReadOnly = true;
            this.dgvProperties.RowHeadersVisible = false;
            this.dgvProperties.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProperties.Size = new System.Drawing.Size(580, 150);
            this.dgvProperties.TabIndex = 10;
            // 
            // Form2
            // 
            this.AcceptButton = this.btnOK;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(620, 520);
            this.Controls.Add(this.dgvProperties);
            this.Controls.Add(this.grpRangeSelection);
            this.Controls.Add(this.lstRocks);
            this.Controls.Add(this.grpFilters);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblRockName);
            this.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Select Properties Range";
            this.Load += new System.EventHandler(this.Form2_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grpFilters)).EndInit();
            this.grpFilters.ResumeLayout(false);
            this.grpFilters.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmbRockType.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbCategory.Properties)).EndInit();
            this.grpRangeSelection.ResumeLayout(false);
            this.grpRangeSelection.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProperties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblRockName;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
        private DevExpress.XtraEditors.GroupControl grpFilters;
        private DevExpress.XtraEditors.ComboBoxEdit cmbRockType;
        private DevExpress.XtraEditors.ComboBoxEdit cmbCategory;
        private DevExpress.XtraEditors.LabelControl lblRockType;
        private DevExpress.XtraEditors.LabelControl lblCategory;
        private System.Windows.Forms.ListBox lstRocks;
        private System.Windows.Forms.GroupBox grpRangeSelection;
        private System.Windows.Forms.RadioButton rbMin;
        private System.Windows.Forms.RadioButton rbTypical;
        private System.Windows.Forms.RadioButton rbMax;
        private System.Windows.Forms.DataGridView dgvProperties;
    }
}
