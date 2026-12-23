using System;
using System.Drawing;
using System.Windows.Forms;

namespace RockOrePropertiesDatabase
{
    public partial class GraphicsValues : Form
    {
        private Random random;
        private Form1 mainForm;

        public GraphicsValues()
        {
            InitializeComponent();
            ButtonSelectionHighlighter.Apply(this);
            random = new Random();
            InitializeRMRGrid();
        }

        public GraphicsValues(Form1 parentForm) : this()
        {
            mainForm = parentForm;
        }

        private void InitializeRMRGrid()
        {
            // Configure grid settings
            gridRMR.AllowUserToAddRows = false;
            gridRMR.AllowUserToDeleteRows = false;
            gridRMR.ReadOnly = true;
            gridRMR.AutoGenerateColumns = false;
            gridRMR.RowHeadersVisible = false;
            gridRMR.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridRMR.BackgroundColor = System.Drawing.Color.White;
            gridRMR.Font = new System.Drawing.Font("Tahoma", 8.25F, FontStyle.Bold);

            // Clear any existing columns
            gridRMR.Columns.Clear();

            // Add RMR column
            DataGridViewTextBoxColumn colRMR = new DataGridViewTextBoxColumn();
            colRMR.Name = "RMR";
            colRMR.HeaderText = "RMR";
            colRMR.Width = 100;
            colRMR.ReadOnly = true;
            colRMR.DefaultCellStyle.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);
            gridRMR.Columns.Add(colRMR);

            // Add Rock Quality column
            DataGridViewTextBoxColumn colRockQuality = new DataGridViewTextBoxColumn();
            colRockQuality.Name = "RockQuality";
            colRockQuality.HeaderText = "Rock Quality";
            colRockQuality.Width = 180;
            colRockQuality.ReadOnly = true;
            colRockQuality.DefaultCellStyle.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);
            gridRMR.Columns.Add(colRockQuality);

            // Add third column for RMR values
            DataGridViewTextBoxColumn colColumn3 = new DataGridViewTextBoxColumn();
            colColumn3.Name = "Column3";
            colColumn3.HeaderText = "Value";
            colColumn3.Width = 40;
            colColumn3.ReadOnly = true;
            colColumn3.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colColumn3.DefaultCellStyle.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);
            gridRMR.Columns.Add(colColumn3);

            // Set header font to bold
            gridRMR.ColumnHeadersDefaultCellStyle.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);

            // Add RMR data rows
            gridRMR.Rows.Add("1-20", "VERY POOR", "");
            gridRMR.Rows.Add("21-40", "POOR", "");
            gridRMR.Rows.Add("41-60", "FAIR", "");
            gridRMR.Rows.Add("61-80", "GOOD", "");
            gridRMR.Rows.Add("81-100", "VERY GOOD", "");
        }

        private void btnRMR1_Click(object sender, EventArgs e)
        {
            // Clear all values in column 3
            for (int i = 0; i < gridRMR.Rows.Count; i++)
            {
                gridRMR.Rows[i].Cells[2].Value = "";
                gridRMR.Rows[i].Cells[2].Style.ForeColor = Color.Black;
            }

            // RMR = 1-20, generate random number in this range
            int rmr = random.Next(1, 21);

            // Display the random RMR value in column 3 of first row (index 0)
            gridRMR.Rows[0].Cells[2].Value = rmr.ToString();
            gridRMR.Rows[0].Cells[2].Style.ForeColor = Color.DarkGreen;
            gridRMR.Rows[0].Cells[2].Style.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);

            // Calculate probable RQD and JRC based on RMR
            var rqdRange = CalculateProbableRQD(rmr);
            var jrcRange = CalculateProbableJRC(rmr);

            // Show results in new form
            ShowCorrelationResults(rmr, rqdRange, jrcRange);
        }

        private void btnRMR2_Click(object sender, EventArgs e)
        {
            // Clear all values in column 3
            for (int i = 0; i < gridRMR.Rows.Count; i++)
            {
                gridRMR.Rows[i].Cells[2].Value = "";
                gridRMR.Rows[i].Cells[2].Style.ForeColor = Color.Black;
            }

            // RMR = 21-40, generate random number in this range
            int rmr = random.Next(21, 41);

            // Display the random RMR value in column 3 of second row (index 1)
            gridRMR.Rows[1].Cells[2].Value = rmr.ToString();
            gridRMR.Rows[1].Cells[2].Style.ForeColor = Color.DarkGreen;
            gridRMR.Rows[1].Cells[2].Style.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);

            // Calculate probable RQD and JRC based on RMR
            var rqdRange = CalculateProbableRQD(rmr);
            var jrcRange = CalculateProbableJRC(rmr);

            // Show results in new form
            ShowCorrelationResults(rmr, rqdRange, jrcRange);
        }

        private void btnRMR3_Click(object sender, EventArgs e)
        {
            // Clear all values in column 3
            for (int i = 0; i < gridRMR.Rows.Count; i++)
            {
                gridRMR.Rows[i].Cells[2].Value = "";
                gridRMR.Rows[i].Cells[2].Style.ForeColor = Color.Black;
            }

            // RMR = 41-60, generate random number in this range
            int rmr = random.Next(41, 61);

            // Display the random RMR value in column 3 of third row (index 2)
            gridRMR.Rows[2].Cells[2].Value = rmr.ToString();
            gridRMR.Rows[2].Cells[2].Style.ForeColor = Color.DarkGreen;
            gridRMR.Rows[2].Cells[2].Style.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);

            // Calculate probable RQD and JRC based on RMR
            var rqdRange = CalculateProbableRQD(rmr);
            var jrcRange = CalculateProbableJRC(rmr);

            // Show results in new form
            ShowCorrelationResults(rmr, rqdRange, jrcRange);
        }

        private void btnRMR4_Click(object sender, EventArgs e)
        {
            // Clear all values in column 3
            for (int i = 0; i < gridRMR.Rows.Count; i++)
            {
                gridRMR.Rows[i].Cells[2].Value = "";
                gridRMR.Rows[i].Cells[2].Style.ForeColor = Color.Black;
            }

            // RMR = 61-80, generate random number in this range
            int rmr = random.Next(61, 81);

            // Display the random RMR value in column 3 of fourth row (index 3)
            gridRMR.Rows[3].Cells[2].Value = rmr.ToString();
            gridRMR.Rows[3].Cells[2].Style.ForeColor = Color.DarkGreen;
            gridRMR.Rows[3].Cells[2].Style.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);

            // Calculate probable RQD and JRC based on RMR
            var rqdRange = CalculateProbableRQD(rmr);
            var jrcRange = CalculateProbableJRC(rmr);

            // Show results in new form
            ShowCorrelationResults(rmr, rqdRange, jrcRange);
        }

        private void btnRMR5_Click(object sender, EventArgs e)
        {
            // Clear all values in column 3
            for (int i = 0; i < gridRMR.Rows.Count; i++)
            {
                gridRMR.Rows[i].Cells[2].Value = "";
                gridRMR.Rows[i].Cells[2].Style.ForeColor = Color.Black;
            }

            // RMR = 81-100, generate random number in this range
            int rmr = random.Next(81, 101);

            // Display the random RMR value in column 3 of fifth row (index 4)
            gridRMR.Rows[4].Cells[2].Value = rmr.ToString();
            gridRMR.Rows[4].Cells[2].Style.ForeColor = Color.DarkGreen;
            gridRMR.Rows[4].Cells[2].Style.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);

            // Calculate probable RQD and JRC based on RMR
            var rqdRange = CalculateProbableRQD(rmr);
            var jrcRange = CalculateProbableJRC(rmr);

            // Show results in new form
            ShowCorrelationResults(rmr, rqdRange, jrcRange);
        }

        private void ShowCorrelationResults(int rmr, Tuple<double, double, double> rqdRange, Tuple<double, double, double> jrcRange)
        {
            using (RMRCorrelationResults resultsForm = new RMRCorrelationResults())
            {
                resultsForm.ShowResults(rmr, rqdRange, jrcRange);
                DialogResult result = resultsForm.ShowDialog(this);

                // If user clicked Close button and we have a reference to the main form, propagate values
                if (result == DialogResult.OK && mainForm != null)
                {
                    mainForm.SetRMRValue(resultsForm.RMRValue);
                    mainForm.SetRQDValue(resultsForm.MostLikelyRQD);
                    mainForm.SetJRCValue(resultsForm.MostLikelyJRC);
                }
            }
        }

        private void btnRMR6_Click(object sender, EventArgs e)
        {
            // Clear all checkmarks in column 3
            for (int i = 0; i < gridRMR.Rows.Count; i++)
            {
                gridRMR.Rows[i].Cells[2].Value = "";
                gridRMR.Rows[i].Cells[2].Style.ForeColor = Color.Black;
            }
        }

        private string GetRqdDesignationFromRmr(int rmr)
        {
            // Mapping based on typical RMR–RQD relationships
            if (rmr <= 20)
                return "0–25% (Very poor rock)";
            if (rmr <= 40)
                return "25%–50% (Poor rock)";
            if (rmr <= 60)
                return "51%–75% (Fair rock)";
            if (rmr <= 80)
                return "76%–90% (Good rock)";

            return "91%–100% (Very good rock)";
        }

        /// <summary>
        /// Calculates probable RQD range based on RMR value using empirical correlations.
        /// Returns (MinRQD, MaxRQD, MostLikelyRQD)
        /// 
        /// Based on research:
        /// - RQD is a key component of RMR calculation
        /// - Strong correlation exists: RQD ≈ 2 × RMR (for RMR < 50)
        /// - For higher RMR, RQD tends to be in upper ranges
        /// </summary>
        private Tuple<double, double, double> CalculateProbableRQD(int rmr)
        {
            double minRQD, maxRQD, mostLikelyRQD;

            if (rmr <= 20) // Very Poor
            {
                minRQD = 0;
                maxRQD = 25;
                mostLikelyRQD = rmr * 1.0; // Linear relationship in lower range
            }
            else if (rmr <= 40) // Poor
            {
                minRQD = 20;
                maxRQD = 50;
                // Using empirical formula: RQD = 115 - 3.3 × Jv (where Jv relates to RMR)
                // Simplified: RQD ≈ 1.5 × RMR for this range
                mostLikelyRQD = (rmr - 20) * 1.5 + 20;
            }
            else if (rmr <= 60) // Fair
            {
                minRQD = 45;
                maxRQD = 75;
                // Mid-range shows stronger correlation
                mostLikelyRQD = (rmr - 40) * 1.25 + 45;
            }
            else if (rmr <= 80) // Good
            {
                minRQD = 70;
                maxRQD = 90;
                // Higher RMR means consistently high RQD
                mostLikelyRQD = (rmr - 60) * 1.0 + 70;
            }
            else // Very Good (81-100)
            {
                minRQD = 85;
                maxRQD = 100;
                // Excellent rock mass has RQD approaching 100%
                mostLikelyRQD = 85 + (rmr - 81) * 0.75;
            }

            // Ensure values stay within valid RQD range
            mostLikelyRQD = Math.Max(0, Math.Min(100, mostLikelyRQD));
            minRQD = Math.Max(0, Math.Min(100, minRQD));
            maxRQD = Math.Max(0, Math.Min(100, maxRQD));

            return new Tuple<double, double, double>(minRQD, maxRQD, mostLikelyRQD);
        }

        /// <summary>
        /// Calculates probable JRC (Joint Roughness Coefficient) range based on RMR value.
        /// Returns (MinJRC, MaxJRC, MostLikelyJRC)
        /// 
        /// JRC ranges from 0-20:
        /// - 0-5: Smooth, planar joints (poor rock quality)
        /// - 5-10: Slightly rough (fair rock quality)
        /// - 10-15: Rough, undulating (good rock quality)
        /// - 15-20: Very rough, stepped (excellent rock quality)
        /// 
        /// Correlation: Higher RMR indicates better rock mass with rougher, less weathered joints
        /// </summary>
        private Tuple<double, double, double> CalculateProbableJRC(int rmr)
        {
            double minJRC, maxJRC, mostLikelyJRC;

            if (rmr <= 20) // Very Poor - Smooth, weathered joints
            {
                minJRC = 0.5;
                maxJRC = 4.5;
                // Very poor rock has heavily weathered, smooth joints
                mostLikelyJRC = 1.0 + (rmr / 20.0) * 2.5;
            }
            else if (rmr <= 40) // Poor - Slightly rough joints
            {
                minJRC = 3.0;
                maxJRC = 8.0;
                // Poor quality rock shows some joint roughness
                mostLikelyJRC = 3.5 + ((rmr - 20) / 20.0) * 3.0;
            }
            else if (rmr <= 60) // Fair - Moderately rough joints
            {
                minJRC = 6.0;
                maxJRC = 12.0;
                // Fair rock has moderately rough, undulating joints
                mostLikelyJRC = 7.0 + ((rmr - 40) / 20.0) * 4.0;
            }
            else if (rmr <= 80) // Good - Rough, undulating joints
            {
                minJRC = 10.0;
                maxJRC = 16.0;
                // Good quality rock has rough, interlocking joints
                mostLikelyJRC = 11.0 + ((rmr - 60) / 20.0) * 4.0;
            }
            else // Very Good (81-100) - Very rough, stepped joints
            {
                minJRC = 14.0;
                maxJRC = 20.0;
                // Excellent rock has very rough, stepped, interlocking joints
                mostLikelyJRC = 15.0 + ((rmr - 80) / 20.0) * 4.0;
            }

            // Ensure values stay within valid JRC range
            mostLikelyJRC = Math.Max(0, Math.Min(20, mostLikelyJRC));
            minJRC = Math.Max(0, Math.Min(20, minJRC));
            maxJRC = Math.Max(0, Math.Min(20, maxJRC));

            return new Tuple<double, double, double>(minJRC, maxJRC, mostLikelyJRC);
        }

        /// <summary>
        /// Public method to get RQD estimate from RMR for external use
        /// </summary>
        public double GetRQDFromRMR(int rmr)
        {
            var result = CalculateProbableRQD(rmr);
            return result.Item3; // Return most likely value
        }

        /// <summary>
        /// Public method to get JRC estimate from RMR for external use
        /// </summary>
        public double GetJRCFromRMR(int rmr)
        {
            var result = CalculateProbableJRC(rmr);
            return result.Item3; // Return most likely value
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
