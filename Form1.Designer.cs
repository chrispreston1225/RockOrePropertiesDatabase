using System.Windows.Forms;
using System.Drawing;
using DevExpress.XtraEditors;

namespace RockOrePropertiesDatabase
{
    public partial class Form1 : DevExpress.XtraEditors.XtraForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            // Dispose cached fonts
            if (disposing)
            {
                normalFont?.Dispose();
                boldFont9?.Dispose();
                boldFont10?.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            grpInput = new GroupControl();
            txtDensity = new TextEdit();
            txtPoissonsRatio = new TextEdit();
            txtYoungsModulus = new TextEdit();
            lblDensity = new LabelControl();
            lblPoissonsRatio = new LabelControl();
            lblYoungsModulus = new LabelControl();
            btnCalculate = new SimpleButton();
            btnClear = new SimpleButton();
            txtDistance = new TextEdit();
            lblDistance = new LabelControl();
            btnViewCalculatedParameters = new SimpleButton();
            lblTitle = new Label();
            pictureBox1 = new PictureBox();
            grpVelocityInput = new GroupControl();
            txtVelocityDensity = new TextEdit();
            txtSWaveVelocity = new TextEdit();
            txtPWaveVelocity = new TextEdit();
            btnClearVelocity = new SimpleButton();
            btnCalculateFromVelocity = new SimpleButton();
            lblVelocityDensity = new LabelControl();
            lblSWaveVelocity = new LabelControl();
            lblPWaveVelocity = new LabelControl();
            grpRockInfo = new GroupControl();
            btnAIRockOreType = new SimpleButton();
            txtRockName = new ComboBoxEdit();
            txtAlias = new TextEdit();
            txtRockType = new TextEdit();
            txtInfoSource = new ButtonEdit();
            lblRockName = new LabelControl();
            lblAlias = new LabelControl();
            lblRockType = new LabelControl();
            lblInfoSource = new LabelControl();
            grpGeology = new GroupControl();
            txtGeologyDensity = new TextEdit();
            txtRMR = new TextEdit();
            txtRQD = new TextEdit();
            txtSpecificVolume = new TextEdit();
            txtJRC = new TextEdit();
            btnRMR = new SimpleButton();
            btnRQD = new SimpleButton();
            btnJRC = new SimpleButton();
            lblGeologyDensity = new LabelControl();
            lblRMR = new LabelControl();
            lblRQD = new LabelControl();
            lblSpecificDensity = new LabelControl();
            lblJRC = new LabelControl();
            txtKIntercept = new TextEdit();
            lblKIntercept = new LabelControl();
            txtmSlope = new TextEdit();
            lblmSlope = new LabelControl();
            lblWeightStrength = new LabelControl();
            txtWeightStrength = new TextEdit();
            lblBulkStrength = new LabelControl();
            txtBulkStrength = new TextEdit();
            grpLocalStrengths = new GroupControl();
            txtStaticTensile = new TextEdit();
            txtStaticCompressive = new TextEdit();
            txtDynamicTensile = new TextEdit();
            txtDynamicCompressive = new TextEdit();
            txtInSituTensile = new TextEdit();
            txtInSituCompressive = new TextEdit();
            lblStaticTensile = new LabelControl();
            lblStaticCompressive = new LabelControl();
            lblDynamicTensile = new LabelControl();
            lblDynamicCompressive = new LabelControl();
            lblInSituTensile = new LabelControl();
            lblInSituCompressive = new LabelControl();
            grpDynamicChar = new GroupControl();
            txtDynamicYoungsModulus = new TextEdit();
            txtDynamicBulkModulus = new TextEdit();
            txtDynamicShearModulus = new TextEdit();
            txtDynamicPoissonsRatio = new TextEdit();
            txtFractureIndex = new TextEdit();
            txtDynamicPWaveVelocity = new TextEdit();
            txtDynamicSWaveVelocity = new TextEdit();
            txtImpedanceValue = new TextEdit();
            txtPredictedPPV = new TextEdit();
            txtStressMPa = new TextEdit();
            lblDynamicYoungsModulus = new LabelControl();
            lblDynamicBulkModulus = new LabelControl();
            lblDynamicShearModulus = new LabelControl();
            lblDynamicPoissonsRatio = new LabelControl();
            lblFractureIndex = new LabelControl();
            lblDynamicPWaveVelocity = new LabelControl();
            lblDynamicSWaveVelocity = new LabelControl();
            lblImpedanceValue = new LabelControl();
            lblPredictedPPV = new LabelControl();
            lblStressMPa = new LabelControl();
            cboSavedRecords = new ComboBoxEdit();
            btnNewRecord = new SimpleButton();
            btnAddRecord = new SimpleButton();
            btnUpdateRecord = new SimpleButton();
            btnDeleteRecord = new SimpleButton();
            grpSavedRecords = new GroupControl();
            btnSave = new SimpleButton();
            btnExporttoExcel = new SimpleButton();
            label1 = new LabelControl();
            txtExplosiveName = new ComboBoxEdit();
            txtDiameter = new TextEdit();
            txtLength = new TextEdit();
            txtLDRatio = new TextEdit();
            txtExplosiveDensity = new TextEdit();
            txtTotalQ = new TextEdit();
            txtTotalMass = new TextEdit();
            txtChargePerDelay = new TextEdit();
            txtDetonationVelocity = new TextEdit();
            txtDetonationPressure = new TextEdit();
            txtGasPressure = new TextEdit();
            txtImpedanceValueEnergy = new TextEdit();
            lblExplosiveName = new LabelControl();
            lblDiameter = new LabelControl();
            lblLength = new LabelControl();
            lblLDRatio = new LabelControl();
            lblExplosiveDensity = new LabelControl();
            lblTotalQ = new LabelControl();
            lblTotalMass = new LabelControl();
            lblChargePerDelay = new LabelControl();
            lblDetonationVelocity = new LabelControl();
            lblDetonationPressure = new LabelControl();
            lblGasPressure = new LabelControl();
            lblImpedanceValueEnergy = new LabelControl();
            grpEnergyDissipation = new GroupControl();
            btnAIExplosiveType = new SimpleButton();
            chkExplosive = new CheckEdit();
            btnHelp = new Button();
            progressBarSave = new RedProgressBar();
            labelControl1 = new LabelControl();
            ((System.ComponentModel.ISupportInitialize)grpInput).BeginInit();
            grpInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txtDensity.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtPoissonsRatio.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtYoungsModulus.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtDistance.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grpVelocityInput).BeginInit();
            grpVelocityInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txtVelocityDensity.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtSWaveVelocity.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtPWaveVelocity.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grpRockInfo).BeginInit();
            grpRockInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txtRockName.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtAlias.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtRockType.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtInfoSource.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grpGeology).BeginInit();
            grpGeology.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txtGeologyDensity.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtRMR.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtRQD.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtSpecificVolume.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtJRC.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtKIntercept.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtmSlope.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtWeightStrength.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtBulkStrength.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grpLocalStrengths).BeginInit();
            grpLocalStrengths.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txtStaticTensile.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtStaticCompressive.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtDynamicTensile.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtDynamicCompressive.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtInSituTensile.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtInSituCompressive.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grpDynamicChar).BeginInit();
            grpDynamicChar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txtDynamicYoungsModulus.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtDynamicBulkModulus.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtDynamicShearModulus.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtDynamicPoissonsRatio.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtFractureIndex.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtDynamicPWaveVelocity.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtDynamicSWaveVelocity.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtImpedanceValue.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtPredictedPPV.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtStressMPa.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cboSavedRecords.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grpSavedRecords).BeginInit();
            grpSavedRecords.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txtExplosiveName.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtDiameter.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtLength.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtLDRatio.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtExplosiveDensity.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtTotalQ.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtTotalMass.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtChargePerDelay.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtDetonationVelocity.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtDetonationPressure.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtGasPressure.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtImpedanceValueEnergy.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grpEnergyDissipation).BeginInit();
            grpEnergyDissipation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chkExplosive.Properties).BeginInit();
            SuspendLayout();
            // 
            // grpInput
            // 
            grpInput.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpInput.Appearance.Options.UseFont = true;
            grpInput.AppearanceCaption.BorderColor = Color.Gainsboro;
            grpInput.AppearanceCaption.Options.UseBorderColor = true;
            grpInput.Controls.Add(txtDensity);
            grpInput.Controls.Add(txtPoissonsRatio);
            grpInput.Controls.Add(txtYoungsModulus);
            grpInput.Controls.Add(lblDensity);
            grpInput.Controls.Add(lblPoissonsRatio);
            grpInput.Controls.Add(lblYoungsModulus);
            grpInput.Controls.Add(btnCalculate);
            grpInput.Controls.Add(btnClear);
            grpInput.Location = new Point(12, 326);
            grpInput.Name = "grpInput";
            grpInput.RightToLeft = RightToLeft.No;
            grpInput.Size = new Size(418, 141);
            grpInput.TabIndex = 26;
            grpInput.Text = "Calculate Wave Velocities from Modulus";
            // 
            // txtDensity
            // 
            txtDensity.Location = new Point(150, 78);
            txtDensity.Name = "txtDensity";
            txtDensity.Properties.Appearance.BackColor = Color.White;
            txtDensity.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtDensity.Properties.Appearance.ForeColor = Color.Black;
            txtDensity.Properties.Appearance.Options.UseBackColor = true;
            txtDensity.Properties.Appearance.Options.UseFont = true;
            txtDensity.Properties.Appearance.Options.UseForeColor = true;
            txtDensity.RightToLeft = RightToLeft.No;
            txtDensity.Size = new Size(55, 20);
            txtDensity.TabIndex = 32;
            txtDensity.EditValueChanged += txtDensity_TextChanged;
            // 
            // txtPoissonsRatio
            // 
            txtPoissonsRatio.Location = new Point(150, 52);
            txtPoissonsRatio.Name = "txtPoissonsRatio";
            txtPoissonsRatio.Properties.Appearance.BackColor = Color.White;
            txtPoissonsRatio.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtPoissonsRatio.Properties.Appearance.ForeColor = Color.Black;
            txtPoissonsRatio.Properties.Appearance.Options.UseBackColor = true;
            txtPoissonsRatio.Properties.Appearance.Options.UseFont = true;
            txtPoissonsRatio.Properties.Appearance.Options.UseForeColor = true;
            txtPoissonsRatio.RightToLeft = RightToLeft.No;
            txtPoissonsRatio.Size = new Size(55, 20);
            txtPoissonsRatio.TabIndex = 30;
            txtPoissonsRatio.EditValueChanged += txtPoissonsRatio_TextChanged;
            // 
            // txtYoungsModulus
            // 
            txtYoungsModulus.Location = new Point(150, 26);
            txtYoungsModulus.Name = "txtYoungsModulus";
            txtYoungsModulus.Properties.Appearance.BackColor = Color.White;
            txtYoungsModulus.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtYoungsModulus.Properties.Appearance.ForeColor = Color.Black;
            txtYoungsModulus.Properties.Appearance.Options.UseBackColor = true;
            txtYoungsModulus.Properties.Appearance.Options.UseFont = true;
            txtYoungsModulus.Properties.Appearance.Options.UseForeColor = true;
            txtYoungsModulus.RightToLeft = RightToLeft.No;
            txtYoungsModulus.Size = new Size(55, 20);
            txtYoungsModulus.TabIndex = 28;
            txtYoungsModulus.EditValueChanged += txtYoungsModulus_TextChanged;
            // 
            // lblDensity
            // 
            lblDensity.Appearance.ForeColor = SystemColors.ControlText;
            lblDensity.Appearance.Options.UseForeColor = true;
            lblDensity.Location = new Point(43, 81);
            lblDensity.Name = "lblDensity";
            lblDensity.Size = new Size(101, 13);
            lblDensity.TabIndex = 31;
            lblDensity.Text = "Bulk Density (kg/m³):";
            // 
            // lblPoissonsRatio
            // 
            lblPoissonsRatio.Appearance.ForeColor = SystemColors.ControlText;
            lblPoissonsRatio.Appearance.Options.UseForeColor = true;
            lblPoissonsRatio.Location = new Point(70, 55);
            lblPoissonsRatio.Name = "lblPoissonsRatio";
            lblPoissonsRatio.Size = new Size(75, 13);
            lblPoissonsRatio.TabIndex = 29;
            lblPoissonsRatio.Text = "Poisson's Ratio:";
            // 
            // lblYoungsModulus
            // 
            lblYoungsModulus.Appearance.ForeColor = SystemColors.ControlText;
            lblYoungsModulus.Appearance.Options.UseForeColor = true;
            lblYoungsModulus.Location = new Point(31, 29);
            lblYoungsModulus.Name = "lblYoungsModulus";
            lblYoungsModulus.Size = new Size(113, 13);
            lblYoungsModulus.TabIndex = 27;
            lblYoungsModulus.Text = "Young's Modulus (GPa):";
            // 
            // btnCalculate
            // 
            btnCalculate.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCalculate.Appearance.ForeColor = Color.Black;
            btnCalculate.Appearance.Options.UseFont = true;
            btnCalculate.Appearance.Options.UseForeColor = true;
            btnCalculate.Location = new Point(29, 104);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(153, 26);
            btnCalculate.TabIndex = 33;
            btnCalculate.Text = "&Calculate";
            btnCalculate.Click += btnCalculate_Click;
            // 
            // btnClear
            // 
            btnClear.Appearance.Font = new Font("Tahoma", 8F, FontStyle.Bold);
            btnClear.Appearance.ForeColor = Color.Black;
            btnClear.Appearance.Options.UseFont = true;
            btnClear.Appearance.Options.UseForeColor = true;
            btnClear.Location = new Point(188, 104);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(148, 26);
            btnClear.TabIndex = 34;
            btnClear.Text = "Clear All";
            btnClear.Click += btnClear_Click;
            // 
            // txtDistance
            // 
            txtDistance.EditValue = "1.0";
            txtDistance.Location = new Point(114, 208);
            txtDistance.Name = "txtDistance";
            txtDistance.Properties.Appearance.BackColor = Color.White;
            txtDistance.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtDistance.Properties.Appearance.ForeColor = Color.Black;
            txtDistance.Properties.Appearance.Options.UseBackColor = true;
            txtDistance.Properties.Appearance.Options.UseFont = true;
            txtDistance.Properties.Appearance.Options.UseForeColor = true;
            txtDistance.RightToLeft = RightToLeft.No;
            txtDistance.Size = new Size(55, 20);
            txtDistance.TabIndex = 74;
            txtDistance.EditValueChanged += txtDistance_TextChanged;
            // 
            // lblDistance
            // 
            lblDistance.Appearance.ForeColor = SystemColors.ControlText;
            lblDistance.Appearance.Options.UseForeColor = true;
            lblDistance.Appearance.Options.UseTextOptions = true;
            lblDistance.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            lblDistance.AppearanceDisabled.Options.UseTextOptions = true;
            lblDistance.AppearanceDisabled.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            lblDistance.Location = new Point(22, 211);
            lblDistance.Name = "lblDistance";
            lblDistance.Size = new Size(86, 13);
            lblDistance.TabIndex = 73;
            lblDistance.Text = "Set Distance  (m):";
            // 
            // btnViewCalculatedParameters
            // 
            btnViewCalculatedParameters.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnViewCalculatedParameters.Appearance.ForeColor = Color.Black;
            btnViewCalculatedParameters.Appearance.Options.UseFont = true;
            btnViewCalculatedParameters.Appearance.Options.UseForeColor = true;
            btnViewCalculatedParameters.Location = new Point(12, 729);
            btnViewCalculatedParameters.Name = "btnViewCalculatedParameters";
            btnViewCalculatedParameters.Size = new Size(420, 32);
            btnViewCalculatedParameters.TabIndex = 118;
            btnViewCalculatedParameters.Text = "View &Calculated Parameters";
            btnViewCalculatedParameters.Click += btnViewCalculatedParameters_Click;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Tahoma", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.DarkBlue;
            lblTitle.Location = new Point(222, 35);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(424, 23);
            lblTitle.TabIndex = 400;
            lblTitle.Text = "Rock and Ore Properties Database Analyzer";
            lblTitle.Click += lblTitle_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.ErrorImage = (Image)resources.GetObject("pictureBox1.ErrorImage");
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.InitialImage = (Image)resources.GetObject("pictureBox1.InitialImage");
            pictureBox1.Location = new Point(12, 13);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(103, 54);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // grpVelocityInput
            // 
            grpVelocityInput.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpVelocityInput.Appearance.Options.UseFont = true;
            grpVelocityInput.AppearanceCaption.BorderColor = Color.Gainsboro;
            grpVelocityInput.AppearanceCaption.Options.UseBorderColor = true;
            grpVelocityInput.Controls.Add(txtVelocityDensity);
            grpVelocityInput.Controls.Add(txtSWaveVelocity);
            grpVelocityInput.Controls.Add(txtPWaveVelocity);
            grpVelocityInput.Controls.Add(btnClearVelocity);
            grpVelocityInput.Controls.Add(btnCalculateFromVelocity);
            grpVelocityInput.Controls.Add(lblVelocityDensity);
            grpVelocityInput.Controls.Add(lblSWaveVelocity);
            grpVelocityInput.Controls.Add(lblPWaveVelocity);
            grpVelocityInput.Location = new Point(11, 473);
            grpVelocityInput.Name = "grpVelocityInput";
            grpVelocityInput.Size = new Size(418, 141);
            grpVelocityInput.TabIndex = 35;
            grpVelocityInput.Text = "Calculate Modulus from Wave Velocities";
            // 
            // txtVelocityDensity
            // 
            txtVelocityDensity.Location = new Point(150, 78);
            txtVelocityDensity.Name = "txtVelocityDensity";
            txtVelocityDensity.Properties.Appearance.BackColor = Color.White;
            txtVelocityDensity.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtVelocityDensity.Properties.Appearance.ForeColor = Color.Black;
            txtVelocityDensity.Properties.Appearance.Options.UseBackColor = true;
            txtVelocityDensity.Properties.Appearance.Options.UseFont = true;
            txtVelocityDensity.Properties.Appearance.Options.UseForeColor = true;
            txtVelocityDensity.Size = new Size(55, 20);
            txtVelocityDensity.TabIndex = 41;
            txtVelocityDensity.EditValueChanged += txtVelocityDensity_TextChanged;
            txtVelocityDensity.Validating += txtVelocityDensity_Validating;
            // 
            // txtSWaveVelocity
            // 
            txtSWaveVelocity.Location = new Point(150, 52);
            txtSWaveVelocity.Name = "txtSWaveVelocity";
            txtSWaveVelocity.Properties.Appearance.BackColor = Color.White;
            txtSWaveVelocity.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtSWaveVelocity.Properties.Appearance.ForeColor = Color.Black;
            txtSWaveVelocity.Properties.Appearance.Options.UseBackColor = true;
            txtSWaveVelocity.Properties.Appearance.Options.UseFont = true;
            txtSWaveVelocity.Properties.Appearance.Options.UseForeColor = true;
            txtSWaveVelocity.Size = new Size(55, 20);
            txtSWaveVelocity.TabIndex = 39;
            txtSWaveVelocity.EditValueChanged += txtSWaveVelocity_TextChanged;
            // 
            // txtPWaveVelocity
            // 
            txtPWaveVelocity.Location = new Point(150, 26);
            txtPWaveVelocity.Name = "txtPWaveVelocity";
            txtPWaveVelocity.Properties.Appearance.BackColor = Color.White;
            txtPWaveVelocity.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtPWaveVelocity.Properties.Appearance.ForeColor = Color.Black;
            txtPWaveVelocity.Properties.Appearance.Options.UseBackColor = true;
            txtPWaveVelocity.Properties.Appearance.Options.UseFont = true;
            txtPWaveVelocity.Properties.Appearance.Options.UseForeColor = true;
            txtPWaveVelocity.Size = new Size(55, 20);
            txtPWaveVelocity.TabIndex = 37;
            txtPWaveVelocity.EditValueChanged += txtPWaveVelocity_TextChanged;
            // 
            // btnClearVelocity
            // 
            btnClearVelocity.Appearance.Font = new Font("Tahoma", 8F, FontStyle.Bold);
            btnClearVelocity.Appearance.ForeColor = Color.Black;
            btnClearVelocity.Appearance.Options.UseFont = true;
            btnClearVelocity.Appearance.Options.UseForeColor = true;
            btnClearVelocity.Location = new Point(181, 104);
            btnClearVelocity.Name = "btnClearVelocity";
            btnClearVelocity.Size = new Size(148, 26);
            btnClearVelocity.TabIndex = 43;
            btnClearVelocity.Text = "Clear All";
            btnClearVelocity.Click += btnClearVelocity_Click;
            // 
            // btnCalculateFromVelocity
            // 
            btnCalculateFromVelocity.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCalculateFromVelocity.Appearance.ForeColor = Color.Black;
            btnCalculateFromVelocity.Appearance.Options.UseFont = true;
            btnCalculateFromVelocity.Appearance.Options.UseForeColor = true;
            btnCalculateFromVelocity.Location = new Point(22, 104);
            btnCalculateFromVelocity.Name = "btnCalculateFromVelocity";
            btnCalculateFromVelocity.Size = new Size(148, 26);
            btnCalculateFromVelocity.TabIndex = 42;
            btnCalculateFromVelocity.Text = "&Calculate";
            btnCalculateFromVelocity.Click += btnCalculateFromVelocity_Click;
            // 
            // lblVelocityDensity
            // 
            lblVelocityDensity.Appearance.ForeColor = SystemColors.ControlText;
            lblVelocityDensity.Appearance.Options.UseForeColor = true;
            lblVelocityDensity.Location = new Point(43, 81);
            lblVelocityDensity.Name = "lblVelocityDensity";
            lblVelocityDensity.Size = new Size(101, 13);
            lblVelocityDensity.TabIndex = 40;
            lblVelocityDensity.Text = "Bulk Density (kg/m³):";
            // 
            // lblSWaveVelocity
            // 
            lblSWaveVelocity.Appearance.ForeColor = SystemColors.ControlText;
            lblSWaveVelocity.Appearance.Options.UseForeColor = true;
            lblSWaveVelocity.Location = new Point(34, 55);
            lblSWaveVelocity.Name = "lblSWaveVelocity";
            lblSWaveVelocity.Size = new Size(110, 13);
            lblSWaveVelocity.TabIndex = 38;
            lblSWaveVelocity.Text = "S-Wave Velocity (m/s):";
            // 
            // lblPWaveVelocity
            // 
            lblPWaveVelocity.Appearance.ForeColor = SystemColors.ControlText;
            lblPWaveVelocity.Appearance.Options.UseForeColor = true;
            lblPWaveVelocity.Location = new Point(34, 29);
            lblPWaveVelocity.Name = "lblPWaveVelocity";
            lblPWaveVelocity.Size = new Size(110, 13);
            lblPWaveVelocity.TabIndex = 36;
            lblPWaveVelocity.Text = "P-Wave Velocity (m/s):";
            // 
            // grpRockInfo
            // 
            grpRockInfo.Appearance.BackColor = Color.Gainsboro;
            grpRockInfo.Appearance.BorderColor = Color.PeachPuff;
            grpRockInfo.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpRockInfo.Appearance.Options.UseBackColor = true;
            grpRockInfo.Appearance.Options.UseBorderColor = true;
            grpRockInfo.Appearance.Options.UseFont = true;
            grpRockInfo.Appearance.Options.UseForeColor = true;
            grpRockInfo.AppearanceCaption.BorderColor = Color.Gainsboro;
            grpRockInfo.AppearanceCaption.Options.UseBorderColor = true;
            grpRockInfo.Controls.Add(btnAIRockOreType);
            grpRockInfo.Controls.Add(txtRockName);
            grpRockInfo.Controls.Add(txtAlias);
            grpRockInfo.Controls.Add(txtRockType);
            grpRockInfo.Controls.Add(txtInfoSource);
            grpRockInfo.Controls.Add(lblRockName);
            grpRockInfo.Controls.Add(lblAlias);
            grpRockInfo.Controls.Add(lblRockType);
            grpRockInfo.Controls.Add(lblInfoSource);
            grpRockInfo.Location = new Point(12, 73);
            grpRockInfo.Name = "grpRockInfo";
            grpRockInfo.Size = new Size(418, 133);
            grpRockInfo.TabIndex = 1;
            grpRockInfo.Text = "Rock/Ore Information";
            // 
            // btnAIRockOreType
            // 
            btnAIRockOreType.Appearance.Font = new Font("Tahoma", 6.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAIRockOreType.Appearance.ForeColor = Color.DarkBlue;
            btnAIRockOreType.Appearance.Options.UseFont = true;
            btnAIRockOreType.Appearance.Options.UseForeColor = true;
            btnAIRockOreType.Location = new Point(362, 26);
            btnAIRockOreType.Name = "btnAIRockOreType";
            btnAIRockOreType.Size = new Size(18, 20);
            btnAIRockOreType.TabIndex = 4;
            btnAIRockOreType.Text = "A";
            btnAIRockOreType.Click += btnAIRockOreType_Click;
            // 
            // txtRockName
            // 
            txtRockName.Location = new Point(114, 26);
            txtRockName.Name = "txtRockName";
            txtRockName.Properties.Appearance.BackColor = Color.White;
            txtRockName.Properties.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtRockName.Properties.Appearance.Options.UseBackColor = true;
            txtRockName.Properties.Appearance.Options.UseFont = true;
            txtRockName.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            txtRockName.Properties.CharacterCasing = CharacterCasing.Upper;
            txtRockName.Size = new Size(242, 20);
            txtRockName.TabIndex = 3;
            txtRockName.EditValueChanged += txtRockName_TextChanged;
            // 
            // txtAlias
            // 
            txtAlias.Location = new Point(114, 52);
            txtAlias.Name = "txtAlias";
            txtAlias.Properties.Appearance.BackColor = Color.White;
            txtAlias.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtAlias.Properties.Appearance.Options.UseBackColor = true;
            txtAlias.Properties.Appearance.Options.UseFont = true;
            txtAlias.Properties.CharacterCasing = CharacterCasing.Upper;
            txtAlias.Size = new Size(266, 20);
            txtAlias.TabIndex = 6;
            // 
            // txtRockType
            // 
            txtRockType.Location = new Point(114, 78);
            txtRockType.Name = "txtRockType";
            txtRockType.Properties.Appearance.BackColor = Color.White;
            txtRockType.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtRockType.Properties.Appearance.Options.UseBackColor = true;
            txtRockType.Properties.Appearance.Options.UseFont = true;
            txtRockType.Properties.CharacterCasing = CharacterCasing.Upper;
            txtRockType.Size = new Size(266, 20);
            txtRockType.TabIndex = 8;
            // 
            // txtInfoSource
            // 
            txtInfoSource.Location = new Point(114, 104);
            txtInfoSource.Name = "txtInfoSource";
            txtInfoSource.Properties.Appearance.BackColor = Color.White;
            txtInfoSource.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtInfoSource.Properties.Appearance.Options.UseBackColor = true;
            txtInfoSource.Properties.Appearance.Options.UseFont = true;
            txtInfoSource.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton() });
            txtInfoSource.Properties.CharacterCasing = CharacterCasing.Upper;
            txtInfoSource.Size = new Size(266, 20);
            txtInfoSource.TabIndex = 10;
            txtInfoSource.ButtonClick += txtInfoSource_ButtonClick;
            // 
            // lblRockName
            // 
            lblRockName.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);
            lblRockName.Appearance.Options.UseFont = true;
            lblRockName.Location = new Point(16, 28);
            lblRockName.Name = "lblRockName";
            lblRockName.Size = new Size(92, 13);
            lblRockName.TabIndex = 2;
            lblRockName.Text = "Rock/Ore Name:";
            // 
            // lblAlias
            // 
            lblAlias.Location = new Point(51, 55);
            lblAlias.Name = "lblAlias";
            lblAlias.Size = new Size(57, 13);
            lblAlias.TabIndex = 5;
            lblAlias.Text = "Other Alias:";
            // 
            // lblRockType
            // 
            lblRockType.Location = new Point(32, 81);
            lblRockType.Name = "lblRockType";
            lblRockType.Size = new Size(76, 13);
            lblRockType.TabIndex = 7;
            lblRockType.Text = "Rock/Ore Type:";
            // 
            // lblInfoSource
            // 
            lblInfoSource.Location = new Point(85, 107);
            lblInfoSource.Name = "lblInfoSource";
            lblInfoSource.Size = new Size(23, 13);
            lblInfoSource.TabIndex = 9;
            lblInfoSource.Text = "URL:";
            // 
            // grpGeology
            // 
            grpGeology.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpGeology.Appearance.Options.UseFont = true;
            grpGeology.AppearanceCaption.BorderColor = Color.Gainsboro;
            grpGeology.AppearanceCaption.Options.UseBorderColor = true;
            grpGeology.Controls.Add(txtGeologyDensity);
            grpGeology.Controls.Add(txtRMR);
            grpGeology.Controls.Add(txtRQD);
            grpGeology.Controls.Add(txtSpecificVolume);
            grpGeology.Controls.Add(txtJRC);
            grpGeology.Controls.Add(btnRMR);
            grpGeology.Controls.Add(btnRQD);
            grpGeology.Controls.Add(btnJRC);
            grpGeology.Controls.Add(lblGeologyDensity);
            grpGeology.Controls.Add(lblRMR);
            grpGeology.Controls.Add(lblRQD);
            grpGeology.Controls.Add(lblSpecificDensity);
            grpGeology.Controls.Add(lblJRC);
            grpGeology.Controls.Add(txtKIntercept);
            grpGeology.Controls.Add(lblKIntercept);
            grpGeology.Controls.Add(txtmSlope);
            grpGeology.Controls.Add(lblmSlope);
            grpGeology.Location = new Point(12, 212);
            grpGeology.Name = "grpGeology";
            grpGeology.Size = new Size(418, 108);
            grpGeology.TabIndex = 10;
            grpGeology.Text = "Geology and Structure";
            // 
            // txtGeologyDensity
            // 
            txtGeologyDensity.Location = new Point(150, 26);
            txtGeologyDensity.Name = "txtGeologyDensity";
            txtGeologyDensity.Properties.Appearance.BackColor = Color.White;
            txtGeologyDensity.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtGeologyDensity.Properties.Appearance.Options.UseBackColor = true;
            txtGeologyDensity.Properties.Appearance.Options.UseFont = true;
            txtGeologyDensity.RightToLeft = RightToLeft.No;
            txtGeologyDensity.Size = new Size(55, 20);
            txtGeologyDensity.TabIndex = 12;
            txtGeologyDensity.EditValueChanged += txtGeologyDensity_TextChanged;
            txtGeologyDensity.Validating += txtGeologyDensity_Validating;
            // 
            // txtRMR
            // 
            txtRMR.Location = new Point(68, 79);
            txtRMR.Name = "txtRMR";
            txtRMR.Properties.Appearance.BackColor = Color.White;
            txtRMR.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtRMR.Properties.Appearance.Options.UseBackColor = true;
            txtRMR.Properties.Appearance.Options.UseFont = true;
            txtRMR.Size = new Size(55, 20);
            txtRMR.TabIndex = 20;
            txtRMR.EditValueChanged += txtRMR_TextChanged;
            // 
            // txtRQD
            // 
            txtRQD.Location = new Point(188, 78);
            txtRQD.Name = "txtRQD";
            txtRQD.Properties.Appearance.BackColor = Color.White;
            txtRQD.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtRQD.Properties.Appearance.Options.UseBackColor = true;
            txtRQD.Properties.Appearance.Options.UseFont = true;
            txtRQD.Size = new Size(55, 20);
            txtRQD.TabIndex = 23;
            txtRQD.EditValueChanged += txtRQD_TextChanged;
            // 
            // txtSpecificVolume
            // 
            txtSpecificVolume.Location = new Point(150, 52);
            txtSpecificVolume.Name = "txtSpecificVolume";
            txtSpecificVolume.Properties.Appearance.BackColor = Color.White;
            txtSpecificVolume.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtSpecificVolume.Properties.Appearance.Options.UseBackColor = true;
            txtSpecificVolume.Properties.Appearance.Options.UseFont = true;
            txtSpecificVolume.Properties.ReadOnly = true;
            txtSpecificVolume.Size = new Size(55, 20);
            txtSpecificVolume.TabIndex = 16;
            // 
            // txtJRC
            // 
            txtJRC.Location = new Point(305, 78);
            txtJRC.Name = "txtJRC";
            txtJRC.Properties.Appearance.BackColor = Color.White;
            txtJRC.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtJRC.Properties.Appearance.Options.UseBackColor = true;
            txtJRC.Properties.Appearance.Options.UseFont = true;
            txtJRC.Size = new Size(55, 20);
            txtJRC.TabIndex = 26;
            txtJRC.EditValueChanged += txtJRC_TextChanged;
            // 
            // btnRMR
            // 
            btnRMR.Appearance.Font = new Font("Tahoma", 6.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRMR.Appearance.ForeColor = Color.DarkBlue;
            btnRMR.Appearance.Options.UseFont = true;
            btnRMR.Appearance.Options.UseForeColor = true;
            btnRMR.Location = new Point(125, 79);
            btnRMR.Name = "btnRMR";
            btnRMR.Size = new Size(18, 20);
            btnRMR.TabIndex = 21;
            btnRMR.Text = "A";
            btnRMR.Click += btnRMR_Click;
            // 
            // btnRQD
            // 
            btnRQD.Appearance.Font = new Font("Tahoma", 6.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRQD.Appearance.ForeColor = Color.DarkBlue;
            btnRQD.Appearance.Options.UseFont = true;
            btnRQD.Appearance.Options.UseForeColor = true;
            btnRQD.Location = new Point(245, 78);
            btnRQD.Name = "btnRQD";
            btnRQD.Size = new Size(18, 20);
            btnRQD.TabIndex = 24;
            btnRQD.Text = "A";
            btnRQD.Click += btnRQD_Click;
            // 
            // btnJRC
            // 
            btnJRC.Appearance.Font = new Font("Tahoma", 6.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnJRC.Appearance.ForeColor = Color.DarkBlue;
            btnJRC.Appearance.Options.UseFont = true;
            btnJRC.Appearance.Options.UseForeColor = true;
            btnJRC.Location = new Point(362, 78);
            btnJRC.Name = "btnJRC";
            btnJRC.Size = new Size(18, 20);
            btnJRC.TabIndex = 26;
            btnJRC.Text = "A";
            btnJRC.Click += btnJRC_Click;
            // 
            // lblGeologyDensity
            // 
            lblGeologyDensity.Location = new Point(43, 29);
            lblGeologyDensity.Name = "lblGeologyDensity";
            lblGeologyDensity.Size = new Size(101, 13);
            lblGeologyDensity.TabIndex = 11;
            lblGeologyDensity.Text = "Bulk Density (kg/m³):";
            // 
            // lblRMR
            // 
            lblRMR.Location = new Point(36, 82);
            lblRMR.Name = "lblRMR";
            lblRMR.Size = new Size(26, 13);
            lblRMR.TabIndex = 19;
            lblRMR.Text = "RMR:";
            // 
            // lblRQD
            // 
            lblRQD.Location = new Point(157, 82);
            lblRQD.Name = "lblRQD";
            lblRQD.Size = new Size(26, 13);
            lblRQD.TabIndex = 22;
            lblRQD.Text = "RQD:";
            // 
            // lblSpecificDensity
            // 
            lblSpecificDensity.Location = new Point(26, 55);
            lblSpecificDensity.Name = "lblSpecificDensity";
            lblSpecificDensity.Size = new Size(119, 13);
            lblSpecificDensity.TabIndex = 15;
            lblSpecificDensity.Text = "Specific Volume (mL/gm):";
            // 
            // lblJRC
            // 
            lblJRC.Location = new Point(276, 82);
            lblJRC.Name = "lblJRC";
            lblJRC.Size = new Size(23, 13);
            lblJRC.TabIndex = 25;
            lblJRC.Text = "JRC:";
            // 
            // txtKIntercept
            // 
            txtKIntercept.Location = new Point(325, 26);
            txtKIntercept.Name = "txtKIntercept";
            txtKIntercept.Properties.Appearance.BackColor = Color.White;
            txtKIntercept.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtKIntercept.Properties.Appearance.Options.UseBackColor = true;
            txtKIntercept.Properties.Appearance.Options.UseFont = true;
            txtKIntercept.Size = new Size(55, 20);
            txtKIntercept.TabIndex = 14;
            txtKIntercept.ToolTip = "k (Intercept)";
            txtKIntercept.EditValueChanged += txtKIntercept_TextChanged;
            // 
            // lblKIntercept
            // 
            lblKIntercept.Location = new Point(215, 29);
            lblKIntercept.Name = "lblKIntercept";
            lblKIntercept.Size = new Size(103, 13);
            lblKIntercept.TabIndex = 13;
            lblKIntercept.Text = "Seismic Intercept (K):";
            // 
            // txtmSlope
            // 
            txtmSlope.Location = new Point(325, 52);
            txtmSlope.Name = "txtmSlope";
            txtmSlope.Properties.Appearance.BackColor = Color.White;
            txtmSlope.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtmSlope.Properties.Appearance.Options.UseBackColor = true;
            txtmSlope.Properties.Appearance.Options.UseFont = true;
            txtmSlope.Size = new Size(55, 20);
            txtmSlope.TabIndex = 18;
            txtmSlope.ToolTip = "m (Slope)";
            txtmSlope.EditValueChanged += txtmSlope_TextChanged;
            // 
            // lblmSlope
            // 
            lblmSlope.Location = new Point(237, 55);
            lblmSlope.Name = "lblmSlope";
            lblmSlope.Size = new Size(81, 13);
            lblmSlope.TabIndex = 17;
            lblmSlope.Text = "Graph Slope (m):";
            // 
            // lblWeightStrength
            // 
            lblWeightStrength.Location = new Point(22, 107);
            lblWeightStrength.Name = "lblWeightStrength";
            lblWeightStrength.Size = new Size(86, 13);
            lblWeightStrength.TabIndex = 57;
            lblWeightStrength.Text = "Energy - WS (%):";
            // 
            // txtWeightStrength
            // 
            txtWeightStrength.Location = new Point(114, 104);
            txtWeightStrength.Name = "txtWeightStrength";
            txtWeightStrength.Properties.Appearance.BackColor = Color.White;
            txtWeightStrength.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtWeightStrength.Properties.Appearance.Options.UseBackColor = true;
            txtWeightStrength.Properties.Appearance.Options.UseFont = true;
            txtWeightStrength.Size = new Size(55, 20);
            txtWeightStrength.TabIndex = 58;
            txtWeightStrength.EditValueChanged += txtWeightStrength_TextChanged;
            // 
            // lblBulkStrength
            // 
            lblBulkStrength.Location = new Point(231, 107);
            lblBulkStrength.Name = "lblBulkStrength";
            lblBulkStrength.Size = new Size(82, 13);
            lblBulkStrength.TabIndex = 59;
            lblBulkStrength.Text = "Energy - BS (%):";
            // 
            // txtBulkStrength
            // 
            txtBulkStrength.Location = new Point(325, 104);
            txtBulkStrength.Name = "txtBulkStrength";
            txtBulkStrength.Properties.Appearance.BackColor = Color.White;
            txtBulkStrength.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtBulkStrength.Properties.Appearance.Options.UseBackColor = true;
            txtBulkStrength.Properties.Appearance.Options.UseFont = true;
            txtBulkStrength.Size = new Size(55, 20);
            txtBulkStrength.TabIndex = 60;
            txtBulkStrength.EditValueChanged += txtBulkStrength_TextChanged;
            // 
            // grpLocalStrengths
            // 
            grpLocalStrengths.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpLocalStrengths.Appearance.Options.UseFont = true;
            grpLocalStrengths.AppearanceCaption.BorderColor = Color.Gainsboro;
            grpLocalStrengths.AppearanceCaption.Options.UseBorderColor = true;
            grpLocalStrengths.Controls.Add(txtStaticTensile);
            grpLocalStrengths.Controls.Add(txtStaticCompressive);
            grpLocalStrengths.Controls.Add(txtDynamicTensile);
            grpLocalStrengths.Controls.Add(txtDynamicCompressive);
            grpLocalStrengths.Controls.Add(txtInSituTensile);
            grpLocalStrengths.Controls.Add(txtInSituCompressive);
            grpLocalStrengths.Controls.Add(lblStaticTensile);
            grpLocalStrengths.Controls.Add(lblStaticCompressive);
            grpLocalStrengths.Controls.Add(lblDynamicTensile);
            grpLocalStrengths.Controls.Add(lblDynamicCompressive);
            grpLocalStrengths.Controls.Add(lblInSituTensile);
            grpLocalStrengths.Controls.Add(lblInSituCompressive);
            grpLocalStrengths.Location = new Point(437, 586);
            grpLocalStrengths.Name = "grpLocalStrengths";
            grpLocalStrengths.Size = new Size(419, 186);
            grpLocalStrengths.TabIndex = 96;
            grpLocalStrengths.Text = "Local Strength Values Summary";
            // 
            // txtStaticTensile
            // 
            txtStaticTensile.Location = new Point(230, 26);
            txtStaticTensile.Name = "txtStaticTensile";
            txtStaticTensile.Properties.Appearance.BackColor = Color.White;
            txtStaticTensile.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtStaticTensile.Properties.Appearance.Options.UseBackColor = true;
            txtStaticTensile.Properties.Appearance.Options.UseFont = true;
            txtStaticTensile.Size = new Size(55, 20);
            txtStaticTensile.TabIndex = 98;
            txtStaticTensile.EditValueChanged += txtStaticTensile_TextChanged;
            // 
            // txtStaticCompressive
            // 
            txtStaticCompressive.Location = new Point(230, 52);
            txtStaticCompressive.Name = "txtStaticCompressive";
            txtStaticCompressive.Properties.Appearance.BackColor = Color.White;
            txtStaticCompressive.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtStaticCompressive.Properties.Appearance.Options.UseBackColor = true;
            txtStaticCompressive.Properties.Appearance.Options.UseFont = true;
            txtStaticCompressive.Size = new Size(55, 20);
            txtStaticCompressive.TabIndex = 100;
            txtStaticCompressive.EditValueChanged += txtStaticCompressive_TextChanged;
            // 
            // txtDynamicTensile
            // 
            txtDynamicTensile.Location = new Point(230, 78);
            txtDynamicTensile.Name = "txtDynamicTensile";
            txtDynamicTensile.Properties.Appearance.BackColor = Color.White;
            txtDynamicTensile.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtDynamicTensile.Properties.Appearance.Options.UseBackColor = true;
            txtDynamicTensile.Properties.Appearance.Options.UseFont = true;
            txtDynamicTensile.Properties.ReadOnly = true;
            txtDynamicTensile.Size = new Size(55, 20);
            txtDynamicTensile.TabIndex = 102;
            // 
            // txtDynamicCompressive
            // 
            txtDynamicCompressive.Location = new Point(230, 104);
            txtDynamicCompressive.Name = "txtDynamicCompressive";
            txtDynamicCompressive.Properties.Appearance.BackColor = Color.White;
            txtDynamicCompressive.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtDynamicCompressive.Properties.Appearance.Options.UseBackColor = true;
            txtDynamicCompressive.Properties.Appearance.Options.UseFont = true;
            txtDynamicCompressive.Properties.ReadOnly = true;
            txtDynamicCompressive.Size = new Size(55, 20);
            txtDynamicCompressive.TabIndex = 104;
            // 
            // txtInSituTensile
            // 
            txtInSituTensile.Location = new Point(230, 130);
            txtInSituTensile.Name = "txtInSituTensile";
            txtInSituTensile.Properties.Appearance.BackColor = Color.White;
            txtInSituTensile.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtInSituTensile.Properties.Appearance.Options.UseBackColor = true;
            txtInSituTensile.Properties.Appearance.Options.UseFont = true;
            txtInSituTensile.Size = new Size(55, 20);
            txtInSituTensile.TabIndex = 106;
            txtInSituTensile.EditValueChanged += txtInSituTensile_TextChanged;
            // 
            // txtInSituCompressive
            // 
            txtInSituCompressive.Location = new Point(230, 156);
            txtInSituCompressive.Name = "txtInSituCompressive";
            txtInSituCompressive.Properties.Appearance.BackColor = Color.White;
            txtInSituCompressive.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtInSituCompressive.Properties.Appearance.Options.UseBackColor = true;
            txtInSituCompressive.Properties.Appearance.Options.UseFont = true;
            txtInSituCompressive.Properties.CharacterCasing = CharacterCasing.Upper;
            txtInSituCompressive.Size = new Size(55, 20);
            txtInSituCompressive.TabIndex = 108;
            txtInSituCompressive.EditValueChanged += txtInSituCompressive_TextChanged;
            // 
            // lblStaticTensile
            // 
            lblStaticTensile.Location = new Point(52, 31);
            lblStaticTensile.Name = "lblStaticTensile";
            lblStaticTensile.Size = new Size(172, 13);
            lblStaticTensile.TabIndex = 97;
            lblStaticTensile.Text = "Static Tensile Strength - UTS (MPa):";
            lblStaticTensile.Click += lblStaticTensile_Click;
            // 
            // lblStaticCompressive
            // 
            lblStaticCompressive.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStaticCompressive.Appearance.Options.UseFont = true;
            lblStaticCompressive.Location = new Point(23, 55);
            lblStaticCompressive.Name = "lblStaticCompressive";
            lblStaticCompressive.Size = new Size(201, 13);
            lblStaticCompressive.TabIndex = 99;
            lblStaticCompressive.Text = "Static Compressive Strength - UCS (MPa):";
            // 
            // lblDynamicTensile
            // 
            lblDynamicTensile.Location = new Point(68, 81);
            lblDynamicTensile.Name = "lblDynamicTensile";
            lblDynamicTensile.Size = new Size(156, 13);
            lblDynamicTensile.TabIndex = 101;
            lblDynamicTensile.Text = "Dynamic Tensile Strength (MPa):";
            // 
            // lblDynamicCompressive
            // 
            lblDynamicCompressive.Location = new Point(40, 107);
            lblDynamicCompressive.Name = "lblDynamicCompressive";
            lblDynamicCompressive.Size = new Size(184, 13);
            lblDynamicCompressive.TabIndex = 103;
            lblDynamicCompressive.Text = "Dynamic Compressive Strength (MPa):";
            // 
            // lblInSituTensile
            // 
            lblInSituTensile.Location = new Point(76, 133);
            lblInSituTensile.Name = "lblInSituTensile";
            lblInSituTensile.Size = new Size(148, 13);
            lblInSituTensile.TabIndex = 105;
            lblInSituTensile.Text = "In-Situ Tensile Strength (MPa):";
            // 
            // lblInSituCompressive
            // 
            lblInSituCompressive.Location = new Point(48, 159);
            lblInSituCompressive.Name = "lblInSituCompressive";
            lblInSituCompressive.Size = new Size(176, 13);
            lblInSituCompressive.TabIndex = 107;
            lblInSituCompressive.Text = "In-Situ Compressive Strength (MPa):";
            // 
            // grpDynamicChar
            // 
            grpDynamicChar.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpDynamicChar.Appearance.Options.UseFont = true;
            grpDynamicChar.AppearanceCaption.BorderColor = Color.Gainsboro;
            grpDynamicChar.AppearanceCaption.Options.UseBorderColor = true;
            grpDynamicChar.Controls.Add(txtDynamicYoungsModulus);
            grpDynamicChar.Controls.Add(txtDynamicBulkModulus);
            grpDynamicChar.Controls.Add(txtDynamicShearModulus);
            grpDynamicChar.Controls.Add(txtDynamicPoissonsRatio);
            grpDynamicChar.Controls.Add(txtFractureIndex);
            grpDynamicChar.Controls.Add(txtDynamicPWaveVelocity);
            grpDynamicChar.Controls.Add(txtDynamicSWaveVelocity);
            grpDynamicChar.Controls.Add(txtImpedanceValue);
            grpDynamicChar.Controls.Add(txtPredictedPPV);
            grpDynamicChar.Controls.Add(txtStressMPa);
            grpDynamicChar.Controls.Add(lblDynamicYoungsModulus);
            grpDynamicChar.Controls.Add(lblDynamicBulkModulus);
            grpDynamicChar.Controls.Add(lblDynamicShearModulus);
            grpDynamicChar.Controls.Add(lblDynamicPoissonsRatio);
            grpDynamicChar.Controls.Add(lblFractureIndex);
            grpDynamicChar.Controls.Add(lblDynamicPWaveVelocity);
            grpDynamicChar.Controls.Add(lblDynamicSWaveVelocity);
            grpDynamicChar.Controls.Add(lblImpedanceValue);
            grpDynamicChar.Controls.Add(lblPredictedPPV);
            grpDynamicChar.Controls.Add(lblStressMPa);
            grpDynamicChar.Location = new Point(437, 316);
            grpDynamicChar.Name = "grpDynamicChar";
            grpDynamicChar.Size = new Size(419, 264);
            grpDynamicChar.TabIndex = 75;
            grpDynamicChar.Text = "Dynamic Characteristics Summary";
            // 
            // txtDynamicYoungsModulus
            // 
            txtDynamicYoungsModulus.Location = new Point(230, 26);
            txtDynamicYoungsModulus.Name = "txtDynamicYoungsModulus";
            txtDynamicYoungsModulus.Properties.Appearance.BackColor = Color.White;
            txtDynamicYoungsModulus.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtDynamicYoungsModulus.Properties.Appearance.Options.UseBackColor = true;
            txtDynamicYoungsModulus.Properties.Appearance.Options.UseFont = true;
            txtDynamicYoungsModulus.Size = new Size(55, 20);
            txtDynamicYoungsModulus.TabIndex = 77;
            txtDynamicYoungsModulus.EditValueChanged += txtDynamicYoungsModulus_TextChanged;
            // 
            // txtDynamicBulkModulus
            // 
            txtDynamicBulkModulus.Location = new Point(230, 52);
            txtDynamicBulkModulus.Name = "txtDynamicBulkModulus";
            txtDynamicBulkModulus.Properties.Appearance.BackColor = Color.White;
            txtDynamicBulkModulus.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtDynamicBulkModulus.Properties.Appearance.Options.UseBackColor = true;
            txtDynamicBulkModulus.Properties.Appearance.Options.UseFont = true;
            txtDynamicBulkModulus.Size = new Size(55, 20);
            txtDynamicBulkModulus.TabIndex = 79;
            txtDynamicBulkModulus.EditValueChanged += txtDynamicBulkModulus_TextChanged;
            // 
            // txtDynamicShearModulus
            // 
            txtDynamicShearModulus.Location = new Point(230, 78);
            txtDynamicShearModulus.Name = "txtDynamicShearModulus";
            txtDynamicShearModulus.Properties.Appearance.BackColor = Color.White;
            txtDynamicShearModulus.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtDynamicShearModulus.Properties.Appearance.Options.UseBackColor = true;
            txtDynamicShearModulus.Properties.Appearance.Options.UseFont = true;
            txtDynamicShearModulus.Size = new Size(55, 20);
            txtDynamicShearModulus.TabIndex = 81;
            txtDynamicShearModulus.EditValueChanged += txtDynamicShearModulus_TextChanged;
            // 
            // txtDynamicPoissonsRatio
            // 
            txtDynamicPoissonsRatio.Location = new Point(230, 104);
            txtDynamicPoissonsRatio.Name = "txtDynamicPoissonsRatio";
            txtDynamicPoissonsRatio.Properties.Appearance.BackColor = Color.White;
            txtDynamicPoissonsRatio.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtDynamicPoissonsRatio.Properties.Appearance.Options.UseBackColor = true;
            txtDynamicPoissonsRatio.Properties.Appearance.Options.UseFont = true;
            txtDynamicPoissonsRatio.Size = new Size(55, 20);
            txtDynamicPoissonsRatio.TabIndex = 83;
            txtDynamicPoissonsRatio.EditValueChanged += txtDynamicPoissonsRatio_TextChanged;
            // 
            // txtFractureIndex
            // 
            txtFractureIndex.Location = new Point(230, 130);
            txtFractureIndex.Name = "txtFractureIndex";
            txtFractureIndex.Properties.Appearance.BackColor = Color.White;
            txtFractureIndex.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtFractureIndex.Properties.Appearance.Options.UseBackColor = true;
            txtFractureIndex.Properties.Appearance.Options.UseFont = true;
            txtFractureIndex.Size = new Size(55, 20);
            txtFractureIndex.TabIndex = 85;
            txtFractureIndex.EditValueChanged += txtFractureIndex_TextChanged;
            // 
            // txtDynamicPWaveVelocity
            // 
            txtDynamicPWaveVelocity.Location = new Point(230, 156);
            txtDynamicPWaveVelocity.Name = "txtDynamicPWaveVelocity";
            txtDynamicPWaveVelocity.Properties.Appearance.BackColor = Color.White;
            txtDynamicPWaveVelocity.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtDynamicPWaveVelocity.Properties.Appearance.Options.UseBackColor = true;
            txtDynamicPWaveVelocity.Properties.Appearance.Options.UseFont = true;
            txtDynamicPWaveVelocity.Properties.ReadOnly = true;
            txtDynamicPWaveVelocity.Size = new Size(55, 20);
            txtDynamicPWaveVelocity.TabIndex = 87;
            txtDynamicPWaveVelocity.TabStop = false;
            // 
            // txtDynamicSWaveVelocity
            // 
            txtDynamicSWaveVelocity.Location = new Point(230, 182);
            txtDynamicSWaveVelocity.Name = "txtDynamicSWaveVelocity";
            txtDynamicSWaveVelocity.Properties.Appearance.BackColor = Color.White;
            txtDynamicSWaveVelocity.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtDynamicSWaveVelocity.Properties.Appearance.Options.UseBackColor = true;
            txtDynamicSWaveVelocity.Properties.Appearance.Options.UseFont = true;
            txtDynamicSWaveVelocity.Properties.ReadOnly = true;
            txtDynamicSWaveVelocity.Size = new Size(55, 20);
            txtDynamicSWaveVelocity.TabIndex = 89;
            txtDynamicSWaveVelocity.TabStop = false;
            // 
            // txtImpedanceValue
            // 
            txtImpedanceValue.Location = new Point(230, 208);
            txtImpedanceValue.Name = "txtImpedanceValue";
            txtImpedanceValue.Properties.Appearance.BackColor = Color.White;
            txtImpedanceValue.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtImpedanceValue.Properties.Appearance.Options.UseBackColor = true;
            txtImpedanceValue.Properties.Appearance.Options.UseFont = true;
            txtImpedanceValue.Properties.ReadOnly = true;
            txtImpedanceValue.Size = new Size(55, 20);
            txtImpedanceValue.TabIndex = 91;
            txtImpedanceValue.TabStop = false;
            // 
            // txtPredictedPPV
            // 
            txtPredictedPPV.Location = new Point(152, 235);
            txtPredictedPPV.Name = "txtPredictedPPV";
            txtPredictedPPV.Properties.Appearance.BackColor = Color.White;
            txtPredictedPPV.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtPredictedPPV.Properties.Appearance.Options.UseBackColor = true;
            txtPredictedPPV.Properties.Appearance.Options.UseFont = true;
            txtPredictedPPV.Size = new Size(75, 20);
            txtPredictedPPV.TabIndex = 93;
            // 
            // txtStressMPa
            // 
            txtStressMPa.Location = new Point(305, 234);
            txtStressMPa.Name = "txtStressMPa";
            txtStressMPa.Properties.Appearance.BackColor = Color.White;
            txtStressMPa.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtStressMPa.Properties.Appearance.Options.UseBackColor = true;
            txtStressMPa.Properties.Appearance.Options.UseFont = true;
            txtStressMPa.Size = new Size(75, 20);
            txtStressMPa.TabIndex = 95;
            txtStressMPa.EditValueChanged += txtStressMPa_EditValueChanged;
            // 
            // lblDynamicYoungsModulus
            // 
            lblDynamicYoungsModulus.Location = new Point(111, 29);
            lblDynamicYoungsModulus.Name = "lblDynamicYoungsModulus";
            lblDynamicYoungsModulus.Size = new Size(113, 13);
            lblDynamicYoungsModulus.TabIndex = 76;
            lblDynamicYoungsModulus.Text = "Young's Modulus (GPa):";
            // 
            // lblDynamicBulkModulus
            // 
            lblDynamicBulkModulus.Location = new Point(129, 55);
            lblDynamicBulkModulus.Name = "lblDynamicBulkModulus";
            lblDynamicBulkModulus.Size = new Size(95, 13);
            lblDynamicBulkModulus.TabIndex = 78;
            lblDynamicBulkModulus.Text = "Bulk Modulus (GPa):";
            // 
            // lblDynamicShearModulus
            // 
            lblDynamicShearModulus.Location = new Point(120, 82);
            lblDynamicShearModulus.Name = "lblDynamicShearModulus";
            lblDynamicShearModulus.Size = new Size(104, 13);
            lblDynamicShearModulus.TabIndex = 80;
            lblDynamicShearModulus.Text = "Shear Modulus (GPa):";
            // 
            // lblDynamicPoissonsRatio
            // 
            lblDynamicPoissonsRatio.Location = new Point(149, 107);
            lblDynamicPoissonsRatio.Name = "lblDynamicPoissonsRatio";
            lblDynamicPoissonsRatio.Size = new Size(75, 13);
            lblDynamicPoissonsRatio.TabIndex = 82;
            lblDynamicPoissonsRatio.Text = "Poisson's Ratio:";
            // 
            // lblFractureIndex
            // 
            lblFractureIndex.Location = new Point(148, 133);
            lblFractureIndex.Name = "lblFractureIndex";
            lblFractureIndex.Size = new Size(76, 13);
            lblFractureIndex.TabIndex = 84;
            lblFractureIndex.Text = "Fracture Index:";
            // 
            // lblDynamicPWaveVelocity
            // 
            lblDynamicPWaveVelocity.Location = new Point(114, 159);
            lblDynamicPWaveVelocity.Name = "lblDynamicPWaveVelocity";
            lblDynamicPWaveVelocity.Size = new Size(110, 13);
            lblDynamicPWaveVelocity.TabIndex = 86;
            lblDynamicPWaveVelocity.Text = "P-Wave Velocity (m/s):";
            // 
            // lblDynamicSWaveVelocity
            // 
            lblDynamicSWaveVelocity.Location = new Point(114, 185);
            lblDynamicSWaveVelocity.Name = "lblDynamicSWaveVelocity";
            lblDynamicSWaveVelocity.Size = new Size(110, 13);
            lblDynamicSWaveVelocity.TabIndex = 88;
            lblDynamicSWaveVelocity.Text = "S-Wave Velocity (m/s):";
            // 
            // lblImpedanceValue
            // 
            lblImpedanceValue.Location = new Point(85, 211);
            lblImpedanceValue.Name = "lblImpedanceValue";
            lblImpedanceValue.Size = new Size(138, 13);
            lblImpedanceValue.TabIndex = 90;
            lblImpedanceValue.Text = "Impedance Value (MN·s/m³):";
            // 
            // lblPredictedPPV
            // 
            lblPredictedPPV.Location = new Point(12, 238);
            lblPredictedPPV.Name = "lblPredictedPPV";
            lblPredictedPPV.Size = new Size(134, 13);
            lblPredictedPPV.TabIndex = 92;
            lblPredictedPPV.Text = "PPV at Set Distance (mm/s):";
            // 
            // lblStressMPa
            // 
            lblStressMPa.Location = new Point(233, 237);
            lblStressMPa.Name = "lblStressMPa";
            lblStressMPa.Size = new Size(65, 13);
            lblStressMPa.TabIndex = 94;
            lblStressMPa.Text = "Stress (MPa):";
            // 
            // cboSavedRecords
            // 
            cboSavedRecords.Location = new Point(8, 44);
            cboSavedRecords.Name = "cboSavedRecords";
            cboSavedRecords.Properties.Appearance.BackColor = Color.White;
            cboSavedRecords.Properties.Appearance.Font = new Font("Tahoma", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cboSavedRecords.Properties.Appearance.ForeColor = Color.Black;
            cboSavedRecords.Properties.Appearance.Options.UseBackColor = true;
            cboSavedRecords.Properties.Appearance.Options.UseFont = true;
            cboSavedRecords.Properties.Appearance.Options.UseForeColor = true;
            cboSavedRecords.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cboSavedRecords.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            cboSavedRecords.Size = new Size(291, 20);
            cboSavedRecords.TabIndex = 111;
            cboSavedRecords.SelectedIndexChanged += cboSavedRecords_SelectedIndexChanged;
            // 
            // btnNewRecord
            // 
            btnNewRecord.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNewRecord.Appearance.ForeColor = Color.Black;
            btnNewRecord.Appearance.Options.UseFont = true;
            btnNewRecord.Appearance.Options.UseForeColor = true;
            btnNewRecord.Location = new Point(8, 70);
            btnNewRecord.Name = "btnNewRecord";
            btnNewRecord.Size = new Size(68, 20);
            btnNewRecord.TabIndex = 112;
            btnNewRecord.Text = "&New";
            btnNewRecord.Click += btnNewRecord_Click;
            // 
            // btnAddRecord
            // 
            btnAddRecord.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddRecord.Appearance.ForeColor = Color.Black;
            btnAddRecord.Appearance.Options.UseFont = true;
            btnAddRecord.Appearance.Options.UseForeColor = true;
            btnAddRecord.Location = new Point(305, 44);
            btnAddRecord.Name = "btnAddRecord";
            btnAddRecord.Size = new Size(110, 20);
            btnAddRecord.TabIndex = 116;
            btnAddRecord.Text = "&Add";
            btnAddRecord.Click += btnAddRecord_Click;
            // 
            // btnUpdateRecord
            // 
            btnUpdateRecord.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUpdateRecord.Appearance.ForeColor = Color.Black;
            btnUpdateRecord.Appearance.Options.UseFont = true;
            btnUpdateRecord.Appearance.Options.UseForeColor = true;
            btnUpdateRecord.Location = new Point(82, 70);
            btnUpdateRecord.Name = "btnUpdateRecord";
            btnUpdateRecord.Size = new Size(68, 20);
            btnUpdateRecord.TabIndex = 113;
            btnUpdateRecord.Text = "&Update";
            btnUpdateRecord.Click += btnUpdateRecord_Click;
            // 
            // btnDeleteRecord
            // 
            btnDeleteRecord.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDeleteRecord.Appearance.ForeColor = Color.Black;
            btnDeleteRecord.Appearance.Options.UseFont = true;
            btnDeleteRecord.Appearance.Options.UseForeColor = true;
            btnDeleteRecord.Location = new Point(156, 70);
            btnDeleteRecord.Name = "btnDeleteRecord";
            btnDeleteRecord.Size = new Size(68, 20);
            btnDeleteRecord.TabIndex = 114;
            btnDeleteRecord.Text = "&Delete";
            btnDeleteRecord.Click += btnDeleteRecord_Click;
            // 
            // grpSavedRecords
            // 
            grpSavedRecords.Appearance.BackColor = Color.WhiteSmoke;
            grpSavedRecords.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpSavedRecords.Appearance.ForeColor = Color.Black;
            grpSavedRecords.Appearance.Options.UseBackColor = true;
            grpSavedRecords.Appearance.Options.UseFont = true;
            grpSavedRecords.Appearance.Options.UseForeColor = true;
            grpSavedRecords.AppearanceCaption.BorderColor = Color.Gainsboro;
            grpSavedRecords.AppearanceCaption.Options.UseBorderColor = true;
            grpSavedRecords.Controls.Add(btnSave);
            grpSavedRecords.Controls.Add(btnExporttoExcel);
            grpSavedRecords.Controls.Add(label1);
            grpSavedRecords.Controls.Add(cboSavedRecords);
            grpSavedRecords.Controls.Add(btnNewRecord);
            grpSavedRecords.Controls.Add(btnAddRecord);
            grpSavedRecords.Controls.Add(btnUpdateRecord);
            grpSavedRecords.Controls.Add(btnDeleteRecord);
            grpSavedRecords.Location = new Point(12, 620);
            grpSavedRecords.Name = "grpSavedRecords";
            grpSavedRecords.Size = new Size(420, 103);
            grpSavedRecords.TabIndex = 109;
            grpSavedRecords.Text = "Save All Rock and Explosive Fields";
            grpSavedRecords.Paint += grpSavedRecords_Paint;
            // 
            // btnSave
            // 
            btnSave.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.Appearance.ForeColor = Color.Black;
            btnSave.Appearance.Options.UseFont = true;
            btnSave.Appearance.Options.UseForeColor = true;
            btnSave.Location = new Point(231, 70);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(68, 20);
            btnSave.TabIndex = 115;
            btnSave.Text = "&Save";
            btnSave.Click += btnSave_Click;
            // 
            // btnExporttoExcel
            // 
            btnExporttoExcel.Appearance.Font = new Font("Tahoma", 8F, FontStyle.Bold);
            btnExporttoExcel.Appearance.ForeColor = Color.Black;
            btnExporttoExcel.Appearance.Options.UseFont = true;
            btnExporttoExcel.Appearance.Options.UseForeColor = true;
            btnExporttoExcel.Location = new Point(305, 70);
            btnExporttoExcel.Name = "btnExporttoExcel";
            btnExporttoExcel.Size = new Size(110, 20);
            btnExporttoExcel.TabIndex = 117;
            btnExporttoExcel.Text = "&Export to Excel";
            btnExporttoExcel.Click += button1_Click;
            // 
            // label1
            // 
            label1.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Appearance.Options.UseFont = true;
            label1.Location = new Point(8, 26);
            label1.Name = "label1";
            label1.Size = new Size(92, 13);
            label1.TabIndex = 110;
            label1.Text = "Rock/Ore Name:";
            // 
            // txtExplosiveName
            // 
            txtExplosiveName.Location = new Point(114, 26);
            txtExplosiveName.Name = "txtExplosiveName";
            txtExplosiveName.Properties.Appearance.BackColor = Color.White;
            txtExplosiveName.Properties.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtExplosiveName.Properties.Appearance.Options.UseBackColor = true;
            txtExplosiveName.Properties.Appearance.Options.UseFont = true;
            txtExplosiveName.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            txtExplosiveName.Properties.CharacterCasing = CharacterCasing.Upper;
            txtExplosiveName.Size = new Size(242, 20);
            txtExplosiveName.TabIndex = 46;
            txtExplosiveName.EditValueChanged += txtExplosiveName_TextChanged;
            // 
            // txtDiameter
            // 
            txtDiameter.EnterMoveNextControl = true;
            txtDiameter.Location = new Point(114, 52);
            txtDiameter.Name = "txtDiameter";
            txtDiameter.Properties.Appearance.BackColor = Color.White;
            txtDiameter.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtDiameter.Properties.Appearance.Options.UseBackColor = true;
            txtDiameter.Properties.Appearance.Options.UseFont = true;
            txtDiameter.Size = new Size(55, 20);
            txtDiameter.TabIndex = 50;
            // 
            // txtLength
            // 
            txtLength.Location = new Point(324, 52);
            txtLength.Name = "txtLength";
            txtLength.Properties.Appearance.BackColor = Color.White;
            txtLength.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtLength.Properties.Appearance.Options.UseBackColor = true;
            txtLength.Properties.Appearance.Options.UseFont = true;
            txtLength.Size = new Size(55, 20);
            txtLength.TabIndex = 52;
            // 
            // txtLDRatio
            // 
            txtLDRatio.Location = new Point(114, 78);
            txtLDRatio.Name = "txtLDRatio";
            txtLDRatio.Properties.Appearance.BackColor = Color.White;
            txtLDRatio.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtLDRatio.Properties.Appearance.Options.UseBackColor = true;
            txtLDRatio.Properties.Appearance.Options.UseFont = true;
            txtLDRatio.Properties.ReadOnly = true;
            txtLDRatio.Size = new Size(55, 20);
            txtLDRatio.TabIndex = 54;
            txtLDRatio.TabStop = false;
            // 
            // txtExplosiveDensity
            // 
            txtExplosiveDensity.Location = new Point(325, 78);
            txtExplosiveDensity.Name = "txtExplosiveDensity";
            txtExplosiveDensity.Properties.Appearance.BackColor = Color.White;
            txtExplosiveDensity.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtExplosiveDensity.Properties.Appearance.Options.UseBackColor = true;
            txtExplosiveDensity.Properties.Appearance.Options.UseFont = true;
            txtExplosiveDensity.Size = new Size(55, 20);
            txtExplosiveDensity.TabIndex = 56;
            txtExplosiveDensity.EditValueChanged += txtExplosiveDensity_TextChanged;
            // 
            // txtTotalQ
            // 
            txtTotalQ.Location = new Point(325, 130);
            txtTotalQ.Name = "txtTotalQ";
            txtTotalQ.Properties.Appearance.BackColor = Color.White;
            txtTotalQ.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtTotalQ.Properties.Appearance.Options.UseBackColor = true;
            txtTotalQ.Properties.Appearance.Options.UseFont = true;
            txtTotalQ.Size = new Size(55, 20);
            txtTotalQ.TabIndex = 64;
            // 
            // txtTotalMass
            // 
            txtTotalMass.Location = new Point(115, 130);
            txtTotalMass.Name = "txtTotalMass";
            txtTotalMass.Properties.Appearance.BackColor = Color.White;
            txtTotalMass.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtTotalMass.Properties.Appearance.Options.UseBackColor = true;
            txtTotalMass.Properties.Appearance.Options.UseFont = true;
            txtTotalMass.Size = new Size(55, 20);
            txtTotalMass.TabIndex = 62;
            // 
            // txtChargePerDelay
            // 
            txtChargePerDelay.Location = new Point(325, 208);
            txtChargePerDelay.Name = "txtChargePerDelay";
            txtChargePerDelay.Properties.Appearance.BackColor = Color.White;
            txtChargePerDelay.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtChargePerDelay.Properties.Appearance.Options.UseBackColor = true;
            txtChargePerDelay.Properties.Appearance.Options.UseFont = true;
            txtChargePerDelay.Size = new Size(55, 20);
            txtChargePerDelay.TabIndex = 75;
            txtChargePerDelay.EditValueChanged += txtChargePerDelay_TextChanged;
            // 
            // txtDetonationVelocity
            // 
            txtDetonationVelocity.Location = new Point(115, 156);
            txtDetonationVelocity.Name = "txtDetonationVelocity";
            txtDetonationVelocity.Properties.Appearance.BackColor = Color.White;
            txtDetonationVelocity.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtDetonationVelocity.Properties.Appearance.Options.UseBackColor = true;
            txtDetonationVelocity.Properties.Appearance.Options.UseFont = true;
            txtDetonationVelocity.Size = new Size(55, 20);
            txtDetonationVelocity.TabIndex = 66;
            txtDetonationVelocity.EditValueChanged += txtDetonationVelocity_TextChanged;
            // 
            // txtDetonationPressure
            // 
            txtDetonationPressure.Location = new Point(115, 182);
            txtDetonationPressure.Name = "txtDetonationPressure";
            txtDetonationPressure.Properties.Appearance.BackColor = Color.White;
            txtDetonationPressure.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtDetonationPressure.Properties.Appearance.Options.UseBackColor = true;
            txtDetonationPressure.Properties.Appearance.Options.UseFont = true;
            txtDetonationPressure.Size = new Size(55, 20);
            txtDetonationPressure.TabIndex = 70;
            // 
            // txtGasPressure
            // 
            txtGasPressure.Location = new Point(325, 182);
            txtGasPressure.Name = "txtGasPressure";
            txtGasPressure.Properties.Appearance.BackColor = Color.White;
            txtGasPressure.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtGasPressure.Properties.Appearance.Options.UseBackColor = true;
            txtGasPressure.Properties.Appearance.Options.UseFont = true;
            txtGasPressure.Size = new Size(55, 20);
            txtGasPressure.TabIndex = 72;
            // 
            // txtImpedanceValueEnergy
            // 
            txtImpedanceValueEnergy.Location = new Point(325, 156);
            txtImpedanceValueEnergy.Name = "txtImpedanceValueEnergy";
            txtImpedanceValueEnergy.Properties.Appearance.BackColor = Color.White;
            txtImpedanceValueEnergy.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtImpedanceValueEnergy.Properties.Appearance.Options.UseBackColor = true;
            txtImpedanceValueEnergy.Properties.Appearance.Options.UseFont = true;
            txtImpedanceValueEnergy.Properties.ReadOnly = true;
            txtImpedanceValueEnergy.Size = new Size(55, 20);
            txtImpedanceValueEnergy.TabIndex = 68;
            txtImpedanceValueEnergy.TabStop = false;
            // 
            // lblExplosiveName
            // 
            lblExplosiveName.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);
            lblExplosiveName.Appearance.Options.UseFont = true;
            lblExplosiveName.Location = new Point(17, 29);
            lblExplosiveName.Name = "lblExplosiveName";
            lblExplosiveName.Size = new Size(91, 13);
            lblExplosiveName.TabIndex = 45;
            lblExplosiveName.Text = "Explosive Name:";
            // 
            // lblDiameter
            // 
            lblDiameter.Location = new Point(11, 55);
            lblDiameter.Name = "lblDiameter";
            lblDiameter.Size = new Size(98, 13);
            lblDiameter.TabIndex = 49;
            lblDiameter.Text = "Hole Diameter (mm):";
            // 
            // lblLength
            // 
            lblLength.Location = new Point(224, 55);
            lblLength.Name = "lblLength";
            lblLength.Size = new Size(94, 13);
            lblLength.TabIndex = 51;
            lblLength.Text = "Column Length (m):";
            // 
            // lblLDRatio
            // 
            lblLDRatio.Location = new Point(64, 81);
            lblLDRatio.Name = "lblLDRatio";
            lblLDRatio.Size = new Size(44, 13);
            lblLDRatio.TabIndex = 53;
            lblLDRatio.Text = "LD Ratio:";
            // 
            // lblExplosiveDensity
            // 
            lblExplosiveDensity.Location = new Point(199, 81);
            lblExplosiveDensity.Name = "lblExplosiveDensity";
            lblExplosiveDensity.Size = new Size(120, 13);
            lblExplosiveDensity.TabIndex = 55;
            lblExplosiveDensity.Text = "Charge Density (gm/mL):";
            // 
            // lblTotalQ
            // 
            lblTotalQ.Location = new Point(231, 133);
            lblTotalQ.Name = "lblTotalQ";
            lblTotalQ.Size = new Size(63, 13);
            lblTotalQ.TabIndex = 63;
            lblTotalQ.Text = "Total Q (MJ):";
            // 
            // lblTotalMass
            // 
            lblTotalMass.Location = new Point(31, 133);
            lblTotalMass.Name = "lblTotalMass";
            lblTotalMass.Size = new Size(77, 13);
            lblTotalMass.TabIndex = 61;
            lblTotalMass.Text = "Total Mass (kg):";
            // 
            // lblChargePerDelay
            // 
            lblChargePerDelay.Location = new Point(218, 211);
            lblChargePerDelay.Name = "lblChargePerDelay";
            lblChargePerDelay.Size = new Size(100, 13);
            lblChargePerDelay.TabIndex = 75;
            lblChargePerDelay.Text = "Charge/Delay (kg):";
            // 
            // lblDetonationVelocity
            // 
            lblDetonationVelocity.Location = new Point(40, 159);
            lblDetonationVelocity.Name = "lblDetonationVelocity";
            lblDetonationVelocity.Size = new Size(69, 13);
            lblDetonationVelocity.TabIndex = 65;
            lblDetonationVelocity.Text = "Velocity (m/s):";
            // 
            // lblDetonationPressure
            // 
            lblDetonationPressure.AllowHtmlString = true;
            lblDetonationPressure.Location = new Point(5, 185);
            lblDetonationPressure.Name = "lblDetonationPressure";
            lblDetonationPressure.Size = new Size(104, 15);
            lblDetonationPressure.TabIndex = 69;
            lblDetonationPressure.Text = "Det Pressure<sub>CJ</sub> (GPa):";
            // 
            // lblGasPressure
            // 
            lblGasPressure.Location = new Point(179, 185);
            lblGasPressure.Name = "lblGasPressure";
            lblGasPressure.Size = new Size(140, 13);
            lblGasPressure.TabIndex = 71;
            lblGasPressure.Text = "Thermochem Pressure (GPa):";
            // 
            // lblImpedanceValueEnergy
            // 
            lblImpedanceValueEnergy.Appearance.Options.UseTextOptions = true;
            lblImpedanceValueEnergy.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            lblImpedanceValueEnergy.Location = new Point(180, 159);
            lblImpedanceValueEnergy.Name = "lblImpedanceValueEnergy";
            lblImpedanceValueEnergy.Size = new Size(138, 13);
            lblImpedanceValueEnergy.TabIndex = 67;
            lblImpedanceValueEnergy.Text = "Impedance Value (MN·s/m³):";
            // 
            // grpEnergyDissipation
            // 
            grpEnergyDissipation.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpEnergyDissipation.Appearance.Options.UseFont = true;
            grpEnergyDissipation.AppearanceCaption.BorderColor = Color.Gainsboro;
            grpEnergyDissipation.AppearanceCaption.Options.UseBorderColor = true;
            grpEnergyDissipation.Controls.Add(btnAIExplosiveType);
            grpEnergyDissipation.Controls.Add(chkExplosive);
            grpEnergyDissipation.Controls.Add(txtDistance);
            grpEnergyDissipation.Controls.Add(txtExplosiveName);
            grpEnergyDissipation.Controls.Add(txtDiameter);
            grpEnergyDissipation.Controls.Add(txtLength);
            grpEnergyDissipation.Controls.Add(txtLDRatio);
            grpEnergyDissipation.Controls.Add(txtExplosiveDensity);
            grpEnergyDissipation.Controls.Add(txtTotalQ);
            grpEnergyDissipation.Controls.Add(txtTotalMass);
            grpEnergyDissipation.Controls.Add(txtChargePerDelay);
            grpEnergyDissipation.Controls.Add(txtDetonationVelocity);
            grpEnergyDissipation.Controls.Add(txtDetonationPressure);
            grpEnergyDissipation.Controls.Add(txtGasPressure);
            grpEnergyDissipation.Controls.Add(txtImpedanceValueEnergy);
            grpEnergyDissipation.Controls.Add(lblExplosiveName);
            grpEnergyDissipation.Controls.Add(lblDiameter);
            grpEnergyDissipation.Controls.Add(lblLength);
            grpEnergyDissipation.Controls.Add(lblLDRatio);
            grpEnergyDissipation.Controls.Add(lblDistance);
            grpEnergyDissipation.Controls.Add(lblExplosiveDensity);
            grpEnergyDissipation.Controls.Add(lblTotalQ);
            grpEnergyDissipation.Controls.Add(lblTotalMass);
            grpEnergyDissipation.Controls.Add(lblChargePerDelay);
            grpEnergyDissipation.Controls.Add(lblDetonationVelocity);
            grpEnergyDissipation.Controls.Add(lblDetonationPressure);
            grpEnergyDissipation.Controls.Add(lblGasPressure);
            grpEnergyDissipation.Controls.Add(lblImpedanceValueEnergy);
            grpEnergyDissipation.Controls.Add(txtWeightStrength);
            grpEnergyDissipation.Controls.Add(lblWeightStrength);
            grpEnergyDissipation.Controls.Add(txtBulkStrength);
            grpEnergyDissipation.Controls.Add(lblBulkStrength);
            grpEnergyDissipation.Location = new Point(437, 73);
            grpEnergyDissipation.Name = "grpEnergyDissipation";
            grpEnergyDissipation.Size = new Size(418, 237);
            grpEnergyDissipation.TabIndex = 44;
            grpEnergyDissipation.Text = "Energy Dissipation Characteristics";
            // 
            // btnAIExplosiveType
            // 
            btnAIExplosiveType.Appearance.Font = new Font("Tahoma", 6.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAIExplosiveType.Appearance.ForeColor = Color.DarkBlue;
            btnAIExplosiveType.Appearance.Options.UseFont = true;
            btnAIExplosiveType.Appearance.Options.UseForeColor = true;
            btnAIExplosiveType.Location = new Point(362, 26);
            btnAIExplosiveType.Name = "btnAIExplosiveType";
            btnAIExplosiveType.Size = new Size(18, 20);
            btnAIExplosiveType.TabIndex = 47;
            btnAIExplosiveType.Text = "A";
            btnAIExplosiveType.Click += btnAIExplosiveType_Click;
            // 
            // chkExplosive
            // 
            chkExplosive.Location = new Point(384, 26);
            chkExplosive.Name = "chkExplosive";
            chkExplosive.Properties.Appearance.Font = new Font("Tahoma", 8F);
            chkExplosive.Properties.Appearance.Options.UseFont = true;
            chkExplosive.Properties.ReadOnly = true;
            chkExplosive.Size = new Size(20, 20);
            chkExplosive.TabIndex = 48;
            chkExplosive.TabStop = false;
            // 
            // btnHelp
            // 
            btnHelp.Font = new Font("Tahoma", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHelp.ForeColor = Color.Black;
            btnHelp.Location = new Point(784, 43);
            btnHelp.Name = "btnHelp";
            btnHelp.Size = new Size(72, 24);
            btnHelp.TabIndex = 506;
            btnHelp.Text = "&Help";
            btnHelp.UseVisualStyleBackColor = true;
            btnHelp.Click += btnHelp_Click;
            // 
            // progressBarSave
            // 
            progressBarSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            progressBarSave.ForeColor = Color.Red;
            progressBarSave.Location = new Point(11, 778);
            progressBarSave.Name = "progressBarSave";
            progressBarSave.Size = new Size(844, 14);
            progressBarSave.TabIndex = 400;
            progressBarSave.Visible = false;
            // 
            // labelControl1
            // 
            labelControl1.Appearance.Font = new Font("Tahoma", 6.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelControl1.Appearance.ForeColor = Color.DarkBlue;
            labelControl1.Appearance.Options.UseFont = true;
            labelControl1.Appearance.Options.UseForeColor = true;
            labelControl1.Location = new Point(652, 34);
            labelControl1.Name = "labelControl1";
            labelControl1.Size = new Size(53, 11);
            labelControl1.TabIndex = 507;
            labelControl1.Text = "version AI";
            // 
            // Form1
            // 
            Appearance.BackColor = Color.Gainsboro;
            Appearance.Options.UseBackColor = true;
            Appearance.Options.UseFont = true;
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(868, 804);
            Controls.Add(labelControl1);
            Controls.Add(progressBarSave);
            Controls.Add(btnHelp);
            Controls.Add(grpSavedRecords);
            Controls.Add(grpDynamicChar);
            Controls.Add(grpEnergyDissipation);
            Controls.Add(grpLocalStrengths);
            Controls.Add(grpGeology);
            Controls.Add(grpRockInfo);
            Controls.Add(grpVelocityInput);
            Controls.Add(pictureBox1);
            Controls.Add(lblTitle);
            Controls.Add(btnViewCalculatedParameters);
            Controls.Add(grpInput);
            Font = new Font("Tahoma", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            IconOptions.Image = (Image)resources.GetObject("Form1.IconOptions.Image");
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Rock and Ore Properties Database Analyzer";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)grpInput).EndInit();
            grpInput.ResumeLayout(false);
            grpInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)txtDensity.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtPoissonsRatio.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtYoungsModulus.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtDistance.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)grpVelocityInput).EndInit();
            grpVelocityInput.ResumeLayout(false);
            grpVelocityInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)txtVelocityDensity.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtSWaveVelocity.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtPWaveVelocity.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)grpRockInfo).EndInit();
            grpRockInfo.ResumeLayout(false);
            grpRockInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)txtRockName.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtAlias.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtRockType.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtInfoSource.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)grpGeology).EndInit();
            grpGeology.ResumeLayout(false);
            grpGeology.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)txtGeologyDensity.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtRMR.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtRQD.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtSpecificVolume.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtJRC.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtKIntercept.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtmSlope.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtWeightStrength.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtBulkStrength.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)grpLocalStrengths).EndInit();
            grpLocalStrengths.ResumeLayout(false);
            grpLocalStrengths.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)txtStaticTensile.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtStaticCompressive.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtDynamicTensile.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtDynamicCompressive.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtInSituTensile.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtInSituCompressive.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)grpDynamicChar).EndInit();
            grpDynamicChar.ResumeLayout(false);
            grpDynamicChar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)txtDynamicYoungsModulus.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtDynamicBulkModulus.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtDynamicShearModulus.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtDynamicPoissonsRatio.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtFractureIndex.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtDynamicPWaveVelocity.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtDynamicSWaveVelocity.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtImpedanceValue.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtPredictedPPV.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtStressMPa.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cboSavedRecords.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)grpSavedRecords).EndInit();
            grpSavedRecords.ResumeLayout(false);
            grpSavedRecords.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)txtExplosiveName.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtDiameter.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtLength.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtLDRatio.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtExplosiveDensity.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtTotalQ.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtTotalMass.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtChargePerDelay.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtDetonationVelocity.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtDetonationPressure.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtGasPressure.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtImpedanceValueEnergy.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)grpEnergyDissipation).EndInit();
            grpEnergyDissipation.ResumeLayout(false);
            grpEnergyDissipation.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chkExplosive.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private DevExpress.XtraEditors.GroupControl grpInput;
        private DevExpress.XtraEditors.TextEdit txtDistance;
        private DevExpress.XtraEditors.TextEdit txtDensity;
        private DevExpress.XtraEditors.TextEdit txtPoissonsRatio;
        private DevExpress.XtraEditors.TextEdit txtYoungsModulus;
        private DevExpress.XtraEditors.LabelControl lblDistance;
        private DevExpress.XtraEditors.LabelControl lblDensity;
        private DevExpress.XtraEditors.LabelControl lblPoissonsRatio;
        private DevExpress.XtraEditors.LabelControl lblYoungsModulus;
        private DevExpress.XtraEditors.SimpleButton btnCalculate;
        private DevExpress.XtraEditors.SimpleButton btnClear;
        private DevExpress.XtraEditors.SimpleButton btnViewCalculatedParameters;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.PictureBox pictureBox1;
        private DevExpress.XtraEditors.GroupControl grpVelocityInput;
        private DevExpress.XtraEditors.TextEdit txtVelocityDensity;
        private DevExpress.XtraEditors.TextEdit txtSWaveVelocity;
        private DevExpress.XtraEditors.TextEdit txtPWaveVelocity;
        private DevExpress.XtraEditors.SimpleButton btnClearVelocity;
        private DevExpress.XtraEditors.SimpleButton btnCalculateFromVelocity;
        private DevExpress.XtraEditors.LabelControl lblVelocityDensity;
        private DevExpress.XtraEditors.LabelControl lblSWaveVelocity;
        private DevExpress.XtraEditors.LabelControl lblPWaveVelocity;
        private DevExpress.XtraEditors.GroupControl grpRockInfo;
        private DevExpress.XtraEditors.ComboBoxEdit txtRockName;
        private DevExpress.XtraEditors.TextEdit txtAlias;
        private DevExpress.XtraEditors.TextEdit txtRockType;
        private DevExpress.XtraEditors.ButtonEdit txtInfoSource;
        private DevExpress.XtraEditors.LabelControl lblRockName;
        private DevExpress.XtraEditors.LabelControl lblAlias;
        private DevExpress.XtraEditors.LabelControl lblRockType;
        private DevExpress.XtraEditors.LabelControl lblInfoSource;
        private DevExpress.XtraEditors.GroupControl grpGeology;
        private DevExpress.XtraEditors.TextEdit txtGeologyDensity;
        private DevExpress.XtraEditors.TextEdit txtRMR;
        private DevExpress.XtraEditors.TextEdit txtRQD;
        private DevExpress.XtraEditors.TextEdit txtSpecificVolume;
        private DevExpress.XtraEditors.TextEdit txtJRC;
        private DevExpress.XtraEditors.SimpleButton btnRMR;
        private DevExpress.XtraEditors.SimpleButton btnRQD;
        private DevExpress.XtraEditors.SimpleButton btnJRC;
        private DevExpress.XtraEditors.LabelControl lblGeologyDensity;
        private DevExpress.XtraEditors.LabelControl lblRMR;
        private DevExpress.XtraEditors.LabelControl lblRQD;
        private DevExpress.XtraEditors.LabelControl lblSpecificDensity;
        private DevExpress.XtraEditors.LabelControl lblJRC;
        private DevExpress.XtraEditors.TextEdit txtKIntercept;
        private DevExpress.XtraEditors.TextEdit txtmSlope;
        private DevExpress.XtraEditors.GroupControl grpLocalStrengths;
        private DevExpress.XtraEditors.TextEdit txtStaticTensile;
        private DevExpress.XtraEditors.TextEdit txtStaticCompressive;
        private DevExpress.XtraEditors.TextEdit txtDynamicTensile;
        private DevExpress.XtraEditors.TextEdit txtDynamicCompressive;
        private DevExpress.XtraEditors.TextEdit txtInSituTensile;
        private DevExpress.XtraEditors.TextEdit txtInSituCompressive;
        private DevExpress.XtraEditors.LabelControl lblStaticTensile;
        private DevExpress.XtraEditors.LabelControl lblStaticCompressive;
        private DevExpress.XtraEditors.LabelControl lblDynamicTensile;
        private DevExpress.XtraEditors.LabelControl lblDynamicCompressive;
        private DevExpress.XtraEditors.LabelControl lblInSituTensile;
        private DevExpress.XtraEditors.LabelControl lblInSituCompressive;
        private DevExpress.XtraEditors.GroupControl grpDynamicChar;
        private DevExpress.XtraEditors.TextEdit txtDynamicYoungsModulus;
        private DevExpress.XtraEditors.TextEdit txtDynamicBulkModulus;
        private DevExpress.XtraEditors.TextEdit txtDynamicShearModulus;
        private DevExpress.XtraEditors.TextEdit txtDynamicPoissonsRatio;
        private DevExpress.XtraEditors.TextEdit txtFractureIndex;
        private DevExpress.XtraEditors.TextEdit txtDynamicPWaveVelocity;
        private DevExpress.XtraEditors.TextEdit txtDynamicSWaveVelocity;
        private DevExpress.XtraEditors.TextEdit txtImpedanceValue;
        private DevExpress.XtraEditors.TextEdit txtPredictedPPV;
        private DevExpress.XtraEditors.TextEdit txtStressMPa;
        private DevExpress.XtraEditors.LabelControl lblDynamicYoungsModulus;
        private DevExpress.XtraEditors.LabelControl lblDynamicBulkModulus;
        private DevExpress.XtraEditors.LabelControl lblDynamicShearModulus;
        private DevExpress.XtraEditors.LabelControl lblDynamicPoissonsRatio;
        private DevExpress.XtraEditors.LabelControl lblFractureIndex;
        private DevExpress.XtraEditors.LabelControl lblDynamicPWaveVelocity;
        private DevExpress.XtraEditors.LabelControl lblDynamicSWaveVelocity;
        private DevExpress.XtraEditors.LabelControl lblImpedanceValue;
        private DevExpress.XtraEditors.LabelControl lblPredictedPPV;
        private DevExpress.XtraEditors.LabelControl lblStressMPa;
        private DevExpress.XtraEditors.TextEdit txtWeightStrength;
        private DevExpress.XtraEditors.LabelControl lblWeightStrength;
        private DevExpress.XtraEditors.TextEdit txtBulkStrength;
        private DevExpress.XtraEditors.LabelControl lblBulkStrength;
        private DevExpress.XtraEditors.ComboBoxEdit cboSavedRecords;
        private DevExpress.XtraEditors.SimpleButton btnNewRecord;
        private DevExpress.XtraEditors.SimpleButton btnAddRecord;
        private DevExpress.XtraEditors.SimpleButton btnUpdateRecord;
        private DevExpress.XtraEditors.SimpleButton btnDeleteRecord;
        private DevExpress.XtraEditors.GroupControl grpSavedRecords;
        private DevExpress.XtraEditors.GroupControl grpEnergyDissipation;
        private DevExpress.XtraEditors.ComboBoxEdit txtExplosiveName;
        private DevExpress.XtraEditors.TextEdit txtDiameter;
        private DevExpress.XtraEditors.TextEdit txtLength;
        private DevExpress.XtraEditors.TextEdit txtLDRatio;
        private DevExpress.XtraEditors.TextEdit txtExplosiveDensity;
        private DevExpress.XtraEditors.TextEdit txtTotalQ;
        private DevExpress.XtraEditors.TextEdit txtTotalMass;
        private DevExpress.XtraEditors.TextEdit txtChargePerDelay;
        private DevExpress.XtraEditors.LabelControl lblDiameter;
        private DevExpress.XtraEditors.LabelControl lblLength;
        private DevExpress.XtraEditors.LabelControl lblLDRatio;
        private DevExpress.XtraEditors.TextEdit txtDetonationVelocity;
        private DevExpress.XtraEditors.TextEdit txtDetonationPressure;
        private DevExpress.XtraEditors.TextEdit txtGasPressure;
        private DevExpress.XtraEditors.TextEdit txtImpedanceValueEnergy;
        private DevExpress.XtraEditors.LabelControl lblExplosiveName;
        private DevExpress.XtraEditors.LabelControl lblExplosiveDensity;
        private DevExpress.XtraEditors.LabelControl lblTotalQ;
        private DevExpress.XtraEditors.LabelControl lblTotalMass;
        private DevExpress.XtraEditors.LabelControl lblChargePerDelay;
        private DevExpress.XtraEditors.LabelControl lblDetonationVelocity;
        private DevExpress.XtraEditors.LabelControl lblDetonationPressure;
        private DevExpress.XtraEditors.LabelControl lblGasPressure;
        private DevExpress.XtraEditors.LabelControl lblImpedanceValueEnergy;
        private System.Windows.Forms.Button btnHelp;
        private RockOrePropertiesDatabase.RedProgressBar progressBarSave;
        private DevExpress.XtraEditors.LabelControl label1;
        private DevExpress.XtraEditors.SimpleButton btnExporttoExcel;        private DevExpress.XtraEditors.SimpleButton btnAIRockOreType;
        private LabelControl lblmSlope;
        private LabelControl lblKIntercept;
        private LabelControl labelControl1;
        private SimpleButton btnAIExplosiveType;
        private DevExpress.XtraEditors.CheckEdit chkExplosive;
        private SimpleButton btnSave;
    }
}
