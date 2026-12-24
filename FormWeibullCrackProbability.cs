using System;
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
        private double plottedShape;
        private double plottedCharacteristicLength;
        private double plottedCrackThreshold;
        private double plottedInitiationProbability;

        public FormWeibullCrackProbability(
            double setDistance,
            double rockStress,
            double dynamicTensile,
            string oreOrMineralType,
            string explosiveTradeName)
        {
            InitializeComponent();
            ButtonSelectionHighlighter.Apply(this);

            initialSetDistance = setDistance;
            initialRockStress = rockStress;
            initialDynamicTensile = dynamicTensile;
            initialOreOrMineralType = oreOrMineralType;
            initialExplosiveTradeName = explosiveTradeName;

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

            txtWeibullShape.Text = "2.00";
            txtCrackThreshold.Text = "1.00";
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
                !TryGetPositive(txtWeibullShape.Text, out double shape) ||
                !TryGetPositive(txtCrackThreshold.Text, out double crackThreshold))
            {
                ClearResults("Enter positive values for every input.");
                return;
            }

            double stressRatio = rockStress / dynamicTensile;
            double initiationProbability = 1d - Math.Exp(-Math.Pow(stressRatio, shape));

            double characteristicLength = setDistance * stressRatio;
            double lengthProbability = characteristicLength > 0
                ? Math.Exp(-Math.Pow(crackThreshold / characteristicLength, shape))
                : 0d;

            double probabilityAtLeastThreshold = initiationProbability * lengthProbability;
            double medianLength = characteristicLength * Math.Pow(Math.Log(2d), 1d / shape);
            double ninetyPercentLength = characteristicLength * Math.Pow(-Math.Log(0.10d), 1d / shape);

            txtStressRatio.Text = stressRatio.ToString("F3", CultureInfo.InvariantCulture);
            txtInitiationProbability.Text = (initiationProbability * 100d).ToString("F2", CultureInfo.InvariantCulture) + "%";
            txtCharacteristicLength.Text = characteristicLength.ToString("F2", CultureInfo.InvariantCulture) + " m";
            txtThresholdProbability.Text = (probabilityAtLeastThreshold * 100d).ToString("F2", CultureInfo.InvariantCulture) + "%";
            txtMedianLength.Text = medianLength.ToString("F2", CultureInfo.InvariantCulture) + " m";
            txtNinetyPercentLength.Text = ninetyPercentLength.ToString("F2", CultureInfo.InvariantCulture) + " m";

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

        private void ClearResults(string status)
        {
            txtStressRatio.Clear();
            txtInitiationProbability.Clear();
            txtCharacteristicLength.Clear();
            txtThresholdProbability.Clear();
            txtMedianLength.Clear();
            txtNinetyPercentLength.Clear();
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

            chartWeibull.Titles.Add(new ChartTitle
            {
                Text = "Weibull Crack-Length Survival Probability"
            });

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
                diagram.AxisX.Title.Text = "Crack Length (m)";
                diagram.AxisX.Title.Visibility = DevExpress.Utils.DefaultBoolean.True;
                diagram.AxisY.Title.Text = "Survival Probability (%)";
                diagram.AxisY.Title.Visibility = DevExpress.Utils.DefaultBoolean.True;
                diagram.AxisY.WholeRange.Auto = false;
                diagram.AxisY.WholeRange.SetMinMaxValues(0d, 100d);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
