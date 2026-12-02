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
            lblRockName = new Label();
            lblTitle = new Label();
            btnOK = new Button();
            btnCancel = new Button();
            grpFilters = new GroupControl();
            lblCategory = new LabelControl();
            lblRockType = new LabelControl();
            cmbCategory = new ComboBoxEdit();
            cmbRockType = new ComboBoxEdit();
            lstRocks = new ListBox();
            grpRangeSelection = new GroupBox();
            rbMax = new RadioButton();
            rbTypical = new RadioButton();
            rbMin = new RadioButton();
            dgvProperties = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)grpFilters).BeginInit();
            grpFilters.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)cmbCategory.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbRockType.Properties).BeginInit();
            grpRangeSelection.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProperties).BeginInit();
            SuspendLayout();
            // 
            // lblRockName
            // 
            lblRockName.AutoSize = true;
            lblRockName.Font = new Font("Tahoma", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRockName.Location = new Point(20, 50);
            lblRockName.Name = "lblRockName";
            lblRockName.Size = new Size(99, 13);
            lblRockName.TabIndex = 0;
            lblRockName.Text = "Rock/Ore Name:";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(172, 17);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Select Properties Range";
            // 
            // btnOK
            // 
            btnOK.DialogResult = DialogResult.OK;
            btnOK.Font = new Font("Tahoma", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnOK.Location = new Point(420, 480);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(85, 28);
            btnOK.TabIndex = 2;
            btnOK.Text = "OK";
            btnOK.UseVisualStyleBackColor = true;
            btnOK.Click += btnOK_Click;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Font = new Font("Tahoma", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCancel.Location = new Point(515, 480);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(85, 28);
            btnCancel.TabIndex = 3;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // grpFilters
            // 
            grpFilters.Controls.Add(lblCategory);
            grpFilters.Controls.Add(lblRockType);
            grpFilters.Controls.Add(cmbCategory);
            grpFilters.Controls.Add(cmbRockType);
            grpFilters.Location = new Point(20, 80);
            grpFilters.Name = "grpFilters";
            grpFilters.Size = new Size(580, 80);
            grpFilters.TabIndex = 4;
            grpFilters.Text = "Filters";
            // 
            // lblCategory
            // 
            lblCategory.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCategory.Appearance.Options.UseFont = true;
            lblCategory.Location = new Point(310, 33);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(49, 13);
            lblCategory.TabIndex = 3;
            lblCategory.Text = "Category:";
            // 
            // lblRockType
            // 
            lblRockType.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRockType.Appearance.Options.UseFont = true;
            lblRockType.Location = new Point(20, 33);
            lblRockType.Name = "lblRockType";
            lblRockType.Size = new Size(54, 13);
            lblRockType.TabIndex = 2;
            lblRockType.Text = "Rock Type:";
            // 
            // cmbCategory
            // 
            cmbCategory.Location = new Point(370, 30);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Properties.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbCategory.Properties.Appearance.Options.UseFont = true;
            cmbCategory.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbCategory.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            cmbCategory.Size = new Size(200, 20);
            cmbCategory.TabIndex = 1;
            cmbCategory.SelectedIndexChanged += cmbCategory_SelectedIndexChanged;
            // 
            // cmbRockType
            // 
            cmbRockType.Location = new Point(90, 30);
            cmbRockType.Name = "cmbRockType";
            cmbRockType.Properties.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbRockType.Properties.Appearance.Options.UseFont = true;
            cmbRockType.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbRockType.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            cmbRockType.Size = new Size(200, 20);
            cmbRockType.TabIndex = 0;
            cmbRockType.SelectedIndexChanged += cmbRockType_SelectedIndexChanged;
            // 
            // lstRocks
            // 
            lstRocks.Font = new Font("Tahoma", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lstRocks.FormattingEnabled = true;
            lstRocks.ItemHeight = 13;
            lstRocks.Location = new Point(20, 170);
            lstRocks.Name = "lstRocks";
            lstRocks.Size = new Size(580, 160);
            lstRocks.TabIndex = 5;
            lstRocks.SelectedIndexChanged += lstRocks_SelectedIndexChanged;
            // 
            // grpRangeSelection
            // 
            grpRangeSelection.Controls.Add(rbMax);
            grpRangeSelection.Controls.Add(rbTypical);
            grpRangeSelection.Controls.Add(rbMin);
            grpRangeSelection.Font = new Font("Tahoma", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpRangeSelection.Location = new Point(20, 340);
            grpRangeSelection.Name = "grpRangeSelection";
            grpRangeSelection.Size = new Size(580, 120);
            grpRangeSelection.TabIndex = 6;
            grpRangeSelection.TabStop = false;
            grpRangeSelection.Text = "Value Range Selection";
            // 
            // rbMax
            // 
            rbMax.AutoSize = true;
            rbMax.Font = new Font("Tahoma", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rbMax.Location = new Point(30, 85);
            rbMax.Name = "rbMax";
            rbMax.Size = new Size(126, 17);
            rbMax.TabIndex = 2;
            rbMax.Text = "Maximum (Optimistic)";
            rbMax.UseVisualStyleBackColor = true;
            // 
            // rbTypical
            // 
            rbTypical.AutoSize = true;
            rbTypical.Checked = true;
            rbTypical.Font = new Font("Tahoma", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rbTypical.Location = new Point(30, 60);
            rbTypical.Name = "rbTypical";
            rbTypical.Size = new Size(139, 17);
            rbTypical.TabIndex = 1;
            rbTypical.TabStop = true;
            rbTypical.Text = "Typical (Recommended)";
            rbTypical.UseVisualStyleBackColor = true;
            // 
            // rbMin
            // 
            rbMin.AutoSize = true;
            rbMin.Font = new Font("Tahoma", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rbMin.Location = new Point(30, 35);
            rbMin.Name = "rbMin";
            rbMin.Size = new Size(140, 17);
            rbMin.TabIndex = 0;
            rbMin.Text = "Minimum (Conservative)";
            rbMin.UseVisualStyleBackColor = true;
            // 
            // dgvProperties
            // 
            dgvProperties.AllowUserToAddRows = false;
            dgvProperties.AllowUserToDeleteRows = false;
            dgvProperties.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProperties.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProperties.Location = new Point(20, 310);
            dgvProperties.Name = "dgvProperties";
            dgvProperties.ReadOnly = true;
            dgvProperties.RowHeadersVisible = false;
            dgvProperties.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProperties.Size = new Size(580, 150);
            dgvProperties.TabIndex = 10;
            // 
            // Form2
            // 
            AcceptButton = btnOK;
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size(620, 520);
            Controls.Add(dgvProperties);
            Controls.Add(grpRangeSelection);
            Controls.Add(lstRocks);
            Controls.Add(grpFilters);
            Controls.Add(btnCancel);
            Controls.Add(btnOK);
            Controls.Add(lblTitle);
            Controls.Add(lblRockName);
            Font = new Font("Tahoma", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form2";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Select Properties Range";
            Load += Form2_Load;
            ((System.ComponentModel.ISupportInitialize)grpFilters).EndInit();
            grpFilters.ResumeLayout(false);
            grpFilters.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)cmbCategory.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbRockType.Properties).EndInit();
            grpRangeSelection.ResumeLayout(false);
            grpRangeSelection.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProperties).EndInit();
            ResumeLayout(false);
            PerformLayout();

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
