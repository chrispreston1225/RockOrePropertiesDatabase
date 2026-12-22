using System.Drawing;
using System.Windows.Forms;

namespace RockOrePropertiesDatabase
{
    internal sealed partial class ExplosiveSyncDialog
    {
        private System.ComponentModel.IContainer components;
        private PictureBox infoIcon;
        private Label titleLabel;
        private DataGridView grid;
        private DataGridViewTextBoxColumn parameterColumn;
        private DataGridViewTextBoxColumn valueColumn;
        private Label noteLabel;
        private Button okButton;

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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ExplosiveSyncDialog));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            infoIcon = new PictureBox();
            titleLabel = new Label();
            grid = new DataGridView();
            parameterColumn = new DataGridViewTextBoxColumn();
            valueColumn = new DataGridViewTextBoxColumn();
            noteLabel = new Label();
            okButton = new Button();
            ((System.ComponentModel.ISupportInitialize)infoIcon).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
            SuspendLayout();
            // 
            // infoIcon
            // 
            infoIcon.Image = (Image)resources.GetObject("infoIcon.Image");
            infoIcon.Location = new Point(12, 12);
            infoIcon.Name = "infoIcon";
            infoIcon.Size = new Size(32, 32);
            infoIcon.SizeMode = PictureBoxSizeMode.AutoSize;
            infoIcon.TabIndex = 0;
            infoIcon.TabStop = false;
            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            titleLabel.ForeColor = Color.Black;
            titleLabel.Location = new Point(50, 21);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(254, 14);
            titleLabel.TabIndex = 1;
            titleLabel.Text = "Global explosives catalog sync complete.";
            // 
            // grid
            // 
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.None;
            grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grid.Columns.AddRange(new DataGridViewColumn[] { parameterColumn, valueColumn });
            grid.EnableHeadersVisualStyles = false;
            grid.Location = new Point(18, 55);
            grid.MultiSelect = false;
            grid.Name = "grid";
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.Size = new Size(424, 155);
            grid.TabIndex = 2;
            grid.CellPainting += DrawDottedGridCell;
            // 
            // parameterColumn
            // 
            parameterColumn.FillWeight = 68F;
            parameterColumn.HeaderText = "Sync Result";
            parameterColumn.Name = "parameterColumn";
            parameterColumn.ReadOnly = true;
            // 
            // valueColumn
            // 
            valueColumn.FillWeight = 32F;
            valueColumn.HeaderText = "Value";
            valueColumn.Name = "valueColumn";
            valueColumn.ReadOnly = true;
            // 
            // noteLabel
            // 
            noteLabel.AutoSize = true;
            noteLabel.Font = new Font("Tahoma", 8.25F);
            noteLabel.Location = new Point(18, 223);
            noteLabel.Name = "noteLabel";
            noteLabel.Size = new Size(288, 13);
            noteLabel.TabIndex = 3;
            noteLabel.Text = "Catalog is separated into BULK and PACKAGED explosives.";
            // 
            // okButton
            // 
            okButton.DialogResult = DialogResult.OK;
            okButton.Location = new Point(18, 248);
            okButton.Name = "okButton";
            okButton.Size = new Size(90, 29);
            okButton.TabIndex = 4;
            okButton.Text = "OK";
            okButton.UseVisualStyleBackColor = true;
            // 
            // ExplosiveSyncDialog
            // 
            AcceptButton = okButton;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(460, 286);
            Controls.Add(okButton);
            Controls.Add(noteLabel);
            Controls.Add(grid);
            Controls.Add(titleLabel);
            Controls.Add(infoIcon);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ExplosiveSyncDialog";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Explosives Catalog Sync";
            ((System.ComponentModel.ISupportInitialize)infoIcon).EndInit();
            ((System.ComponentModel.ISupportInitialize)grid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
