using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace RockOrePropertiesDatabase
{
    internal sealed class PropertiesLoadedDialog : Form
    {
        public PropertiesLoadedDialog(
            string rockName,
            string range,
            double density,
            double youngsModulus,
            double poissonsRatio,
            double pWaveVelocity,
            double sWaveVelocity,
            double rmr,
            double rqd,
            double jrc,
            double kIntercept,
            double mSlope)
        {
            Text = "Properties Loaded";
            Icon = SystemIcons.Information;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(520, 390);

            var infoIcon = new PictureBox
            {
                Image = SystemIcons.Information.ToBitmap(),
                SizeMode = PictureBoxSizeMode.StretchImage,
                Location = new Point(18, 12),
                Size = new Size(24, 24)
            };

            var titleLabel = new Label
            {
                Text = $"Properties loaded for {rockName}",
                Location = new Point(50, 14),
                Size = new Size(452, 24),
                Font = new Font("Tahoma", 9F, FontStyle.Bold),
                ForeColor = Color.Black
            };

            var grid = new DataGridView
            {
                Location = new Point(18, 50),
                Size = new Size(484, 300),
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

            AddRow(grid, "Range", range);
            AddRow(grid, "Bulk Density", $"{density:F2} kg/m³");
            AddRow(grid, "Young's Modulus", $"{youngsModulus:F2} GPa");
            AddRow(grid, "Poisson's Ratio", $"{poissonsRatio:F4}");
            AddRow(grid, "P-Wave Velocity", $"{pWaveVelocity:F2} m/s");
            AddRow(grid, "S-Wave Velocity", $"{sWaveVelocity:F2} m/s");
            AddRow(grid, "RMR", $"{rmr:F0}");
            AddRow(grid, "RQD", $"{rqd:F0}");
            AddRow(grid, "JRC", $"{jrc:F0}");
            AddRow(grid, "K Intercept", $"{kIntercept:F1}");
            AddRow(grid, "m Slope", $"{mSlope:F2}");
            grid.ClearSelection();

            var okButton = new Button
            {
                Text = "OK",
                Location = new Point(412, 358),
                Size = new Size(90, 25),
                DialogResult = DialogResult.OK
            };

            AcceptButton = okButton;
            CancelButton = okButton;
            Controls.Add(infoIcon);
            Controls.Add(titleLabel);
            Controls.Add(grid);
            Controls.Add(okButton);
        }

        private static void AddRow(DataGridView grid, string parameter, string value)
        {
            int rowIndex = grid.Rows.Add(parameter, value);
            grid.Rows[rowIndex].Height = 24;
            grid.Rows[rowIndex].Cells[0].Style.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);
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
