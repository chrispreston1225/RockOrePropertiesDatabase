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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            txtCurrentRockName = new Label();
            lblRockName = new Label();
            lblTitle = new Label();
            btnOK = new Button();
            grpFilters = new GroupControl();
            lstRocks = new DataGridView();
            lblCategory = new LabelControl();
            lblRockType = new LabelControl();
            cmbCategory = new ComboBoxEdit();
            cmbRockType = new ComboBoxEdit();
            grpRangeSelection = new GroupControl();
            dgvProperties = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)grpFilters).BeginInit();
            grpFilters.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)lstRocks).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbCategory.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbRockType.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grpRangeSelection).BeginInit();
            grpRangeSelection.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProperties).BeginInit();
            SuspendLayout();
            // 
            // txtCurrentRockName
            // 
            txtCurrentRockName.AutoSize = true;
            txtCurrentRockName.BackColor = Color.Gainsboro;
            txtCurrentRockName.Font = new Font("Tahoma", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtCurrentRockName.ForeColor = Color.Black;
            txtCurrentRockName.Location = new Point(116, 36);
            txtCurrentRockName.Name = "txtCurrentRockName";
            txtCurrentRockName.Padding = new Padding(3, 2, 3, 2);
            txtCurrentRockName.Size = new Size(68, 17);
            txtCurrentRockName.TabIndex = 11;
            txtCurrentRockName.Text = "asdfasdfd";
            txtCurrentRockName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblRockName
            // 
            lblRockName.AutoSize = true;
            lblRockName.BackColor = Color.Gainsboro;
            lblRockName.Font = new Font("Tahoma", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRockName.ForeColor = Color.Black;
            lblRockName.Location = new Point(11, 38);
            lblRockName.Name = "lblRockName";
            lblRockName.Size = new Size(99, 13);
            lblRockName.TabIndex = 0;
            lblRockName.Text = "Rock/Ore Name:";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(11, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(166, 17);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Rock Properties Listing";
            // 
            // btnOK
            // 
            btnOK.DialogResult = DialogResult.OK;
            btnOK.Font = new Font("Tahoma", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnOK.Location = new Point(16, 601);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(120, 28);
            btnOK.TabIndex = 2;
            btnOK.Text = "Select and Close";
            btnOK.UseVisualStyleBackColor = true;
            btnOK.Click += btnOK_Click;
            // 
            // grpFilters
            // 
            grpFilters.Controls.Add(lstRocks);
            grpFilters.Location = new Point(12, 94);
            grpFilters.Name = "grpFilters";
            grpFilters.Size = new Size(698, 217);
            grpFilters.TabIndex = 4;
            grpFilters.Text = "Filters";
            // 
            // lstRocks
            // 
            lstRocks.AllowUserToAddRows = false;
            lstRocks.AllowUserToDeleteRows = false;
            lstRocks.AllowUserToResizeRows = false;
            lstRocks.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Tahoma", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = Color.LightBlue;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            lstRocks.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            lstRocks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Tahoma", 8.25F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(40, 40, 40);
            dataGridViewCellStyle2.SelectionBackColor = Color.LightBlue;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            lstRocks.DefaultCellStyle = dataGridViewCellStyle2;
            lstRocks.Dock = DockStyle.Fill;
            lstRocks.GridColor = Color.LightGray;
            lstRocks.Location = new Point(2, 23);
            lstRocks.MultiSelect = false;
            lstRocks.Name = "lstRocks";
            lstRocks.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Control;
            dataGridViewCellStyle3.Font = new Font("Tahoma", 8.25F);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            lstRocks.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            lstRocks.RowHeadersVisible = false;
            lstRocks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            lstRocks.Size = new Size(694, 192);
            lstRocks.TabIndex = 6;
            lstRocks.SelectionChanged += lstRocks_SelectedIndexChanged;
            // 
            // lblCategory
            // 
            lblCategory.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCategory.Appearance.Options.UseFont = true;
            lblCategory.Location = new Point(355, 71);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(55, 13);
            lblCategory.TabIndex = 3;
            lblCategory.Text = "Category:";
            // 
            // lblRockType
            // 
            lblRockType.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRockType.Appearance.Options.UseFont = true;
            lblRockType.Location = new Point(15, 71);
            lblRockType.Name = "lblRockType";
            lblRockType.Size = new Size(62, 13);
            lblRockType.TabIndex = 2;
            lblRockType.Text = "Rock Type:";
            // 
            // cmbCategory
            // 
            cmbCategory.Location = new Point(421, 68);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Properties.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbCategory.Properties.Appearance.Options.UseFont = true;
            cmbCategory.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbCategory.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            cmbCategory.Size = new Size(289, 20);
            cmbCategory.TabIndex = 1;
            cmbCategory.SelectedIndexChanged += cmbCategory_SelectedIndexChanged;
            // 
            // cmbRockType
            // 
            cmbRockType.Location = new Point(83, 68);
            cmbRockType.Name = "cmbRockType";
            cmbRockType.Properties.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbRockType.Properties.Appearance.Options.UseFont = true;
            cmbRockType.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbRockType.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            cmbRockType.Size = new Size(266, 20);
            cmbRockType.TabIndex = 0;
            cmbRockType.SelectedIndexChanged += cmbRockType_SelectedIndexChanged;
            // 
            // grpRangeSelection
            // 
            grpRangeSelection.Controls.Add(dgvProperties);
            grpRangeSelection.Location = new Point(14, 317);
            grpRangeSelection.Name = "grpRangeSelection";
            grpRangeSelection.Size = new Size(696, 278);
            grpRangeSelection.TabIndex = 6;
            grpRangeSelection.Text = "Value Range Selection";
            // 
            // dgvProperties
            // 
            dgvProperties.AllowUserToAddRows = false;
            dgvProperties.AllowUserToDeleteRows = false;
            dgvProperties.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProperties.BorderStyle = BorderStyle.None;
            dgvProperties.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProperties.Dock = DockStyle.Fill;
            dgvProperties.Location = new Point(2, 23);
            dgvProperties.MaximumSize = new Size(700, 300);
            dgvProperties.Name = "dgvProperties";
            dgvProperties.ReadOnly = true;
            dgvProperties.RowHeadersVisible = false;
            dgvProperties.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProperties.Size = new Size(692, 253);
            dgvProperties.TabIndex = 10;
            // 
            // Form2
            // 
            AcceptButton = btnOK;
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Gainsboro;
            ClientSize = new Size(722, 638);
            Controls.Add(lblCategory);
            Controls.Add(grpRangeSelection);
            Controls.Add(lblRockType);
            Controls.Add(grpFilters);
            Controls.Add(cmbCategory);
            Controls.Add(cmbRockType);
            Controls.Add(txtCurrentRockName);
            Controls.Add(lblRockName);
            Controls.Add(btnOK);
            Controls.Add(lblTitle);
            Font = new Font("Tahoma", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form2";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Select Properties Range";
            Load += Form2_Load;
            ((System.ComponentModel.ISupportInitialize)grpFilters).EndInit();
            grpFilters.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)lstRocks).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbCategory.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbRockType.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)grpRangeSelection).EndInit();
            grpRangeSelection.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvProperties).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label txtCurrentRockName;
        private System.Windows.Forms.Label lblRockName;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnOK;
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
