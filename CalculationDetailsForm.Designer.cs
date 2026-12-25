using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace RockOrePropertiesDatabase
{
    public partial class CalculationDetailsForm
    {
        private System.ComponentModel.IContainer components = null;

        private GroupControl previewGrpEnergyDissipation;
        private GroupControl previewGrpPredictedBlastingParameters;
        private GroupControl previewGrpDynamicChar;
        private GroupControl previewGrpLocalStrengths;
        private GroupControl previewGrpSavedRecords;

        private ComboBoxEdit previewTxtExplosiveName;
        private TextEdit previewTxtDiameter;
        private TextEdit previewTxtBlastholeCollar;
        private TextEdit previewTxtBlastholeDepth;
        private TextEdit previewTxtLength;
        private TextEdit previewTxtLDRatio;
        private TextEdit previewTxtExplosiveDensity;
        private TextEdit previewTxtWeightStrength;
        private TextEdit previewTxtBulkStrength;
        private TextEdit previewTxtTotalMass;
        private TextEdit previewTxtTotalQ;
        private TextEdit previewTxtDetonationVelocity;
        private TextEdit previewTxtImpedanceValueEnergy;
        private TextEdit previewTxtDetonationPressure;
        private TextEdit previewTxtGasPressure;
        private TextEdit previewTxtDistance;
        private TextEdit previewTxtChargePerDelay;
        private TextEdit previewTxtScaledDistance;
        private TextEdit previewTxtScaledTime;
        private TextEdit previewTxtChargeEnergyPerDelay;
        private SimpleButton previewBtnAi;
        private SimpleButton previewBtnRefreshCalculations;
        private SimpleButton previewBtnWeibullCrackProbability;
        private CheckEdit previewChkExplosive;

        private TextEdit previewTxtDynamicYoungs;
        private TextEdit previewTxtDynamicBulk;
        private TextEdit previewTxtDynamicShear;
        private TextEdit previewTxtDynamicPoisson;
        private TextEdit previewTxtFracture;
        private TextEdit previewTxtDynamicPWave;
        private TextEdit previewTxtDynamicSWave;
        private TextEdit previewTxtImpedance;
        private TextEdit previewTxtPpv;
        private TextEdit previewTxtStress;
        private TextEdit previewTxtStressBoreholePressure;
        private TextEdit previewTxtGasPressureSetDistance;

        private TextEdit previewTxtStaticTensile;
        private TextEdit previewTxtStaticCompressive;
        private TextEdit previewTxtDynamicTensile;
        private TextEdit previewTxtDynamicCompressive;
        private TextEdit previewTxtInSituTensile;
        private TextEdit previewTxtInSituCompressive;

        private SimpleButton previewBtnClose;
        private ComboBoxEdit previewCboSavedRecords;
        private SimpleButton previewBtnSave;
        private SimpleButton previewBtnDelete;
        private SimpleButton previewBtnExport;
        private SimpleButton previewBtnList;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CalculationDetailsForm));
            lblExplosiveName = new LabelControl();
            lblHoleDiameter = new LabelControl();
            lblBlastholeCollar = new LabelControl();
            lblBlastholeDepth = new LabelControl();
            lblColumnLength = new LabelControl();
            lblLDRatio = new LabelControl();
            lblChargeDensity = new LabelControl();
            lblEnergyWs = new LabelControl();
            lblEnergyBs = new LabelControl();
            lblTotalMass = new LabelControl();
            lblTotalQ = new LabelControl();
            lblVelocity = new LabelControl();
            lblImpedanceEnergy = new LabelControl();
            lblDetPressure = new LabelControl();
            lblThermochemPressure = new LabelControl();
            lblSetDistance = new LabelControl();
            lblChargePerDelay = new LabelControl();
            lblScaledDistance = new LabelControl();
            lblScaledTime = new LabelControl();
            lblChargeEnergyPerDelay = new LabelControl();
            lblDynamicYoungs = new LabelControl();
            lblDynamicBulk = new LabelControl();
            lblDynamicShear = new LabelControl();
            lblDynamicPoisson = new LabelControl();
            lblFracture = new LabelControl();
            lblDynamicPWave = new LabelControl();
            lblDynamicSWave = new LabelControl();
            lblDynamicImpedance = new LabelControl();
            lblPpv = new LabelControl();
            lblStress = new LabelControl();
            lblStressBoreholePressure = new LabelControl();
            lblGasPressureSetDistance = new LabelControl();
            lblStaticTensile = new LabelControl();
            lblStaticCompressive = new LabelControl();
            lblDynamicTensile = new LabelControl();
            lblDynamicCompressive = new LabelControl();
            lblInSituTensile = new LabelControl();
            lblInSituCompressive = new LabelControl();
            lblSavedRecordName = new LabelControl();
            previewGrpEnergyDissipation = new GroupControl();
            previewChkExplosive = new CheckEdit();
            previewBtnAi = new SimpleButton();
            previewTxtChargePerDelay = new TextEdit();
            previewTxtDistance = new TextEdit();
            previewTxtScaledDistance = new TextEdit();
            previewTxtScaledTime = new TextEdit();
            previewTxtChargeEnergyPerDelay = new TextEdit();
            previewTxtGasPressure = new TextEdit();
            previewTxtDetonationPressure = new TextEdit();
            previewTxtImpedanceValueEnergy = new TextEdit();
            previewTxtDetonationVelocity = new TextEdit();
            previewTxtTotalQ = new TextEdit();
            previewTxtTotalMass = new TextEdit();
            previewTxtBulkStrength = new TextEdit();
            previewTxtWeightStrength = new TextEdit();
            previewTxtExplosiveDensity = new TextEdit();
            previewTxtLDRatio = new TextEdit();
            previewTxtLength = new TextEdit();
            previewTxtBlastholeCollar = new TextEdit();
            previewTxtBlastholeDepth = new TextEdit();
            previewTxtDiameter = new TextEdit();
            previewTxtExplosiveName = new ComboBoxEdit();
            previewGrpPredictedBlastingParameters = new GroupControl();
            previewTxtPpv = new TextEdit();
            previewTxtStress = new TextEdit();
            previewTxtStressBoreholePressure = new TextEdit();
            previewTxtGasPressureSetDistance = new TextEdit();
            previewBtnRefreshCalculations = new SimpleButton();
            previewBtnWeibullCrackProbability = new SimpleButton();
            previewGrpDynamicChar = new GroupControl();
            previewTxtImpedance = new TextEdit();
            previewTxtDynamicSWave = new TextEdit();
            previewTxtDynamicPWave = new TextEdit();
            previewTxtFracture = new TextEdit();
            previewTxtDynamicPoisson = new TextEdit();
            previewTxtDynamicShear = new TextEdit();
            previewTxtDynamicBulk = new TextEdit();
            previewTxtDynamicYoungs = new TextEdit();
            previewGrpLocalStrengths = new GroupControl();
            previewTxtInSituCompressive = new TextEdit();
            previewTxtInSituTensile = new TextEdit();
            previewTxtDynamicCompressive = new TextEdit();
            previewTxtDynamicTensile = new TextEdit();
            previewTxtStaticCompressive = new TextEdit();
            previewTxtStaticTensile = new TextEdit();
            previewGrpSavedRecords = new GroupControl();
            previewBtnList = new SimpleButton();
            previewBtnExport = new SimpleButton();
            previewBtnDelete = new SimpleButton();
            previewBtnSave = new SimpleButton();
            previewCboSavedRecords = new ComboBoxEdit();
            previewBtnClose = new SimpleButton();
            alertControl1 = new DevExpress.XtraBars.Alerter.AlertControl(components);
            ((System.ComponentModel.ISupportInitialize)previewGrpEnergyDissipation).BeginInit();
            previewGrpEnergyDissipation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)previewChkExplosive.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtChargePerDelay.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtDistance.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtScaledDistance.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtScaledTime.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtChargeEnergyPerDelay.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtGasPressure.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtDetonationPressure.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtImpedanceValueEnergy.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtDetonationVelocity.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtTotalQ.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtTotalMass.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtBulkStrength.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtWeightStrength.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtExplosiveDensity.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtLDRatio.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtLength.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtBlastholeCollar.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtBlastholeDepth.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtDiameter.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtExplosiveName.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)previewGrpPredictedBlastingParameters).BeginInit();
            previewGrpPredictedBlastingParameters.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)previewTxtPpv.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtStress.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtStressBoreholePressure.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtGasPressureSetDistance.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)previewGrpDynamicChar).BeginInit();
            previewGrpDynamicChar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)previewTxtImpedance.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtDynamicSWave.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtDynamicPWave.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtFracture.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtDynamicPoisson.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtDynamicShear.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtDynamicBulk.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtDynamicYoungs.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)previewGrpLocalStrengths).BeginInit();
            previewGrpLocalStrengths.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)previewTxtInSituCompressive.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtInSituTensile.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtDynamicCompressive.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtDynamicTensile.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtStaticCompressive.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtStaticTensile.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)previewGrpSavedRecords).BeginInit();
            previewGrpSavedRecords.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)previewCboSavedRecords.Properties).BeginInit();
            SuspendLayout();
            // 
            // lblExplosiveName
            // 
            lblExplosiveName.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);
            lblExplosiveName.Appearance.Options.UseFont = true;
            lblExplosiveName.Location = new Point(55, 29);
            lblExplosiveName.Name = "lblExplosiveName";
            lblExplosiveName.Size = new Size(91, 13);
            lblExplosiveName.TabIndex = 31;
            lblExplosiveName.Text = "Explosive Name:";
            // 
            // lblHoleDiameter
            // 
            lblHoleDiameter.Location = new Point(50, 55);
            lblHoleDiameter.Name = "lblHoleDiameter";
            lblHoleDiameter.Size = new Size(98, 13);
            lblHoleDiameter.TabIndex = 30;
            lblHoleDiameter.Text = "Hole Diameter (mm):";
            // 
            // lblBlastholeCollar
            // 
            lblBlastholeCollar.Location = new Point(282, 81);
            lblBlastholeCollar.Name = "lblBlastholeCollar";
            lblBlastholeCollar.Size = new Size(96, 13);
            lblBlastholeCollar.TabIndex = 29;
            lblBlastholeCollar.Text = "Blasthole Collar (m):";
            // 
            // lblBlastholeDepth
            // 
            lblBlastholeDepth.Location = new Point(280, 56);
            lblBlastholeDepth.Name = "lblBlastholeDepth";
            lblBlastholeDepth.Size = new Size(98, 13);
            lblBlastholeDepth.TabIndex = 29;
            lblBlastholeDepth.Text = "Blasthole Depth (m):";
            // 
            // lblColumnLength
            // 
            lblColumnLength.Location = new Point(54, 81);
            lblColumnLength.Name = "lblColumnLength";
            lblColumnLength.Size = new Size(94, 13);
            lblColumnLength.TabIndex = 28;
            lblColumnLength.Text = "Column Length (m):";
            // 
            // lblLDRatio
            // 
            lblLDRatio.Location = new Point(102, 107);
            lblLDRatio.Name = "lblLDRatio";
            lblLDRatio.Size = new Size(44, 13);
            lblLDRatio.TabIndex = 27;
            lblLDRatio.Text = "LD Ratio:";
            // 
            // lblChargeDensity
            // 
            lblChargeDensity.Location = new Point(258, 107);
            lblChargeDensity.Name = "lblChargeDensity";
            lblChargeDensity.Size = new Size(120, 13);
            lblChargeDensity.TabIndex = 26;
            lblChargeDensity.Text = "Charge Density (gm/mL):";
            // 
            // lblEnergyWs
            // 
            lblEnergyWs.Location = new Point(60, 134);
            lblEnergyWs.Name = "lblEnergyWs";
            lblEnergyWs.Size = new Size(86, 13);
            lblEnergyWs.TabIndex = 25;
            lblEnergyWs.Text = "Energy - WS (%):";
            // 
            // lblEnergyBs
            // 
            lblEnergyBs.Location = new Point(296, 134);
            lblEnergyBs.Name = "lblEnergyBs";
            lblEnergyBs.Size = new Size(82, 13);
            lblEnergyBs.TabIndex = 24;
            lblEnergyBs.Text = "Energy - BS (%):";
            // 
            // lblTotalMass
            // 
            lblTotalMass.Location = new Point(69, 159);
            lblTotalMass.Name = "lblTotalMass";
            lblTotalMass.Size = new Size(77, 13);
            lblTotalMass.TabIndex = 23;
            lblTotalMass.Text = "Total Mass (kg):";
            // 
            // lblTotalQ
            // 
            lblTotalQ.Location = new Point(315, 159);
            lblTotalQ.Name = "lblTotalQ";
            lblTotalQ.Size = new Size(63, 13);
            lblTotalQ.TabIndex = 22;
            lblTotalQ.Text = "Total Q (MJ):";
            // 
            // lblVelocity
            // 
            lblVelocity.Location = new Point(77, 185);
            lblVelocity.Name = "lblVelocity";
            lblVelocity.Size = new Size(69, 13);
            lblVelocity.TabIndex = 21;
            lblVelocity.Text = "Velocity (m/s):";
            // 
            // lblImpedanceEnergy
            // 
            lblImpedanceEnergy.Location = new Point(240, 185);
            lblImpedanceEnergy.Name = "lblImpedanceEnergy";
            lblImpedanceEnergy.Size = new Size(138, 13);
            lblImpedanceEnergy.TabIndex = 20;
            lblImpedanceEnergy.Text = "Impedance Value (MN·s/m³):";
            // 
            // lblDetPressure
            // 
            lblDetPressure.Location = new Point(38, 212);
            lblDetPressure.Name = "lblDetPressure";
            lblDetPressure.Size = new Size(108, 13);
            lblDetPressure.TabIndex = 19;
            lblDetPressure.Text = "Det PressureCJ (GPa):";
            // 
            // lblThermochemPressure
            // 
            lblThermochemPressure.Location = new Point(223, 211);
            lblThermochemPressure.Name = "lblThermochemPressure";
            lblThermochemPressure.Size = new Size(155, 13);
            lblThermochemPressure.TabIndex = 18;
            lblThermochemPressure.Text = "Thermochemical Pressure (GPa):";
            // 
            // lblSetDistance
            // 
            lblSetDistance.Location = new Point(47, 237);
            lblSetDistance.Name = "lblSetDistance";
            lblSetDistance.Size = new Size(101, 13);
            lblSetDistance.TabIndex = 17;
            lblSetDistance.Text = "Burden Distance (m):";
            // 
            // lblChargePerDelay
            // 
            lblChargePerDelay.Location = new Point(19, 263);
            lblChargePerDelay.Name = "lblChargePerDelay";
            lblChargePerDelay.Size = new Size(129, 13);
            lblChargePerDelay.TabIndex = 16;
            lblChargePerDelay.Text = "Charge Weight/Delay (kg):";
            // 
            // lblScaledDistance
            // 
            lblScaledDistance.Location = new Point(21, 289);
            lblScaledDistance.Name = "lblScaledDistance";
            lblScaledDistance.Size = new Size(127, 13);
            lblScaledDistance.TabIndex = 15;
            lblScaledDistance.Text = "Scaled Distance (m/kg¹/²):";
            // 
            // lblScaledTime
            // 
            lblScaledTime.Location = new Point(265, 289);
            lblScaledTime.Name = "lblScaledTime";
            lblScaledTime.Size = new Size(113, 13);
            lblScaledTime.TabIndex = 14;
            lblScaledTime.Text = "Scaled Time (us/MJ¹/²):";
            // 
            // lblChargeEnergyPerDelay
            // 
            lblChargeEnergyPerDelay.Location = new Point(247, 263);
            lblChargeEnergyPerDelay.Name = "lblChargeEnergyPerDelay";
            lblChargeEnergyPerDelay.Size = new Size(131, 13);
            lblChargeEnergyPerDelay.TabIndex = 13;
            lblChargeEnergyPerDelay.Text = "Charge Energy/Delay (MJ):";
            // 
            // lblDynamicYoungs
            // 
            lblDynamicYoungs.Location = new Point(111, 29);
            lblDynamicYoungs.Name = "lblDynamicYoungs";
            lblDynamicYoungs.Size = new Size(113, 13);
            lblDynamicYoungs.TabIndex = 36;
            lblDynamicYoungs.Text = "Young's Modulus (GPa):";
            // 
            // lblDynamicBulk
            // 
            lblDynamicBulk.Location = new Point(129, 55);
            lblDynamicBulk.Name = "lblDynamicBulk";
            lblDynamicBulk.Size = new Size(95, 13);
            lblDynamicBulk.TabIndex = 35;
            lblDynamicBulk.Text = "Bulk Modulus (GPa):";
            // 
            // lblDynamicShear
            // 
            lblDynamicShear.Location = new Point(120, 81);
            lblDynamicShear.Name = "lblDynamicShear";
            lblDynamicShear.Size = new Size(104, 13);
            lblDynamicShear.TabIndex = 34;
            lblDynamicShear.Text = "Shear Modulus (GPa):";
            // 
            // lblDynamicPoisson
            // 
            lblDynamicPoisson.Location = new Point(149, 107);
            lblDynamicPoisson.Name = "lblDynamicPoisson";
            lblDynamicPoisson.Size = new Size(75, 13);
            lblDynamicPoisson.TabIndex = 33;
            lblDynamicPoisson.Text = "Poisson's Ratio:";
            // 
            // lblFracture
            // 
            lblFracture.Location = new Point(148, 133);
            lblFracture.Name = "lblFracture";
            lblFracture.Size = new Size(76, 13);
            lblFracture.TabIndex = 32;
            lblFracture.Text = "Fracture Index:";
            // 
            // lblDynamicPWave
            // 
            lblDynamicPWave.Location = new Point(114, 159);
            lblDynamicPWave.Name = "lblDynamicPWave";
            lblDynamicPWave.Size = new Size(110, 13);
            lblDynamicPWave.TabIndex = 31;
            lblDynamicPWave.Text = "P-Wave Velocity (m/s):";
            // 
            // lblDynamicSWave
            // 
            lblDynamicSWave.Location = new Point(114, 185);
            lblDynamicSWave.Name = "lblDynamicSWave";
            lblDynamicSWave.Size = new Size(110, 13);
            lblDynamicSWave.TabIndex = 30;
            lblDynamicSWave.Text = "S-Wave Velocity (m/s):";
            // 
            // lblDynamicImpedance
            // 
            lblDynamicImpedance.Location = new Point(86, 211);
            lblDynamicImpedance.Name = "lblDynamicImpedance";
            lblDynamicImpedance.Size = new Size(138, 13);
            lblDynamicImpedance.TabIndex = 29;
            lblDynamicImpedance.Text = "Impedance Value (MN·s/m³):";
            // 
            // lblPpv
            // 
            lblPpv.Location = new Point(43, 29);
            lblPpv.Name = "lblPpv";
            lblPpv.Size = new Size(191, 13);
            lblPpv.TabIndex = 28;
            lblPpv.Text = "Particle Velocity at Set Distance (mm/s):";
            // 
            // lblStress
            // 
            lblStress.Location = new Point(67, 55);
            lblStress.Name = "lblStress";
            lblStress.Size = new Size(167, 13);
            lblStress.TabIndex = 27;
            lblStress.Text = "Rock Stress at Set Distance (MPa):";
            // 
            // lblStressBoreholePressure
            // 
            lblStressBoreholePressure.Location = new Point(48, 83);
            lblStressBoreholePressure.Name = "lblStressBoreholePressure";
            lblStressBoreholePressure.Size = new Size(186, 13);
            lblStressBoreholePressure.TabIndex = 40;
            lblStressBoreholePressure.Text = "Borehole Stress at Set Distance (MPa):";
            // 
            // lblGasPressureSetDistance
            // 
            lblGasPressureSetDistance.Location = new Point(60, 107);
            lblGasPressureSetDistance.Name = "lblGasPressureSetDistance";
            lblGasPressureSetDistance.Size = new Size(174, 13);
            lblGasPressureSetDistance.TabIndex = 41;
            lblGasPressureSetDistance.Text = "Gas Pressure at Set Distance (MPa):";
            // 
            // lblStaticTensile
            // 
            lblStaticTensile.Location = new Point(52, 29);
            lblStaticTensile.Name = "lblStaticTensile";
            lblStaticTensile.Size = new Size(172, 13);
            lblStaticTensile.TabIndex = 38;
            lblStaticTensile.Text = "Static Tensile Strength - UTS (MPa):";
            // 
            // lblStaticCompressive
            // 
            lblStaticCompressive.Location = new Point(23, 55);
            lblStaticCompressive.Name = "lblStaticCompressive";
            lblStaticCompressive.Size = new Size(201, 13);
            lblStaticCompressive.TabIndex = 37;
            lblStaticCompressive.Text = "Static Compressive Strength - UCS (MPa):";
            // 
            // lblDynamicTensile
            // 
            lblDynamicTensile.Location = new Point(68, 81);
            lblDynamicTensile.Name = "lblDynamicTensile";
            lblDynamicTensile.Size = new Size(156, 13);
            lblDynamicTensile.TabIndex = 36;
            lblDynamicTensile.Text = "Dynamic Tensile Strength (MPa):";
            // 
            // lblDynamicCompressive
            // 
            lblDynamicCompressive.Location = new Point(40, 107);
            lblDynamicCompressive.Name = "lblDynamicCompressive";
            lblDynamicCompressive.Size = new Size(184, 13);
            lblDynamicCompressive.TabIndex = 35;
            lblDynamicCompressive.Text = "Dynamic Compressive Strength (MPa):";
            // 
            // lblInSituTensile
            // 
            lblInSituTensile.Location = new Point(76, 133);
            lblInSituTensile.Name = "lblInSituTensile";
            lblInSituTensile.Size = new Size(148, 13);
            lblInSituTensile.TabIndex = 34;
            lblInSituTensile.Text = "In-Situ Tensile Strength (MPa):";
            // 
            // lblInSituCompressive
            // 
            lblInSituCompressive.Location = new Point(48, 160);
            lblInSituCompressive.Name = "lblInSituCompressive";
            lblInSituCompressive.Size = new Size(176, 13);
            lblInSituCompressive.TabIndex = 33;
            lblInSituCompressive.Text = "In-Situ Compressive Strength (MPa):";
            // 
            // lblSavedRecordName
            // 
            lblSavedRecordName.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);
            lblSavedRecordName.Appearance.Options.UseFont = true;
            lblSavedRecordName.Location = new Point(8, 28);
            lblSavedRecordName.Name = "lblSavedRecordName";
            lblSavedRecordName.Size = new Size(92, 13);
            lblSavedRecordName.TabIndex = 39;
            lblSavedRecordName.Text = "Rock/Ore Name:";
            // 
            // previewGrpEnergyDissipation
            // 
            previewGrpEnergyDissipation.Appearance.BackColor = SystemColors.ButtonFace;
            previewGrpEnergyDissipation.Appearance.Options.UseBackColor = true;
            previewGrpEnergyDissipation.Appearance.Options.UseBorderColor = true;
            previewGrpEnergyDissipation.Appearance.Options.UseFont = true;
            previewGrpEnergyDissipation.Appearance.Options.UseForeColor = true;
            previewGrpEnergyDissipation.Controls.Add(previewChkExplosive);
            previewGrpEnergyDissipation.Controls.Add(previewBtnAi);
            previewGrpEnergyDissipation.Controls.Add(previewTxtChargePerDelay);
            previewGrpEnergyDissipation.Controls.Add(previewTxtDistance);
            previewGrpEnergyDissipation.Controls.Add(previewTxtScaledDistance);
            previewGrpEnergyDissipation.Controls.Add(previewTxtScaledTime);
            previewGrpEnergyDissipation.Controls.Add(previewTxtChargeEnergyPerDelay);
            previewGrpEnergyDissipation.Controls.Add(previewTxtGasPressure);
            previewGrpEnergyDissipation.Controls.Add(previewTxtDetonationPressure);
            previewGrpEnergyDissipation.Controls.Add(previewTxtImpedanceValueEnergy);
            previewGrpEnergyDissipation.Controls.Add(previewTxtDetonationVelocity);
            previewGrpEnergyDissipation.Controls.Add(previewTxtTotalQ);
            previewGrpEnergyDissipation.Controls.Add(previewTxtTotalMass);
            previewGrpEnergyDissipation.Controls.Add(previewTxtBulkStrength);
            previewGrpEnergyDissipation.Controls.Add(previewTxtWeightStrength);
            previewGrpEnergyDissipation.Controls.Add(previewTxtExplosiveDensity);
            previewGrpEnergyDissipation.Controls.Add(previewTxtLDRatio);
            previewGrpEnergyDissipation.Controls.Add(previewTxtLength);
            previewGrpEnergyDissipation.Controls.Add(previewTxtBlastholeCollar);
            previewGrpEnergyDissipation.Controls.Add(previewTxtBlastholeDepth);
            previewGrpEnergyDissipation.Controls.Add(previewTxtDiameter);
            previewGrpEnergyDissipation.Controls.Add(previewTxtExplosiveName);
            previewGrpEnergyDissipation.Controls.Add(lblChargePerDelay);
            previewGrpEnergyDissipation.Controls.Add(lblSetDistance);
            previewGrpEnergyDissipation.Controls.Add(lblScaledDistance);
            previewGrpEnergyDissipation.Controls.Add(lblScaledTime);
            previewGrpEnergyDissipation.Controls.Add(lblChargeEnergyPerDelay);
            previewGrpEnergyDissipation.Controls.Add(lblThermochemPressure);
            previewGrpEnergyDissipation.Controls.Add(lblDetPressure);
            previewGrpEnergyDissipation.Controls.Add(lblImpedanceEnergy);
            previewGrpEnergyDissipation.Controls.Add(lblVelocity);
            previewGrpEnergyDissipation.Controls.Add(lblTotalQ);
            previewGrpEnergyDissipation.Controls.Add(lblTotalMass);
            previewGrpEnergyDissipation.Controls.Add(lblEnergyBs);
            previewGrpEnergyDissipation.Controls.Add(lblEnergyWs);
            previewGrpEnergyDissipation.Controls.Add(lblChargeDensity);
            previewGrpEnergyDissipation.Controls.Add(lblLDRatio);
            previewGrpEnergyDissipation.Controls.Add(lblColumnLength);
            previewGrpEnergyDissipation.Controls.Add(lblBlastholeCollar);
            previewGrpEnergyDissipation.Controls.Add(lblBlastholeDepth);
            previewGrpEnergyDissipation.Controls.Add(lblHoleDiameter);
            previewGrpEnergyDissipation.Controls.Add(lblExplosiveName);
            previewGrpEnergyDissipation.Location = new Point(441, 12);
            previewGrpEnergyDissipation.Name = "previewGrpEnergyDissipation";
            previewGrpEnergyDissipation.Size = new Size(469, 315);
            previewGrpEnergyDissipation.TabIndex = 0;
            previewGrpEnergyDissipation.Text = "Energy Dissipation Characteristics";
            // 
            // previewChkExplosive
            // 
            previewChkExplosive.Enabled = false;
            previewChkExplosive.Location = new Point(414, 26);
            previewChkExplosive.Name = "previewChkExplosive";
            previewChkExplosive.Properties.Caption = "";
            previewChkExplosive.Size = new Size(20, 20);
            previewChkExplosive.TabIndex = 2;
            // 
            // previewBtnAi
            // 
            previewBtnAi.Location = new Point(389, 26);
            previewBtnAi.Name = "previewBtnAi";
            previewBtnAi.Size = new Size(20, 20);
            previewBtnAi.TabIndex = 1;
            previewBtnAi.Text = "A";
            // 
            // previewTxtChargePerDelay
            // 
            previewTxtChargePerDelay.Location = new Point(156, 260);
            previewTxtChargePerDelay.Name = "previewTxtChargePerDelay";
            previewTxtChargePerDelay.Properties.Appearance.BackColor = Color.LightYellow;
            previewTxtChargePerDelay.Properties.Appearance.Options.UseBackColor = true;
            previewTxtChargePerDelay.Properties.ReadOnly = true;
            previewTxtChargePerDelay.Size = new Size(60, 20);
            previewTxtChargePerDelay.TabIndex = 18;
            // 
            // previewTxtDistance
            // 
            previewTxtDistance.Location = new Point(154, 234);
            previewTxtDistance.Name = "previewTxtDistance";
            previewTxtDistance.Properties.Appearance.BackColor = Color.FromArgb(192, 255, 255);
            previewTxtDistance.Properties.Appearance.Options.UseBackColor = true;
            previewTxtDistance.Properties.ReadOnly = true;
            previewTxtDistance.Size = new Size(60, 20);
            previewTxtDistance.TabIndex = 17;
            // 
            // previewTxtScaledDistance
            // 
            previewTxtScaledDistance.Location = new Point(156, 286);
            previewTxtScaledDistance.Name = "previewTxtScaledDistance";
            previewTxtScaledDistance.Properties.Appearance.BackColor = Color.LightYellow;
            previewTxtScaledDistance.Properties.Appearance.Options.UseBackColor = true;
            previewTxtScaledDistance.Properties.ReadOnly = true;
            previewTxtScaledDistance.Size = new Size(60, 20);
            previewTxtScaledDistance.TabIndex = 19;
            // 
            // previewTxtScaledTime
            // 
            previewTxtScaledTime.Location = new Point(384, 286);
            previewTxtScaledTime.Name = "previewTxtScaledTime";
            previewTxtScaledTime.Properties.Appearance.BackColor = Color.LightYellow;
            previewTxtScaledTime.Properties.Appearance.Options.UseBackColor = true;
            previewTxtScaledTime.Properties.ReadOnly = true;
            previewTxtScaledTime.Size = new Size(60, 20);
            previewTxtScaledTime.TabIndex = 20;
            // 
            // previewTxtChargeEnergyPerDelay
            // 
            previewTxtChargeEnergyPerDelay.Location = new Point(384, 260);
            previewTxtChargeEnergyPerDelay.Name = "previewTxtChargeEnergyPerDelay";
            previewTxtChargeEnergyPerDelay.Properties.Appearance.BackColor = Color.LightYellow;
            previewTxtChargeEnergyPerDelay.Properties.Appearance.Options.UseBackColor = true;
            previewTxtChargeEnergyPerDelay.Properties.ReadOnly = true;
            previewTxtChargeEnergyPerDelay.Size = new Size(60, 20);
            previewTxtChargeEnergyPerDelay.TabIndex = 21;
            // 
            // previewTxtGasPressure
            // 
            previewTxtGasPressure.Location = new Point(384, 208);
            previewTxtGasPressure.Name = "previewTxtGasPressure";
            previewTxtGasPressure.Properties.Appearance.BackColor = Color.LightYellow;
            previewTxtGasPressure.Properties.Appearance.Options.UseBackColor = true;
            previewTxtGasPressure.Properties.ReadOnly = true;
            previewTxtGasPressure.Size = new Size(60, 20);
            previewTxtGasPressure.TabIndex = 16;
            // 
            // previewTxtDetonationPressure
            // 
            previewTxtDetonationPressure.Location = new Point(154, 208);
            previewTxtDetonationPressure.Name = "previewTxtDetonationPressure";
            previewTxtDetonationPressure.Properties.Appearance.BackColor = Color.LightYellow;
            previewTxtDetonationPressure.Properties.Appearance.Options.UseBackColor = true;
            previewTxtDetonationPressure.Properties.ReadOnly = true;
            previewTxtDetonationPressure.Size = new Size(60, 20);
            previewTxtDetonationPressure.TabIndex = 15;
            // 
            // previewTxtImpedanceValueEnergy
            // 
            previewTxtImpedanceValueEnergy.Location = new Point(384, 182);
            previewTxtImpedanceValueEnergy.Name = "previewTxtImpedanceValueEnergy";
            previewTxtImpedanceValueEnergy.Properties.Appearance.BackColor = Color.LightYellow;
            previewTxtImpedanceValueEnergy.Properties.Appearance.Options.UseBackColor = true;
            previewTxtImpedanceValueEnergy.Properties.ReadOnly = true;
            previewTxtImpedanceValueEnergy.Size = new Size(60, 20);
            previewTxtImpedanceValueEnergy.TabIndex = 14;
            // 
            // previewTxtDetonationVelocity
            // 
            previewTxtDetonationVelocity.Location = new Point(154, 182);
            previewTxtDetonationVelocity.Name = "previewTxtDetonationVelocity";
            previewTxtDetonationVelocity.Properties.Appearance.BackColor = Color.LightYellow;
            previewTxtDetonationVelocity.Properties.Appearance.Options.UseBackColor = true;
            previewTxtDetonationVelocity.Properties.ReadOnly = true;
            previewTxtDetonationVelocity.Size = new Size(60, 20);
            previewTxtDetonationVelocity.TabIndex = 13;
            // 
            // previewTxtTotalQ
            // 
            previewTxtTotalQ.Location = new Point(384, 156);
            previewTxtTotalQ.Name = "previewTxtTotalQ";
            previewTxtTotalQ.Properties.Appearance.BackColor = Color.LightYellow;
            previewTxtTotalQ.Properties.Appearance.Options.UseBackColor = true;
            previewTxtTotalQ.Properties.ReadOnly = true;
            previewTxtTotalQ.Size = new Size(60, 20);
            previewTxtTotalQ.TabIndex = 12;
            // 
            // previewTxtTotalMass
            // 
            previewTxtTotalMass.Location = new Point(154, 156);
            previewTxtTotalMass.Name = "previewTxtTotalMass";
            previewTxtTotalMass.Properties.Appearance.BackColor = Color.LightYellow;
            previewTxtTotalMass.Properties.Appearance.Options.UseBackColor = true;
            previewTxtTotalMass.Properties.ReadOnly = true;
            previewTxtTotalMass.Size = new Size(60, 20);
            previewTxtTotalMass.TabIndex = 11;
            // 
            // previewTxtBulkStrength
            // 
            previewTxtBulkStrength.Location = new Point(384, 130);
            previewTxtBulkStrength.Name = "previewTxtBulkStrength";
            previewTxtBulkStrength.Properties.Appearance.BackColor = Color.LightYellow;
            previewTxtBulkStrength.Properties.Appearance.Options.UseBackColor = true;
            previewTxtBulkStrength.Properties.ReadOnly = true;
            previewTxtBulkStrength.Size = new Size(60, 20);
            previewTxtBulkStrength.TabIndex = 10;
            // 
            // previewTxtWeightStrength
            // 
            previewTxtWeightStrength.Location = new Point(154, 130);
            previewTxtWeightStrength.Name = "previewTxtWeightStrength";
            previewTxtWeightStrength.Properties.Appearance.BackColor = Color.LightYellow;
            previewTxtWeightStrength.Properties.Appearance.Options.UseBackColor = true;
            previewTxtWeightStrength.Properties.ReadOnly = true;
            previewTxtWeightStrength.Size = new Size(60, 20);
            previewTxtWeightStrength.TabIndex = 9;
            // 
            // previewTxtExplosiveDensity
            // 
            previewTxtExplosiveDensity.Location = new Point(384, 104);
            previewTxtExplosiveDensity.Name = "previewTxtExplosiveDensity";
            previewTxtExplosiveDensity.Properties.Appearance.BackColor = Color.LightYellow;
            previewTxtExplosiveDensity.Properties.Appearance.Options.UseBackColor = true;
            previewTxtExplosiveDensity.Properties.ReadOnly = true;
            previewTxtExplosiveDensity.Size = new Size(60, 20);
            previewTxtExplosiveDensity.TabIndex = 8;
            // 
            // previewTxtLDRatio
            // 
            previewTxtLDRatio.Location = new Point(154, 104);
            previewTxtLDRatio.Name = "previewTxtLDRatio";
            previewTxtLDRatio.Properties.Appearance.BackColor = Color.LightYellow;
            previewTxtLDRatio.Properties.Appearance.Options.UseBackColor = true;
            previewTxtLDRatio.Properties.ReadOnly = true;
            previewTxtLDRatio.Size = new Size(60, 20);
            previewTxtLDRatio.TabIndex = 7;
            // 
            // previewTxtLength
            // 
            previewTxtLength.Location = new Point(154, 78);
            previewTxtLength.Name = "previewTxtLength";
            previewTxtLength.Properties.Appearance.BackColor = Color.FromArgb(192, 255, 255);
            previewTxtLength.Properties.Appearance.Options.UseBackColor = true;
            previewTxtLength.Properties.ReadOnly = true;
            previewTxtLength.Size = new Size(60, 20);
            previewTxtLength.TabIndex = 4;
            // 
            // previewTxtBlastholeCollar
            // 
            previewTxtBlastholeCollar.Location = new Point(384, 78);
            previewTxtBlastholeCollar.Name = "previewTxtBlastholeCollar";
            previewTxtBlastholeCollar.Properties.Appearance.BackColor = Color.LightYellow;
            previewTxtBlastholeCollar.Properties.Appearance.Options.UseBackColor = true;
            previewTxtBlastholeCollar.Properties.ReadOnly = true;
            previewTxtBlastholeCollar.Size = new Size(60, 20);
            previewTxtBlastholeCollar.TabIndex = 6;
            // 
            // previewTxtBlastholeDepth
            // 
            previewTxtBlastholeDepth.Location = new Point(384, 53);
            previewTxtBlastholeDepth.Name = "previewTxtBlastholeDepth";
            previewTxtBlastholeDepth.Properties.Appearance.BackColor = Color.FromArgb(192, 255, 255);
            previewTxtBlastholeDepth.Properties.Appearance.Options.UseBackColor = true;
            previewTxtBlastholeDepth.Properties.ReadOnly = true;
            previewTxtBlastholeDepth.Size = new Size(60, 20);
            previewTxtBlastholeDepth.TabIndex = 5;
            // 
            // previewTxtDiameter
            // 
            previewTxtDiameter.Location = new Point(154, 52);
            previewTxtDiameter.Name = "previewTxtDiameter";
            previewTxtDiameter.Properties.Appearance.BackColor = Color.FromArgb(192, 255, 255);
            previewTxtDiameter.Properties.Appearance.Options.UseBackColor = true;
            previewTxtDiameter.Properties.ReadOnly = true;
            previewTxtDiameter.Size = new Size(60, 20);
            previewTxtDiameter.TabIndex = 3;
            // 
            // previewTxtExplosiveName
            // 
            previewTxtExplosiveName.Location = new Point(154, 26);
            previewTxtExplosiveName.Name = "previewTxtExplosiveName";
            previewTxtExplosiveName.Properties.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);
            previewTxtExplosiveName.Properties.Appearance.Options.UseFont = true;
            previewTxtExplosiveName.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            previewTxtExplosiveName.Size = new Size(230, 20);
            previewTxtExplosiveName.TabIndex = 0;
            // 
            // previewGrpPredictedBlastingParameters
            // 
            previewGrpPredictedBlastingParameters.Appearance.BackColor = SystemColors.ButtonFace;
            previewGrpPredictedBlastingParameters.Appearance.Options.UseBackColor = true;
            previewGrpPredictedBlastingParameters.Appearance.Options.UseBorderColor = true;
            previewGrpPredictedBlastingParameters.Appearance.Options.UseFont = true;
            previewGrpPredictedBlastingParameters.Appearance.Options.UseForeColor = true;
            previewGrpPredictedBlastingParameters.Controls.Add(previewTxtPpv);
            previewGrpPredictedBlastingParameters.Controls.Add(previewTxtStress);
            previewGrpPredictedBlastingParameters.Controls.Add(previewTxtStressBoreholePressure);
            previewGrpPredictedBlastingParameters.Controls.Add(previewTxtGasPressureSetDistance);
            previewGrpPredictedBlastingParameters.Controls.Add(lblPpv);
            previewGrpPredictedBlastingParameters.Controls.Add(lblStress);
            previewGrpPredictedBlastingParameters.Controls.Add(lblStressBoreholePressure);
            previewGrpPredictedBlastingParameters.Controls.Add(lblGasPressureSetDistance);
            previewGrpPredictedBlastingParameters.Location = new Point(441, 333);
            previewGrpPredictedBlastingParameters.Name = "previewGrpPredictedBlastingParameters";
            previewGrpPredictedBlastingParameters.Size = new Size(469, 135);
            previewGrpPredictedBlastingParameters.TabIndex = 42;
            previewGrpPredictedBlastingParameters.Text = "Predicted Blasting Parameters";
            // 
            // previewTxtPpv
            // 
            previewTxtPpv.Location = new Point(240, 26);
            previewTxtPpv.Name = "previewTxtPpv";
            previewTxtPpv.Properties.Appearance.BackColor = Color.LightYellow;
            previewTxtPpv.Properties.Appearance.Options.UseBackColor = true;
            previewTxtPpv.Properties.ReadOnly = true;
            previewTxtPpv.Size = new Size(60, 20);
            previewTxtPpv.TabIndex = 22;
            // 
            // previewTxtStress
            // 
            previewTxtStress.Location = new Point(240, 52);
            previewTxtStress.Name = "previewTxtStress";
            previewTxtStress.Properties.Appearance.BackColor = Color.LightYellow;
            previewTxtStress.Properties.Appearance.Options.UseBackColor = true;
            previewTxtStress.Properties.ReadOnly = true;
            previewTxtStress.Size = new Size(60, 20);
            previewTxtStress.TabIndex = 23;
            previewTxtStress.EditValueChanged += previewTxtStress_EditValueChanged;
            // 
            // previewTxtStressBoreholePressure
            // 
            previewTxtStressBoreholePressure.Location = new Point(240, 78);
            previewTxtStressBoreholePressure.Name = "previewTxtStressBoreholePressure";
            previewTxtStressBoreholePressure.Properties.Appearance.BackColor = Color.LightYellow;
            previewTxtStressBoreholePressure.Properties.Appearance.Options.UseBackColor = true;
            previewTxtStressBoreholePressure.Properties.ReadOnly = true;
            previewTxtStressBoreholePressure.Size = new Size(60, 20);
            previewTxtStressBoreholePressure.TabIndex = 24;
            // 
            // previewTxtGasPressureSetDistance
            // 
            previewTxtGasPressureSetDistance.Location = new Point(240, 104);
            previewTxtGasPressureSetDistance.Name = "previewTxtGasPressureSetDistance";
            previewTxtGasPressureSetDistance.Properties.Appearance.BackColor = Color.LightYellow;
            previewTxtGasPressureSetDistance.Properties.Appearance.Options.UseBackColor = true;
            previewTxtGasPressureSetDistance.Properties.ReadOnly = true;
            previewTxtGasPressureSetDistance.Size = new Size(60, 20);
            previewTxtGasPressureSetDistance.TabIndex = 25;
            // 
            // previewBtnRefreshCalculations
            // 
            previewBtnRefreshCalculations.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);
            previewBtnRefreshCalculations.Appearance.Options.UseFont = true;
            previewBtnRefreshCalculations.Location = new Point(232, 557);
            previewBtnRefreshCalculations.Name = "previewBtnRefreshCalculations";
            previewBtnRefreshCalculations.Size = new Size(203, 24);
            previewBtnRefreshCalculations.TabIndex = 41;
            previewBtnRefreshCalculations.Text = "Refresh All Calculations";
            // 
            // previewBtnWeibullCrackProbability
            // 
            previewBtnWeibullCrackProbability.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);
            previewBtnWeibullCrackProbability.Appearance.Options.UseFont = true;
            previewBtnWeibullCrackProbability.Location = new Point(441, 474);
            previewBtnWeibullCrackProbability.Name = "previewBtnWeibullCrackProbability";
            previewBtnWeibullCrackProbability.Size = new Size(170, 24);
            previewBtnWeibullCrackProbability.TabIndex = 42;
            previewBtnWeibullCrackProbability.Text = "Weibull Crack Probability";
            // 
            // previewGrpDynamicChar
            // 
            previewGrpDynamicChar.Appearance.BackColor = Color.Gainsboro;
            previewGrpDynamicChar.Appearance.Options.UseBackColor = true;
            previewGrpDynamicChar.Appearance.Options.UseBorderColor = true;
            previewGrpDynamicChar.Appearance.Options.UseFont = true;
            previewGrpDynamicChar.Appearance.Options.UseForeColor = true;
            previewGrpDynamicChar.Controls.Add(previewTxtImpedance);
            previewGrpDynamicChar.Controls.Add(previewTxtDynamicSWave);
            previewGrpDynamicChar.Controls.Add(previewTxtDynamicPWave);
            previewGrpDynamicChar.Controls.Add(previewTxtFracture);
            previewGrpDynamicChar.Controls.Add(previewTxtDynamicPoisson);
            previewGrpDynamicChar.Controls.Add(previewTxtDynamicShear);
            previewGrpDynamicChar.Controls.Add(previewTxtDynamicBulk);
            previewGrpDynamicChar.Controls.Add(previewTxtDynamicYoungs);
            previewGrpDynamicChar.Controls.Add(lblDynamicImpedance);
            previewGrpDynamicChar.Controls.Add(lblDynamicSWave);
            previewGrpDynamicChar.Controls.Add(lblDynamicPWave);
            previewGrpDynamicChar.Controls.Add(lblFracture);
            previewGrpDynamicChar.Controls.Add(lblDynamicPoisson);
            previewGrpDynamicChar.Controls.Add(lblDynamicShear);
            previewGrpDynamicChar.Controls.Add(lblDynamicBulk);
            previewGrpDynamicChar.Controls.Add(lblDynamicYoungs);
            previewGrpDynamicChar.Location = new Point(12, 12);
            previewGrpDynamicChar.Name = "previewGrpDynamicChar";
            previewGrpDynamicChar.Size = new Size(423, 238);
            previewGrpDynamicChar.TabIndex = 1;
            previewGrpDynamicChar.Text = "Dynamic Characteristics Summary";
            // 
            // previewTxtImpedance
            // 
            previewTxtImpedance.Location = new Point(230, 208);
            previewTxtImpedance.Name = "previewTxtImpedance";
            previewTxtImpedance.Properties.Appearance.BackColor = Color.LightYellow;
            previewTxtImpedance.Properties.Appearance.Options.UseBackColor = true;
            previewTxtImpedance.Properties.ReadOnly = true;
            previewTxtImpedance.Size = new Size(60, 20);
            previewTxtImpedance.TabIndex = 7;
            // 
            // previewTxtDynamicSWave
            // 
            previewTxtDynamicSWave.Location = new Point(230, 182);
            previewTxtDynamicSWave.Name = "previewTxtDynamicSWave";
            previewTxtDynamicSWave.Properties.Appearance.BackColor = Color.LightYellow;
            previewTxtDynamicSWave.Properties.Appearance.Options.UseBackColor = true;
            previewTxtDynamicSWave.Properties.ReadOnly = true;
            previewTxtDynamicSWave.Size = new Size(60, 20);
            previewTxtDynamicSWave.TabIndex = 6;
            // 
            // previewTxtDynamicPWave
            // 
            previewTxtDynamicPWave.Location = new Point(230, 156);
            previewTxtDynamicPWave.Name = "previewTxtDynamicPWave";
            previewTxtDynamicPWave.Properties.Appearance.BackColor = Color.LightYellow;
            previewTxtDynamicPWave.Properties.Appearance.Options.UseBackColor = true;
            previewTxtDynamicPWave.Properties.ReadOnly = true;
            previewTxtDynamicPWave.Size = new Size(60, 20);
            previewTxtDynamicPWave.TabIndex = 5;
            // 
            // previewTxtFracture
            // 
            previewTxtFracture.Location = new Point(230, 130);
            previewTxtFracture.Name = "previewTxtFracture";
            previewTxtFracture.Properties.Appearance.BackColor = Color.LightYellow;
            previewTxtFracture.Properties.Appearance.Options.UseBackColor = true;
            previewTxtFracture.Properties.ReadOnly = true;
            previewTxtFracture.Size = new Size(60, 20);
            previewTxtFracture.TabIndex = 4;
            // 
            // previewTxtDynamicPoisson
            // 
            previewTxtDynamicPoisson.Location = new Point(230, 104);
            previewTxtDynamicPoisson.Name = "previewTxtDynamicPoisson";
            previewTxtDynamicPoisson.Properties.Appearance.BackColor = Color.LightYellow;
            previewTxtDynamicPoisson.Properties.Appearance.Options.UseBackColor = true;
            previewTxtDynamicPoisson.Properties.ReadOnly = true;
            previewTxtDynamicPoisson.Size = new Size(60, 20);
            previewTxtDynamicPoisson.TabIndex = 3;
            // 
            // previewTxtDynamicShear
            // 
            previewTxtDynamicShear.Location = new Point(230, 78);
            previewTxtDynamicShear.Name = "previewTxtDynamicShear";
            previewTxtDynamicShear.Properties.Appearance.BackColor = Color.LightYellow;
            previewTxtDynamicShear.Properties.Appearance.Options.UseBackColor = true;
            previewTxtDynamicShear.Properties.ReadOnly = true;
            previewTxtDynamicShear.Size = new Size(60, 20);
            previewTxtDynamicShear.TabIndex = 2;
            // 
            // previewTxtDynamicBulk
            // 
            previewTxtDynamicBulk.Location = new Point(230, 52);
            previewTxtDynamicBulk.Name = "previewTxtDynamicBulk";
            previewTxtDynamicBulk.Properties.Appearance.BackColor = Color.LightYellow;
            previewTxtDynamicBulk.Properties.Appearance.Options.UseBackColor = true;
            previewTxtDynamicBulk.Properties.ReadOnly = true;
            previewTxtDynamicBulk.Size = new Size(60, 20);
            previewTxtDynamicBulk.TabIndex = 1;
            // 
            // previewTxtDynamicYoungs
            // 
            previewTxtDynamicYoungs.Location = new Point(230, 26);
            previewTxtDynamicYoungs.Name = "previewTxtDynamicYoungs";
            previewTxtDynamicYoungs.Properties.Appearance.BackColor = Color.LightYellow;
            previewTxtDynamicYoungs.Properties.Appearance.Options.UseBackColor = true;
            previewTxtDynamicYoungs.Properties.ReadOnly = true;
            previewTxtDynamicYoungs.Size = new Size(60, 20);
            previewTxtDynamicYoungs.TabIndex = 0;
            // 
            // previewGrpLocalStrengths
            // 
            previewGrpLocalStrengths.Appearance.BackColor = Color.Gainsboro;
            previewGrpLocalStrengths.Appearance.Options.UseBackColor = true;
            previewGrpLocalStrengths.Appearance.Options.UseBorderColor = true;
            previewGrpLocalStrengths.Appearance.Options.UseFont = true;
            previewGrpLocalStrengths.Appearance.Options.UseForeColor = true;
            previewGrpLocalStrengths.Controls.Add(previewTxtInSituCompressive);
            previewGrpLocalStrengths.Controls.Add(previewTxtInSituTensile);
            previewGrpLocalStrengths.Controls.Add(previewTxtDynamicCompressive);
            previewGrpLocalStrengths.Controls.Add(previewTxtDynamicTensile);
            previewGrpLocalStrengths.Controls.Add(previewTxtStaticCompressive);
            previewGrpLocalStrengths.Controls.Add(previewTxtStaticTensile);
            previewGrpLocalStrengths.Controls.Add(lblInSituCompressive);
            previewGrpLocalStrengths.Controls.Add(lblInSituTensile);
            previewGrpLocalStrengths.Controls.Add(lblDynamicCompressive);
            previewGrpLocalStrengths.Controls.Add(lblDynamicTensile);
            previewGrpLocalStrengths.Controls.Add(lblStaticCompressive);
            previewGrpLocalStrengths.Controls.Add(lblStaticTensile);
            previewGrpLocalStrengths.Location = new Point(12, 256);
            previewGrpLocalStrengths.Name = "previewGrpLocalStrengths";
            previewGrpLocalStrengths.Size = new Size(423, 186);
            previewGrpLocalStrengths.TabIndex = 2;
            previewGrpLocalStrengths.Text = "Local Strength Values Summary";
            // 
            // previewTxtInSituCompressive
            // 
            previewTxtInSituCompressive.Location = new Point(230, 156);
            previewTxtInSituCompressive.Name = "previewTxtInSituCompressive";
            previewTxtInSituCompressive.Properties.Appearance.BackColor = Color.LightYellow;
            previewTxtInSituCompressive.Properties.Appearance.Options.UseBackColor = true;
            previewTxtInSituCompressive.Properties.ReadOnly = true;
            previewTxtInSituCompressive.Size = new Size(60, 20);
            previewTxtInSituCompressive.TabIndex = 5;
            // 
            // previewTxtInSituTensile
            // 
            previewTxtInSituTensile.Location = new Point(230, 130);
            previewTxtInSituTensile.Name = "previewTxtInSituTensile";
            previewTxtInSituTensile.Properties.Appearance.BackColor = Color.LightYellow;
            previewTxtInSituTensile.Properties.Appearance.Options.UseBackColor = true;
            previewTxtInSituTensile.Properties.ReadOnly = true;
            previewTxtInSituTensile.Size = new Size(60, 20);
            previewTxtInSituTensile.TabIndex = 4;
            // 
            // previewTxtDynamicCompressive
            // 
            previewTxtDynamicCompressive.Location = new Point(230, 104);
            previewTxtDynamicCompressive.Name = "previewTxtDynamicCompressive";
            previewTxtDynamicCompressive.Properties.Appearance.BackColor = Color.LightYellow;
            previewTxtDynamicCompressive.Properties.Appearance.Options.UseBackColor = true;
            previewTxtDynamicCompressive.Properties.ReadOnly = true;
            previewTxtDynamicCompressive.Size = new Size(60, 20);
            previewTxtDynamicCompressive.TabIndex = 3;
            // 
            // previewTxtDynamicTensile
            // 
            previewTxtDynamicTensile.Location = new Point(230, 78);
            previewTxtDynamicTensile.Name = "previewTxtDynamicTensile";
            previewTxtDynamicTensile.Properties.Appearance.BackColor = Color.LightYellow;
            previewTxtDynamicTensile.Properties.Appearance.Options.UseBackColor = true;
            previewTxtDynamicTensile.Properties.ReadOnly = true;
            previewTxtDynamicTensile.Size = new Size(60, 20);
            previewTxtDynamicTensile.TabIndex = 2;
            // 
            // previewTxtStaticCompressive
            // 
            previewTxtStaticCompressive.Location = new Point(230, 52);
            previewTxtStaticCompressive.Name = "previewTxtStaticCompressive";
            previewTxtStaticCompressive.Properties.Appearance.BackColor = Color.FromArgb(192, 255, 255);
            previewTxtStaticCompressive.Properties.Appearance.Options.UseBackColor = true;
            previewTxtStaticCompressive.Properties.ReadOnly = true;
            previewTxtStaticCompressive.Size = new Size(60, 20);
            previewTxtStaticCompressive.TabIndex = 1;
            // 
            // previewTxtStaticTensile
            // 
            previewTxtStaticTensile.Location = new Point(230, 26);
            previewTxtStaticTensile.Name = "previewTxtStaticTensile";
            previewTxtStaticTensile.Properties.Appearance.BackColor = Color.FromArgb(192, 255, 255);
            previewTxtStaticTensile.Properties.Appearance.Options.UseBackColor = true;
            previewTxtStaticTensile.Properties.ReadOnly = true;
            previewTxtStaticTensile.Size = new Size(60, 20);
            previewTxtStaticTensile.TabIndex = 0;
            // 
            // previewGrpSavedRecords
            // 
            previewGrpSavedRecords.Appearance.BackColor = SystemColors.ButtonFace;
            previewGrpSavedRecords.Appearance.Options.UseBackColor = true;
            previewGrpSavedRecords.Appearance.Options.UseBorderColor = true;
            previewGrpSavedRecords.Appearance.Options.UseFont = true;
            previewGrpSavedRecords.Appearance.Options.UseForeColor = true;
            previewGrpSavedRecords.Controls.Add(previewBtnList);
            previewGrpSavedRecords.Controls.Add(previewBtnExport);
            previewGrpSavedRecords.Controls.Add(previewBtnDelete);
            previewGrpSavedRecords.Controls.Add(previewBtnSave);
            previewGrpSavedRecords.Controls.Add(previewCboSavedRecords);
            previewGrpSavedRecords.Controls.Add(lblSavedRecordName);
            previewGrpSavedRecords.Location = new Point(12, 448);
            previewGrpSavedRecords.Name = "previewGrpSavedRecords";
            previewGrpSavedRecords.Size = new Size(423, 103);
            previewGrpSavedRecords.TabIndex = 3;
            previewGrpSavedRecords.Text = "Save All Rock and Explosive Fields";
            // 
            // previewBtnList
            // 
            previewBtnList.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);
            previewBtnList.Appearance.Options.UseFont = true;
            previewBtnList.Enabled = false;
            previewBtnList.Location = new Point(311, 70);
            previewBtnList.Name = "previewBtnList";
            previewBtnList.Size = new Size(107, 20);
            previewBtnList.TabIndex = 38;
            previewBtnList.Text = "&List All Ores";
            // 
            // previewBtnExport
            // 
            previewBtnExport.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);
            previewBtnExport.Appearance.Options.UseFont = true;
            previewBtnExport.Enabled = false;
            previewBtnExport.Location = new Point(311, 44);
            previewBtnExport.Name = "previewBtnExport";
            previewBtnExport.Size = new Size(107, 20);
            previewBtnExport.TabIndex = 37;
            previewBtnExport.Text = "&Export to Excel";
            // 
            // previewBtnDelete
            // 
            previewBtnDelete.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);
            previewBtnDelete.Appearance.Options.UseFont = true;
            previewBtnDelete.Enabled = false;
            previewBtnDelete.Location = new Point(82, 70);
            previewBtnDelete.Name = "previewBtnDelete";
            previewBtnDelete.Size = new Size(68, 20);
            previewBtnDelete.TabIndex = 36;
            previewBtnDelete.Text = "&Delete";
            // 
            // previewBtnSave
            // 
            previewBtnSave.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);
            previewBtnSave.Appearance.Options.UseFont = true;
            previewBtnSave.Enabled = false;
            previewBtnSave.Location = new Point(8, 70);
            previewBtnSave.Name = "previewBtnSave";
            previewBtnSave.Size = new Size(68, 20);
            previewBtnSave.TabIndex = 35;
            previewBtnSave.Text = "&Save";
            // 
            // previewCboSavedRecords
            // 
            previewCboSavedRecords.Location = new Point(8, 44);
            previewCboSavedRecords.Name = "previewCboSavedRecords";
            previewCboSavedRecords.Properties.Appearance.BackColor = Color.White;
            previewCboSavedRecords.Properties.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);
            previewCboSavedRecords.Properties.Appearance.Options.UseBackColor = true;
            previewCboSavedRecords.Properties.Appearance.Options.UseFont = true;
            previewCboSavedRecords.Properties.ReadOnly = true;
            previewCboSavedRecords.Size = new Size(297, 20);
            previewCboSavedRecords.TabIndex = 33;
            // 
            // previewBtnClose
            // 
            previewBtnClose.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);
            previewBtnClose.Appearance.Options.UseFont = true;
            previewBtnClose.Location = new Point(12, 557);
            previewBtnClose.Name = "previewBtnClose";
            previewBtnClose.Size = new Size(214, 24);
            previewBtnClose.TabIndex = 39;
            previewBtnClose.Text = "Close and Return to the Main Form";
            previewBtnClose.Click += previewBtnClose_Click;
            // 
            // CalculationDetailsForm
            // 
            Appearance.BackColor = Color.Gainsboro;
            Appearance.ForeColor = Color.Black;
            Appearance.Options.UseBackColor = true;
            Appearance.Options.UseForeColor = true;
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(927, 593);
            Controls.Add(previewBtnClose);
            Controls.Add(previewGrpSavedRecords);
            Controls.Add(previewGrpLocalStrengths);
            Controls.Add(previewGrpDynamicChar);
            Controls.Add(previewGrpEnergyDissipation);
            Controls.Add(previewGrpPredictedBlastingParameters);
            Controls.Add(previewBtnRefreshCalculations);
            Controls.Add(previewBtnWeibullCrackProbability);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            IconOptions.Image = (Image)resources.GetObject("CalculationDetailsForm.IconOptions.Image");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "CalculationDetailsForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Calculation Details";
            ((System.ComponentModel.ISupportInitialize)previewGrpEnergyDissipation).EndInit();
            previewGrpEnergyDissipation.ResumeLayout(false);
            previewGrpEnergyDissipation.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)previewChkExplosive.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtChargePerDelay.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtDistance.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtScaledDistance.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtScaledTime.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtChargeEnergyPerDelay.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtGasPressure.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtDetonationPressure.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtImpedanceValueEnergy.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtDetonationVelocity.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtTotalQ.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtTotalMass.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtBulkStrength.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtWeightStrength.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtExplosiveDensity.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtLDRatio.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtLength.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtBlastholeCollar.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtBlastholeDepth.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtDiameter.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtExplosiveName.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)previewGrpPredictedBlastingParameters).EndInit();
            previewGrpPredictedBlastingParameters.ResumeLayout(false);
            previewGrpPredictedBlastingParameters.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)previewTxtPpv.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtStress.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtStressBoreholePressure.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtGasPressureSetDistance.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)previewGrpDynamicChar).EndInit();
            previewGrpDynamicChar.ResumeLayout(false);
            previewGrpDynamicChar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)previewTxtImpedance.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtDynamicSWave.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtDynamicPWave.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtFracture.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtDynamicPoisson.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtDynamicShear.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtDynamicBulk.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtDynamicYoungs.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)previewGrpLocalStrengths).EndInit();
            previewGrpLocalStrengths.ResumeLayout(false);
            previewGrpLocalStrengths.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)previewTxtInSituCompressive.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtInSituTensile.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtDynamicCompressive.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtDynamicTensile.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtStaticCompressive.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)previewTxtStaticTensile.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)previewGrpSavedRecords).EndInit();
            previewGrpSavedRecords.ResumeLayout(false);
            previewGrpSavedRecords.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)previewCboSavedRecords.Properties).EndInit();
            ResumeLayout(false);

        }

        private LabelControl lblExplosiveName;
        private LabelControl lblHoleDiameter;
        private LabelControl lblBlastholeCollar;
        private LabelControl lblBlastholeDepth;
        private LabelControl lblColumnLength;
        private LabelControl lblLDRatio;
        private LabelControl lblChargeDensity;
        private LabelControl lblEnergyWs;
        private LabelControl lblEnergyBs;
        private LabelControl lblTotalMass;
        private LabelControl lblTotalQ;
        private LabelControl lblVelocity;
        private LabelControl lblImpedanceEnergy;
        private LabelControl lblDetPressure;
        private LabelControl lblThermochemPressure;
        private LabelControl lblSetDistance;
        private LabelControl lblChargePerDelay;
        private LabelControl lblScaledDistance;
        private LabelControl lblScaledTime;
        private LabelControl lblChargeEnergyPerDelay;
        private LabelControl lblDynamicYoungs;
        private LabelControl lblDynamicBulk;
        private LabelControl lblDynamicShear;
        private LabelControl lblDynamicPoisson;
        private LabelControl lblFracture;
        private LabelControl lblDynamicPWave;
        private LabelControl lblDynamicSWave;
        private LabelControl lblDynamicImpedance;
        private LabelControl lblPpv;
        private LabelControl lblStress;
        private LabelControl lblStressBoreholePressure;
        private LabelControl lblGasPressureSetDistance;
        private LabelControl lblStaticTensile;
        private LabelControl lblStaticCompressive;
        private LabelControl lblDynamicTensile;
        private LabelControl lblDynamicCompressive;
        private LabelControl lblInSituTensile;
        private LabelControl lblInSituCompressive;
        private LabelControl lblSavedRecordName;
        private DevExpress.XtraBars.Alerter.AlertControl alertControl1;
    }
}
