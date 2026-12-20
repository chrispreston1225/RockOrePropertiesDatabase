namespace RockOrePropertiesDatabase
{
    partial class FormCalculatedParameters
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView gridCalculatedParameters;
        private DevExpress.XtraEditors.GroupControl grpCalculatedParameters;
        private DevExpress.XtraEditors.LabelControl lblRockOreName;
        private DevExpress.XtraEditors.ButtonEdit txtRockOreName;
        private DevExpress.XtraEditors.LabelControl lblRegion;
        private DevExpress.XtraEditors.TextEdit txtRegion;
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
            lblRegion = new DevExpress.XtraEditors.LabelControl();
            txtRegion = new DevExpress.XtraEditors.TextEdit();
            btnClose = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)gridCalculatedParameters).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grpCalculatedParameters).BeginInit();
            grpCalculatedParameters.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txtRockOreName.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtRegion.Properties).BeginInit();
            SuspendLayout();
            // 
            // gridCalculatedParameters
            // 
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Gainsboro;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Tahoma", 8.25F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.Gainsboro;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            gridCalculatedParameters.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            gridCalculatedParameters.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3 });
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 8.25F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.White;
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
            // lblRegion
            // 
            lblRegion.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
            lblRegion.Appearance.ForeColor = System.Drawing.Color.Black;
            lblRegion.Appearance.Options.UseFont = true;
            lblRegion.Appearance.Options.UseForeColor = true;
            lblRegion.Location = new System.Drawing.Point(12, 41);
            lblRegion.Name = "lblRegion";
            lblRegion.Size = new System.Drawing.Size(42, 13);
            lblRegion.TabIndex = 2;
            lblRegion.Text = "Region:";
            // 
            // txtRegion
            // 
            txtRegion.Location = new System.Drawing.Point(64, 38);
            txtRegion.Name = "txtRegion";
            txtRegion.Properties.Appearance.BackColor = System.Drawing.Color.White;
            txtRegion.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            txtRegion.Properties.Appearance.ForeColor = System.Drawing.Color.Black;
            txtRegion.Properties.Appearance.Options.UseBackColor = true;
            txtRegion.Properties.Appearance.Options.UseFont = true;
            txtRegion.Properties.Appearance.Options.UseForeColor = true;
            txtRegion.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            txtRegion.Size = new System.Drawing.Size(625, 20);
            txtRegion.TabIndex = 3;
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
            Controls.Add(lblRegion);
            Controls.Add(txtRegion);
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
            ((System.ComponentModel.ISupportInitialize)txtRegion.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
    }
}
