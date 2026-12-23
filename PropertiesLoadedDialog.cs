using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace RockOrePropertiesDatabase
{
    internal sealed partial class PropertiesLoadedDialog : Form
    {
        public PropertiesLoadedDialog()
        {
            InitializeComponent();
            ButtonSelectionHighlighter.Apply(this);
            titleLabel.Text = "Properties loaded";
            EnsureControlsVisible(this);
        }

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
            : this()
        {
            PopulateRows(
                rockName,
                range,
                density,
                youngsModulus,
                poissonsRatio,
                pWaveVelocity,
                sWaveVelocity,
                rmr,
                rqd,
                jrc,
                kIntercept,
                mSlope);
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

        private void PopulateRows(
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
            titleLabel.Text = $"Properties loaded for {rockName}";

            grid.Rows.Clear();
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
