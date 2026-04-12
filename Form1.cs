using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace RockOrePropertiesDatabase
{
    public partial class Form1 : System.Windows.Forms.Form
    {
        private PrintDocument printDocument;
        private string printContent;
        private DatabaseHelper dbHelper;
        private RockData currentRecord;
        private bool isUpdatingComboBox = false;
        private BindingList<ResultRow> resultsData;

        // Cached fonts to avoid creating new font objects on every cell formatting
        private Font normalFont;
        private Font boldFont9;
        private Font boldFont10;

        public Form1()
        {
            InitializeComponent();

            // Initialize cached fonts BEFORE InitializeGridView
            normalFont = new Font("Tahoma", 8F, FontStyle.Regular);
            boldFont9 = new Font("Tahoma", 8F, FontStyle.Bold);
            boldFont10 = new Font("Tahoma", 8F, FontStyle.Bold);

            printDocument = new PrintDocument();
            printDocument.PrintPage += new PrintPageEventHandler(PrintDocument_PrintPage);

            InitializeGridView();
            dbHelper = new DatabaseHelper();
            LoadSavedRecords();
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
            gridResults.DefaultCellStyle.ForeColor = Color.Black;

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

                e.CellStyle.ForeColor = row.TextColor;
            }
            else
            {
                e.CellStyle.Font = normalFont;
                e.CellStyle.ForeColor = Color.Black;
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
                TextColor = color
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
                TextColor = color,
                FontSize = fontSize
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
        /// Calculates the Fracture Index based on dynamic properties.
        /// Formula: FractureIndex = (1 - exp(-(1.0 / (3.0 * (1 - 2 * ν))))) * exp(E / K)
        /// where ν is Poisson's Ratio, E is Young's Modulus, and K is Bulk Modulus
        /// </summary>
        /// <param name="poissonsRatio">Poisson's Ratio (dimensionless)</param>
        /// <param name="youngsModulusGPa">Young's Modulus in GPa</param>
        /// <param name="bulkModulusGPa">Bulk Modulus in GPa</param>
        /// <returns>Calculated Fracture Index</returns>
        private double CalculateFractureIndex(double poissonsRatio, double youngsModulusGPa, double bulkModulusGPa)
        {
            return (1 - Math.Exp(-(1.0 / (3.0 * (1 - 2 * poissonsRatio))))) *
                   Math.Exp(youngsModulusGPa / bulkModulusGPa);
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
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
                if (youngsModulusGPa < 10 || youngsModulusGPa > 120)
                {
                    MessageBox.Show("Young's Modulus must be between 10 and 120 GPa.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtYoungsModulus.Clear();
                    txtPoissonsRatio.Clear();
                    txtDensity.Clear();
                    txtYoungsModulus.Focus();
                    return;
                }

                if (poissonsRatio < 0.05 || poissonsRatio > 0.40)
                {
                    MessageBox.Show("Poisson's Ratio must be between 0.05 and 0.40.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtYoungsModulus.Clear();
                    txtPoissonsRatio.Clear();
                    txtDensity.Clear();
                    txtPoissonsRatio.Focus();
                    return;
                }

                if (density < 1500 || density > 3500)
                {
                    MessageBox.Show("Density must be between 1500 and 3500 kg/m³.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

                // Convert GPa to Pa for velocity calculations only (1 GPa = 1e9 Pa)
                double youngsModulusPa = youngsModulusGPa * 1e9;

                // Calculate S-wave velocity (Vs) from Young's modulus and Poisson's ratio
                // Vs = sqrt(E / (2 * ρ * (1 + ν)))
                double vs = Math.Sqrt(youngsModulusPa / (2 * density * (1 + poissonsRatio)));

                // Calculate P-wave velocity (Vp) from Young's modulus and Poisson's ratio
                // Vp = sqrt(E * (1 - ν) / (ρ * (1 + ν) * (1 - 2ν)))
                double vp = Math.Sqrt(youngsModulusPa * (1 - poissonsRatio) / (density * (1 + poissonsRatio) * (1 - 2 * poissonsRatio)));

                // Validate calculated wave velocities
                if (vp < 2500 || vp > 7000)
                {
                    MessageBox.Show($"Calculated P-wave velocity ({vp:F2} m/s) is outside the expected range (2500-7000 m/s).\n\nPlease check your input values.", "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                if (vs < 2000 || vs > 5500)
                {
                    MessageBox.Show($"Calculated S-wave velocity ({vs:F2} m/s) is outside the expected range (2000-5500 m/s).\n\nPlease check your input values.", "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

                // Calculate Fracture Index
                double fractureIndex = CalculateFractureIndex(poissonsRatio, youngsModulusGPa, bulkModulusGPa);
                txtFractureIndex.Text = fractureIndex.ToString("F4");

                // Calculate Lamé's first parameter (λ) (in GPa)
                double lameFirstParameterGPa = youngsModulusGPa * poissonsRatio / ((1 + poissonsRatio) * (1 - 2 * poissonsRatio));

                // Calculate P-wave modulus (M = λ + 2μ = K + 4/3μ) (in GPa)
                double pWaveModulusGPa = lameFirstParameterGPa + 2 * shearModulusGPa;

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

                // Set focus to Rock/Ore Name textbox
                txtRockName.Focus();
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numeric values for all fields.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtYoungsModulus.Clear();
                txtPoissonsRatio.Clear();
                txtDensity.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Calculation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtYoungsModulus.Clear();
                txtPoissonsRatio.Clear();
                txtDensity.Clear();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Do you want to clear all fields in the Calculate Wave Velocities section?",
                "Confirm Clear",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // User clicked Yes - clear all textboxes
                txtYoungsModulus.Clear();
                txtPoissonsRatio.Clear();
                txtDensity.Clear();
                txtDistance.Clear();
                resultsData.Clear();
                txtYoungsModulus.Focus();
            }
            else
            {
                // User clicked No - set to default values with 3 decimal places
                txtYoungsModulus.Text = "60.000";
                txtPoissonsRatio.Text = "0.350";
                txtDensity.Text = "2700.000";
                txtDistance.Text = "1.000";
                txtYoungsModulus.Focus();
            }
        }

        private void btnCalculateFromVelocity_Click(object sender, EventArgs e)
        {
            try
            {
                // Clear previous results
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
                if (vp < 2500 || vp > 7000)
                {
                    MessageBox.Show("P-Wave Velocity must be between 2500 and 7000 m/s.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPWaveVelocity.Focus();
                    return;
                }

                if (vs < 2500 || vs > 5000)
                {
                    MessageBox.Show("S-Wave Velocity must be between 2500 and 5000 m/s.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtSWaveVelocity.Focus();
                    return;
                }

                if (density < 1500 || density > 3500)
                {
                    MessageBox.Show("Density must be between 1500 and 3500 kg/m³.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

                // Propagate calculated properties to the elastic properties input section
                txtYoungsModulus.Text = youngsModulusGPa.ToString("F2");
                txtPoissonsRatio.Text = poissonsRatio.ToString("F4");
                txtDensity.Text = density.ToString("F2");

                // Propagate values to Dynamic Characteristics groupbox
                txtDynamicYoungsModulus.Text = youngsModulusGPa.ToString("F2");
                txtDynamicPoissonsRatio.Text = poissonsRatio.ToString("F4");
                txtDynamicBulkModulus.Text = bulkModulusGPa.ToString("F2");
                txtDynamicShearModulus.Text = shearModulusGPa.ToString("F2");
                txtDynamicPWaveVelocity.Text = vp.ToString("F2");
                txtDynamicSWaveVelocity.Text = vs.ToString("F2");

                // Calculate Fracture Index
                double fractureIndex = CalculateFractureIndex(poissonsRatio, youngsModulusGPa, bulkModulusGPa);
                txtFractureIndex.Text = fractureIndex.ToString("F4");

                // Validate calculated properties
                if (youngsModulusGPa < 10 || youngsModulusGPa > 120)
                {
                    MessageBox.Show($"Calculated Young's Modulus ({youngsModulusGPa:F2} GPa) is outside the expected range (10-120 GPa).\n\nPlease check your input values.", "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                if (poissonsRatio < 0.05 || poissonsRatio > 0.40)
                {
                    MessageBox.Show($"Calculated Poisson's Ratio ({poissonsRatio:F4}) is outside the expected range (0.05-0.40).\n\nPlease check your input values.", "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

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

                // Calculate travel times if distance to face is provided
                if (!string.IsNullOrWhiteSpace(txtDistanceToFace.Text) && 
                    double.TryParse(txtDistanceToFace.Text, out double distanceToFace) && 
                    distanceToFace > 0)
                {
                    // Calculate single trip and round trip times for P-wave
                    double pWaveSingleTrip = distanceToFace / vp;
                    double pWaveRoundTrip = (2 * distanceToFace) / vp;

                    // Calculate single trip and round trip times for S-wave
                    double sWaveSingleTrip = distanceToFace / vs;
                    double sWaveRoundTrip = (2 * distanceToFace) / vs;

                    AddHeaderRow("Travel Times to Open Face:", Color.Black);
                    AddDataRow("  Distance to Open Face:", $"{distanceToFace:F2}", "m");
                    AddDataRow("  P-Wave Single Trip:", $"{pWaveSingleTrip:F6}", "seconds");
                    AddDataRow("  P-Wave Round Trip:", $"{pWaveRoundTrip:F6}", "seconds");
                    AddDataRow("  S-Wave Single Trip:", $"{sWaveSingleTrip:F6}", "seconds");
                    AddDataRow("  S-Wave Round Trip:", $"{sWaveRoundTrip:F6}", "seconds");
                }

                // Set focus to Rock/Ore Name textbox
                txtRockName.Focus();
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numeric values for all fields.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Calculation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClearVelocity_Click(object sender, EventArgs e)
        {
            txtPWaveVelocity.Clear();
            txtSWaveVelocity.Clear();
            txtVelocityDensity.Clear();
            resultsData.Clear();
            txtPWaveVelocity.Focus();
        }

        private void btnCopyToClipboard_Click(object sender, EventArgs e)
        {
            try
            {
                if (resultsData.Count == 0)
                {
                    MessageBox.Show("No results to copy. Please perform a calculation first.", "No Results", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                StringBuilder sb = new StringBuilder();
                foreach (ResultRow row in resultsData)
                {
                    if (!string.IsNullOrEmpty(row.Parameters))
                    {
                        sb.Append(row.Parameters);
                        if (!string.IsNullOrEmpty(row.Values))
                        {
                            sb.Append(" ");
                            sb.Append(row.Values);
                        }
                        if (!string.IsNullOrEmpty(row.Units))
                        {
                            sb.Append(" ");
                            sb.Append(row.Units);
                        }
                        sb.AppendLine();
                    }
                }

                Clipboard.SetText(sb.ToString());
                MessageBox.Show("Results copied to clipboard successfully.", "Copy Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error copying to clipboard: {ex.Message}", "Copy Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSaveAs_Click(object sender, EventArgs e)
        {
            try
            {
                if (resultsData.Count == 0)
                {
                    MessageBox.Show("No results to save. Please perform a calculation first.", "No Results", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
                saveFileDialog.DefaultExt = "txt";
                saveFileDialog.FileName = $"SeismicCalculation_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
                saveFileDialog.Title = "Save Results As";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    StringBuilder sb = new StringBuilder();
                    foreach (ResultRow row in resultsData)
                    {
                        if (!string.IsNullOrEmpty(row.Parameters))
                        {
                            sb.Append(row.Parameters);
                            if (!string.IsNullOrEmpty(row.Values))
                            {
                                sb.Append(" ");
                                sb.Append(row.Values);
                            }
                            if (!string.IsNullOrEmpty(row.Units))
                            {
                                sb.Append(" ");
                                sb.Append(row.Units);
                            }
                            sb.AppendLine();
                        }
                    }

                    File.WriteAllText(saveFileDialog.FileName, sb.ToString());

                    MessageBox.Show($"Results saved successfully to:\n{saveFileDialog.FileName}", "Save Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Ask if user wants to open the saved file
                    DialogResult openFile = MessageBox.Show(
                        "Do you want to open the saved file?",
                        "Open File",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (openFile == DialogResult.Yes)
                    {
                        try
                        {
                            System.Diagnostics.Process.Start(saveFileDialog.FileName);
                        }
                        catch (Exception openEx)
                        {
                            MessageBox.Show($"Error opening file: {openEx.Message}", "Open Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving file: {ex.Message}", "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                if (resultsData.Count == 0)
                {
                    MessageBox.Show("No results to print. Please perform a calculation first.", "No Results", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Prepare the content for printing
                StringBuilder printBuilder = new StringBuilder();
                printBuilder.AppendLine("================================================================================");
                printBuilder.AppendLine("                    SEISMIC WAVE CALCULATOR");
                printBuilder.AppendLine("                  WITH TIME DISPLACEMENT");
                printBuilder.AppendLine("================================================================================");
                printBuilder.AppendLine($"Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                printBuilder.AppendLine("================================================================================");
                printBuilder.AppendLine();

                foreach (ResultRow row in resultsData)
                {
                    if (!string.IsNullOrEmpty(row.Parameters))
                    {
                        printBuilder.Append(row.Parameters);
                        if (!string.IsNullOrEmpty(row.Values))
                        {
                            printBuilder.Append(" ");
                            printBuilder.Append(row.Values);
                        }
                        if (!string.IsNullOrEmpty(row.Units))
                        {
                            printBuilder.Append(" ");
                            printBuilder.Append(row.Units);
                        }
                        printBuilder.AppendLine();
                    }
                }

                printBuilder.AppendLine();
                printBuilder.AppendLine("================================================================================");
                printBuilder.AppendLine("End of Report");
                printBuilder.AppendLine("================================================================================");

                printContent = printBuilder.ToString();

                // Show print dialog
                PrintDialog printDialog = new PrintDialog();
                printDialog.Document = printDocument;

                if (printDialog.ShowDialog() == DialogResult.OK)
                {
                    printDocument.Print();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error printing: {ex.Message}", "Print Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            // Set margins
            float leftMargin = e.MarginBounds.Left;
            float topMargin = e.MarginBounds.Top;
            float yPos = topMargin;

            // Use using statements to ensure fonts are disposed
            using (Font headerFont = new Font("Arial", 10, FontStyle.Bold))
            using (Font bodyFont = new Font("Courier New", 9))
            using (Brush brush = Brushes.Black)
            {
                float lineHeight = bodyFont.GetHeight(e.Graphics);

                // Print the content
                string[] lines = printContent.Split('\n');

                foreach (string line in lines)
                {
                    // Check if we need a new page
                    if (yPos + lineHeight > e.MarginBounds.Bottom)
                    {
                        e.HasMorePages = true;
                        return;
                    }

                    // Print the line
                    e.Graphics.DrawString(line, bodyFont, brush, leftMargin, yPos);
                    yPos += lineHeight;
                }

                e.HasMorePages = false;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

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

                List<RockData> records = dbHelper.GetAllRockData();
                var items = new List<ComboBoxItem>();

                foreach (var record in records)
                {
                    string displayText = $"{record.RockName ?? "Unnamed"} - {record.DateModified:yyyy-MM-dd HH:mm}";
                    items.Add(new ComboBoxItem { Text = displayText, Value = record.Id });
                }

                if (cboSavedRecords != null)
                {
                    // Temporarily disable the event handler to prevent triggering during binding
                    cboSavedRecords.SelectedIndexChanged -= cboSavedRecords_SelectedIndexChanged;

                    cboSavedRecords.DataSource = items;
                    cboSavedRecords.DisplayMember = "Text";
                    cboSavedRecords.ValueMember = "Value";
                    cboSavedRecords.SelectedIndex = -1;

                    // Re-enable the event handler
                    cboSavedRecords.SelectedIndexChanged += cboSavedRecords_SelectedIndexChanged;
                }
            }
            catch (Exception ex)
            {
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
            if (cboSavedRecords.SelectedIndex >= 0 && cboSavedRecords.SelectedValue != null)
            {
                try
                {
                    int id = Convert.ToInt32(cboSavedRecords.SelectedValue);
                    LoadRecord(id);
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

                // Show progress bar
                if (progressBarSave != null)
                {
                    progressBarSave.Visible = true;
                    Application.DoEvents();
                }

                RockData newRecord = GetRockDataFromForm();
                newRecord.DateCreated = DateTime.Now;
                newRecord.DateModified = DateTime.Now;

                int newId = dbHelper.AddRockData(newRecord);

                // Hide progress bar
                if (progressBarSave != null)
                    progressBarSave.Visible = false;

                MessageBox.Show($"Record added successfully!\nRecord ID: {newId}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadSavedRecords();

                // Select the newly added record
                if (cboSavedRecords != null)
                    cboSavedRecords.SelectedValue = newId;
            }
            catch (Exception ex)
            {
                // Hide progress bar on error
                if (progressBarSave != null)
                    progressBarSave.Visible = false;
                MessageBox.Show($"Error adding record: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSaveRecord_Click(object sender, EventArgs e)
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
                    MessageBox.Show("Please select a record to update or use ADD to create a new record.", "No Record Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Show progress bar
                if (progressBarSave != null)
                {
                    progressBarSave.Visible = true;
                    Application.DoEvents();
                }

                RockData updatedRecord = GetRockDataFromForm();
                updatedRecord.Id = currentRecord.Id;
                updatedRecord.DateCreated = currentRecord.DateCreated;
                updatedRecord.DateModified = DateTime.Now;

                bool success = dbHelper.UpdateRockData(updatedRecord);

                // Hide progress bar
                if (progressBarSave != null)
                    progressBarSave.Visible = false;

                if (success)
                {
                    MessageBox.Show("Record updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadSavedRecords();

                    // Clear all fields and initialize for new record
                    ClearAllFields();
                }
                else
                {
                    MessageBox.Show("Failed to update record.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                // Hide progress bar on error
                if (progressBarSave != null)
                    progressBarSave.Visible = false;
                MessageBox.Show($"Error saving record: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
                    if (progressBarSave != null)
                    {
                        progressBarSave.Visible = true;
                        Application.DoEvents();
                    }

                    bool success = dbHelper.DeleteRockData(currentRecord.Id);

                    // Hide progress bar
                    if (progressBarSave != null)
                        progressBarSave.Visible = false;

                    if (success)
                    {
                        MessageBox.Show("Record deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearAllFields();
                        LoadSavedRecords();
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
                if (progressBarSave != null)
                    progressBarSave.Visible = false;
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
                    // Rock/Ore Information
                    txtRockName.Text = currentRecord.RockName ?? "";
                    txtAlias.Text = currentRecord.Alias ?? "";
                    txtRockType.Text = currentRecord.RockType ?? "";
                    txtInfoSource.Text = currentRecord.InfoSource ?? "";

                    // Geology and Structure
                    txtGeologyDensity.Text = currentRecord.GeologyDensity?.ToString("F2") ?? "";
                    txtRMR.Text = currentRecord.RMR?.ToString("F2") ?? "";
                    txtRQD.Text = currentRecord.RQD?.ToString("F2") ?? "";
                    txtSpecificDensity.Text = currentRecord.SpecificDensity?.ToString("F4") ?? "";
                    txtJRC.Text = currentRecord.JRC?.ToString("F2") ?? "";

                    // Dynamic Characteristics
                    txtDynamicYoungsModulus.Text = currentRecord.DynamicYoungsModulus?.ToString("F2") ?? "";
                    txtDynamicBulkModulus.Text = currentRecord.DynamicBulkModulus?.ToString("F2") ?? "";
                    txtDynamicShearModulus.Text = currentRecord.DynamicShearModulus?.ToString("F2") ?? "";
                    txtDynamicPoissonsRatio.Text = currentRecord.DynamicPoissonsRatio?.ToString("F4") ?? "";
                    txtFractureIndex.Text = currentRecord.FractureIndex?.ToString("F2") ?? "";
                    txtInSituCrackVelocity.Text = currentRecord.InSituCrackVelocity?.ToString("F2") ?? "";

                    // Local Strengths
                    txtStaticTensile.Text = currentRecord.StaticTensile?.ToString("F2") ?? "";
                    txtStaticCompressive.Text = currentRecord.StaticCompressive?.ToString("F2") ?? "";
                    txtDynamicTensile.Text = currentRecord.DynamicTensile?.ToString("F2") ?? "";
                    txtDynamicCompressive.Text = currentRecord.DynamicCompressive?.ToString("F2") ?? "";
                    txtInSituTensile.Text = currentRecord.InSituTensile?.ToString("F2") ?? "";
                    txtInSituCompressive.Text = currentRecord.InSituCompressive?.ToString("F2") ?? "";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading record: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private RockData GetRockDataFromForm()
        {
            return new RockData
            {
                // Rock/Ore Information
                RockName = string.IsNullOrWhiteSpace(txtRockName.Text) ? null : txtRockName.Text,
                Alias = string.IsNullOrWhiteSpace(txtAlias.Text) ? null : txtAlias.Text,
                RockType = string.IsNullOrWhiteSpace(txtRockType.Text) ? null : txtRockType.Text,
                InfoSource = string.IsNullOrWhiteSpace(txtInfoSource.Text) ? null : txtInfoSource.Text,

                // Geology and Structure
                GeologyDensity = double.TryParse(txtGeologyDensity.Text, out double gd) ? gd : (double?)null,
                RMR = double.TryParse(txtRMR.Text, out double rmr) ? rmr : (double?)null,
                RQD = double.TryParse(txtRQD.Text, out double rqd) ? rqd : (double?)null,
                SpecificDensity = double.TryParse(txtSpecificDensity.Text, out double sd) ? sd : (double?)null,
                JRC = double.TryParse(txtJRC.Text, out double jrc) ? jrc : (double?)null,

                // Dynamic Characteristics
                DynamicYoungsModulus = double.TryParse(txtDynamicYoungsModulus.Text, out double dym) ? dym : (double?)null,
                DynamicBulkModulus = double.TryParse(txtDynamicBulkModulus.Text, out double dbm) ? dbm : (double?)null,
                DynamicShearModulus = double.TryParse(txtDynamicShearModulus.Text, out double dsm) ? dsm : (double?)null,
                DynamicPoissonsRatio = double.TryParse(txtDynamicPoissonsRatio.Text, out double dpr) ? dpr : (double?)null,
                FractureIndex = double.TryParse(txtFractureIndex.Text, out double fi) ? fi : (double?)null,
                InSituCrackVelocity = double.TryParse(txtInSituCrackVelocity.Text, out double iscv) ? iscv : (double?)null,

                // Local Strengths
                StaticTensile = double.TryParse(txtStaticTensile.Text, out double st) ? st : (double?)null,
                StaticCompressive = double.TryParse(txtStaticCompressive.Text, out double sc) ? sc : (double?)null,
                DynamicTensile = double.TryParse(txtDynamicTensile.Text, out double dt) ? dt : (double?)null,
                DynamicCompressive = double.TryParse(txtDynamicCompressive.Text, out double dc) ? dc : (double?)null,
                InSituTensile = double.TryParse(txtInSituTensile.Text, out double ist) ? ist : (double?)null,
                InSituCompressive = double.TryParse(txtInSituCompressive.Text, out double isc) ? isc : (double?)null
            };
        }

        private void ClearAllFields()
        {
            currentRecord = null;

            // Rock/Ore Information
            txtRockName.Clear();
            txtAlias.Clear();
            txtRockType.Clear();
            txtInfoSource.Clear();

            // Geology and Structure
            txtGeologyDensity.Clear();
            txtRMR.Clear();
            txtRQD.Clear();
            txtSpecificDensity.Clear();
            txtJRC.Clear();

            // Dynamic Characteristics
            txtDynamicYoungsModulus.Clear();
            txtDynamicBulkModulus.Clear();
            txtDynamicShearModulus.Clear();
            txtDynamicPoissonsRatio.Clear();
            txtFractureIndex.Clear();
            txtInSituCrackVelocity.Clear();
            txtDynamicPWaveVelocity.Clear();
            txtDynamicSWaveVelocity.Clear();

            // Local Strengths
            txtStaticTensile.Clear();
            txtStaticCompressive.Clear();
            txtDynamicTensile.Clear();
            txtDynamicCompressive.Clear();
            txtInSituTensile.Clear();
            txtInSituCompressive.Clear();

            // Set focus to Rock/Ore Name for new record entry
            txtRockName.Focus();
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
}
