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
            txtCurrentRockName = new LabelControl();
            lblTitle = new Label();
            btnOK = new Button();
            btnCancel = new Button();
            grpFilters = new GroupControl();
            lblCategory = new LabelControl();
            lblRockType = new LabelControl();
            cmbCategory = new ComboBoxEdit();
            cmbRockType = new ComboBoxEdit();
            grpRangeSelection = new GroupControl();
            dgvProperties = new DataGridView();
            lstRocks = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)grpFilters).BeginInit();
            grpFilters.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)cmbCategory.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbRockType.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grpRangeSelection).BeginInit();
            grpRangeSelection.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProperties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lstRocks).BeginInit();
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
            // txtCurrentRockName
            // 
            txtCurrentRockName.Appearance.BackColor = Color.Gainsboro;
            txtCurrentRockName.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtCurrentRockName.Appearance.ForeColor = Color.Black;
            txtCurrentRockName.Appearance.Options.UseBackColor = true;
            txtCurrentRockName.Appearance.Options.UseFont = true;
            txtCurrentRockName.Appearance.Options.UseForeColor = true;
            txtCurrentRockName.AutoSizeMode = LabelAutoSizeMode.None;
            txtCurrentRockName.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            txtCurrentRockName.Location = new Point(125, 47);
            txtCurrentRockName.Name = "txtCurrentRockName";
            txtCurrentRockName.Padding = new Padding(3, 2, 3, 2);
            txtCurrentRockName.Size = new Size(250, 21);
            txtCurrentRockName.TabIndex = 11;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(166, 17);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Rock Properties Listing";
            // 
            // btnOK
            // 
            btnOK.DialogResult = DialogResult.OK;
            btnOK.Font = new Font("Tahoma", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnOK.Location = new Point(20, 625);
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
            btnCancel.Location = new Point(125, 625);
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
            grpFilters.Controls.Add(lstRocks);
            grpFilters.Location = new Point(20, 74);
            grpFilters.Name = "grpFilters";
            grpFilters.Size = new Size(690, 233);
            grpFilters.TabIndex = 4;
            grpFilters.Text = "Filters";
            // 
            // lblCategory
            // 
            lblCategory.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCategory.Appearance.Options.UseFont = true;
            lblCategory.Location = new Point(296, 33);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(49, 13);
            lblCategory.TabIndex = 3;
            lblCategory.Text = "Category:";
            // 
            // lblRockType
            // 
            lblRockType.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRockType.Appearance.Options.UseFont = true;
            lblRockType.Location = new Point(5, 33);
            lblRockType.Name = "lblRockType";
            lblRockType.Size = new Size(54, 13);
            lblRockType.TabIndex = 2;
            lblRockType.Text = "Rock Type:";
            // 
            // cmbCategory
            // 
            cmbCategory.Location = new Point(351, 30);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Properties.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbCategory.Properties.Appearance.Options.UseFont = true;
            cmbCategory.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbCategory.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            cmbCategory.Size = new Size(219, 20);
            cmbCategory.TabIndex = 1;
            cmbCategory.SelectedIndexChanged += cmbCategory_SelectedIndexChanged;
            // 
            // cmbRockType
            // 
            cmbRockType.Location = new Point(65, 30);
            cmbRockType.Name = "cmbRockType";
            cmbRockType.Properties.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbRockType.Properties.Appearance.Options.UseFont = true;
            cmbRockType.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbRockType.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            cmbRockType.Size = new Size(225, 20);
            cmbRockType.TabIndex = 0;
            cmbRockType.SelectedIndexChanged += cmbRockType_SelectedIndexChanged;
            // 
            // grpRangeSelection
            // 
            grpRangeSelection.Controls.Add(dgvProperties);
            grpRangeSelection.Location = new Point(22, 313);
            grpRangeSelection.Name = "grpRangeSelection";
            grpRangeSelection.Size = new Size(691, 205);
            grpRangeSelection.TabIndex = 6;
            grpRangeSelection.Text = "Value Range Selection";
            // 
            // dgvProperties
            // 
            dgvProperties.AllowUserToAddRows = false;
            dgvProperties.AllowUserToDeleteRows = false;
            dgvProperties.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProperties.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProperties.Dock = DockStyle.Fill;
            dgvProperties.Location = new Point(2, 23);
            dgvProperties.MaximumSize = new Size(700, 200);
            dgvProperties.Name = "dgvProperties";
            dgvProperties.ReadOnly = true;
            dgvProperties.RowHeadersVisible = false;
            dgvProperties.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProperties.Size = new Size(687, 180);
            dgvProperties.TabIndex = 10;
            // 
            // lstRocks
            // 
            lstRocks.AllowUserToAddRows = false;
            lstRocks.AllowUserToDeleteRows = false;
            lstRocks.AllowUserToResizeRows = false;
            lstRocks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            lstRocks.Dock = DockStyle.Bottom;
            lstRocks.Location = new Point(2, 26);
            lstRocks.MultiSelect = false;
            lstRocks.Name = "lstRocks";
            lstRocks.ReadOnly = true;
            lstRocks.RowHeadersVisible = false;
            lstRocks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            lstRocks.Size = new Size(686, 205);
            lstRocks.TabIndex = 6;
            lstRocks.SelectionChanged += lstRocks_SelectedIndexChanged;
            // 
            // Form2
            // 
            AcceptButton = btnOK;
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Gainsboro;
            CancelButton = btnCancel;
            ClientSize = new Size(722, 665);
            Controls.Add(grpRangeSelection);
            Controls.Add(grpFilters);
            Controls.Add(txtCurrentRockName);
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
            ((System.ComponentModel.ISupportInitialize)grpRangeSelection).EndInit();
            grpRangeSelection.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvProperties).EndInit();
            ((System.ComponentModel.ISupportInitialize)lstRocks).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblRockName;
        private DevExpress.XtraEditors.LabelControl txtCurrentRockName;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
        private DevExpress.XtraEditors.GroupControl grpFilters;
        private DevExpress.XtraEditors.ComboBoxEdit cmbRockType;
        private DevExpress.XtraEditors.ComboBoxEdit cmbCategory;
        private DevExpress.XtraEditors.LabelControl lblRockType;
        private DevExpress.XtraEditors.LabelControl lblCategory;
        private DevExpress.XtraEditors.GroupControl grpRangeSelection;
        private System.Windows.Forms.DataGridView dgvProperties;
        private DataGridView lstRocks;
    }
}
