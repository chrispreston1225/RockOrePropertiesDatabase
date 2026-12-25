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
        private CheckEdit chkAutoThreshold;
        private LabelControl lblRmr;
        private TextEdit txtRmr;
        private LabelControl lblRqd;
        private TextEdit txtRqd;
        private LabelControl lblJrc;
        private TextEdit txtJrc;
        private LabelControl lblFractureIndex;
        private TextEdit txtFractureIndex;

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
        private ChartControl chartWeibull;
        private LabelControl lblFragmentationProfile;
        private TextEdit txtModelDiagnostics;
        private SimpleButton btnExplanation;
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
            chkAutoThreshold = new CheckEdit();
            lblRmr = new LabelControl();
            txtRmr = new TextEdit();
            lblRqd = new LabelControl();
            txtRqd = new TextEdit();
            lblJrc = new LabelControl();
            txtJrc = new TextEdit();
            lblFractureIndex = new LabelControl();
            txtFractureIndex = new TextEdit();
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
            lblAdjustedStressRatio = new LabelControl();
            txtAdjustedStressRatio = new TextEdit();
            chartWeibull = new ChartControl();
            lblFragmentationProfile = new LabelControl();
            txtModelDiagnostics = new TextEdit();
            btnExplanation = new SimpleButton();
            btnCalculate = new SimpleButton();
            btnClose = new SimpleButton();
            ((System.ComponentModel.ISupportInitialize)txtSetDistance.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtRockStress.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtDynamicTensile.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtWeibullShape.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtCrackThreshold.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chkAutoThreshold.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtRmr.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtRqd.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtJrc.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtFractureIndex.Properties).BeginInit();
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
            ((System.ComponentModel.ISupportInitialize)txtAdjustedStressRatio.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartWeibull).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtModelDiagnostics.Properties).BeginInit();
            SuspendLayout();
            // 
            // lblSetDistance
            // 
            lblSetDistance.Location = new Point(43, 33);
            lblSetDistance.Name = "lblSetDistance";
            lblSetDistance.Size = new Size(101, 13);
            lblSetDistance.TabIndex = 0;
            lblSetDistance.Text = "Burden Distance (m):";
            // 
            // txtSetDistance
            // 
            txtSetDistance.Location = new Point(150, 30);
            txtSetDistance.Name = "txtSetDistance";
            txtSetDistance.Properties.Appearance.BackColor = Color.FromArgb(192, 255, 255);
            txtSetDistance.Properties.Appearance.Options.UseBackColor = true;
            txtSetDistance.Size = new Size(55, 20);
            txtSetDistance.TabIndex = 1;
            // 
            // lblRockStress
            // 
            lblRockStress.Location = new Point(453, 59);
            lblRockStress.Name = "lblRockStress";
            lblRockStress.Size = new Size(167, 13);
            lblRockStress.TabIndex = 2;
            lblRockStress.Text = "Rock Stress at Set Distance (MPa):";
            // 
            // txtRockStress
            // 
            txtRockStress.Location = new Point(626, 56);
            txtRockStress.Name = "txtRockStress";
            txtRockStress.Properties.Appearance.BackColor = Color.LightYellow;
            txtRockStress.Properties.Appearance.Options.UseBackColor = true;
            txtRockStress.Size = new Size(55, 20);
            txtRockStress.TabIndex = 3;
            // 
            // lblDynamicTensile
            // 
            lblDynamicTensile.Location = new Point(464, 85);
            lblDynamicTensile.Name = "lblDynamicTensile";
            lblDynamicTensile.Size = new Size(156, 13);
            lblDynamicTensile.TabIndex = 4;
            lblDynamicTensile.Text = "Dynamic Tensile Strength (MPa):";
            // 
            // txtDynamicTensile
            // 
            txtDynamicTensile.Location = new Point(626, 82);
            txtDynamicTensile.Name = "txtDynamicTensile";
            txtDynamicTensile.Properties.Appearance.BackColor = Color.LightYellow;
            txtDynamicTensile.Properties.Appearance.Options.UseBackColor = true;
            txtDynamicTensile.Size = new Size(55, 20);
            txtDynamicTensile.TabIndex = 5;
            // 
            // lblWeibullShape
            // 
            lblWeibullShape.Location = new Point(488, 111);
            lblWeibullShape.Name = "lblWeibullShape";
            lblWeibullShape.Size = new Size(132, 13);
            lblWeibullShape.TabIndex = 6;
            lblWeibullShape.Text = "Weibull Shape Parameter k:";
            // 
            // txtWeibullShape
            // 
            txtWeibullShape.EditValue = "2.00";
            txtWeibullShape.Location = new Point(626, 108);
            txtWeibullShape.Name = "txtWeibullShape";
            txtWeibullShape.Properties.Appearance.BackColor = Color.LightYellow;
            txtWeibullShape.Properties.Appearance.Options.UseBackColor = true;
            txtWeibullShape.Size = new Size(55, 20);
            txtWeibullShape.TabIndex = 7;
            // 
            // lblCrackThreshold
            // 
            lblCrackThreshold.Location = new Point(8, 137);
            lblCrackThreshold.Name = "lblCrackThreshold";
            lblCrackThreshold.Size = new Size(136, 13);
            lblCrackThreshold.TabIndex = 8;
            lblCrackThreshold.Text = "Crack Length Threshold (m):";
            // 
            // txtCrackThreshold
            // 
            txtCrackThreshold.EditValue = "1.00";
            txtCrackThreshold.Location = new Point(150, 134);
            txtCrackThreshold.Name = "txtCrackThreshold";
            txtCrackThreshold.Properties.Appearance.BackColor = Color.LightYellow;
            txtCrackThreshold.Properties.Appearance.Options.UseBackColor = true;
            txtCrackThreshold.Size = new Size(55, 20);
            txtCrackThreshold.TabIndex = 9;
            // 
            // chkAutoThreshold
            // 
            chkAutoThreshold.EditValue = true;
            chkAutoThreshold.Location = new Point(211, 134);
            chkAutoThreshold.Name = "chkAutoThreshold";
            chkAutoThreshold.Properties.Caption = "Auto (Stress = Dynamic Tensile)";
            chkAutoThreshold.Size = new Size(175, 20);
            chkAutoThreshold.TabIndex = 32;
            chkAutoThreshold.CheckedChanged += chkAutoThreshold_CheckedChanged;
            // 
            // lblRmr
            // 
            lblRmr.Location = new Point(119, 59);
            lblRmr.Name = "lblRmr";
            lblRmr.Size = new Size(26, 13);
            lblRmr.TabIndex = 24;
            lblRmr.Text = "RMR:";
            // 
            // txtRmr
            // 
            txtRmr.Location = new Point(150, 56);
            txtRmr.Name = "txtRmr";
            txtRmr.Properties.Appearance.BackColor = Color.LightYellow;
            txtRmr.Properties.Appearance.Options.UseBackColor = true;
            txtRmr.Size = new Size(55, 20);
            txtRmr.TabIndex = 25;
            // 
            // lblRqd
            // 
            lblRqd.Location = new Point(119, 85);
            lblRqd.Name = "lblRqd";
            lblRqd.Size = new Size(26, 13);
            lblRqd.TabIndex = 26;
            lblRqd.Text = "RQD:";
            // 
            // txtRqd
            // 
            txtRqd.Location = new Point(150, 82);
            txtRqd.Name = "txtRqd";
            txtRqd.Properties.Appearance.BackColor = Color.LightYellow;
            txtRqd.Properties.Appearance.Options.UseBackColor = true;
            txtRqd.Size = new Size(55, 20);
            txtRqd.TabIndex = 27;
            // 
            // lblJrc
            // 
            lblJrc.Location = new Point(123, 111);
            lblJrc.Name = "lblJrc";
            lblJrc.Size = new Size(23, 13);
            lblJrc.TabIndex = 28;
            lblJrc.Text = "JRC:";
            // 
            // txtJrc
            // 
            txtJrc.Location = new Point(150, 108);
            txtJrc.Name = "txtJrc";
            txtJrc.Properties.Appearance.BackColor = Color.LightYellow;
            txtJrc.Properties.Appearance.Options.UseBackColor = true;
            txtJrc.Size = new Size(55, 20);
            txtJrc.TabIndex = 29;
            // 
            // lblFractureIndex
            // 
            lblFractureIndex.Location = new Point(69, 163);
            lblFractureIndex.Name = "lblFractureIndex";
            lblFractureIndex.Size = new Size(76, 13);
            lblFractureIndex.TabIndex = 30;
            lblFractureIndex.Text = "Fracture Index:";
            // 
            // txtFractureIndex
            // 
            txtFractureIndex.Location = new Point(150, 160);
            txtFractureIndex.Name = "txtFractureIndex";
            txtFractureIndex.Properties.Appearance.BackColor = Color.LightYellow;
            txtFractureIndex.Properties.Appearance.Options.UseBackColor = true;
            txtFractureIndex.Size = new Size(55, 20);
            txtFractureIndex.TabIndex = 31;
            // 
            // lblStressRatio
            // 
            lblStressRatio.Location = new Point(474, 33);
            lblStressRatio.Name = "lblStressRatio";
            lblStressRatio.Size = new Size(146, 13);
            lblStressRatio.TabIndex = 10;
            lblStressRatio.Text = "Rock Stress / Dynamic Tensile:";
            // 
            // txtStressRatio
            // 
            txtStressRatio.Location = new Point(626, 30);
            txtStressRatio.Name = "txtStressRatio";
            txtStressRatio.Properties.Appearance.BackColor = Color.LightYellow;
            txtStressRatio.Properties.Appearance.Options.UseBackColor = true;
            txtStressRatio.Properties.ReadOnly = true;
            txtStressRatio.Size = new Size(55, 20);
            txtStressRatio.TabIndex = 11;
            // 
            // lblInitiationProbability
            // 
            lblInitiationProbability.Location = new Point(257, 59);
            lblInitiationProbability.Name = "lblInitiationProbability";
            lblInitiationProbability.Size = new Size(129, 13);
            lblInitiationProbability.TabIndex = 12;
            lblInitiationProbability.Text = "Crack Initiation Probability:";
            // 
            // txtInitiationProbability
            // 
            txtInitiationProbability.Location = new Point(392, 56);
            txtInitiationProbability.Name = "txtInitiationProbability";
            txtInitiationProbability.Properties.Appearance.BackColor = Color.LightYellow;
            txtInitiationProbability.Properties.Appearance.Options.UseBackColor = true;
            txtInitiationProbability.Properties.ReadOnly = true;
            txtInitiationProbability.Size = new Size(55, 20);
            txtInitiationProbability.TabIndex = 13;
            // 
            // lblCharacteristicLength
            // 
            lblCharacteristicLength.Location = new Point(231, 85);
            lblCharacteristicLength.Name = "lblCharacteristicLength";
            lblCharacteristicLength.Size = new Size(155, 13);
            lblCharacteristicLength.TabIndex = 14;
            lblCharacteristicLength.Text = "Characteristic Crack Length (m):";
            // 
            // txtCharacteristicLength
            // 
            txtCharacteristicLength.Location = new Point(392, 82);
            txtCharacteristicLength.Name = "txtCharacteristicLength";
            txtCharacteristicLength.Properties.Appearance.BackColor = Color.LightYellow;
            txtCharacteristicLength.Properties.Appearance.Options.UseBackColor = true;
            txtCharacteristicLength.Properties.ReadOnly = true;
            txtCharacteristicLength.Size = new Size(55, 20);
            txtCharacteristicLength.TabIndex = 15;
            // 
            // lblThresholdProbability
            // 
            lblThresholdProbability.Location = new Point(236, 111);
            lblThresholdProbability.Name = "lblThresholdProbability";
            lblThresholdProbability.Size = new Size(150, 13);
            lblThresholdProbability.TabIndex = 16;
            lblThresholdProbability.Text = "P(Crack Length >= Threshold):";
            // 
            // txtThresholdProbability
            // 
            txtThresholdProbability.Location = new Point(392, 108);
            txtThresholdProbability.Name = "txtThresholdProbability";
            txtThresholdProbability.Properties.Appearance.BackColor = Color.LightYellow;
            txtThresholdProbability.Properties.Appearance.Options.UseBackColor = true;
            txtThresholdProbability.Properties.ReadOnly = true;
            txtThresholdProbability.Size = new Size(55, 20);
            txtThresholdProbability.TabIndex = 17;
            // 
            // lblMedianLength
            // 
            lblMedianLength.Location = new Point(235, 137);
            lblMedianLength.Name = "lblMedianLength";
            lblMedianLength.Size = new Size(123, 13);
            lblMedianLength.TabIndex = 18;
            lblMedianLength.Text = "Median Crack Length (m):";
            // 
            // txtMedianLength
            // 
            txtMedianLength.Location = new Point(392, 134);
            txtMedianLength.Name = "txtMedianLength";
            txtMedianLength.Properties.Appearance.BackColor = Color.LightYellow;
            txtMedianLength.Properties.Appearance.Options.UseBackColor = true;
            txtMedianLength.Properties.ReadOnly = true;
            txtMedianLength.Size = new Size(55, 20);
            txtMedianLength.TabIndex = 19;
            // 
            // lblNinetyPercentLength
            // 
            lblNinetyPercentLength.Location = new Point(225, 33);
            lblNinetyPercentLength.Name = "lblNinetyPercentLength";
            lblNinetyPercentLength.Size = new Size(161, 13);
            lblNinetyPercentLength.TabIndex = 20;
            lblNinetyPercentLength.Text = "90th Percentile Crack Length (m):";
            // 
            // txtNinetyPercentLength
            // 
            txtNinetyPercentLength.Location = new Point(392, 30);
            txtNinetyPercentLength.Name = "txtNinetyPercentLength";
            txtNinetyPercentLength.Properties.Appearance.BackColor = Color.LightYellow;
            txtNinetyPercentLength.Properties.Appearance.Options.UseBackColor = true;
            txtNinetyPercentLength.Properties.ReadOnly = true;
            txtNinetyPercentLength.Size = new Size(55, 20);
            txtNinetyPercentLength.TabIndex = 21;
            // 
            // lblThresholdStatus
            // 
            lblThresholdStatus.Location = new Point(301, 163);
            lblThresholdStatus.Name = "lblThresholdStatus";
            lblThresholdStatus.Size = new Size(85, 13);
            lblThresholdStatus.TabIndex = 22;
            lblThresholdStatus.Text = "Threshold Status:";
            // 
            // txtThresholdStatus
            // 
            txtThresholdStatus.Location = new Point(392, 160);
            txtThresholdStatus.Name = "txtThresholdStatus";
            txtThresholdStatus.Properties.Appearance.BackColor = Color.LightYellow;
            txtThresholdStatus.Properties.Appearance.Options.UseBackColor = true;
            txtThresholdStatus.Properties.ReadOnly = true;
            txtThresholdStatus.Size = new Size(289, 20);
            txtThresholdStatus.TabIndex = 23;
            // 
            // lblOreOrMineralType
            // 
            lblOreOrMineralType.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);
            lblOreOrMineralType.Appearance.Options.UseFont = true;
            lblOreOrMineralType.Location = new Point(20, 20);
            lblOreOrMineralType.Name = "lblOreOrMineralType";
            lblOreOrMineralType.Size = new Size(114, 13);
            lblOreOrMineralType.TabIndex = 28;
            lblOreOrMineralType.Text = "Ore or Mineral Type:";
            // 
            // txtOreOrMineralType
            // 
            txtOreOrMineralType.Location = new Point(140, 17);
            txtOreOrMineralType.Name = "txtOreOrMineralType";
            txtOreOrMineralType.Properties.Appearance.BackColor = Color.White;
            txtOreOrMineralType.Properties.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);
            txtOreOrMineralType.Properties.Appearance.Options.UseBackColor = true;
            txtOreOrMineralType.Properties.Appearance.Options.UseFont = true;
            txtOreOrMineralType.Properties.ReadOnly = true;
            txtOreOrMineralType.Size = new Size(205, 20);
            txtOreOrMineralType.TabIndex = 29;
            // 
            // lblExplosiveTradeName
            // 
            lblExplosiveTradeName.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);
            lblExplosiveTradeName.Appearance.Options.UseFont = true;
            lblExplosiveTradeName.Location = new Point(351, 20);
            lblExplosiveTradeName.Name = "lblExplosiveTradeName";
            lblExplosiveTradeName.Size = new Size(124, 13);
            lblExplosiveTradeName.TabIndex = 30;
            lblExplosiveTradeName.Text = "Explosive Tradename:";
            // 
            // txtExplosiveTradeName
            // 
            txtExplosiveTradeName.Location = new Point(481, 17);
            txtExplosiveTradeName.Name = "txtExplosiveTradeName";
            txtExplosiveTradeName.Properties.Appearance.BackColor = Color.White;
            txtExplosiveTradeName.Properties.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);
            txtExplosiveTradeName.Properties.Appearance.Options.UseBackColor = true;
            txtExplosiveTradeName.Properties.Appearance.Options.UseFont = true;
            txtExplosiveTradeName.Properties.ReadOnly = true;
            txtExplosiveTradeName.Size = new Size(227, 20);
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
            grpWeibullParameters.Controls.Add(lblCrackThreshold);
            grpWeibullParameters.Controls.Add(txtCrackThreshold);
            grpWeibullParameters.Controls.Add(chkAutoThreshold);
            grpWeibullParameters.Controls.Add(lblDynamicTensile);
            grpWeibullParameters.Controls.Add(lblAdjustedStressRatio);
            grpWeibullParameters.Controls.Add(txtAdjustedStressRatio);
            grpWeibullParameters.Controls.Add(txtDynamicTensile);
            grpWeibullParameters.Controls.Add(lblStressRatio);
            grpWeibullParameters.Controls.Add(txtStressRatio);
            grpWeibullParameters.Controls.Add(lblWeibullShape);
            grpWeibullParameters.Controls.Add(lblInitiationProbability);
            grpWeibullParameters.Controls.Add(txtInitiationProbability);
            grpWeibullParameters.Controls.Add(txtWeibullShape);
            grpWeibullParameters.Controls.Add(lblCharacteristicLength);
            grpWeibullParameters.Controls.Add(txtCharacteristicLength);
            grpWeibullParameters.Controls.Add(lblThresholdProbability);
            grpWeibullParameters.Controls.Add(txtThresholdProbability);
            grpWeibullParameters.Controls.Add(lblMedianLength);
            grpWeibullParameters.Controls.Add(txtMedianLength);
            grpWeibullParameters.Controls.Add(lblNinetyPercentLength);
            grpWeibullParameters.Controls.Add(txtNinetyPercentLength);
            grpWeibullParameters.Controls.Add(lblRmr);
            grpWeibullParameters.Controls.Add(txtRmr);
            grpWeibullParameters.Controls.Add(lblRqd);
            grpWeibullParameters.Controls.Add(txtRqd);
            grpWeibullParameters.Controls.Add(lblJrc);
            grpWeibullParameters.Controls.Add(txtJrc);
            grpWeibullParameters.Controls.Add(lblFractureIndex);
            grpWeibullParameters.Controls.Add(txtFractureIndex);
            grpWeibullParameters.Controls.Add(lblThresholdStatus);
            grpWeibullParameters.Controls.Add(txtThresholdStatus);
            grpWeibullParameters.Location = new Point(12, 50);
            grpWeibullParameters.Name = "grpWeibullParameters";
            grpWeibullParameters.Size = new Size(727, 188);
            grpWeibullParameters.TabIndex = 28;
            grpWeibullParameters.Text = "Weibull Parameters";
            // 
            // lblAdjustedStressRatio
            // 
            lblAdjustedStressRatio.Location = new Point(518, 137);
            lblAdjustedStressRatio.Name = "lblAdjustedStressRatio";
            lblAdjustedStressRatio.Size = new Size(85, 13);
            lblAdjustedStressRatio.TabIndex = 10;
            lblAdjustedStressRatio.Text = "Adj. Stress Ratio:";
            // 
            // txtAdjustedStressRatio
            // 
            txtAdjustedStressRatio.Location = new Point(626, 134);
            txtAdjustedStressRatio.Name = "txtAdjustedStressRatio";
            txtAdjustedStressRatio.Properties.Appearance.BackColor = Color.LightYellow;
            txtAdjustedStressRatio.Properties.Appearance.Options.UseBackColor = true;
            txtAdjustedStressRatio.Properties.ReadOnly = true;
            txtAdjustedStressRatio.Size = new Size(55, 20);
            txtAdjustedStressRatio.TabIndex = 11;
            // 
            // chartWeibull
            // 
            chartWeibull.BackColor = Color.White;
            chartWeibull.Location = new Point(12, 250);
            chartWeibull.Name = "chartWeibull";
            chartWeibull.Size = new Size(727, 220);
            chartWeibull.TabIndex = 24;
            // 
            // lblFragmentationProfile
            // 
            lblFragmentationProfile.Location = new Point(244, 480);
            lblFragmentationProfile.Name = "lblFragmentationProfile";
            lblFragmentationProfile.Size = new Size(106, 13);
            lblFragmentationProfile.TabIndex = 43;
            lblFragmentationProfile.Text = "Fragmentation Profile:";
            // 
            // txtModelDiagnostics
            // 
            txtModelDiagnostics.Location = new Point(356, 476);
            txtModelDiagnostics.Name = "txtModelDiagnostics";
            txtModelDiagnostics.Properties.Appearance.BackColor = Color.LightYellow;
            txtModelDiagnostics.Properties.Appearance.Font = new Font("Tahoma", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtModelDiagnostics.Properties.Appearance.Options.UseBackColor = true;
            txtModelDiagnostics.Properties.Appearance.Options.UseFont = true;
            txtModelDiagnostics.Properties.ReadOnly = true;
            txtModelDiagnostics.Size = new Size(267, 20);
            txtModelDiagnostics.TabIndex = 44;
            // 
            // btnExplanation
            // 
            btnExplanation.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);
            btnExplanation.Appearance.Options.UseFont = true;
            btnExplanation.Location = new Point(629, 476);
            btnExplanation.Name = "btnExplanation";
            btnExplanation.Size = new Size(110, 20);
            btnExplanation.TabIndex = 25;
            btnExplanation.Text = "Explanation";
            btnExplanation.Click += btnExplanation_Click;
            // 
            // btnCalculate
            // 
            btnCalculate.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);
            btnCalculate.Appearance.Options.UseFont = true;
            btnCalculate.Location = new Point(12, 476);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(110, 20);
            btnCalculate.TabIndex = 26;
            btnCalculate.Text = "Calculate";
            btnCalculate.Click += btnCalculate_Click;
            // 
            // btnClose
            // 
            btnClose.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);
            btnClose.Appearance.Options.UseFont = true;
            btnClose.Location = new Point(128, 476);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(110, 20);
            btnClose.TabIndex = 27;
            btnClose.Text = "Close";
            btnClose.Click += btnClose_Click;
            // 
            // FormWeibullCrackProbability
            // 
            ClientSize = new Size(754, 505);
            Controls.Add(lblOreOrMineralType);
            Controls.Add(txtOreOrMineralType);
            Controls.Add(lblExplosiveTradeName);
            Controls.Add(txtExplosiveTradeName);
            Controls.Add(grpWeibullParameters);
            Controls.Add(chartWeibull);
            Controls.Add(lblFragmentationProfile);
            Controls.Add(txtModelDiagnostics);
            Controls.Add(btnExplanation);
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
            ((System.ComponentModel.ISupportInitialize)chkAutoThreshold.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtRmr.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtRqd.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtJrc.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtFractureIndex.Properties).EndInit();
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
            ((System.ComponentModel.ISupportInitialize)txtAdjustedStressRatio.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartWeibull).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtModelDiagnostics.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private LabelControl lblAdjustedStressRatio;
        private TextEdit txtAdjustedStressRatio;
    }
}
