using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;

namespace RockOrePropertiesDatabase
{
    [System.ComponentModel.DesignerCategory("Form")]
    public partial class FormWeibullCrackProbability : XtraForm
    {
        private readonly double initialSetDistance;
        private readonly double initialRockStress;
        private readonly double initialDynamicTensile;
        private readonly string initialOreOrMineralType;
        private readonly string initialExplosiveTradeName;
        private readonly double initialRmr;
        private readonly double initialRqd;
        private readonly double initialJrc;
        private readonly double initialFractureIndex;
        private readonly string explanationText;
        private const string DefaultWeibullExplanation =
            "Weibull inputs and influence on results:\r\n\r\n" +
            "1) Stress condition (rock stress / dynamic tensile):\r\n" +
            "   Higher stress ratio increases adjusted stress ratio, which raises crack-initiation probability and shifts predicted crack lengths upward.\r\n\r\n" +
            "2) Rock-mass condition (RMR, RQD, JRC):\r\n" +
            "   RMR and RQD are normalized to 0-1 as percent values (e.g., 75 => 0.75).\r\n" +
            "   JRC is normalized to 0-1 on its 0-20 basis (e.g., 20 => 1.00).\r\n" +
            "   Higher quality (higher RMR/RQD/JRC) reduces weakness and tends to reduce crack-growth susceptibility.\r\n\r\n" +
            "3) Fracture condition (Fracture Index):\r\n" +
            "   Fracture Index is normalized to 0-1. Higher FI increases susceptibility.\r\n\r\n" +
            "4) Weibull shape condition (k):\r\n" +
            "   k controls distribution steepness. Larger k gives a sharper transition in probability around the characteristic length.\r\n\r\n" +
            "5) Distance and threshold condition:\r\n" +
            "   Auto threshold uses the attenuation crossing where rock stress equals dynamic tensile:\r\n" +
            "   threshold_auto = setDistance x sqrt(rockStress / dynamicTensile).\r\n" +
            "   Characteristic crack length is based on propagation beyond set distance toward that crossing,\r\n" +
            "   then scaled by combined susceptibility.\r\n" +
            "   P(crack length >= threshold) = P(initiation) x exp(-(threshold / characteristic length)^k).\r\n\r\n" +
            "Threshold status compares rock stress to dynamic tensile (below / at / above threshold).\r\n\r\n" +
            "This is a screening model, not a field-calibrated fracture prediction. Calibrate with observed crack lengths before operational use.";
        private double plottedShape;
        private double plottedCharacteristicLength;
        private double plottedCrackThreshold;
        private double plottedInitiationProbability;

        public FormWeibullCrackProbability(
            double setDistance,
            double rockStress,
            double dynamicTensile,
            string oreOrMineralType,
            string explosiveTradeName,
            double rmr,
            double rqd,
            double jrc,
            double fractureIndex)
        {
            InitializeComponent();
            ButtonSelectionHighlighter.Apply(this);

            initialSetDistance = setDistance;
            initialRockStress = rockStress;
            initialDynamicTensile = dynamicTensile;
            initialOreOrMineralType = oreOrMineralType;
            initialExplosiveTradeName = explosiveTradeName;
            initialRmr = rmr;
            initialRqd = rqd;
            initialJrc = jrc;
            initialFractureIndex = fractureIndex;

            var resources = new ComponentResourceManager(typeof(FormWeibullCrackProbability));
            explanationText = resources.GetString("lblExplanation.Text");
            if (string.IsNullOrWhiteSpace(explanationText))
                explanationText = DefaultWeibullExplanation;
        }

        private void FormWeibullCrackProbability_Load(object sender, EventArgs e)
        {
            txtSetDistance.Text = initialSetDistance > 0
                ? initialSetDistance.ToString("F2", CultureInfo.InvariantCulture)
                : string.Empty;
            txtRockStress.Text = initialRockStress > 0
                ? initialRockStress.ToString("F2", CultureInfo.InvariantCulture)
                : string.Empty;
            txtDynamicTensile.Text = initialDynamicTensile > 0
                ? initialDynamicTensile.ToString("F2", CultureInfo.InvariantCulture)
                : string.Empty;
            txtOreOrMineralType.Text = string.IsNullOrWhiteSpace(initialOreOrMineralType)
                ? "Not specified"
                : initialOreOrMineralType.Trim();
            txtExplosiveTradeName.Text = string.IsNullOrWhiteSpace(initialExplosiveTradeName)
                ? "Not specified"
                : initialExplosiveTradeName.Trim();

            txtRmr.Text = initialRmr > 0
                ? initialRmr.ToString("F2", CultureInfo.InvariantCulture)
                : "50.00";
            txtRqd.Text = initialRqd > 0
                ? initialRqd.ToString("F2", CultureInfo.InvariantCulture)
                : "50.00";
            txtJrc.Text = initialJrc > 0
                ? initialJrc.ToString("F2", CultureInfo.InvariantCulture)
                : "10.00";
            txtFractureIndex.Text = initialFractureIndex > 0
                ? initialFractureIndex.ToString("F2", CultureInfo.InvariantCulture)
                : "1.00";

            txtWeibullShape.Text = "2.00";
            txtCrackThreshold.Text = "1.00";
            UpdateThresholdInputMode();
            CalculateProbability();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            CalculateProbability();
        }

        private void CalculateProbability()
        {
            if (!TryGetPositive(txtSetDistance.Text, out double setDistance) ||
                !TryGetPositive(txtRockStress.Text, out double rockStress) ||
                !TryGetPositive(txtDynamicTensile.Text, out double dynamicTensile) ||
                !TryGetPositive(txtRmr.Text, out double rmr) ||
                !TryGetPositive(txtRqd.Text, out double rqd) ||
                !TryGetPositive(txtJrc.Text, out double jrc) ||
                !TryGetPositive(txtFractureIndex.Text, out double fractureIndex) ||
                !TryGetPositive(txtWeibullShape.Text, out double shape))
            {
                ClearResults("Enter positive values for every input.");
                return;
            }

            bool autoThreshold = chkAutoThreshold != null && chkAutoThreshold.Checked;
            double crackThreshold;
            if (autoThreshold)
            {
                crackThreshold = CalculateThresholdFromAttenuation(setDistance, rockStress, dynamicTensile);
                txtCrackThreshold.Text = crackThreshold.ToString("F2", CultureInfo.InvariantCulture);
            }
            else if (!TryGetPositive(txtCrackThreshold.Text, out crackThreshold))
            {
                ClearResults("Enter a positive crack length threshold.");
                return;
            }

            double stressRatio = rockStress / dynamicTensile;

            double rmrNormalized = NormalizeToUnitRange(rmr, 100d);
            double rqdNormalized = NormalizeToUnitRange(rqd, 100d);
            double jrcNormalized = NormalizeToUnitRange(jrc, 20d);
            double fractureIndexNormalized = NormalizeToUnitRange(fractureIndex, 1d);

            double rockQuality = (rmrNormalized + rqdNormalized + jrcNormalized) / 3d;
            double rockWeakness = Clamp01(1d - rockQuality);
            double susceptibility = Clamp(0.20d + (0.80d * rockWeakness) + (0.50d * fractureIndexNormalized), 0.10d, 1.80d);

            double effectiveStressRatio = stressRatio * susceptibility;
            double initiationProbability = 1d - Math.Exp(-Math.Pow(effectiveStressRatio, shape));

            double criticalDistance = setDistance * Math.Sqrt(Math.Max(stressRatio, 1e-9d));
            double basePropagationLength = Math.Max(0d, criticalDistance - setDistance);
            double characteristicLength = Math.Max(0.01d, basePropagationLength * (0.50d + susceptibility));
            double lengthProbability = characteristicLength > 0
                ? Math.Exp(-Math.Pow(crackThreshold / characteristicLength, shape))
                : 0d;

            double probabilityAtLeastThreshold = initiationProbability * lengthProbability;
            double medianLength = WeibullQuantile(0.50d, characteristicLength, shape);
            double ninetyPercentLength = WeibullQuantile(0.90d, characteristicLength, shape);

            double p10Length = WeibullQuantile(0.10d, characteristicLength, shape);
            double p50Length = medianLength;
            double p80Length = WeibullQuantile(0.80d, characteristicLength, shape);

            double fineBoundary = 0.50d * crackThreshold;
            double coarseBoundary = 1.50d * crackThreshold;
            double fineFraction = WeibullCdf(fineBoundary, characteristicLength, shape);
            double midFraction = Clamp01(WeibullCdf(coarseBoundary, characteristicLength, shape) - fineFraction);
            double coarseFraction = Clamp01(1d - WeibullCdf(coarseBoundary, characteristicLength, shape));

            txtStressRatio.Text = stressRatio.ToString("F3", CultureInfo.InvariantCulture);
            txtAdjustedStressRatio.Text = effectiveStressRatio.ToString("F3", CultureInfo.InvariantCulture);
            txtInitiationProbability.Text = (initiationProbability * 100d).ToString("F2", CultureInfo.InvariantCulture) + "%";
            txtModelDiagnostics.Text = string.Format(
                CultureInfo.InvariantCulture,
                "P10/P50/P80={0:F2}/{1:F2}/{2:F2} m | Fine/Mid/Coarse={3:F1}/{4:F1}/{5:F1}%",
                p10Length,
                p50Length,
                p80Length,
                fineFraction * 100d,
                midFraction * 100d,
                coarseFraction * 100d);
            txtCharacteristicLength.Text = characteristicLength.ToString("F2", CultureInfo.InvariantCulture);
            txtThresholdProbability.Text = (probabilityAtLeastThreshold * 100d).ToString("F2", CultureInfo.InvariantCulture) + "%";
            txtMedianLength.Text = medianLength.ToString("F2", CultureInfo.InvariantCulture);
            txtNinetyPercentLength.Text = ninetyPercentLength.ToString("F2", CultureInfo.InvariantCulture);

            plottedShape = shape;
            plottedCharacteristicLength = characteristicLength;
            plottedCrackThreshold = crackThreshold;
            plottedInitiationProbability = initiationProbability;
            UpdateChart();

            if (rockStress < dynamicTensile)
                txtThresholdStatus.Text = "Below dynamic tensile threshold";
            else if (Math.Abs(rockStress - dynamicTensile) <= 0.01d)
                txtThresholdStatus.Text = "At dynamic tensile threshold";
            else
                txtThresholdStatus.Text = "Above dynamic tensile threshold";
        }

        private static bool TryGetPositive(string text, out double value)
        {
            return double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value) && value > 0;
        }

        private static double CalculateThresholdFromAttenuation(double setDistance, double rockStress, double dynamicTensile)
        {
            if (!double.IsFinite(setDistance) || !double.IsFinite(rockStress) || !double.IsFinite(dynamicTensile) ||
                setDistance <= 0 || rockStress <= 0 || dynamicTensile <= 0)
            {
                return 1d;
            }

            double stressRatio = rockStress / dynamicTensile;
            if (!double.IsFinite(stressRatio) || stressRatio <= 0)
                return 1d;

            double threshold = setDistance * Math.Sqrt(stressRatio);
            if (!double.IsFinite(threshold) || threshold <= 0)
                return 1d;

            return threshold;
        }

        private void UpdateThresholdInputMode()
        {
            if (txtCrackThreshold == null)
                return;

            bool autoThreshold = chkAutoThreshold != null && chkAutoThreshold.Checked;
            txtCrackThreshold.Properties.ReadOnly = autoThreshold;
            txtCrackThreshold.Properties.Appearance.BackColor = autoThreshold
                ? Color.LightYellow
                : Color.Cyan;
            txtCrackThreshold.Properties.Appearance.Options.UseBackColor = true;
        }

        private static double NormalizeToUnitRange(double value, double baseScale)
        {
            if (!double.IsFinite(value) || value <= 0)
                return 0d;

            if (value <= 1d)
                return value;

            if (baseScale > 1d && value <= baseScale)
                return value / baseScale;

            if (value <= 100d)
                return value / 100d;

            return 1d;
        }

        private static double Clamp(double value, double minimum, double maximum)
        {
            if (value < minimum)
                return minimum;
            if (value > maximum)
                return maximum;
            return value;
        }

        private static double Clamp01(double value)
        {
            return Clamp(value, 0d, 1d);
        }

        private static double WeibullCdf(double crackLength, double characteristicLength, double shape)
        {
            if (!double.IsFinite(crackLength) || !double.IsFinite(characteristicLength) || !double.IsFinite(shape) ||
                crackLength <= 0 || characteristicLength <= 0 || shape <= 0)
            {
                return 0d;
            }

            double exponent = -Math.Pow(crackLength / characteristicLength, shape);
            return Clamp01(1d - Math.Exp(exponent));
        }

        private static double WeibullQuantile(double passingProbability, double characteristicLength, double shape)
        {
            passingProbability = Clamp(passingProbability, 1e-6d, 0.999999d);
            if (!double.IsFinite(characteristicLength) || !double.IsFinite(shape) || characteristicLength <= 0 || shape <= 0)
                return 0d;

            return characteristicLength * Math.Pow(-Math.Log(1d - passingProbability), 1d / shape);
        }

        private void ClearResults(string status)
        {
            txtStressRatio.Clear();
            txtAdjustedStressRatio.Clear();
            txtInitiationProbability.Clear();
            txtCharacteristicLength.Clear();
            txtThresholdProbability.Clear();
            txtMedianLength.Clear();
            txtNinetyPercentLength.Clear();
            txtModelDiagnostics.Clear();
            txtThresholdStatus.Text = status;
            plottedCharacteristicLength = 0;
            plottedInitiationProbability = 0;
            UpdateChart();
        }

        private void UpdateChart()
        {
            chartWeibull.Series.Clear();
            chartWeibull.Titles.Clear();
            chartWeibull.Legend.Visibility = DevExpress.Utils.DefaultBoolean.False;

            var chartFont = new Font("Tahoma", 8.25F, FontStyle.Bold, GraphicsUnit.Point);
            var chartTitleFont = new Font("Tahoma", 9.25F, FontStyle.Bold, GraphicsUnit.Point);
            var chartTitle = new ChartTitle
            {
                Text = "Weibull Crack-Length Survival Probability",
                Font = chartTitleFont
            };
            chartWeibull.Titles.Add(chartTitle);

            if (plottedCharacteristicLength <= 0 || plottedInitiationProbability <= 0)
                return;

            double xMaximum = Math.Max(plottedCharacteristicLength * 2.5d, plottedCrackThreshold * 1.5d);
            xMaximum = Math.Max(xMaximum, 1d);

            var survivalSeries = new Series("Crack Survival", ViewType.Line);
            survivalSeries.ArgumentScaleType = ScaleType.Numerical;

            for (int step = 0; step <= 200; step++)
            {
                double crackLength = xMaximum * step / 200d;
                double survival = plottedInitiationProbability *
                    Math.Exp(-Math.Pow(crackLength / plottedCharacteristicLength, plottedShape));
                survival = Math.Max(0d, Math.Min(1d, survival));
                survivalSeries.Points.Add(new SeriesPoint(crackLength, survival * 100d));
            }

            if (survivalSeries.View is LineSeriesView survivalView)
            {
                survivalView.LineStyle.Thickness = 2;
                survivalView.Color = Color.FromArgb(0, 102, 204);
            }

            chartWeibull.Series.Add(survivalSeries);

            var thresholdSeries = new Series("Threshold", ViewType.Line);
            thresholdSeries.ArgumentScaleType = ScaleType.Numerical;
            thresholdSeries.Points.Add(new SeriesPoint(plottedCrackThreshold, 0d));
            thresholdSeries.Points.Add(new SeriesPoint(plottedCrackThreshold, 100d));

            if (thresholdSeries.View is LineSeriesView thresholdView)
            {
                thresholdView.LineStyle.Thickness = 2;
                thresholdView.LineStyle.DashStyle = DevExpress.XtraCharts.DashStyle.Dash;
                thresholdView.Color = Color.Red;
            }

            chartWeibull.Series.Add(thresholdSeries);

            if (chartWeibull.Diagram is XYDiagram diagram)
            {
                diagram.AxisX.Label.Font = chartFont;
                diagram.AxisY.Label.Font = chartFont;
                diagram.AxisX.Title.Text = "Crack Length (m)";
                diagram.AxisX.Title.Font = chartFont;
                diagram.AxisX.Title.Visibility = DevExpress.Utils.DefaultBoolean.True;
                diagram.AxisY.Title.Text = "Survival Probability (%)";
                diagram.AxisY.Title.Font = chartFont;
                diagram.AxisY.Title.Visibility = DevExpress.Utils.DefaultBoolean.True;
                diagram.AxisY.WholeRange.Auto = false;
                diagram.AxisY.WholeRange.SetMinMaxValues(0d, 100d);
            }
        }

        private void chkAutoThreshold_CheckedChanged(object sender, EventArgs e)
        {
            UpdateThresholdInputMode();
            CalculateProbability();
        }

        private void btnExplanation_Click(object sender, EventArgs e)
        {
            using (var explanationForm = new FormWeibullExplanation(explanationText))
            {
                explanationForm.ShowDialog(this);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
