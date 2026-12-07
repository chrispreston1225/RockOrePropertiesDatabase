using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace RockOrePropertiesDatabase
{
    internal sealed class ExplosiveSyncDialog : Form
    {
        public ExplosiveSyncDialog(ExplosiveCatalogSyncSummary summary)
        {
            Text = "Explosives Catalog Sync";
            Icon = SystemIcons.Information;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(460, 260);

            var infoIcon = new PictureBox
            {
                Image = SystemIcons.Information.ToBitmap(),
                SizeMode = PictureBoxSizeMode.StretchImage,
                Location = new Point(18, 12),
                Size = new Size(22, 22)
            };

            var title = new Label
            {
                Text = "Global explosives catalog sync complete.",
                Location = new Point(48, 14),
                Size = new Size(394, 24),
                Font = new Font("Tahoma", 9F, FontStyle.Bold),
                ForeColor = Color.Black
            };

            var grid = new DataGridView
            {
                Location = new Point(18, 48),
                Size = new Size(424, 134),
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

            grid.Columns.Add("Parameter", "Sync Result");
            grid.Columns.Add("Value", "Value");
            grid.Columns[0].FillWeight = 68;
            grid.Columns[1].FillWeight = 32;
            grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                Font = new Font("Tahoma", 8.25F, FontStyle.Bold),
                ForeColor = Color.Black,
                BackColor = Color.Gainsboro,
                Alignment = DataGridViewContentAlignment.MiddleLeft
            };
            grid.DefaultCellStyle.SelectionBackColor = Color.White;
            grid.DefaultCellStyle.SelectionForeColor = Color.Black;
            grid.CellPainting += DrawDottedGridCell;

            AddRow(grid, "Products scanned", summary.TotalProductsRead);
            AddRow(grid, "Imported/updated", summary.ImportedOrUpdatedCount);
            AddRow(grid, "Excluded military products", summary.ExcludedMilitaryCount);
            AddRow(grid, "Excluded primers/detonators/relays/cords", summary.ExcludedInitiatingCount);
            grid.ClearSelection();

            var note = new Label
            {
                Text = "Catalog is separated into BULK and PACKAGED explosives.",
                Location = new Point(18, 194),
                Size = new Size(424, 18),
                Font = new Font("Tahoma", 8.25F, FontStyle.Regular)
            };

            var okButton = new Button
            {
                Text = "OK",
                Location = new Point(184, 222),
                Size = new Size(90, 25),
                DialogResult = DialogResult.OK
            };

            AcceptButton = okButton;
            Controls.Add(infoIcon);
            Controls.Add(title);
            Controls.Add(grid);
            Controls.Add(note);
            Controls.Add(okButton);
        }

        private static void AddRow(DataGridView grid, string parameter, int value)
        {
            int rowIndex = grid.Rows.Add(parameter, value.ToString());
            grid.Rows[rowIndex].Height = 25;
            grid.Rows[rowIndex].Cells[0].Style.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);
            grid.Rows[rowIndex].Cells[1].Style.Alignment = DataGridViewContentAlignment.MiddleRight;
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
