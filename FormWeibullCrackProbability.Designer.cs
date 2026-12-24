using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;

namespace RockOrePropertiesDatabase
{
    partial class FormWeibullCrackProbability
    {
        private System.ComponentModel.IContainer components = null;

        private LabelControl lblSetDistance;
        private TextEdit txtSetDistance;
        private LabelControl lblRockStress;
        private TextEdit txtRockStress;
        private LabelControl lblDynamicTensile;
        private TextEdit txtDynamicTensile;
        private LabelControl lblWeibullShape;
        private TextEdit txtWeibullShape;
        private LabelControl lblCrackThreshold;
        private TextEdit txtCrackThreshold;

        private LabelControl lblStressRatio;
        private TextEdit txtStressRatio;
        private LabelControl lblInitiationProbability;
        private TextEdit txtInitiationProbability;
        private LabelControl lblCharacteristicLength;
        private TextEdit txtCharacteristicLength;
        private LabelControl lblThresholdProbability;
        private TextEdit txtThresholdProbability;
        private LabelControl lblMedianLength;
        private TextEdit txtMedianLength;
        private LabelControl lblNinetyPercentLength;
        private TextEdit txtNinetyPercentLength;
        private LabelControl lblThresholdStatus;
        private TextEdit txtThresholdStatus;

        private LabelControl lblExplanation;
        private ChartControl chartWeibull;
        private SimpleButton btnCalculate;
        private SimpleButton btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            lblSetDistance = new LabelControl();
            txtSetDistance = new TextEdit();
            lblRockStress = new LabelControl();
            txtRockStress = new TextEdit();
            lblDynamicTensile = new LabelControl();
            txtDynamicTensile = new TextEdit();
            lblWeibullShape = new LabelControl();
            txtWeibullShape = new TextEdit();
            lblCrackThreshold = new LabelControl();
            txtCrackThreshold = new TextEdit();

            lblStressRatio = new LabelControl();
            txtStressRatio = new TextEdit();
            lblInitiationProbability = new LabelControl();
            txtInitiationProbability = new TextEdit();
            lblCharacteristicLength = new LabelControl();
            txtCharacteristicLength = new TextEdit();
            lblThresholdProbability = new LabelControl();
            txtThresholdProbability = new TextEdit();
            lblMedianLength = new LabelControl();
            txtMedianLength = new TextEdit();
            lblNinetyPercentLength = new LabelControl();
            txtNinetyPercentLength = new TextEdit();
            lblThresholdStatus = new LabelControl();
            txtThresholdStatus = new TextEdit();

            lblExplanation = new LabelControl();
            chartWeibull = new ChartControl();
            btnCalculate = new SimpleButton();
            btnClose = new SimpleButton();

            SuspendLayout();

            Text = "Weibull Crack Probability";
            ClientSize = new Size(720, 650);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.Gainsboro;
            Font = new Font("Tahoma", 8.25F);
            Load += FormWeibullCrackProbability_Load;

            lblSetDistance.Name = "lblSetDistance";
            lblSetDistance.Text = "Set Distance (m):";
            lblSetDistance.Location = new Point(20, 20);
            lblSetDistance.Size = new Size(250, 18);
            Controls.Add(lblSetDistance);
            txtSetDistance.Name = "txtSetDistance";
            txtSetDistance.Location = new Point(270, 17);
            txtSetDistance.Size = new Size(100, 22);
            txtSetDistance.Properties.Appearance.BackColor = Color.White;
            txtSetDistance.Properties.Appearance.Options.UseBackColor = true;
            Controls.Add(txtSetDistance);

            lblRockStress.Name = "lblRockStress";
            lblRockStress.Text = "Rock Stress at Set Distance (MPa):";
            lblRockStress.Location = new Point(20, 50);
            lblRockStress.Size = new Size(250, 18);
            Controls.Add(lblRockStress);
            txtRockStress.Name = "txtRockStress";
            txtRockStress.Location = new Point(270, 47);
            txtRockStress.Size = new Size(100, 22);
            txtRockStress.Properties.Appearance.BackColor = Color.White;
            txtRockStress.Properties.Appearance.Options.UseBackColor = true;
            Controls.Add(txtRockStress);

            lblDynamicTensile.Name = "lblDynamicTensile";
            lblDynamicTensile.Text = "Dynamic Tensile Strength (MPa):";
            lblDynamicTensile.Location = new Point(20, 80);
            lblDynamicTensile.Size = new Size(250, 18);
            Controls.Add(lblDynamicTensile);
            txtDynamicTensile.Name = "txtDynamicTensile";
            txtDynamicTensile.Location = new Point(270, 77);
            txtDynamicTensile.Size = new Size(100, 22);
            txtDynamicTensile.Properties.Appearance.BackColor = Color.White;
            txtDynamicTensile.Properties.Appearance.Options.UseBackColor = true;
            Controls.Add(txtDynamicTensile);

            lblWeibullShape.Name = "lblWeibullShape";
            lblWeibullShape.Text = "Weibull Shape Parameter k:";
            lblWeibullShape.Location = new Point(20, 110);
            lblWeibullShape.Size = new Size(250, 18);
            Controls.Add(lblWeibullShape);
            txtWeibullShape.Name = "txtWeibullShape";
            txtWeibullShape.Location = new Point(270, 107);
            txtWeibullShape.Size = new Size(100, 22);
            txtWeibullShape.Text = "2.00";
            txtWeibullShape.Properties.Appearance.BackColor = Color.White;
            txtWeibullShape.Properties.Appearance.Options.UseBackColor = true;
            Controls.Add(txtWeibullShape);

            lblCrackThreshold.Name = "lblCrackThreshold";
            lblCrackThreshold.Text = "Crack Length Threshold (m):";
            lblCrackThreshold.Location = new Point(20, 140);
            lblCrackThreshold.Size = new Size(250, 18);
            Controls.Add(lblCrackThreshold);
            txtCrackThreshold.Name = "txtCrackThreshold";
            txtCrackThreshold.Location = new Point(270, 137);
            txtCrackThreshold.Size = new Size(100, 22);
            txtCrackThreshold.Text = "1.00";
            txtCrackThreshold.Properties.Appearance.BackColor = Color.White;
            txtCrackThreshold.Properties.Appearance.Options.UseBackColor = true;
            Controls.Add(txtCrackThreshold);

            lblStressRatio.Name = "lblStressRatio";
            lblStressRatio.Text = "Rock Stress / Dynamic Tensile:";
            lblStressRatio.Location = new Point(390, 20);
            lblStressRatio.Size = new Size(220, 18);
            Controls.Add(lblStressRatio);
            txtStressRatio.Name = "txtStressRatio";
            txtStressRatio.Location = new Point(610, 17);
            txtStressRatio.Size = new Size(90, 22);
            txtStressRatio.Properties.ReadOnly = true;
            txtStressRatio.Properties.Appearance.BackColor = Color.LightYellow;
            txtStressRatio.Properties.Appearance.Options.UseBackColor = true;
            Controls.Add(txtStressRatio);

            lblInitiationProbability.Name = "lblInitiationProbability";
            lblInitiationProbability.Text = "Crack Initiation Probability:";
            lblInitiationProbability.Location = new Point(390, 50);
            lblInitiationProbability.Size = new Size(220, 18);
            Controls.Add(lblInitiationProbability);
            txtInitiationProbability.Name = "txtInitiationProbability";
            txtInitiationProbability.Location = new Point(610, 47);
            txtInitiationProbability.Size = new Size(90, 22);
            txtInitiationProbability.Properties.ReadOnly = true;
            txtInitiationProbability.Properties.Appearance.BackColor = Color.LightYellow;
            txtInitiationProbability.Properties.Appearance.Options.UseBackColor = true;
            Controls.Add(txtInitiationProbability);

            lblCharacteristicLength.Name = "lblCharacteristicLength";
            lblCharacteristicLength.Text = "Characteristic Crack Length:";
            lblCharacteristicLength.Location = new Point(390, 80);
            lblCharacteristicLength.Size = new Size(220, 18);
            Controls.Add(lblCharacteristicLength);
            txtCharacteristicLength.Name = "txtCharacteristicLength";
            txtCharacteristicLength.Location = new Point(610, 77);
            txtCharacteristicLength.Size = new Size(90, 22);
            txtCharacteristicLength.Properties.ReadOnly = true;
            txtCharacteristicLength.Properties.Appearance.BackColor = Color.LightYellow;
            txtCharacteristicLength.Properties.Appearance.Options.UseBackColor = true;
            Controls.Add(txtCharacteristicLength);

            lblThresholdProbability.Name = "lblThresholdProbability";
            lblThresholdProbability.Text = "P(Crack Length >= Threshold):";
            lblThresholdProbability.Location = new Point(390, 110);
            lblThresholdProbability.Size = new Size(220, 18);
            Controls.Add(lblThresholdProbability);
            txtThresholdProbability.Name = "txtThresholdProbability";
            txtThresholdProbability.Location = new Point(610, 107);
            txtThresholdProbability.Size = new Size(90, 22);
            txtThresholdProbability.Properties.ReadOnly = true;
            txtThresholdProbability.Properties.Appearance.BackColor = Color.LightYellow;
            txtThresholdProbability.Properties.Appearance.Options.UseBackColor = true;
            Controls.Add(txtThresholdProbability);

            lblMedianLength.Name = "lblMedianLength";
            lblMedianLength.Text = "Median Crack Length:";
            lblMedianLength.Location = new Point(390, 140);
            lblMedianLength.Size = new Size(220, 18);
            Controls.Add(lblMedianLength);
            txtMedianLength.Name = "txtMedianLength";
            txtMedianLength.Location = new Point(610, 137);
            txtMedianLength.Size = new Size(90, 22);
            txtMedianLength.Properties.ReadOnly = true;
            txtMedianLength.Properties.Appearance.BackColor = Color.LightYellow;
            txtMedianLength.Properties.Appearance.Options.UseBackColor = true;
            Controls.Add(txtMedianLength);

            lblNinetyPercentLength.Name = "lblNinetyPercentLength";
            lblNinetyPercentLength.Text = "90th Percentile Crack Length:";
            lblNinetyPercentLength.Location = new Point(390, 170);
            lblNinetyPercentLength.Size = new Size(220, 18);
            Controls.Add(lblNinetyPercentLength);
            txtNinetyPercentLength.Name = "txtNinetyPercentLength";
            txtNinetyPercentLength.Location = new Point(610, 167);
            txtNinetyPercentLength.Size = new Size(90, 22);
            txtNinetyPercentLength.Properties.ReadOnly = true;
            txtNinetyPercentLength.Properties.Appearance.BackColor = Color.LightYellow;
            txtNinetyPercentLength.Properties.Appearance.Options.UseBackColor = true;
            Controls.Add(txtNinetyPercentLength);

            lblThresholdStatus.Name = "lblThresholdStatus";
            lblThresholdStatus.Text = "Threshold Status:";
            lblThresholdStatus.Location = new Point(20, 170);
            lblThresholdStatus.Size = new Size(250, 18);
            Controls.Add(lblThresholdStatus);
            txtThresholdStatus.Name = "txtThresholdStatus";
            txtThresholdStatus.Location = new Point(270, 167);
            txtThresholdStatus.Size = new Size(430, 22);
            txtThresholdStatus.Properties.ReadOnly = true;
            txtThresholdStatus.Properties.Appearance.BackColor = Color.LightYellow;
            txtThresholdStatus.Properties.Appearance.Options.UseBackColor = true;
            Controls.Add(txtThresholdStatus);

            lblExplanation.Name = "lblExplanation";
            lblExplanation.Visible = true;
            lblExplanation.Appearance.BackColor = Color.LightYellow;
            lblExplanation.Appearance.Options.UseBackColor = true;
            lblExplanation.AutoSizeMode = LabelAutoSizeMode.Vertical;
            lblExplanation.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);
            lblExplanation.Location = new Point(20, 210);
            lblExplanation.Name = "lblExplanation";
            lblExplanation.Size = new Size(680, 150);
            lblExplanation.Text = "Crack-initiation threshold: predicted rock stress is compared with dynamic tensile strength.\n\n" +
                "P(initiation) = 1 - exp(-(rock stress / dynamic tensile)^k).\n" +
                "P(crack length >= threshold) = P(initiation) x exp(-(threshold / characteristic length)^k).\n" +
                "Characteristic length = set distance x (rock stress / dynamic tensile).\n\n" +
                "This is a screening model, not a field-calibrated fracture prediction. Calibrate with observed crack lengths before operational use.";
            Controls.Add(lblExplanation);

            chartWeibull.Location = new Point(20, 370);
            chartWeibull.Visible = true;
            chartWeibull.Name = "chartWeibull";
            chartWeibull.Size = new Size(680, 220);
            chartWeibull.BackColor = Color.White;
            Controls.Add(chartWeibull);

            btnCalculate.Text = "Calculate";
            btnCalculate.Location = new Point(480, 600);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(100, 28);
            btnCalculate.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);
            btnCalculate.Appearance.Options.UseFont = true;
            btnCalculate.Click += btnCalculate_Click;
            Controls.Add(btnCalculate);

            btnClose.Text = "Close";
            btnClose.Location = new Point(600, 600);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(100, 28);
            btnClose.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);
            btnClose.Appearance.Options.UseFont = true;
            btnClose.Click += btnClose_Click;
            Controls.Add(btnClose);

            ResumeLayout(false);
            PerformLayout();
        }

    }
}
