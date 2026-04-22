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
using System.Runtime.InteropServices;
using System.Reflection;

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
            // 1 - e^( - ( 1 / (3 * (1 - 2 * PoissonsRatio)) ) )
            double denominator = 3.0 * (1.0 - 2.0 * poissonsRatio);
            double expTerm1 = 1.0 - Math.Pow(Math.E, -(1.0 / denominator));

            // Second exponential term (with NEGATIVE exponent):
            // e^( -(YoungsModulus / BulkModulus) )
            double expTerm2 = Math.Pow(Math.E, -(youngsModulus / bulkModulus));

            // Final equation
            double fractureIndex = expTerm1 * expTerm2;

            return fractureIndex;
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
        /// DCS = (StaticCompressiveStrength × e^(1 - ν)) / √(DF_PP + DF_PT)
        /// </summary>
        /// <param name="staticCompressiveStrength">Static Compressive Strength (MPa)</param>
        /// <param name="poissonsRatio">Poisson's Ratio (dimensionless)</param>
        /// <param name="fractureIndex">Fracture Index (dimensionless)</param>
        /// <returns>Dynamic Compressive Strength (MPa)</returns>
        private double ComputeDynamicCompressiveStrength(
            double staticCompressiveStrength,
            double poissonsRatio,
            double fractureIndex)
        {
            // Calculate decay factors
            double decayFactorPP = ComputeDecayFactorPP(poissonsRatio);
            double decayFactorPT = ComputeDecayFactorPT(fractureIndex);

            // Calculate numerator: StaticCompressive × e^(1 - ν)
            double numerator = staticCompressiveStrength * Math.Pow(Math.E, 1.0 - poissonsRatio);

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
        /// Computes the In-Situ Crack Velocity (m/s) using:
        /// CrackVelocity = SWaveVelocity × (1/FractureIndex) × (InSituDynamicsTS/InSituDynamicsCS) × DecayFactor_TB × BreakRate
        /// where DecayFactor_TB = e^(1-ν) / e^(1+ν)
        /// </summary>
        /// <param name="sWaveVelocity">S-Wave Velocity (m/s)</param>
        /// <param name="fractureIndex">Fracture Index (dimensionless)</param>
        /// <param name="inSituDynamicTS">In-Situ Dynamic Tensile Strength (MPa)</param>
        /// <param name="inSituDynamicCS">In-Situ Dynamic Compressive Strength (MPa)</param>
        /// <param name="poissonsRatio">Poisson's Ratio (dimensionless)</param>
        /// <param name="breakRate">Break Rate (dimensionless)</param>
        /// <returns>In-Situ Crack Velocity (m/s)</returns>
        private double ComputeInSituCrackVelocity(
            double sWaveVelocity,
            double fractureIndex,
            double inSituDynamicTS,
            double inSituDynamicCS,
            double poissonsRatio,
            double breakRate)
        {
            // Term 1: 1 / FractureIndex
            double invFI = 1.0 / fractureIndex;

            // Term 2: InSituDynamicTS / InSituDynamicCS
            double strengthRatio = inSituDynamicTS / inSituDynamicCS;

            // Term 3: DecayFactor_TB (same as DF_PP) = e^(1-ν) / e^(1+ν)
            double decayFactorTB = ComputeDecayFactorPP(poissonsRatio);

            // Final calculation
            return sWaveVelocity * invFI * strengthRatio * decayFactorTB * breakRate;
        }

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
        /// Requires: Static Compressive, Poisson's Ratio, Fracture Index
        /// </summary>
        private void TryCalculateDynamicCompressiveStrength()
        {
            // Check if all required parameters are available
            bool hasStaticCompressive = double.TryParse(txtStaticCompressive.Text, out double staticCompressive) && staticCompressive > 0;
            bool hasPoissonsRatio = double.TryParse(txtDynamicPoissonsRatio.Text, out double poissonsRatio) && poissonsRatio > 0;
            bool hasFractureIndex = double.TryParse(txtFractureIndex.Text, out double fractureIndex) && fractureIndex > 0;

            if (hasStaticCompressive && hasPoissonsRatio && hasFractureIndex)
            {
                try
                {
                    double dynamicCompressive = ComputeDynamicCompressiveStrength(
                        staticCompressive,
                        poissonsRatio,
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
            bool hasFractureIndex = double.TryParse(txtFractureIndex.Text, out double fractureIndex) && fractureIndex > 0;
            bool hasPoissonsRatio = double.TryParse(txtDynamicPoissonsRatio.Text, out double poissonsRatio) && poissonsRatio > 0;
            bool hasJRC = double.TryParse(txtJRC.Text, out double jrcValue) && jrcValue >= 0;
            bool hasRMR = double.TryParse(txtRMR.Text, out double rmrValue) && rmrValue >= 0;
            bool hasRQD = double.TryParse(txtRQD.Text, out double rqdValue) && rqdValue >= 0;
            bool hasYoungsModulus = double.TryParse(txtDynamicYoungsModulus.Text, out double youngsModulus) && youngsModulus > 0;
            bool hasBulkModulus = double.TryParse(txtDynamicBulkModulus.Text, out double bulkModulus) && bulkModulus > 0;

            if (hasStaticTensile && hasFractureIndex && hasPoissonsRatio &&
                hasJRC && hasRMR && hasRQD && hasYoungsModulus && hasBulkModulus)
            {
                try
                {
                    // Calculate Break Rate and Elasticity Index
                    double breakRate = ComputeBreakRate(fractureIndex, poissonsRatio);
                    double elasticityIndex = ComputeElasticityIndex(youngsModulus, bulkModulus);

                    double inSituTensile = ComputeInSituDynamicTensileStrength(
                        staticTensile,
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
            bool hasFractureIndex = double.TryParse(txtFractureIndex.Text, out double fractureIndex) && fractureIndex > 0;
            bool hasPoissonsRatio = double.TryParse(txtDynamicPoissonsRatio.Text, out double poissonsRatio) && poissonsRatio > 0;
            bool hasJRC = double.TryParse(txtJRC.Text, out double jrcValue) && jrcValue >= 0;
            bool hasRMR = double.TryParse(txtRMR.Text, out double rmrValue) && rmrValue >= 0;
            bool hasRQD = double.TryParse(txtRQD.Text, out double rqdValue) && rqdValue >= 0;
            bool hasYoungsModulus = double.TryParse(txtDynamicYoungsModulus.Text, out double youngsModulus) && youngsModulus > 0;
            bool hasBulkModulus = double.TryParse(txtDynamicBulkModulus.Text, out double bulkModulus) && bulkModulus > 0;

            if (hasStaticCompressive && hasFractureIndex && hasPoissonsRatio &&
                hasJRC && hasRMR && hasRQD && hasYoungsModulus && hasBulkModulus)
            {
                try
                {
                    // Calculate Break Rate and Elasticity Index
                    double breakRate = ComputeBreakRate(fractureIndex, poissonsRatio);
                    double elasticityIndex = ComputeElasticityIndex(youngsModulus, bulkModulus);

                    double inSituCompressive = ComputeInSituDynamicCompressiveStrength(
                        staticCompressive,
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

        /// <summary>
        /// Attempts to calculate In-Situ Crack Velocity when all required parameters are available.
        /// Requires: S-Wave Velocity, Fracture Index, In-Situ Dynamic TS, In-Situ Dynamic CS, Poisson's Ratio
        /// </summary>
        private void TryCalculateInSituCrackVelocity()
        {
            // Check if all required parameters are available
            bool hasSWaveVelocity = double.TryParse(txtDynamicSWaveVelocity.Text, out double sWaveVelocity) && sWaveVelocity > 0;
            bool hasFractureIndex = double.TryParse(txtFractureIndex.Text, out double fractureIndex) && fractureIndex > 0;
            bool hasInSituTensile = double.TryParse(txtInSituTensile.Text, out double inSituTensile) && inSituTensile > 0;
            bool hasInSituCompressive = double.TryParse(txtInSituCompressive.Text, out double inSituCompressive) && inSituCompressive > 0;
            bool hasPoissonsRatio = double.TryParse(txtDynamicPoissonsRatio.Text, out double poissonsRatio) && poissonsRatio > 0;

            if (hasSWaveVelocity && hasFractureIndex && hasInSituTensile && hasInSituCompressive && hasPoissonsRatio)
            {
                try
                {
                    // Calculate Break Rate
                    double breakRate = ComputeBreakRate(fractureIndex, poissonsRatio);

                    double crackVelocity = ComputeInSituCrackVelocity(
                        sWaveVelocity,
                        fractureIndex,
                        inSituTensile,
                        inSituCompressive,
                        poissonsRatio,
                        breakRate);

                    txtInSituCrackVelocity.Text = crackVelocity.ToString("F2");
                }
                catch (Exception)
                {
                    txtInSituCrackVelocity.Clear();
                }
            }
            else
            {
                txtInSituCrackVelocity.Clear();
            }
        }

        // REMOVED: TryCalculateInSituCrackVelocity - All strength calculation methods deleted

        // NOTE: TryCalculateDynamicStrengths() method has been REMOVED
        // Dynamic Tensile is ONLY calculated in txtStaticTensile_TextChanged
        // Dynamic Compressive is ONLY calculated in txtStaticCompressive_TextChanged
        // This prevents unwanted cross-calculations between strength types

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
                if (vp < 2000 || vp > 7000)
                {
                    MessageBox.Show($"Calculated P-wave velocity ({vp:F2} m/s) is outside the expected range (2000-7000 m/s).\n\nPlease check your input values.", "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                if (vs < 1500 || vs > 5500)
                {
                    MessageBox.Show($"Calculated S-wave velocity ({vs:F2} m/s) is outside the expected range (1500-5500 m/s).\n\nPlease check your input values.", "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

                // Note: In-Situ strength calculations removed - will be reimplemented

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
                if (vp < 2000 || vp > 7000)
                {
                    MessageBox.Show("P-Wave Velocity must be between 2000 and 7000 m/s.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPWaveVelocity.Focus();
                    return;
                }

                if (vs < 1500 || vs > 5000)
                {
                    MessageBox.Show("S-Wave Velocity must be between 1500 and 5000 m/s.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

                // Note: In-Situ strength calculations removed - will be reimplemented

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
            txtDistance.Text = "1";

            // Calculate Modulus from Wave Velocities section
            txtPWaveVelocity.Clear();
            txtSWaveVelocity.Clear();
            txtVelocityDensity.Clear();
            txtDistanceToFace.Text = "1";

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

            // Auto-calculate Specific Volume when Bulk Density is entered
            if (double.TryParse(txtGeologyDensity.Text, out double bulkDensity) && bulkDensity > 0)
            {
                try
                {
                    double specificVolume = CalculateSpecificVolume(bulkDensity);
                    txtSpecificDensity.Text = specificVolume.ToString("F6");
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
            // Calculate Dynamic Tensile Strength when Static Tensile is entered
            TryCalculateDynamicTensileStrength();

            // Also try to calculate In-Situ Dynamic Tensile
            TryCalculateInSituDynamicTensileStrength();

            // Try to calculate In-Situ Crack Velocity
            TryCalculateInSituCrackVelocity();
        }

        private void txtStaticCompressive_TextChanged(object sender, EventArgs e)
        {
            // Calculate Dynamic Compressive Strength when Static Compressive is entered
            TryCalculateDynamicCompressiveStrength();

            // Also try to calculate In-Situ Dynamic Compressive
            TryCalculateInSituDynamicCompressiveStrength();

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

            // Recalculate In-Situ Crack Velocity when S-Wave Velocity changes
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
            // Recalculate In-Situ strengths when RMR changes
            TryCalculateInSituDynamicTensileStrength();
            TryCalculateInSituDynamicCompressiveStrength();
            TryCalculateInSituCrackVelocity();
        }

        private void txtRQD_TextChanged(object sender, EventArgs e)
        {
            // Recalculate In-Situ strengths when RQD changes
            TryCalculateInSituDynamicTensileStrength();
            TryCalculateInSituDynamicCompressiveStrength();
            TryCalculateInSituCrackVelocity();
        }

        private void txtJRC_TextChanged(object sender, EventArgs e)
        {
            // Recalculate In-Situ strengths when JRC changes
            TryCalculateInSituDynamicTensileStrength();
            TryCalculateInSituDynamicCompressiveStrength();
            TryCalculateInSituCrackVelocity();
        }

        private void txtDynamicYoungsModulus_TextChanged(object sender, EventArgs e)
        {
            // Recalculate In-Situ strengths when Young's Modulus changes
            TryCalculateInSituDynamicTensileStrength();
            TryCalculateInSituDynamicCompressiveStrength();
            TryCalculateInSituCrackVelocity();
        }

        private void txtDynamicBulkModulus_TextChanged(object sender, EventArgs e)
        {
            // Recalculate In-Situ strengths when Bulk Modulus changes
            TryCalculateInSituDynamicTensileStrength();
            TryCalculateInSituDynamicCompressiveStrength();
            TryCalculateInSituCrackVelocity();
        }

        private void txtDynamicShearModulus_TextChanged(object sender, EventArgs e)
        {
            // Note: Shear Modulus doesn't directly affect strength calculations
        }

        private void txtDynamicPoissonsRatio_TextChanged(object sender, EventArgs e)
        {
            // Recalculate In-Situ strengths when Poisson's Ratio changes
            // Note: Dynamic strengths are NOT recalculated here - they only calculate when Static values change
            TryCalculateInSituDynamicTensileStrength();
            TryCalculateInSituDynamicCompressiveStrength();
            TryCalculateInSituCrackVelocity();
        }

        private void txtFractureIndex_TextChanged(object sender, EventArgs e)
        {
            // Recalculate In-Situ strengths when Fracture Index changes
            // Note: Dynamic strengths are NOT recalculated here - they only calculate when Static values change
            TryCalculateInSituDynamicTensileStrength();
            TryCalculateInSituDynamicCompressiveStrength();
            TryCalculateInSituCrackVelocity();
        }

        private void btnGraphicsValues_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate that Rock Name is not blank
                if (string.IsNullOrWhiteSpace(txtRockName.Text))
                {
                    MessageBox.Show(
                        "Rock Name field is blank!\n\n" +
                        "Please enter a rock or ore name before opening Graphics Values.\n\n" +
                        "The rock name is required to display correlation results.",
                        "Rock Name Required",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    // Set focus to the Rock Name field
                    txtRockName.Focus();
                    return;
                }

                // Open the Graphics Values form as a dialog, passing reference to this form
                using (GraphicsValues graphicsForm = new GraphicsValues(this))
                {
                    graphicsForm.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening Graphics Values form: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEstimateValues_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate that Rock Name is not blank
                if (string.IsNullOrWhiteSpace(txtRockName.Text))
                {
                    MessageBox.Show(
                        "Rock Name field is blank!\n\n" +
                        "Please enter a rock or ore name (e.g., 'weathered granite', 'fresh basalt', 'fractured limestone') " +
                        "to estimate RMR, RQD, and JRC values.",
                        "Rock Name Required",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    // Set focus to the Rock Name field
                    txtRockName.Focus();
                    return;
                }

                // Create estimator and get estimates
                RockTypeEstimator estimator = new RockTypeEstimator();
                RMREstimate estimate = estimator.EstimateFromRockName(txtRockName.Text);

                // Check if rock type is AI-matched
                if (estimate.RockType.Contains("(AI Match"))
                {
                    // Show information dialog for AI-matched type
                    string matchPercentage = estimate.RockType.Substring(estimate.RockType.IndexOf(":") + 1).Replace(")", "").Trim();
                    string actualRockType = estimate.RockType.Substring(0, estimate.RockType.IndexOf("(")).Trim();

                    DialogResult aiResult = MessageBox.Show(
                        $"🤖 AI Rock Type Detection\n\n" +
                        $"Input: '{txtRockName.Text}'\n" +
                        $"AI Matched To: {actualRockType}\n" +
                        $"Confidence: {matchPercentage}\n\n" +
                        $"The AI system has found a similar rock type in the database.\n\n" +
                        $"Estimated Properties:\n" +
                        $"• RMR Range: {estimate.RMRMin}-{estimate.RMRMax}\n" +
                        $"• Rock Quality: {estimate.RockQualityDescription}\n\n" +
                        "Would you like to view detailed estimates for this match?",
                        "AI Rock Type Match Found",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Information);

                    if (aiResult == DialogResult.No)
                    {
                        txtRockName.Focus();
                        txtRockName.SelectAll();
                        return;
                    }
                }
                // Check if rock type is unknown
                else if (estimate.RockType == "Unknown")
                {
                    // Show warning dialog for unknown rock type
                    DialogResult unknownResult = MessageBox.Show(
                        $"❌ Unknown Rock Type: '{txtRockName.Text}'\n\n" +
                        "The rock type could not be identified, and the AI system\n" +
                        "could not find a similar match in the database.\n\n" +
                        "Conservative estimates will be provided:\n" +
                        $"• RMR Range: {estimate.RMRMin}-{estimate.RMRMax}\n" +
                        $"• Rock Quality: {estimate.RockQualityDescription}\n\n" +
                        "Supported rock types include:\n" +
                        "• Igneous: Granite, Basalt, Diorite, Gabbro, Rhyolite, Andesite\n" +
                        "• Metamorphic: Gneiss, Schist, Slate, Marble, Quartzite\n" +
                        "• Sedimentary: Limestone, Sandstone, Shale, Mudstone, Conglomerate\n" +
                        "• Ores: Iron Ore, Hematite, Magnetite, Coal, Bauxite\n\n" +
                        "💡 TIP: Try using a more common rock name or check spelling.\n\n" +
                        "Would you like to continue with conservative estimates?",
                        "Unknown Rock Type - No AI Match",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (unknownResult == DialogResult.No)
                    {
                        // User chose not to continue, set focus back to rock name
                        txtRockName.Focus();
                        txtRockName.SelectAll();
                        return;
                    }
                }

                // Show results in DataGridView form
                using (RockEstimateResults resultsForm = new RockEstimateResults())
                {
                    resultsForm.ShowEstimate(estimate, txtRockName.Text);
                    DialogResult result = resultsForm.ShowDialog(this);

                    // If user clicked Apply, update the textboxes
                    if (result == DialogResult.OK && resultsForm.ApplyValues)
                    {
                        txtRMR.Text = estimate.MostLikelyRMR.ToString();
                        txtRQD.Text = estimate.MostLikelyRQD.ToString("F1");
                        txtJRC.Text = estimate.MostLikelyJRC.ToString("F1");
                    }
                }
            }
            catch (ArgumentException argEx)
            {
                MessageBox.Show(argEx.Message, "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error estimating values: {ex.Message}", "Estimation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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

        private void button1_Click(object sender, EventArgs e)
        {
            if (currentRecord == null)
            {
                MessageBox.Show("No record loaded. Please load or create a record first.", "No Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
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
                        System.Diagnostics.Process.Start("https://www.microsoft.com/en-us/microsoft-365/excel");
                    }
                    catch { }
                }
                return;
            }

            try
            {
                // Create SaveFileDialog to let user choose export location
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Excel Workbook (*.xlsx)|*.xlsx|Excel 97-2003 Workbook (*.xls)|*.xls";
                saveFileDialog.FilterIndex = 1;
                saveFileDialog.FileName = $"{currentRecord.RockName ?? "RockData"}_Export_{DateTime.Now:yyyyMMdd_HHmmss}";
                saveFileDialog.Title = "Export to Excel";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string exportedFilePath = saveFileDialog.FileName;

                    // Check if Excel is already running
                    bool wasExcelRunning = IsExcelRunning();

                    // Export and get whether workbook was left open
                    bool workbookLeftOpen = ExportToExcel(exportedFilePath, wasExcelRunning);

                    // Only ask to open the file if the workbook was not left open in Excel
                    if (!workbookLeftOpen)
                    {
                        DialogResult openResult = MessageBox.Show(
                            $"Data exported successfully to:\n{exportedFilePath}\n\n" +
                            "Would you like to open the Excel file now?",
                            "Export Successful",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Information);

                        if (openResult == DialogResult.Yes)
                        {
                            try
                            {
                                System.Diagnostics.Process.Start(exportedFilePath);
                            }
                            catch (Exception openEx)
                            {
                                MessageBox.Show($"Could not open the file:\n{openEx.Message}", "Open Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                    }
                    else
                    {
                        // Workbook is already open in Excel, just show success message
                        MessageBox.Show($"Data exported successfully to:\n{exportedFilePath}\n\nThe workbook is now open in Excel.", 
                            "Export Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error exporting to Excel:\n{ex.Message}", "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Ensure progress bar is hidden and reset
                progressBarSave.Visible = false;
                progressBarSave.Value = 0;
            }
        }

        /// <summary>
        /// Checks if Excel is currently running
        /// </summary>
        private bool IsExcelRunning()
        {
            try
            {
                object excelApp = Marshal.GetActiveObject("Excel.Application");
                if (excelApp != null)
                {
                    Marshal.ReleaseComObject(excelApp);
                    return true;
                }
            }
            catch
            {
                // Excel is not running
            }
            return false;
        }

        private bool ExportToExcel(string filePath, bool keepExcelOpen = false)
        {
            object excelApp = null;
            object workbook = null;
            object worksheet = null;
            bool workbookLeftOpen = false;

            try
            {
                // Initialize and show progress bar
                progressBarSave.Visible = true;
                progressBarSave.Minimum = 0;
                progressBarSave.Maximum = 100;
                progressBarSave.Value = 0;
                Application.DoEvents();

                // Update progress: Starting Excel
                UpdateProgress(5, "Starting Excel...");

                // Create Excel application using late binding
                Type excelType = Type.GetTypeFromProgID("Excel.Application");
                if (excelType == null)
                {
                    throw new Exception("Microsoft Excel is not installed on this computer.");
                }

                // Always create a new Excel instance for the export to avoid COM interop issues
                excelApp = Activator.CreateInstance(excelType);

                // Set Excel properties - always start hidden
                excelType.InvokeMember("Visible", BindingFlags.SetProperty, null, excelApp, new object[] { false });
                excelType.InvokeMember("DisplayAlerts", BindingFlags.SetProperty, null, excelApp, new object[] { false });

                UpdateProgress(15, "Creating workbook...");

                // Get Workbooks collection and add new workbook
                object workbooks = excelType.InvokeMember("Workbooks", BindingFlags.GetProperty, null, excelApp, null);
                workbook = workbooks.GetType().InvokeMember("Add", BindingFlags.InvokeMethod, null, workbooks, null);

                UpdateProgress(25, "Setting up worksheet...");

                // Get first worksheet
                object worksheets = workbook.GetType().InvokeMember("Worksheets", BindingFlags.GetProperty, null, workbook, null);
                worksheet = worksheets.GetType().InvokeMember("Item", BindingFlags.GetProperty, null, worksheets, new object[] { 1 });

                // Set worksheet name
                worksheet.GetType().InvokeMember("Name", BindingFlags.SetProperty, null, worksheet, new object[] { "Rock Properties" });

                UpdateProgress(30, "Preparing data...");

                // Define all parameters and their values
                var parameters = new List<Tuple<string, string>>
                {
                    new Tuple<string, string>("Id", currentRecord.Id.ToString()),
                    new Tuple<string, string>("Rock Name", currentRecord.RockName ?? ""),
                    new Tuple<string, string>("Alias", currentRecord.Alias ?? ""),
                    new Tuple<string, string>("Rock Type", currentRecord.RockType ?? ""),
                    new Tuple<string, string>("Info Source", currentRecord.InfoSource ?? ""),
                    new Tuple<string, string>("Geology Density", FormatValue(currentRecord.GeologyDensity)),
                    new Tuple<string, string>("RMR", FormatValue(currentRecord.RMR)),
                    new Tuple<string, string>("RQD", FormatValue(currentRecord.RQD)),
                    new Tuple<string, string>("Specific Density", FormatValue(currentRecord.SpecificDensity)),
                    new Tuple<string, string>("JRC", FormatValue(currentRecord.JRC)),
                    new Tuple<string, string>("Dynamic Young's Modulus", FormatValue(currentRecord.DynamicYoungsModulus)),
                    new Tuple<string, string>("Dynamic Bulk Modulus", FormatValue(currentRecord.DynamicBulkModulus)),
                    new Tuple<string, string>("Dynamic Shear Modulus", FormatValue(currentRecord.DynamicShearModulus)),
                    new Tuple<string, string>("Dynamic Poisson's Ratio", FormatValue(currentRecord.DynamicPoissonsRatio)),
                    new Tuple<string, string>("Dynamic P-Wave Velocity", FormatValue(currentRecord.DynamicPWaveVelocity)),
                    new Tuple<string, string>("Dynamic S-Wave Velocity", FormatValue(currentRecord.DynamicSWaveVelocity)),
                    new Tuple<string, string>("Fracture Index", FormatValue(currentRecord.FractureIndex)),
                    new Tuple<string, string>("In-Situ Crack Velocity", FormatValue(currentRecord.InSituCrackVelocity)),
                    new Tuple<string, string>("Static Tensile", FormatValue(currentRecord.StaticTensile)),
                    new Tuple<string, string>("Static Compressive", FormatValue(currentRecord.StaticCompressive)),
                    new Tuple<string, string>("Dynamic Tensile", FormatValue(currentRecord.DynamicTensile)),
                    new Tuple<string, string>("Dynamic Compressive", FormatValue(currentRecord.DynamicCompressive)),
                    new Tuple<string, string>("In-Situ Tensile", FormatValue(currentRecord.InSituTensile)),
                    new Tuple<string, string>("In-Situ Compressive", FormatValue(currentRecord.InSituCompressive)),
                    new Tuple<string, string>("Date Created", currentRecord.DateCreated.ToString("yyyy-MM-dd HH:mm:ss")),
                    new Tuple<string, string>("Date Modified", currentRecord.DateModified.ToString("yyyy-MM-dd HH:mm:ss"))
                };

                UpdateProgress(40, "Writing headers...");

                // Get Cells object
                object cells = worksheet.GetType().InvokeMember("Cells", BindingFlags.GetProperty, null, worksheet, null);

                // Write headers
                SetCellValue(cells, 1, 1, "#");
                SetCellValue(cells, 1, 2, "Parameter");
                SetCellValue(cells, 1, 3, "Value");

                UpdateProgress(45, "Formatting headers...");

                // Format header row
                object headerRange = GetRange(worksheet, 1, 1, 1, 3);
                object headerFont = headerRange.GetType().InvokeMember("Font", BindingFlags.GetProperty, null, headerRange, null);
                headerFont.GetType().InvokeMember("Bold", BindingFlags.SetProperty, null, headerFont, new object[] { true });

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
                    row++;

                    // Update progress for data writing (50% to 75%)
                    if (i % 3 == 0) // Update every 3 rows to reduce overhead
                    {
                        int progress = 50 + (int)((i / (double)totalParams) * 25);
                        UpdateProgress(progress, $"Writing data ({i + 1}/{totalParams})...");
                    }
                }

                UpdateProgress(80, "Auto-fitting columns...");

                // Auto-fit columns
                object columns = worksheet.GetType().InvokeMember("Columns", BindingFlags.GetProperty, null, worksheet, null);
                for (int col = 1; col <= 3; col++)
                {
                    object column = columns.GetType().InvokeMember("Item", BindingFlags.GetProperty, null, columns, new object[] { col });
                    column.GetType().InvokeMember("AutoFit", BindingFlags.InvokeMethod, null, column, null);
                    Marshal.ReleaseComObject(column);
                }

                UpdateProgress(85, "Formatting parameters...");

                // Format parameter column (bold)
                object paramRange = GetRange(worksheet, 2, 2, row - 1, 2);
                object paramFont = paramRange.GetType().InvokeMember("Font", BindingFlags.GetProperty, null, paramRange, null);
                paramFont.GetType().InvokeMember("Bold", BindingFlags.SetProperty, null, paramFont, new object[] { true });
                Marshal.ReleaseComObject(paramFont);
                Marshal.ReleaseComObject(paramRange);

                UpdateProgress(90, "Saving workbook...");

                // Save workbook
                workbook.GetType().InvokeMember("SaveAs", BindingFlags.InvokeMethod, null, workbook, new object[] { filePath });

                UpdateProgress(95, "Finalizing...");

                // If Excel was already running, ask user if they want to keep the workbook open
                if (keepExcelOpen)
                {
                    DialogResult keepOpenResult = MessageBox.Show(
                        "Excel is currently running.\n\n" +
                        "Would you like to keep the exported workbook open in Excel?\n\n" +
                        "Click Yes to view the workbook immediately,\n" +
                        "or No to close the workbook (file will still be saved).",
                        "Keep Workbook Open?",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (keepOpenResult == DialogResult.Yes)
                    {
                        // Make Excel visible and activate the workbook
                        excelType.InvokeMember("Visible", BindingFlags.SetProperty, null, excelApp, new object[] { true });
                        workbook.GetType().InvokeMember("Activate", BindingFlags.InvokeMethod, null, workbook, null);

                        // Workbook is left open for the user
                        workbookLeftOpen = true;
                        UpdateProgress(100, "Export complete!");
                    }
                    else
                    {
                        // Close the workbook and quit this Excel instance
                        workbook.GetType().InvokeMember("Close", BindingFlags.InvokeMethod, null, workbook, new object[] { false });
                        excelType.InvokeMember("Quit", BindingFlags.InvokeMethod, null, excelApp, null);
                        UpdateProgress(100, "Export complete!");
                    }
                }
                else
                {
                    // Excel was not running, close everything
                    workbook.GetType().InvokeMember("Close", BindingFlags.InvokeMethod, null, workbook, null);
                    excelType.InvokeMember("Quit", BindingFlags.InvokeMethod, null, excelApp, null);
                    UpdateProgress(100, "Export complete!");
                }

                Marshal.ReleaseComObject(headerFont);
                Marshal.ReleaseComObject(headerInterior);
                Marshal.ReleaseComObject(headerRange);
                Marshal.ReleaseComObject(cells);
                Marshal.ReleaseComObject(columns);

                return workbookLeftOpen;
            }
            finally
            {
                // Release COM objects
                if (worksheet != null) Marshal.ReleaseComObject(worksheet);
                if (workbook != null) Marshal.ReleaseComObject(workbook);
                if (excelApp != null) Marshal.ReleaseComObject(excelApp);

                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
        }

        private void UpdateProgress(int value, string status = "")
        {
            if (value >= progressBarSave.Minimum && value <= progressBarSave.Maximum)
            {
                progressBarSave.Value = value;
            }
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

        private void txtInSituCompressive_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblStaticTensile_Click(object sender, EventArgs e)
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
}
