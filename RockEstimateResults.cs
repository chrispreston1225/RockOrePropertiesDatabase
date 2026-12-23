using System;
using System.Drawing;
using System.Windows.Forms;

namespace RockOrePropertiesDatabase
{
    public partial class RockEstimateResults : Form
    {
        private RMREstimate estimate;

        public RMREstimate Estimate => estimate;
        public bool ApplyValues { get; private set; }

        public RockEstimateResults()
        {
            InitializeComponent();
            ButtonSelectionHighlighter.Apply(this);
            ApplyValues = false;
        }

        /// <summary>
        /// Display estimation results in the grid
        /// </summary>
        public void ShowEstimate(RMREstimate estimateData, string rockName)
        {
            estimate = estimateData;

            // Set form title and info label - matching RMRCorrelationResults format exactly
            this.Text = $"Rock Property Estimates - {rockName}";

            // Build info text based on rock type (no color changes)
            string rockTypeDisplay = estimate.RockType;
            if (estimate.RockType.Contains("(AI Match"))
            {
                // Extract clean rock type and match info for display
                rockTypeDisplay = estimate.RockType;
            }
            else if (estimate.RockType == "Unknown")
            {
                rockTypeDisplay = "Unknown Rock Type";
            }

            lblRockInfo.Text = $"{rockTypeDisplay} | {estimate.WeatheringCondition} | {estimate.StructuralCondition} | Confidence: {estimate.ConfidenceLevel}";

            // Clear existing rows
            gridEstimates.Rows.Clear();

            // Add RMR section
            gridEstimates.Rows.Add("RMR", "Minimum", estimate.RMRMin.ToString(), GetRMRQuality(estimate.RMRMin));
            gridEstimates.Rows.Add("RMR", "Maximum", estimate.RMRMax.ToString(), GetRMRQuality(estimate.RMRMax));
            gridEstimates.Rows.Add("RMR", "Most Likely", estimate.MostLikelyRMR.ToString(), estimate.RockQualityDescription);

            // Add separator
            gridEstimates.Rows.Add("", "", "", "");

            // Add RQD section
            gridEstimates.Rows.Add("RQD", "Minimum", $"{estimate.RQDMin:F1}%", GetRQDQuality(estimate.RQDMin));
            gridEstimates.Rows.Add("RQD", "Maximum", $"{estimate.RQDMax:F1}%", GetRQDQuality(estimate.RQDMax));
            gridEstimates.Rows.Add("RQD", "Most Likely", $"{estimate.MostLikelyRQD:F1}%", GetRQDQuality(estimate.MostLikelyRQD));

            // Add separator
            gridEstimates.Rows.Add("", "", "", "");

            // Add JRC section
            gridEstimates.Rows.Add("JRC", "Minimum", $"{estimate.JRCMin:F1}", GetJRCDescription(estimate.JRCMin));
            gridEstimates.Rows.Add("JRC", "Maximum", $"{estimate.JRCMax:F1}", GetJRCDescription(estimate.JRCMax));
            gridEstimates.Rows.Add("JRC", "Most Likely", $"{estimate.MostLikelyJRC:F1}", GetJRCDescription(estimate.MostLikelyJRC));

            // Highlight "Most Likely" rows with LightYellow background only (matching RMRCorrelationResults)
            gridEstimates.Rows[2].DefaultCellStyle.BackColor = Color.LightYellow;  // RMR Most Likely
            gridEstimates.Rows[6].DefaultCellStyle.BackColor = Color.LightYellow;  // RQD Most Likely
            gridEstimates.Rows[10].DefaultCellStyle.BackColor = Color.LightYellow; // JRC Most Likely

            // Make separator rows less prominent
            gridEstimates.Rows[3].DefaultCellStyle.BackColor = Color.LightGray;
            gridEstimates.Rows[7].DefaultCellStyle.BackColor = Color.LightGray;
        }

        private string GetRMRQuality(int rmr)
        {
            if (rmr <= 20) return "Very Poor Rock";
            if (rmr <= 40) return "Poor Rock";
            if (rmr <= 60) return "Fair Rock";
            if (rmr <= 80) return "Good Rock";
            return "Very Good Rock";
        }

        private string GetRQDQuality(double rqd)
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

        private void btnApply_Click(object sender, EventArgs e)
        {
            ApplyValues = true;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            ApplyValues = false;
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
