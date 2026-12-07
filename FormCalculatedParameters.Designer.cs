namespace RockOrePropertiesDatabase
{
    partial class FormCalculatedParameters
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView gridCalculatedParameters;
        private DevExpress.XtraEditors.GroupControl grpCalculatedParameters;
        private DevExpress.XtraEditors.LabelControl lblRockOreName;
        private DevExpress.XtraEditors.ButtonEdit txtRockOreName;
        private DevExpress.XtraEditors.LabelControl lblInfoSource;
        private DevExpress.XtraEditors.ButtonEdit txtInfoSource;
        private System.Windows.Forms.Button btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            gridCalculatedParameters = new System.Windows.Forms.DataGridView();
            dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            grpCalculatedParameters = new DevExpress.XtraEditors.GroupControl();
            lblRockOreName = new DevExpress.XtraEditors.LabelControl();
            txtRockOreName = new DevExpress.XtraEditors.ButtonEdit();
            lblInfoSource = new DevExpress.XtraEditors.LabelControl();
            txtInfoSource = new DevExpress.XtraEditors.ButtonEdit();
            btnClose = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)gridCalculatedParameters).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grpCalculatedParameters).BeginInit();
            grpCalculatedParameters.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txtRockOreName.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtInfoSource.Properties).BeginInit();
            SuspendLayout();
            // 
            // gridCalculatedParameters
            // 
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Gainsboro;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Tahoma", 8.25F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.DodgerBlue;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            gridCalculatedParameters.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            gridCalculatedParameters.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3 });
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 8.25F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            gridCalculatedParameters.DefaultCellStyle = dataGridViewCellStyle2;
            gridCalculatedParameters.Location = new System.Drawing.Point(2, 23);
            gridCalculatedParameters.Name = "gridCalculatedParameters";
            gridCalculatedParameters.Size = new System.Drawing.Size(673, 438);
            gridCalculatedParameters.TabIndex = 0;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.DataPropertyName = "Parameter";
            dataGridViewTextBoxColumn1.HeaderText = "PARAMETER";
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.DataPropertyName = "Value";
            dataGridViewTextBoxColumn2.HeaderText = "Values";
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.DataPropertyName = "Units";
            dataGridViewTextBoxColumn3.HeaderText = "Units";
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            // 
            // grpCalculatedParameters
            // 
            grpCalculatedParameters.Appearance.ForeColor = System.Drawing.Color.Black;
            grpCalculatedParameters.Appearance.Options.UseFont = true;
            grpCalculatedParameters.Appearance.Options.UseForeColor = true;
            grpCalculatedParameters.AppearanceCaption.BorderColor = System.Drawing.Color.Gainsboro;
            grpCalculatedParameters.AppearanceCaption.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
            grpCalculatedParameters.AppearanceCaption.ForeColor = System.Drawing.Color.Black;
            grpCalculatedParameters.AppearanceCaption.Options.UseBorderColor = true;
            grpCalculatedParameters.AppearanceCaption.Options.UseFont = true;
            grpCalculatedParameters.AppearanceCaption.Options.UseForeColor = true;
            grpCalculatedParameters.Controls.Add(gridCalculatedParameters);
            grpCalculatedParameters.Location = new System.Drawing.Point(12, 90);
            grpCalculatedParameters.Name = "grpCalculatedParameters";
            grpCalculatedParameters.Size = new System.Drawing.Size(677, 438);
            grpCalculatedParameters.TabIndex = 4;
            grpCalculatedParameters.Text = "Calculated Parameters";
            // 
            // lblRockOreName
            // 
            lblRockOreName.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
            lblRockOreName.Appearance.ForeColor = System.Drawing.Color.Black;
            lblRockOreName.Appearance.Options.UseFont = true;
            lblRockOreName.Appearance.Options.UseForeColor = true;
            lblRockOreName.Location = new System.Drawing.Point(12, 15);
            lblRockOreName.Name = "lblRockOreName";
            lblRockOreName.Size = new System.Drawing.Size(92, 13);
            lblRockOreName.TabIndex = 0;
            lblRockOreName.Text = "Rock/Ore Name:";
            // 
            // txtRockOreName
            // 
            txtRockOreName.Location = new System.Drawing.Point(110, 12);
            txtRockOreName.Name = "txtRockOreName";
            txtRockOreName.Properties.Appearance.BackColor = System.Drawing.Color.White;
            txtRockOreName.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            txtRockOreName.Properties.Appearance.ForeColor = System.Drawing.Color.Black;
            txtRockOreName.Properties.Appearance.Options.UseBackColor = true;
            txtRockOreName.Properties.Appearance.Options.UseFont = true;
            txtRockOreName.Properties.Appearance.Options.UseForeColor = true;
            txtRockOreName.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Search) });
            txtRockOreName.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            txtRockOreName.Size = new System.Drawing.Size(579, 20);
            txtRockOreName.TabIndex = 1;
            txtRockOreName.ButtonClick += txtRockOreName_ButtonClick;
            txtRockOreName.KeyDown += txtRockOreName_KeyDown;
            // 
            // lblInfoSource
            // 
            lblInfoSource.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
            lblInfoSource.Appearance.ForeColor = System.Drawing.Color.Black;
            lblInfoSource.Appearance.Options.UseFont = true;
            lblInfoSource.Appearance.Options.UseForeColor = true;
            lblInfoSource.Location = new System.Drawing.Point(12, 41);
            lblInfoSource.Name = "lblInfoSource";
            lblInfoSource.Size = new System.Drawing.Size(25, 13);
            lblInfoSource.TabIndex = 2;
            lblInfoSource.Text = "URL:";
            // 
            // txtInfoSource
            // 
            txtInfoSource.Location = new System.Drawing.Point(42, 38);
            txtInfoSource.Name = "txtInfoSource";
            txtInfoSource.Properties.Appearance.BackColor = System.Drawing.Color.White;
            txtInfoSource.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            txtInfoSource.Properties.Appearance.ForeColor = System.Drawing.Color.Black;
            txtInfoSource.Properties.Appearance.Options.UseBackColor = true;
            txtInfoSource.Properties.Appearance.Options.UseFont = true;
            txtInfoSource.Properties.Appearance.Options.UseForeColor = true;
            txtInfoSource.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton() });
            txtInfoSource.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            txtInfoSource.Size = new System.Drawing.Size(647, 20);
            txtInfoSource.TabIndex = 3;
            txtInfoSource.ButtonClick += txtInfoSource_ButtonClick;
            // 
            // btnClose
            // 
            btnClose.DialogResult = System.Windows.Forms.DialogResult.OK;
            btnClose.Font = new System.Drawing.Font("Segoe UI", 9F);
            btnClose.ForeColor = System.Drawing.Color.Black;
            btnClose.Location = new System.Drawing.Point(12, 534);
            btnClose.Name = "btnClose";
            btnClose.Size = new System.Drawing.Size(69, 32);
            btnClose.TabIndex = 5;
            btnClose.Text = "Close";
            btnClose.Click += btnClose_Click;
            // 
            // FormCalculatedParameters
            // 
            AcceptButton = btnClose;
            CancelButton = btnClose;
            ClientSize = new System.Drawing.Size(701, 577);
            Controls.Add(lblRockOreName);
            Controls.Add(txtRockOreName);
            Controls.Add(lblInfoSource);
            Controls.Add(txtInfoSource);
            Controls.Add(grpCalculatedParameters);
            Controls.Add(btnClose);
            MinimumSize = new System.Drawing.Size(500, 400);
            Name = "FormCalculatedParameters";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Calculated Parameters";
            ((System.ComponentModel.ISupportInitialize)gridCalculatedParameters).EndInit();
            ((System.ComponentModel.ISupportInitialize)grpCalculatedParameters).EndInit();
            grpCalculatedParameters.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)txtRockOreName.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtInfoSource.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
    }
}
