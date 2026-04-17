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
        private bool isUpdatingDensity = false;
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
        /// Calculates the Specific Density from Geology Density.
        /// Formula: Specific Density = Geology Density / 1000
        /// </summary>
        /// <param name="bulkDensity">Geology Density (kg/m³)</param>
        /// <returns>Calculated Specific Density (dimensionless)</returns>
        private double CalculateSpecificDensity(double bulkDensity)
        {
            if (bulkDensity <= 0)
            {
                throw new ArgumentException("Geology Density must be greater than zero.", nameof(bulkDensity));
            }
            return bulkDensity / 1000.0;
        }

        /// <summary>
        /// Computes the Fracture Index based on dynamic properties.
        /// Formula: FractureIndex = [1 - e^(-(1 / (3(1 - 2ν))))] × e^(-(E / K))
        /// where ν is Poisson's Ratio, E is Young's Modulus, and K is Bulk Modulus
        /// </summary>
        /// <param name="poissonsRatio">Poisson's Ratio (dimensionless)</param>
        /// <param name="youngsModulus">Young's Modulus in GPa</param>
        /// <param name="bulkModulus">Bulk Modulus in GPa</param>
        /// <returns>Calculated Fracture Index (dimensionless)</returns>
        public static double ComputeFractureIndex(
            double poissonsRatio,
            double youngsModulus,
            double bulkModulus)
        {
            // First exponential term:
            // 1 - exp( - ( 1 / (3 * (1 - 2 * PoissonsRatio)) ) )
            double denominator = 3.0 * (1.0 - 2.0 * poissonsRatio);
            double expTerm1 = 1.0 - Math.Exp(-(1.0 / denominator));

            // Second exponential term (with NEGATIVE exponent):
            // exp( -(YoungsModulus / BulkModulus) )
            double expTerm2 = Math.Exp(-(youngsModulus / bulkModulus));

            // Final equation
            double fractureIndex = expTerm1 * expTerm2;

            return fractureIndex;
        }

        /// <summary>
        /// Computes the Decay Factor PP using:
        /// DF_PP = e^(-2.0 * νd)
        /// </summary>
        /// <param name="dynamicPoissonsRatio">Dynamic Poisson's Ratio (dimensionless)</param>
        /// <returns>Decay Factor PP</returns>
        private double ComputeDecayFactorPP(double dynamicPoissonsRatio)
        {
            return Math.Exp(-2.0 * dynamicPoissonsRatio);
        }

        /// <summary>
        /// Computes the Decay Factor PT using:
        /// DF_PT = e^(-2.0 * FractureIndex)
        /// </summary>
        /// <param name="fractureIndex">Fracture Index (dimensionless)</param>
        /// <returns>Decay Factor PT</returns>
        private double ComputeDecayFactorPT(double fractureIndex)
        {
            return Math.Exp(-2.0 * fractureIndex);
        }

        /// <summary>
        /// Computes the Decay Factor PR using:
        /// DF_PR = e^(-2.0 * νd)
        /// Same formula as DF_PP for compressive strength calculations
        /// </summary>
        /// <param name="dynamicPoissonsRatio">Dynamic Poisson's Ratio (dimensionless)</param>
        /// <returns>Decay Factor PR</returns>
        private double ComputeDecayFactorPR(double dynamicPoissonsRatio)
        {
            return Math.Exp(-2.0 * dynamicPoissonsRatio);
        }

        /// <summary>
        /// Computes the Decay Factor PI using:
        /// DF_PI = e^(-2.0 * FractureIndex)
        /// Same formula as DF_PT for compressive strength calculations
        /// </summary>
        /// <param name="fractureIndex">Fracture Index (dimensionless)</param>
        /// <returns>Decay Factor PI</returns>
        private double ComputeDecayFactorPI(double fractureIndex)
        {
            return Math.Exp(-2.0 * fractureIndex);
        }

        /// <summary>
        /// Computes the dynamic tensile strength (MPa) using:
        /// DTS = (STS * e^(1 - νd)) / sqrt(DF_PP + DF_PT)
        /// </summary>
        /// <param name="staticTensileStrength">Static Tensile Strength (MPa)</param>
        /// <param name="dynamicPoissonsRatio">Dynamic Poisson's Ratio (dimensionless)</param>
        /// <param name="decayFactorPP">Decay Factor PP</param>
        /// <param name="decayFactorPT">Decay Factor PT</param>
        /// <returns>Dynamic Tensile Strength (MPa)</returns>
        private double ComputeDynamicTensileStrength(
            double staticTensileStrength,
            double dynamicPoissonsRatio,
            double decayFactorPP,
            double decayFactorPT)
        {
            double numerator = staticTensileStrength * Math.Exp(1.0 - dynamicPoissonsRatio);
            double denominator = Math.Sqrt(decayFactorPP + decayFactorPT);

            return numerator / denominator; // MPa
        }

        /// <summary>
        /// Computes dynamic tensile strength for a range of static tensile strengths.
        /// </summary>
        /// <param name="staticTensileStrengthRange">Array of Static Tensile Strength values (MPa)</param>
        /// <param name="dynamicPoissonsRatio">Dynamic Poisson's Ratio (dimensionless)</param>
        /// <param name="decayFactorPP">Decay Factor PP</param>
        /// <param name="decayFactorPT">Decay Factor PT</param>
        /// <returns>Array of Dynamic Tensile Strength values (MPa)</returns>
        private double[] ComputeDynamicTensileStrengthRange(
            double[] staticTensileStrengthRange,
            double dynamicPoissonsRatio,
            double decayFactorPP,
            double decayFactorPT)
        {
            double denominator = Math.Sqrt(decayFactorPP + decayFactorPT);
            double[] result = new double[staticTensileStrengthRange.Length];

            for (int i = 0; i < staticTensileStrengthRange.Length; i++)
            {
                double numerator = staticTensileStrengthRange[i] * Math.Exp(1.0 - dynamicPoissonsRatio);
                result[i] = numerator / denominator;
            }

            return result; // MPa
        }

        /// <summary>
        /// Computes the dynamic compressive strength (MPa) using:
        /// DCS = (SCS * e^(1 - νd)) / sqrt(DF_PR + DF_PI)
        /// </summary>
        /// <param name="staticCompressiveStrength">Static Compressive Strength (MPa)</param>
        /// <param name="dynamicPoissonsRatio">Dynamic Poisson's Ratio (dimensionless)</param>
        /// <param name="decayFactorPR">Decay Factor PR</param>
        /// <param name="decayFactorPI">Decay Factor PI</param>
        /// <returns>Dynamic Compressive Strength (MPa)</returns>
        private double ComputeDynamicCompressiveStrength(
            double staticCompressiveStrength,
            double dynamicPoissonsRatio,
            double decayFactorPR,
            double decayFactorPI)
        {
            double numerator = staticCompressiveStrength * Math.Exp(1.0 - dynamicPoissonsRatio);
            double denominator = Math.Sqrt(decayFactorPR + decayFactorPI);

            return numerator / denominator; // MPa
        }

        /// <summary>
        /// Computes the in-situ crack velocity (m/s) using:
        /// CrackVelocity = Vs × (1 / (StiffnessFactor × FractureIndex)) × (STS / SCS) × e^(1 - ν) × BreakRate
        /// </summary>
        /// <param name="sWaveVelocity">S-Wave Velocity (m/s)</param>
        /// <param name="stiffnessFactor">Stiffness Factor S-Wave (dimensionless)</param>
        /// <param name="fractureIndex">Fracture Index (dimensionless)</param>
        /// <param name="staticTensileStrength">Static Tensile Strength (MPa)</param>
        /// <param name="staticCompressiveStrength">Static Compressive Strength (MPa)</param>
        /// <param name="poissonsRatio">Poisson's Ratio (dimensionless)</param>
        /// <param name="breakRate">Break Rate (dimensionless)</param>
        /// <returns>In-Situ Crack Velocity (m/s)</returns>
        public static double ComputeCrackVelocity(
            double sWaveVelocity,
            double stiffnessFactor,
            double fractureIndex,
            double staticTensileStrength,
            double staticCompressiveStrength,
            double poissonsRatio,
            double breakRate)
        {
            if (stiffnessFactor == 0)
                throw new DivideByZeroException("StiffnessFactor cannot be zero.");

            if (fractureIndex == 0)
                throw new DivideByZeroException("FractureIndex cannot be zero.");

            if (staticCompressiveStrength == 0)
                throw new DivideByZeroException("StaticCompressiveStrength cannot be zero.");

            // 1 / (StiffnessFactor * FractureIndex)
            double inverseStiffFrac = 1.0 / (stiffnessFactor * fractureIndex);

            // StaticTensileStrength / StaticCompressiveStrength
            double strengthRatio = staticTensileStrength / staticCompressiveStrength;

            // exp(1 - PoissonsRatio)
            double expTerm = Math.Exp(1.0 - poissonsRatio);

            // Final equation
            double crackVelocity =
                sWaveVelocity *
                inverseStiffFrac *
                strengthRatio *
                expTerm *
                breakRate;

            return crackVelocity;
        }

        /// <summary>
        /// Computes the break rate using:
        /// BreakRate = e^(1 - PressureIndex) / e^(1 - PressureRatio)
        /// </summary>
        /// <param name="pressureIndex">Pressure Index (dimensionless)</param>
        /// <param name="pressureRatio">Pressure Ratio (dimensionless)</param>
        /// <returns>Break Rate (dimensionless)</returns>
        public static double ComputeBreakRate(
            double pressureIndex,
            double pressureRatio)
        {
            // e^(1 - PressureIndex)
            double numerator = Math.Exp(1.0 - pressureIndex);

            // e^(1 - PressureRatio)
            double denominator = Math.Exp(1.0 - pressureRatio);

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

        /// <summary>
        /// Computes the in-situ tensile strength (MPa) using rock mass properties.
        /// Formula: ITS = STS × e^(1-FI) × e^(1+ν) × [(JRC/20)² + (RMR/100)² + (RQD/100)²] × ln(BR + EI)
        /// Note: The sqrt inner term is squared, effectively removing the sqrt operation
        /// </summary>
        /// <param name="staticTensileStrength">Static Tensile Strength (MPa)</param>
        /// <param name="fractureIndex">Fracture Index (dimensionless)</param>
        /// <param name="poissonsRatio">Poisson's Ratio (dimensionless)</param>
        /// <param name="jrcValue">JRC Value (0-100)</param>
        /// <param name="rmrValue">RMR Value (0-100)</param>
        /// <param name="rqdValue">RQD Value (0-100)</param>
        /// <param name="breakRate">Break Rate (dimensionless)</param>
        /// <param name="elasticityIndex">Elasticity Index (dimensionless)</param>
        /// <returns>In-Situ Tensile Strength (MPa)</returns>
        public static double ComputeInSituTensileStrength(
            double staticTensileStrength,
            double fractureIndex,
            double poissonsRatio,
            double jrcValue,
            double rmrValue,
            double rqdValue,
            double breakRate,
            double elasticityIndex)
        {
            // Exponential terms
            double exp1 = Math.Exp(1.0 - fractureIndex);
            double exp2 = Math.Exp(1.0 + poissonsRatio);

            // Inner sqrt term
            double sqrtInner =
                Math.Sqrt(
                    Math.Pow(jrcValue / 20.0, 2) +
                    Math.Pow(rmrValue / 100.0, 2) +
                    Math.Pow(rqdValue / 100.0, 2)
                );

            // Square of the sqrt term
            double squaredTerm = sqrtInner * sqrtInner;

            // Logarithmic term
            double logSum = breakRate + elasticityIndex;

            // Validate logarithm input
            if (logSum <= 0)
            {
                throw new ArgumentException($"Logarithm input must be positive. BR + EI = {logSum:F6} (BR={breakRate:F6}, EI={elasticityIndex:F6})");
            }

            double logTerm = Math.Log(logSum);

            // Final equation
            double inSituTS =
                staticTensileStrength *
                exp1 *
                exp2 *
                squaredTerm *
                logTerm;

            return inSituTS;
        }

        /// <summary>
        /// Attempts to calculate and update In-Situ Tensile Strength when all required parameters are available.
        /// </summary>
        private void TryCalculateInSituTensileStrength()
        {
            // Check if all required parameters are available
            bool hasStaticTensile = double.TryParse(txtStaticTensile.Text, out double staticTensile) && staticTensile > 0;
            bool hasFractureIndex = double.TryParse(txtFractureIndex.Text, out double fractureIndex) && fractureIndex > 0;
            bool hasDynamicPoissonsRatio = double.TryParse(txtDynamicPoissonsRatio.Text, out double dynamicPoissonsRatio) && dynamicPoissonsRatio > 0;
            bool hasJRC = double.TryParse(txtJRC.Text, out double jrcValue) && jrcValue > 0;
            bool hasRMR = double.TryParse(txtRMR.Text, out double rmrValue) && rmrValue > 0;
            bool hasRQD = double.TryParse(txtRQD.Text, out double rqdValue) && rqdValue > 0;
            bool hasYoungsModulus = double.TryParse(txtDynamicYoungsModulus.Text, out double dynamicYoungsModulus) && dynamicYoungsModulus > 0;
            bool hasBulkModulus = double.TryParse(txtDynamicBulkModulus.Text, out double dynamicBulkModulus) && dynamicBulkModulus > 0;

            // If all parameters are available, calculate In-Situ Tensile Strength
            if (hasStaticTensile && hasFractureIndex && hasDynamicPoissonsRatio && 
                hasJRC && hasRMR && hasRQD && hasYoungsModulus && hasBulkModulus)
            {
                try
                {
                    // Calculate Break Rate (pressureIndex = fractureIndex, pressureRatio = poissonsRatio)
                    double breakRate = ComputeBreakRate(fractureIndex, dynamicPoissonsRatio);

                    // Calculate Elasticity Index (E / K)
                    double elasticityIndex = ComputeElasticityIndex(dynamicYoungsModulus, dynamicBulkModulus);

                    // Calculate In-Situ Tensile Strength
                    double inSituTensile = ComputeInSituTensileStrength(
                        staticTensile,
                        fractureIndex,
                        dynamicPoissonsRatio,
                        jrcValue,
                        rmrValue,
                        rqdValue,
                        breakRate,
                        elasticityIndex);

                    txtInSituTensile.Text = inSituTensile.ToString("F2");
                }
                catch (ArgumentException ex)
                {
                    // Show detailed error message for validation issues
                    MessageBox.Show($"Calculation error in In-Situ Tensile Strength:\n\n{ex.Message}", 
                        "Calculation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtInSituTensile.Clear();
                }
                catch (Exception)
                {
                    txtInSituTensile.Clear();
                }
            }
            else
            {
                // Not all parameters available - clear the result
                txtInSituTensile.Clear();
            }
        }

        /// <summary>
        /// Attempts to calculate and update In-Situ Crack Velocity when all required parameters are available.
        /// This method is called whenever any of the dependent values change.
        /// </summary>
        private void TryCalculateInSituCrackVelocity()
        {
            // Check if all required parameters are available
            bool hasSWaveVelocity = double.TryParse(txtDynamicSWaveVelocity.Text, out double sWaveVelocity) && sWaveVelocity > 0;
            bool hasYoungsModulus = double.TryParse(txtDynamicYoungsModulus.Text, out double dynamicYoungsModulus) && dynamicYoungsModulus > 0;
            bool hasShearModulus = double.TryParse(txtDynamicShearModulus.Text, out double dynamicShearModulus) && dynamicShearModulus > 0;
            bool hasFractureIndex = double.TryParse(txtFractureIndex.Text, out double fractureIndex) && fractureIndex > 0;
            bool hasStaticTensile = double.TryParse(txtStaticTensile.Text, out double staticTensile) && staticTensile > 0;
            bool hasStaticCompressive = double.TryParse(txtStaticCompressive.Text, out double staticCompressive) && staticCompressive > 0;
            bool hasDynamicPoissonsRatio = double.TryParse(txtDynamicPoissonsRatio.Text, out double dynamicPoissonsRatio) && dynamicPoissonsRatio > 0;

            // Debug: Build list of missing parameters
            List<string> missingParams = new List<string>();
            if (!hasSWaveVelocity) missingParams.Add("S-Wave Velocity");
            if (!hasYoungsModulus) missingParams.Add("Young's Modulus");
            if (!hasShearModulus) missingParams.Add("Shear Modulus");
            if (!hasFractureIndex) missingParams.Add("Fracture Index");
            if (!hasStaticTensile) missingParams.Add("Static Tensile Strength");
            if (!hasStaticCompressive) missingParams.Add("Static Compressive Strength");
            if (!hasDynamicPoissonsRatio) missingParams.Add("Poisson's Ratio");

            // If all parameters are available, calculate In-Situ Crack Velocity
            if (hasSWaveVelocity && hasYoungsModulus && hasShearModulus && hasFractureIndex && 
                hasStaticTensile && hasStaticCompressive && hasDynamicPoissonsRatio)
            {
                try
                {
                    // Calculate Stiffness Factor S-Wave
                    double stiffnessFactorSWave = ComputeStiffnessFactorSWave(dynamicYoungsModulus, dynamicShearModulus);

                    // Calculate Break Rate (pressureIndex = fractureIndex, pressureRatio = poissonsRatio)
                    double breakRate = ComputeBreakRate(fractureIndex, dynamicPoissonsRatio);

                    // Diagnostic: Build detailed calculation steps
                    System.Text.StringBuilder diagnostic = new System.Text.StringBuilder();
                    diagnostic.AppendLine("In-Situ Crack Velocity Calculation:");
                    diagnostic.AppendLine($"Vs (S-Wave Velocity) = {sWaveVelocity:F2} m/s");
                    diagnostic.AppendLine($"E (Young's Modulus) = {dynamicYoungsModulus:F2} GPa");
                    diagnostic.AppendLine($"G (Shear Modulus) = {dynamicShearModulus:F2} GPa");
                    diagnostic.AppendLine($"Stiffness Factor (E/G) = {stiffnessFactorSWave:F4}");
                    diagnostic.AppendLine($"Fracture Index = {fractureIndex:F4}");
                    diagnostic.AppendLine($"STS (Static Tensile) = {staticTensile:F2} MPa");
                    diagnostic.AppendLine($"SCS (Static Compressive) = {staticCompressive:F2} MPa");
                    diagnostic.AppendLine($"Strength Ratio (STS/SCS) = {(staticTensile / staticCompressive):F4}");
                    diagnostic.AppendLine($"Poisson's Ratio = {dynamicPoissonsRatio:F4}");
                    diagnostic.AppendLine($"exp(1 - ν) = {Math.Exp(1.0 - dynamicPoissonsRatio):F4}");
                    diagnostic.AppendLine($"Break Rate = {breakRate:F6}");
                    diagnostic.AppendLine($"1/(SF×FI) = {(1.0 / (stiffnessFactorSWave * fractureIndex)):F6}");

                    double crackVelocity = ComputeCrackVelocity(
                        sWaveVelocity,
                        stiffnessFactorSWave,
                        fractureIndex,
                        staticTensile,
                        staticCompressive,
                        dynamicPoissonsRatio,
                        breakRate);

                    diagnostic.AppendLine($"\nResult = {crackVelocity:F2} m/s");
                    diagnostic.AppendLine($"\nFormula: CV = Vs × (1/(SF×FI)) × (STS/SCS) × e^(1-ν) × BR");

                    txtInSituCrackVelocity.Text = crackVelocity.ToString("F2");

                    // Temporary diagnostic output - comment out after debugging
                    System.Diagnostics.Debug.WriteLine(diagnostic.ToString());
                    // MessageBox.Show(diagnostic.ToString(), "Crack Velocity Calculation Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (DivideByZeroException ex)
                {
                    // Specific validation error - show detailed message
                    MessageBox.Show($"Cannot calculate In-Situ Crack Velocity:\n{ex.Message}", 
                        "Calculation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtInSituCrackVelocity.Clear();
                }
                catch (Exception ex)
                {
                    // Other calculation errors
                    MessageBox.Show($"Error calculating In-Situ Crack Velocity:\n{ex.Message}", 
                        "Calculation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtInSituCrackVelocity.Clear();
                }
            }
            else
            {
                // Not all parameters available - clear the result
                txtInSituCrackVelocity.Clear();

                // Note: Missing parameters dialog disabled for better UX
                // Only show errors when actual calculation fails, not during data entry
            }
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
                txtDynamicPWaveVelocity.Text = vp.ToString("F2");
                txtDynamicSWaveVelocity.Text = vs.ToString("F2");

                // Calculate Fracture Index
                double fractureIndex = ComputeFractureIndex(poissonsRatio, youngsModulusGPa, bulkModulusGPa);
                txtFractureIndex.Text = fractureIndex.ToString("F4");

                // Try to calculate In-Situ Crack Velocity
                TryCalculateInSituCrackVelocity();

                // Try to calculate In-Situ Tensile Strength
                TryCalculateInSituTensileStrength();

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
                double fractureIndex = ComputeFractureIndex(poissonsRatio, youngsModulusGPa, bulkModulusGPa);
                txtFractureIndex.Text = fractureIndex.ToString("F4");

                // Try to calculate In-Situ Crack Velocity
                TryCalculateInSituCrackVelocity();

                // Try to calculate In-Situ Tensile Strength
                TryCalculateInSituTensileStrength();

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
            txtSpecificDensity.RightToLeft = RightToLeft.No;
            txtJRC.RightToLeft = RightToLeft.No;

            // Calculate Modulus from Wave Velocities groupbox
            grpVelocityInput.RightToLeft = RightToLeft.No;
            txtPWaveVelocity.RightToLeft = RightToLeft.No;
            txtSWaveVelocity.RightToLeft = RightToLeft.No;
            txtVelocityDensity.RightToLeft = RightToLeft.No;
            txtDistanceToFace.RightToLeft = RightToLeft.No;

            // Dynamic Characteristics groupbox
            grpDynamicChar.RightToLeft = RightToLeft.No;
            txtDynamicYoungsModulus.RightToLeft = RightToLeft.No;
            txtDynamicBulkModulus.RightToLeft = RightToLeft.No;
            txtDynamicShearModulus.RightToLeft = RightToLeft.No;
            txtDynamicPoissonsRatio.RightToLeft = RightToLeft.No;
            txtFractureIndex.RightToLeft = RightToLeft.No;
            txtDynamicPWaveVelocity.RightToLeft = RightToLeft.No;
            txtDynamicSWaveVelocity.RightToLeft = RightToLeft.No;

            // Local Strength Values groupbox
            grpLocalStrengths.RightToLeft = RightToLeft.No;
            txtStaticTensile.RightToLeft = RightToLeft.No;
            txtStaticCompressive.RightToLeft = RightToLeft.No;
            txtInSituCrackVelocity.RightToLeft = RightToLeft.No;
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

        private void btnNewRecord_Click(object sender, EventArgs e)
        {
            try
            {
                // Clear all fields and prepare for new record entry
                ClearAllFields();

                // Clear the combobox selection
                if (cboSavedRecords != null)
                {
                    isUpdatingComboBox = true;
                    cboSavedRecords.SelectedIndex = -1;
                    isUpdatingComboBox = false;
                }

                // Set focus to Rock Name for data entry
                txtRockName.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error preparing new record: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefreshRecords_Click(object sender, EventArgs e)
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

                // Clear all fields first
                ClearAllFields();

                // Reload all records from the database
                LoadSavedRecords();

                // Hide progress bar
                if (progressBarSave != null)
                    progressBarSave.Visible = false;

                MessageBox.Show("Records refreshed successfully from database.\nAll fields have been cleared.", "Refresh Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                // Hide progress bar on error
                if (progressBarSave != null)
                    progressBarSave.Visible = false;
                MessageBox.Show($"Error refreshing records: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

                // Check for changes and get list of modified fields
                List<string> changedFields = DetectChangedFields();

                if (changedFields.Count > 0)
                {
                    // Build warning message
                    StringBuilder warningMessage = new StringBuilder();
                    warningMessage.AppendLine("The following fields have been modified:");
                    warningMessage.AppendLine();
                    foreach (string field in changedFields)
                    {
                        warningMessage.AppendLine($"  • {field}");
                    }
                    warningMessage.AppendLine();
                    warningMessage.AppendLine("Do you want to save these changes?");

                    DialogResult confirmResult = MessageBox.Show(
                        warningMessage.ToString(),
                        "Confirm Save Changes",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (confirmResult == DialogResult.No)
                    {
                        // User cancelled - restore original values and clear highlights
                        LoadRecord(currentRecord.Id);
                        return;
                    }

                    // User confirmed - clear highlights before saving
                    ClearFieldHighlights();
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

        /// <summary>
        /// Detects which fields have been changed from the currently loaded record
        /// and marks them with bold red text.
        /// </summary>
        /// <returns>List of field names that have been changed</returns>
        private List<string> DetectChangedFields()
        {
            List<string> changedFields = new List<string>();

            if (currentRecord == null)
                return changedFields;

            // Check Rock/Ore Information
            if (txtRockName.Text != (currentRecord.RockName ?? ""))
            {
                changedFields.Add("Rock/Ore Name");
                txtRockName.ForeColor = Color.Red;
                txtRockName.Font = new Font(txtRockName.Font, FontStyle.Bold);
            }

            if (txtAlias.Text != (currentRecord.Alias ?? ""))
            {
                changedFields.Add("Alias");
                txtAlias.ForeColor = Color.Red;
                txtAlias.Font = new Font(txtAlias.Font, FontStyle.Bold);
            }

            if (txtRockType.Text != (currentRecord.RockType ?? ""))
            {
                changedFields.Add("Type");
                txtRockType.ForeColor = Color.Red;
                txtRockType.Font = new Font(txtRockType.Font, FontStyle.Bold);
            }

            if (txtInfoSource.Text != (currentRecord.InfoSource ?? ""))
            {
                changedFields.Add("Information Source");
                txtInfoSource.ForeColor = Color.Red;
                txtInfoSource.Font = new Font(txtInfoSource.Font, FontStyle.Bold);
            }

            // Check Geology and Structure
            if (IsFieldChanged(txtGeologyDensity.Text, currentRecord.GeologyDensity, "F2"))
            {
                changedFields.Add("Geology Density");
                txtGeologyDensity.ForeColor = Color.Red;
                txtGeologyDensity.Font = new Font(txtGeologyDensity.Font, FontStyle.Bold);
            }

            if (IsFieldChanged(txtRMR.Text, currentRecord.RMR, "F2"))
            {
                changedFields.Add("RMR");
                txtRMR.ForeColor = Color.Red;
                txtRMR.Font = new Font(txtRMR.Font, FontStyle.Bold);
            }

            if (IsFieldChanged(txtRQD.Text, currentRecord.RQD, "F2"))
            {
                changedFields.Add("RQD");
                txtRQD.ForeColor = Color.Red;
                txtRQD.Font = new Font(txtRQD.Font, FontStyle.Bold);
            }

            if (IsFieldChanged(txtSpecificDensity.Text, currentRecord.SpecificDensity, "F3"))
            {
                changedFields.Add("Specific Density");
                txtSpecificDensity.ForeColor = Color.Red;
                txtSpecificDensity.Font = new Font(txtSpecificDensity.Font, FontStyle.Bold);
            }

            if (IsFieldChanged(txtJRC.Text, currentRecord.JRC, "F2"))
            {
                changedFields.Add("JRC");
                txtJRC.ForeColor = Color.Red;
                txtJRC.Font = new Font(txtJRC.Font, FontStyle.Bold);
            }

            // Check Dynamic Characteristics
            if (IsFieldChanged(txtDynamicYoungsModulus.Text, currentRecord.DynamicYoungsModulus, "F2"))
            {
                changedFields.Add("Dynamic Young's Modulus");
                txtDynamicYoungsModulus.ForeColor = Color.Red;
                txtDynamicYoungsModulus.Font = new Font(txtDynamicYoungsModulus.Font, FontStyle.Bold);
            }

            if (IsFieldChanged(txtDynamicBulkModulus.Text, currentRecord.DynamicBulkModulus, "F2"))
            {
                changedFields.Add("Dynamic Bulk Modulus");
                txtDynamicBulkModulus.ForeColor = Color.Red;
                txtDynamicBulkModulus.Font = new Font(txtDynamicBulkModulus.Font, FontStyle.Bold);
            }

            if (IsFieldChanged(txtDynamicShearModulus.Text, currentRecord.DynamicShearModulus, "F2"))
            {
                changedFields.Add("Dynamic Shear Modulus");
                txtDynamicShearModulus.ForeColor = Color.Red;
                txtDynamicShearModulus.Font = new Font(txtDynamicShearModulus.Font, FontStyle.Bold);
            }

            if (IsFieldChanged(txtDynamicPoissonsRatio.Text, currentRecord.DynamicPoissonsRatio, "F4"))
            {
                changedFields.Add("Dynamic Poisson's Ratio");
                txtDynamicPoissonsRatio.ForeColor = Color.Red;
                txtDynamicPoissonsRatio.Font = new Font(txtDynamicPoissonsRatio.Font, FontStyle.Bold);
            }

            if (IsFieldChanged(txtDynamicPWaveVelocity.Text, currentRecord.DynamicPWaveVelocity, "F2"))
            {
                changedFields.Add("Dynamic P-Wave Velocity");
                txtDynamicPWaveVelocity.ForeColor = Color.Red;
                txtDynamicPWaveVelocity.Font = new Font(txtDynamicPWaveVelocity.Font, FontStyle.Bold);
            }

            if (IsFieldChanged(txtDynamicSWaveVelocity.Text, currentRecord.DynamicSWaveVelocity, "F2"))
            {
                changedFields.Add("Dynamic S-Wave Velocity");
                txtDynamicSWaveVelocity.ForeColor = Color.Red;
                txtDynamicSWaveVelocity.Font = new Font(txtDynamicSWaveVelocity.Font, FontStyle.Bold);
            }

            if (IsFieldChanged(txtFractureIndex.Text, currentRecord.FractureIndex, "F2"))
            {
                changedFields.Add("Fracture Index");
                txtFractureIndex.ForeColor = Color.Red;
                txtFractureIndex.Font = new Font(txtFractureIndex.Font, FontStyle.Bold);
            }

            if (IsFieldChanged(txtInSituCrackVelocity.Text, currentRecord.InSituCrackVelocity, "F2"))
            {
                changedFields.Add("In-Situ Crack Velocity");
                txtInSituCrackVelocity.ForeColor = Color.Red;
                txtInSituCrackVelocity.Font = new Font(txtInSituCrackVelocity.Font, FontStyle.Bold);
            }

            // Check Local Strengths
            if (IsFieldChanged(txtStaticTensile.Text, currentRecord.StaticTensile, "F2"))
            {
                changedFields.Add("Static Tensile Strength");
                txtStaticTensile.ForeColor = Color.Red;
                txtStaticTensile.Font = new Font(txtStaticTensile.Font, FontStyle.Bold);
            }

            if (IsFieldChanged(txtStaticCompressive.Text, currentRecord.StaticCompressive, "F2"))
            {
                changedFields.Add("Static Compressive Strength");
                txtStaticCompressive.ForeColor = Color.Red;
                txtStaticCompressive.Font = new Font(txtStaticCompressive.Font, FontStyle.Bold);
            }

            if (IsFieldChanged(txtDynamicTensile.Text, currentRecord.DynamicTensile, "F2"))
            {
                changedFields.Add("Dynamic Tensile Strength");
                txtDynamicTensile.ForeColor = Color.Red;
                txtDynamicTensile.Font = new Font(txtDynamicTensile.Font, FontStyle.Bold);
            }

            if (IsFieldChanged(txtDynamicCompressive.Text, currentRecord.DynamicCompressive, "F2"))
            {
                changedFields.Add("Dynamic Compressive Strength");
                txtDynamicCompressive.ForeColor = Color.Red;
                txtDynamicCompressive.Font = new Font(txtDynamicCompressive.Font, FontStyle.Bold);
            }

            if (IsFieldChanged(txtInSituTensile.Text, currentRecord.InSituTensile, "F2"))
            {
                changedFields.Add("In-Situ Tensile Strength");
                txtInSituTensile.ForeColor = Color.Red;
                txtInSituTensile.Font = new Font(txtInSituTensile.Font, FontStyle.Bold);
            }

            if (IsFieldChanged(txtInSituCompressive.Text, currentRecord.InSituCompressive, "F2"))
            {
                changedFields.Add("In-Situ Compressive Strength");
                txtInSituCompressive.ForeColor = Color.Red;
                txtInSituCompressive.Font = new Font(txtInSituCompressive.Font, FontStyle.Bold);
            }

            return changedFields;
        }

        /// <summary>
        /// Helper method to check if a field value has changed from the database value
        /// </summary>
        private bool IsFieldChanged(string fieldText, double? databaseValue, string format)
        {
            // If field is empty
            if (string.IsNullOrWhiteSpace(fieldText))
            {
                // Changed if database had a value
                return databaseValue.HasValue;
            }

            // If field has a value
            if (double.TryParse(fieldText, out double fieldValue))
            {
                // Changed if database had no value or different value
                if (!databaseValue.HasValue)
                    return true;

                // Compare with formatted values to avoid floating point precision issues
                string fieldFormatted = fieldValue.ToString(format);
                string dbFormatted = databaseValue.Value.ToString(format);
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
            txtSpecificDensity.ForeColor = Color.Black;
            txtSpecificDensity.Font = regularFont;
            txtJRC.ForeColor = Color.Black;
            txtJRC.Font = regularFont;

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
            txtInSituCrackVelocity.ForeColor = Color.Black;
            txtInSituCrackVelocity.Font = regularFont;
            txtDynamicPWaveVelocity.ForeColor = Color.Black;
            txtDynamicPWaveVelocity.Font = regularFont;
            txtDynamicSWaveVelocity.ForeColor = Color.Black;
            txtDynamicSWaveVelocity.Font = regularFont;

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
                    // Clear any field highlights before loading
                    ClearFieldHighlights();

                    // Rock/Ore Information
                    txtRockName.Text = currentRecord.RockName ?? "";
                    txtAlias.Text = currentRecord.Alias ?? "";
                    txtRockType.Text = currentRecord.RockType ?? "";
                    txtInfoSource.Text = currentRecord.InfoSource ?? "";

                    // Geology and Structure
                    txtGeologyDensity.Text = currentRecord.GeologyDensity?.ToString("F2") ?? "";
                    txtRMR.Text = currentRecord.RMR?.ToString("F2") ?? "";
                    txtRQD.Text = currentRecord.RQD?.ToString("F2") ?? "";
                    txtSpecificDensity.Text = currentRecord.SpecificDensity?.ToString("F3") ?? "";
                    txtJRC.Text = currentRecord.JRC?.ToString("F2") ?? "";

                    // Dynamic Characteristics
                    txtDynamicYoungsModulus.Text = currentRecord.DynamicYoungsModulus?.ToString("F2") ?? "";
                    txtDynamicBulkModulus.Text = currentRecord.DynamicBulkModulus?.ToString("F2") ?? "";
                    txtDynamicShearModulus.Text = currentRecord.DynamicShearModulus?.ToString("F2") ?? "";
                    txtDynamicPoissonsRatio.Text = currentRecord.DynamicPoissonsRatio?.ToString("F4") ?? "";
                    txtDynamicPWaveVelocity.Text = currentRecord.DynamicPWaveVelocity?.ToString("F2") ?? "";
                    txtDynamicSWaveVelocity.Text = currentRecord.DynamicSWaveVelocity?.ToString("F2") ?? "";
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
                DynamicPWaveVelocity = double.TryParse(txtDynamicPWaveVelocity.Text, out double dpv) ? dpv : (double?)null,
                DynamicSWaveVelocity = double.TryParse(txtDynamicSWaveVelocity.Text, out double dsv) ? dsv : (double?)null,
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

            // Calculate Wave Velocities section
            txtYoungsModulus.Clear();
            txtPoissonsRatio.Clear();
            txtDensity.Clear();
            txtDistance.Clear();

            // Calculate Modulus from Wave Velocities section
            txtPWaveVelocity.Clear();
            txtSWaveVelocity.Clear();
            txtVelocityDensity.Clear();
            txtDistanceToFace.Clear();

            // Clear results grid
            resultsData.Clear();

            // Set focus to Rock/Ore Name for new record entry
            txtRockName.Focus();
        }

        private void txtGeologyDensity_TextChanged(object sender, EventArgs e)
        {
            // Prevent circular propagation
            if (isUpdatingDensity)
                return;

            // Auto-calculate Specific Density when Bulk Density is entered
            if (double.TryParse(txtGeologyDensity.Text, out double bulkDensity) && bulkDensity > 0)
            {
                try
                {
                    double specificDensity = CalculateSpecificDensity(bulkDensity);
                    txtSpecificDensity.Text = specificDensity.ToString("F3");
                }
                catch (ArgumentException)
                {
                    txtSpecificDensity.Clear();
                }
            }
            else
            {
                txtSpecificDensity.Clear();
            }
        }

        private void txtStaticTensile_TextChanged(object sender, EventArgs e)
        {
            // Auto-calculate Dynamic Tensile Strength when Static Tensile Strength is entered
            if (double.TryParse(txtStaticTensile.Text, out double staticTensile) && staticTensile > 0)
            {
                // Get Dynamic Poisson's Ratio and Fracture Index if available
                if (double.TryParse(txtDynamicPoissonsRatio.Text, out double dynamicPoissonsRatio) && dynamicPoissonsRatio > 0 &&
                    double.TryParse(txtFractureIndex.Text, out double fractureIndex) && fractureIndex > 0)
                {
                    try
                    {
                        // Calculate DF_PP using the formula: DF_PP = e^(-2.0 * νd)
                        double decayFactorPP = ComputeDecayFactorPP(dynamicPoissonsRatio);

                        // Calculate DF_PT using the formula: DF_PT = e^(-2.0 * FractureIndex)
                        double decayFactorPT = ComputeDecayFactorPT(fractureIndex);

                        double dynamicTensile = ComputeDynamicTensileStrength(
                            staticTensile,
                            dynamicPoissonsRatio,
                            decayFactorPP,
                            decayFactorPT);

                        txtDynamicTensile.Text = dynamicTensile.ToString("F2");
                    }
                    catch (Exception)
                    {
                        txtDynamicTensile.Clear();
                    }
                }
            }
            else
            {
                txtDynamicTensile.Clear();
            }

            // Try to calculate In-Situ Crack Velocity
            TryCalculateInSituCrackVelocity();

            // Try to calculate In-Situ Tensile Strength
            TryCalculateInSituTensileStrength();
        }

        private void txtStaticCompressive_TextChanged(object sender, EventArgs e)
        {
            // Auto-calculate Dynamic Compressive Strength when Static Compressive Strength is entered
            if (double.TryParse(txtStaticCompressive.Text, out double staticCompressive) && staticCompressive > 0)
            {
                // Get Dynamic Poisson's Ratio and Fracture Index if available
                if (double.TryParse(txtDynamicPoissonsRatio.Text, out double dynamicPoissonsRatio) && dynamicPoissonsRatio > 0 &&
                    double.TryParse(txtFractureIndex.Text, out double fractureIndex) && fractureIndex > 0)
                {
                    try
                    {
                        // Calculate DF_PR using the formula: DF_PR = e^(-2.0 * νd)
                        double decayFactorPR = ComputeDecayFactorPR(dynamicPoissonsRatio);

                        // Calculate DF_PI using the formula: DF_PI = e^(-2.0 * FractureIndex)
                        double decayFactorPI = ComputeDecayFactorPI(fractureIndex);

                        double dynamicCompressive = ComputeDynamicCompressiveStrength(
                            staticCompressive,
                            dynamicPoissonsRatio,
                            decayFactorPR,
                            decayFactorPI);

                        txtDynamicCompressive.Text = dynamicCompressive.ToString("F2");
                    }
                    catch (Exception)
                    {
                        txtDynamicCompressive.Clear();
                    }
                }
            }
            else
            {
                txtDynamicCompressive.Clear();
            }

            // Try to calculate In-Situ Crack Velocity
            TryCalculateInSituCrackVelocity();
        }

        private void txtPWaveVelocity_TextChanged(object sender, EventArgs e)
        {
            // Propagate P-Wave Velocity to Dynamic Characteristics groupbox
            if (double.TryParse(txtPWaveVelocity.Text, out double vp) && vp > 0)
            {
                txtDynamicPWaveVelocity.Text = vp.ToString("F2");
            }
            else
            {
                txtDynamicPWaveVelocity.Clear();
            }
        }

        private void txtSWaveVelocity_TextChanged(object sender, EventArgs e)
        {
            // Propagate S-Wave Velocity to Dynamic Characteristics groupbox
            if (double.TryParse(txtSWaveVelocity.Text, out double vs) && vs > 0)
            {
                txtDynamicSWaveVelocity.Text = vs.ToString("F2");
            }
            else
            {
                txtDynamicSWaveVelocity.Clear();
            }

            // Try to calculate In-Situ Crack Velocity
            TryCalculateInSituCrackVelocity();
        }

        private void txtYoungsModulus_TextChanged(object sender, EventArgs e)
        {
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
            // Prevent circular propagation
            if (isUpdatingDensity)
                return;

            // Propagate Density to Geology groupbox and velocity calculation section
            if (double.TryParse(txtDensity.Text, out double density) && density > 0)
            {
                isUpdatingDensity = true;
                txtGeologyDensity.Text = density.ToString("F2");
                txtVelocityDensity.Text = density.ToString("F2");
                isUpdatingDensity = false;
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
            // Try to calculate In-Situ Tensile Strength when RMR changes
            TryCalculateInSituTensileStrength();
        }

        private void txtRQD_TextChanged(object sender, EventArgs e)
        {
            // Try to calculate In-Situ Tensile Strength when RQD changes
            TryCalculateInSituTensileStrength();
        }

        private void txtJRC_TextChanged(object sender, EventArgs e)
        {
            // Try to calculate In-Situ Tensile Strength when JRC changes
            TryCalculateInSituTensileStrength();
        }

        private void txtDynamicYoungsModulus_TextChanged(object sender, EventArgs e)
        {
            // Try to calculate In-Situ Crack Velocity when Young's Modulus changes
            TryCalculateInSituCrackVelocity();

            // Try to calculate In-Situ Tensile Strength when Young's Modulus changes
            TryCalculateInSituTensileStrength();
        }

        private void txtDynamicBulkModulus_TextChanged(object sender, EventArgs e)
        {
            // Try to calculate In-Situ Tensile Strength when Bulk Modulus changes
            TryCalculateInSituTensileStrength();
        }

        private void txtDynamicShearModulus_TextChanged(object sender, EventArgs e)
        {
            // Try to calculate In-Situ Crack Velocity when Shear Modulus changes
            TryCalculateInSituCrackVelocity();
        }

        private void txtDynamicPoissonsRatio_TextChanged(object sender, EventArgs e)
        {
            // Try to calculate In-Situ Crack Velocity when Poisson's Ratio changes
            TryCalculateInSituCrackVelocity();

            // Try to calculate In-Situ Tensile Strength when Poisson's Ratio changes
            TryCalculateInSituTensileStrength();
        }

        private void txtFractureIndex_TextChanged(object sender, EventArgs e)
        {
            // Try to calculate In-Situ Crack Velocity when Fracture Index changes
            TryCalculateInSituCrackVelocity();

            // Try to calculate In-Situ Tensile Strength when Fracture Index changes
            TryCalculateInSituTensileStrength();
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
