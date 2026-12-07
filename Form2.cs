using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RockOrePropertiesDatabase
{
    public partial class Form2 : Form
    {
        private string rockName;
        private RockPropertiesDatabase database;
        private List<RockPropertyData> currentRocks;

        public RockPropertyData SelectedRock { get; private set; }
        public string SelectedRange { get; private set; }

        public Form2(string rockName)
        {
            InitializeComponent();
            this.rockName = rockName;
            this.Text = "Select Properties Range";
            database = new RockPropertiesDatabase();
            currentRocks = new List<RockPropertyData>();
        }

        private async void Form2_Load(object sender, EventArgs e)
        {
            // Add spacing between listbox items
            lstRocks.DrawMode = DrawMode.OwnerDrawFixed;
            lstRocks.ItemHeight = 20; // Increase from default ~13 to 20 for more spacing
            lstRocks.DrawItem += LstRocks_DrawItem;

            // Display the rock name in the label
            if (!string.IsNullOrWhiteSpace(rockName))
            {
                lblRockName.Text = $"Current Rock/Ore: {rockName}";
            }
            else
            {
                lblRockName.Text = "Current Rock/Ore: (Not specified)";
            }

            // Initialize DataGridView
            InitializePropertiesGrid();

            // Load filters
            LoadFilters();

            // Load all rocks initially
            LoadRocks();

            // Try to select the current rock if it exists in database
            TrySelectCurrentRock();

            // If this is a new rock/ore type not in the local list, fetch it from OpenAI
            // and add it to lstRocks.
            await TryLoadCurrentRockFromOpenAiAsync().ConfigureAwait(true);
        }

        private void InitializePropertiesGrid()
        {
            dgvProperties.Columns.Clear();
            dgvProperties.AutoGenerateColumns = false;

            // Add columns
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

            // Set column/header style and compact row spacing
            dgvProperties.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
            dgvProperties.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.LightBlue;
            dgvProperties.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvProperties.ColumnHeadersHeight = 22;

            dgvProperties.DefaultCellStyle.Font = new System.Drawing.Font("Tahoma", 8.25F);
            dgvProperties.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgvProperties.DefaultCellStyle.Padding = Padding.Empty;
            dgvProperties.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            dgvProperties.AllowUserToResizeRows = false;
            dgvProperties.RowTemplate.Height = 18;
        }

        private void LoadFilters()
        {
            // Load Rock Types
            cmbRockType.Properties.Items.Clear();
            cmbRockType.Properties.Items.Add("ALL");
            foreach (var type in database.GetRockTypes())
            {
                cmbRockType.Properties.Items.Add(type);
            }
            cmbRockType.SelectedIndex = 0;

            // Load Categories
            cmbCategory.Properties.Items.Clear();
            cmbCategory.Properties.Items.Add("ALL");
            foreach (var category in database.GetCategories())
            {
                cmbCategory.Properties.Items.Add(category);
            }
            cmbCategory.SelectedIndex = 0;
        }

        private void LoadRocks()
        {
            string selectedType = cmbRockType.SelectedItem?.ToString() ?? "ALL";
            string selectedCategory = cmbCategory.SelectedItem?.ToString() ?? "ALL";

            // Apply filters
            currentRocks = database.RockProperties.ToList();

            if (selectedType != "ALL")
            {
                currentRocks = currentRocks.Where(r => r.RockType == selectedType).ToList();
            }

            if (selectedCategory != "ALL")
            {
                currentRocks = currentRocks.Where(r => r.Category == selectedCategory).ToList();
            }

            RefreshRockListItems();
        }

        private void RefreshRockListItems()
        {
            lstRocks.Items.Clear();
            int counter = 1;
            foreach (RockPropertyData rock in currentRocks)
            {
                lstRocks.Items.Add($"{counter}.  {rock.RockName} ({rock.RockType} - {rock.Category})");
                counter++;
            }
        }

        private void TrySelectCurrentRock()
        {
            if (string.IsNullOrWhiteSpace(rockName))
                return;

            // Try to find and select the current rock in the list
            for (int i = 0; i < lstRocks.Items.Count; i++)
            {
                string item = lstRocks.Items[i].ToString();
                // Skip the numbering (e.g., "1.  ") and check the rock name
                int nameStartIndex = item.IndexOf("  ");
                if (nameStartIndex > 0 && nameStartIndex + 2 < item.Length)
                {
                    string itemRockName = item.Substring(nameStartIndex + 2);
                    if (itemRockName.StartsWith(rockName, StringComparison.OrdinalIgnoreCase))
                    {
                        lstRocks.SelectedIndex = i;
                        break;
                    }
                }
            }
        }

        private void cmbRockType_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadRocks();
        }

        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadRocks();
        }

        private void lstRocks_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstRocks.SelectedIndex >= 0 && lstRocks.SelectedIndex < currentRocks.Count)
            {
                SelectedRock = currentRocks[lstRocks.SelectedIndex];
                PopulatePropertiesGrid(SelectedRock);
            }
        }

        private void PopulatePropertiesGrid(RockPropertyData rock)
        {
            dgvProperties.Rows.Clear();

            if (rock == null)
                return;

            AddTextPropertyRow("Rock/Ore Name", rock.RockName);
            AddTextPropertyRow("Alias", rock.Alias);
            AddTextPropertyRow("Rock Type", rock.RockType);
            AddTextPropertyRow("Category", rock.Category);
            AddTextPropertyRow("Information Source", rock.InfoSource);

            AddRangePropertyRow("P-Wave Velocity (m/s)", rock.PWaveVelocity);
            AddRangePropertyRow("S-Wave Velocity (m/s)", rock.SWaveVelocity);

            // Add Poisson's ratio row (calculated from wave velocities if available)
            if (rock.PWaveVelocity != null && rock.SWaveVelocity != null)
            {
                double? poissonsMin = CalculatePoissonsRatio(rock.PWaveVelocity.Min, rock.SWaveVelocity.Max);
                double? poissonsTypical = CalculatePoissonsRatio(rock.PWaveVelocity.Typical, rock.SWaveVelocity.Typical);
                double? poissonsMax = CalculatePoissonsRatio(rock.PWaveVelocity.Max, rock.SWaveVelocity.Min);

                dgvProperties.Rows.Add(
                    "Poisson's Ratio",
                    FormatValue(poissonsMin, 3),
                    FormatValue(poissonsTypical, 3),
                    FormatValue(poissonsMax, 3)
                );
            }
            else
            {
                dgvProperties.Rows.Add(
                    "Poisson's Ratio",
                    "N/A",
                    "N/A",
                    "N/A"
                );
            }

            AddRangePropertyRow("Density (kg/m³)", rock.Density);
            AddRangePropertyRow("Static Tensile Strength (MPa)", rock.StaticTensile);
            AddRangePropertyRow("Static Compressive Strength (MPa)", rock.StaticCompressive);
            AddRangePropertyRow("Dynamic Tensile Strength (MPa)", rock.DynamicTensile);
            AddRangePropertyRow("Dynamic Compressive Strength (MPa)", rock.DynamicCompressive);
            AddRangePropertyRow("RMR", rock.RMR, 0);
            AddRangePropertyRow("RQD (%)", rock.RQD, 0);
            AddRangePropertyRow("JRC", rock.JRC, 0);
            AddRangePropertyRow("K Intercept", rock.KIntercept, 1);
            AddRangePropertyRow("m Slope", rock.MSlope, 2);

            // Highlight the Typical column
            foreach (DataGridViewRow row in dgvProperties.Rows)
            {
                row.Cells["Typical"].Style.BackColor = System.Drawing.Color.LightYellow;
                row.Cells["Typical"].Style.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
            }
        }

        private void AddRangePropertyRow(string propertyName, Range range, int decimals = 2)
        {
            dgvProperties.Rows.Add(
                propertyName,
                FormatValue(range?.Min, decimals),
                FormatValue(range?.Typical, decimals),
                FormatValue(range?.Max, decimals));
        }

        private void AddTextPropertyRow(string propertyName, string value)
        {
            string normalized = string.IsNullOrWhiteSpace(value)
                ? "N/A"
                : value.Trim();

            dgvProperties.Rows.Add(propertyName, "", normalized, "");
        }

        private double? CalculatePoissonsRatio(double vp, double vs)
        {
            if (vp <= 0 || vs <= 0)
                return null;

            // Poisson's ratio formula: ν = (Vp²/Vs² - 2) / (2 * (Vp²/Vs² - 1))
            double vpVsRatio = vp / vs;
            double vpVsRatioSquared = vpVsRatio * vpVsRatio;

            double numerator = vpVsRatioSquared - 2.0;
            double denominator = 2.0 * (vpVsRatioSquared - 1.0);

            if (Math.Abs(denominator) < 0.0001)
                return null;

            double poissonsRatio = numerator / denominator;

            // Clamp to physically realistic range for rocks (typically 0.1 to 0.45)
            if (poissonsRatio < 0.0 || poissonsRatio > 0.5)
                return null;

            return poissonsRatio;
        }

        private string FormatValue(double? value, int decimals = 2)
        {
            if (value.HasValue && value.Value != 0)
            {
                return value.Value.ToString($"F{decimals}");
            }
            return "N/A";
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (SelectedRock == null)
            {
                MessageBox.Show(
                    "Please select a rock/ore type from the list.",
                    "No Selection",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                this.DialogResult = DialogResult.None;
                return;
            }

            // Determine which range was selected
            if (rbMin.Checked)
                SelectedRange = "MIN";
            else if (rbMax.Checked)
                SelectedRange = "MAX";
            else
                SelectedRange = "TYPICAL";

            this.DialogResult = DialogResult.OK;
        }

        private void LstRocks_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            e.DrawBackground();

            // Get the item text
            string text = lstRocks.Items[e.Index].ToString();

            // Use the default foreground color, or selection color if selected
            System.Drawing.Brush brush = ((e.State & DrawItemState.Selected) == DrawItemState.Selected) ?
                System.Drawing.SystemBrushes.HighlightText :
                System.Drawing.SystemBrushes.ControlText;

            // Draw the text with a small vertical offset for centering
            e.Graphics.DrawString(text, e.Font, brush, e.Bounds.Left + 2, e.Bounds.Top + 2);

            e.DrawFocusRectangle();
        }

        private async Task TryLoadCurrentRockFromOpenAiAsync()
        {
            string requestedRockName = (rockName ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(requestedRockName))
                return;

            RockPropertyData existingRock = database.GetByName(requestedRockName);
            if (existingRock != null)
                return;

            try
            {
                Cursor = Cursors.WaitCursor;
                OpenAIRockService service = CreateOpenAIRockService();
                RockPropertyData aiRock = await service.GetRockPropertiesAsync(requestedRockName).ConfigureAwait(true);

                if (aiRock == null)
                    return;

                if (string.IsNullOrWhiteSpace(aiRock.RockName))
                    aiRock.RockName = requestedRockName.ToUpperInvariant();

                if (string.IsNullOrWhiteSpace(aiRock.RockType))
                    aiRock.RockType = "ORE";

                if (string.IsNullOrWhiteSpace(aiRock.Category))
                    aiRock.Category = "MEDIUM";

                database.UpsertRockProperty(aiRock);
                LoadFilters();
                LoadRocks();

                RockPropertyData loadedRock = currentRocks.FirstOrDefault(r =>
                    string.Equals(r?.RockName?.Trim(), aiRock.RockName?.Trim(), StringComparison.OrdinalIgnoreCase));

                if (loadedRock != null)
                {
                    int selectedIndex = currentRocks.IndexOf(loadedRock);
                    if (selectedIndex >= 0)
                        lstRocks.SelectedIndex = selectedIndex;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"=== OpenAI rock lookup failed for '{requestedRockName}': {ex.Message} ===");
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private static OpenAIRockService CreateOpenAIRockService()
        {
            string apiKey = LocalSecretStore.TryGetOpenAiKey();
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                apiKey = LocalSecretStore.PromptAndSaveOpenAiKey();
            }

            if (string.IsNullOrWhiteSpace(apiKey))
                throw new InvalidOperationException("An OpenAI API key was not provided or saved locally.");

            return new OpenAIRockService(apiKey);
        }
    }
}
