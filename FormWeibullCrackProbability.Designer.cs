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

        private LabelControl lblOreOrMineralType;
        private TextEdit txtOreOrMineralType;
        private LabelControl lblExplosiveTradeName;
        private TextEdit txtExplosiveTradeName;

        private GroupControl grpWeibullParameters;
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormWeibullCrackProbability));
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
            lblOreOrMineralType = new LabelControl();
            txtOreOrMineralType = new TextEdit();
            lblExplosiveTradeName = new LabelControl();
            txtExplosiveTradeName = new TextEdit();
            grpWeibullParameters = new GroupControl();
            lblExplanation = new LabelControl();
            chartWeibull = new ChartControl();
            btnCalculate = new SimpleButton();
            btnClose = new SimpleButton();
            ((System.ComponentModel.ISupportInitialize)txtSetDistance.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtRockStress.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtDynamicTensile.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtWeibullShape.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtCrackThreshold.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtStressRatio.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtInitiationProbability.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtCharacteristicLength.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtThresholdProbability.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtMedianLength.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtNinetyPercentLength.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtThresholdStatus.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtOreOrMineralType.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtExplosiveTradeName.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grpWeibullParameters).BeginInit();
            grpWeibullParameters.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartWeibull).BeginInit();
            SuspendLayout();
            // 
            // lblSetDistance
            // 
            lblSetDistance.Location = new Point(181, 20);
            lblSetDistance.Name = "lblSetDistance";
            lblSetDistance.Size = new Size(83, 13);
            lblSetDistance.TabIndex = 0;
            lblSetDistance.Text = "Set Distance (m):";
            // 
            // txtSetDistance
            // 
            txtSetDistance.Location = new Point(270, 17);
            txtSetDistance.Name = "txtSetDistance";
            txtSetDistance.Properties.Appearance.BackColor = Color.White;
            txtSetDistance.Properties.Appearance.Options.UseBackColor = true;
            txtSetDistance.Size = new Size(55, 20);
            txtSetDistance.TabIndex = 1;
            // 
            // lblRockStress
            // 
            lblRockStress.Location = new Point(97, 46);
            lblRockStress.Name = "lblRockStress";
            lblRockStress.Size = new Size(167, 13);
            lblRockStress.TabIndex = 2;
            lblRockStress.Text = "Rock Stress at Set Distance (MPa):";
            // 
            // txtRockStress
            // 
            txtRockStress.Location = new Point(270, 43);
            txtRockStress.Name = "txtRockStress";
            txtRockStress.Properties.Appearance.BackColor = Color.White;
            txtRockStress.Properties.Appearance.Options.UseBackColor = true;
            txtRockStress.Size = new Size(55, 20);
            txtRockStress.TabIndex = 3;
            // 
            // lblDynamicTensile
            // 
            lblDynamicTensile.Location = new Point(108, 72);
            lblDynamicTensile.Name = "lblDynamicTensile";
            lblDynamicTensile.Size = new Size(156, 13);
            lblDynamicTensile.TabIndex = 4;
            lblDynamicTensile.Text = "Dynamic Tensile Strength (MPa):";
            // 
            // txtDynamicTensile
            // 
            txtDynamicTensile.Location = new Point(270, 69);
            txtDynamicTensile.Name = "txtDynamicTensile";
            txtDynamicTensile.Properties.Appearance.BackColor = Color.White;
            txtDynamicTensile.Properties.Appearance.Options.UseBackColor = true;
            txtDynamicTensile.Size = new Size(55, 20);
            txtDynamicTensile.TabIndex = 5;
            // 
            // lblWeibullShape
            // 
            lblWeibullShape.Location = new Point(132, 98);
            lblWeibullShape.Name = "lblWeibullShape";
            lblWeibullShape.Size = new Size(132, 13);
            lblWeibullShape.TabIndex = 6;
            lblWeibullShape.Text = "Weibull Shape Parameter k:";
            // 
            // txtWeibullShape
            // 
            txtWeibullShape.EditValue = "2.00";
            txtWeibullShape.Location = new Point(270, 95);
            txtWeibullShape.Name = "txtWeibullShape";
            txtWeibullShape.Properties.Appearance.BackColor = Color.White;
            txtWeibullShape.Properties.Appearance.Options.UseBackColor = true;
            txtWeibullShape.Size = new Size(55, 20);
            txtWeibullShape.TabIndex = 7;
            // 
            // lblCrackThreshold
            // 
            lblCrackThreshold.Location = new Point(128, 124);
            lblCrackThreshold.Name = "lblCrackThreshold";
            lblCrackThreshold.Size = new Size(136, 13);
            lblCrackThreshold.TabIndex = 8;
            lblCrackThreshold.Text = "Crack Length Threshold (m):";
            // 
            // txtCrackThreshold
            // 
            txtCrackThreshold.EditValue = "1.00";
            txtCrackThreshold.Location = new Point(270, 121);
            txtCrackThreshold.Name = "txtCrackThreshold";
            txtCrackThreshold.Properties.Appearance.BackColor = Color.White;
            txtCrackThreshold.Properties.Appearance.Options.UseBackColor = true;
            txtCrackThreshold.Size = new Size(55, 20);
            txtCrackThreshold.TabIndex = 9;
            // 
            // lblStressRatio
            // 
            lblStressRatio.Location = new Point(458, 20);
            lblStressRatio.Name = "lblStressRatio";
            lblStressRatio.Size = new Size(146, 13);
            lblStressRatio.TabIndex = 10;
            lblStressRatio.Text = "Rock Stress / Dynamic Tensile:";
            // 
            // txtStressRatio
            // 
            txtStressRatio.Location = new Point(610, 17);
            txtStressRatio.Name = "txtStressRatio";
            txtStressRatio.Properties.Appearance.BackColor = Color.LightYellow;
            txtStressRatio.Properties.Appearance.Options.UseBackColor = true;
            txtStressRatio.Properties.ReadOnly = true;
            txtStressRatio.Size = new Size(55, 20);
            txtStressRatio.TabIndex = 11;
            // 
            // lblInitiationProbability
            // 
            lblInitiationProbability.Location = new Point(475, 46);
            lblInitiationProbability.Name = "lblInitiationProbability";
            lblInitiationProbability.Size = new Size(129, 13);
            lblInitiationProbability.TabIndex = 12;
            lblInitiationProbability.Text = "Crack Initiation Probability:";
            // 
            // txtInitiationProbability
            // 
            txtInitiationProbability.Location = new Point(610, 43);
            txtInitiationProbability.Name = "txtInitiationProbability";
            txtInitiationProbability.Properties.Appearance.BackColor = Color.LightYellow;
            txtInitiationProbability.Properties.Appearance.Options.UseBackColor = true;
            txtInitiationProbability.Properties.ReadOnly = true;
            txtInitiationProbability.Size = new Size(55, 20);
            txtInitiationProbability.TabIndex = 13;
            // 
            // lblCharacteristicLength
            // 
            lblCharacteristicLength.Location = new Point(468, 72);
            lblCharacteristicLength.Name = "lblCharacteristicLength";
            lblCharacteristicLength.Size = new Size(136, 13);
            lblCharacteristicLength.TabIndex = 14;
            lblCharacteristicLength.Text = "Characteristic Crack Length:";
            // 
            // txtCharacteristicLength
            // 
            txtCharacteristicLength.Location = new Point(610, 69);
            txtCharacteristicLength.Name = "txtCharacteristicLength";
            txtCharacteristicLength.Properties.Appearance.BackColor = Color.LightYellow;
            txtCharacteristicLength.Properties.Appearance.Options.UseBackColor = true;
            txtCharacteristicLength.Properties.ReadOnly = true;
            txtCharacteristicLength.Size = new Size(55, 20);
            txtCharacteristicLength.TabIndex = 15;
            // 
            // lblThresholdProbability
            // 
            lblThresholdProbability.Location = new Point(454, 98);
            lblThresholdProbability.Name = "lblThresholdProbability";
            lblThresholdProbability.Size = new Size(150, 13);
            lblThresholdProbability.TabIndex = 16;
            lblThresholdProbability.Text = "P(Crack Length >= Threshold):";
            // 
            // txtThresholdProbability
            // 
            txtThresholdProbability.Location = new Point(610, 95);
            txtThresholdProbability.Name = "txtThresholdProbability";
            txtThresholdProbability.Properties.Appearance.BackColor = Color.LightYellow;
            txtThresholdProbability.Properties.Appearance.Options.UseBackColor = true;
            txtThresholdProbability.Properties.ReadOnly = true;
            txtThresholdProbability.Size = new Size(55, 20);
            txtThresholdProbability.TabIndex = 17;
            // 
            // lblMedianLength
            // 
            lblMedianLength.Location = new Point(500, 124);
            lblMedianLength.Name = "lblMedianLength";
            lblMedianLength.Size = new Size(104, 13);
            lblMedianLength.TabIndex = 18;
            lblMedianLength.Text = "Median Crack Length:";
            // 
            // txtMedianLength
            // 
            txtMedianLength.Location = new Point(610, 121);
            txtMedianLength.Name = "txtMedianLength";
            txtMedianLength.Properties.Appearance.BackColor = Color.LightYellow;
            txtMedianLength.Properties.Appearance.Options.UseBackColor = true;
            txtMedianLength.Properties.ReadOnly = true;
            txtMedianLength.Size = new Size(55, 20);
            txtMedianLength.TabIndex = 19;
            // 
            // lblNinetyPercentLength
            // 
            lblNinetyPercentLength.Location = new Point(390, 170);
            lblNinetyPercentLength.Name = "lblNinetyPercentLength";
            lblNinetyPercentLength.Size = new Size(142, 13);
            lblNinetyPercentLength.TabIndex = 20;
            lblNinetyPercentLength.Text = "90th Percentile Crack Length:";
            // 
            // txtNinetyPercentLength
            // 
            txtNinetyPercentLength.Location = new Point(610, 167);
            txtNinetyPercentLength.Name = "txtNinetyPercentLength";
            txtNinetyPercentLength.Properties.Appearance.BackColor = Color.LightYellow;
            txtNinetyPercentLength.Properties.Appearance.Options.UseBackColor = true;
            txtNinetyPercentLength.Properties.ReadOnly = true;
            txtNinetyPercentLength.Size = new Size(55, 20);
            txtNinetyPercentLength.TabIndex = 21;
            // 
            // lblThresholdStatus
            // 
            lblThresholdStatus.Location = new Point(179, 170);
            lblThresholdStatus.Name = "lblThresholdStatus";
            lblThresholdStatus.Size = new Size(85, 13);
            lblThresholdStatus.TabIndex = 22;
            lblThresholdStatus.Text = "Threshold Status:";
            // 
            // txtThresholdStatus
            // 
            txtThresholdStatus.Location = new Point(270, 167);
            txtThresholdStatus.Name = "txtThresholdStatus";
            txtThresholdStatus.Properties.Appearance.BackColor = Color.LightYellow;
            txtThresholdStatus.Properties.Appearance.Options.UseBackColor = true;
            txtThresholdStatus.Properties.ReadOnly = true;
            txtThresholdStatus.Size = new Size(430, 20);
            txtThresholdStatus.TabIndex = 23;
            // 
            // lblOreOrMineralType
            // 
            lblOreOrMineralType.Location = new Point(20, 20);
            lblOreOrMineralType.Name = "lblOreOrMineralType";
            lblOreOrMineralType.Size = new Size(99, 13);
            lblOreOrMineralType.TabIndex = 28;
            lblOreOrMineralType.Text = "Ore or Mineral Type:";
            // 
            // txtOreOrMineralType
            // 
            txtOreOrMineralType.Location = new Point(145, 17);
            txtOreOrMineralType.Name = "txtOreOrMineralType";
            txtOreOrMineralType.Properties.Appearance.BackColor = Color.LightYellow;
            txtOreOrMineralType.Properties.Appearance.Options.UseBackColor = true;
            txtOreOrMineralType.Properties.ReadOnly = true;
            txtOreOrMineralType.Size = new Size(230, 20);
            txtOreOrMineralType.TabIndex = 29;
            // 
            // lblExplosiveTradeName
            // 
            lblExplosiveTradeName.Location = new Point(398, 20);
            lblExplosiveTradeName.Name = "lblExplosiveTradeName";
            lblExplosiveTradeName.Size = new Size(153, 13);
            lblExplosiveTradeName.TabIndex = 30;
            lblExplosiveTradeName.Text = "Explosive Product / Tradename:";
            // 
            // txtExplosiveTradeName
            // 
            txtExplosiveTradeName.Location = new Point(549, 17);
            txtExplosiveTradeName.Name = "txtExplosiveTradeName";
            txtExplosiveTradeName.Properties.Appearance.BackColor = Color.LightYellow;
            txtExplosiveTradeName.Properties.Appearance.Options.UseBackColor = true;
            txtExplosiveTradeName.Properties.ReadOnly = true;
            txtExplosiveTradeName.Size = new Size(151, 20);
            txtExplosiveTradeName.TabIndex = 31;
            // 
            // grpWeibullParameters
            // 
            grpWeibullParameters.Appearance.BackColor = SystemColors.ButtonFace;
            grpWeibullParameters.Appearance.Options.UseBackColor = true;
            grpWeibullParameters.Appearance.Options.UseBorderColor = true;
            grpWeibullParameters.Appearance.Options.UseFont = true;
            grpWeibullParameters.Appearance.Options.UseForeColor = true;
            grpWeibullParameters.Controls.Add(lblSetDistance);
            grpWeibullParameters.Controls.Add(txtSetDistance);
            grpWeibullParameters.Controls.Add(lblRockStress);
            grpWeibullParameters.Controls.Add(txtRockStress);
            grpWeibullParameters.Controls.Add(lblDynamicTensile);
            grpWeibullParameters.Controls.Add(txtDynamicTensile);
            grpWeibullParameters.Controls.Add(lblWeibullShape);
            grpWeibullParameters.Controls.Add(txtWeibullShape);
            grpWeibullParameters.Controls.Add(lblCrackThreshold);
            grpWeibullParameters.Controls.Add(txtCrackThreshold);
            grpWeibullParameters.Controls.Add(lblStressRatio);
            grpWeibullParameters.Controls.Add(txtStressRatio);
            grpWeibullParameters.Controls.Add(lblInitiationProbability);
            grpWeibullParameters.Controls.Add(txtInitiationProbability);
            grpWeibullParameters.Controls.Add(lblCharacteristicLength);
            grpWeibullParameters.Controls.Add(txtCharacteristicLength);
            grpWeibullParameters.Controls.Add(lblThresholdProbability);
            grpWeibullParameters.Controls.Add(txtThresholdProbability);
            grpWeibullParameters.Controls.Add(lblMedianLength);
            grpWeibullParameters.Controls.Add(txtMedianLength);
            grpWeibullParameters.Controls.Add(lblNinetyPercentLength);
            grpWeibullParameters.Controls.Add(txtNinetyPercentLength);
            grpWeibullParameters.Controls.Add(lblThresholdStatus);
            grpWeibullParameters.Controls.Add(txtThresholdStatus);
            grpWeibullParameters.Location = new Point(12, 50);
            grpWeibullParameters.Name = "grpWeibullParameters";
            grpWeibullParameters.Size = new Size(696, 188);
            grpWeibullParameters.TabIndex = 28;
            grpWeibullParameters.Text = "Weibull Parameters";
            // 
            // lblExplanation
            // 
            lblExplanation.Appearance.BackColor = Color.LightYellow;
            lblExplanation.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblExplanation.Appearance.Options.UseBackColor = true;
            lblExplanation.Appearance.Options.UseFont = true;
            lblExplanation.AutoSizeMode = LabelAutoSizeMode.Vertical;
            lblExplanation.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            lblExplanation.Location = new Point(20, 250);
            lblExplanation.Name = "lblExplanation";
            lblExplanation.Size = new Size(680, 104);
            lblExplanation.TabIndex = 24;
            lblExplanation.Text = resources.GetString("lblExplanation.Text");
            // 
            // chartWeibull
            // 
            chartWeibull.BackColor = Color.White;
            chartWeibull.Location = new Point(20, 370);
            chartWeibull.Name = "chartWeibull";
            chartWeibull.Size = new Size(680, 220);
            chartWeibull.TabIndex = 25;
            // 
            // btnCalculate
            // 
            btnCalculate.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);
            btnCalculate.Appearance.Options.UseFont = true;
            btnCalculate.Location = new Point(480, 600);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(100, 28);
            btnCalculate.TabIndex = 26;
            btnCalculate.Text = "Calculate";
            btnCalculate.Click += btnCalculate_Click;
            // 
            // btnClose
            // 
            btnClose.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);
            btnClose.Appearance.Options.UseFont = true;
            btnClose.Location = new Point(600, 600);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(100, 28);
            btnClose.TabIndex = 27;
            btnClose.Text = "Close";
            btnClose.Click += btnClose_Click;
            // 
            // FormWeibullCrackProbability
            // 
            ClientSize = new Size(720, 650);
            Controls.Add(lblOreOrMineralType);
            Controls.Add(txtOreOrMineralType);
            Controls.Add(lblExplosiveTradeName);
            Controls.Add(txtExplosiveTradeName);
            Controls.Add(grpWeibullParameters);
            Controls.Add(lblExplanation);
            Controls.Add(chartWeibull);
            Controls.Add(btnCalculate);
            Controls.Add(btnClose);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormWeibullCrackProbability";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Weibull Crack Probability";
            Load += FormWeibullCrackProbability_Load;
            ((System.ComponentModel.ISupportInitialize)txtSetDistance.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtRockStress.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtDynamicTensile.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtWeibullShape.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtCrackThreshold.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtStressRatio.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtInitiationProbability.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtCharacteristicLength.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtThresholdProbability.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtMedianLength.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtNinetyPercentLength.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtThresholdStatus.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtOreOrMineralType.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtExplosiveTradeName.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)grpWeibullParameters).EndInit();
            grpWeibullParameters.ResumeLayout(false);
            grpWeibullParameters.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chartWeibull).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

    }
}
