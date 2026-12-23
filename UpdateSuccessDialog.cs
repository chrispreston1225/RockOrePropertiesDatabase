using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace RockOrePropertiesDatabase
{
    internal sealed class UpdateSuccessDialog : Form
    {
        public UpdateSuccessDialog(bool saveAsNewRecord, int recordId, string rockName, int changedFieldCount, DateTime modifiedDate)
        {
            Text = saveAsNewRecord ? "New Record Saved Successfully" : "Update Successful";
            Icon = SystemIcons.Information;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(480, 300);

            var infoIcon = new PictureBox
            {
                Image = SystemIcons.Information.ToBitmap(),
                SizeMode = PictureBoxSizeMode.StretchImage,
                Location = new Point(18, 12),
                Size = new Size(24, 24)
            };

            var titleLabel = new Label
            {
                Text = saveAsNewRecord ? "New record saved successfully!" : "Record updated successfully!",
                Location = new Point(50, 14),
                Size = new Size(412, 24),
                Font = new Font("Tahoma", 9F, FontStyle.Bold),
                ForeColor = Color.Black
            };

            var grid = new DataGridView
            {
                Location = new Point(18, 50),
                Size = new Size(444, 190),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                RowHeadersVisible = false,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.None,
                EnableHeadersVisualStyles = false
            };

            grid.Columns.Add("Parameter", "Parameter");
            grid.Columns.Add("Value", "Value");
            grid.Columns[0].FillWeight = 42;
            grid.Columns[1].FillWeight = 58;
            grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                Font = new Font("Tahoma", 8.25F, FontStyle.Bold),
                ForeColor = Color.Black,
                BackColor = Color.Gainsboro,
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                WrapMode = DataGridViewTriState.False
            };
            grid.DefaultCellStyle.SelectionBackColor = Color.White;
            grid.DefaultCellStyle.SelectionForeColor = Color.Black;
            grid.DefaultCellStyle.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
            grid.CellPainting += DrawDottedGridCell;

            AddRow(grid, "Record ID", recordId.ToString());
            AddRow(grid, "Rock/Ore", rockName ?? string.Empty);
            AddRow(grid, saveAsNewRecord ? "Fields Saved" : "Fields Updated", changedFieldCount.ToString(), boldValue: true);
            AddRow(grid, "Last Modified", modifiedDate.ToString("yyyy-MM-dd HH:mm:ss"));
            grid.ClearSelection();

            var okButton = new Button
            {
                Text = "OK",
                Location = new Point(372, 256),
                Size = new Size(90, 25),
                DialogResult = DialogResult.OK
            };

            Controls.Add(infoIcon);
            Controls.Add(titleLabel);
            Controls.Add(grid);
            Controls.Add(okButton);

            AcceptButton = okButton;
            CancelButton = okButton;
            ButtonSelectionHighlighter.Apply(this);
        }

        private static void AddRow(DataGridView grid, string parameter, string value, bool boldValue = false)
        {
            int rowIndex = grid.Rows.Add(parameter, value);
            grid.Rows[rowIndex].Height = 24;
            grid.Rows[rowIndex].Cells[0].Style.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);
            if (boldValue)
            {
                grid.Rows[rowIndex].Cells[1].Style.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);
            }
        }

        private static void DrawDottedGridCell(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < -1 || e.ColumnIndex < -1)
                return;

            e.Paint(e.CellBounds, e.PaintParts & ~DataGridViewPaintParts.Border);

            using (var gridPen = new Pen(Color.LightGray) { DashStyle = DashStyle.Dot })
            {
                int right = e.CellBounds.Right - 1;
                int bottom = e.CellBounds.Bottom - 1;

                if (e.ColumnIndex == 0)
                    e.Graphics.DrawLine(gridPen, e.CellBounds.Left, e.CellBounds.Top, e.CellBounds.Left, bottom);
                if (e.RowIndex == -1)
                    e.Graphics.DrawLine(gridPen, e.CellBounds.Left, e.CellBounds.Top, right, e.CellBounds.Top);

                e.Graphics.DrawLine(gridPen, right, e.CellBounds.Top, right, bottom);
                e.Graphics.DrawLine(gridPen, e.CellBounds.Left, bottom, right, bottom);
            }

            e.Handled = true;
        }
    }
}
