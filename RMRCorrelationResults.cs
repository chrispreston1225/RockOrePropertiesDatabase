using System;
using System.Drawing;
using System.Windows.Forms;

namespace RockOrePropertiesDatabase
{
    public partial class RMRCorrelationResults : Form
    {
        private int rmrValue;
        private double mostLikelyRQD;
        private double mostLikelyJRC;

        public int RMRValue => rmrValue;
        public double MostLikelyRQD => mostLikelyRQD;
        public double MostLikelyJRC => mostLikelyJRC;

        public RMRCorrelationResults()
        {
            InitializeComponent();
            ButtonSelectionHighlighter.Apply(this);
        }

        /// <summary>
        /// Display correlation results for a given RMR value
        /// </summary>
        public void ShowResults(int rmr, Tuple<double, double, double> rqdRange, Tuple<double, double, double> jrcRange)
        {
            // Store values
            rmrValue = rmr;
            mostLikelyRQD = rqdRange.Item3;
            mostLikelyJRC = jrcRange.Item3;

            // Set form title
            this.Text = $"RMR Correlation Results - RMR Value: {rmr}";
            lblRMRValue.Text = $"RMR Value: {rmr} ({GetRockQualityDescription(rmr)})";

            // Clear existing rows
            gridResults.Rows.Clear();

            // Add RQD rows
            gridResults.Rows.Add("RQD", "Minimum", $"{rqdRange.Item1:F1}%", GetRQDQualityDescription(rqdRange.Item1));
            gridResults.Rows.Add("RQD", "Maximum", $"{rqdRange.Item2:F1}%", GetRQDQualityDescription(rqdRange.Item2));
            gridResults.Rows.Add("RQD", "Most Likely", $"{rqdRange.Item3:F1}%", GetRQDQualityDescription(rqdRange.Item3));

            // Add separator row
            gridResults.Rows.Add("", "", "", "");

            // Add JRC rows
            gridResults.Rows.Add("JRC", "Minimum", $"{jrcRange.Item1:F1}", GetJRCDescription(jrcRange.Item1));
            gridResults.Rows.Add("JRC", "Maximum", $"{jrcRange.Item2:F1}", GetJRCDescription(jrcRange.Item2));
            gridResults.Rows.Add("JRC", "Most Likely", $"{jrcRange.Item3:F1}", GetJRCDescription(jrcRange.Item3));

            // Highlight "Most Likely" rows with background color only
            gridResults.Rows[2].DefaultCellStyle.BackColor = Color.LightYellow;

            gridResults.Rows[6].DefaultCellStyle.BackColor = Color.LightYellow;

            // Make separator row less prominent
            gridResults.Rows[3].DefaultCellStyle.BackColor = Color.LightGray;
        }

        private string GetRockQualityDescription(int rmr)
        {
            if (rmr <= 20) return "Very Poor Rock";
            if (rmr <= 40) return "Poor Rock";
            if (rmr <= 60) return "Fair Rock";
            if (rmr <= 80) return "Good Rock";
            return "Very Good Rock";
        }

        private string GetRQDQualityDescription(double rqd)
        {
            if (rqd < 25) return "Very Poor";
            if (rqd < 50) return "Poor";
            if (rqd < 75) return "Fair";
            if (rqd < 90) return "Good";
            return "Excellent";
        }

        private string GetJRCDescription(double jrc)
        {
            if (jrc < 5) return "Smooth, planar";
            if (jrc < 10) return "Slightly rough";
            if (jrc < 15) return "Rough, undulating";
            return "Very rough, stepped";
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            // Set DialogResult to OK so caller can retrieve values
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
