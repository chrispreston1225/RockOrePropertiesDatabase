using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Runtime.InteropServices;
using System.Reflection;

namespace RockOrePropertiesDatabase
{
    public partial class Form1 : DevExpress.XtraEditors.XtraForm
    {
        private DatabaseHelper dbHelper;
        private RockData currentRecord;
        private RockData baselineRecord;
        private bool isUpdatingComboBox = false;
        private bool isUpdatingDensity = false;
        private bool isLoadingRecord = false;
        private bool unsavedChangesDirty = false;
        private BindingList<ResultRow> resultsData;
        private RockPropertiesDatabase rockPropsDb;
        private readonly Dictionary<string, string> informationSourceCache = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        private int informationSourceLookupVersion;
        private string[] aiExplosiveTradeNames = Array.Empty<string>();

        // Cached fonts to avoid creating new font objects on every cell formatting
        private Font normalFont;
        private Font boldFont9;
        private Font boldFont10;

        public Form1()
        {
            InitializeComponent();

            // Initialize cached fonts BEFORE InitializeGridView
            normalFont = new Font("Tahoma", 8.25F, FontStyle.Bold);
            boldFont9 = new Font("Tahoma", 8.25F, FontStyle.Bold);
            boldFont10 = new Font("Tahoma", 8.25F, FontStyle.Bold);

            InitializeGridView();
            dbHelper = new DatabaseHelper();
            ShowExplosiveCatalogSyncSummary();
            rockPropsDb = new RockPropertiesDatabase();
            PopulateRockNameComboBox();
            LoadSavedRecords();
            _ = PopulateExplosiveNameComboBoxFromOpenAiAsync();

            // Set initial enabled state for record action buttons (no record loaded yet).
            UpdateRecordActionButtons();

            // Wire up FormClosing event
            this.FormClosing += Form1_FormClosing;

            // Wire up rock name field event
            this.txtRockName.EditValueChanged += TxtRockName_EditValueChanged;

            // When a rock/ore type is selected from the combobox, complete its properties
            // from the local database or OpenAI.
            this.txtRockName.Properties.SelectedIndexChanged += txtRockName_SelectedValueChanged;

            // When an explosive tradename is selected, complete explosive properties.
            this.txtExplosiveName.Properties.SelectedIndexChanged += txtExplosiveName_SelectedValueChanged;
        }

        private void ShowExplosiveCatalogSyncSummary()
        {
            var summary = dbHelper?.LastExplosiveCatalogSyncSummary;
            if (summary == null)
                return;

            if (!summary.SourceDatabaseFound)
                return;

            if (!string.IsNullOrWhiteSpace(summary.ErrorMessage))
            {
                MessageBox.Show(
                    "Explosives catalog sync completed with an error.\n\n" +
                    $"Error: {summary.ErrorMessage}",
                    "Explosives Catalog Sync",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show(
                $"Global explosives catalog sync complete.\n\n" +
                $"Products scanned: {summary.TotalProductsRead}\n" +
                $"Imported/updated: {summary.ImportedOrUpdatedCount}\n" +
                $"Excluded military products: {summary.ExcludedMilitaryCount}\n" +
                $"Excluded primers/detonators: {summary.ExcludedInitiatingCount}\n\n" +
                "Catalog is separated into BULK and PACKAGED explosives.",
                "Explosives Catalog Sync",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        /// <summary>
        /// Populates the Rock/Ore Name combobox with all rock and ore types.
        /// The list is retrieved from the OpenAI API; if the call fails, it falls
        /// back to the local properties database. The combobox remains editable so
        /// users can still type custom names.
        /// </summary>
        private async void PopulateRockNameComboBox()
        {
            // Keep the combobox editable regardless of the data source.
            txtRockName.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard;

            // Start with the local database so the control is immediately usable.
            var rockNames = GetLocalRockNames();
            SetRockNameItems(rockNames);

            // Then try to enrich the list from OpenAI without blocking the UI thread.
            try
            {
                var service = CreateOpenAIRockService();
                List<string> aiNames = await service.GetRockAndOreTypesAsync().ConfigureAwait(true);

                if (aiNames != null && aiNames.Count > 0)
                {
                    var merged = rockNames
                        .Concat(aiNames)
                        .Where(name => !string.IsNullOrWhiteSpace(name))
                        .Distinct(StringComparer.OrdinalIgnoreCase)
                        .OrderBy(name => name, StringComparer.OrdinalIgnoreCase)
                        .ToArray();

                    SetRockNameItems(merged);
                }
            }
            catch (Exception ex)
            {
                // Non-fatal: the local database list is already loaded.
                System.Diagnostics.Debug.WriteLine($"=== OpenAI rock type fetch failed: {ex.Message} ===");
            }
        }

        /// <summary>
        /// Returns the distinct, alphabetically sorted rock/ore names from the local database.
        /// </summary>
        private string[] GetLocalRockNames()
        {
            return rockPropsDb.RockProperties
                .Select(r => r.RockName)
                .Where(name => !string.IsNullOrWhiteSpace(name))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(name => name, StringComparer.OrdinalIgnoreCase)
                .ToArray();
        }

        /// <summary>
        /// Replaces the combobox items while preserving any text the user has typed.
        /// </summary>
        private void SetRockNameItems(IEnumerable<string> names)
        {
            string current = txtRockName.Text;

            txtRockName.Properties.BeginUpdate();
            try
            {
                txtRockName.Properties.Items.Clear();
                txtRockName.Properties.Items.AddRange(names.ToArray());
            }
            finally
            {
                txtRockName.Properties.EndUpdate();
            }

            txtRockName.Text = current;
        }

        /// <summary>
        /// Populates the Explosive Name combobox from saved records.
        /// Keeps the combobox editable and preserves any text currently typed by the user.
        /// </summary>
        private void SetExplosiveNameItems(IEnumerable<string> names)
        {
            txtExplosiveName.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard;

            string current = txtExplosiveName.Text;

            txtExplosiveName.Properties.BeginUpdate();
            try
            {
                txtExplosiveName.Properties.Items.Clear();
                txtExplosiveName.Properties.Items.AddRange(names.ToArray());
            }
            finally
            {
                txtExplosiveName.Properties.EndUpdate();
            }

            txtExplosiveName.Text = current;
        }

        private void PopulateExplosiveNameComboBox(IEnumerable<RockData> records)
        {
            var localExplosiveNames = (records ?? Enumerable.Empty<RockData>())
                .Select(r => r?.ExplosiveName)
                .Where(name => !string.IsNullOrWhiteSpace(name))
                .Select(name => name.Trim());

            var catalogNames = (dbHelper?.GetExplosiveCatalogItems() ?? new List<ExplosiveCatalogItem>())
                .Select(item => item?.TradeName)
                .Where(name => !string.IsNullOrWhiteSpace(name))
                .Select(name => name.Trim());

            var mergedExplosiveNames = localExplosiveNames
                .Concat(catalogNames)
                .Concat(aiExplosiveTradeNames ?? Array.Empty<string>())
                .Where(name => !string.IsNullOrWhiteSpace(name))
                .Select(name => name.Trim().ToUpperInvariant())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(name => name, StringComparer.OrdinalIgnoreCase)
                .ToArray();

            SetExplosiveNameItems(mergedExplosiveNames);
        }

        private async Task PopulateExplosiveNameComboBoxFromOpenAiAsync()
        {
            try
            {
                var service = CreateOpenAIRockService();
                List<string> aiNames = await service.GetExplosiveTradeNamesAsync().ConfigureAwait(true);

                if (aiNames != null && aiNames.Count > 0)
                {
                    aiExplosiveTradeNames = aiNames
                        .Where(name => !string.IsNullOrWhiteSpace(name))
                        .Select(name => name.Trim().ToUpperInvariant())
                        .Distinct(StringComparer.OrdinalIgnoreCase)
                        .OrderBy(name => name, StringComparer.OrdinalIgnoreCase)
                        .ToArray();

                    PopulateExplosiveNameComboBox(dbHelper?.GetAllRockData() ?? new List<RockData>());
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"=== OpenAI explosive tradename fetch failed: {ex.Message} ===");
            }
        }

        private void InitializeGridView()
        {
            resultsData = new BindingList<ResultRow>();

            // Configure DataGridView settings BEFORE setting DataSource
            gridResults.AutoGenerateColumns = false;
            gridResults.AllowUserToAddRows = false;
            gridResults.AllowUserToDeleteRows = false;
            gridResults.ReadOnly = true;
            gridResults.RowHeadersVisible = false;
            gridResults.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridResults.ColumnHeadersVisible = false;

            // FIX: Change AutoSizeColumnsMode to None since headers are invisible and we're setting explicit widths
            gridResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            // Manually create columns
            gridResults.Columns.Clear();

            gridResults.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Parameters",
                DataPropertyName = "Parameters",
                Width = 200,
                HeaderText = "Parameters"
            });

            gridResults.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Values",
                DataPropertyName = "Values",
                Width = 100,
                HeaderText = "Values"
            });

            gridResults.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Units",
                DataPropertyName = "Units",
                Width = 80,
                HeaderText = "Units"
            });

            // Now set the DataSource
            gridResults.DataSource = resultsData;

            // Use cached font instead of creating a new one
            gridResults.DefaultCellStyle.Font = normalFont;
            gridResults.DefaultCellStyle.ForeColor = Color.DarkBlue;

            // Add custom formatting for bold and colored text
            gridResults.CellFormatting += GridViewResults_CellFormatting;
        }

        private void GridViewResults_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (resultsData == null || e.RowIndex < 0 || e.RowIndex >= resultsData.Count)
                return;

            ResultRow row = resultsData[e.RowIndex];

            if (row == null)
                return;

            if (row.IsBold)
            {
                // Use cached fonts based on font size
                if (row.FontSize >= 10F)
                    e.CellStyle.Font = boldFont10;
                else
                    e.CellStyle.Font = boldFont9;

                e.CellStyle.ForeColor = Color.DarkBlue;
            }
            else
            {
                e.CellStyle.Font = normalFont;
                e.CellStyle.ForeColor = Color.DarkBlue;
            }
        }

        private void AddHeaderRow(string text, Color color)
        {
            resultsData.Add(new ResultRow
            {
                Parameters = text,
                Values = "",
                Units = "",
                IsBold = true,
                TextColor = Color.DarkBlue,
                FontSize = 8.25F
            });
        }

        private void AddHeaderRow(string text, Color color, float fontSize)
        {
            resultsData.Add(new ResultRow
            {
                Parameters = text,
                Values = "",
                Units = "",
                IsBold = true,
                TextColor = Color.DarkBlue,
                FontSize = 8.25F
            });
        }

        private void AddDataRow(string parameter, string value, string units)
        {
            resultsData.Add(new ResultRow
            {
                Parameters = parameter,
                Values = value,
                Units = units
            });
        }

        private void AddBlankRow()
        {
            resultsData.Add(new ResultRow
            {
                Parameters = "",
                Values = "",
                Units = ""
            });
        }

        private static string ValueOrNA(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? "N/A" : value.Trim();
        }

        private void PopulateResultsGridWithAllParameters()
        {
            if (resultsData == null)
                return;

            resultsData.Clear();

            string savedRecordName = null;
            if (cboSavedRecords?.SelectedItem is ComboBoxItem selectedItem)
            {
                savedRecordName = selectedItem.Text;
            }

            if (string.IsNullOrWhiteSpace(savedRecordName))
                savedRecordName = currentRecord?.RockName;

            if (string.IsNullOrWhiteSpace(savedRecordName))
                savedRecordName = txtRockName.Text;

            AddHeaderRow("DATABASE RECORD", Color.DarkBlue, 8.25F);
            AddDataRow("  Database Record Name:", ValueOrNA(savedRecordName), "");
            AddDataRow("  Database Record Id:", currentRecord != null && currentRecord.Id > 0 ? currentRecord.Id.ToString() : "N/A", "");
            AddHeaderRow("ROCK/ORE INFORMATION", Color.DarkBlue, 8.25F);
            AddDataRow("  Rock/Ore Name:", ValueOrNA(txtRockName.Text), "");
            AddDataRow("  Alias:", ValueOrNA(txtAlias.Text), "");
            AddDataRow("  Rock/Ore Type:", ValueOrNA(txtRockType.Text), "");
            AddDataRow("  Information Source:", ValueOrNA(txtInfoSource.Text), "");
            AddHeaderRow("GEOLOGY AND STRUCTURE", Color.DarkBlue, 8.25F);
            AddDataRow("  Geology Density:", ValueOrNA(txtGeologyDensity.Text), "kg/m³");
            AddDataRow("  RMR:", ValueOrNA(txtRMR.Text), "");
            AddDataRow("  RQD:", ValueOrNA(txtRQD.Text), "");
            AddDataRow("  Specific Volume:", ValueOrNA(txtSpecificVolume.Text), "mL/g");
            AddDataRow("  JRC:", ValueOrNA(txtJRC.Text), "");
            AddHeaderRow("ENERGY DISSIPATION CHARACTERISTICS", Color.DarkBlue, 8.25F);
            AddDataRow("  Weight Strength (Energy):", ValueOrNA(txtWeightStrength.Text), "");
            AddDataRow("  Distance:", ValueOrNA(txtDistance.Text), "m");
            AddDataRow("  Explosive Name:", ValueOrNA(txtExplosiveName.Text), "");
            AddDataRow("  Explosive Density:", ValueOrNA(txtExplosiveDensity.Text), "g/mL");
            AddDataRow("  Detonation Velocity:", ValueOrNA(txtDetonationVelocity.Text), "m/s");
            AddDataRow("  K Intercept:", ValueOrNA(txtKIntercept.Text), "");
            AddDataRow("  m Slope:", ValueOrNA(txtmSlope.Text), "");
            AddHeaderRow("CALCULATE WAVE VELOCITIES", Color.DarkBlue, 8.25F);
            AddDataRow("  Young's Modulus:", ValueOrNA(txtYoungsModulus.Text), "GPa");
            AddDataRow("  Poisson's Ratio:", ValueOrNA(txtPoissonsRatio.Text), "");
            AddDataRow("  Density:", ValueOrNA(txtDensity.Text), "kg/m³");
            AddHeaderRow("CALCULATE MODULUS FROM WAVE VELOCITIES", Color.DarkBlue, 8.25F);
            AddDataRow("  P-Wave Velocity:", ValueOrNA(txtPWaveVelocity.Text), "m/s");
            AddDataRow("  S-Wave Velocity:", ValueOrNA(txtSWaveVelocity.Text), "m/s");
            AddDataRow("  Velocity Density:", ValueOrNA(txtVelocityDensity.Text), "kg/m³");
            AddHeaderRow("DYNAMIC CHARACTERISTICS", Color.DarkBlue, 8.25F);
            AddDataRow("  Dynamic Young's Modulus:", ValueOrNA(txtDynamicYoungsModulus.Text), "GPa");
            AddDataRow("  Dynamic Bulk Modulus:", ValueOrNA(txtDynamicBulkModulus.Text), "GPa");
            AddDataRow("  Dynamic Shear Modulus:", ValueOrNA(txtDynamicShearModulus.Text), "GPa");
            AddDataRow("  Dynamic Poisson's Ratio:", ValueOrNA(txtDynamicPoissonsRatio.Text), "");
            AddDataRow("  Fracture Index:", ValueOrNA(txtFractureIndex.Text), "");
            AddDataRow("  Dynamic P-Wave Velocity:", ValueOrNA(txtDynamicPWaveVelocity.Text), "m/s");
            AddDataRow("  Dynamic S-Wave Velocity:", ValueOrNA(txtDynamicSWaveVelocity.Text), "m/s");
            AddDataRow("  Rock Impedance Value:", ValueOrNA(txtImpedanceValue.Text), "MN·s/m^3");
            AddDataRow("  Explosive Impedance Value:", ValueOrNA(txtImpedanceValueEnergy.Text), "MN·s/m^3");
            AddDataRow("  Predicted PPV:", ValueOrNA(txtPredictedPPV.Text), "mm/s");
            AddHeaderRow("LOCAL STRENGTHS", Color.DarkBlue, 8.25F);
            AddDataRow("  Static Tensile:", ValueOrNA(txtStaticTensile.Text), "MPa");
            AddDataRow("  Static Compressive:", ValueOrNA(txtStaticCompressive.Text), "MPa");
            AddDataRow("  Dynamic Tensile:", ValueOrNA(txtDynamicTensile.Text), "MPa");
            AddDataRow("  Dynamic Compressive:", ValueOrNA(txtDynamicCompressive.Text), "MPa");
            AddDataRow("  In-Situ Tensile:", ValueOrNA(txtInSituTensile.Text), "MPa");
            AddDataRow("  In-Situ Compressive:", ValueOrNA(txtInSituCompressive.Text), "MPa");
        }

        private void AppendBoldText(string text)
        {
            AddHeaderRow(text.TrimEnd('\n'), Color.Red);
        }

        private void AppendBoldDarkBlueText(string text)
        {
            AddHeaderRow(text.TrimEnd('\n'), Color.DarkBlue);
        }

        private void AppendNormalText(string text)
        {
        }

        /// <summary>
        /// Handles the FormClosing event to check for unsaved changes
        /// </summary>
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Closing/unsaved dialog is not a progress-bar operation.
            HideProgressBar();

            // Close only opens the dialog after a real post-selection field change.
            if (unsavedChangesDirty)
            {
                // Build the message with changed fields information
                string message = "You have unsaved changes.\n\n";

                List<string> changedFields = GetChangedFieldDetails();
                if (changedFields.Count > 0)
                {
                    message += "Changed fields:\n";
                    foreach (string field in changedFields)
                    {
                        message += $"  • {field}\n";
                    }
                    message += "\n";
                }

                message += "Would you like to save to the database before closing?";

                DialogResult result = MessageBox.Show(
                    message,
                    "Unsaved Changes",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    // Try to save the record
                    try
                    {
                        // Check if this is a new record or update
                        if (currentRecord == null || currentRecord.Id == 0)
                        {
                            // New record - use Add functionality
                            btnAddRecord_Click(sender, EventArgs.Empty);
                        }
                        else
                        {
                            // Existing record - save changes inline
                            RockData updatedRecord = GetRockDataFromForm();
                            updatedRecord.Id = currentRecord.Id;
                            updatedRecord.DateCreated = currentRecord.DateCreated;
                            updatedRecord.DateModified = DateTime.Now;
                            dbHelper.UpdateRockData(updatedRecord);
                            baselineRecord = GetRockDataFromForm();
                            baselineRecord.Id = updatedRecord.Id;
                            baselineRecord.DateCreated = updatedRecord.DateCreated;
                            baselineRecord.DateModified = updatedRecord.DateModified;
                            unsavedChangesDirty = false;
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error saving record: {ex.Message}",
                            "Save Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                        e.Cancel = true; // Cancel the close operation
                    }
                }
                else if (result == DialogResult.Cancel)
                {
                    // Cancel the close operation
                    e.Cancel = true;
                }
                // If No, proceed with closing without saving
            }
        }

        /// <summary>
        /// Checks if there are any unsaved changes in the form
        /// </summary>
        /// <returns>True if there are unsaved changes, false otherwise</returns>
        private bool HasUnsavedChanges()
        {
            if (isLoadingRecord)
                return false;

            if (!unsavedChangesDirty)
                return false;

            // Existing and new records both use the explicit user-edit dirty flag.
            // No snapshot or calculated-field inference is used at close time.
            if (currentRecord == null || currentRecord.Id == 0)
            {
                bool hasData = HasAnyDataEntered();
                unsavedChangesDirty = hasData;
                return hasData;
            }

            return true;
        }

        /// <summary>
        /// Checks if any data has been entered in the form fields
        /// </summary>
        /// <returns>True if any field contains data, false otherwise</returns>
        private bool HasAnyDataEntered()
        {
            // Check Rock/Ore Information
            if (!string.IsNullOrWhiteSpace(txtRockName.Text) ||
                !string.IsNullOrWhiteSpace(txtAlias.Text) ||
                !string.IsNullOrWhiteSpace(txtRockType.Text) ||
                !string.IsNullOrWhiteSpace(txtInfoSource.Text))
            {
                return true;
            }

            // Check Geology and Structure (exclude SpecificDensity as it may be calculated)
            if (!string.IsNullOrWhiteSpace(txtGeologyDensity.Text) ||
                !string.IsNullOrWhiteSpace(txtRMR.Text) ||
                !string.IsNullOrWhiteSpace(txtRQD.Text) ||
                !string.IsNullOrWhiteSpace(txtJRC.Text) ||
                !string.IsNullOrWhiteSpace(txtWeightStrength.Text) ||
                !string.IsNullOrWhiteSpace(txtExplosiveName.Text) ||
                !string.IsNullOrWhiteSpace(txtExplosiveDensity.Text) ||
                !string.IsNullOrWhiteSpace(txtDetonationVelocity.Text) ||
                !string.IsNullOrWhiteSpace(txtKIntercept.Text) ||
                !string.IsNullOrWhiteSpace(txtmSlope.Text))
            {
                return true;
            }

            // Check Dynamic Characteristics
            if (!string.IsNullOrWhiteSpace(txtDynamicYoungsModulus.Text) ||
                !string.IsNullOrWhiteSpace(txtDynamicBulkModulus.Text) ||
                !string.IsNullOrWhiteSpace(txtDynamicShearModulus.Text) ||
                !string.IsNullOrWhiteSpace(txtDynamicPoissonsRatio.Text) ||
                !string.IsNullOrWhiteSpace(txtDynamicPWaveVelocity.Text) ||
                !string.IsNullOrWhiteSpace(txtDynamicSWaveVelocity.Text) ||
                !string.IsNullOrWhiteSpace(txtPredictedPPV.Text) ||
                !string.IsNullOrWhiteSpace(txtFractureIndex.Text))
            {
                return true;
            }

            // Check Local Strengths
            if (!string.IsNullOrWhiteSpace(txtStaticTensile.Text) ||
                !string.IsNullOrWhiteSpace(txtStaticCompressive.Text) ||
                !string.IsNullOrWhiteSpace(txtDynamicTensile.Text) ||
                !string.IsNullOrWhiteSpace(txtDynamicCompressive.Text) ||
                !string.IsNullOrWhiteSpace(txtInSituTensile.Text) ||
                !string.IsNullOrWhiteSpace(txtInSituCompressive.Text))
            {
                return true;
            }

            // Note: We intentionally don't check txtDistance and other calculated/default fields
            // as they may have default values but don't represent user data entry

            return false;
        }

        /// <summary>
        /// Calculates the Specific Volume from Bulk Density.
        /// Formula: Specific Volume = 1000 / BulkDensity
        /// </summary>
        /// <param name="bulkDensity">Bulk Density (kg/m³)</param>
        /// <returns>Calculated Specific Volume (mL/g)</returns>
        private double CalculateSpecificVolume(double bulkDensity)
        {
            if (bulkDensity <= 0)
            {
                throw new ArgumentException("Bulk Density must be greater than zero.", nameof(bulkDensity));
            }
            return 1000.0 / bulkDensity;
        }

        /// <summary>
        /// Computes the Fracture Index based on dynamic properties.
        /// Formula: FractureIndex = [1 - e^(-(1 / (3(1 - 2ν))))] × e^(-(E / K))
        /// where ν is Poisson's Ratio, E is Young's Modulus, and K is Bulk Modulus
        /// </summary>
        /// <param name="youngsModulus">Young's Modulus in GPa</param>
        /// <param name="bulkModulus">Bulk Modulus in GPa</param>
        /// <param name="poissonsRatio">Poisson's Ratio (dimensionless)</param>
        /// <returns>Calculated Fracture Index (dimensionless)</returns>
        public static double ComputeFractureIndex(
            double youngsModulus,
            double bulkModulus,
            double poissonsRatio)
        {
            // First term: 1 - e^( -1 / (3 * (1 - 2 * PoissonsRatio)) )
            double term1 = 1.0 - Math.Exp(-(1.0 / (3.0 * (1.0 - 2.0 * poissonsRatio))));

            // Second term: e^(-YoungsModulus / BulkModulus)
            // NOTE: This uses a NEGATIVE exponent
            double term2 = Math.Exp(-(youngsModulus / bulkModulus));

            return term1 * term2;
        }

        /// <summary>
        /// Computes the Decay Factor PP using:
        /// DF_PP = e^(1 - ν) / e^(1 + ν)
        /// </summary>
        /// <param name="poissonsRatio">Poisson's Ratio (dimensionless)</param>
        /// <returns>Decay Factor PP (dimensionless)</returns>
        private double ComputeDecayFactorPP(double poissonsRatio)
        {
            double numerator = Math.Pow(Math.E, 1.0 - poissonsRatio);
            double denominator = Math.Pow(Math.E, 1.0 + poissonsRatio);
            return numerator / denominator;
        }

        /// <summary>
        /// Computes the Decay Factor PT using:
        /// DF_PT = e^(1 - FractureIndex) / e^(1 + FractureIndex)
        /// </summary>
        /// <param name="fractureIndex">Fracture Index (dimensionless)</param>
        /// <returns>Decay Factor PT (dimensionless)</returns>
        private double ComputeDecayFactorPT(double fractureIndex)
        {
            double numerator = Math.Pow(Math.E, 1.0 - fractureIndex);
            double denominator = Math.Pow(Math.E, 1.0 + fractureIndex);
            return numerator / denominator;
        }

        /// <summary>
        /// Computes the Decay Factor FI (for Fracture Index) using:
        /// DF_FI = e^(1 - FractureIndex) / e^(1 + FractureIndex)
        /// </summary>
        /// <param name="fractureIndex">Fracture Index (dimensionless)</param>
        /// <returns>Decay Factor FI (dimensionless)</returns>
        private double ComputeDecayFactorFI(double fractureIndex)
        {
            double numerator = Math.Pow(Math.E, 1.0 - fractureIndex);
            double denominator = Math.Pow(Math.E, 1.0 + fractureIndex);
            return numerator / denominator;
        }

        // REMOVED: ComputeDecayFactorPR - All strength calculation methods deleted

        // REMOVED: ComputeDecayFactorPI - All strength calculation methods deleted

        /// <summary>
        /// Computes the Dynamic Tensile Strength (MPa) using:
        /// DTS = (StaticTensileStrength × e^(1 - ν)) / √(DF_PP + DF_PT)
        /// </summary>
        /// <param name="staticTensileStrength">Static Tensile Strength (MPa)</param>
        /// <param name="poissonsRatio">Poisson's Ratio (dimensionless)</param>
        /// <param name="fractureIndex">Fracture Index (dimensionless)</param>
        /// <returns>Dynamic Tensile Strength (MPa)</returns>
        private double ComputeDynamicTensileStrength(
            double staticTensileStrength,
            double poissonsRatio,
            double fractureIndex)
        {
            // Calculate decay factors
            double decayFactorPP = ComputeDecayFactorPP(poissonsRatio);
            double decayFactorPT = ComputeDecayFactorPT(fractureIndex);

            // Calculate numerator: StaticTensile × e^(1 - ν)
            double numerator = staticTensileStrength * Math.Pow(Math.E, 1.0 - poissonsRatio);

            // Calculate denominator: √(DF_PP + DF_PT)
            double denominator = Math.Sqrt(decayFactorPP + decayFactorPT);

            return numerator / denominator;
        }

        // REMOVED: ComputeDynamicTensileStrengthRange - All strength calculation methods deleted

        /// <summary>
        /// Computes the Dynamic Compressive Strength (MPa) using:
        /// DCS = (StaticCompressiveStrength × e^(1 - DynamicPoissonsRatio)) / √(DF_PP + DF_PT)
        /// </summary>
        /// <param name="staticCompressiveStrength">Static Compressive Strength (MPa)</param>
        /// <param name="dynamicPoissonsRatio">Dynamic Poisson's Ratio (dimensionless)</param>
        /// <param name="fractureIndex">Fracture Index (dimensionless)</param>
        /// <returns>Dynamic Compressive Strength (MPa)</returns>
        private double ComputeDynamicCompressiveStrength(
            double staticCompressiveStrength,
            double dynamicPoissonsRatio,
            double fractureIndex)
        {
            // Calculate decay factors using Dynamic Poisson's Ratio
            double decayFactorPP = ComputeDecayFactorPP(dynamicPoissonsRatio);
            double decayFactorPT = ComputeDecayFactorPT(fractureIndex);

            // Calculate numerator: StaticCompressive × e^(1 - DynamicPoissonsRatio)
            double numerator = staticCompressiveStrength * Math.Pow(Math.E, 1.0 - dynamicPoissonsRatio);

            // Calculate denominator: √(DF_PP + DF_PT)
            double denominator = Math.Sqrt(decayFactorPP + decayFactorPT);

            return numerator / denominator;
        }

        /// <summary>
        /// Computes the Decay Factor PR using Poisson's Ratio
        /// DF_PR = e^(1 - ν) / e^(1 + ν)
        /// </summary>
        /// <param name="poissonsRatio">Poisson's Ratio (dimensionless)</param>
        /// <returns>Decay Factor PR (dimensionless)</returns>
        public double GetDecayFactorPR(double poissonsRatio)
        {
            double numerator = Math.Pow(Math.E, 1.0 - poissonsRatio);
            double denominator = Math.Pow(Math.E, 1.0 + poissonsRatio);
            return numerator / denominator;
        }

        /// <summary>

        /// <summary>
        /// Computes the break rate using:
        /// BreakRate = e^(1 - FractureIndex) / e^(1 - PoissonsRatio)
        /// </summary>
        /// <param name="fractureIndex">Fracture Index (dimensionless)</param>
        /// <param name="poissonsRatio">Poisson's Ratio (dimensionless)</param>
        /// <returns>Break Rate (dimensionless)</returns>
        public static double ComputeBreakRate(
            double fractureIndex,
            double poissonsRatio)
        {
            // e^(1 - FractureIndex)
            double numerator = Math.Pow(Math.E, 1.0 - fractureIndex);

            // e^(1 - PoissonsRatio)
            double denominator = Math.Pow(Math.E, 1.0 - poissonsRatio);

            if (denominator == 0)
                throw new DivideByZeroException("Denominator in BreakRate calculation cannot be zero.");

            return numerator / denominator;
        }

        /// <summary>
        /// Computes the Stiffness Factor for S-Wave using:
        /// StiffnessFactor = E / G
        /// </summary>
        /// <param name="dynamicYoungsModulus">Dynamic Young's Modulus (GPa)</param>
        /// <param name="dynamicShearModulus">Dynamic Shear Modulus (GPa)</param>
        /// <returns>Stiffness Factor S-Wave (dimensionless)</returns>
        public static double ComputeStiffnessFactorSWave(
            double dynamicYoungsModulus,
            double dynamicShearModulus)
        {
            if (dynamicShearModulus == 0)
                throw new DivideByZeroException("Dynamic shear modulus cannot be zero.");

            return dynamicYoungsModulus / dynamicShearModulus;
        }

        /// <summary>
        /// Computes the Elasticity Index using:
        /// ElasticityIndex = E / K
        /// </summary>
        /// <param name="dynamicYoungsModulus">Dynamic Young's Modulus (GPa)</param>
        /// <param name="dynamicBulkModulus">Dynamic Bulk Modulus (GPa)</param>
        /// <returns>Elasticity Index (dimensionless)</returns>
        public static double ComputeElasticityIndex(
            double dynamicYoungsModulus,
            double dynamicBulkModulus)
        {
            return dynamicYoungsModulus / dynamicBulkModulus;
        }

        // REMOVED: GetInSituTensileStrength - All strength calculation methods deleted

        /// <summary>
        /// Computes the In-Situ Dynamic Tensile Strength (MPa) using:
        /// InSituDynamicTS = StaticTensile × (e^(1-FI) / e^(1+ν)) × √((JRC/20)² + (RMR/100)² + (RQD/100)²) × ln(BR + EI)
        /// </summary>
        /// <param name="staticTensileStrength">Static Tensile Strength (MPa)</param>
        /// <param name="fractureIndex">Fracture Index (dimensionless)</param>
        /// <param name="poissonsRatio">Poisson's Ratio (dimensionless)</param>
        /// <param name="jrcValue">JRC Value (0-20)</param>
        /// <param name="rmrValue">RMR Value (0-100)</param>
        /// <param name="rqdValue">RQD Value (0-100)</param>
        /// <param name="breakRate">Break Rate (dimensionless)</param>
        /// <param name="elasticityIndex">Elasticity Index (dimensionless)</param>
        /// <returns>In-Situ Dynamic Tensile Strength (MPa)</returns>
        private double ComputeInSituDynamicTensileStrength(
            double staticTensileStrength,
            double fractureIndex,
            double poissonsRatio,
            double jrcValue,
            double rmrValue,
            double rqdValue,
            double breakRate,
            double elasticityIndex)
        {
            // First term: e^(1 - FractureIndex) / e^(1 + PoissonRatio)
            double expRatio = Math.Pow(Math.E, 1.0 - fractureIndex) / Math.Pow(Math.E, 1.0 + poissonsRatio);

            // Second term: √((JRC/20)² + (RMR/100)² + (RQD/100)²)
            double inner =
                Math.Pow(jrcValue / 20.0, 2) +
                Math.Pow(rmrValue / 100.0, 2) +
                Math.Pow(rqdValue / 100.0, 2);
            double sqrtTerm = Math.Sqrt(inner);

            // Third term: ln(BreakRate + ElasticityIndex)
            double logTerm = Math.Log(breakRate + elasticityIndex);

            // Final calculation
            return staticTensileStrength * expRatio * sqrtTerm * logTerm;
        }

        /// <summary>
        /// Computes the In-Situ Dynamic Compressive Strength (MPa) using:
        /// InSituDynamicCS = StaticCompressive × (e^(1-FI) / e^(1+ν)) × √((JRC/20)² + (RMR/100)² + (RQD/100)²) × ln(BR + EI)
        /// </summary>
        /// <param name="staticCompressiveStrength">Static Compressive Strength (MPa)</param>
        /// <param name="fractureIndex">Fracture Index (dimensionless)</param>
        /// <param name="poissonsRatio">Poisson's Ratio (dimensionless)</param>
        /// <param name="jrcValue">JRC Value (0-20)</param>
        /// <param name="rmrValue">RMR Value (0-100)</param>
        /// <param name="rqdValue">RQD Value (0-100)</param>
        /// <param name="breakRate">Break Rate (dimensionless)</param>
        /// <param name="elasticityIndex">Elasticity Index (dimensionless)</param>
        /// <returns>In-Situ Dynamic Compressive Strength (MPa)</returns>
        private double ComputeInSituDynamicCompressiveStrength(
            double staticCompressiveStrength,
            double fractureIndex,
            double poissonsRatio,
            double jrcValue,
            double rmrValue,
            double rqdValue,
            double breakRate,
            double elasticityIndex)
        {
            // First term: e^(1 - FractureIndex) / e^(1 + PoissonRatio)
            double expRatio = Math.Pow(Math.E, 1.0 - fractureIndex) / Math.Pow(Math.E, 1.0 + poissonsRatio);

            // Second term: √((JRC/20)² + (RMR/100)² + (RQD/100)²)
            double inner =
                Math.Pow(jrcValue / 20.0, 2) +
                Math.Pow(rmrValue / 100.0, 2) +
                Math.Pow(rqdValue / 100.0, 2);
            double sqrtTerm = Math.Sqrt(inner);

            // Third term: ln(BreakRate + ElasticityIndex)
            double logTerm = Math.Log(breakRate + elasticityIndex);

            // Final calculation
            return staticCompressiveStrength * expRatio * sqrtTerm * logTerm;
        }

        /// <summary>
        /// Attempts to calculate impedance values in MegaNewtons.
        /// Rock Impedance Formula: Geology Density × P-Wave Velocity.
        /// Explosive Impedance Formula: Explosive Density × Detonation Velocity.
        /// </summary>
        private void TryCalculateImpedanceValue()
        {
            bool hasRockDensity = double.TryParse(txtGeologyDensity.Text, out double rockDensity) && rockDensity > 0;
            bool hasPWaveVelocity = double.TryParse(txtDynamicPWaveVelocity.Text, out double pWaveVelocity) && pWaveVelocity > 0;

            if (hasRockDensity && hasPWaveVelocity)
            {
                double rockImpedance = rockDensity * pWaveVelocity;
                double rockImpedanceMegaNewtons = rockImpedance / 1_000_000d;
                txtImpedanceValue.Text = rockImpedanceMegaNewtons.ToString("F3");
            }
            else
            {
                txtImpedanceValue.Clear();
            }

            bool hasExplosiveDensity = double.TryParse(txtExplosiveDensity.Text, out double explosiveDensity) && explosiveDensity > 0;
            bool hasDetonationVelocity = double.TryParse(txtDetonationVelocity.Text, out double detonationVelocity) && detonationVelocity > 0;

            if (hasExplosiveDensity && hasDetonationVelocity)
            {
                // Explosive density is entered in g/mL (= 1000 kg/m³), so convert to SI before impedance.
                double explosiveDensityKgPerM3 = explosiveDensity * 1000d;
                double explosiveImpedance = explosiveDensityKgPerM3 * detonationVelocity;
                double explosiveImpedanceMegaNewtons = explosiveImpedance / 1_000_000d;
                txtImpedanceValueEnergy.Text = explosiveImpedanceMegaNewtons.ToString("F3");
            }
            else
            {
                txtImpedanceValueEnergy.Clear();
            }
        }

        /// <summary>
        /// Attempts to calculate Dynamic Tensile Strength when all required parameters are available.
        /// Requires: Static Tensile, Poisson's Ratio, Fracture Index
        /// </summary>
        private void TryCalculateDynamicTensileStrength()
        {
            // Check if all required parameters are available
            bool hasStaticTensile = double.TryParse(txtStaticTensile.Text, out double staticTensile) && staticTensile > 0;
            bool hasPoissonsRatio = double.TryParse(txtDynamicPoissonsRatio.Text, out double poissonsRatio) && poissonsRatio > 0;
            bool hasFractureIndex = double.TryParse(txtFractureIndex.Text, out double fractureIndex) && fractureIndex > 0;

            if (hasStaticTensile && hasPoissonsRatio && hasFractureIndex)
            {
                try
                {
                    double dynamicTensile = ComputeDynamicTensileStrength(
                        staticTensile,
                        poissonsRatio,
                        fractureIndex);

                    txtDynamicTensile.Text = dynamicTensile.ToString("F2");
                }
                catch (Exception)
                {
                    txtDynamicTensile.Clear();
                }
            }
            else
            {
                txtDynamicTensile.Clear();
            }
        }

        /// <summary>
        /// Attempts to calculate Dynamic Compressive Strength when all required parameters are available.
        /// Requires: Static Compressive, Dynamic Poisson's Ratio, Fracture Index
        /// </summary>
        private void TryCalculateDynamicCompressiveStrength()
        {
            // Check if all required parameters are available
            bool hasStaticCompressive = double.TryParse(txtStaticCompressive.Text, out double staticCompressive) && staticCompressive > 0;
            bool hasDynamicPoissonsRatio = double.TryParse(txtDynamicPoissonsRatio.Text, out double dynamicPoissonsRatio) && dynamicPoissonsRatio > 0;
            bool hasFractureIndex = double.TryParse(txtFractureIndex.Text, out double fractureIndex) && fractureIndex > 0;

            if (hasStaticCompressive && hasDynamicPoissonsRatio && hasFractureIndex)
            {
                try
                {
                    double dynamicCompressive = ComputeDynamicCompressiveStrength(
                        staticCompressive,
                        dynamicPoissonsRatio,
                        fractureIndex);

                    txtDynamicCompressive.Text = dynamicCompressive.ToString("F2");
                }
                catch (Exception)
                {
                    txtDynamicCompressive.Clear();
                }
            }
            else
            {
                txtDynamicCompressive.Clear();
            }
        }

        /// <summary>
        /// Attempts to calculate In-Situ Dynamic Tensile Strength when all required parameters are available.
        /// Requires: Static Tensile, Fracture Index, Poisson's Ratio, JRC, RMR, RQD, Young's Modulus, Bulk Modulus
        /// </summary>
        private void TryCalculateInSituDynamicTensileStrength()
        {
            // Check if all required parameters are available
            bool hasStaticTensile = double.TryParse(txtStaticTensile.Text, out double staticTensile) && staticTensile > 0;
            bool hasDynamicTensile = double.TryParse(txtDynamicTensile.Text, out double dynamicTensile) && dynamicTensile > 0;
            bool hasFractureIndex = double.TryParse(txtFractureIndex.Text, out double fractureIndex) && fractureIndex > 0;
            bool hasPoissonsRatio = double.TryParse(txtDynamicPoissonsRatio.Text, out double poissonsRatio) && poissonsRatio > 0;
            bool hasJRC = double.TryParse(txtJRC.Text, out double jrcValue) && jrcValue >= 0;
            bool hasRMR = double.TryParse(txtRMR.Text, out double rmrValue) && rmrValue >= 0;
            bool hasRQD = double.TryParse(txtRQD.Text, out double rqdValue) && rqdValue >= 0;
            bool hasYoungsModulus = double.TryParse(txtDynamicYoungsModulus.Text, out double youngsModulus) && youngsModulus > 0;
            bool hasBulkModulus = double.TryParse(txtDynamicBulkModulus.Text, out double bulkModulus) && bulkModulus > 0;

            // Clear the field if we don't have the minimum required parameters
            if (!hasFractureIndex || !hasPoissonsRatio || !hasYoungsModulus || !hasBulkModulus)
            {
                txtInSituTensile.Clear();
                return;
            }

            // Use default values for optional rock mass parameters if not provided
            if (!hasJRC) jrcValue = 10.0;  // Default medium joint roughness
            if (!hasRMR) rmrValue = 50.0;  // Default fair rock mass
            if (!hasRQD) rqdValue = 50.0;  // Default fair rock quality

            // Use static tensile if available, otherwise estimate from dynamic tensile
            double tensileStrength = staticTensile;
            if (!hasStaticTensile && hasDynamicTensile)
            {
                // Approximate reverse calculation: Static ≈ Dynamic × √(DF_PP + DF_PT) / e^(1-ν)
                double decayFactorPP = ComputeDecayFactorPP(poissonsRatio);
                double decayFactorPT = ComputeDecayFactorPT(fractureIndex);
                tensileStrength = dynamicTensile * Math.Sqrt(decayFactorPP + decayFactorPT) / Math.Pow(Math.E, 1.0 - poissonsRatio);
            }

            // If we have tensile strength (static or estimated from dynamic), calculate in-situ tensile
            if (hasStaticTensile || hasDynamicTensile)
            {
                try
                {
                    // Calculate Break Rate and Elasticity Index
                    double breakRate = ComputeBreakRate(fractureIndex, poissonsRatio);
                    double elasticityIndex = ComputeElasticityIndex(youngsModulus, bulkModulus);

                    double inSituTensile = ComputeInSituDynamicTensileStrength(
                        tensileStrength,
                        fractureIndex,
                        poissonsRatio,
                        jrcValue,
                        rmrValue,
                        rqdValue,
                        breakRate,
                        elasticityIndex);

                    txtInSituTensile.Text = inSituTensile.ToString("F2");
                }
                catch (Exception)
                {
                    txtInSituTensile.Clear();
                }
            }
            else
            {
                txtInSituTensile.Clear();
            }
        }

        /// <summary>
        /// Attempts to calculate In-Situ Dynamic Compressive Strength when all required parameters are available.
        /// Requires: Static Compressive, Fracture Index, Poisson's Ratio, JRC, RMR, RQD, Young's Modulus, Bulk Modulus
        /// </summary>
        private void TryCalculateInSituDynamicCompressiveStrength()
        {
            // Check if all required parameters are available
            bool hasStaticCompressive = double.TryParse(txtStaticCompressive.Text, out double staticCompressive) && staticCompressive > 0;
            bool hasDynamicCompressive = double.TryParse(txtDynamicCompressive.Text, out double dynamicCompressive) && dynamicCompressive > 0;
            bool hasFractureIndex = double.TryParse(txtFractureIndex.Text, out double fractureIndex) && fractureIndex > 0;
            bool hasPoissonsRatio = double.TryParse(txtDynamicPoissonsRatio.Text, out double poissonsRatio) && poissonsRatio > 0;
            bool hasJRC = double.TryParse(txtJRC.Text, out double jrcValue) && jrcValue >= 0;
            bool hasRMR = double.TryParse(txtRMR.Text, out double rmrValue) && rmrValue >= 0;
            bool hasRQD = double.TryParse(txtRQD.Text, out double rqdValue) && rqdValue >= 0;
            bool hasYoungsModulus = double.TryParse(txtDynamicYoungsModulus.Text, out double youngsModulus) && youngsModulus > 0;
            bool hasBulkModulus = double.TryParse(txtDynamicBulkModulus.Text, out double bulkModulus) && bulkModulus > 0;

            // Clear the field if we don't have the minimum required parameters
            if (!hasFractureIndex || !hasPoissonsRatio || !hasYoungsModulus || !hasBulkModulus)
            {
                txtInSituCompressive.Clear();
                return;
            }

            // Use default values for optional rock mass parameters if not provided
            if (!hasJRC) jrcValue = 10.0;  // Default medium joint roughness
            if (!hasRMR) rmrValue = 50.0;  // Default fair rock mass
            if (!hasRQD) rqdValue = 50.0;  // Default fair rock quality

            // Use static compressive if available, otherwise estimate from dynamic compressive
            double compressiveStrength = staticCompressive;
            if (!hasStaticCompressive && hasDynamicCompressive)
            {
                // Approximate reverse calculation: Static ≈ Dynamic × √(DF_PP + DF_PT) / e^(1-ν)
                double decayFactorPP = ComputeDecayFactorPP(poissonsRatio);
                double decayFactorPT = ComputeDecayFactorPT(fractureIndex);
                compressiveStrength = dynamicCompressive * Math.Sqrt(decayFactorPP + decayFactorPT) / Math.Pow(Math.E, 1.0 - poissonsRatio);
            }

            // If we have compressive strength (static or estimated from dynamic), calculate in-situ compressive
            if (hasStaticCompressive || hasDynamicCompressive)
            {
                try
                {
                    // Calculate Break Rate and Elasticity Index
                    double breakRate = ComputeBreakRate(fractureIndex, poissonsRatio);
                    double elasticityIndex = ComputeElasticityIndex(youngsModulus, bulkModulus);

                    double inSituCompressive = ComputeInSituDynamicCompressiveStrength(
                        compressiveStrength,
                        fractureIndex,
                        poissonsRatio,
                        jrcValue,
                        rmrValue,
                        rqdValue,
                        breakRate,
                        elasticityIndex);

                    txtInSituCompressive.Text = inSituCompressive.ToString("F2");
                }
                catch (Exception)
                {
                    txtInSituCompressive.Clear();
                }
            }
            else
            {
                txtInSituCompressive.Clear();
            }
        }



        // NOTE: TryCalculateDynamicStrengths() method has been REMOVED
        // Dynamic Tensile is ONLY calculated in txtStaticTensile_TextChanged
        // Dynamic Compressive is ONLY calculated in txtStaticCompressive_TextChanged
        // This prevents unwanted cross-calculations between strength types

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                ShowProgressBar();
                SetProgress(10);
                // Clear previous results
                resultsData.Clear();

                // Get input values
                if (!double.TryParse(txtYoungsModulus.Text, out double youngsModulusGPa))
                {
                    MessageBox.Show("Please enter a valid numeric value for Young's Modulus.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtYoungsModulus.Clear();
                    txtPoissonsRatio.Clear();
                    txtDensity.Clear();
                    txtYoungsModulus.Focus();
                    return;
                }

                if (!double.TryParse(txtPoissonsRatio.Text, out double poissonsRatio))
                {
                    MessageBox.Show("Please enter a valid numeric value for Poisson's Ratio.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtYoungsModulus.Clear();
                    txtPoissonsRatio.Clear();
                    txtDensity.Clear();
                    txtPoissonsRatio.Focus();
                    return;
                }

                if (!double.TryParse(txtDensity.Text, out double density))
                {
                    MessageBox.Show("Please enter a valid numeric value for Density.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtYoungsModulus.Clear();
                    txtPoissonsRatio.Clear();
                    txtDensity.Clear();
                    txtDensity.Focus();
                    return;
                }

                if (!double.TryParse(txtDistance.Text, out double distance))
                {
                    MessageBox.Show("Please enter a valid numeric value for Distance.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtDistance.Focus();
                    return;
                }

                // Validate ranges
                if (youngsModulusGPa < 10 || youngsModulusGPa > 500)
                {
                    MessageBox.Show("Young's Modulus must be between 10 and 500 GPa.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtYoungsModulus.Clear();
                    txtPoissonsRatio.Clear();
                    txtDensity.Clear();
                    txtYoungsModulus.Focus();
                    return;
                }

                if (poissonsRatio < 0.04 || poissonsRatio > 0.50)
                {
                    MessageBox.Show("Poisson's Ratio must be between 0.04 and 0.50.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtYoungsModulus.Clear();
                    txtPoissonsRatio.Clear();
                    txtDensity.Clear();
                    txtPoissonsRatio.Focus();
                    return;
                }

                if (density < 1500 || density > 10500)
                {
                    MessageBox.Show("Density must be between 1500 and 10500 kg/m³.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtYoungsModulus.Clear();
                    txtPoissonsRatio.Clear();
                    txtDensity.Clear();
                    txtDensity.Focus();
                    return;
                }

                if (distance < 0)
                {
                    MessageBox.Show("Distance must be a positive value.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDistance.Focus();
                    return;
                }

                SetProgress(35);

                // Convert GPa to Pa for velocity calculations only (1 GPa = 1e9 Pa)
                double youngsModulusPa = youngsModulusGPa * 1e9;

                // Calculate S-wave velocity (Vs) from Young's modulus and Poisson's ratio
                // Vs = sqrt(E / (2 * ρ * (1 + ν)))
                double vs = Math.Sqrt(youngsModulusPa / (2 * density * (1 + poissonsRatio)));

                // Calculate P-wave velocity (Vp) from Young's modulus and Poisson's ratio
                // Vp = sqrt(E * (1 - ν) / (ρ * (1 + ν) * (1 - 2ν)))
                double vp = Math.Sqrt(youngsModulusPa * (1 - poissonsRatio) / (density * (1 + poissonsRatio) * (1 - 2 * poissonsRatio)));

                // Validate calculated wave velocities
                if (vp < 2000 || vp > 7300)
                {
                    MessageBox.Show($"Calculated P-wave velocity ({vp:F2} m/s) is outside the expected range (2000-7300 m/s).\n\nPlease check your input values.", "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                if (vs < 1000 || vs > 5500)
                {
                    MessageBox.Show($"Calculated S-wave velocity ({vs:F2} m/s) is outside the expected range (1000-5500 m/s).\n\nPlease check your input values.", "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                // Propagate calculated velocities to the velocity input section
                txtPWaveVelocity.Text = vp.ToString("F2");
                txtSWaveVelocity.Text = vs.ToString("F2");
                txtVelocityDensity.Text = density.ToString("F2");

                // Calculate bulk modulus from Young's modulus and Poisson's ratio (in GPa)
                double bulkModulusGPa = youngsModulusGPa / (3 * (1 - 2 * poissonsRatio));

                // Calculate shear modulus from Young's modulus and Poisson's ratio (in GPa)
                double shearModulusGPa = youngsModulusGPa / (2 * (1 + poissonsRatio));

                // Propagate values to Dynamic Characteristics groupbox
                txtDynamicYoungsModulus.Text = youngsModulusGPa.ToString("F2");
                txtDynamicPoissonsRatio.Text = poissonsRatio.ToString("F4");
                txtDynamicBulkModulus.Text = bulkModulusGPa.ToString("F2");
                txtDynamicShearModulus.Text = shearModulusGPa.ToString("F2");
                txtDynamicPWaveVelocity.Text = vp.ToString("F2");
                txtDynamicSWaveVelocity.Text = vs.ToString("F2");
                TryCalculateImpedanceValue();

                // Calculate Fracture Index
                double fractureIndex = ComputeFractureIndex(youngsModulusGPa, bulkModulusGPa, poissonsRatio);
                txtFractureIndex.Text = fractureIndex.ToString("F4");

                // Trigger Local Strength calculations (grpLocalStrengths) now that the
                // Dynamic Characteristics (Fracture Index, Poisson's Ratio, moduli) are known
                TryCalculateDynamicTensileStrength();
                TryCalculateDynamicCompressiveStrength();

                SetProgress(70);

                // Trigger In-Situ strength calculations if all required inputs are available
                TryCalculateInSituDynamicTensileStrength();
                TryCalculateInSituDynamicCompressiveStrength();

                SetProgress(85);

                // Calculate Lamé's first parameter (λ) (in GPa)
                double lameFirstParameterGPa = youngsModulusGPa * poissonsRatio / ((1 + poissonsRatio) * (1 - 2 * poissonsRatio));

                // Calculate P-wave modulus (M = λ + 2μ = K + 4/3μ) (in GPa)
                double pWaveModulusGPa = lameFirstParameterGPa + 2 * shearModulusGPa;

                SetProgress(90);

                // Display results with bold black headers
                AddHeaderRow("DYNAMIC TEST RESULTS", Color.Black, 10F);
                AddHeaderRow("Input Parameters:", Color.Black);
                AddDataRow("  Young's Modulus:", $"{youngsModulusGPa:F2}", "GPa");
                AddDataRow("  Poisson's Ratio:", $"{poissonsRatio:F4}", "");
                AddDataRow("  Density:", $"{density:F2}", "kg/m³");

                AddHeaderRow("Calculated Moduli:", Color.Black);
                AddDataRow("  Bulk Modulus:", $"{bulkModulusGPa:F2}", "GPa");
                AddDataRow("  Shear Modulus:", $"{shearModulusGPa:F2}", "GPa");

                AddHeaderRow("Stiffness Properties:", Color.Black);
                AddDataRow("  Bulk Stiffness (K):", $"{bulkModulusGPa:F2}", "GPa");
                AddDataRow("  Shear Stiffness (G):", $"{shearModulusGPa:F2}", "GPa");
                AddDataRow("  Lamé's First Parameter (λ):", $"{lameFirstParameterGPa:F2}", "GPa");
                AddDataRow("  P-Wave Modulus (M):", $"{pWaveModulusGPa:F2}", "GPa");
                AddDataRow("  Young's Modulus (E):", $"{youngsModulusGPa:F2}", "GPa");

                AddHeaderRow("Wave Velocities:", Color.Black);
                AddDataRow("  P-Wave Velocity (Vp):", $"{vp:F2}", "m/s");
                AddDataRow("  S-Wave Velocity (Vs):", $"{vs:F2}", "m/s");
                AddDataRow("  Vp/Vs Ratio:", $"{(vp / vs):F3}", "");
                AddDataRow("  Fracture Index:", $"{fractureIndex:F4}", "");

                // Calculate travel times if distance is provided
                if (distance > 0)
                {
                    // Calculate single trip and round trip times for P-wave
                    double pWaveSingleTrip = distance / vp;
                    double pWaveRoundTrip = (2 * distance) / vp;

                    // Calculate single trip and round trip times for S-wave
                    double sWaveSingleTrip = distance / vs;
                    double sWaveRoundTrip = (2 * distance) / vs;

                    AddHeaderRow("Travel Times:", Color.Black);
                    AddDataRow("  Distance:", $"{distance:F2}", "m");
                    AddDataRow("  P-Wave Single Trip:", $"{pWaveSingleTrip:F6}", "seconds");
                    AddDataRow("  P-Wave Round Trip:", $"{pWaveRoundTrip:F6}", "seconds");
                    AddDataRow("  S-Wave Single Trip:", $"{sWaveSingleTrip:F6}", "seconds");
                    AddDataRow("  S-Wave Round Trip:", $"{sWaveRoundTrip:F6}", "seconds");
                }

                PopulateResultsGridWithAllParameters();

                SetProgress(100);
                HideProgressBar();

                // Set focus to Rock/Ore Name textbox
                txtRockName.Focus();
            }
            catch (FormatException)
            {
                HideProgressBar();
                MessageBox.Show("Please enter valid numeric values for all fields.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtYoungsModulus.Clear();
                txtPoissonsRatio.Clear();
                txtDensity.Clear();
            }
            catch (Exception ex)
            {
                HideProgressBar();
                MessageBox.Show($"Error: {ex.Message}", "Calculation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtYoungsModulus.Clear();
                txtPoissonsRatio.Clear();
                txtDensity.Clear();
            }
            finally
            {
                HideProgressBar();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Do you want to clear all calculation and geology fields?\n\n" +
                "This will clear:\n" +
                "• Geology and Structure (Density, RMR, RQD, JRC, etc.)\n" +
                "• Calculate Wave Velocities section\n" +
                "• Calculate Modulus from Wave Velocities section\n" +
                "• Dynamic Characteristics\n" +
                "• Local Strengths\n" +
                "• Results\n\n" +
                "Rock/Ore Information will be preserved.",
                "Confirm Clear",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                System.Diagnostics.Debug.WriteLine("=== btnClear - Clearing specified groupboxes ===");

                // Geology and Structure (grpGeology)
                txtGeologyDensity.Clear();
                txtRMR.Clear();
                txtRQD.Clear();
                txtSpecificVolume.Clear();
                txtJRC.Clear();
                txtWeightStrength.Clear();
                txtExplosiveName.Clear();
                txtExplosiveDensity.Clear();
                txtDetonationVelocity.Clear();
                txtKIntercept.Clear();
                txtmSlope.Clear();

                // Calculate Wave Velocities (grpInput)
                txtYoungsModulus.Clear();
                txtPoissonsRatio.Clear();
                txtDensity.Clear();
                txtDistance.Text = "1.0";

                // Calculate Modulus from Wave Velocities (grpVelocityInput)
                txtPWaveVelocity.Clear();
                txtSWaveVelocity.Clear();
                txtVelocityDensity.Clear();

                // Dynamic Characteristics (grpDynamicChar)
                txtDynamicYoungsModulus.Clear();
                txtDynamicBulkModulus.Clear();
                txtDynamicShearModulus.Clear();
                txtDynamicPoissonsRatio.Clear();
                txtFractureIndex.Clear();
                txtDynamicPWaveVelocity.Clear();
                txtDynamicSWaveVelocity.Clear();
                txtImpedanceValue.Clear();
                txtImpedanceValueEnergy.Clear();
                txtPredictedPPV.Clear();

                // Local Strengths (grpLocalStrengths)
                txtStaticTensile.Clear();
                txtStaticCompressive.Clear();
                txtDynamicTensile.Clear();
                txtDynamicCompressive.Clear();
                txtInSituTensile.Clear();
                txtInSituCompressive.Clear();

                // Results (grpResults)
                resultsData.Clear();

                System.Diagnostics.Debug.WriteLine("=== btnClear - Clear complete, Rock/Ore Info preserved ===");

                // Focus on first geology field
                txtGeologyDensity.Focus();
            }
        }

        private void btnCalculateFromVelocity_Click(object sender, EventArgs e)
        {
            try
            {
                ShowProgressBar();
                SetProgress(10);
                // Clear previous results
                SetProgress(20);
                resultsData.Clear();

                // Get input values
                if (!double.TryParse(txtPWaveVelocity.Text, out double vp))
                {
                    MessageBox.Show("Please enter a valid numeric value for P-Wave Velocity.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPWaveVelocity.Focus();
                    return;
                }

                if (!double.TryParse(txtSWaveVelocity.Text, out double vs))
                {
                    MessageBox.Show("Please enter a valid numeric value for S-Wave Velocity.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtSWaveVelocity.Focus();
                    return;
                }

                if (!double.TryParse(txtVelocityDensity.Text, out double density))
                {
                    MessageBox.Show("Please enter a valid numeric value for Density.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtVelocityDensity.Focus();
                    return;
                }

                // Validate ranges
                if (vp < 2000 || vp > 7300)
                {
                    MessageBox.Show("P-Wave Velocity must be between 2000 and 7300 m/s.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPWaveVelocity.Focus();
                    return;
                }

                if (vs < 1000 || vs > 5000)
                {
                    MessageBox.Show("S-Wave Velocity must be between 1000 and 5000 m/s.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtSWaveVelocity.Focus();
                    return;
                }

                if (density < 1500 || density > 10500)
                {
                    MessageBox.Show("Density must be between 1500 and 10500 kg/m³.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtVelocityDensity.Focus();
                    return;
                }

                // Validate Vp > Vs
                if (vp <= vs)
                {
                    MessageBox.Show("P-Wave Velocity must be greater than S-Wave Velocity.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPWaveVelocity.Focus();
                    return;
                }

                // Calculate Poisson's ratio from velocity ratio
                // ν = (Vp² - 2Vs²) / (2(Vp² - Vs²))
                double poissonsRatio = (vp * vp - 2 * vs * vs) / (2 * (vp * vp - vs * vs));

                // Calculate shear modulus from S-wave velocity (in Pa, then convert to GPa)
                // μ = ρ * Vs²
                double shearModulusPa = density * vs * vs;
                double shearModulusGPa = shearModulusPa / 1e9;

                // Calculate Young's modulus from shear modulus and Poisson's ratio (in GPa)
                // E = 2μ(1 + ν)
                double youngsModulusGPa = 2 * shearModulusGPa * (1 + poissonsRatio);

                // Calculate bulk modulus from Young's modulus and Poisson's ratio (in GPa)
                // K = E / (3(1 - 2ν))
                double bulkModulusGPa = youngsModulusGPa / (3 * (1 - 2 * poissonsRatio));

                // Calculate Lamé's first parameter (λ) (in GPa)
                double lameFirstParameterGPa = youngsModulusGPa * poissonsRatio / ((1 + poissonsRatio) * (1 - 2 * poissonsRatio));

                // Calculate P-wave modulus (M = λ + 2μ = K + 4/3μ) (in GPa)
                double pWaveModulusGPa = lameFirstParameterGPa + 2 * shearModulusGPa;

                SetProgress(35);

                // Propagate calculated properties to the elastic properties input section
                txtYoungsModulus.Text = youngsModulusGPa.ToString("F2");
                txtPoissonsRatio.Text = poissonsRatio.ToString("F4");
                isUpdatingDensity = true;
                txtDensity.Text = density.ToString("F2");
                txtGeologyDensity.Text = density.ToString("F2");
                isUpdatingDensity = false;

                // Calculate Specific Volume since isUpdatingDensity flag blocks the TextChanged handler
                try
                {
                    double specificVolume = CalculateSpecificVolume(density);
                    txtSpecificVolume.Text = specificVolume.ToString("F6");
                }
                catch (ArgumentException)
                {
                    txtSpecificVolume.Clear();
                }

                // Propagate values to Dynamic Characteristics groupbox
                txtDynamicYoungsModulus.Text = youngsModulusGPa.ToString("F2");
                txtDynamicPoissonsRatio.Text = poissonsRatio.ToString("F4");
                txtDynamicBulkModulus.Text = bulkModulusGPa.ToString("F2");
                txtDynamicShearModulus.Text = shearModulusGPa.ToString("F2");
                txtDynamicPWaveVelocity.Text = vp.ToString("F2");
                txtDynamicSWaveVelocity.Text = vs.ToString("F2");
                TryCalculateImpedanceValue();

                // Calculate Fracture Index
                double fractureIndex = ComputeFractureIndex(youngsModulusGPa, bulkModulusGPa, poissonsRatio);
                txtFractureIndex.Text = fractureIndex.ToString("F4");

                // Trigger Local Strength calculations (grpLocalStrengths) now that the
                // Dynamic Characteristics (Fracture Index, Poisson's Ratio, moduli) are known
                TryCalculateDynamicTensileStrength();
                TryCalculateDynamicCompressiveStrength();

                SetProgress(70);

                // Trigger In-Situ strength calculations if all required inputs are available
                TryCalculateInSituDynamicTensileStrength();
                TryCalculateInSituDynamicCompressiveStrength();

                SetProgress(85);

                // Validate calculated properties
                if (youngsModulusGPa < 10 || youngsModulusGPa > 500)
                {
                    MessageBox.Show($"Calculated Young's Modulus ({youngsModulusGPa:F2} GPa) is outside the expected range (10-500 GPa).\n\nPlease check your input values.", "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                if (poissonsRatio < 0.04 || poissonsRatio > 0.50)
                {
                    MessageBox.Show($"Calculated Poisson's Ratio ({poissonsRatio:F4}) is outside the expected range (0.04-0.50).\n\nPlease check your input values.", "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                SetProgress(90);

                // Display results with bold black headers
                AddHeaderRow("ELASTIC PROPERTIES CALCULATION", Color.Black);
                AddHeaderRow("Input Parameters:", Color.Black);
                AddDataRow("  P-Wave Velocity (Vp):", $"{vp:F2}", "m/s");
                AddDataRow("  S-Wave Velocity (Vs):", $"{vs:F2}", "m/s");
                AddDataRow("  Density:", $"{density:F2}", "kg/m³");
                AddDataRow("  Vp/Vs Ratio:", $"{(vp / vs):F3}", "");

                AddHeaderRow("Calculated Elastic Properties:", Color.Black);
                AddDataRow("  Young's Modulus:", $"{youngsModulusGPa:F2}", "GPa");
                AddDataRow("  Poisson's Ratio:", $"{poissonsRatio:F4}", "");
                AddDataRow("  Bulk Modulus:", $"{bulkModulusGPa:F2}", "GPa");
                AddDataRow("  Shear Modulus:", $"{shearModulusGPa:F2}", "GPa");
                AddDataRow("  Fracture Index:", $"{fractureIndex:F4}", "");

                AddHeaderRow("Stiffness Properties:", Color.Black);
                AddDataRow("  Bulk Stiffness (K):", $"{bulkModulusGPa:F2}", "GPa");
                AddDataRow("  Shear Stiffness (G):", $"{shearModulusGPa:F2}", "GPa");
                AddDataRow("  Lamé's First Parameter (λ):", $"{lameFirstParameterGPa:F2}", "GPa");
                AddDataRow("  P-Wave Modulus (M):", $"{pWaveModulusGPa:F2}", "GPa");
                AddDataRow("  Young's Modulus (E):", $"{youngsModulusGPa:F2}", "GPa");

                PopulateResultsGridWithAllParameters();

                SetProgress(100);
                HideProgressBar();

                // Set focus to Rock/Ore Name textbox
                txtRockName.Focus();
            }
            catch (FormatException)
            {
                HideProgressBar();
                MessageBox.Show("Please enter valid numeric values for all fields.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                HideProgressBar();
                MessageBox.Show($"Error: {ex.Message}", "Calculation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                HideProgressBar();
            }
        }

        private void btnClearVelocity_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Do you want to clear all calculation and geology fields?\n\n" +
                "This will clear:\n" +
                "• Geology and Structure (Density, RMR, RQD, JRC, etc.)\n" +
                "• Calculate Wave Velocities section\n" +
                "• Calculate Modulus from Wave Velocities section\n" +
                "• Dynamic Characteristics\n" +
                "• Local Strengths\n" +
                "• Results\n\n" +
                "Rock/Ore Information will be preserved.",
                "Confirm Clear",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                System.Diagnostics.Debug.WriteLine("=== btnClearVelocity - Clearing specified groupboxes ===");

                // Geology and Structure (grpGeology)
                txtGeologyDensity.Clear();
                txtRMR.Clear();
                txtRQD.Clear();
                txtSpecificVolume.Clear();
                txtJRC.Clear();
                txtWeightStrength.Clear();
                txtExplosiveName.Clear();
                txtExplosiveDensity.Clear();
                txtDetonationVelocity.Clear();
                txtKIntercept.Clear();
                txtmSlope.Clear();

                // Calculate Wave Velocities (grpInput)
                txtYoungsModulus.Clear();
                txtPoissonsRatio.Clear();
                txtDensity.Clear();
                txtDistance.Text = "1.0";

                // Calculate Modulus from Wave Velocities (grpVelocityInput)
                txtPWaveVelocity.Clear();
                txtSWaveVelocity.Clear();
                txtVelocityDensity.Clear();

                // Dynamic Characteristics (grpDynamicChar)
                txtDynamicYoungsModulus.Clear();
                txtDynamicBulkModulus.Clear();
                txtDynamicShearModulus.Clear();
                txtDynamicPoissonsRatio.Clear();
                txtFractureIndex.Clear();
                txtDynamicPWaveVelocity.Clear();
                txtDynamicSWaveVelocity.Clear();
                txtImpedanceValue.Clear();
                txtImpedanceValueEnergy.Clear();
                txtPredictedPPV.Clear();

                // Local Strengths (grpLocalStrengths)
                txtStaticTensile.Clear();
                txtStaticCompressive.Clear();
                txtDynamicTensile.Clear();
                txtDynamicCompressive.Clear();
                txtInSituTensile.Clear();
                txtInSituCompressive.Clear();

                // Results (grpResults)
                resultsData.Clear();

                System.Diagnostics.Debug.WriteLine("=== btnClearVelocity - Clear complete, Rock/Ore Info preserved ===");

                // Focus on first velocity input field
                txtPWaveVelocity.Focus();
            }
        }




        private void Form1_Load(object sender, EventArgs e)
        {
            HideProgressBar();
            // Bring window to front and activate it
            this.Activate();
            this.BringToFront();
            this.Focus();

            // Force Left-to-Right text direction for ALL controls to fix reversed text display
            // This fixes the issue where typing "2700" shows as "0072"

            // Set form-level
            this.RightToLeft = RightToLeft.No;

            // Calculate Wave Velocities from Modulus groupbox
            grpInput.RightToLeft = RightToLeft.No;
            txtYoungsModulus.RightToLeft = RightToLeft.No;
            txtPoissonsRatio.RightToLeft = RightToLeft.No;
            txtDensity.RightToLeft = RightToLeft.No;
            txtDistance.RightToLeft = RightToLeft.No;

            // Geology and Structure groupbox
            grpGeology.RightToLeft = RightToLeft.No;
            txtGeologyDensity.RightToLeft = RightToLeft.No;
            txtRMR.RightToLeft = RightToLeft.No;
            txtRQD.RightToLeft = RightToLeft.No;
            txtSpecificVolume.RightToLeft = RightToLeft.No;
            txtJRC.RightToLeft = RightToLeft.No;
            txtWeightStrength.RightToLeft = RightToLeft.No;

            // Calculate Modulus from Wave Velocities groupbox
            grpVelocityInput.RightToLeft = RightToLeft.No;
            txtPWaveVelocity.RightToLeft = RightToLeft.No;
            txtSWaveVelocity.RightToLeft = RightToLeft.No;
            txtVelocityDensity.RightToLeft = RightToLeft.No;

            // Dynamic Characteristics groupbox
            grpDynamicChar.RightToLeft = RightToLeft.No;
            txtDynamicYoungsModulus.RightToLeft = RightToLeft.No;
            txtDynamicBulkModulus.RightToLeft = RightToLeft.No;
            txtDynamicShearModulus.RightToLeft = RightToLeft.No;
            txtDynamicPoissonsRatio.RightToLeft = RightToLeft.No;
            txtFractureIndex.RightToLeft = RightToLeft.No;
            txtDynamicPWaveVelocity.RightToLeft = RightToLeft.No;
            txtDynamicSWaveVelocity.RightToLeft = RightToLeft.No;
            txtImpedanceValue.RightToLeft = RightToLeft.No;
            txtPredictedPPV.RightToLeft = RightToLeft.No;

            // Local Strength Values groupbox
            grpLocalStrengths.RightToLeft = RightToLeft.No;
            txtStaticTensile.RightToLeft = RightToLeft.No;
            txtStaticCompressive.RightToLeft = RightToLeft.No;
            txtDynamicTensile.RightToLeft = RightToLeft.No;
            txtDynamicCompressive.RightToLeft = RightToLeft.No;
            txtInSituTensile.RightToLeft = RightToLeft.No;
            txtInSituCompressive.RightToLeft = RightToLeft.No;

            // Rock/Ore Information groupbox
            grpRockInfo.RightToLeft = RightToLeft.No;
            txtRockName.RightToLeft = RightToLeft.No;
            txtAlias.RightToLeft = RightToLeft.No;
            txtRockType.RightToLeft = RightToLeft.No;
            txtInfoSource.RightToLeft = RightToLeft.No;

            AttachUserEditTracking(this);
        }

        private void AttachUserEditTracking(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is DevExpress.XtraEditors.TextEdit textEdit)
                {
                    if (!textEdit.Properties.ReadOnly)
                    {
                        textEdit.EditValueChanged -= MarkFormAsChanged;
                        textEdit.EditValueChanged += MarkFormAsChanged;
                    }
                }
                else if (control is DevExpress.XtraEditors.ComboBoxEdit comboBox)
                {
                    if (comboBox.Name != "cboSavedRecords")
                    {
                        comboBox.EditValueChanged -= MarkFormAsChanged;
                        comboBox.EditValueChanged += MarkFormAsChanged;
                    }
                }

                AttachUserEditTracking(control);
            }
        }

        private void MarkFormAsChanged(object sender, EventArgs e)
        {
            if (isLoadingRecord)
                return;

            if (baselineRecord != null)
            {
                RockData formData = GetRockDataFromForm();
                formData.Id = currentRecord?.Id ?? 0;
                formData.DateCreated = baselineRecord.DateCreated;
                formData.DateModified = baselineRecord.DateModified;
                unsavedChangesDirty = !AreRecordsEqual(baselineRecord, formData);
            }
            else
            {
                unsavedChangesDirty = HasAnyDataEntered();
            }
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        /// <summary>
        /// Graphs the scaled distance relationship using the current K (intercept) and m (slope)
        /// seismic attenuation parameters from the Geology and Structure group.
        /// </summary>
        private void btnGraphScaledDistance_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(txtKIntercept.Text, out double kIntercept))
            {
                MessageBox.Show(
                    "Please enter a valid K (Intercept) value before graphing scaled distance.",
                    "Graph Scaled Distance",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtKIntercept.Focus();
                return;
            }

            if (!double.TryParse(txtmSlope.Text, out double mSlope))
            {
                MessageBox.Show(
                    "Please enter a valid m (Slope) value before graphing scaled distance.",
                    "Graph Scaled Distance",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtmSlope.Focus();
                return;
            }

            // TODO: Implement scaled distance graphing using kIntercept and mSlope.
            MessageBox.Show(
                $"Graphing scaled distance\n\nK (Intercept): {kIntercept:F2}\nm (Slope): {mSlope:F2}",
                "Graph Scaled Distance",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void txtRockName_TextChanged(object sender, EventArgs e)
        {
            // Prevent re-entrancy
            if (isUpdatingComboBox)
                return;

            // If user starts typing and no record is loaded, clear combobox selection
            if (currentRecord == null)
            {
                try
                {
                    isUpdatingComboBox = true;

                    // Clear selection to indicate new record mode
                    if (cboSavedRecords.SelectedIndex != -1)
                    {
                        cboSavedRecords.SelectedIndex = -1;
                    }
                }
                finally
                {
                    isUpdatingComboBox = false;
                }
            }
        }

        // Database Methods
        private void LoadSavedRecords()
        {
            try
            {
                if (dbHelper == null)
                    return;

                ShowProgressBar();
                SetProgress(20);

                List<RockData> records = dbHelper.GetAllRockData();
                SetProgress(40);
                PopulateExplosiveNameComboBox(records);
                SetProgress(55);
                var items = new List<ComboBoxItem>();

                foreach (var record in records)
                {
                    string displayText = $"{record.RockName ?? "Unnamed"} - {record.RockType ?? "Unknown Type"}";
                    items.Add(new ComboBoxItem { Text = displayText, Value = record.Id });
                }

                if (cboSavedRecords != null)
                {
                    // Temporarily disable the event handler to prevent triggering during binding
                    cboSavedRecords.SelectedIndexChanged -= cboSavedRecords_SelectedIndexChanged;

                    cboSavedRecords.Properties.Items.Clear();
                    foreach (var item in items)
                    {
                        cboSavedRecords.Properties.Items.Add(item);
                    }
                    cboSavedRecords.SelectedIndex = -1;

                    SetProgress(90);

                    // Re-enable the event handler
                    cboSavedRecords.SelectedIndexChanged += cboSavedRecords_SelectedIndexChanged;
                }

                SetProgress(100);
                HideProgressBar();
            }
            catch (Exception ex)
            {
                HideProgressBar();
                MessageBox.Show($"Error loading saved records: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cboSavedRecords_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Prevent re-entrancy during combobox updates
            if (isUpdatingComboBox)
                return;

            if (cboSavedRecords == null)
                return;

            // Check if there's a valid selection
            if (cboSavedRecords.SelectedIndex >= 0 && cboSavedRecords.SelectedItem != null)
            {
                try
                {
                    ComboBoxItem selectedItem = cboSavedRecords.SelectedItem as ComboBoxItem;
                    if (selectedItem != null)
                    {
                        int id = selectedItem.Value;
                        LoadRecord(id);

                        // Trigger calculations to populate gridview after loading record
                        TriggerCalculationsFromLoadedRecord();

                        // Capture the final form state after all database values and load-time calculations complete.
                        isLoadingRecord = false;
                        unsavedChangesDirty = false;
                        baselineRecord = GetRockDataFromForm();
                        baselineRecord.Id = currentRecord?.Id ?? 0;
                        baselineRecord.DateCreated = currentRecord?.DateCreated ?? DateTime.MinValue;
                        baselineRecord.DateModified = currentRecord?.DateModified ?? DateTime.MinValue;

                        if (currentRecord != null)
                            _ = PopulateInformationSourceAsync(currentRecord.RockName, currentRecord.InfoSource);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading selected record: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                // No selection - new record mode
                // Only clear if not currently typing
                if (currentRecord != null)
                {
                    ClearAllFields();
                }
            }

            // Enable/disable record action buttons based on whether a record is active.
            UpdateRecordActionButtons();
        }

        /// <summary>
        /// Enables the New, Update, Delete and Export to Excel buttons based on state.
        /// Export to Excel is always enabled so the user can print properties to a spreadsheet
        /// at any time. New is always available. Update and Delete are enabled when a saved
        /// record is loaded, or when an identically-named record exists in the database and
        /// the current properties differ from the stored values.
        /// </summary>
        private void UpdateRecordActionButtons()
        {
            bool hasRecord = currentRecord != null && currentRecord.Id > 0;

            // Enable Update/Delete also when an identical record exists in the database
            // and its properties have been changed on the form.
            bool matchingChangedRecord = HasMatchingChangedRecord();

            bool enableEdit = hasRecord || matchingChangedRecord;

            if (btnNewRecord != null)
                btnNewRecord.Enabled = true;

            if (btnUpdateRecord != null)
                btnUpdateRecord.Enabled = enableEdit;

            if (btnDeleteRecord != null)
                btnDeleteRecord.Enabled = enableEdit;

            // Keep Export to Excel always enabled - the user may wish to export/print
            // the current properties to a spreadsheet regardless of record state.
            if (btnExporttoExcel != null)
                btnExporttoExcel.Enabled = true;
        }

        /// <summary>
        /// Returns true when the Rock/Ore Name on the form matches an existing database
        /// record and at least one saved property differs from the stored values. This is a
        /// side-effect-free check (no field highlighting), suitable for button-state updates.
        /// </summary>
        private bool HasMatchingChangedRecord()
        {
            try
            {
                if (dbHelper == null)
                    return false;

                string rockName = (txtRockName.Text ?? string.Empty).Trim();
                if (string.IsNullOrWhiteSpace(rockName))
                    return false;

                RockData existing = dbHelper.GetAllRockData()?
                    .FirstOrDefault(r => string.Equals((r.RockName ?? string.Empty).Trim(), rockName, StringComparison.OrdinalIgnoreCase));

                if (existing == null)
                    return false;

                RockData formData = GetRockDataFromForm();
                return !AreRecordsEqual(existing, formData);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"HasMatchingChangedRecord error: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Compares the saved properties of two records for equality (ignores Id and date fields).
        /// </summary>
        private bool AreRecordsEqual(RockData a, RockData b)
        {
            if (a == null || b == null)
                return false;

            return string.Equals((a.RockName ?? "").Trim(), (b.RockName ?? "").Trim(), StringComparison.OrdinalIgnoreCase)
                && string.Equals((a.Alias ?? "").Trim(), (b.Alias ?? "").Trim(), StringComparison.OrdinalIgnoreCase)
                && string.Equals((a.RockType ?? "").Trim(), (b.RockType ?? "").Trim(), StringComparison.OrdinalIgnoreCase)
                && string.Equals((a.InfoSource ?? "").Trim(), (b.InfoSource ?? "").Trim(), StringComparison.OrdinalIgnoreCase)
                && NullableEquals(a.GeologyDensity, b.GeologyDensity)
                && NullableEquals(a.RMR, b.RMR)
                && NullableEquals(a.RQD, b.RQD)
                && NullableEquals(a.SpecificDensity, b.SpecificDensity)
                && NullableEquals(a.JRC, b.JRC)
                && NullableEquals(a.WeightStrength, b.WeightStrength)
                && NullableEquals(a.Distance, b.Distance)
                && string.Equals(a.ExplosiveName, b.ExplosiveName, StringComparison.Ordinal)
                && NullableEquals(a.ExplosiveWeight, b.ExplosiveWeight)
                && NullableEquals(a.KIntercept, b.KIntercept)
                && NullableEquals(a.MSlope, b.MSlope)
                && NullableEquals(a.DynamicYoungsModulus, b.DynamicYoungsModulus)
                && NullableEquals(a.DynamicBulkModulus, b.DynamicBulkModulus)
                && NullableEquals(a.DynamicShearModulus, b.DynamicShearModulus)
                && NullableEquals(a.DynamicPoissonsRatio, b.DynamicPoissonsRatio)
                && NullableEquals(a.DynamicPWaveVelocity, b.DynamicPWaveVelocity)
                && NullableEquals(a.DynamicSWaveVelocity, b.DynamicSWaveVelocity)
                && NullableEquals(a.PredictedPPV, b.PredictedPPV)
                && NullableEquals(a.FractureIndex, b.FractureIndex)
                && NullableEquals(a.StaticTensile, b.StaticTensile)
                && NullableEquals(a.StaticCompressive, b.StaticCompressive)
                && NullableEquals(a.DynamicTensile, b.DynamicTensile)
                && NullableEquals(a.DynamicCompressive, b.DynamicCompressive)
                && NullableEquals(a.InSituTensile, b.InSituTensile)
                && NullableEquals(a.InSituCompressive, b.InSituCompressive)
                && NullableEquals(a.Distance, b.Distance)
                && string.Equals(a.ExplosiveName ?? "", b.ExplosiveName ?? "", StringComparison.OrdinalIgnoreCase)
                && NullableEquals(a.ExplosiveWeight, b.ExplosiveWeight)
                && NullableEquals(a.KIntercept, b.KIntercept)
                && NullableEquals(a.MSlope, b.MSlope);
        }

        private static bool NullableEquals(double? x, double? y)
        {
            if (!x.HasValue && !y.HasValue)
                return true;
            if (x.HasValue != y.HasValue)
                return false;
            return Math.Abs(x.Value - y.Value) < 0.0001;
        }

        /// <summary>
        /// Triggers wave velocity and modulus calculations to populate the gridview
        /// when a record is loaded from the combobox.
        /// </summary>
        private void TriggerCalculationsFromLoadedRecord()
        {
            // Check if we have enough data from the loaded record to perform calculations
            bool hasYoungsModulus = double.TryParse(txtDynamicYoungsModulus.Text, out double youngsModulus) && youngsModulus > 0;
            bool hasPoissonsRatio = double.TryParse(txtDynamicPoissonsRatio.Text, out double poissonsRatio) && poissonsRatio > 0;
            bool hasPWaveVelocity = double.TryParse(txtDynamicPWaveVelocity.Text, out double pWaveVelocity) && pWaveVelocity > 0;
            bool hasSWaveVelocity = double.TryParse(txtDynamicSWaveVelocity.Text, out double sWaveVelocity) && sWaveVelocity > 0;
            bool hasDensity = double.TryParse(txtGeologyDensity.Text, out double density) && density > 0;

            // If we have Young's Modulus, Poisson's Ratio, and Density from the loaded record,
            // trigger the wave velocity calculation (which populates gridview)
            if (hasYoungsModulus && hasPoissonsRatio && hasDensity)
            {
                // Populate the Calculate Wave Velocities section inputs
                txtYoungsModulus.Text = youngsModulus.ToString("F2");
                txtPoissonsRatio.Text = poissonsRatio.ToString("F4");
                txtDensity.Text = density.ToString("F2");

                // Trigger the calculation which populates the gridview
                btnCalculate_Click(this, EventArgs.Empty);
            }
            // Alternatively, if we have P-Wave, S-Wave velocities and Density,
            // trigger the modulus calculation from velocities
            else if (hasPWaveVelocity && hasSWaveVelocity && hasDensity)
            {
                // Populate the Calculate Modulus from Wave Velocities section inputs
                txtPWaveVelocity.Text = pWaveVelocity.ToString("F2");
                txtSWaveVelocity.Text = sWaveVelocity.ToString("F2");
                txtVelocityDensity.Text = density.ToString("F2");

                // Trigger the calculation which populates the gridview
                btnCalculateFromVelocity_Click(this, EventArgs.Empty);
            }

            // Ensure the results grid always reflects all parameters from every groupbox.
            PopulateResultsGridWithAllParameters();

            // Reset the loading flag AFTER all calculations are complete
            isLoadingRecord = false;
            unsavedChangesDirty = false;
            baselineRecord = GetRockDataFromForm();
            if (currentRecord != null)
            {
                baselineRecord.Id = currentRecord.Id;
                baselineRecord.DateCreated = currentRecord.DateCreated;
                baselineRecord.DateModified = currentRecord.DateModified;
            }
        }

        private void btnNewRecord_Click(object sender, EventArgs e)
        {
            try
            {
                // Clear all fields and prepare for new record entry
                ClearAllFields();
                baselineRecord = null;

                // Clear the combobox selection
                if (cboSavedRecords != null)
                {
                    isUpdatingComboBox = true;
                    cboSavedRecords.SelectedIndex = -1;
                    isUpdatingComboBox = false;
                }

                // Set default values for distance fields
                txtDistance.Text = "1.0";

                // Set focus to Rock Name for data entry
                SetProgress(100);
                HideProgressBar();
                txtRockName.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error preparing new record: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddRecord_Click(object sender, EventArgs e)
        {
            try
            {
                if (dbHelper == null)
                {
                    MessageBox.Show("Database helper is not initialized.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Validate that Rock Name is provided
                if (string.IsNullOrWhiteSpace(txtRockName.Text))
                {
                    MessageBox.Show("Please enter a Rock/Ore Name before adding a record.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtRockName.Focus();
                    return;
                }

                // Validate that RMR, RQD, and JRC are provided
                List<string> missingFields = new List<string>();

                if (string.IsNullOrWhiteSpace(txtRMR.Text))
                {
                    missingFields.Add("RMR (Rock Mass Rating)");
                }

                if (string.IsNullOrWhiteSpace(txtRQD.Text))
                {
                    missingFields.Add("RQD (Rock Quality Designation)");
                }

                if (string.IsNullOrWhiteSpace(txtJRC.Text))
                {
                    missingFields.Add("JRC (Joint Roughness Coefficient)");
                }

                if (missingFields.Count > 0)
                {
                    string missingFieldsList = string.Join("\n• ", missingFields);
                    MessageBox.Show(
                        $"The following required fields must be filled in before adding a record:\n\n• {missingFieldsList}\n\n" +
                        "These rock mass characterization parameters are required for in-situ strength calculations.",
                        "Required Fields Missing",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    // Focus on the first missing field
                    if (string.IsNullOrWhiteSpace(txtRMR.Text))
                        txtRMR.Focus();
                    else if (string.IsNullOrWhiteSpace(txtRQD.Text))
                        txtRQD.Focus();
                    else if (string.IsNullOrWhiteSpace(txtJRC.Text))
                        txtJRC.Focus();

                    return;
                }

                // Check for duplicate records
                string rockName = txtRockName.Text.Trim();
                string alias = txtAlias.Text.Trim();

                List<RockData> duplicates = dbHelper.FindDuplicates(rockName, alias);

                if (duplicates.Count > 0)
                {
                    // Build message showing existing duplicate records
                    StringBuilder duplicateMessage = new StringBuilder();
                    duplicateMessage.AppendLine($"A record with the name '{rockName}' already exists in the database:");
                    duplicateMessage.AppendLine();

                    foreach (var duplicate in duplicates)
                    {
                        duplicateMessage.AppendLine($"  • ID: {duplicate.Id} - {duplicate.RockName}");
                        if (!string.IsNullOrWhiteSpace(duplicate.Alias))
                        {
                            duplicateMessage.AppendLine($"    Alias: {duplicate.Alias}");
                        }
                        duplicateMessage.AppendLine($"    Last Modified: {duplicate.DateModified:yyyy-MM-dd HH:mm:ss}");
                        duplicateMessage.AppendLine();
                    }

                    duplicateMessage.AppendLine("Do you want to add this record anyway?");

                    DialogResult result = MessageBox.Show(
                        duplicateMessage.ToString(),
                        "Duplicate Record Detected",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (result == DialogResult.No)
                    {
                        return;
                    }
                }

                // Show progress bar
                ShowProgressBar();
                SetProgress(10);

                System.Diagnostics.Debug.WriteLine($"=== btnAddRecord - Starting Add Record for '{rockName}' ===");

                SetProgress(25);
                RockData newRecord = GetRockDataFromForm();
                newRecord.DateCreated = DateTime.Now;
                newRecord.DateModified = DateTime.Now;

                SetProgress(50);
                System.Diagnostics.Debug.WriteLine($"=== btnAddRecord - Calling dbHelper.AddRockData() ===");
                int newId = dbHelper.AddRockData(newRecord);
                newRecord.Id = newId;
                currentRecord = newRecord;
                baselineRecord = GetRockDataFromForm();
                baselineRecord.Id = newRecord.Id;
                baselineRecord.DateCreated = newRecord.DateCreated;
                baselineRecord.DateModified = newRecord.DateModified;
                unsavedChangesDirty = false;
                SetProgress(80);
                System.Diagnostics.Debug.WriteLine($"=== btnAddRecord - Record Added Successfully! New ID: {newId} ===");
                SetProgress(100);

                // Hide progress bar
                HideProgressBar();

                MessageBox.Show($"Record added successfully!\nRecord ID: {newId}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                System.Diagnostics.Debug.WriteLine($"=== btnAddRecord - Clearing all fields for new record entry ===");

                // Clear all fields to prepare for next record entry
                ClearAllFields();

                // Reload saved records to include the newly added record
                LoadSavedRecords();

                // Select the newly added record in the dropdown
                if (cboSavedRecords != null)
                {
                    for (int i = 0; i < cboSavedRecords.Properties.Items.Count; i++)
                    {
                        ComboBoxItem item = cboSavedRecords.Properties.Items[i] as ComboBoxItem;
                        if (item != null && item.Value == newId)
                        {
                            cboSavedRecords.SelectedIndex = i;
                            System.Diagnostics.Debug.WriteLine($"=== btnAddRecord - Selected newly added record in dropdown (ID: {newId}) ===");
                            break;
                        }
                    }
                }

                System.Diagnostics.Debug.WriteLine($"=== btnAddRecord - Add Record Complete ===");

                // Refresh record action button states after add.
                UpdateRecordActionButtons();
            }
            catch (Exception ex)
            {
                // Hide progress bar on error
                HideProgressBar();
                MessageBox.Show($"Error adding record: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Update button click handler - Updates any or all fields in the current database record
        /// </summary>
        private void btnUpdateRecord_Click(object sender, EventArgs e)
        {
            try
            {
                if (dbHelper == null)
                {
                    MessageBox.Show("Database helper is not initialized.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Validate that a record is currently loaded
                if (currentRecord == null || currentRecord.Id == 0)
                {
                    MessageBox.Show(
                        "No record is currently loaded for update.\n\n" +
                        "Please select an existing record from the dropdown or use the 'Add' button to create a new record.",
                        "No Record Selected",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                // Validate that Rock Name is provided
                if (string.IsNullOrWhiteSpace(txtRockName.Text))
                {
                    MessageBox.Show(
                        "Please enter a Rock/Ore Name before updating the record.",
                        "Validation Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    txtRockName.Focus();
                    return;
                }

                // Detect which fields have been changed
                List<string> changedFields = DetectChangedFields();

                if (changedFields.Count == 0)
                {
                    MessageBox.Show(
                        "No changes detected.\n\n" +
                        "The current values match the database record.\n\n" +
                        "Modify one or more fields before updating.",
                        "No Changes to Save",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                // Build confirmation message showing all changed fields
                StringBuilder confirmMessage = new StringBuilder();
                confirmMessage.AppendLine($"Update Record: {currentRecord.RockName}");
                confirmMessage.AppendLine($"Record ID: {currentRecord.Id}");
                confirmMessage.AppendLine();
                confirmMessage.AppendLine($"The following {changedFields.Count} field(s) will be updated:");
                confirmMessage.AppendLine();

                foreach (string field in changedFields)
                {
                    confirmMessage.AppendLine($"  • {field}");
                }

                confirmMessage.AppendLine();
                confirmMessage.AppendLine("Do you want to save these changes to the database?");

                DialogResult result = MessageBox.Show(
                    confirmMessage.ToString(),
                    "Confirm Update",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.No)
                {
                    return;
                }

                // Show progress bar
                ShowProgressBar();
                SetProgress(20);

                // Get updated record from form
                RockData updatedRecord = GetRockDataFromForm();
                updatedRecord.Id = currentRecord.Id;
                updatedRecord.DateCreated = currentRecord.DateCreated;
                updatedRecord.DateModified = DateTime.Now;

                SetProgress(55);
                // Update the database
                bool success = dbHelper.UpdateRockData(updatedRecord);
                if (success)
                {
                    updatedRecord.DateModified = updatedRecord.DateModified;
                    baselineRecord = GetRockDataFromForm();
                    unsavedChangesDirty = false;
                    baselineRecord.Id = updatedRecord.Id;
                    baselineRecord.DateCreated = updatedRecord.DateCreated;
                    baselineRecord.DateModified = updatedRecord.DateModified;
                    currentRecord = updatedRecord;
                    unsavedChangesDirty = false;
                }
                SetProgress(90);

                SetProgress(100);
                // Hide progress bar
                HideProgressBar();

                if (success)
                {
                    // Update the current record reference
                    currentRecord = updatedRecord;

                    // Clear all red/bold highlighting since changes are now saved
                    ClearFieldHighlights();

                    MessageBox.Show(
                        $"✅ Record Updated Successfully!\n\n" +
                        $"Record ID: {currentRecord.Id}\n" +
                        $"Rock/Ore: {currentRecord.RockName}\n" +
                        $"Fields Updated: {changedFields.Count}\n" +
                        $"Last Modified: {currentRecord.DateModified:yyyy-MM-dd HH:mm:ss}",
                        "Update Successful",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    // Reload the saved records list to reflect the update
                    LoadSavedRecords();

                    // Re-select the current record to keep it active
                    if (cboSavedRecords != null)
                    {
                        for (int i = 0; i < cboSavedRecords.Properties.Items.Count; i++)
                        {
                            ComboBoxItem item = cboSavedRecords.Properties.Items[i] as ComboBoxItem;
                            if (item != null && item.Value == currentRecord.Id)
                            {
                                cboSavedRecords.SelectedIndex = i;
                                break;
                            }
                        }
                    }

                    // Refresh record action button states after update.
                    UpdateRecordActionButtons();
                }
                else
                {
                    MessageBox.Show(
                        "Failed to update the record in the database.\n\n" +
                        "The record may have been deleted by another process.\n\n" +
                        "Please refresh and try again.",
                        "Update Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                // Hide progress bar on error
                HideProgressBar();

                MessageBox.Show(
                    $"Error updating record:\n\n{ex.Message}\n\n{ex.StackTrace}",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Detects which fields have been changed from the currently loaded record
        /// and marks them with bold red text.
        /// </summary>
        /// <returns>List of field names that have been changed</returns>
        private List<string> DetectChangedFields(RockData comparisonRecord = null)
        {
            List<string> changedFields = new List<string>();

            if (isLoadingRecord)
                return changedFields;

            RockData recordToCompare = comparisonRecord ?? baselineRecord ?? currentRecord;
            if (recordToCompare == null)
                return changedFields;

            // Check Rock/Ore Information
            if ((txtRockName.Text ?? "").Trim() != (recordToCompare.RockName ?? "").Trim())
            {
                changedFields.Add("Rock/Ore Name");
                txtRockName.ForeColor = Color.Red;
                txtRockName.Font = new Font(txtRockName.Font, FontStyle.Bold);
            }

            if ((txtAlias.Text ?? "").Trim() != (recordToCompare.Alias ?? "").Trim())
            {
                changedFields.Add("Alias");
                txtAlias.ForeColor = Color.Red;
                txtAlias.Font = new Font(txtAlias.Font, FontStyle.Bold);
            }

            if ((txtRockType.Text ?? "").Trim() != (recordToCompare.RockType ?? "").Trim())
            {
                changedFields.Add("Type");
                txtRockType.ForeColor = Color.Red;
                txtRockType.Font = new Font(txtRockType.Font, FontStyle.Bold);
            }

            if (!string.Equals((txtInfoSource.Text ?? "").Trim(), (recordToCompare.InfoSource ?? "").Trim(), StringComparison.OrdinalIgnoreCase))
            {
                changedFields.Add("Information Source");
                txtInfoSource.ForeColor = Color.Red;
                txtInfoSource.Font = new Font(txtInfoSource.Font, FontStyle.Bold);
            }

            // Check Geology and Structure
            if (IsFieldChanged(txtGeologyDensity.Text, recordToCompare.GeologyDensity, "F2"))
            {
                changedFields.Add("Geology Density");
                txtGeologyDensity.ForeColor = Color.Red;
                txtGeologyDensity.Font = new Font(txtGeologyDensity.Font, FontStyle.Bold);
            }

            if (IsFieldChanged(txtRMR.Text, recordToCompare.RMR, "F2"))
            {
                changedFields.Add("RMR");
                txtRMR.ForeColor = Color.Red;
                txtRMR.Font = new Font(txtRMR.Font, FontStyle.Bold);
            }

            if (IsFieldChanged(txtRQD.Text, recordToCompare.RQD, "F2"))
            {
                changedFields.Add("RQD");
                txtRQD.ForeColor = Color.Red;
                txtRQD.Font = new Font(txtRQD.Font, FontStyle.Bold);
            }

            if (IsFieldChanged(txtSpecificVolume.Text, recordToCompare.SpecificDensity, "F3"))
            {
                changedFields.Add("Specific Density");
                txtSpecificVolume.ForeColor = Color.Red;
                txtSpecificVolume.Font = new Font(txtSpecificVolume.Font, FontStyle.Bold);
            }

            if (IsFieldChanged(txtJRC.Text, recordToCompare.JRC, "F2"))
            {
                changedFields.Add("JRC");
                txtJRC.ForeColor = Color.Red;
                txtJRC.Font = new Font(txtJRC.Font, FontStyle.Bold);
            }

            if (IsFieldChanged(txtWeightStrength.Text, recordToCompare.WeightStrength, "F2"))
            {
                changedFields.Add("Weight Strength");
                txtWeightStrength.ForeColor = Color.Red;
                txtWeightStrength.Font = new Font(txtWeightStrength.Font, FontStyle.Bold);
            }

            if (IsFieldChanged(txtDistance.Text, recordToCompare.Distance, "F2"))
            {
                changedFields.Add("Distance");
                txtDistance.ForeColor = Color.Red;
                txtDistance.Font = new Font(txtDistance.Font, FontStyle.Bold);
            }

            if ((txtExplosiveName.Text ?? string.Empty) != (recordToCompare.ExplosiveName ?? string.Empty))
            {
                changedFields.Add("Explosive Name");
                txtExplosiveName.ForeColor = Color.Red;
                txtExplosiveName.Font = new Font(txtExplosiveName.Font, FontStyle.Bold);
            }

            if (IsFieldChanged(txtExplosiveDensity.Text, recordToCompare.ExplosiveWeight, "F2"))
            {
                changedFields.Add("Explosive Density");
                txtExplosiveDensity.ForeColor = Color.Red;
                txtExplosiveDensity.Font = new Font(txtExplosiveDensity.Font, FontStyle.Bold);
            }

            if (!string.IsNullOrWhiteSpace(txtDetonationVelocity.Text))
            {
                changedFields.Add("Detonation Velocity");
                txtDetonationVelocity.ForeColor = Color.Red;
                txtDetonationVelocity.Font = new Font(txtDetonationVelocity.Font, FontStyle.Bold);
            }

            if (IsFieldChanged(txtKIntercept.Text, recordToCompare.KIntercept, "F2"))
            {
                changedFields.Add("K Intercept");
                txtKIntercept.ForeColor = Color.Red;
                txtKIntercept.Font = new Font(txtKIntercept.Font, FontStyle.Bold);
            }

            if (IsFieldChanged(txtmSlope.Text, recordToCompare.MSlope, "F2"))
            {
                changedFields.Add("m Slope");
                txtmSlope.ForeColor = Color.Red;
                txtmSlope.Font = new Font(txtmSlope.Font, FontStyle.Bold);
            }

            // Check Dynamic Characteristics
            if (IsFieldChanged(txtDynamicYoungsModulus.Text, recordToCompare.DynamicYoungsModulus, "F2"))
            {
                changedFields.Add("Dynamic Young's Modulus");
                txtDynamicYoungsModulus.ForeColor = Color.Red;
                txtDynamicYoungsModulus.Font = new Font(txtDynamicYoungsModulus.Font, FontStyle.Bold);
            }

            // NOTE: Dynamic Bulk Modulus and Dynamic Shear Modulus are calculated fields
            // They are auto-calculated from Young's Modulus and Poisson's Ratio during btnCalculate
            // Therefore they should NOT be flagged as user changes

            if (IsFieldChanged(txtPredictedPPV.Text, recordToCompare.PredictedPPV, "F2"))
            {
                changedFields.Add("Predicted PPV");
                txtPredictedPPV.ForeColor = Color.Red;
                txtPredictedPPV.Font = new Font(txtPredictedPPV.Font, FontStyle.Bold);
            }

            if (IsFieldChanged(txtDynamicPoissonsRatio.Text, recordToCompare.DynamicPoissonsRatio, "F4"))
            {
                changedFields.Add("Dynamic Poisson's Ratio");
                txtDynamicPoissonsRatio.ForeColor = Color.Red;
                txtDynamicPoissonsRatio.Font = new Font(txtDynamicPoissonsRatio.Font, FontStyle.Bold);
            }

            // NOTE: Dynamic P-Wave Velocity and Dynamic S-Wave Velocity are read-only calculated fields
            // They should not be flagged as changed since they are auto-calculated from other values
            // Same applies to Fracture Index which is also calculated

            // Check Local Strengths
            if (IsFieldChanged(txtStaticTensile.Text, recordToCompare.StaticTensile, "F2"))
            {
                changedFields.Add("Static Tensile Strength");
                txtStaticTensile.ForeColor = Color.Red;
                txtStaticTensile.Font = new Font(txtStaticTensile.Font, FontStyle.Bold);
            }

            if (IsFieldChanged(txtStaticCompressive.Text, recordToCompare.StaticCompressive, "F2"))
            {
                changedFields.Add("Static Compressive Strength");
                txtStaticCompressive.ForeColor = Color.Red;
                txtStaticCompressive.Font = new Font(txtStaticCompressive.Font, FontStyle.Bold);
            }

            // NOTE: Dynamic Tensile, Dynamic Compressive, In-Situ Tensile, and In-Situ Compressive
            // are calculated fields and should not be flagged as changed

            if (changedFields.Count > 0)
                unsavedChangesDirty = true;
            else
                unsavedChangesDirty = false;

            return changedFields;
        }

        /// <summary>
        /// Helper method to check if a field value has changed from the database value
        /// </summary>
        private List<string> GetChangedFieldDetails()
        {
            RockData baseline = baselineRecord;
            RockData formData = GetRockDataFromForm();
            var changes = new List<string>();

            void AddTextChange(string label, string current, string original)
            {
                current = (current ?? string.Empty).Trim();
                original = (original ?? string.Empty).Trim();
                if (!string.Equals(current, original, StringComparison.OrdinalIgnoreCase))
                    changes.Add($"{label}: '{original}' -> '{current}'");
            }

            void AddNumberChange(string label, double? current, double? original, string format = "F2")
            {
                string currentText = current.HasValue ? current.Value.ToString(format) : "";
                string originalText = original.HasValue ? original.Value.ToString(format) : "";
                if (!string.Equals(currentText, originalText, StringComparison.OrdinalIgnoreCase))
                    changes.Add($"{label}: '{(string.IsNullOrEmpty(originalText) ? "-" : originalText)}' -> '{(string.IsNullOrEmpty(currentText) ? "-" : currentText)}'");
            }

            AddTextChange("Rock/Ore Name", formData.RockName, baseline?.RockName);
            AddTextChange("Alias", formData.Alias, baseline?.Alias);
            AddTextChange("Rock/Ore Type", formData.RockType, baseline?.RockType);
            AddTextChange("Information Source", formData.InfoSource, baseline?.InfoSource);

            AddNumberChange("Bulk Density", formData.GeologyDensity, baseline?.GeologyDensity);
            AddNumberChange("RMR", formData.RMR, baseline?.RMR);
            AddNumberChange("RQD", formData.RQD, baseline?.RQD);
            AddNumberChange("Specific Volume", formData.SpecificDensity, baseline?.SpecificDensity, "F3");
            AddNumberChange("JRC", formData.JRC, baseline?.JRC);
            AddNumberChange("Weight Strength", formData.WeightStrength, baseline?.WeightStrength);
            AddNumberChange("Distance", formData.Distance, baseline?.Distance);
            AddTextChange("Explosive Name", formData.ExplosiveName, baseline?.ExplosiveName);
            AddNumberChange("Explosive Density", formData.ExplosiveWeight, baseline?.ExplosiveWeight);
            AddTextChange("Detonation Velocity", txtDetonationVelocity.Text, "");
            AddNumberChange("K Intercept", formData.KIntercept, baseline?.KIntercept);
            AddNumberChange("m Slope", formData.MSlope, baseline?.MSlope);

            AddNumberChange("Dynamic Young's Modulus", formData.DynamicYoungsModulus, baseline?.DynamicYoungsModulus);
            AddNumberChange("Dynamic Bulk Modulus", formData.DynamicBulkModulus, baseline?.DynamicBulkModulus);
            AddNumberChange("Dynamic Shear Modulus", formData.DynamicShearModulus, baseline?.DynamicShearModulus);
            AddNumberChange("Dynamic Poisson's Ratio", formData.DynamicPoissonsRatio, baseline?.DynamicPoissonsRatio, "F4");
            AddNumberChange("Dynamic P-Wave Velocity", formData.DynamicPWaveVelocity, baseline?.DynamicPWaveVelocity);
            AddNumberChange("Dynamic S-Wave Velocity", formData.DynamicSWaveVelocity, baseline?.DynamicSWaveVelocity);
            AddNumberChange("Predicted PPV", formData.PredictedPPV, baseline?.PredictedPPV);
            AddNumberChange("Fracture Index", formData.FractureIndex, baseline?.FractureIndex, "F4");

            AddNumberChange("Static Tensile Strength", formData.StaticTensile, baseline?.StaticTensile);
            AddNumberChange("Static Compressive Strength", formData.StaticCompressive, baseline?.StaticCompressive);
            AddNumberChange("Dynamic Tensile Strength", formData.DynamicTensile, baseline?.DynamicTensile);
            AddNumberChange("Dynamic Compressive Strength", formData.DynamicCompressive, baseline?.DynamicCompressive);
            AddNumberChange("In-Situ Tensile Strength", formData.InSituTensile, baseline?.InSituTensile);
            AddNumberChange("In-Situ Compressive Strength", formData.InSituCompressive, baseline?.InSituCompressive);


            return changes;
        }

        private static double? ParseNullable(string text)
        {
            return double.TryParse((text ?? string.Empty).Trim(), out double value) ? value : (double?)null;
        }

        private bool IsFieldChanged(string fieldText, double? databaseValue, string format)
        {
            // Trim the field text to handle any whitespace issues
            fieldText = (fieldText ?? "").Trim();

            // If field is empty
            if (string.IsNullOrWhiteSpace(fieldText))
            {
                // Changed if database had a value
                return databaseValue.HasValue;
            }

            // If field has a value
            if (double.TryParse(fieldText, out double fieldValue))
            {
                // Changed if database had no value
                if (!databaseValue.HasValue)
                    return true;

                // Format both values using the same format string for comparison
                string fieldFormatted = fieldValue.ToString(format);
                string dbFormatted = databaseValue.Value.ToString(format);

                // If the formatted strings match exactly, no change
                if (fieldFormatted == dbFormatted)
                    return false;

                // Additional check: parse both formatted strings and compare with small tolerance
                // This handles edge cases where formatting might differ slightly
                if (double.TryParse(fieldFormatted, out double fieldFormattedValue) &&
                    double.TryParse(dbFormatted, out double dbFormattedValue))
                {
                    // Use a small epsilon for comparison (0.01 for F2 format, 0.0001 for F4 format)
                    double epsilon = format == "F4" ? 0.0001 : (format == "F3" ? 0.001 : 0.01);
                    return Math.Abs(fieldFormattedValue - dbFormattedValue) > epsilon;
                }

                // If we can't parse, fall back to string comparison
                return fieldFormatted != dbFormatted;
            }

            return false;
        }

        /// <summary>
        /// Clears the bold red text styling from all fields
        /// </summary>
        private void ClearFieldHighlights()
        {
            // Create default font (regular style)
            Font regularFont = new Font("Tahoma", 8F, FontStyle.Regular);

            // Rock/Ore Information
            txtRockName.ForeColor = Color.Black;
            txtRockName.Font = regularFont;
            txtAlias.ForeColor = Color.Black;
            txtAlias.Font = regularFont;
            txtRockType.ForeColor = Color.Black;
            txtRockType.Font = regularFont;
            txtInfoSource.ForeColor = Color.Black;
            txtInfoSource.Font = regularFont;

            // Geology and Structure
            txtGeologyDensity.ForeColor = Color.Black;
            txtGeologyDensity.Font = regularFont;
            txtRMR.ForeColor = Color.Black;
            txtRMR.Font = regularFont;
            txtRQD.ForeColor = Color.Black;
            txtRQD.Font = regularFont;
            txtSpecificVolume.ForeColor = Color.Black;
            txtSpecificVolume.Font = regularFont;
            txtJRC.ForeColor = Color.Black;
            txtJRC.Font = regularFont;
            txtWeightStrength.ForeColor = Color.Black;
            txtWeightStrength.Font = regularFont;
            txtDistance.ForeColor = Color.Black;
            txtDistance.Font = regularFont;
            txtExplosiveName.ForeColor = Color.Black;
            txtExplosiveName.Font = regularFont;
            txtExplosiveDensity.ForeColor = Color.Black;
            txtExplosiveDensity.Font = regularFont;
            txtDetonationVelocity.ForeColor = Color.Black;
            txtDetonationVelocity.Font = regularFont;
            txtKIntercept.ForeColor = Color.Black;
            txtKIntercept.Font = regularFont;
            txtmSlope.ForeColor = Color.Black;
            txtmSlope.Font = regularFont;

            // Dynamic Characteristics
            txtDynamicYoungsModulus.ForeColor = Color.Black;
            txtDynamicYoungsModulus.Font = regularFont;
            txtDynamicBulkModulus.ForeColor = Color.Black;
            txtDynamicBulkModulus.Font = regularFont;
            txtDynamicShearModulus.ForeColor = Color.Black;
            txtDynamicShearModulus.Font = regularFont;
            txtDynamicPoissonsRatio.ForeColor = Color.Black;
            txtDynamicPoissonsRatio.Font = regularFont;
            txtFractureIndex.ForeColor = Color.Black;
            txtFractureIndex.Font = regularFont;
            txtDynamicPWaveVelocity.ForeColor = Color.Black;
            txtDynamicPWaveVelocity.Font = regularFont;
            txtDynamicSWaveVelocity.ForeColor = Color.Black;
            txtDynamicSWaveVelocity.Font = regularFont;
            txtPredictedPPV.ForeColor = Color.Black;
            txtPredictedPPV.Font = regularFont;

            // Local Strengths
            txtStaticTensile.ForeColor = Color.Black;
            txtStaticTensile.Font = regularFont;
            txtStaticCompressive.ForeColor = Color.Black;
            txtStaticCompressive.Font = regularFont;
            txtDynamicTensile.ForeColor = Color.Black;
            txtDynamicTensile.Font = regularFont;
            txtDynamicCompressive.ForeColor = Color.Black;
            txtDynamicCompressive.Font = regularFont;
            txtInSituTensile.ForeColor = Color.Black;
            txtInSituTensile.Font = regularFont;
            txtInSituCompressive.ForeColor = Color.Black;
            txtInSituCompressive.Font = regularFont;
        }

        private void btnDeleteRecord_Click(object sender, EventArgs e)
        {
            try
            {
                if (dbHelper == null)
                {
                    MessageBox.Show("Database helper is not initialized.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (currentRecord == null || currentRecord.Id == 0)
                {
                    MessageBox.Show("Please select a record to delete.", "No Record Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult result = MessageBox.Show(
                    $"Are you sure you want to delete the record '{currentRecord.RockName}'?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    // Show progress bar
                    ShowProgressBar();
                    SetProgress(25);

                    bool success = dbHelper.DeleteRockData(currentRecord.Id);
                    SetProgress(success ? 100 : 75);

                    // Hide progress bar
                    HideProgressBar();

                    if (success)
                    {
                        MessageBox.Show("Record deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearAllFields();

                        // Set default values for distance fields
                        txtDistance.Text = "1.0";

                        LoadSavedRecords();

                        // Refresh record action button states after delete (no record loaded).
                        UpdateRecordActionButtons();
                    }
                    else
                    {
                        MessageBox.Show("Failed to delete record.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                // Hide progress bar on error
                HideProgressBar();
                MessageBox.Show($"Error deleting record: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadRecord(int id)
        {
            try
            {
                if (dbHelper == null)
                    return;

                currentRecord = dbHelper.GetRockDataById(id);

                if (currentRecord != null)
                {
                    // Set flag to prevent auto-calculations and change detection during load
                    isLoadingRecord = true;
                    unsavedChangesDirty = false;

                    // Clear any field highlights before loading
                    ClearFieldHighlights();

                    // Rock/Ore Information
                    txtRockName.Text = currentRecord.RockName ?? "";
                    txtAlias.Text = currentRecord.Alias ?? "";
                    txtRockType.Text = currentRecord.RockType ?? "";
                    txtInfoSource.Text = string.IsNullOrWhiteSpace(currentRecord.InfoSource)
                        ? ""
                        : currentRecord.InfoSource.ToUpperInvariant();

                    // Geology and Structure
                    txtGeologyDensity.Text = currentRecord.GeologyDensity?.ToString("F2") ?? "";
                    txtRMR.Text = currentRecord.RMR?.ToString("F2") ?? "";
                    txtRQD.Text = currentRecord.RQD?.ToString("F2") ?? "";
                    txtSpecificVolume.Text = currentRecord.SpecificDensity?.ToString("F3") ?? "";
                    txtJRC.Text = currentRecord.JRC?.ToString("F2") ?? "";
                    txtWeightStrength.Text = currentRecord.WeightStrength?.ToString("F2") ?? "";
                    if (!currentRecord.Distance.HasValue)
                    {
                        currentRecord.Distance = 1.0;
                    }
                    txtDistance.Text = currentRecord.Distance?.ToString("F2") ?? "1.0";
                    txtExplosiveName.Text = currentRecord.ExplosiveName ?? "";
                    txtExplosiveDensity.Text = currentRecord.ExplosiveWeight?.ToString("F2") ?? "";
                    txtDetonationVelocity.Clear();
                    txtKIntercept.Text = currentRecord.KIntercept?.ToString("F2") ?? "";
                    txtmSlope.Text = currentRecord.MSlope?.ToString("F2") ?? "";

                    // Dynamic Characteristics
                    txtDynamicYoungsModulus.Text = currentRecord.DynamicYoungsModulus?.ToString("F2") ?? "";
                    txtDynamicBulkModulus.Text = currentRecord.DynamicBulkModulus?.ToString("F2") ?? "";
                    txtDynamicShearModulus.Text = currentRecord.DynamicShearModulus?.ToString("F2") ?? "";
                    txtDynamicPoissonsRatio.Text = currentRecord.DynamicPoissonsRatio?.ToString("F4") ?? "";
                    txtDynamicPWaveVelocity.Text = currentRecord.DynamicPWaveVelocity?.ToString("F2") ?? "";
                    txtDynamicSWaveVelocity.Text = currentRecord.DynamicSWaveVelocity?.ToString("F2") ?? "";
                    TryCalculateImpedanceValue();
                    txtPredictedPPV.Text = currentRecord.PredictedPPV?.ToString("F2") ?? "";
                    txtFractureIndex.Text = currentRecord.FractureIndex?.ToString("F4") ?? "";

                    // Local Strengths
                    txtStaticTensile.Text = currentRecord.StaticTensile?.ToString("F2") ?? "";
                    txtStaticCompressive.Text = currentRecord.StaticCompressive?.ToString("F2") ?? "";
                    txtDynamicTensile.Text = currentRecord.DynamicTensile?.ToString("F2") ?? "";
                    txtDynamicCompressive.Text = currentRecord.DynamicCompressive?.ToString("F2") ?? "";
                    txtInSituTensile.Text = currentRecord.InSituTensile?.ToString("F2") ?? "";
                    txtInSituCompressive.Text = currentRecord.InSituCompressive?.ToString("F2") ?? "";

                    // Capture the exact loaded form state as the no-change baseline.
                    baselineRecord = GetRockDataFromForm();
                    baselineRecord.Id = currentRecord.Id;
                    baselineRecord.DateCreated = currentRecord.DateCreated;
                    baselineRecord.DateModified = currentRecord.DateModified;

                    // Enable record-dependent action buttons now that a record is loaded.
                    UpdateRecordActionButtons();

                    // NOTE: Keep isLoadingRecord = true while triggering calculations
                    // This prevents the calculations from being detected as user changes
                }
            }
            catch (Exception ex)
            {
                isLoadingRecord = false; // Ensure flag is reset even on error
                MessageBox.Show($"Error loading record: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private RockData GetRockDataFromForm()
        {
            var rockData = new RockData
            {
                // Rock/Ore Information
                RockName = string.IsNullOrWhiteSpace(txtRockName.Text) ? null : txtRockName.Text,
                Alias = string.IsNullOrWhiteSpace(txtAlias.Text) ? null : txtAlias.Text,
                RockType = string.IsNullOrWhiteSpace(txtRockType.Text) ? null : txtRockType.Text,
                InfoSource = string.IsNullOrWhiteSpace(txtInfoSource.Text)
                    ? null
                    : txtInfoSource.Text.Trim().ToUpperInvariant(),

                // Geology and Structure
                GeologyDensity = double.TryParse(txtGeologyDensity.Text, out double gd) ? gd : (double?)null,
                RMR = double.TryParse(txtRMR.Text, out double rmr) ? rmr : (double?)null,
                RQD = double.TryParse(txtRQD.Text, out double rqd) ? rqd : (double?)null,
                SpecificDensity = double.TryParse(txtSpecificVolume.Text, out double sd) ? sd : (double?)null,
                JRC = double.TryParse(txtJRC.Text, out double jrc) ? jrc : (double?)null,
                WeightStrength = double.TryParse(txtWeightStrength.Text, out double ws) ? ws : (double?)null,
                Distance = double.TryParse(txtDistance.Text, out double distance) ? distance : (double?)null,
                ExplosiveName = string.IsNullOrWhiteSpace(txtExplosiveName.Text) ? null : txtExplosiveName.Text.Trim(),
                ExplosiveWeight = double.TryParse(txtExplosiveDensity.Text, out double explosiveWeight) ? explosiveWeight : (double?)null,
                KIntercept = double.TryParse(txtKIntercept.Text, out double kIntercept) ? kIntercept : (double?)null,
                MSlope = double.TryParse(txtmSlope.Text, out double mSlope) ? mSlope : (double?)null,

                // Dynamic Characteristics
                DynamicYoungsModulus = double.TryParse(txtDynamicYoungsModulus.Text, out double dym) ? dym : (double?)null,
                DynamicBulkModulus = double.TryParse(txtDynamicBulkModulus.Text, out double dbm) ? dbm : (double?)null,
                DynamicShearModulus = double.TryParse(txtDynamicShearModulus.Text, out double dsm) ? dsm : (double?)null,
                DynamicPoissonsRatio = double.TryParse(txtDynamicPoissonsRatio.Text, out double dpr) ? dpr : (double?)null,
                DynamicPWaveVelocity = double.TryParse(txtDynamicPWaveVelocity.Text, out double dpv) ? dpv : (double?)null,
                DynamicSWaveVelocity = double.TryParse(txtDynamicSWaveVelocity.Text, out double dsv) ? dsv : (double?)null,
                PredictedPPV = double.TryParse(txtPredictedPPV.Text, out double ppv) ? ppv : (double?)null,
                FractureIndex = double.TryParse(txtFractureIndex.Text, out double fi) ? fi : (double?)null,

                // Local Strengths
                StaticTensile = double.TryParse(txtStaticTensile.Text, out double st) ? st : (double?)null,
                StaticCompressive = double.TryParse(txtStaticCompressive.Text, out double sc) ? sc : (double?)null,
                DynamicTensile = double.TryParse(txtDynamicTensile.Text, out double dt) ? dt : (double?)null,
                DynamicCompressive = double.TryParse(txtDynamicCompressive.Text, out double dc) ? dc : (double?)null,
                InSituTensile = double.TryParse(txtInSituTensile.Text, out double ist) ? ist : (double?)null,
                InSituCompressive = double.TryParse(txtInSituCompressive.Text, out double isc) ? isc : (double?)null
            };

            // Debug logging to verify all fields are captured
            System.Diagnostics.Debug.WriteLine("=== GetRockDataFromForm - Capturing Data ===");
            System.Diagnostics.Debug.WriteLine($"Rock/Ore Info: Name={rockData.RockName}, Alias={rockData.Alias}, Type={rockData.RockType}, Source={rockData.InfoSource}");
            System.Diagnostics.Debug.WriteLine($"Geology: Density={rockData.GeologyDensity}, RMR={rockData.RMR}, RQD={rockData.RQD}, SpecDensity={rockData.SpecificDensity}, JRC={rockData.JRC}");
            System.Diagnostics.Debug.WriteLine($"Dynamic: YM={rockData.DynamicYoungsModulus}, BM={rockData.DynamicBulkModulus}, SM={rockData.DynamicShearModulus}, PR={rockData.DynamicPoissonsRatio}");
            System.Diagnostics.Debug.WriteLine($"Wave Velocities: Vp={rockData.DynamicPWaveVelocity}, Vs={rockData.DynamicSWaveVelocity}, FI={rockData.FractureIndex}");
            System.Diagnostics.Debug.WriteLine($"Strengths: StaticT={rockData.StaticTensile}, StaticC={rockData.StaticCompressive}, DynT={rockData.DynamicTensile}, DynC={rockData.DynamicCompressive}");
            System.Diagnostics.Debug.WriteLine($"In-Situ: InSituT={rockData.InSituTensile}, InSituC={rockData.InSituCompressive}");

            return rockData;
        }

        private void ClearAllFields()
        {
            currentRecord = null;
            baselineRecord = null;
            unsavedChangesDirty = false;

            // Rock/Ore Information
            txtRockName.Clear();
            txtAlias.Clear();
            txtRockType.Clear();
            txtInfoSource.Clear();

            // Geology and Structure
            txtGeologyDensity.Clear();
            txtRMR.Clear();
            txtRQD.Clear();
            txtSpecificVolume.Clear();
            txtJRC.Clear();
            txtWeightStrength.Clear();
            txtDistance.Text = "1.0";
            txtExplosiveName.Clear();
            txtExplosiveDensity.Clear();
            txtDetonationVelocity.Clear();
            txtKIntercept.Clear();
            txtmSlope.Clear();

            // Dynamic Characteristics
            txtDynamicYoungsModulus.Clear();
            txtDynamicBulkModulus.Clear();
            txtDynamicShearModulus.Clear();
            txtDynamicPoissonsRatio.Clear();
            txtFractureIndex.Clear();
            txtDynamicPWaveVelocity.Clear();
            txtDynamicSWaveVelocity.Clear();
            txtImpedanceValue.Clear();
            txtImpedanceValueEnergy.Clear();
            txtPredictedPPV.Clear();

            // Local Strengths
            txtStaticTensile.Clear();
            txtStaticCompressive.Clear();
            txtDynamicTensile.Clear();
            txtDynamicCompressive.Clear();
            txtInSituTensile.Clear();
            txtInSituCompressive.Clear();

            // Calculate Wave Velocities section
            txtYoungsModulus.Clear();
            txtPoissonsRatio.Clear();
            txtDensity.Clear();
            txtDistance.Text = "1";

            // Calculate Modulus from Wave Velocities section
            txtPWaveVelocity.Clear();
            txtSWaveVelocity.Clear();
            txtVelocityDensity.Clear();

            // Clear results grid
            resultsData.Clear();

            // Update action button states (no record loaded now).
            UpdateRecordActionButtons();

            // Set focus to Rock/Ore Name for new record entry
            txtRockName.Focus();
        }

        private void txtGeologyDensity_TextChanged(object sender, EventArgs e)
        {
            // Prevent circular propagation and auto-calculations during record loading
            if (isUpdatingDensity || isLoadingRecord)
                return;

            // Auto-calculate Specific Volume when Bulk Density is entered
            // Note: This calculation should happen regardless of isUpdatingDensity flag
            if (double.TryParse(txtGeologyDensity.Text, out double bulkDensity) && bulkDensity > 0)
            {
                // Validate bulk density range: 1500-10500 kg/m³
                if (bulkDensity < 1500 || bulkDensity > 10500)
                {
                    txtGeologyDensity.Properties.Appearance.BackColor = Color.LightPink;
                    txtSpecificVolume.EditValue = null;
                    return;
                }
                else
                {
                    txtGeologyDensity.Properties.Appearance.BackColor = SystemColors.Window;
                }

                try
                {
                    double specificVolume = CalculateSpecificVolume(bulkDensity);
                    txtSpecificVolume.Text = specificVolume.ToString("F6");
                }
                catch (ArgumentException)
                {
                    txtSpecificVolume.Clear();
                }

                // Propagate to Velocity Density field
                isUpdatingDensity = true;
                txtVelocityDensity.Text = bulkDensity.ToString("F2");
                txtDensity.Text = bulkDensity.ToString("F2");
                isUpdatingDensity = false;

                TryCalculateImpedanceValue();
            }
            else
            {
                txtGeologyDensity.Properties.Appearance.BackColor = SystemColors.Window;
                txtSpecificVolume.EditValue = null;

                // Clear the Velocity Density field as well
                if (!isUpdatingDensity)
                {
                    isUpdatingDensity = true;
                    txtVelocityDensity.Clear();
                    txtDensity.Clear();
                    isUpdatingDensity = false;
                }

                TryCalculateImpedanceValue();
            }
        }

        private void txtGeologyDensity_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            // Validate bulk density range when user leaves the field
            if (!string.IsNullOrWhiteSpace(txtGeologyDensity.Text))
            {
                if (double.TryParse(txtGeologyDensity.Text, out double bulkDensity))
                {
                    if (bulkDensity < 1500 || bulkDensity > 10500)
                    {
                        MessageBox.Show(
                            $"Bulk Density must be between 1500 and 10500 kg/m³.\n\n" +
                            $"Current value: {bulkDensity:F2} kg/m³\n\n" +
                            "Typical ranges:\n" +
                            "• Coal: 1200-1500 kg/m³\n" +
                            "• Limestone: 2300-2700 kg/m³\n" +
                            "• Granite: 2600-2700 kg/m³\n" +
                            "• Basalt: 2800-3000 kg/m³\n" +
                            "• Iron Ore (Hematite): 3500-4000 kg/m³\n" +
                            "• High-density Ores: 4000-10500 kg/m³",
                            "Bulk Density Out of Range",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        txtGeologyDensity.Properties.Appearance.BackColor = Color.LightPink;
                        e.Cancel = true; // Keep focus on the field
                    }
                    else
                    {
                        txtGeologyDensity.Properties.Appearance.BackColor = SystemColors.Window;
                    }
                }
            }
            else
            {
                txtGeologyDensity.Properties.Appearance.BackColor = SystemColors.Window;
            }
        }

        private void txtVelocityDensity_TextChanged(object sender, EventArgs e)
        {
            // Prevent circular propagation and auto-propagation during record loading
            if (isUpdatingDensity || isLoadingRecord)
                return;

            // Validate velocity density range: 1500-10500 kg/m³
            if (double.TryParse(txtVelocityDensity.Text, out double density) && density > 0)
            {
                if (density < 1500 || density > 10500)
                {
                    txtVelocityDensity.BackColor = Color.LightPink;
                }
                else
                {
                    txtVelocityDensity.BackColor = SystemColors.Window;
                }

                // Propagate to Geology Density field
                isUpdatingDensity = true;
                txtGeologyDensity.Text = density.ToString("F2");
                txtDensity.Text = density.ToString("F2");
                isUpdatingDensity = false;

                // Calculate Specific Volume since isUpdatingDensity flag blocks the TextChanged handler
                try
                {
                    double specificVolume = CalculateSpecificVolume(density);
                    txtSpecificVolume.Text = specificVolume.ToString("F6");
                }
                catch (ArgumentException)
                {
                    txtSpecificVolume.Clear();
                }
            }
            else
            {
                txtVelocityDensity.BackColor = SystemColors.Window;

                // Clear the Geology Density field as well
                if (!isUpdatingDensity)
                {
                    isUpdatingDensity = true;
                    txtGeologyDensity.Clear();
                    txtDensity.Clear();
                    isUpdatingDensity = false;
                }
            }
        }

        private void txtVelocityDensity_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            // Validate velocity density range when user leaves the field
            if (!string.IsNullOrWhiteSpace(txtVelocityDensity.Text))
            {
                if (double.TryParse(txtVelocityDensity.Text, out double density))
                {
                    if (density < 1500 || density > 10500)
                    {
                        MessageBox.Show(
                            $"Density must be between 1500 and 10500 kg/m³.\n\n" +
                            $"Current value: {density:F2} kg/m³\n\n" +
                            "Typical ranges:\n" +
                            "• Coal: 1200-1500 kg/m³\n" +
                            "• Limestone: 2300-2700 kg/m³\n" +
                            "• Granite: 2600-2700 kg/m³\n" +
                            "• Basalt: 2800-3000 kg/m³\n" +
                            "• Iron Ore (Hematite): 3500-4000 kg/m³\n" +
                            "• High-density Ores: 4000-10500 kg/m³",
                            "Density Out of Range",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        txtVelocityDensity.BackColor = Color.LightPink;
                        e.Cancel = true; // Keep focus on the field
                    }
                    else
                    {
                        txtVelocityDensity.BackColor = SystemColors.Window;
                    }
                }
            }
            else
            {
                txtVelocityDensity.BackColor = SystemColors.Window;
            }
        }

        private void txtStaticTensile_TextChanged(object sender, EventArgs e)
        {
            // Skip auto-calculations during record loading
            if (isLoadingRecord)
                return;

            // Calculate Dynamic Tensile Strength when Static Tensile is entered
            TryCalculateDynamicTensileStrength();

            // Also try to calculate In-Situ Dynamic Tensile
            TryCalculateInSituDynamicTensileStrength();
        }

        private void txtStaticCompressive_TextChanged(object sender, EventArgs e)
        {
            // Skip auto-calculations during record loading
            if (isLoadingRecord)
                return;

            // Calculate Dynamic Compressive Strength when Static Compressive is entered
            TryCalculateDynamicCompressiveStrength();

            // Also try to calculate In-Situ Dynamic Compressive
            TryCalculateInSituDynamicCompressiveStrength();
        }

        private void txtPWaveVelocity_TextChanged(object sender, EventArgs e)
        {
            // Skip auto-propagation during record loading
            if (isLoadingRecord)
                return;

            // Propagate P-Wave Velocity to Dynamic Characteristics groupbox
            if (double.TryParse(txtPWaveVelocity.Text, out double vp) && vp > 0)
            {
                txtDynamicPWaveVelocity.Text = vp.ToString("F2");
            }
            else
            {
                txtDynamicPWaveVelocity.Clear();
            }

            TryCalculateImpedanceValue();
        }

        private void txtSWaveVelocity_TextChanged(object sender, EventArgs e)
        {
            // Skip auto-propagation during record loading
            if (isLoadingRecord)
                return;

            // Propagate S-Wave Velocity to Dynamic Characteristics groupbox
            if (double.TryParse(txtSWaveVelocity.Text, out double vs) && vs > 0)
            {
                txtDynamicSWaveVelocity.Text = vs.ToString("F2");
            }
            else
            {
                txtDynamicSWaveVelocity.Clear();
            }
        }

        private void txtYoungsModulus_TextChanged(object sender, EventArgs e)
        {
            // Skip auto-propagation during record loading
            if (isLoadingRecord)
                return;

            // Propagate Young's Modulus directly to Dynamic Characteristics groupbox
            if (double.TryParse(txtYoungsModulus.Text, out double youngsModulus) && youngsModulus > 0)
            {
                txtDynamicYoungsModulus.Text = youngsModulus.ToString("F2");
            }
            else
            {
                txtDynamicYoungsModulus.Clear();
            }
        }

        private void txtPoissonsRatio_TextChanged(object sender, EventArgs e)
        {
            // Skip auto-propagation during record loading
            if (isLoadingRecord)
                return;

            // Propagate Poisson's Ratio directly to Dynamic Characteristics groupbox
            if (double.TryParse(txtPoissonsRatio.Text, out double poissonsRatio) && poissonsRatio > 0)
            {
                txtDynamicPoissonsRatio.Text = poissonsRatio.ToString("F4");
            }
            else
            {
                txtDynamicPoissonsRatio.Clear();
            }
        }

        private void txtDensity_TextChanged(object sender, EventArgs e)
        {
            // Prevent circular propagation and auto-propagation during record loading
            if (isUpdatingDensity || isLoadingRecord)
                return;

            // Propagate Density to Geology groupbox and velocity calculation section
            if (double.TryParse(txtDensity.Text, out double density) && density > 0)
            {
                isUpdatingDensity = true;
                txtGeologyDensity.Text = density.ToString("F2");
                txtVelocityDensity.Text = density.ToString("F2");
                isUpdatingDensity = false;

                // Calculate Specific Volume since isUpdatingDensity flag blocks the TextChanged handler
                try
                {
                    double specificVolume = CalculateSpecificVolume(density);
                    txtSpecificVolume.Text = specificVolume.ToString("F6");
                }
                catch (ArgumentException)
                {
                    txtSpecificVolume.Clear();
                }
            }
            else
            {
                isUpdatingDensity = true;
                txtGeologyDensity.Clear();
                txtVelocityDensity.Clear();
                isUpdatingDensity = false;
            }
        }

        private void txtRMR_TextChanged(object sender, EventArgs e)
        {
            // Skip auto-calculations during record loading
            if (isLoadingRecord)
                return;

            // Recalculate In-Situ strengths when RMR changes
            TryCalculateInSituDynamicTensileStrength();
            TryCalculateInSituDynamicCompressiveStrength();
        }

        private void txtRQD_TextChanged(object sender, EventArgs e)
        {
            // Skip auto-calculations during record loading
            if (isLoadingRecord)
                return;

            // Recalculate In-Situ strengths when RQD changes
            TryCalculateInSituDynamicTensileStrength();
            TryCalculateInSituDynamicCompressiveStrength();
        }

        private void txtDistance_TextChanged(object sender, EventArgs e)
        {
            if (!isLoadingRecord && currentRecord != null) DetectChangedFields();
        }

        private void txtExplosiveName_TextChanged(object sender, EventArgs e)
        {
            if (!isLoadingRecord && currentRecord != null) DetectChangedFields();
        }

        private void txtExplosiveDensity_TextChanged(object sender, EventArgs e)
        {
            if (!isLoadingRecord && currentRecord != null) DetectChangedFields();
            TryCalculateImpedanceValue();
        }

        private void txtDetonationVelocity_TextChanged(object sender, EventArgs e)
        {
            if (!isLoadingRecord && currentRecord != null) DetectChangedFields();
            TryCalculateImpedanceValue();
        }

        private void txtKIntercept_TextChanged(object sender, EventArgs e)
        {
            if (!isLoadingRecord && currentRecord != null) DetectChangedFields();
        }

        private void txtmSlope_TextChanged(object sender, EventArgs e)
        {
            if (!isLoadingRecord && currentRecord != null) DetectChangedFields();
        }

        private void txtWeightStrength_TextChanged(object sender, EventArgs e)
        {
            if (isLoadingRecord)
                return;

            if (currentRecord != null && txtWeightStrength != null)
            {
                DetectChangedFields();
            }
        }

        private void txtJRC_TextChanged(object sender, EventArgs e)
        {
            // Skip auto-calculations during record loading
            if (isLoadingRecord)
                return;

            // Recalculate In-Situ strengths when JRC changes
            TryCalculateInSituDynamicTensileStrength();
            TryCalculateInSituDynamicCompressiveStrength();
        }

        private void txtDynamicYoungsModulus_TextChanged(object sender, EventArgs e)
        {
            // Skip auto-calculations during record loading
            if (isLoadingRecord)
                return;

            // Recalculate In-Situ strengths when Young's Modulus changes
            TryCalculateInSituDynamicTensileStrength();
            TryCalculateInSituDynamicCompressiveStrength();
        }

        private void txtDynamicBulkModulus_TextChanged(object sender, EventArgs e)
        {
            // Skip auto-calculations during record loading
            if (isLoadingRecord)
                return;

            // Recalculate In-Situ strengths when Bulk Modulus changes
            TryCalculateInSituDynamicTensileStrength();
            TryCalculateInSituDynamicCompressiveStrength();
        }

        private void txtDynamicShearModulus_TextChanged(object sender, EventArgs e)
        {
        }

        private void txtDynamicPoissonsRatio_TextChanged(object sender, EventArgs e)
        {
            // Skip auto-calculations during record loading
            if (isLoadingRecord)
                return;

            // Recalculate In-Situ strengths when Poisson's Ratio changes
            // Note: Dynamic strengths are NOT recalculated here - they only calculate when Static values change
            TryCalculateInSituDynamicTensileStrength();
            TryCalculateInSituDynamicCompressiveStrength();
        }

        private void txtFractureIndex_TextChanged(object sender, EventArgs e)
        {
            // Skip auto-calculations during record loading
            if (isLoadingRecord)
                return;

            // Recalculate In-Situ strengths when Fracture Index changes
            // Note: Dynamic strengths are NOT recalculated here - they only calculate when Static values change
            TryCalculateInSituDynamicTensileStrength();
            TryCalculateInSituDynamicCompressiveStrength();
        }





        /// <summary>
        /// Sets the RMR value in the txtRMR textbox
        /// </summary>
        public void SetRMRValue(int rmrValue)
        {
            txtRMR.Text = rmrValue.ToString();
        }

        /// <summary>
        /// Sets the RQD value in the txtRQD textbox
        /// </summary>
        public void SetRQDValue(double rqdValue)
        {
            txtRQD.Text = rqdValue.ToString("F1");
        }

        /// <summary>
        /// Sets the JRC value in the txtJRC textbox
        /// </summary>
        public void SetJRCValue(double jrcValue)
        {
            txtJRC.Text = jrcValue.ToString("F1");
        }

        /// <summary>
        /// AI-powered RMR recommendation button click handler
        /// </summary>
        private void btnRMR_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate that Rock Name is provided
                if (string.IsNullOrWhiteSpace(txtRockName.Text))
                {
                    MessageBox.Show(
                        "⚠️ Rock Name Required\n\n" +
                        "Please enter a rock or ore name before requesting AI recommendations.\n\n" +
                        "Examples: 'Granite', 'Copper Ore', 'Weathered Basalt', 'Gold-bearing Quartzite'",
                        "AI Recommendation - Rock Name Required",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    txtRockName.Focus();
                    return;
                }

                // Get AI recommendation
                var recommendation = RockPropertyAI.RecommendRMR(
                    txtRockName.Text,
                    txtRockType.Text,
                    txtAlias.Text);

                // Show detailed recommendation dialog
                string message =
                    $"🤖 AI-Powered RMR Recommendation\n\n" +
                    $"Rock/Ore: {txtRockName.Text}\n" +
                    $"Type: {txtRockType.Text ?? "Not specified"}\n\n" +
                    $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
                    $"Recommended RMR: {recommendation.value:F0}\n\n" +
                    $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
                    $"AI Analysis:\n{recommendation.reasoning}\n\n" +
                    $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
                    $"Apply this recommendation to RMR field?";

                DialogResult result = MessageBox.Show(
                    message,
                    "AI RMR Recommendation",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information);

                if (result == DialogResult.Yes)
                {
                    txtRMR.Text = recommendation.value.ToString("F0");
                    txtRMR.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error generating AI recommendation:\n\n{ex.Message}",
                    "AI Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// AI-powered RQD recommendation button click handler
        /// </summary>
        private void btnRQD_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate that Rock Name is provided
                if (string.IsNullOrWhiteSpace(txtRockName.Text))
                {
                    MessageBox.Show(
                        "⚠️ Rock Name Required\n\n" +
                        "Please enter a rock or ore name before requesting AI recommendations.\n\n" +
                        "Examples: 'Granite', 'Copper Ore', 'Weathered Basalt', 'Gold-bearing Quartzite'",
                        "AI Recommendation - Rock Name Required",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    txtRockName.Focus();
                    return;
                }

                // Get AI recommendation
                var recommendation = RockPropertyAI.RecommendRQD(
                    txtRockName.Text,
                    txtRockType.Text,
                    txtAlias.Text);

                // Show detailed recommendation dialog
                string message =
                    $"🤖 AI-Powered RQD Recommendation\n\n" +
                    $"Rock/Ore: {txtRockName.Text}\n" +
                    $"Type: {txtRockType.Text ?? "Not specified"}\n\n" +
                    $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
                    $"Recommended RQD: {recommendation.value:F0}%\n\n" +
                    $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
                    $"AI Analysis:\n{recommendation.reasoning}\n\n" +
                    $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
                    $"Apply this recommendation to RQD field?";

                DialogResult result = MessageBox.Show(
                    message,
                    "AI RQD Recommendation",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information);

                if (result == DialogResult.Yes)
                {
                    txtRQD.Text = recommendation.value.ToString("F0");
                    txtRQD.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error generating AI recommendation:\n\n{ex.Message}",
                    "AI Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// AI-powered JRC recommendation button click handler
        /// </summary>
        private void btnJRC_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate that Rock Name is provided
                if (string.IsNullOrWhiteSpace(txtRockName.Text))
                {
                    MessageBox.Show(
                        "⚠️ Rock Name Required\n\n" +
                        "Please enter a rock or ore name before requesting AI recommendations.\n\n" +
                        "Examples: 'Granite', 'Copper Ore', 'Weathered Basalt', 'Gold-bearing Quartzite'",
                        "AI Recommendation - Rock Name Required",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    txtRockName.Focus();
                    return;
                }

                // Get AI recommendation
                var recommendation = RockPropertyAI.RecommendJRC(
                    txtRockName.Text,
                    txtRockType.Text,
                    txtAlias.Text);

                // Show detailed recommendation dialog
                string message =
                    $"🤖 AI-Powered JRC Recommendation\n\n" +
                    $"Rock/Ore: {txtRockName.Text}\n" +
                    $"Type: {txtRockType.Text ?? "Not specified"}\n\n" +
                    $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
                    $"Recommended JRC: {recommendation.value:F0}\n\n" +
                    $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
                    $"AI Analysis:\n{recommendation.reasoning}\n\n" +
                    $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
                    $"Note: JRC typically ranges from 0 (smooth) to 20 (very rough)\n\n" +
                    $"Apply this recommendation to JRC field?";

                DialogResult result = MessageBox.Show(
                    message,
                    "AI JRC Recommendation",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information);

                if (result == DialogResult.Yes)
                {
                    txtJRC.Text = recommendation.value.ToString("F0");
                    txtJRC.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error generating AI recommendation:\n\n{ex.Message}",
                    "AI Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Track whether we temporarily synthesized currentRecord from the form so we can
            // restore the original state afterwards (avoids leaving a stale non-null currentRecord
            // which would break new-record detection and duplicate checks).
            RockData previousRecord = currentRecord;
            bool synthesizedRecord = false;

            if (currentRecord == null)
            {
                // No saved record is loaded, but the form may hold properties the user wants to
                // export/print. If a Rock/Ore Name is present, build an export record from the form.
                if (!string.IsNullOrWhiteSpace(txtRockName.Text))
                {
                    currentRecord = GetRockDataFromForm();
                    synthesizedRecord = true;
                }
                else
                {
                    MessageBox.Show("No record loaded. Please load or create a record first.", "No Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            // Check if Excel is installed
            Type excelType = Type.GetTypeFromProgID("Excel.Application");
            if (excelType == null)
            {
                DialogResult result = MessageBox.Show(
                    "Microsoft Excel is not installed on this computer.\n\n" +
                    "Excel is required to use this export feature. Would you like to:\n" +
                    "- Install Microsoft Excel, or\n" +
                    "- Use an alternative export method?\n\n" +
                    "Click OK to learn more about Excel installation.",
                    "Excel Not Found",
                    MessageBoxButtons.OKCancel,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.OK)
                {
                    try
                    {
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("https://www.microsoft.com/en-us/microsoft-365/excel") { UseShellExecute = true });
                    }
                    catch { }
                }
                return;
            }

            try
            {
                bool excelAlreadyRunning = IsExcelRunning() || IsExcelProcessRunning();
                bool exportToCurrentWorkbook = false;
                string exportedFilePath = null;

                if (excelAlreadyRunning)
                {
                    DialogResult destinationChoice = MessageBox.Show(
                        "Excel appears to already be open.\n\n" +
                        "Do you want to save this export to the EXISTING open spreadsheet (as a new tab),\n" +
                        "or save to a NEW spreadsheet file?\n\n" +
                        "• Yes = Existing open spreadsheet (new tab)\n" +
                        "• No = New spreadsheet file\n" +
                        "• Cancel = Abort export",
                        "Export Destination",
                        MessageBoxButtons.YesNoCancel,
                        MessageBoxIcon.Question);

                    if (destinationChoice == DialogResult.Cancel)
                        return;

                    if (destinationChoice == DialogResult.Yes)
                    {
                        // Always target the currently open Excel instance.
                        // ExportToExcel will add a new worksheet/tab to the active workbook.
                        exportToCurrentWorkbook = true;
                        exportedFilePath = GetActiveWorkbookPath();
                    }
                    else
                    {
                        if (!TryGetNewExcelExportPath(out exportedFilePath))
                            return;
                    }
                }
                else
                {
                    if (!TryGetNewExcelExportPath(out exportedFilePath))
                        return;
                }

                bool fileExists = File.Exists(exportedFilePath);

                // If user selected a file path manually and it exists, confirm adding a new worksheet.
                if (fileExists && !exportToCurrentWorkbook)
                {
                    DialogResult addSheetResult = MessageBox.Show(
                        $"📄 File Already Exists\n\n" +
                        $"{Path.GetFileName(exportedFilePath)}\n\n" +
                        "Would you like to add a new worksheet to this file?\n\n" +
                        "• Click YES to add a new tab\n" +
                        "• Click NO to cancel and choose a different file",
                        "Add to Existing Workbook?",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (addSheetResult != DialogResult.Yes)
                        return;
                }

                // Show progress bar
                ShowProgressBar();

                // Export to selected destination.
                // keepExcelOpen=true only when user explicitly chose the current open workbook.
                bool workbookLeftOpen = ExportToExcel(exportedFilePath, exportToCurrentWorkbook);

                // Hide progress bar
                HideProgressBar();

                // Show appropriate success message
                if (workbookLeftOpen)
                {
                    string targetWorkbookName = string.IsNullOrWhiteSpace(exportedFilePath)
                        ? "Current Workbook"
                        : Path.GetFileName(exportedFilePath);

                    string message = exportToCurrentWorkbook
                        ? $"✅ New worksheet added successfully to the current workbook.\n\n{targetWorkbookName}"
                        : (fileExists
                            ? $"✅ New worksheet added successfully!\n\n{Path.GetFileName(exportedFilePath)}\n\nThe workbook is now active in Excel."
                            : $"✅ Data exported successfully!\n\n{Path.GetFileName(exportedFilePath)}\n\nThe workbook is now open in Excel.");

                    MessageBox.Show(message, "Export Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // Workbook was closed, ask to open
                    string message = fileExists
                        ? $"New worksheet added successfully to:\n{exportedFilePath}\n\nWould you like to open the Excel file now?"
                        : $"Data exported successfully to:\n{exportedFilePath}\n\nWould you like to open the Excel file now?";

                    if (MessageBox.Show(message, "Export Successful", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                    {
                        try
                        {
                            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(exportedFilePath) { UseShellExecute = true });
                        }
                        catch (Exception openEx)
                        {
                            MessageBox.Show($"Could not open the file:\n{openEx.Message}", "Open Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Check if this is a URL/OneDrive path issue
                if (ex is ArgumentException && ex.Message.Contains("web URL"))
                {
                    MessageBox.Show(ex.Message, "Invalid File Path", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show($"Error exporting to Excel:\n{ex.Message}", "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            finally
            {
                // Restore original currentRecord if it was only synthesized for this export.
                if (synthesizedRecord)
                {
                    currentRecord = previousRecord;
                }

                // Ensure progress bar is hidden and reset
                HideProgressBar();
            }
        }

        private bool TryGetNewExcelExportPath(out string exportedFilePath)
        {
            exportedFilePath = null;

            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Excel Workbook (*.xlsx)|*.xlsx|Excel 97-2003 Workbook (*.xls)|*.xls";
                saveFileDialog.FilterIndex = 1;
                saveFileDialog.FileName = $"{currentRecord?.RockName ?? "RockData"}_Export_{DateTime.Now:yyyyMMdd_HHmmss}";
                saveFileDialog.Title = "Export to Excel - Save to Local Machine";
                saveFileDialog.CheckFileExists = false;

                // Set initial directory to LOCAL Documents folder (NOT OneDrive)
                string documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                string exportFolder = Path.Combine(documentsPath, "RockOreExports");

                // Create the export folder if it doesn't exist
                try
                {
                    if (!Directory.Exists(exportFolder))
                    {
                        Directory.CreateDirectory(exportFolder);
                    }
                    saveFileDialog.InitialDirectory = exportFolder;
                }
                catch
                {
                    // If we can't create the folder, just use Documents
                    saveFileDialog.InitialDirectory = documentsPath;
                }

                if (saveFileDialog.ShowDialog() != DialogResult.OK)
                    return false;

                string selectedPath = saveFileDialog.FileName;

                // Validate that the path is not a URL (OneDrive/SharePoint)
                if (selectedPath.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                    selectedPath.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show(
                        "❌ Cannot Export to Cloud URL\n\n" +
                        "The selected location is a cloud URL and cannot be used for Excel export.\n\n" +
                        "Please save to a LOCAL folder instead:\n\n" +
                        "📁 Recommended locations:\n" +
                        "• Documents\\RockOreExports (default)\n" +
                        "• Desktop\n" +
                        "• Any local drive (C:\\, D:\\, etc.)",
                        "Cloud Path Not Supported",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return false;
                }

                exportedFilePath = selectedPath;
                return true;
            }
        }

        [System.Runtime.InteropServices.DllImport("ole32.dll")]
        private static extern int CLSIDFromProgID(
            [System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.LPWStr)] string lpszProgID,
            out Guid lpclsid);

        [System.Runtime.InteropServices.DllImport("oleaut32.dll", EntryPoint = "GetActiveObject", PreserveSig = true)]
        private static extern int GetActiveObjectNative(
            ref Guid rclsid,
            IntPtr pvReserved,
            [System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.IUnknown)] out object ppunk);

        /// <summary>
        /// .NET replacement for the removed Marshal.GetActiveObject: returns the running
        /// COM object registered under the given ProgID (e.g. "Excel.Application").
        /// </summary>
        private static object GetActiveObject(string progId)
        {
            int hr = CLSIDFromProgID(progId, out Guid clsid);
            if (hr < 0)
                System.Runtime.InteropServices.Marshal.ThrowExceptionForHR(hr);

            hr = GetActiveObjectNative(ref clsid, IntPtr.Zero, out object obj);
            if (hr < 0)
                System.Runtime.InteropServices.Marshal.ThrowExceptionForHR(hr);

            return obj;
        }

        /// <summary>
        /// Checks if Excel is currently running as a COM automation instance.
        /// </summary>
        private bool IsExcelRunning()
        {
            try
            {
                object excelApp = GetActiveObject("Excel.Application");
                if (excelApp != null)
                {
                    Marshal.ReleaseComObject(excelApp);
                    return true;
                }
            }
            catch
            {
                // Excel COM automation instance not available.
            }
            return false;
        }

        /// <summary>
        /// Checks if any Excel process is running.
        /// </summary>
        private bool IsExcelProcessRunning()
        {
            try
            {
                return System.Diagnostics.Process.GetProcessesByName("EXCEL").Length > 0;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Gets the path of the currently active workbook in Excel
        /// </summary>
        private string GetActiveWorkbookPath()
        {
            object excelApp = null;
            object activeWorkbook = null;

            try
            {
                excelApp = GetActiveObject("Excel.Application");
                if (excelApp == null)
                    return null;

                Type excelType = excelApp.GetType();

                // Get the active workbook
                activeWorkbook = excelType.InvokeMember("ActiveWorkbook", BindingFlags.GetProperty, null, excelApp, null);

                if (activeWorkbook == null)
                    return null;

                // Get the full path of the active workbook
                string path = (string)activeWorkbook.GetType().InvokeMember("FullName", BindingFlags.GetProperty, null, activeWorkbook, null);

                return path;
            }
            catch
            {
                return null;
            }
            finally
            {
                if (activeWorkbook != null)
                    Marshal.ReleaseComObject(activeWorkbook);
                if (excelApp != null)
                    Marshal.ReleaseComObject(excelApp);
            }
        }

        private bool ExportToExcel(string filePath, bool keepExcelOpen = false)
        {
            // Validate that the file path is not a URL (when a path is provided)
            if (!string.IsNullOrWhiteSpace(filePath) &&
                (filePath.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                 filePath.StartsWith("https://", StringComparison.OrdinalIgnoreCase)))
            {
                throw new ArgumentException(
                    "Cannot save Excel file to a web URL (OneDrive, SharePoint, etc.).\n\n" +
                    "The file path must be a local drive path or UNC network path.\n\n" +
                    "Please select a location on your local hard drive:\n" +
                    "• Documents folder: " + Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "\n" +
                    "• Desktop: " + Environment.GetFolderPath(Environment.SpecialFolder.Desktop) + "\n" +
                    "• Or any other local drive (C:\\, D:\\, etc.)\n\n" +
                    $"You provided: {filePath}",
                    nameof(filePath));
            }

            object excelApp = null;
            object workbook = null;
            object worksheet = null;
            bool workbookLeftOpen = false;
            bool useExistingInstance = false;
            bool fileExists = false; // Track if the file exists
            string currentStep = "Initializing";

            try
            {
                // Register a COM message filter so that calls rejected by a busy Excel
                // (RPC_E_CALL_REJECTED / RPC_E_SERVERCALL_RETRYLATER) are automatically retried
                // instead of throwing "Call was rejected by callee".
                MessageFilter.Register();

                // Initialize and show progress bar
                ShowProgressBar();

                // Update progress: Starting Excel
                currentStep = "Starting Excel";
                UpdateProgress(5, "Starting Excel...");

                // Create Excel application using late binding
                Type excelType = Type.GetTypeFromProgID("Excel.Application");
                if (excelType == null)
                {
                    throw new Exception("Microsoft Excel is not installed on this computer.");
                }

                currentStep = "Connecting to Excel";
                // Check if Excel is already running
                if (keepExcelOpen)
                {
                    // User explicitly chose the existing open Excel instance.
                    // Do not fall back to a new hidden instance.
                    try
                    {
                        currentStep = "Getting active Excel instance";
                        excelApp = GetActiveObject("Excel.Application");
                        useExistingInstance = true;
                        UpdateProgress(10, "Connecting to existing Excel...");

                        // Disable alerts to prevent save prompts
                        currentStep = "Disabling Excel alerts";
                        excelApp.GetType().InvokeMember("DisplayAlerts", BindingFlags.SetProperty, null, excelApp, new object[] { false });
                    }
                    catch (Exception ex)
                    {
                        throw new Exception("Could not connect to the existing open Excel instance. Please make sure Excel is open with a workbook, then try again.", ex);
                    }
                }
                else
                {
                    // Excel was not running, create a new instance
                    currentStep = "Creating new Excel instance";
                    excelApp = Activator.CreateInstance(excelType);
                    currentStep = "Setting Excel visibility (new instance)";
                    excelApp.GetType().InvokeMember("Visible", BindingFlags.SetProperty, null, excelApp, new object[] { false });
                    currentStep = "Setting Excel display alerts (new instance)";
                    excelApp.GetType().InvokeMember("DisplayAlerts", BindingFlags.SetProperty, null, excelApp, new object[] { false });
                }

                currentStep = "Getting workbooks collection";
                UpdateProgress(15, "Creating/Opening workbook...");

                // Get Workbooks collection
                object workbooks = excelApp.GetType().InvokeMember("Workbooks", BindingFlags.GetProperty, null, excelApp, null);

                // If we're using an existing Excel instance, use the active workbook
                if (useExistingInstance)
                {
                    currentStep = "Getting active workbook from Excel";

                    // Must use the currently active workbook when keepExcelOpen is true.
                    workbook = excelApp.GetType().InvokeMember("ActiveWorkbook", BindingFlags.GetProperty, null, excelApp, null);
                    if (workbook == null)
                    {
                        throw new Exception("No active workbook is open in Excel. Please open or activate a workbook in Excel, then try export again.");
                    }

                    UpdateProgress(20, "Using active workbook...");
                }
                else
                {
                    // Excel was not running, standard file handling
                    fileExists = File.Exists(filePath);
                    if (fileExists)
                    {
                        // Open existing workbook
                        currentStep = "Opening existing workbook";
                        UpdateProgress(20, "Opening existing workbook...");
                        workbook = workbooks.GetType().InvokeMember("Open", BindingFlags.InvokeMethod, null, workbooks, new object[] { filePath });
                    }
                    else
                    {
                        // Create new workbook
                        currentStep = "Creating new workbook";
                        workbook = workbooks.GetType().InvokeMember("Add", BindingFlags.InvokeMethod, null, workbooks, null);
                    }
                }

                currentStep = "Getting worksheets collection";
                UpdateProgress(25, "Setting up worksheet...");

                // Get worksheets collection from the workbook
                object worksheets = workbook.GetType().InvokeMember("Worksheets", BindingFlags.GetProperty, null, workbook, null);

                // IMPORTANT: Add a NEW worksheet (tab) to the SAME workbook
                // This creates a new tab in the existing workbook - does NOT overwrite existing tabs
                // Each export adds a new tab with a unique name (Granite, Basalt, Granite_1, etc.)
                currentStep = "Adding new worksheet";
                UpdateProgress(25, "Adding new worksheet tab...");
                worksheet = worksheets.GetType().InvokeMember("Add", BindingFlags.InvokeMethod, null, worksheets, null);

                // Generate unique worksheet name based on rock name
                currentStep = "Generating worksheet name";
                string baseSheetName = !string.IsNullOrEmpty(currentRecord.RockName) ? currentRecord.RockName : "Rock";
                // Sanitize sheet name (Excel has 31 char limit and doesn't allow certain characters)
                baseSheetName = SanitizeSheetName(baseSheetName);

                currentStep = "Getting unique worksheet name";
                string sheetName = GetUniqueSheetName(worksheets, baseSheetName);

                // Set worksheet name
                currentStep = "Setting worksheet name";
                UpdateProgress(30, $"Naming worksheet: {sheetName}...");
                worksheet.GetType().InvokeMember("Name", BindingFlags.SetProperty, null, worksheet, new object[] { sheetName });

                currentStep = "Preparing data";
                UpdateProgress(30, "Preparing data...");

                // Define all parameters with their values and units
                // Tuple<Parameter Name, Value, Units>
                var parameters = new List<Tuple<string, string, string>>
                {
                    // Rock/Ore Information
                    new Tuple<string, string, string>("Id", currentRecord.Id.ToString(), ""),
                    new Tuple<string, string, string>("Rock Name", currentRecord.RockName ?? "", ""),
                    new Tuple<string, string, string>("Alias", currentRecord.Alias ?? "", ""),
                    new Tuple<string, string, string>("Rock Type", currentRecord.RockType ?? "", ""),
                    new Tuple<string, string, string>("Info Source", currentRecord.InfoSource ?? "", ""),

                    // Geology and Structure
                    new Tuple<string, string, string>("Geology Density", FormatValue(currentRecord.GeologyDensity), "kg/m³"),
                    new Tuple<string, string, string>("RMR", FormatValue(currentRecord.RMR), ""),
                    new Tuple<string, string, string>("RQD", FormatValue(currentRecord.RQD), "%"),
                    new Tuple<string, string, string>("Specific Density", FormatValue(currentRecord.SpecificDensity), "mL/gm"),
                    new Tuple<string, string, string>("JRC", FormatValue(currentRecord.JRC), ""),
                    new Tuple<string, string, string>("Weight Strength (WS - 100)", FormatValue(currentRecord.WeightStrength), ""),
                    new Tuple<string, string, string>("Distance", FormatValue(currentRecord.Distance), "m"),
                    new Tuple<string, string, string>("Explosive Name", currentRecord.ExplosiveName ?? "", ""),
                    new Tuple<string, string, string>("Explosive Density", FormatValue(currentRecord.ExplosiveWeight), ""),

                    // Seismic Attenuation Parameters (from form, not in database)
                    new Tuple<string, string, string>("K Intercept", FormatValue(currentRecord.KIntercept), ""),
                    new Tuple<string, string, string>("m Slope", FormatValue(currentRecord.MSlope), ""),
                    new Tuple<string, string, string>("Detonation Velocity", txtDetonationVelocity.Text ?? "", "m/s"),

                    // Dynamic Characteristics
                    new Tuple<string, string, string>("Dynamic Young's Modulus", FormatValue(currentRecord.DynamicYoungsModulus), "GPa"),
                    new Tuple<string, string, string>("Dynamic Bulk Modulus", FormatValue(currentRecord.DynamicBulkModulus), "GPa"),
                    new Tuple<string, string, string>("Dynamic Shear Modulus", FormatValue(currentRecord.DynamicShearModulus), "GPa"),
                    new Tuple<string, string, string>("Dynamic Poisson's Ratio", FormatValue(currentRecord.DynamicPoissonsRatio), ""),
                    new Tuple<string, string, string>("Dynamic P-Wave Velocity", FormatValue(currentRecord.DynamicPWaveVelocity), "m/s"),
                    new Tuple<string, string, string>("Dynamic S-Wave Velocity", FormatValue(currentRecord.DynamicSWaveVelocity), "m/s"),
                    new Tuple<string, string, string>("Predicted PPV at Set Distance", FormatValue(currentRecord.PredictedPPV), "mm/s"),
                    new Tuple<string, string, string>("Fracture Index", FormatValue(currentRecord.FractureIndex), ""),

                    // Local Strengths
                    new Tuple<string, string, string>("Static Tensile", FormatValue(currentRecord.StaticTensile), "MPa"),
                    new Tuple<string, string, string>("Static Compressive", FormatValue(currentRecord.StaticCompressive), "MPa"),
                    new Tuple<string, string, string>("Dynamic Tensile", FormatValue(currentRecord.DynamicTensile), "MPa"),
                    new Tuple<string, string, string>("Dynamic Compressive", FormatValue(currentRecord.DynamicCompressive), "MPa"),
                    new Tuple<string, string, string>("In-Situ Tensile", FormatValue(currentRecord.InSituTensile), "MPa"),
                    new Tuple<string, string, string>("In-Situ Compressive", FormatValue(currentRecord.InSituCompressive), "MPa"),

                    // Calculate Wave Velocities Section (from form, not in database)
                    new Tuple<string, string, string>("Young's Modulus (Calc)", txtYoungsModulus.Text ?? "", "GPa"),
                    new Tuple<string, string, string>("Poisson's Ratio (Calc)", txtPoissonsRatio.Text ?? "", ""),
                    new Tuple<string, string, string>("Density (Calc)", txtDensity.Text ?? "", "kg/m³"),
                    new Tuple<string, string, string>("Distance", txtDistance.Text ?? "", "m"),

                    // Calculate Modulus from Wave Velocities Section (from form, not in database)
                    new Tuple<string, string, string>("P-Wave Velocity (Calc)", txtPWaveVelocity.Text ?? "", "m/s"),
                    new Tuple<string, string, string>("S-Wave Velocity (Calc)", txtSWaveVelocity.Text ?? "", "m/s"),
                    new Tuple<string, string, string>("Velocity Density (Calc)", txtVelocityDensity.Text ?? "", "kg/m³"),

                    // Timestamps
                    new Tuple<string, string, string>("Date Created", currentRecord.DateCreated.ToString("yyyy-MM-dd HH:mm:ss"), ""),
                    new Tuple<string, string, string>("Date Modified", currentRecord.DateModified.ToString("yyyy-MM-dd HH:mm:ss"), "")
                };

                currentStep = "Writing headers";
                UpdateProgress(40, "Writing headers...");

                // Get Cells object
                object cells = worksheet.GetType().InvokeMember("Cells", BindingFlags.GetProperty, null, worksheet, null);

                // Write headers (4 columns now: #, Parameter, Value, Units)
                SetCellValue(cells, 1, 1, "#");
                SetCellValue(cells, 1, 2, "Parameter");
                SetCellValue(cells, 1, 3, "Value");
                SetCellValue(cells, 1, 4, "Units");

                currentStep = "Formatting headers";
                UpdateProgress(45, "Formatting headers...");

                // Format header row - Set font to Aptos Display 11pt Bold Black
                object headerRange = GetRange(worksheet, 1, 1, 1, 4);
                object headerFont = headerRange.GetType().InvokeMember("Font", BindingFlags.GetProperty, null, headerRange, null);

                currentStep = "Setting header font name";
                headerFont.GetType().InvokeMember("Name", BindingFlags.SetProperty, null, headerFont, new object[] { "Aptos Display" });

                currentStep = "Setting header font size";
                headerFont.GetType().InvokeMember("Size", BindingFlags.SetProperty, null, headerFont, new object[] { 11.0 });

                currentStep = "Setting header font bold";
                headerFont.GetType().InvokeMember("Bold", BindingFlags.SetProperty, null, headerFont, new object[] { true });

                currentStep = "Setting header font color to black";
                headerFont.GetType().InvokeMember("Color", BindingFlags.SetProperty, null, headerFont, new object[] { System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.Black) });

                currentStep = "Setting header background color";
                object headerInterior = headerRange.GetType().InvokeMember("Interior", BindingFlags.GetProperty, null, headerRange, null);
                headerInterior.GetType().InvokeMember("Color", BindingFlags.SetProperty, null, headerInterior,
                    new object[] { System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.LightGray) });

                UpdateProgress(50, "Writing data...");

                // Write data with progress updates
                int row = 2;
                int totalParams = parameters.Count;
                for (int i = 0; i < parameters.Count; i++)
                {
                    SetCellValue(cells, row, 1, (i + 1).ToString()); // Numbering in column A
                    SetCellValue(cells, row, 2, parameters[i].Item1); // Parameter name in column B
                    SetCellValue(cells, row, 3, parameters[i].Item2); // Value in column C
                    SetCellValue(cells, row, 4, parameters[i].Item3); // Units in column D
                    row++;

                    // Update progress for data writing (50% to 75%)
                    if (i % 3 == 0) // Update every 3 rows to reduce overhead
                    {
                        int progress = 50 + (int)((i / (double)totalParams) * 25);
                        UpdateProgress(progress, $"Writing data ({i + 1}/{totalParams})...");
                    }
                }

                currentStep = "Auto-fitting columns";
                UpdateProgress(80, "Auto-fitting columns...");

                // Auto-fit columns (now 4 columns)
                object columns = worksheet.GetType().InvokeMember("Columns", BindingFlags.GetProperty, null, worksheet, null);
                for (int col = 1; col <= 4; col++)
                {
                    object column = columns.GetType().InvokeMember("Item", BindingFlags.GetProperty, null, columns, new object[] { col });
                    column.GetType().InvokeMember("AutoFit", BindingFlags.InvokeMethod, null, column, null);
                    Marshal.ReleaseComObject(column);
                }

                currentStep = "Formatting data cells";
                UpdateProgress(85, "Formatting parameters...");

                // Format all data cells (columns 1, 2, 3, and 4) with Aptos Display 11pt regular Black
                object allDataRange = GetRange(worksheet, 2, 1, row - 1, 4);
                object allDataFont = allDataRange.GetType().InvokeMember("Font", BindingFlags.GetProperty, null, allDataRange, null);

                currentStep = "Setting data font name";
                allDataFont.GetType().InvokeMember("Name", BindingFlags.SetProperty, null, allDataFont, new object[] { "Aptos Display" });

                currentStep = "Setting data font size";
                allDataFont.GetType().InvokeMember("Size", BindingFlags.SetProperty, null, allDataFont, new object[] { 11.0 });

                currentStep = "Setting data font to regular (not bold)";
                allDataFont.GetType().InvokeMember("Bold", BindingFlags.SetProperty, null, allDataFont, new object[] { false });

                currentStep = "Setting data font color to black";
                allDataFont.GetType().InvokeMember("Color", BindingFlags.SetProperty, null, allDataFont, new object[] { System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.Black) });

                Marshal.ReleaseComObject(allDataFont);
                Marshal.ReleaseComObject(allDataRange);

                currentStep = "Saving workbook";
                UpdateProgress(90, "Saving workbook...");

                // Save workbook - different approach based on scenario
                try
                {
                    // If using existing Excel instance, save when a path exists.
                    // If workbook is unsaved/new, leave it open with the new tab and let the user save manually.
                    if (useExistingInstance)
                    {
                        object pathProperty = workbook.GetType().InvokeMember("Path", BindingFlags.GetProperty, null, workbook, null);
                        string workbookPath = pathProperty as string;

                        if (!string.IsNullOrWhiteSpace(workbookPath))
                        {
                            currentStep = "Saving to existing workbook";
                            workbook.GetType().InvokeMember("Save", BindingFlags.InvokeMethod, null, workbook, null);
                        }
                    }
                    else
                    {
                        // Check if the workbook has been saved before (has a path)
                        object savedProperty = workbook.GetType().InvokeMember("Saved", BindingFlags.GetProperty, null, workbook, null);
                        object pathProperty = workbook.GetType().InvokeMember("Path", BindingFlags.GetProperty, null, workbook, null);
                        string workbookPath = pathProperty as string;

                        // If workbook has a path and it matches our target, just Save
                        if (!string.IsNullOrEmpty(workbookPath) && workbookPath.Equals(System.IO.Path.GetDirectoryName(filePath), StringComparison.OrdinalIgnoreCase))
                        {
                            currentStep = "Saving existing workbook";
                            workbook.GetType().InvokeMember("Save", BindingFlags.InvokeMethod, null, workbook, null);
                        }
                        else
                        {
                            // Use SaveAs for new workbooks or different paths
                            currentStep = "SaveAs new workbook";

                            // Check if target file exists and delete it if so (to avoid prompts)
                            if (File.Exists(filePath))
                            {
                                currentStep = "Deleting existing file";
                                File.Delete(filePath);
                            }

                            // Determine file format based on extension
                            int xlFileFormat = filePath.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase) ? 51 : 56; // 51 = xlsx, 56 = xls

                            // Use simpler SaveAs call
                            workbook.GetType().InvokeMember("SaveAs", BindingFlags.InvokeMethod, null, workbook, new object[] { filePath, xlFileFormat });
                        }
                    }
                }
                catch (Exception saveEx)
                {
                    // For existing open Excel workbooks, the export is already written to a new tab.
                    // If save fails (for example, unsaved/readonly workbook), keep Excel open and let
                    // the user save manually from Excel instead of forcing a SaveAs with a null path.
                    if (useExistingInstance)
                    {
                        currentStep = "Save failed for existing workbook; leaving workbook open";
                        System.Diagnostics.Debug.WriteLine($"=== Excel Save warning (existing workbook): {saveEx.Message} ===");
                    }
                    else
                    {
                        currentStep = "Save failed - attempting alternative method";

                        // Alternative: Try simple SaveAs without file format parameter
                        try
                        {
                            if (string.IsNullOrWhiteSpace(filePath))
                                throw new Exception("No file path was provided for SaveAs.");

                            if (File.Exists(filePath))
                            {
                                File.Delete(filePath);
                            }
                            workbook.GetType().InvokeMember("SaveAs", BindingFlags.InvokeMethod, null, workbook, new object[] { filePath });
                        }
                        catch
                        {
                            // Re-throw the original exception with more context
                            throw new Exception($"Failed to save workbook. Original error: {saveEx.Message}\nFile path: {filePath}", saveEx);
                        }
                    }
                }

                currentStep = "Finalizing";
                UpdateProgress(95, "Finalizing...");

                // Handle workbook visibility and cleanup based on whether we're using an existing instance
                if (useExistingInstance)
                {
                    // Using existing Excel instance - re-enable alerts and make visible
                    currentStep = "Re-enabling Excel alerts";
                    excelApp.GetType().InvokeMember("DisplayAlerts", BindingFlags.SetProperty, null, excelApp, new object[] { true });

                    currentStep = "Setting Excel visible";
                    excelApp.GetType().InvokeMember("Visible", BindingFlags.SetProperty, null, excelApp, new object[] { true });

                    currentStep = "Activating workbook";
                    workbook.GetType().InvokeMember("Activate", BindingFlags.InvokeMethod, null, workbook, null);
                    workbookLeftOpen = true;
                    UpdateProgress(100, "Export complete!");
                }
                else
                {
                    // Excel was not running or user chose file dialog - close everything
                    currentStep = "Closing workbook";
                    workbook.GetType().InvokeMember("Close", BindingFlags.InvokeMethod, null, workbook, new object[] { false }); // false = don't save changes (already saved)

                    currentStep = "Quitting Excel";
                    excelApp.GetType().InvokeMember("Quit", BindingFlags.InvokeMethod, null, excelApp, null);
                    UpdateProgress(100, "Export complete!");
                }

                Marshal.ReleaseComObject(headerFont);
                Marshal.ReleaseComObject(headerInterior);
                Marshal.ReleaseComObject(headerRange);
                Marshal.ReleaseComObject(cells);
                Marshal.ReleaseComObject(columns);

                return workbookLeftOpen;
            }
            catch (Exception ex)
            {
                // Provide more detailed error information including inner exception
                string errorMessage = $"Error during '{currentStep}': {ex.Message}";

                // Check for inner exception (common with COM interop)
                if (ex.InnerException != null)
                {
                    errorMessage += $"\n\nInner Exception: {ex.InnerException.Message}";

                    // Check for deeper nested exceptions
                    if (ex.InnerException.InnerException != null)
                    {
                        errorMessage += $"\n\nNested Exception: {ex.InnerException.InnerException.Message}";
                    }
                }

                // Include stack trace for debugging
#if DEBUG
                errorMessage += $"\n\nStack Trace:\n{ex.StackTrace}";
#endif

                throw new Exception(errorMessage, ex);
            }
            finally
            {
                // Release COM objects - but don't release excelApp if we're using an existing instance
                if (worksheet != null) Marshal.ReleaseComObject(worksheet);
                if (workbook != null && !workbookLeftOpen) Marshal.ReleaseComObject(workbook);
                if (excelApp != null && !useExistingInstance) Marshal.ReleaseComObject(excelApp);

                GC.Collect();
                GC.WaitForPendingFinalizers();

                // Revoke the COM message filter now that automation is complete.
                MessageFilter.Revoke();
            }
        }

        private void ShowProgressBar()
        {

            if (progressBarSave == null || progressBarSave.IsDisposed)
                return;

            void show()
            {
                progressBarSave.Minimum = 0;
                progressBarSave.Maximum = 100;
                progressBarSave.Value = 0;
                progressBarSave.Visible = true;
                progressBarSave.BringToFront();
                progressBarSave.Refresh();
            }

            if (progressBarSave.InvokeRequired)
            {
                progressBarSave.BeginInvoke((System.Windows.Forms.MethodInvoker)show);
            }
            else
            {
                show();
            }
        }

        private void HideProgressBar()
        {

            if (progressBarSave == null || progressBarSave.IsDisposed)
                return;

            void hide()
            {
                progressBarSave.Minimum = 0;
                progressBarSave.Maximum = 100;
                progressBarSave.Value = 0;
                progressBarSave.Visible = false;
                progressBarSave.Refresh();
            }

            if (progressBarSave.InvokeRequired)
            {
                progressBarSave.BeginInvoke((System.Windows.Forms.MethodInvoker)hide);
            }
            else
            {
                hide();
            }
        }

        private void SetProgress(int percent)
        {

            if (progressBarSave == null || progressBarSave.IsDisposed)
                return;

            void update()
            {
                int clampedPercent = Math.Max(progressBarSave.Minimum, Math.Min(progressBarSave.Maximum, percent));

                if (!progressBarSave.Visible)
                {
                    progressBarSave.Visible = true;
                }

                progressBarSave.Value = clampedPercent;
                progressBarSave.Refresh();

                if (clampedPercent >= progressBarSave.Maximum)
                {
                    progressBarSave.Minimum = 0;
                    progressBarSave.Maximum = 100;
                    progressBarSave.Value = 0;
                    progressBarSave.Visible = false;
                    progressBarSave.Refresh();
                }
            }

            if (progressBarSave.InvokeRequired)
            {
                progressBarSave.BeginInvoke((System.Windows.Forms.MethodInvoker)update);
            }
            else
            {
                update();
            }
        }

        private void UpdateProgress(int value, string status = "")
        {
            SetProgress(value);
            Application.DoEvents(); // Allow UI to update
        }

        private void SetCellValue(object cells, int row, int col, string value)
        {
            object cell = cells.GetType().InvokeMember("Item", BindingFlags.GetProperty, null, cells, new object[] { row, col });
            cell.GetType().InvokeMember("Value", BindingFlags.SetProperty, null, cell, new object[] { value });
            Marshal.ReleaseComObject(cell);
        }

        private object GetRange(object worksheet, int row1, int col1, int row2, int col2)
        {
            object cells = worksheet.GetType().InvokeMember("Cells", BindingFlags.GetProperty, null, worksheet, null);
            object startCell = cells.GetType().InvokeMember("Item", BindingFlags.GetProperty, null, cells, new object[] { row1, col1 });
            object endCell = cells.GetType().InvokeMember("Item", BindingFlags.GetProperty, null, cells, new object[] { row2, col2 });

            object range = worksheet.GetType().InvokeMember("Range", BindingFlags.GetProperty, null, worksheet, new object[] { startCell, endCell });

            Marshal.ReleaseComObject(startCell);
            Marshal.ReleaseComObject(endCell);
            Marshal.ReleaseComObject(cells);

            return range;
        }

        private string FormatValue(double? value)
        {
            return value.HasValue ? value.Value.ToString("F4") : "";
        }

        /// <summary>
        /// Sanitizes a sheet name to comply with Excel naming rules
        /// </summary>
        private string SanitizeSheetName(string name)
        {
            if (string.IsNullOrEmpty(name))
                return "Sheet";

            // Excel doesn't allow these characters in sheet names: \ / ? * [ ]
            char[] invalidChars = new char[] { '\\', '/', '?', '*', '[', ']', ':' };
            foreach (char c in invalidChars)
            {
                name = name.Replace(c, '_');
            }

            // Excel has a 31 character limit for sheet names
            if (name.Length > 31)
                name = name.Substring(0, 31);

            return name;
        }

        /// <summary>
        /// Gets a unique sheet name by appending a number if the name already exists
        /// </summary>
        private string GetUniqueSheetName(object worksheets, string baseName)
        {
            try
            {
                int sheetCount = (int)worksheets.GetType().InvokeMember("Count", BindingFlags.GetProperty, null, worksheets, null);
                string uniqueName = baseName;
                int counter = 1;

                // Check if sheet name already exists
                bool nameExists = true;
                while (nameExists)
                {
                    nameExists = false;
                    for (int i = 1; i <= sheetCount; i++)
                    {
                        object sheet = null;
                        try
                        {
                            sheet = worksheets.GetType().InvokeMember("Item", BindingFlags.GetProperty, null, worksheets, new object[] { i });
                            string existingName = (string)sheet.GetType().InvokeMember("Name", BindingFlags.GetProperty, null, sheet, null);

                            if (existingName.Equals(uniqueName, StringComparison.OrdinalIgnoreCase))
                            {
                                nameExists = true;
                                // Append counter to make it unique, ensuring we stay within 31 char limit
                                string suffix = $"_{counter}";
                                int maxBaseLength = 31 - suffix.Length;
                                uniqueName = baseName.Substring(0, Math.Min(baseName.Length, maxBaseLength)) + suffix;
                                counter++;
                                break;
                            }
                        }
                        finally
                        {
                            if (sheet != null)
                                Marshal.ReleaseComObject(sheet);
                        }
                    }
                }

                return uniqueName;
            }
            catch
            {
                // If there's any error, just return the base name with a timestamp
                return baseName + "_" + DateTime.Now.ToString("HHmmss");
            }
        }

        /// <summary>
        /// Opens the built-in help documentation form when the Help button is clicked
        /// Displays all help content in a searchable, topic-organized interface
        /// </summary>
        private void btnHelp_Click(object sender, EventArgs e)
        {
            try
            {
                // Open the new built-in help form (Form3)
                using (Form3 helpForm = new Form3())
                {
                    helpForm.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"❌ Error Opening Help Documentation\n\n" +
                    $"Error: {ex.Message}\n\n" +
                    $"Please ensure help documentation files are available:\n" +
                    "  • Help_1.md (complete consolidated guide)\n" +
                    "  • Help_0.md (solution overview)",
                    "Help Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void txtInSituCompressive_TextChanged(object sender, EventArgs e)
        {
        }

        private void txtInSituTensile_TextChanged(object sender, EventArgs e)
        {
        }

        private void lblStaticTensile_Click(object sender, EventArgs e)
        {

        }

        private async void btnAIRockOreType_Click(object sender, EventArgs e)
        {
            try
            {
                ShowProgressBar();
                SetProgress(10);
                // Get the rock name from the txtRockName textbox
                string rockName = txtRockName.Text.Trim();

                // Create and show Form2
                using (Form2 form2 = new Form2(rockName))
                {
                    SetProgress(30);
                    if (form2.ShowDialog(this) == DialogResult.OK)
                    {
                        // Get the selected rock and range
                        RockPropertyData selectedRock = form2.SelectedRock;
                        string selectedRange = form2.SelectedRange;

                        if (selectedRock != null)
                        {
                            SetProgress(60);
                            // Populate the rock name if it was empty
                            if (string.IsNullOrWhiteSpace(txtRockName.Text))
                            {
                                txtRockName.Text = selectedRock.RockName;
                            }

                            // Populate rock type and alias
                            txtRockType.Text = selectedRock.RockType;
                            if (!string.IsNullOrWhiteSpace(selectedRock.Alias))
                            {
                                txtAlias.Text = selectedRock.Alias;
                            }

                            await PopulateInformationSourceAsync(selectedRock.RockName, selectedRock.InfoSource).ConfigureAwait(true);

                            // Get values based on selected range
                            double pWaveVel = GetValueByRange(selectedRock.PWaveVelocity, selectedRange);
                            double sWaveVel = GetValueByRange(selectedRock.SWaveVelocity, selectedRange);
                            double density = GetValueByRange(selectedRock.Density, selectedRange);
                            double staticTensile = GetValueByRange(selectedRock.StaticTensile, selectedRange);
                            double staticCompressive = GetValueByRange(selectedRock.StaticCompressive, selectedRange);
                            double dynTensile = GetValueByRange(selectedRock.DynamicTensile, selectedRange);
                            double dynCompressive = GetValueByRange(selectedRock.DynamicCompressive, selectedRange);

                            // Calculate Young's Modulus and Poisson's Ratio from wave velocities
                            // E = ρ * Vs² * (3Vp² - 4Vs²) / (Vp² - Vs²)
                            // ν = (Vp² - 2Vs²) / (2(Vp² - Vs²))

                            double vp2 = pWaveVel * pWaveVel;
                            double vs2 = sWaveVel * sWaveVel;
                            double rho = density;

                            // Calculate Poisson's Ratio
                            double poissonsRatio = (vp2 - 2 * vs2) / (2 * (vp2 - vs2));

                            // Calculate Young's Modulus (in GPa)
                            // Formula gives Pa, convert to GPa by dividing by 10^9
                            // E (Pa) = ρ (kg/m³) * Vs² (m²/s²) * (3Vp² - 4Vs²) / (Vp² - Vs²)
                            // E (GPa) = E (Pa) / 1,000,000,000
                            double youngsModulus = (rho * vs2 * (3 * vp2 - 4 * vs2)) / (vp2 - vs2) / 1000000000.0;

                            System.Diagnostics.Debug.WriteLine($"=== btnAIRockOreType - Populating fields for {selectedRock.RockName} ===");
                            System.Diagnostics.Debug.WriteLine($"Range: {selectedRange}, Density: {density:F2} kg/m³");

                            // Populate the form fields - Use isUpdatingDensity flag to prevent circular updates
                            isUpdatingDensity = true;
                            txtGeologyDensity.Text = density.ToString("F2");
                            txtDensity.Text = density.ToString("F2");
                            txtVelocityDensity.Text = density.ToString("F2");
                            isUpdatingDensity = false;

                            // Manually calculate Specific Volume since isUpdatingDensity flag blocks the TextChanged handler
                            try
                            {
                                double specificVolume = CalculateSpecificVolume(density);
                                txtSpecificVolume.Text = specificVolume.ToString("F6");
                                System.Diagnostics.Debug.WriteLine($"Specific Volume calculated: {specificVolume:F6} mL/g");
                            }
                            catch (ArgumentException ex)
                            {
                                txtSpecificVolume.Clear();
                                System.Diagnostics.Debug.WriteLine($"Failed to calculate Specific Volume: {ex.Message}");
                            }

                            txtDynamicPWaveVelocity.Text = pWaveVel.ToString("F2");
                            txtDynamicSWaveVelocity.Text = sWaveVel.ToString("F2");
                            txtStaticTensile.Text = staticTensile.ToString("F2");
                            txtStaticCompressive.Text = staticCompressive.ToString("F2");
                            txtDynamicTensile.Text = dynTensile.ToString("F2");
                            txtDynamicCompressive.Text = dynCompressive.ToString("F2");

                            // Populate the calculation inputs
                            txtYoungsModulus.Text = youngsModulus.ToString("F2");
                            txtPoissonsRatio.Text = poissonsRatio.ToString("F4");

                            // Also populate velocity-based calculation inputs
                            txtPWaveVelocity.Text = pWaveVel.ToString("F2");
                            txtSWaveVelocity.Text = sWaveVel.ToString("F2");

                            // Populate RMR, RQD, and JRC with values from the rock database
                            double rmr = GetValueByRange(selectedRock.RMR, selectedRange);
                            double rqd = GetValueByRange(selectedRock.RQD, selectedRange);
                            double jrc = GetValueByRange(selectedRock.JRC, selectedRange);

                            txtRMR.Text = rmr.ToString("F0");
                            txtRQD.Text = rqd.ToString("F0");
                            txtJRC.Text = jrc.ToString("F0");

                            // Populate seismic attenuation constants K and m
                            double kIntercept = GetValueByRange(selectedRock.KIntercept, selectedRange);
                            double mSlope = GetValueByRange(selectedRock.MSlope, selectedRange);

                            txtKIntercept.Text = kIntercept.ToString("F1");
                            txtmSlope.Text = mSlope.ToString("F2");
                            SetProgress(90);

                            System.Diagnostics.Debug.WriteLine($"=== btnAIRockOreType - txtGeologyDensity populated: {txtGeologyDensity.Text} ===");
                            System.Diagnostics.Debug.WriteLine($"=== btnAIRockOreType - RMR: {rmr:F0}, RQD: {rqd:F0}, JRC: {jrc:F0} ===");
                            System.Diagnostics.Debug.WriteLine($"=== btnAIRockOreType - K: {kIntercept:F1}, m: {mSlope:F2} ===");

                            // Show success message
                            SetProgress(100);
                            HideProgressBar();
                            MessageBox.Show(
                                $"Properties loaded for {selectedRock.RockName}\n\n" +
                                $"Range: {selectedRange}\n" +
                                $"Bulk Density: {density:F2} kg/m³\n" +
                                $"Young's Modulus: {youngsModulus:F2} GPa\n" +
                                $"Poisson's Ratio: {poissonsRatio:F4}\n" +
                                $"P-Wave Velocity: {pWaveVel:F2} m/s\n" +
                                $"S-Wave Velocity: {sWaveVel:F2} m/s\n" +
                                $"RMR: {rmr:F0}\n" +
                                $"RQD: {rqd:F0}\n" +
                                $"JRC: {jrc:F0}\n" +
                                $"K Intercept: {kIntercept:F1}\n" +
                                $"m Slope: {mSlope:F2}",
                                "Properties Loaded",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                        }
                    }
                            isLoadingRecord = false;
                            unsavedChangesDirty = false;
                            baselineRecord = GetRockDataFromForm();
                            if (currentRecord != null)
                            {
                                baselineRecord.Id = currentRecord.Id;
                                baselineRecord.DateCreated = currentRecord.DateCreated;
                                baselineRecord.DateModified = currentRecord.DateModified;
                            }
                    }
                    HideProgressBar();
                }
                catch (Exception ex)
            {
                HideProgressBar();
                MessageBox.Show(
                    $"Error opening properties range selector:\n\n{ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void btnAIExplosiveType_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                ShowProgressBar();
                SetProgress(10);

                string currentExplosiveName = (txtExplosiveName.Text ?? string.Empty).Trim();
                var service = CreateOpenAIRockService();

                SetProgress(25);
                List<ExplosivePropertyData> candidates = await BuildExplosiveSelectionDataAsync(service, currentExplosiveName).ConfigureAwait(true);

                if (candidates == null || candidates.Count == 0)
                {
                    MessageBox.Show(
                        "No explosive tradenames are available yet. Enter a tradename and try again.",
                        "No Explosives Available",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                SetProgress(45);
                using (var selector = new FormExplosiveSelection(currentExplosiveName, candidates))
                {
                    if (selector.ShowDialog(this) != DialogResult.OK || selector.SelectedExplosive == null)
                        return;

                    ExplosivePropertyData selected = selector.SelectedExplosive;

                    bool needsEnrichment = !selected.DensityOfExplosive.HasValue ||
                                           !selected.DetonationVelocity.HasValue ||
                                           !selected.WeightStrength.HasValue;

                    if (needsEnrichment)
                    {
                        SetProgress(70);
                        ExplosivePropertyData aiExplosive = await service.GetExplosivePropertiesAsync(selected.TradeName).ConfigureAwait(true);
                        if (aiExplosive != null)
                        {
                            selected = new ExplosivePropertyData
                            {
                                TradeName = string.IsNullOrWhiteSpace(aiExplosive.TradeName) ? selected.TradeName : aiExplosive.TradeName,
                                Source = aiExplosive.Source ?? selected.Source,
                                DensityOfExplosive = aiExplosive.DensityOfExplosive ?? selected.DensityOfExplosive,
                                DetonationVelocity = aiExplosive.DetonationVelocity ?? selected.DetonationVelocity,
                                WeightStrength = aiExplosive.WeightStrength ?? selected.WeightStrength
                            };
                        }
                    }

                    ApplyExplosiveProperties(selected, selector.SelectedRange);
                }

                SetProgress(100);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error opening explosive properties selector:\n\n{ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                HideProgressBar();
                Cursor = Cursors.Default;
            }
        }

        private async Task<List<ExplosivePropertyData>> BuildExplosiveSelectionDataAsync(OpenAIRockService service, string currentExplosiveName)
        {
            var candidates = new List<ExplosivePropertyData>();

            var localRecords = dbHelper?.GetAllRockData() ?? new List<RockData>();
            var localCandidates = localRecords
                .Where(r => !string.IsNullOrWhiteSpace(r?.ExplosiveName))
                .GroupBy(r => r.ExplosiveName.Trim(), StringComparer.OrdinalIgnoreCase)
                .Select(g => g
                    .OrderByDescending(r => r.DateModified)
                    .ThenByDescending(r => r.DateCreated)
                    .First())
                .Select(r => new ExplosivePropertyData
                {
                    TradeName = r.ExplosiveName.Trim().ToUpperInvariant(),
                    Source = "LOCAL DATABASE",
                    ProductForm = "UNKNOWN",
                    DensityOfExplosive = r.ExplosiveWeight,
                    WeightStrength = r.WeightStrength,
                    DetonationVelocity = null
                })
                .ToList();

            candidates.AddRange(localCandidates);

            var catalogCandidates = dbHelper?.GetExplosiveCatalogItems()
                .Select(item => new ExplosivePropertyData
                {
                    TradeName = item.TradeName?.Trim().ToUpperInvariant(),
                    Manufacturer = item.Manufacturer,
                    ExplosiveType = item.ExplosiveType,
                    ProductForm = string.IsNullOrWhiteSpace(item.ProductForm) ? "UNKNOWN" : item.ProductForm.Trim().ToUpperInvariant(),
                    Source = string.IsNullOrWhiteSpace(item.Source) ? "GLOBAL EXPLOSIVES CATALOG" : item.Source,
                    DensityOfExplosive = item.DensityOfExplosive,
                    DetonationVelocity = item.DetonationVelocity,
                    WeightStrength = item.WeightStrength
                })
                .Where(item => !string.IsNullOrWhiteSpace(item.TradeName))
                .ToList() ?? new List<ExplosivePropertyData>();

            candidates.AddRange(catalogCandidates);

            if (aiExplosiveTradeNames == null || aiExplosiveTradeNames.Length == 0)
            {
                try
                {
                    List<string> aiNames = await service.GetExplosiveTradeNamesAsync().ConfigureAwait(true);
                    if (aiNames != null)
                    {
                        aiExplosiveTradeNames = aiNames
                            .Where(name => !string.IsNullOrWhiteSpace(name))
                            .Select(name => name.Trim().ToUpperInvariant())
                            .Distinct(StringComparer.OrdinalIgnoreCase)
                            .OrderBy(name => name, StringComparer.OrdinalIgnoreCase)
                            .ToArray();
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"=== OpenAI explosive tradename fetch failed: {ex.Message} ===");
                }
            }

            candidates.AddRange((aiExplosiveTradeNames ?? Array.Empty<string>())
                .Where(name => !string.IsNullOrWhiteSpace(name))
                .Select(name => new ExplosivePropertyData
                {
                    TradeName = name.Trim().ToUpperInvariant(),
                    Source = "OPENAI CATALOG",
                    ProductForm = "UNKNOWN"
                }));

            if (!string.IsNullOrWhiteSpace(currentExplosiveName))
            {
                candidates.Add(new ExplosivePropertyData
                {
                    TradeName = currentExplosiveName.Trim().ToUpperInvariant(),
                    Source = "CURRENT ENTRY",
                    ProductForm = "UNKNOWN",
                    DensityOfExplosive = double.TryParse(txtExplosiveDensity.Text, out double density) ? density : (double?)null,
                    DetonationVelocity = double.TryParse(txtDetonationVelocity.Text, out double velocity) ? velocity : (double?)null,
                    WeightStrength = double.TryParse(txtWeightStrength.Text, out double ws) ? ws : (double?)null
                });
            }

            var merged = candidates
                .Where(c => !string.IsNullOrWhiteSpace(c.TradeName))
                .GroupBy(c => c.TradeName.Trim(), StringComparer.OrdinalIgnoreCase)
                .Select(group =>
                {
                    ExplosivePropertyData best = group
                        .OrderByDescending(GetExplosiveDataScore)
                        .ThenBy(c => c.Source)
                        .First();

                    foreach (var candidate in group)
                    {
                        if (!best.DensityOfExplosive.HasValue && candidate.DensityOfExplosive.HasValue)
                            best.DensityOfExplosive = candidate.DensityOfExplosive;

                        if (!best.DetonationVelocity.HasValue && candidate.DetonationVelocity.HasValue)
                            best.DetonationVelocity = candidate.DetonationVelocity;

                        if (!best.WeightStrength.HasValue && candidate.WeightStrength.HasValue)
                            best.WeightStrength = candidate.WeightStrength;
                    }

                    best.TradeName = best.TradeName.Trim().ToUpperInvariant();
                    best.ProductForm = string.IsNullOrWhiteSpace(best.ProductForm)
                        ? "UNKNOWN"
                        : best.ProductForm.Trim().ToUpperInvariant();
                    return best;
                })
                .OrderBy(c => c.TradeName, StringComparer.OrdinalIgnoreCase)
                .ToList();

            return merged;
        }

        private static int GetExplosiveDataScore(ExplosivePropertyData explosive)
        {
            if (explosive == null)
                return 0;

            int score = 0;
            if (explosive.DensityOfExplosive.HasValue && explosive.DensityOfExplosive.Value > 0) score++;
            if (explosive.DetonationVelocity.HasValue && explosive.DetonationVelocity.Value > 0) score++;
            if (explosive.WeightStrength.HasValue && explosive.WeightStrength.Value > 0) score++;
            return score;
        }

        private void ApplyExplosiveProperties(ExplosivePropertyData explosive, string selectedRange)
        {
            if (explosive == null)
                return;

            bool previousLoading = isLoadingRecord;
            isLoadingRecord = true;
            try
            {
                txtExplosiveName.Text = (explosive.TradeName ?? string.Empty).Trim().ToUpperInvariant();

                if (explosive.DensityOfExplosive.HasValue)
                    txtExplosiveDensity.Text = explosive.DensityOfExplosive.Value.ToString("F2");

                if (explosive.DetonationVelocity.HasValue)
                    txtDetonationVelocity.Text = explosive.DetonationVelocity.Value.ToString("F0");

                if (explosive.WeightStrength.HasValue)
                    txtWeightStrength.Text = explosive.WeightStrength.Value.ToString("F2");
            }
            finally
            {
                isLoadingRecord = previousLoading;
            }

            if (!string.IsNullOrWhiteSpace(explosive.TradeName))
            {
                aiExplosiveTradeNames = (aiExplosiveTradeNames ?? Array.Empty<string>())
                    .Concat(new[] { explosive.TradeName.Trim().ToUpperInvariant() })
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .OrderBy(name => name, StringComparer.OrdinalIgnoreCase)
                    .ToArray();

                PopulateExplosiveNameComboBox(dbHelper?.GetAllRockData() ?? new List<RockData>());
            }

            TryCalculateImpedanceValue();

            MessageBox.Show(
                $"Explosive properties loaded for {txtExplosiveName.Text}.\n\n" +
                $"Range: {(string.IsNullOrWhiteSpace(selectedRange) ? "TYPICAL" : selectedRange)}\n" +
                $"Density: {txtExplosiveDensity.Text}\n" +
                $"Detonation Velocity: {txtDetonationVelocity.Text}\n" +
                $"Weight Strength: {txtWeightStrength.Text}",
                "Explosive Properties Loaded",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private double GetValueByRange(Range range, string selectedRange)
        {
            if (range == null)
                return 0.0;

            switch (selectedRange)
            {
                case "MIN":
                    return range.Min;
                case "MAX":
                    return range.Max;
                case "TYPICAL":
                default:
                    return range.Typical;
            }
        }

        /// <summary>
        /// Event handler for when rock name is entered - populates RMR, RQD, and JRC from database
        /// </summary>
        private void TxtRockName_EditValueChanged(object sender, EventArgs e)
        {
            // Skip if loading a record or if field is empty
            if (isLoadingRecord || string.IsNullOrWhiteSpace(txtRockName.Text))
            {
                return;
            }

            try
            {
                string rockName = txtRockName.Text.Trim().ToUpper();

                // Propagate the rock/ore name to the Saved Records combobox.
                PropagateRockNameToSavedRecords(txtRockName.Text.Trim());

                // Search for the rock in the database
                var rockData = rockPropsDb.GetByName(rockName);

                if (rockData != null)
                {
                    // Populate RMR, RQD, and JRC with typical values if they exist
                    if (rockData.RMR != null)
                    {
                        txtRMR.Text = rockData.RMR.Typical.ToString("F0");
                    }
                    else
                    {
                        // Generate default values based on category if not in database
                        txtRMR.Text = GetDefaultRMR(rockData.Category).ToString("F0");
                    }

                    if (rockData.RQD != null)
                    {
                        txtRQD.Text = rockData.RQD.Typical.ToString("F0");
                    }
                    else
                    {
                        txtRQD.Text = GetDefaultRQD(rockData.Category).ToString("F0");
                    }

                    if (rockData.JRC != null)
                    {
                        txtJRC.Text = rockData.JRC.Typical.ToString("F0");
                    }
                    else
                    {
                        txtJRC.Text = GetDefaultJRC(rockData.Category).ToString("F0");
                    }

                    // Populate seismic attenuation constants K and m
                    if (rockData.KIntercept != null)
                    {
                        txtKIntercept.Text = rockData.KIntercept.Typical.ToString("F1");
                    }
                    else
                    {
                        txtKIntercept.Text = GetDefaultKIntercept(rockData.Category).ToString("F1");
                    }

                    if (rockData.MSlope != null)
                    {
                        txtmSlope.Text = rockData.MSlope.Typical.ToString("F2");
                    }
                    else
                    {
                        txtmSlope.Text = GetDefaultMSlope(rockData.Category).ToString("F2");
                    }

                    // Optionally populate other fields like rock type and alias
                    if (string.IsNullOrWhiteSpace(txtRockType.Text))
                    {
                        txtRockType.Text = rockData.RockType;
                    }

                    if (string.IsNullOrWhiteSpace(txtAlias.Text) && !string.IsNullOrEmpty(rockData.Alias))
                    {
                        txtAlias.Text = rockData.Alias;
                    }

                    unsavedChangesDirty = false;
                    baselineRecord = GetRockDataFromForm();
                    if (currentRecord != null)
                    {
                        baselineRecord.Id = currentRecord.Id;
                        baselineRecord.DateCreated = currentRecord.DateCreated;
                        baselineRecord.DateModified = currentRecord.DateModified;
                    }
                }
            }
            catch (Exception ex)
            {
                // Silently handle errors to avoid interrupting user input
                System.Diagnostics.Debug.WriteLine($"Error populating geological data: {ex.Message}");
            }
        }

        private async void txtExplosiveName_SelectedValueChanged(object sender, EventArgs e)
        {
            if (isLoadingRecord)
                return;

            string explosiveName = (txtExplosiveName.Text ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(explosiveName))
                return;

            bool previousLoadingState = isLoadingRecord;
            isLoadingRecord = true;
            unsavedChangesDirty = false;

            try
            {
                // Clear prior values so selected explosive values are applied deterministically.
                txtExplosiveDensity.Text = string.Empty;
                txtWeightStrength.Text = string.Empty;
                txtDetonationVelocity.Text = string.Empty;

                // 1) Prefer the synced global explosive catalog values.
                ExplosiveCatalogItem catalogMatch = (dbHelper?.GetExplosiveCatalogItems() ?? new List<ExplosiveCatalogItem>())
                    .Where(item => !string.IsNullOrWhiteSpace(item?.TradeName) &&
                                   string.Equals(item.TradeName.Trim(), explosiveName, StringComparison.OrdinalIgnoreCase))
                    .OrderByDescending(item => item.DensityOfExplosive.HasValue ? 1 : 0)
                    .ThenByDescending(item => item.WeightStrength.HasValue ? 1 : 0)
                    .ThenByDescending(item => item.DetonationVelocity.HasValue ? 1 : 0)
                    .ThenByDescending(item => item.DateImported)
                    .FirstOrDefault();

                if (catalogMatch != null)
                {
                    if (catalogMatch.DensityOfExplosive.HasValue)
                        txtExplosiveDensity.Text = catalogMatch.DensityOfExplosive.Value.ToString("F2");

                    if (catalogMatch.WeightStrength.HasValue)
                        txtWeightStrength.Text = catalogMatch.WeightStrength.Value.ToString("F2");

                    if (catalogMatch.DetonationVelocity.HasValue)
                        txtDetonationVelocity.Text = catalogMatch.DetonationVelocity.Value.ToString("F0");
                }

                // 2) Fill any remaining gaps from local saved records.
                List<RockData> records = dbHelper?.GetAllRockData() ?? new List<RockData>();
                RockData match = records
                    .Where(r => !string.IsNullOrWhiteSpace(r?.ExplosiveName) &&
                                string.Equals(r.ExplosiveName.Trim(), explosiveName, StringComparison.OrdinalIgnoreCase))
                    .OrderByDescending(r => r.DateModified)
                    .ThenByDescending(r => r.DateCreated)
                    .FirstOrDefault();

                if (match != null)
                {
                    if (string.IsNullOrWhiteSpace(txtExplosiveDensity.Text) && match.ExplosiveWeight.HasValue)
                        txtExplosiveDensity.Text = match.ExplosiveWeight.Value.ToString("F2");

                    if (string.IsNullOrWhiteSpace(txtWeightStrength.Text) && match.WeightStrength.HasValue)
                        txtWeightStrength.Text = match.WeightStrength.Value.ToString("F2");
                }

                bool hasDensity = double.TryParse(txtExplosiveDensity.Text, out double parsedDensity) && parsedDensity > 0;
                bool hasWeightStrength = double.TryParse(txtWeightStrength.Text, out double parsedWeightStrength) && parsedWeightStrength > 0;
                bool hasDetonationVelocity = double.TryParse(txtDetonationVelocity.Text, out double parsedDetonationVelocity) && parsedDetonationVelocity > 0;

                bool needsAiEnrichment = !hasDensity || !hasWeightStrength || !hasDetonationVelocity;

                if (needsAiEnrichment)
                {
                    try
                    {
                        var service = CreateOpenAIRockService();
                        ExplosivePropertyData aiExplosive = await service.GetExplosivePropertiesAsync(explosiveName).ConfigureAwait(true);

                        if (aiExplosive != null)
                        {
                            if (!hasDensity && aiExplosive.DensityOfExplosive.HasValue)
                                txtExplosiveDensity.Text = aiExplosive.DensityOfExplosive.Value.ToString("F2");

                            if (!hasDetonationVelocity && aiExplosive.DetonationVelocity.HasValue)
                                txtDetonationVelocity.Text = aiExplosive.DetonationVelocity.Value.ToString("F0");

                            if (!hasWeightStrength && aiExplosive.WeightStrength.HasValue)
                                txtWeightStrength.Text = aiExplosive.WeightStrength.Value.ToString("F2");
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"=== OpenAI explosive lookup failed for '{explosiveName}': {ex.Message} ===");
                    }
                }

                // Ensure explosive impedance is recalculated from selected explosive values.
                TryCalculateImpedanceValue();
            }
            finally
            {
                isLoadingRecord = previousLoadingState;
                unsavedChangesDirty = false;
                baselineRecord = GetRockDataFromForm();
                if (currentRecord != null)
                {
                    baselineRecord.Id = currentRecord.Id;
                    baselineRecord.DateCreated = currentRecord.DateCreated;
                    baselineRecord.DateModified = currentRecord.DateModified;
                }
            }
        }

        /// <summary>
        /// Handler wired to the Rock/Ore Name combobox selection. When the user picks (or
        /// commits) a rock/ore type, this completes its properties from the local database
        /// if available, otherwise it queries OpenAI and applies the returned properties.
        /// </summary>
        private async void txtRockName_SelectedValueChanged(object sender, EventArgs e)
        {
            if (isLoadingRecord)
                return;

            string rockName = (txtRockName.Text ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(rockName))
                return;

            bool previousLoadingState = isLoadingRecord;
            isLoadingRecord = true;
            unsavedChangesDirty = false;

            // Propagate the selected rock/ore name to the Saved Records combobox.
            PropagateRockNameToSavedRecords(rockName);

            // 1) Try the local database first.
            RockPropertyData rock = rockPropsDb.GetByName(rockName);
            if (rock != null)
            {
                ShowProgressBar();
                SetProgress(40);
                ApplyRockProperties(rock, "TYPICAL");
                SetProgress(100);
                HideProgressBar();

                isLoadingRecord = previousLoadingState;
                unsavedChangesDirty = false;
                baselineRecord = GetRockDataFromForm();
                if (currentRecord != null)
                {
                    baselineRecord.Id = currentRecord.Id;
                    baselineRecord.DateCreated = currentRecord.DateCreated;
                    baselineRecord.DateModified = currentRecord.DateModified;
                }
                return;
            }

            // 2) Not found locally - ask OpenAI to supply the properties.
            try
            {
                Cursor = Cursors.WaitCursor;
                ShowProgressBar();
                SetProgress(15);

                var service = CreateOpenAIRockService();
                SetProgress(40);
                RockPropertyData aiRock = await service.GetRockPropertiesAsync(rockName).ConfigureAwait(true);

                if (aiRock != null)
                {
                    SetProgress(75);
                    ApplyRockProperties(aiRock, "TYPICAL");
                    SetProgress(100);
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"=== OpenAI returned no properties for '{rockName}' ===");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"=== OpenAI property lookup failed for '{rockName}': {ex.Message} ===");
            }
            finally
            {
                isLoadingRecord = previousLoadingState;
                unsavedChangesDirty = false;
                baselineRecord = GetRockDataFromForm();
                if (currentRecord != null)
                {
                    baselineRecord.Id = currentRecord.Id;
                    baselineRecord.DateCreated = currentRecord.DateCreated;
                    baselineRecord.DateModified = currentRecord.DateModified;
                }
                HideProgressBar();
                Cursor = Cursors.Default;
            }
        }

        /// <summary>
        /// Selects the matching entry in the Saved Records combobox for the given rock/ore name.
        /// Saved record items are displayed as "RockName - RockType", so the name is matched
        /// against the portion before the " - " separator (case-insensitive).
        /// </summary>
        private void PropagateRockNameToSavedRecords(string rockName)
        {
            if (cboSavedRecords == null || string.IsNullOrWhiteSpace(rockName))
                return;

            try
            {
                bool previousUpdatingFlag = isUpdatingComboBox;
                isUpdatingComboBox = true;

                int matchIndex = -1;
                for (int i = 0; i < cboSavedRecords.Properties.Items.Count; i++)
                {
                    ComboBoxItem item = cboSavedRecords.Properties.Items[i] as ComboBoxItem;
                    if (item == null || string.IsNullOrEmpty(item.Text))
                        continue;

                    int separatorIndex = item.Text.IndexOf(" - ", StringComparison.Ordinal);
                    string itemName = separatorIndex >= 0 ? item.Text.Substring(0, separatorIndex) : item.Text;

                    if (string.Equals(itemName.Trim(), rockName.Trim(), StringComparison.OrdinalIgnoreCase))
                    {
                        matchIndex = i;
                        break;
                    }
                }

                cboSavedRecords.SelectedIndex = matchIndex;

                // If no saved record matches, still show the rock/ore name in the control
                // so the selection is visibly propagated.
                if (matchIndex < 0)
                {
                    cboSavedRecords.Text = rockName;
                }

                isUpdatingComboBox = previousUpdatingFlag;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error propagating rock name to saved records: {ex.Message}");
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

        private async void txtInfoSource_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            string rockName = txtRockName?.Text?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(rockName))
            {
                MessageBox.Show(
                    "Enter or select a Rock/Ore Name before searching for the data source.",
                    "Rock/Ore Name Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                txtRockName?.Focus();
                return;
            }

            ShowProgressBar();
            SetProgress(25);

            try
            {
                OpenAIRockService service = CreateOpenAIRockService();
                SetProgress(50);

                string sourceUrl = await service
                    .GetInformationSourceUrlAsync(rockName)
                    .ConfigureAwait(true);

                SetProgress(85);

                if (string.IsNullOrWhiteSpace(sourceUrl))
                {
                    throw new InvalidOperationException("OpenAI did not return a valid authoritative reference URL.");
                }

                bool previousLoadingState = isLoadingRecord;
                isLoadingRecord = true;
                txtInfoSource.Text = sourceUrl.ToUpperInvariant();
                isLoadingRecord = previousLoadingState;

                informationSourceCache[rockName] = sourceUrl;
                if (currentRecord != null)
                    currentRecord.InfoSource = sourceUrl;
                if (baselineRecord != null)
                    baselineRecord.InfoSource = sourceUrl;

                SetProgress(100);
                HideProgressBar();

                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(sourceUrl)
                {
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                HideProgressBar();
                MessageBox.Show(
                    $"OpenAI could not find an authoritative reference for '{rockName}'.\n\n{ex.Message}",
                    "Information Source Search",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private async Task PopulateInformationSourceAsync(string rockName, string existingUrl = null)
        {
            if (string.IsNullOrWhiteSpace(rockName))
                return;

            int lookupVersion = ++informationSourceLookupVersion;
            string sourceUrl = existingUrl;

            if (Uri.TryCreate(sourceUrl, UriKind.Absolute, out Uri existingUri) &&
                (existingUri.Scheme == Uri.UriSchemeHttp || existingUri.Scheme == Uri.UriSchemeHttps))
            {
                sourceUrl = existingUri.AbsoluteUri;
            }
            else if (informationSourceCache.TryGetValue(rockName, out string cachedUrl))
            {
                sourceUrl = cachedUrl;
            }
            else
            {
                txtInfoSource.Clear();
                try
                {
                    sourceUrl = await CreateOpenAIRockService()
                        .GetInformationSourceUrlAsync(rockName)
                        .ConfigureAwait(true);

                    if (string.IsNullOrWhiteSpace(sourceUrl))
                        throw new InvalidOperationException("OpenAI did not return a valid HTTP or HTTPS page URL.");

                    informationSourceCache[rockName] = sourceUrl;
                    RockPropertyData rock = rockPropsDb.GetByName(rockName);
                    if (rock != null)
                        rock.InfoSource = sourceUrl;
                    if (baselineRecord != null)
                        baselineRecord.InfoSource = sourceUrl;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"=== OpenAI source lookup failed for '{rockName}': {ex.Message} ===");
                    if (lookupVersion == informationSourceLookupVersion &&
                        string.Equals(txtRockName.Text?.Trim(), rockName.Trim(), StringComparison.OrdinalIgnoreCase))
                    {
                        MessageBox.Show(
                            $"OpenAI could not find an information page for {rockName}.\n\n{ex.Message}",
                            "Information Source Lookup",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                    }
                    return;
                }
            }

            if (lookupVersion == informationSourceLookupVersion &&
                string.Equals(txtRockName.Text?.Trim(), rockName.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                bool previousLoadingState = isLoadingRecord;
                isLoadingRecord = true;
                txtInfoSource.Text = string.IsNullOrWhiteSpace(sourceUrl)
                    ? string.Empty
                    : sourceUrl.ToUpperInvariant();
                isLoadingRecord = previousLoadingState;

                if (currentRecord != null)
                    currentRecord.InfoSource = sourceUrl;
                if (baselineRecord != null)
                    baselineRecord.InfoSource = sourceUrl;
                if (baselineRecord != null)
                    baselineRecord.InfoSource = sourceUrl;
            }
        }

        /// <summary>
        /// Populates all rock/ore property fields from the supplied <see cref="RockPropertyData"/>
        /// using the requested range (MIN/MAX/TYPICAL), then runs the dependent calculations so
        /// the Dynamic Characteristics and Local Strengths groupboxes are completed.
        /// </summary>
        private void ApplyRockProperties(RockPropertyData rock, string range)
        {
            if (rock == null)
                return;

            // Rock/Ore identification
            if (!string.IsNullOrWhiteSpace(rock.RockType))
                txtRockType.Text = rock.RockType;

            if (!string.IsNullOrWhiteSpace(rock.Alias))
                txtAlias.Text = rock.Alias;

            _ = PopulateInformationSourceAsync(rock.RockName, rock.InfoSource);

            double pWaveVel = GetValueByRange(rock.PWaveVelocity, range);
            double sWaveVel = GetValueByRange(rock.SWaveVelocity, range);
            double density = GetValueByRange(rock.Density, range);
            double staticTensile = GetValueByRange(rock.StaticTensile, range);
            double staticCompressive = GetValueByRange(rock.StaticCompressive, range);
            double dynTensile = GetValueByRange(rock.DynamicTensile, range);
            double dynCompressive = GetValueByRange(rock.DynamicCompressive, range);

            // Density fields (guard against circular TextChanged updates)
            isUpdatingDensity = true;
            if (density > 0)
            {
                txtGeologyDensity.Text = density.ToString("F2");
                txtDensity.Text = density.ToString("F2");
                txtVelocityDensity.Text = density.ToString("F2");
            }
            isUpdatingDensity = false;

            if (density > 0)
            {
                try
                {
                    double specificVolume = CalculateSpecificVolume(density);
                    txtSpecificVolume.Text = specificVolume.ToString("F6");
                }
                catch (ArgumentException)
                {
                    txtSpecificVolume.Clear();
                }
            }

            // Velocities and strengths
            if (pWaveVel > 0) txtDynamicPWaveVelocity.Text = pWaveVel.ToString("F2");
            if (sWaveVel > 0) txtDynamicSWaveVelocity.Text = sWaveVel.ToString("F2");
            if (staticTensile > 0) txtStaticTensile.Text = staticTensile.ToString("F2");
            if (staticCompressive > 0) txtStaticCompressive.Text = staticCompressive.ToString("F2");
            if (dynTensile > 0) txtDynamicTensile.Text = dynTensile.ToString("F2");
            if (dynCompressive > 0) txtDynamicCompressive.Text = dynCompressive.ToString("F2");

            if (pWaveVel > 0) txtPWaveVelocity.Text = pWaveVel.ToString("F2");
            if (sWaveVel > 0) txtSWaveVelocity.Text = sWaveVel.ToString("F2");

            // Derive Young's Modulus and Poisson's Ratio from wave velocities when possible
            if (pWaveVel > 0 && sWaveVel > 0 && density > 0 && pWaveVel > sWaveVel)
            {
                double vp2 = pWaveVel * pWaveVel;
                double vs2 = sWaveVel * sWaveVel;
                double poissonsRatio = (vp2 - 2 * vs2) / (2 * (vp2 - vs2));
                double youngsModulus = (density * vs2 * (3 * vp2 - 4 * vs2)) / (vp2 - vs2) / 1000000000.0;

                txtYoungsModulus.Text = youngsModulus.ToString("F2");
                txtPoissonsRatio.Text = poissonsRatio.ToString("F4");
            }

            // Geology and attenuation constants
            double rmr = GetValueByRange(rock.RMR, range);
            double rqd = GetValueByRange(rock.RQD, range);
            double jrc = GetValueByRange(rock.JRC, range);
            double kIntercept = GetValueByRange(rock.KIntercept, range);
            double mSlope = GetValueByRange(rock.MSlope, range);

            if (rmr > 0) txtRMR.Text = rmr.ToString("F0");
            if (rqd > 0) txtRQD.Text = rqd.ToString("F0");
            if (jrc > 0) txtJRC.Text = jrc.ToString("F0");
            if (kIntercept > 0) txtKIntercept.Text = kIntercept.ToString("F1");
            if (mSlope > 0) txtmSlope.Text = mSlope.ToString("F2");

            // Run the full calculation chain so grpDynamicChar and grpLocalStrengths complete.
            if (!string.IsNullOrWhiteSpace(txtYoungsModulus.Text) &&
                !string.IsNullOrWhiteSpace(txtPoissonsRatio.Text) &&
                !string.IsNullOrWhiteSpace(txtDensity.Text))
            {
                btnCalculate_Click(this, EventArgs.Empty);
            }
        }

        /// <summary>
        /// Get default RMR value based on rock category
        /// </summary>
        private double GetDefaultRMR(string category)
        {
            switch (category?.ToUpper())
            {
                case "HARD":
                    return 75; // Good rock quality
                case "MEDIUM":
                    return 55; // Fair rock quality
                case "SOFT":
                    return 35; // Poor rock quality
                default:
                    return 50; // Average
            }
        }

        /// <summary>
        /// Get default RQD value based on rock category
        /// </summary>
        private double GetDefaultRQD(string category)
        {
            switch (category?.ToUpper())
            {
                case "HARD":
                    return 85; // Excellent quality
                case "MEDIUM":
                    return 62; // Good quality
                case "SOFT":
                    return 38; // Fair quality
                default:
                    return 60; // Average
            }
        }

        /// <summary>
        /// Get default JRC value based on rock category
        /// </summary>
        private double GetDefaultJRC(string category)
        {
            switch (category?.ToUpper())
            {
                case "HARD":
                    return 11; // Rough, undulating joints
                case "MEDIUM":
                    return 9; // Smooth, undulating joints
                case "SOFT":
                    return 7; // Smooth, nearly planar joints
                default:
                    return 9; // Average
            }
        }

        /// <summary>
        /// Get default K intercept value based on rock category
        /// K represents the site constant for seismic attenuation
        /// </summary>
        private double GetDefaultKIntercept(string category)
        {
            switch (category?.ToUpper())
            {
                case "HARD":
                    return 350; // Higher K - better wave transmission
                case "MEDIUM":
                    return 225; // Moderate K
                case "SOFT":
                    return 110; // Lower K - poor wave transmission
                default:
                    return 250; // Average
            }
        }

        /// <summary>
        /// Get default m slope value based on rock category
        /// m represents the attenuation exponent (higher m = faster attenuation)
        /// </summary>
        private double GetDefaultMSlope(string category)
        {
            switch (category?.ToUpper())
            {
                case "HARD":
                    return 1.6; // Lower m - slower attenuation
                case "MEDIUM":
                    return 1.8; // Moderate m
                case "SOFT":
                    return 2.05; // Higher m - faster attenuation
                default:
                    return 1.7; // Average
            }
        }

        private void grpSavedRecords_Paint(object sender, PaintEventArgs e)
        {

        }

        private void gridResults_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }

    // Helper class for ComboBox items
    public class ComboBoxItem
    {
        public string Text { get; set; }
        public int Value { get; set; }

        public override string ToString()
        {
            return Text;
        }
    }

    // Helper class for Grid Results
    public class ResultRow
    {
        public string Parameters { get; set; }
        public string Values { get; set; }
        public string Units { get; set; }
        public bool IsBold { get; set; }
        public Color TextColor { get; set; } = Color.Black;
        public float FontSize { get; set; } = 9F;
    }

    /// <summary>
    /// COM IOleMessageFilter implementation that automatically retries COM calls rejected by a
    /// busy server (such as Excel), preventing "Call was rejected by callee"
    /// (RPC_E_CALL_REJECTED / RPC_E_SERVERCALL_RETRYLATER) errors during automation.
    /// Based on the Microsoft-recommended pattern (KB 201724).
    /// </summary>
    internal class MessageFilter : IOleMessageFilter
    {
        [DllImport("Ole32.dll")]
        private static extern int CoRegisterMessageFilter(IOleMessageFilter newFilter, out IOleMessageFilter oldFilter);

        public static void Register()
        {
            IOleMessageFilter newFilter = new MessageFilter();
            int ret = CoRegisterMessageFilter(newFilter, out _);
        }

        public static void Revoke()
        {
            CoRegisterMessageFilter(null, out _);
        }

        // Handle incoming calls - allow them through.
        int IOleMessageFilter.HandleInComingCall(int dwCallType, System.IntPtr hTaskCaller, int dwTickCount, System.IntPtr lpInterfaceInfo)
        {
            // SERVERCALL_ISHANDLED
            return 0;
        }

        // Called when a COM call is rejected because the server is busy.
        int IOleMessageFilter.RetryRejectedCall(System.IntPtr hTaskCallee, int dwTickCount, int dwRejectType)
        {
            // SERVERCALL_RETRYLATER == 2: ask COM to retry the call after 99 ms.
            if (dwRejectType == 2)
            {
                return 99;
            }
            // -1: cancel the call.
            return -1;
        }

        int IOleMessageFilter.MessagePending(System.IntPtr hTaskCallee, int dwTickCount, int dwPendingType)
        {
            // PENDINGMSG_WAITDEFPROCESS
            return 2;
        }
    }

    [ComImport, Guid("00000016-0000-0000-C000-000000000046"),
     InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface IOleMessageFilter
    {
        [PreserveSig]
        int HandleInComingCall(int dwCallType, System.IntPtr hTaskCaller, int dwTickCount, System.IntPtr lpInterfaceInfo);

        [PreserveSig]
        int RetryRejectedCall(System.IntPtr hTaskCallee, int dwTickCount, int dwRejectType);

        [PreserveSig]
        int MessagePending(System.IntPtr hTaskCallee, int dwTickCount, int dwPendingType);
    }
}
