using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace RockOrePropertiesDatabase
{
    public partial class FormCalculatedParameters : Form
    {
        private readonly BindingList<CalculatedParameterGridRow> gridRows;
        private readonly List<CalculatedParameterGridRow> allGridRows;

        public FormCalculatedParameters(
            IEnumerable<ResultRow> rows,
            string infoSource = null,
            RockPropertyData selectedRock = null,
            RockPropertyInputValues inputValues = null,
            string rockOreName = null)
        {
            InitializeComponent();

            txtRockOreName.Text = string.IsNullOrWhiteSpace(rockOreName)
                ? string.Empty
                : rockOreName.Trim().ToUpperInvariant();

            txtInfoSource.Text = string.IsNullOrWhiteSpace(infoSource)
                ? string.Empty
                : infoSource.Trim().ToUpperInvariant();

            gridRows = BuildGridRows(rows, selectedRock, inputValues);
            allGridRows = gridRows.ToList();
            InitializeGrid();
        }

        private BindingList<CalculatedParameterGridRow> BuildGridRows(
            IEnumerable<ResultRow> rows,
            RockPropertyData selectedRock,
            RockPropertyInputValues inputValues)
        {
            var items = new BindingList<CalculatedParameterGridRow>();

            if (rows != null)
            {
                foreach (ResultRow row in rows)
                {
                    if (row == null)
                        continue;

                    items.Add(new CalculatedParameterGridRow
                    {
                        Parameter = row.Parameters,
                        Value = row.Values,
                        Units = row.Units,
                        IsHeader = row.IsBold
                    });
                }
            }

            if (selectedRock != null || inputValues != null)
            {
                items.Add(new CalculatedParameterGridRow { Parameter = "ROCK PROPERTIES", IsHeader = true });
                AddRockPropertyRow(items, "P-Wave Velocity", inputValues?.PWaveVelocity, FormatTypical(selectedRock?.PWaveVelocity, "F2"), "m/s");
                AddRockPropertyRow(items, "S-Wave Velocity", inputValues?.SWaveVelocity, FormatTypical(selectedRock?.SWaveVelocity, "F2"), "m/s");
                AddRockPropertyRow(items, "Poisson's Ratio", inputValues?.PoissonsRatio, GetPoissonsRatioOutputValue(selectedRock), string.Empty);
                AddRockPropertyRow(items, "Density", inputValues?.Density, FormatTypical(selectedRock?.Density, "F2"), "kg/m³");
                AddRockPropertyRow(items, "Static Tensile", inputValues?.StaticTensile, FormatTypical(selectedRock?.StaticTensile, "F2"), "MPa");
                AddRockPropertyRow(items, "Static Compressive", inputValues?.StaticCompressive, FormatTypical(selectedRock?.StaticCompressive, "F2"), "MPa");
                AddRockPropertyRow(items, "Dynamic Tensile", inputValues?.DynamicTensile, FormatTypical(selectedRock?.DynamicTensile, "F2"), "MPa");
                AddRockPropertyRow(items, "Dynamic Compressive", inputValues?.DynamicCompressive, FormatTypical(selectedRock?.DynamicCompressive, "F2"), "MPa");
                AddRockPropertyRow(items, "RMR", inputValues?.RMR, FormatTypical(selectedRock?.RMR, "F0"), string.Empty);
                AddRockPropertyRow(items, "RQD", inputValues?.RQD, FormatTypical(selectedRock?.RQD, "F0"), "%");
                AddRockPropertyRow(items, "JRC", inputValues?.JRC, FormatTypical(selectedRock?.JRC, "F0"), string.Empty);
                AddRockPropertyRow(items, "K Intercept", inputValues?.KIntercept, FormatTypical(selectedRock?.KIntercept, "F1"), string.Empty);
                AddRockPropertyRow(items, "m Slope", inputValues?.MSlope, FormatTypical(selectedRock?.MSlope, "F2"), string.Empty);
            }

            return items;
        }

        private static void AddRockPropertyRow(
            BindingList<CalculatedParameterGridRow> rows,
            string parameter,
            string inputValue,
            string outputValue,
            string units)
        {
            rows.Add(new CalculatedParameterGridRow
            {
                Parameter = parameter,
                Value = NormalizeValue(outputValue),
                Units = units
            });
        }

        private static string NormalizeValue(string value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? string.Empty
                : value.Trim();
        }

        private static string FormatTypical(Range range, string format)
        {
            return range == null
                ? string.Empty
                : range.Typical.ToString(format);
        }

        private static string GetPoissonsRatioOutputValue(RockPropertyData rock)
        {
            if (rock?.PWaveVelocity == null || rock.SWaveVelocity == null)
                return string.Empty;

            double? poissons = CalculatePoissonsRatio(rock.PWaveVelocity.Typical, rock.SWaveVelocity.Typical);
            return poissons.HasValue
                ? poissons.Value.ToString("F3")
                : string.Empty;
        }

        private static double? CalculatePoissonsRatio(double vp, double vs)
        {
            if (vp <= 0 || vs <= 0 || vp <= vs)
                return null;

            double vp2 = vp * vp;
            double vs2 = vs * vs;
            double denominator = 2d * (vp2 - vs2);
            if (Math.Abs(denominator) < 1e-9)
                return null;

            double ratio = (vp2 - (2d * vs2)) / denominator;
            return ratio >= 0d && ratio <= 0.5d ? ratio : (double?)null;
        }

        private void InitializeGrid()
        {
            gridCalculatedParameters.AutoGenerateColumns = false;
            gridCalculatedParameters.AllowUserToAddRows = false;
            gridCalculatedParameters.AllowUserToDeleteRows = false;
            gridCalculatedParameters.AllowUserToResizeRows = false;
            gridCalculatedParameters.ReadOnly = true;
            gridCalculatedParameters.RowHeadersVisible = false;
            gridCalculatedParameters.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridCalculatedParameters.ColumnHeadersVisible = true;
            gridCalculatedParameters.MultiSelect = false;
            gridCalculatedParameters.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            gridCalculatedParameters.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            gridCalculatedParameters.RowTemplate.Height = 18;
            gridCalculatedParameters.BackgroundColor = Color.White;
            gridCalculatedParameters.GridColor = Color.Gainsboro;
            gridCalculatedParameters.EnableHeadersVisualStyles = false;
            gridCalculatedParameters.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            gridCalculatedParameters.DefaultCellStyle.Padding = Padding.Empty;
            gridCalculatedParameters.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            gridCalculatedParameters.ColumnHeadersHeight = 22;
            gridCalculatedParameters.ColumnHeadersDefaultCellStyle.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);
            gridCalculatedParameters.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            gridCalculatedParameters.DataSource = gridRows;

            SetColumnFillWeight("Parameter", 220);
            SetColumnFillWeight("Value", 170);
            SetColumnFillWeight("Units", 60);

            gridCalculatedParameters.DefaultCellStyle.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
            gridCalculatedParameters.DefaultCellStyle.ForeColor = Color.Black;
            gridCalculatedParameters.CellFormatting += GridCalculatedParameters_CellFormatting;
        }

        private void SetColumnFillWeight(string dataPropertyName, float fillWeight)
        {
            foreach (DataGridViewColumn column in gridCalculatedParameters.Columns)
            {
                if (column.DataPropertyName == dataPropertyName)
                {
                    column.FillWeight = fillWeight;
                    column.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
                    return;
                }
            }
        }

        private void GridCalculatedParameters_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= gridRows.Count)
                return;

            e.CellStyle.ForeColor = Color.Black;
            CalculatedParameterGridRow row = gridRows[e.RowIndex];
            if (row == null)
                return;

            FontStyle fontStyle = row.IsHeader
                ? FontStyle.Bold
                : FontStyle.Regular;

            e.CellStyle.Font = new Font("Tahoma", 8.25F, fontStyle);
            e.CellStyle.ForeColor = Color.Black;
        }

        private void txtRockOreName_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            ApplyGridSearch(txtRockOreName.Text);
        }

        private void txtRockOreName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
                return;

            e.Handled = true;
            e.SuppressKeyPress = true;
            ApplyGridSearch(txtRockOreName.Text);
        }

        private void ApplyGridSearch(string searchText)
        {
            string normalizedSearch = (searchText ?? string.Empty).Trim();

            IEnumerable<CalculatedParameterGridRow> filteredRows = string.IsNullOrWhiteSpace(normalizedSearch)
                ? allGridRows
                : allGridRows.Where(row => MatchesSearch(row, normalizedSearch));

            gridRows.RaiseListChangedEvents = false;
            gridRows.Clear();
            foreach (CalculatedParameterGridRow row in filteredRows)
            {
                gridRows.Add(row);
            }
            gridRows.RaiseListChangedEvents = true;
            gridRows.ResetBindings();
        }

        private static bool MatchesSearch(CalculatedParameterGridRow row, string searchText)
        {
            if (row == null)
                return false;

            return ContainsIgnoreCase(row.Parameter, searchText)
                || ContainsIgnoreCase(row.Value, searchText)
                || ContainsIgnoreCase(row.Units, searchText);
        }

        private static bool ContainsIgnoreCase(string source, string searchText)
        {
            if (string.IsNullOrEmpty(source) || string.IsNullOrEmpty(searchText))
                return false;

            return source.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        public sealed class RockPropertyInputValues
        {
            public string PWaveVelocity { get; set; }
            public string SWaveVelocity { get; set; }
            public string PoissonsRatio { get; set; }
            public string Density { get; set; }
            public string StaticTensile { get; set; }
            public string StaticCompressive { get; set; }
            public string DynamicTensile { get; set; }
            public string DynamicCompressive { get; set; }
            public string RMR { get; set; }
            public string RQD { get; set; }
            public string JRC { get; set; }
            public string KIntercept { get; set; }
            public string MSlope { get; set; }
        }

        private sealed class CalculatedParameterGridRow
        {
            public string Parameter { get; set; }
            public string Value { get; set; }
            public string Units { get; set; }
            public bool IsHeader { get; set; }
        }

        private void txtInfoSource_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            string url = txtInfoSource.Text?.Trim();
            if (!Uri.TryCreate(url, UriKind.Absolute, out Uri uri) ||
                (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
                return;

            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(uri.AbsoluteUri)
            {
                UseShellExecute = true
            });
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
