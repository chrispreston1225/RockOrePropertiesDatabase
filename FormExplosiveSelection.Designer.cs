using System.Windows.Forms;
using System.Drawing;
using DevExpress.XtraEditors;

namespace RockOrePropertiesDatabase
{
    partial class FormExplosiveSelection
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblExplosiveName = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.grpFilters = new DevExpress.XtraEditors.GroupControl();
            this.cmbSource = new DevExpress.XtraEditors.ComboBoxEdit();
            this.cmbCompleteness = new DevExpress.XtraEditors.ComboBoxEdit();
            this.lblSource = new DevExpress.XtraEditors.LabelControl();
            this.lblCompleteness = new DevExpress.XtraEditors.LabelControl();
            this.lstExplosives = new System.Windows.Forms.ListBox();
            this.grpRangeSelection = new System.Windows.Forms.GroupBox();
            this.rbMin = new System.Windows.Forms.RadioButton();
            this.rbTypical = new System.Windows.Forms.RadioButton();
            this.rbMax = new System.Windows.Forms.RadioButton();
            this.dgvProperties = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.grpFilters)).BeginInit();
            this.grpFilters.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmbSource.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbCompleteness.Properties)).BeginInit();
            this.grpRangeSelection.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProperties)).BeginInit();
            this.SuspendLayout();
            // 
            // lblExplosiveName
            // 
            this.lblExplosiveName.AutoSize = true;
            this.lblExplosiveName.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblExplosiveName.Location = new System.Drawing.Point(20, 50);
            this.lblExplosiveName.Name = "lblExplosiveName";
            this.lblExplosiveName.Size = new System.Drawing.Size(93, 13);
            this.lblExplosiveName.TabIndex = 0;
            this.lblExplosiveName.Text = "Explosive Name:";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(244, 17);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Select Explosive Properties Range";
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
            this.grpFilters.Controls.Add(this.lblCompleteness);
            this.grpFilters.Controls.Add(this.lblSource);
            this.grpFilters.Controls.Add(this.cmbCompleteness);
            this.grpFilters.Controls.Add(this.cmbSource);
            this.grpFilters.Location = new System.Drawing.Point(20, 80);
            this.grpFilters.Name = "grpFilters";
            this.grpFilters.Size = new System.Drawing.Size(580, 80);
            this.grpFilters.TabIndex = 4;
            this.grpFilters.Text = "Filters";
            // 
            // cmbSource
            // 
            this.cmbSource.Location = new System.Drawing.Point(90, 30);
            this.cmbSource.Name = "cmbSource";
            this.cmbSource.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbSource.Properties.Appearance.Options.UseFont = true;
            this.cmbSource.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cmbSource.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.cmbSource.Size = new System.Drawing.Size(200, 20);
            this.cmbSource.TabIndex = 0;
            this.cmbSource.SelectedIndexChanged += new System.EventHandler(this.cmbSource_SelectedIndexChanged);
            // 
            // cmbCompleteness
            // 
            this.cmbCompleteness.Location = new System.Drawing.Point(370, 30);
            this.cmbCompleteness.Name = "cmbCompleteness";
            this.cmbCompleteness.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbCompleteness.Properties.Appearance.Options.UseFont = true;
            this.cmbCompleteness.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cmbCompleteness.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.cmbCompleteness.Size = new System.Drawing.Size(200, 20);
            this.cmbCompleteness.TabIndex = 1;
            this.cmbCompleteness.SelectedIndexChanged += new System.EventHandler(this.cmbCompleteness_SelectedIndexChanged);
            // 
            // lblSource
            // 
            this.lblSource.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSource.Appearance.Options.UseFont = true;
            this.lblSource.Location = new System.Drawing.Point(20, 33);
            this.lblSource.Name = "lblSource";
            this.lblSource.Size = new System.Drawing.Size(38, 13);
            this.lblSource.TabIndex = 2;
            this.lblSource.Text = "Source:";
            // 
            // lblCompleteness
            // 
            this.lblCompleteness.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCompleteness.Appearance.Options.UseFont = true;
            this.lblCompleteness.Location = new System.Drawing.Point(292, 33);
            this.lblCompleteness.Name = "lblCompleteness";
            this.lblCompleteness.Size = new System.Drawing.Size(68, 13);
            this.lblCompleteness.TabIndex = 3;
            this.lblCompleteness.Text = "Completeness:";
            // 
            // lstExplosives
            // 
            this.lstExplosives.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstExplosives.FormattingEnabled = true;
            this.lstExplosives.Location = new System.Drawing.Point(20, 170);
            this.lstExplosives.Name = "lstExplosives";
            this.lstExplosives.Size = new System.Drawing.Size(580, 160);
            this.lstExplosives.TabIndex = 5;
            this.lstExplosives.SelectedIndexChanged += new System.EventHandler(this.lstExplosives_SelectedIndexChanged);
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
            // FormExplosiveSelection
            // 
            this.AcceptButton = this.btnOK;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(620, 520);
            this.Controls.Add(this.dgvProperties);
            this.Controls.Add(this.grpRangeSelection);
            this.Controls.Add(this.lstExplosives);
            this.Controls.Add(this.grpFilters);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblExplosiveName);
            this.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormExplosiveSelection";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Select Explosive Properties Range";
            this.Load += new System.EventHandler(this.FormExplosiveSelection_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grpFilters)).EndInit();
            this.grpFilters.ResumeLayout(false);
            this.grpFilters.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmbSource.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbCompleteness.Properties)).EndInit();
            this.grpRangeSelection.ResumeLayout(false);
            this.grpRangeSelection.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProperties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblExplosiveName;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
        private DevExpress.XtraEditors.GroupControl grpFilters;
        private DevExpress.XtraEditors.ComboBoxEdit cmbSource;
        private DevExpress.XtraEditors.ComboBoxEdit cmbCompleteness;
        private DevExpress.XtraEditors.LabelControl lblSource;
        private DevExpress.XtraEditors.LabelControl lblCompleteness;
        private System.Windows.Forms.ListBox lstExplosives;
        private System.Windows.Forms.GroupBox grpRangeSelection;
        private System.Windows.Forms.RadioButton rbMin;
        private System.Windows.Forms.RadioButton rbTypical;
        private System.Windows.Forms.RadioButton rbMax;
        private System.Windows.Forms.DataGridView dgvProperties;
    }
}
