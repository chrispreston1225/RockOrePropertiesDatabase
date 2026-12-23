using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace RockOrePropertiesDatabase
{
    public partial class FormExplosiveSelection : Form
    {
        private readonly string explosiveName;
        private readonly List<ExplosivePropertyData> allExplosives;
        private List<ExplosivePropertyData> filteredExplosives;

        public ExplosivePropertyData SelectedExplosive { get; private set; }
        public string SelectedRange { get; private set; }

        public FormExplosiveSelection(string explosiveName, IEnumerable<ExplosivePropertyData> explosives)
        {
            InitializeComponent();
            ButtonSelectionHighlighter.Apply(this);
            this.explosiveName = explosiveName;
            allExplosives = (explosives ?? Enumerable.Empty<ExplosivePropertyData>())
                .Where(e => e != null && !string.IsNullOrWhiteSpace(e.TradeName))
                .GroupBy(e => e.TradeName.Trim(), StringComparer.OrdinalIgnoreCase)
                .Select(g => g
                    .OrderByDescending(CalculateDataScore)
                    .ThenBy(e => e.Source)
                    .First())
                .OrderBy(e => e.TradeName, StringComparer.OrdinalIgnoreCase)
                .ToList();

            filteredExplosives = new List<ExplosivePropertyData>(allExplosives);
        }

        private static int CalculateDataScore(ExplosivePropertyData explosive)
        {
            int score = 0;
            if (explosive.DensityOfExplosive.HasValue && explosive.DensityOfExplosive.Value > 0) score++;
            if (explosive.DetonationVelocity.HasValue && explosive.DetonationVelocity.Value > 0) score++;
            if (explosive.WeightStrength.HasValue && explosive.WeightStrength.Value > 0) score++;
            return score;
        }

        private static string GetCompleteness(ExplosivePropertyData explosive)
        {
            int score = CalculateDataScore(explosive);
            if (score >= 3) return "COMPLETE";
            if (score > 0) return "PARTIAL";
            return "NAME ONLY";
        }

        private void FormExplosiveSelection_Load(object sender, EventArgs e)
        {
            lstExplosives.DrawMode = DrawMode.OwnerDrawFixed;
            lstExplosives.ItemHeight = 20;
            lstExplosives.DrawItem += LstExplosives_DrawItem;

            lblExplosiveName.Text = string.IsNullOrWhiteSpace(explosiveName)
                ? "Explosive Name: (Not specified)"
                : $"Explosive Name: {explosiveName}";

            lblCompleteness.Text = "Product Form:";

            InitializePropertiesGrid();
            LoadFilters();
            LoadExplosives();
            TrySelectCurrentExplosive();
        }

        private void InitializePropertiesGrid()
        {
            dgvProperties.Columns.Clear();
            dgvProperties.AutoGenerateColumns = false;

            dgvProperties.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Property",
                HeaderText = "Property",
                Width = 200,
                ReadOnly = true
            });

            dgvProperties.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Minimum",
                HeaderText = "Minimum",
                Width = 120,
                ReadOnly = true
            });

            dgvProperties.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Typical",
                HeaderText = "Typical",
                Width = 120,
                ReadOnly = true
            });

            dgvProperties.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Maximum",
                HeaderText = "Maximum",
                Width = 120,
                ReadOnly = true
            });

            dgvProperties.ColumnHeadersDefaultCellStyle.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);
            dgvProperties.ColumnHeadersDefaultCellStyle.BackColor = Color.Gainsboro;
            dgvProperties.DefaultCellStyle.Font = new Font("Tahoma", 8.25F);
            dgvProperties.DefaultCellStyle.SelectionBackColor = Color.White;
            dgvProperties.DefaultCellStyle.SelectionForeColor = Color.Black;
        }

        private void LoadFilters()
        {
            cmbSource.Properties.Items.Clear();
            cmbSource.Properties.Items.Add("ALL");
            foreach (string source in allExplosives
                .Select(e => (e.Source ?? "UNKNOWN SOURCE").Trim().ToUpperInvariant())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(s => s, StringComparer.OrdinalIgnoreCase))
            {
                cmbSource.Properties.Items.Add(source);
            }
            cmbSource.SelectedIndex = 0;

            cmbCompleteness.Properties.Items.Clear();
            cmbCompleteness.Properties.Items.Add("ALL");
            cmbCompleteness.Properties.Items.Add("BULK");
            cmbCompleteness.Properties.Items.Add("PACKAGED");
            cmbCompleteness.Properties.Items.Add("UNKNOWN");
            cmbCompleteness.SelectedIndex = 0;
        }

        private void LoadExplosives()
        {
            string selectedSource = cmbSource.SelectedItem?.ToString() ?? "ALL";
            string selectedProductForm = cmbCompleteness.SelectedItem?.ToString() ?? "ALL";

            IEnumerable<ExplosivePropertyData> query = allExplosives;

            if (!string.Equals(selectedSource, "ALL", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(e => string.Equals(
                    (e.Source ?? "UNKNOWN SOURCE").Trim(),
                    selectedSource,
                    StringComparison.OrdinalIgnoreCase));
            }

            if (!string.Equals(selectedProductForm, "ALL", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(e => string.Equals(
                    (e.ProductForm ?? "UNKNOWN").Trim(),
                    selectedProductForm,
                    StringComparison.OrdinalIgnoreCase));
            }

            filteredExplosives = query
                .OrderBy(e => e.ProductForm)
                .ThenBy(e => e.TradeName, StringComparer.OrdinalIgnoreCase)
                .ToList();

            lstExplosives.Items.Clear();
            for (int i = 0; i < filteredExplosives.Count; i++)
            {
                var explosive = filteredExplosives[i];
                string source = (explosive.Source ?? "UNKNOWN SOURCE").Trim().ToUpperInvariant();
                string form = (explosive.ProductForm ?? "UNKNOWN").Trim().ToUpperInvariant();
                string display = $"{i + 1}.  {explosive.TradeName} ({form} - {source})";
                lstExplosives.Items.Add(display);
            }
        }

        private void TrySelectCurrentExplosive()
        {
            if (string.IsNullOrWhiteSpace(explosiveName))
                return;

            string name = explosiveName.Trim();
            for (int i = 0; i < filteredExplosives.Count; i++)
            {
                if (string.Equals(filteredExplosives[i].TradeName?.Trim(), name, StringComparison.OrdinalIgnoreCase))
                {
                    lstExplosives.SelectedIndex = i;
                    break;
                }
            }
        }

        private void cmbSource_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadExplosives();
        }

        private void cmbCompleteness_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadExplosives();
        }

        private void lstExplosives_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstExplosives.SelectedIndex >= 0 && lstExplosives.SelectedIndex < filteredExplosives.Count)
            {
                SelectedExplosive = filteredExplosives[lstExplosives.SelectedIndex];
                PopulatePropertiesGrid(SelectedExplosive);
            }
        }

        private void PopulatePropertiesGrid(ExplosivePropertyData explosive)
        {
            dgvProperties.Rows.Clear();

            AddValueRow("Density of Explosive (g/cm³)", explosive.DensityOfExplosive, 3);
            AddValueRow("Detonation Velocity (m/s)", explosive.DetonationVelocity, 0);
            AddValueRow("Weight Strength (ANFO = 100)", explosive.WeightStrength, 2);

            foreach (DataGridViewRow row in dgvProperties.Rows)
            {
                row.Cells["Typical"].Style.BackColor = Color.LightYellow;
                row.Cells["Typical"].Style.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);
            }
        }

        private void AddValueRow(string propertyName, double? value, int decimals)
        {
            string formatted = FormatValue(value, decimals);
            dgvProperties.Rows.Add(propertyName, formatted, formatted, formatted);
        }

        private string FormatValue(double? value, int decimals = 2)
        {
            if (value.HasValue && value.Value > 0)
                return value.Value.ToString($"F{decimals}");

            return "N/A";
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (SelectedExplosive == null)
            {
                MessageBox.Show(
                    "Please select an explosive from the list.",
                    "No Selection",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                DialogResult = DialogResult.None;
                return;
            }

            if (rbMin.Checked)
                SelectedRange = "MIN";
            else if (rbMax.Checked)
                SelectedRange = "MAX";
            else
                SelectedRange = "TYPICAL";

            DialogResult = DialogResult.OK;
        }

        private void LstExplosives_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0)
                return;

            e.Graphics.FillRectangle(Brushes.White, e.Bounds);

            string text = lstExplosives.Items[e.Index].ToString();
            Brush brush = SystemBrushes.ControlText;

            e.Graphics.DrawString(text, e.Font, brush, e.Bounds.Left + 2, e.Bounds.Top + 2);
        }
    }
}
