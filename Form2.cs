using System;
using System.Collections.Generic;
using System.Drawing;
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
        private Dictionary<string, RockData> rockRecordLookup;

        public RockPropertyData SelectedRock { get; private set; }
        public string SelectedRange { get; private set; }
        public bool IncludeEnergyDissipationCharacteristics { get; private set; }

        public Form2(string rockName)
        {
            InitializeComponent();
            this.rockName = rockName;
            this.Text = "Select Properties Range";
            database = new RockPropertiesDatabase();
            currentRocks = new List<RockPropertyData>();
            rockRecordLookup = new Dictionary<string, RockData>(StringComparer.OrdinalIgnoreCase);
            ApplyWordLightGraySkin();
        }

        private void ApplyWordLightGraySkin()
        {
            Color wordLightGray = Color.Gainsboro;

            BackColor = wordLightGray;
            ForeColor = Color.Black;

            grpFilters.Appearance.BackColor = wordLightGray;
            grpFilters.Appearance.Options.UseBackColor = true;
            grpFilters.AppearanceCaption.BackColor = wordLightGray;
            grpFilters.AppearanceCaption.BorderColor = wordLightGray;
            grpFilters.AppearanceCaption.Options.UseBackColor = true;
            grpFilters.AppearanceCaption.Options.UseBorderColor = true;

            grpRangeSelection.Appearance.BackColor = wordLightGray;
            grpRangeSelection.Appearance.Options.UseBackColor = true;
            grpRangeSelection.AppearanceCaption.BackColor = wordLightGray;
            grpRangeSelection.AppearanceCaption.BorderColor = wordLightGray;
            grpRangeSelection.AppearanceCaption.Options.UseBackColor = true;
            grpRangeSelection.AppearanceCaption.Options.UseBorderColor = true;

            txtCurrentRockName.BackColor = wordLightGray;
            txtCurrentRockName.ForeColor = Color.Black;

            lstRocks.BackgroundColor = Color.White;
            lstRocks.GridColor = wordLightGray;
            lstRocks.ColumnHeadersDefaultCellStyle.BackColor = wordLightGray;
            lstRocks.ColumnHeadersDefaultCellStyle.SelectionBackColor = wordLightGray;

            dgvProperties.BackgroundColor = Color.White;
            dgvProperties.GridColor = wordLightGray;
            dgvProperties.ColumnHeadersDefaultCellStyle.BackColor = wordLightGray;
            dgvProperties.ColumnHeadersDefaultCellStyle.SelectionBackColor = wordLightGray;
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

        private async void Form2_Load(object sender, EventArgs e)
        {
            InitializeRocksGrid();
            EnsureControlsVisible(this);

            // Display the current rock details
            UpdateCurrentRockNameDisplay(rockName);
            lblRockName.Text = "Rock/Ore Name:";
            lblRockName.Visible = true;
            lblRockName.BringToFront();
            txtCurrentRockName.Visible = true;
            txtCurrentRockName.BringToFront();

            // Initialize DataGridView controls
            InitializePropertiesGrid();

            // Load filters
            LoadFilters();

            // Load metadata used for list labels (strength/region/country)
            LoadRockRecordLookup();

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
            dgvProperties.EnableHeadersVisualStyles = false;
            dgvProperties.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
            dgvProperties.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.LightGray;
            dgvProperties.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.Black;
            dgvProperties.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.LightGray;
            dgvProperties.ColumnHeadersDefaultCellStyle.SelectionForeColor = System.Drawing.Color.Black;
            dgvProperties.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvProperties.ColumnHeadersHeight = 22;

            dgvProperties.DefaultCellStyle.Font = new System.Drawing.Font("Tahoma", 8.25F);
            dgvProperties.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgvProperties.DefaultCellStyle.Padding = Padding.Empty;
            dgvProperties.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.White;
            dgvProperties.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Black;
            dgvProperties.Columns[0].DefaultCellStyle.Font = new System.Drawing.Font("Tahoma", 8.25F, FontStyle.Bold);
            dgvProperties.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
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
            lstRocks.Rows.Clear();

            int counter = 1;
            foreach (RockPropertyData rock in currentRocks)
            {
                RockData record = FindRockRecord(rock?.RockName);

                string rockDisplayName = NormalizeDisplayValue(rock?.RockName, "(Unnamed)");
                string typeOrMineral = NormalizeDisplayValue(rock?.RockType, "MINERAL");
                string relativeStrength = NormalizeDisplayValue(record?.RelativeStrength, rock?.Category, "N/A");
                string region = NormalizeDisplayValue(record?.Region, "N/A");
                string country = NormalizeDisplayValue(record?.Country, "N/A");

                int rowIndex = lstRocks.Rows.Add(counter, rockDisplayName, typeOrMineral, relativeStrength, region, country);
                lstRocks.Rows[rowIndex].Tag = rock;
                counter++;
            }
        }

        private void LoadRockRecordLookup()
        {
            rockRecordLookup.Clear();

            try
            {
                DatabaseHelper helper = new DatabaseHelper();
                List<RockData> records = helper.GetAllRockData();

                foreach (RockData record in records)
                {
                    string key = RockNameSanitizer.SanitizeRockOrMineralText(record?.RockName)?.Trim();
                    if (string.IsNullOrWhiteSpace(key) || rockRecordLookup.ContainsKey(key))
                        continue;

                    rockRecordLookup[key] = record;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to load rock metadata for list display: {ex.Message}");
            }
        }

        private RockData FindRockRecord(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return null;

            string lookupName = RockNameSanitizer.SanitizeRockOrMineralText(name)?.Trim();
            if (string.IsNullOrWhiteSpace(lookupName))
                return null;

            rockRecordLookup.TryGetValue(lookupName, out RockData record);
            return record;
        }

        private static string NormalizeDisplayValue(params string[] values)
        {
            foreach (string value in values)
            {
                string sanitizedValue = RockNameSanitizer.SanitizeRockOrMineralText(value);
                if (!string.IsNullOrWhiteSpace(sanitizedValue))
                    return sanitizedValue.Trim().ToUpperInvariant();
            }

            return "N/A";
        }

        private void TrySelectCurrentRock()
        {
            if (string.IsNullOrWhiteSpace(rockName))
                return;

            int index = currentRocks.FindIndex(r =>
                !string.IsNullOrWhiteSpace(r?.RockName)
                && r.RockName.Trim().StartsWith(rockName.Trim(), StringComparison.OrdinalIgnoreCase));

            if (index >= 0 && index < lstRocks.Rows.Count)
            {
                lstRocks.ClearSelection();
                lstRocks.Rows[index].Selected = true;
                lstRocks.CurrentCell = lstRocks.Rows[index].Cells[1];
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
            if (lstRocks.CurrentRow?.Tag is RockPropertyData rock)
            {
                SelectedRock = rock;
                UpdateCurrentRockNameDisplay(rock.RockName);
                PopulatePropertiesGrid(SelectedRock);
            }
        }

        private void UpdateCurrentRockNameDisplay(string selectedRockName)
        {
            txtCurrentRockName.Text = !string.IsNullOrWhiteSpace(selectedRockName)
                ? selectedRockName.Trim().ToUpperInvariant()
                : "(NOT SPECIFIED)";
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
            if (lstRocks.CurrentRow?.Tag is RockPropertyData rock)
            {
                SelectedRock = rock;
            }

            if (SelectedRock == null)
            {
                MessageBox.Show(
                    "Please select a rock/ore type from the list.",
                    "No Selection",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                DialogResult = DialogResult.None;
                return;
            }

            DialogResult includeEnergyResult = MessageBox.Show(
                this,
                "Include Energy Dissipation Characteristics (explosive component) for this selection?",
                "Energy Dissipation Characteristics",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            IncludeEnergyDissipationCharacteristics = includeEnergyResult == DialogResult.Yes;
            SelectedRange = "TYPICAL";
            DialogResult = DialogResult.OK;
            Close();
        }

        private void InitializeRocksGrid()
        {
            lstRocks.Columns.Clear();
            lstRocks.AutoGenerateColumns = false;
            lstRocks.AllowUserToAddRows = false;
            lstRocks.AllowUserToDeleteRows = false;
            lstRocks.AllowUserToResizeRows = false;
            lstRocks.MultiSelect = false;
            lstRocks.ReadOnly = true;
            lstRocks.RowHeadersVisible = false;
            lstRocks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            lstRocks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            lstRocks.EnableHeadersVisualStyles = false;
            lstRocks.BackgroundColor = System.Drawing.Color.White;

            lstRocks.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.LightGray;
            lstRocks.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.Black;
            lstRocks.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.LightGray;
            lstRocks.ColumnHeadersDefaultCellStyle.SelectionForeColor = System.Drawing.Color.Black;
            lstRocks.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
            lstRocks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            lstRocks.ColumnHeadersHeight = 22;

            lstRocks.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            lstRocks.DefaultCellStyle.ForeColor = System.Drawing.Color.Black;
            lstRocks.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(217, 234, 252);
            lstRocks.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Black;
            lstRocks.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            lstRocks.RowTemplate.Height = 20;

            lstRocks.GridColor = System.Drawing.Color.LightGray;
            lstRocks.CellBorderStyle = DataGridViewCellBorderStyle.None;
            lstRocks.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            lstRocks.CellPainting -= DrawDottedGridCell;
            lstRocks.CellPainting += DrawDottedGridCell;

            lstRocks.Columns.Add(new DataGridViewTextBoxColumn { Name = "No", HeaderText = "#", FillWeight = 8f, ReadOnly = true });
            lstRocks.Columns.Add(new DataGridViewTextBoxColumn { Name = "RockName", HeaderText = "Rock/Ore/Mineral", FillWeight = 24f, ReadOnly = true });
            lstRocks.Columns.Add(new DataGridViewTextBoxColumn { Name = "RockType", HeaderText = "Type/Mineral", FillWeight = 18f, ReadOnly = true });
            lstRocks.Columns.Add(new DataGridViewTextBoxColumn { Name = "RelativeStrength", HeaderText = "Relative Strength", FillWeight = 16f, ReadOnly = true });
            lstRocks.Columns.Add(new DataGridViewTextBoxColumn { Name = "Region", HeaderText = "Region", FillWeight = 17f, ReadOnly = true });
            lstRocks.Columns.Add(new DataGridViewTextBoxColumn { Name = "Country", HeaderText = "Country", FillWeight = 17f, ReadOnly = true });

            lstRocks.Columns[1].DefaultCellStyle.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);
            lstRocks.Columns[3].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
        }

        private static void DrawDottedGridCell(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < -1 || e.ColumnIndex < -1)
                return;

            e.Paint(e.CellBounds, e.PaintParts & ~DataGridViewPaintParts.Border);

            using (var gridPen = new System.Drawing.Pen(System.Drawing.Color.LightGray)
            {
                DashStyle = System.Drawing.Drawing2D.DashStyle.Dot
            })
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
                LoadRockRecordLookup();
                LoadRocks();

                RockPropertyData loadedRock = currentRocks.FirstOrDefault(r =>
                    string.Equals(r?.RockName?.Trim(), aiRock.RockName?.Trim(), StringComparison.OrdinalIgnoreCase));

                if (loadedRock != null)
                {
                    int selectedIndex = currentRocks.IndexOf(loadedRock);
                    if (selectedIndex >= 0 && selectedIndex < lstRocks.Rows.Count)
                    {
                        lstRocks.ClearSelection();
                        lstRocks.Rows[selectedIndex].Selected = true;
                        lstRocks.CurrentCell = lstRocks.Rows[selectedIndex].Cells[1];
                    }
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
