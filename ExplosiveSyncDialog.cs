using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace RockOrePropertiesDatabase
{
    internal sealed partial class ExplosiveSyncDialog : Form
    {
        public ExplosiveSyncDialog()
        {
            InitializeComponent();
            ButtonSelectionHighlighter.Apply(this);
            EnsureControlsVisible(this);
        }

        public ExplosiveSyncDialog(ExplosiveCatalogSyncSummary summary)
            : this()
        {
            AddRow(grid, "Products scanned", summary.TotalProductsRead);
            AddRow(grid, "Imported/updated", summary.ImportedOrUpdatedCount);
            AddRow(grid, "Excluded military products", summary.ExcludedMilitaryCount);
            AddRow(grid, "Excluded primers/detonators/relays/cords", summary.ExcludedInitiatingCount);
            grid.ClearSelection();
        }

        private static void EnsureControlsVisible(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                control.Visible = true;

                if (control.HasChildren)
                {
                    EnsureControlsVisible(control);
                }
            }
        }

        private static void AddRow(DataGridView grid, string parameter, int value)
        {
            int rowIndex = grid.Rows.Add(parameter, value.ToString());
            grid.Rows[rowIndex].Height = 25;
            grid.Rows[rowIndex].Cells[0].Style.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);
            grid.Rows[rowIndex].Cells[1].Style.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        private void DrawDottedGridCell(object sender, DataGridViewCellPaintingEventArgs e)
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
