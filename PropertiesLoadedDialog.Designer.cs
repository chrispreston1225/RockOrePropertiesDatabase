using System.Drawing;
using System.Windows.Forms;

namespace RockOrePropertiesDatabase
{
    internal sealed partial class PropertiesLoadedDialog
    {
        private System.ComponentModel.IContainer components;
        private PictureBox infoIcon;
        private Label titleLabel;
        private DataGridView grid;
        private DataGridViewTextBoxColumn parameterColumn;
        private DataGridViewTextBoxColumn valueColumn;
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
            infoIcon = new PictureBox();
            titleLabel = new Label();
            grid = new DataGridView();
            parameterColumn = new DataGridViewTextBoxColumn();
            valueColumn = new DataGridViewTextBoxColumn();
            okButton = new Button();
            ((System.ComponentModel.ISupportInitialize)infoIcon).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
            SuspendLayout();
            // 
            // infoIcon
            // 
            infoIcon.Image = SystemIcons.Information.ToBitmap();
            infoIcon.Location = new Point(18, 12);
            infoIcon.Name = "infoIcon";
            infoIcon.Size = new Size(24, 24);
            infoIcon.SizeMode = PictureBoxSizeMode.StretchImage;
            infoIcon.TabIndex = 0;
            infoIcon.TabStop = false;
            infoIcon.Visible = true;
            // 
            // titleLabel
            // 
            titleLabel.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            titleLabel.ForeColor = Color.Black;
            titleLabel.Location = new Point(50, 14);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(452, 24);
            titleLabel.TabIndex = 1;
            titleLabel.Text = "Properties loaded";
            titleLabel.Visible = true;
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
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grid.Columns.AddRange(new DataGridViewColumn[] { parameterColumn, valueColumn });
            grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                BackColor = Color.Gainsboro,
                Font = new Font("Tahoma", 8.25F, FontStyle.Bold),
                ForeColor = Color.Black,
                SelectionBackColor = SystemColors.Highlight,
                SelectionForeColor = SystemColors.HighlightText,
                WrapMode = DataGridViewTriState.False
            };
            grid.DefaultCellStyle = new DataGridViewCellStyle
            {
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                BackColor = SystemColors.Window,
                Font = new Font("Tahoma", 8.25F, FontStyle.Regular),
                ForeColor = SystemColors.ControlText,
                SelectionBackColor = Color.White,
                SelectionForeColor = Color.Black,
                WrapMode = DataGridViewTriState.False
            };
            grid.EnableHeadersVisualStyles = false;
            grid.Location = new Point(18, 50);
            grid.MultiSelect = false;
            grid.Name = "grid";
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.Size = new Size(484, 300);
            grid.TabIndex = 2;
            grid.Visible = true;
            grid.CellPainting += DrawDottedGridCell;
            // 
            // parameterColumn
            // 
            parameterColumn.FillWeight = 42F;
            parameterColumn.HeaderText = "Parameter";
            parameterColumn.Name = "parameterColumn";
            parameterColumn.ReadOnly = true;
            // 
            // valueColumn
            // 
            valueColumn.FillWeight = 58F;
            valueColumn.HeaderText = "Value";
            valueColumn.Name = "valueColumn";
            valueColumn.ReadOnly = true;
            // 
            // okButton
            // 
            okButton.DialogResult = DialogResult.OK;
            okButton.Location = new Point(412, 358);
            okButton.Name = "okButton";
            okButton.Size = new Size(90, 25);
            okButton.TabIndex = 3;
            okButton.Text = "OK";
            okButton.UseVisualStyleBackColor = true;
            okButton.Visible = true;
            // 
            // PropertiesLoadedDialog
            // 
            AcceptButton = okButton;
            AutoScaleDimensions = new SizeF(7F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = okButton;
            ClientSize = new Size(520, 390);
            Controls.Add(okButton);
            Controls.Add(grid);
            Controls.Add(titleLabel);
            Controls.Add(infoIcon);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = SystemIcons.Information;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "PropertiesLoadedDialog";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Properties Loaded";
            ((System.ComponentModel.ISupportInitialize)infoIcon).EndInit();
            ((System.ComponentModel.ISupportInitialize)grid).EndInit();
            ResumeLayout(false);
        }
    }
}
