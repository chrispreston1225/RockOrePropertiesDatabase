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
            grpResults = new GroupControl();
            gridResults = new DataGridView();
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
            btnGraphScaledDistance = new SimpleButton();
            lblmSlope = new LabelControl();
            txtKIntercept = new TextEdit();
            lblWeightStrength = new LabelControl();
            lblKIntercept = new LabelControl();
            txtmSlope = new TextEdit();
            txtWeightStrength = new TextEdit();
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
            lblDynamicYoungsModulus = new LabelControl();
            lblDynamicBulkModulus = new LabelControl();
            lblDynamicShearModulus = new LabelControl();
            lblDynamicPoissonsRatio = new LabelControl();
            lblFractureIndex = new LabelControl();
            lblDynamicPWaveVelocity = new LabelControl();
            lblDynamicSWaveVelocity = new LabelControl();
            lblImpedanceValue = new LabelControl();
            lblPredictedPPV = new LabelControl();
            cboSavedRecords = new ComboBoxEdit();
            btnNewRecord = new SimpleButton();
            btnAddRecord = new SimpleButton();
            btnUpdateRecord = new SimpleButton();
            btnDeleteRecord = new SimpleButton();
            grpSavedRecords = new GroupControl();
            btnExporttoExcel = new SimpleButton();
            label1 = new LabelControl();
            txtExplosiveName = new ComboBoxEdit();
            txtExplosiveDensity = new TextEdit();
            txtDetonationVelocity = new TextEdit();
            txtImpedanceValueEnergy = new TextEdit();
            lblExplosiveName = new LabelControl();
            lblExplosiveDensity = new LabelControl();
            lblDetonationVelocity = new LabelControl();
            lblImpedanceValueEnergy = new LabelControl();
            grpEnergyDissipation = new GroupControl();
            btnAIExplosiveType = new SimpleButton();
            btnHelp = new Button();
            progressBarSave = new RedProgressBar();
            labelControl1 = new LabelControl();
            ((System.ComponentModel.ISupportInitialize)grpInput).BeginInit();
            grpInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txtDensity.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtPoissonsRatio.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtYoungsModulus.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtDistance.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grpResults).BeginInit();
            grpResults.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridResults).BeginInit();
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
            ((System.ComponentModel.ISupportInitialize)cboSavedRecords.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grpSavedRecords).BeginInit();
            grpSavedRecords.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txtExplosiveName.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtExplosiveDensity.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtDetonationVelocity.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtImpedanceValueEnergy.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grpEnergyDissipation).BeginInit();
            grpEnergyDissipation.SuspendLayout();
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
            grpInput.Location = new Point(12, 480);
            grpInput.Name = "grpInput";
            grpInput.RightToLeft = RightToLeft.No;
            grpInput.Size = new Size(418, 141);
            grpInput.TabIndex = 200;
            grpInput.Text = "Calculate Wave Velocities from Modulus";
            // 
            // txtDensity
            // 
            txtDensity.Location = new Point(150, 78);
            txtDensity.Name = "txtDensity";
            txtDensity.Properties.Appearance.BackColor = Color.FromArgb(192, 255, 255);
            txtDensity.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtDensity.Properties.Appearance.ForeColor = Color.Black;
            txtDensity.Properties.Appearance.Options.UseBackColor = true;
            txtDensity.Properties.Appearance.Options.UseFont = true;
            txtDensity.Properties.Appearance.Options.UseForeColor = true;
            txtDensity.RightToLeft = RightToLeft.No;
            txtDensity.Size = new Size(150, 20);
            txtDensity.TabIndex = 206;
            txtDensity.EditValueChanged += txtDensity_TextChanged;
            // 
            // txtPoissonsRatio
            // 
            txtPoissonsRatio.Location = new Point(150, 52);
            txtPoissonsRatio.Name = "txtPoissonsRatio";
            txtPoissonsRatio.Properties.Appearance.BackColor = Color.FromArgb(192, 255, 255);
            txtPoissonsRatio.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtPoissonsRatio.Properties.Appearance.ForeColor = Color.Black;
            txtPoissonsRatio.Properties.Appearance.Options.UseBackColor = true;
            txtPoissonsRatio.Properties.Appearance.Options.UseFont = true;
            txtPoissonsRatio.Properties.Appearance.Options.UseForeColor = true;
            txtPoissonsRatio.RightToLeft = RightToLeft.No;
            txtPoissonsRatio.Size = new Size(150, 20);
            txtPoissonsRatio.TabIndex = 204;
            txtPoissonsRatio.EditValueChanged += txtPoissonsRatio_TextChanged;
            // 
            // txtYoungsModulus
            // 
            txtYoungsModulus.Location = new Point(150, 26);
            txtYoungsModulus.Name = "txtYoungsModulus";
            txtYoungsModulus.Properties.Appearance.BackColor = Color.FromArgb(192, 255, 255);
            txtYoungsModulus.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtYoungsModulus.Properties.Appearance.ForeColor = Color.Black;
            txtYoungsModulus.Properties.Appearance.Options.UseBackColor = true;
            txtYoungsModulus.Properties.Appearance.Options.UseFont = true;
            txtYoungsModulus.Properties.Appearance.Options.UseForeColor = true;
            txtYoungsModulus.RightToLeft = RightToLeft.No;
            txtYoungsModulus.Size = new Size(150, 20);
            txtYoungsModulus.TabIndex = 202;
            txtYoungsModulus.EditValueChanged += txtYoungsModulus_TextChanged;
            // 
            // lblDensity
            // 
            lblDensity.Appearance.ForeColor = SystemColors.ControlText;
            lblDensity.Appearance.Options.UseForeColor = true;
            lblDensity.Location = new Point(43, 81);
            lblDensity.Name = "lblDensity";
            lblDensity.Size = new Size(101, 13);
            lblDensity.TabIndex = 205;
            lblDensity.Text = "Bulk Density (kg/m³):";
            // 
            // lblPoissonsRatio
            // 
            lblPoissonsRatio.Appearance.ForeColor = SystemColors.ControlText;
            lblPoissonsRatio.Appearance.Options.UseForeColor = true;
            lblPoissonsRatio.Location = new Point(70, 55);
            lblPoissonsRatio.Name = "lblPoissonsRatio";
            lblPoissonsRatio.Size = new Size(75, 13);
            lblPoissonsRatio.TabIndex = 203;
            lblPoissonsRatio.Text = "Poisson's Ratio:";
            // 
            // lblYoungsModulus
            // 
            lblYoungsModulus.Appearance.ForeColor = SystemColors.ControlText;
            lblYoungsModulus.Appearance.Options.UseForeColor = true;
            lblYoungsModulus.Location = new Point(31, 29);
            lblYoungsModulus.Name = "lblYoungsModulus";
            lblYoungsModulus.Size = new Size(113, 13);
            lblYoungsModulus.TabIndex = 201;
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
            btnCalculate.TabIndex = 209;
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
            btnClear.TabIndex = 210;
            btnClear.Text = "Clear All";
            btnClear.Click += btnClear_Click;
            // 
            // txtDistance
            // 
            txtDistance.EditValue = "1.0";
            txtDistance.Location = new Point(114, 130);
            txtDistance.Name = "txtDistance";
            txtDistance.Properties.Appearance.BackColor = Color.FromArgb(192, 255, 255);
            txtDistance.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtDistance.Properties.Appearance.ForeColor = Color.Black;
            txtDistance.Properties.Appearance.Options.UseBackColor = true;
            txtDistance.Properties.Appearance.Options.UseFont = true;
            txtDistance.Properties.Appearance.Options.UseForeColor = true;
            txtDistance.RightToLeft = RightToLeft.No;
            txtDistance.Size = new Size(55, 20);
            txtDistance.TabIndex = 208;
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
            lblDistance.Location = new Point(22, 133);
            lblDistance.Name = "lblDistance";
            lblDistance.Size = new Size(86, 13);
            lblDistance.TabIndex = 207;
            lblDistance.Text = "Set Distance  (m):";
            // 
            // grpResults
            // 
            grpResults.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpResults.Appearance.Options.UseFont = true;
            grpResults.AppearanceCaption.BorderColor = Color.Gainsboro;
            grpResults.AppearanceCaption.Options.UseBorderColor = true;
            grpResults.Controls.Add(gridResults);
            grpResults.Location = new Point(436, 627);
            grpResults.Name = "grpResults";
            grpResults.Size = new Size(419, 141);
            grpResults.TabIndex = 500;
            grpResults.Text = "Calculated Parameters";
            // 
            // gridResults
            // 
            gridResults.AllowUserToAddRows = false;
            gridResults.AllowUserToDeleteRows = false;
            gridResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.ColumnHeader;
            gridResults.BackgroundColor = Color.White;
            gridResults.BorderStyle = BorderStyle.None;
            gridResults.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridResults.ColumnHeadersVisible = false;
            gridResults.Dock = DockStyle.Fill;
            gridResults.EnableHeadersVisualStyles = false;
            gridResults.GridColor = Color.Gainsboro;
            gridResults.Location = new Point(2, 23);
            gridResults.Name = "gridResults";
            gridResults.ReadOnly = true;
            gridResults.RowHeadersVisible = false;
            gridResults.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridResults.ShowCellErrors = false;
            gridResults.ShowCellToolTips = false;
            gridResults.ShowEditingIcon = false;
            gridResults.ShowRowErrors = false;
            gridResults.Size = new Size(415, 116);
            gridResults.TabIndex = 60;
            gridResults.CellContentClick += gridResults_CellContentClick;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Tahoma", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.DarkBlue;
            lblTitle.Location = new Point(222, 20);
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
            pictureBox1.Location = new Point(12, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(103, 38);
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
            grpVelocityInput.Location = new Point(12, 627);
            grpVelocityInput.Name = "grpVelocityInput";
            grpVelocityInput.Size = new Size(418, 141);
            grpVelocityInput.TabIndex = 300;
            grpVelocityInput.Text = "Calculate Modulus from Wave Velocities";
            // 
            // txtVelocityDensity
            // 
            txtVelocityDensity.Location = new Point(150, 78);
            txtVelocityDensity.Name = "txtVelocityDensity";
            txtVelocityDensity.Properties.Appearance.BackColor = Color.FromArgb(192, 255, 255);
            txtVelocityDensity.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtVelocityDensity.Properties.Appearance.ForeColor = Color.Black;
            txtVelocityDensity.Properties.Appearance.Options.UseBackColor = true;
            txtVelocityDensity.Properties.Appearance.Options.UseFont = true;
            txtVelocityDensity.Properties.Appearance.Options.UseForeColor = true;
            txtVelocityDensity.Size = new Size(150, 20);
            txtVelocityDensity.TabIndex = 306;
            txtVelocityDensity.EditValueChanged += txtVelocityDensity_TextChanged;
            txtVelocityDensity.Validating += txtVelocityDensity_Validating;
            // 
            // txtSWaveVelocity
            // 
            txtSWaveVelocity.Location = new Point(150, 52);
            txtSWaveVelocity.Name = "txtSWaveVelocity";
            txtSWaveVelocity.Properties.Appearance.BackColor = Color.FromArgb(192, 255, 255);
            txtSWaveVelocity.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtSWaveVelocity.Properties.Appearance.ForeColor = Color.Black;
            txtSWaveVelocity.Properties.Appearance.Options.UseBackColor = true;
            txtSWaveVelocity.Properties.Appearance.Options.UseFont = true;
            txtSWaveVelocity.Properties.Appearance.Options.UseForeColor = true;
            txtSWaveVelocity.Size = new Size(150, 20);
            txtSWaveVelocity.TabIndex = 304;
            txtSWaveVelocity.EditValueChanged += txtSWaveVelocity_TextChanged;
            // 
            // txtPWaveVelocity
            // 
            txtPWaveVelocity.Location = new Point(150, 26);
            txtPWaveVelocity.Name = "txtPWaveVelocity";
            txtPWaveVelocity.Properties.Appearance.BackColor = Color.FromArgb(192, 255, 255);
            txtPWaveVelocity.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtPWaveVelocity.Properties.Appearance.ForeColor = Color.Black;
            txtPWaveVelocity.Properties.Appearance.Options.UseBackColor = true;
            txtPWaveVelocity.Properties.Appearance.Options.UseFont = true;
            txtPWaveVelocity.Properties.Appearance.Options.UseForeColor = true;
            txtPWaveVelocity.Size = new Size(150, 20);
            txtPWaveVelocity.TabIndex = 302;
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
            btnClearVelocity.TabIndex = 310;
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
            btnCalculateFromVelocity.TabIndex = 309;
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
            lblVelocityDensity.TabIndex = 305;
            lblVelocityDensity.Text = "Bulk Density (kg/m³):";
            // 
            // lblSWaveVelocity
            // 
            lblSWaveVelocity.Appearance.ForeColor = SystemColors.ControlText;
            lblSWaveVelocity.Appearance.Options.UseForeColor = true;
            lblSWaveVelocity.Location = new Point(34, 55);
            lblSWaveVelocity.Name = "lblSWaveVelocity";
            lblSWaveVelocity.Size = new Size(110, 13);
            lblSWaveVelocity.TabIndex = 303;
            lblSWaveVelocity.Text = "S-Wave Velocity (m/s):";
            // 
            // lblPWaveVelocity
            // 
            lblPWaveVelocity.Appearance.ForeColor = SystemColors.ControlText;
            lblPWaveVelocity.Appearance.Options.UseForeColor = true;
            lblPWaveVelocity.Location = new Point(34, 29);
            lblPWaveVelocity.Name = "lblPWaveVelocity";
            lblPWaveVelocity.Size = new Size(110, 13);
            lblPWaveVelocity.TabIndex = 301;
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
            grpRockInfo.Location = new Point(12, 56);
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
            btnAIRockOreType.TabIndex = 24;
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
            txtAlias.Location = new Point(150, 52);
            txtAlias.Name = "txtAlias";
            txtAlias.Properties.Appearance.BackColor = Color.White;
            txtAlias.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtAlias.Properties.Appearance.Options.UseBackColor = true;
            txtAlias.Properties.Appearance.Options.UseFont = true;
            txtAlias.Properties.CharacterCasing = CharacterCasing.Upper;
            txtAlias.Size = new Size(230, 20);
            txtAlias.TabIndex = 5;
            // 
            // txtRockType
            // 
            txtRockType.Location = new Point(150, 78);
            txtRockType.Name = "txtRockType";
            txtRockType.Properties.Appearance.BackColor = Color.White;
            txtRockType.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtRockType.Properties.Appearance.Options.UseBackColor = true;
            txtRockType.Properties.Appearance.Options.UseFont = true;
            txtRockType.Properties.CharacterCasing = CharacterCasing.Upper;
            txtRockType.Size = new Size(230, 20);
            txtRockType.TabIndex = 7;
            // 
            // txtInfoSource
            // 
            txtInfoSource.Location = new Point(150, 104);
            txtInfoSource.Name = "txtInfoSource";
            txtInfoSource.Properties.Appearance.BackColor = Color.White;
            txtInfoSource.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtInfoSource.Properties.Appearance.Options.UseBackColor = true;
            txtInfoSource.Properties.Appearance.Options.UseFont = true;
            txtInfoSource.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton() });
            txtInfoSource.Properties.CharacterCasing = CharacterCasing.Upper;
            txtInfoSource.Size = new Size(230, 20);
            txtInfoSource.TabIndex = 9;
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
            lblAlias.Location = new Point(87, 55);
            lblAlias.Name = "lblAlias";
            lblAlias.Size = new Size(57, 13);
            lblAlias.TabIndex = 4;
            lblAlias.Text = "Other Alias:";
            // 
            // lblRockType
            // 
            lblRockType.Location = new Point(68, 82);
            lblRockType.Name = "lblRockType";
            lblRockType.Size = new Size(76, 13);
            lblRockType.TabIndex = 6;
            lblRockType.Text = "Rock/Ore Type:";
            // 
            // lblInfoSource
            // 
            lblInfoSource.Location = new Point(120, 107);
            lblInfoSource.Name = "lblInfoSource";
            lblInfoSource.Size = new Size(23, 13);
            lblInfoSource.TabIndex = 8;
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
            grpGeology.Location = new Point(12, 195);
            grpGeology.Name = "grpGeology";
            grpGeology.Size = new Size(418, 108);
            grpGeology.TabIndex = 10;
            grpGeology.Text = "Geology and Structure";
            // 
            // txtGeologyDensity
            // 
            txtGeologyDensity.Location = new Point(150, 26);
            txtGeologyDensity.Name = "txtGeologyDensity";
            txtGeologyDensity.Properties.Appearance.BackColor = Color.FromArgb(192, 255, 255);
            txtGeologyDensity.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtGeologyDensity.Properties.Appearance.Options.UseBackColor = true;
            txtGeologyDensity.Properties.Appearance.Options.UseFont = true;
            txtGeologyDensity.RightToLeft = RightToLeft.No;
            txtGeologyDensity.Size = new Size(150, 20);
            txtGeologyDensity.TabIndex = 12;
            txtGeologyDensity.EditValueChanged += txtGeologyDensity_TextChanged;
            txtGeologyDensity.Validating += txtGeologyDensity_Validating;
            // 
            // txtRMR
            // 
            txtRMR.Location = new Point(68, 79);
            txtRMR.Name = "txtRMR";
            txtRMR.Properties.Appearance.BackColor = Color.FromArgb(192, 255, 255);
            txtRMR.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtRMR.Properties.Appearance.Options.UseBackColor = true;
            txtRMR.Properties.Appearance.Options.UseFont = true;
            txtRMR.Size = new Size(55, 20);
            txtRMR.TabIndex = 18;
            txtRMR.EditValueChanged += txtRMR_TextChanged;
            // 
            // txtRQD
            // 
            txtRQD.Location = new Point(188, 78);
            txtRQD.Name = "txtRQD";
            txtRQD.Properties.Appearance.BackColor = Color.FromArgb(192, 255, 255);
            txtRQD.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtRQD.Properties.Appearance.Options.UseBackColor = true;
            txtRQD.Properties.Appearance.Options.UseFont = true;
            txtRQD.Size = new Size(55, 20);
            txtRQD.TabIndex = 20;
            txtRQD.EditValueChanged += txtRQD_TextChanged;
            // 
            // txtSpecificVolume
            // 
            txtSpecificVolume.Location = new Point(150, 52);
            txtSpecificVolume.Name = "txtSpecificVolume";
            txtSpecificVolume.Properties.Appearance.BackColor = Color.FromArgb(192, 255, 255);
            txtSpecificVolume.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtSpecificVolume.Properties.Appearance.Options.UseBackColor = true;
            txtSpecificVolume.Properties.Appearance.Options.UseFont = true;
            txtSpecificVolume.Properties.ReadOnly = true;
            txtSpecificVolume.Size = new Size(150, 20);
            txtSpecificVolume.TabIndex = 14;
            // 
            // txtJRC
            // 
            txtJRC.Location = new Point(305, 78);
            txtJRC.Name = "txtJRC";
            txtJRC.Properties.Appearance.BackColor = Color.FromArgb(192, 255, 255);
            txtJRC.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtJRC.Properties.Appearance.Options.UseBackColor = true;
            txtJRC.Properties.Appearance.Options.UseFont = true;
            txtJRC.Size = new Size(55, 20);
            txtJRC.TabIndex = 22;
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
            btnRMR.TabIndex = 19;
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
            btnRQD.TabIndex = 21;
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
            btnJRC.TabIndex = 23;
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
            lblRMR.TabIndex = 17;
            lblRMR.Text = "RMR:";
            // 
            // lblRQD
            // 
            lblRQD.Location = new Point(157, 82);
            lblRQD.Name = "lblRQD";
            lblRQD.Size = new Size(26, 13);
            lblRQD.TabIndex = 19;
            lblRQD.Text = "RQD:";
            // 
            // lblSpecificDensity
            // 
            lblSpecificDensity.Location = new Point(26, 55);
            lblSpecificDensity.Name = "lblSpecificDensity";
            lblSpecificDensity.Size = new Size(119, 13);
            lblSpecificDensity.TabIndex = 13;
            lblSpecificDensity.Text = "Specific Volume (mL/gm):";
            // 
            // lblJRC
            // 
            lblJRC.Location = new Point(276, 82);
            lblJRC.Name = "lblJRC";
            lblJRC.Size = new Size(23, 13);
            lblJRC.TabIndex = 21;
            lblJRC.Text = "JRC:";
            // 
            // btnGraphScaledDistance
            // 
            btnGraphScaledDistance.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGraphScaledDistance.Appearance.ForeColor = Color.Black;
            btnGraphScaledDistance.Appearance.Options.UseFont = true;
            btnGraphScaledDistance.Appearance.Options.UseForeColor = true;
            btnGraphScaledDistance.Location = new Point(203, 130);
            btnGraphScaledDistance.Name = "btnGraphScaledDistance";
            btnGraphScaledDistance.Size = new Size(177, 20);
            btnGraphScaledDistance.TabIndex = 27;
            btnGraphScaledDistance.Text = "Plot Graph";
            btnGraphScaledDistance.Click += btnGraphScaledDistance_Click;
            // 
            // lblmSlope
            // 
            lblmSlope.Location = new Point(238, 107);
            lblmSlope.Name = "lblmSlope";
            lblmSlope.Size = new Size(81, 13);
            lblmSlope.TabIndex = 28;
            lblmSlope.Text = "Graph Slope (m):";
            // 
            // txtKIntercept
            // 
            txtKIntercept.Location = new Point(114, 104);
            txtKIntercept.Name = "txtKIntercept";
            txtKIntercept.Properties.Appearance.BackColor = Color.FromArgb(192, 255, 255);
            txtKIntercept.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtKIntercept.Properties.Appearance.Options.UseBackColor = true;
            txtKIntercept.Properties.Appearance.Options.UseFont = true;
            txtKIntercept.Size = new Size(55, 20);
            txtKIntercept.TabIndex = 25;
            txtKIntercept.ToolTip = "k (Intercept)";
            txtKIntercept.EditValueChanged += txtKIntercept_TextChanged;
            // 
            // lblWeightStrength
            // 
            lblWeightStrength.Location = new Point(233, 56);
            lblWeightStrength.Name = "lblWeightStrength";
            lblWeightStrength.Size = new Size(86, 13);
            lblWeightStrength.TabIndex = 29;
            lblWeightStrength.Text = "Energy - WS (%):";
            // 
            // lblKIntercept
            // 
            lblKIntercept.Location = new Point(10, 107);
            lblKIntercept.Name = "lblKIntercept";
            lblKIntercept.Size = new Size(98, 13);
            lblKIntercept.TabIndex = 27;
            lblKIntercept.Text = "Graph Intercept (K):";
            // 
            // txtmSlope
            // 
            txtmSlope.Location = new Point(325, 104);
            txtmSlope.Name = "txtmSlope";
            txtmSlope.Properties.Appearance.BackColor = Color.FromArgb(192, 255, 255);
            txtmSlope.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtmSlope.Properties.Appearance.Options.UseBackColor = true;
            txtmSlope.Properties.Appearance.Options.UseFont = true;
            txtmSlope.Size = new Size(55, 20);
            txtmSlope.TabIndex = 26;
            txtmSlope.ToolTip = "m (Slope)";
            txtmSlope.EditValueChanged += txtmSlope_TextChanged;
            // 
            // txtWeightStrength
            // 
            txtWeightStrength.Location = new Point(325, 52);
            txtWeightStrength.Name = "txtWeightStrength";
            txtWeightStrength.Properties.Appearance.BackColor = Color.LightYellow;
            txtWeightStrength.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtWeightStrength.Properties.Appearance.Options.UseBackColor = true;
            txtWeightStrength.Properties.Appearance.Options.UseFont = true;
            txtWeightStrength.Size = new Size(55, 20);
            txtWeightStrength.TabIndex = 30;
            txtWeightStrength.EditValueChanged += txtWeightStrength_TextChanged;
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
            grpLocalStrengths.Location = new Point(437, 327);
            grpLocalStrengths.Name = "grpLocalStrengths";
            grpLocalStrengths.Size = new Size(419, 185);
            grpLocalStrengths.TabIndex = 38;
            grpLocalStrengths.Text = "Local Strength Values";
            // 
            // txtStaticTensile
            // 
            txtStaticTensile.Location = new Point(230, 26);
            txtStaticTensile.Name = "txtStaticTensile";
            txtStaticTensile.Properties.Appearance.BackColor = Color.LightYellow;
            txtStaticTensile.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtStaticTensile.Properties.Appearance.Options.UseBackColor = true;
            txtStaticTensile.Properties.Appearance.Options.UseFont = true;
            txtStaticTensile.Size = new Size(150, 20);
            txtStaticTensile.TabIndex = 40;
            txtStaticTensile.EditValueChanged += txtStaticTensile_TextChanged;
            // 
            // txtStaticCompressive
            // 
            txtStaticCompressive.Location = new Point(230, 52);
            txtStaticCompressive.Name = "txtStaticCompressive";
            txtStaticCompressive.Properties.Appearance.BackColor = Color.LightYellow;
            txtStaticCompressive.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtStaticCompressive.Properties.Appearance.Options.UseBackColor = true;
            txtStaticCompressive.Properties.Appearance.Options.UseFont = true;
            txtStaticCompressive.Size = new Size(150, 20);
            txtStaticCompressive.TabIndex = 42;
            txtStaticCompressive.EditValueChanged += txtStaticCompressive_TextChanged;
            // 
            // txtDynamicTensile
            // 
            txtDynamicTensile.Location = new Point(230, 78);
            txtDynamicTensile.Name = "txtDynamicTensile";
            txtDynamicTensile.Properties.Appearance.BackColor = Color.LightYellow;
            txtDynamicTensile.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtDynamicTensile.Properties.Appearance.Options.UseBackColor = true;
            txtDynamicTensile.Properties.Appearance.Options.UseFont = true;
            txtDynamicTensile.Properties.ReadOnly = true;
            txtDynamicTensile.Size = new Size(150, 20);
            txtDynamicTensile.TabIndex = 44;
            // 
            // txtDynamicCompressive
            // 
            txtDynamicCompressive.Location = new Point(230, 104);
            txtDynamicCompressive.Name = "txtDynamicCompressive";
            txtDynamicCompressive.Properties.Appearance.BackColor = Color.LightYellow;
            txtDynamicCompressive.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtDynamicCompressive.Properties.Appearance.Options.UseBackColor = true;
            txtDynamicCompressive.Properties.Appearance.Options.UseFont = true;
            txtDynamicCompressive.Properties.ReadOnly = true;
            txtDynamicCompressive.Size = new Size(150, 20);
            txtDynamicCompressive.TabIndex = 46;
            // 
            // txtInSituTensile
            // 
            txtInSituTensile.Location = new Point(230, 130);
            txtInSituTensile.Name = "txtInSituTensile";
            txtInSituTensile.Properties.Appearance.BackColor = Color.LightYellow;
            txtInSituTensile.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtInSituTensile.Properties.Appearance.Options.UseBackColor = true;
            txtInSituTensile.Properties.Appearance.Options.UseFont = true;
            txtInSituTensile.Size = new Size(150, 20);
            txtInSituTensile.TabIndex = 48;
            txtInSituTensile.EditValueChanged += txtInSituTensile_TextChanged;
            // 
            // txtInSituCompressive
            // 
            txtInSituCompressive.Location = new Point(230, 156);
            txtInSituCompressive.Name = "txtInSituCompressive";
            txtInSituCompressive.Properties.Appearance.BackColor = Color.LightYellow;
            txtInSituCompressive.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtInSituCompressive.Properties.Appearance.Options.UseBackColor = true;
            txtInSituCompressive.Properties.Appearance.Options.UseFont = true;
            txtInSituCompressive.Properties.CharacterCasing = CharacterCasing.Upper;
            txtInSituCompressive.Size = new Size(150, 20);
            txtInSituCompressive.TabIndex = 50;
            txtInSituCompressive.EditValueChanged += txtInSituCompressive_TextChanged;
            // 
            // lblStaticTensile
            // 
            lblStaticTensile.Location = new Point(52, 31);
            lblStaticTensile.Name = "lblStaticTensile";
            lblStaticTensile.Size = new Size(172, 13);
            lblStaticTensile.TabIndex = 39;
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
            lblStaticCompressive.TabIndex = 41;
            lblStaticCompressive.Text = "Static Compressive Strength - UCS (MPa):";
            // 
            // lblDynamicTensile
            // 
            lblDynamicTensile.Location = new Point(68, 81);
            lblDynamicTensile.Name = "lblDynamicTensile";
            lblDynamicTensile.Size = new Size(156, 13);
            lblDynamicTensile.TabIndex = 43;
            lblDynamicTensile.Text = "Dynamic Tensile Strength (MPa):";
            // 
            // lblDynamicCompressive
            // 
            lblDynamicCompressive.Location = new Point(40, 107);
            lblDynamicCompressive.Name = "lblDynamicCompressive";
            lblDynamicCompressive.Size = new Size(184, 13);
            lblDynamicCompressive.TabIndex = 45;
            lblDynamicCompressive.Text = "Dynamic Compressive Strength (MPa):";
            // 
            // lblInSituTensile
            // 
            lblInSituTensile.Location = new Point(76, 133);
            lblInSituTensile.Name = "lblInSituTensile";
            lblInSituTensile.Size = new Size(148, 13);
            lblInSituTensile.TabIndex = 47;
            lblInSituTensile.Text = "In-Situ Tensile Strength (MPa):";
            // 
            // lblInSituCompressive
            // 
            lblInSituCompressive.Location = new Point(48, 159);
            lblInSituCompressive.Name = "lblInSituCompressive";
            lblInSituCompressive.Size = new Size(176, 13);
            lblInSituCompressive.TabIndex = 49;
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
            grpDynamicChar.Controls.Add(lblDynamicYoungsModulus);
            grpDynamicChar.Controls.Add(lblDynamicBulkModulus);
            grpDynamicChar.Controls.Add(lblDynamicShearModulus);
            grpDynamicChar.Controls.Add(lblDynamicPoissonsRatio);
            grpDynamicChar.Controls.Add(lblFractureIndex);
            grpDynamicChar.Controls.Add(lblDynamicPWaveVelocity);
            grpDynamicChar.Controls.Add(lblDynamicSWaveVelocity);
            grpDynamicChar.Controls.Add(lblImpedanceValue);
            grpDynamicChar.Controls.Add(lblPredictedPPV);
            grpDynamicChar.Location = new Point(436, 56);
            grpDynamicChar.Name = "grpDynamicChar";
            grpDynamicChar.Size = new Size(419, 265);
            grpDynamicChar.TabIndex = 23;
            grpDynamicChar.Text = "Dynamic Characteristics";
            // 
            // txtDynamicYoungsModulus
            // 
            txtDynamicYoungsModulus.Location = new Point(230, 26);
            txtDynamicYoungsModulus.Name = "txtDynamicYoungsModulus";
            txtDynamicYoungsModulus.Properties.Appearance.BackColor = Color.LightYellow;
            txtDynamicYoungsModulus.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtDynamicYoungsModulus.Properties.Appearance.Options.UseBackColor = true;
            txtDynamicYoungsModulus.Properties.Appearance.Options.UseFont = true;
            txtDynamicYoungsModulus.Size = new Size(150, 20);
            txtDynamicYoungsModulus.TabIndex = 25;
            txtDynamicYoungsModulus.EditValueChanged += txtDynamicYoungsModulus_TextChanged;
            // 
            // txtDynamicBulkModulus
            // 
            txtDynamicBulkModulus.Location = new Point(230, 52);
            txtDynamicBulkModulus.Name = "txtDynamicBulkModulus";
            txtDynamicBulkModulus.Properties.Appearance.BackColor = Color.LightYellow;
            txtDynamicBulkModulus.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtDynamicBulkModulus.Properties.Appearance.Options.UseBackColor = true;
            txtDynamicBulkModulus.Properties.Appearance.Options.UseFont = true;
            txtDynamicBulkModulus.Size = new Size(150, 20);
            txtDynamicBulkModulus.TabIndex = 27;
            txtDynamicBulkModulus.EditValueChanged += txtDynamicBulkModulus_TextChanged;
            // 
            // txtDynamicShearModulus
            // 
            txtDynamicShearModulus.Location = new Point(230, 78);
            txtDynamicShearModulus.Name = "txtDynamicShearModulus";
            txtDynamicShearModulus.Properties.Appearance.BackColor = Color.LightYellow;
            txtDynamicShearModulus.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtDynamicShearModulus.Properties.Appearance.Options.UseBackColor = true;
            txtDynamicShearModulus.Properties.Appearance.Options.UseFont = true;
            txtDynamicShearModulus.Size = new Size(150, 20);
            txtDynamicShearModulus.TabIndex = 29;
            txtDynamicShearModulus.EditValueChanged += txtDynamicShearModulus_TextChanged;
            // 
            // txtDynamicPoissonsRatio
            // 
            txtDynamicPoissonsRatio.Location = new Point(230, 104);
            txtDynamicPoissonsRatio.Name = "txtDynamicPoissonsRatio";
            txtDynamicPoissonsRatio.Properties.Appearance.BackColor = Color.LightYellow;
            txtDynamicPoissonsRatio.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtDynamicPoissonsRatio.Properties.Appearance.Options.UseBackColor = true;
            txtDynamicPoissonsRatio.Properties.Appearance.Options.UseFont = true;
            txtDynamicPoissonsRatio.Size = new Size(150, 20);
            txtDynamicPoissonsRatio.TabIndex = 31;
            txtDynamicPoissonsRatio.EditValueChanged += txtDynamicPoissonsRatio_TextChanged;
            // 
            // txtFractureIndex
            // 
            txtFractureIndex.Location = new Point(230, 130);
            txtFractureIndex.Name = "txtFractureIndex";
            txtFractureIndex.Properties.Appearance.BackColor = Color.LightYellow;
            txtFractureIndex.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtFractureIndex.Properties.Appearance.Options.UseBackColor = true;
            txtFractureIndex.Properties.Appearance.Options.UseFont = true;
            txtFractureIndex.Size = new Size(150, 20);
            txtFractureIndex.TabIndex = 33;
            txtFractureIndex.EditValueChanged += txtFractureIndex_TextChanged;
            // 
            // txtDynamicPWaveVelocity
            // 
            txtDynamicPWaveVelocity.Location = new Point(230, 156);
            txtDynamicPWaveVelocity.Name = "txtDynamicPWaveVelocity";
            txtDynamicPWaveVelocity.Properties.Appearance.BackColor = Color.LightYellow;
            txtDynamicPWaveVelocity.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtDynamicPWaveVelocity.Properties.Appearance.Options.UseBackColor = true;
            txtDynamicPWaveVelocity.Properties.Appearance.Options.UseFont = true;
            txtDynamicPWaveVelocity.Properties.ReadOnly = true;
            txtDynamicPWaveVelocity.Size = new Size(150, 20);
            txtDynamicPWaveVelocity.TabIndex = 35;
            txtDynamicPWaveVelocity.TabStop = false;
            // 
            // txtDynamicSWaveVelocity
            // 
            txtDynamicSWaveVelocity.Location = new Point(230, 182);
            txtDynamicSWaveVelocity.Name = "txtDynamicSWaveVelocity";
            txtDynamicSWaveVelocity.Properties.Appearance.BackColor = Color.LightYellow;
            txtDynamicSWaveVelocity.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtDynamicSWaveVelocity.Properties.Appearance.Options.UseBackColor = true;
            txtDynamicSWaveVelocity.Properties.Appearance.Options.UseFont = true;
            txtDynamicSWaveVelocity.Properties.ReadOnly = true;
            txtDynamicSWaveVelocity.Size = new Size(150, 20);
            txtDynamicSWaveVelocity.TabIndex = 37;
            txtDynamicSWaveVelocity.TabStop = false;
            // 
            // txtImpedanceValue
            // 
            txtImpedanceValue.Location = new Point(230, 208);
            txtImpedanceValue.Name = "txtImpedanceValue";
            txtImpedanceValue.Properties.Appearance.BackColor = Color.LightYellow;
            txtImpedanceValue.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtImpedanceValue.Properties.Appearance.Options.UseBackColor = true;
            txtImpedanceValue.Properties.Appearance.Options.UseFont = true;
            txtImpedanceValue.Properties.ReadOnly = true;
            txtImpedanceValue.Size = new Size(150, 20);
            txtImpedanceValue.TabIndex = 38;
            txtImpedanceValue.TabStop = false;
            // 
            // txtPredictedPPV
            // 
            txtPredictedPPV.Location = new Point(231, 234);
            txtPredictedPPV.Name = "txtPredictedPPV";
            txtPredictedPPV.Properties.Appearance.BackColor = Color.LightYellow;
            txtPredictedPPV.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtPredictedPPV.Properties.Appearance.Options.UseBackColor = true;
            txtPredictedPPV.Properties.Appearance.Options.UseFont = true;
            txtPredictedPPV.Size = new Size(150, 20);
            txtPredictedPPV.TabIndex = 39;
            // 
            // lblDynamicYoungsModulus
            // 
            lblDynamicYoungsModulus.Location = new Point(111, 29);
            lblDynamicYoungsModulus.Name = "lblDynamicYoungsModulus";
            lblDynamicYoungsModulus.Size = new Size(113, 13);
            lblDynamicYoungsModulus.TabIndex = 24;
            lblDynamicYoungsModulus.Text = "Young's Modulus (GPa):";
            // 
            // lblDynamicBulkModulus
            // 
            lblDynamicBulkModulus.Location = new Point(129, 55);
            lblDynamicBulkModulus.Name = "lblDynamicBulkModulus";
            lblDynamicBulkModulus.Size = new Size(95, 13);
            lblDynamicBulkModulus.TabIndex = 26;
            lblDynamicBulkModulus.Text = "Bulk Modulus (GPa):";
            // 
            // lblDynamicShearModulus
            // 
            lblDynamicShearModulus.Location = new Point(120, 82);
            lblDynamicShearModulus.Name = "lblDynamicShearModulus";
            lblDynamicShearModulus.Size = new Size(104, 13);
            lblDynamicShearModulus.TabIndex = 28;
            lblDynamicShearModulus.Text = "Shear Modulus (GPa):";
            // 
            // lblDynamicPoissonsRatio
            // 
            lblDynamicPoissonsRatio.Location = new Point(149, 107);
            lblDynamicPoissonsRatio.Name = "lblDynamicPoissonsRatio";
            lblDynamicPoissonsRatio.Size = new Size(75, 13);
            lblDynamicPoissonsRatio.TabIndex = 30;
            lblDynamicPoissonsRatio.Text = "Poisson's Ratio:";
            // 
            // lblFractureIndex
            // 
            lblFractureIndex.Location = new Point(148, 133);
            lblFractureIndex.Name = "lblFractureIndex";
            lblFractureIndex.Size = new Size(76, 13);
            lblFractureIndex.TabIndex = 32;
            lblFractureIndex.Text = "Fracture Index:";
            // 
            // lblDynamicPWaveVelocity
            // 
            lblDynamicPWaveVelocity.Location = new Point(114, 159);
            lblDynamicPWaveVelocity.Name = "lblDynamicPWaveVelocity";
            lblDynamicPWaveVelocity.Size = new Size(110, 13);
            lblDynamicPWaveVelocity.TabIndex = 34;
            lblDynamicPWaveVelocity.Text = "P-Wave Velocity (m/s):";
            // 
            // lblDynamicSWaveVelocity
            // 
            lblDynamicSWaveVelocity.Location = new Point(114, 185);
            lblDynamicSWaveVelocity.Name = "lblDynamicSWaveVelocity";
            lblDynamicSWaveVelocity.Size = new Size(110, 13);
            lblDynamicSWaveVelocity.TabIndex = 36;
            lblDynamicSWaveVelocity.Text = "S-Wave Velocity (m/s):";
            // 
            // lblImpedanceValue
            // 
            lblImpedanceValue.Location = new Point(85, 211);
            lblImpedanceValue.Name = "lblImpedanceValue";
            lblImpedanceValue.Size = new Size(139, 13);
            lblImpedanceValue.TabIndex = 38;
            lblImpedanceValue.Text = "Impedance Value (MN·s/m³):";
            // 
            // lblPredictedPPV
            // 
            lblPredictedPPV.Location = new Point(43, 237);
            lblPredictedPPV.Name = "lblPredictedPPV";
            lblPredictedPPV.Size = new Size(182, 13);
            lblPredictedPPV.TabIndex = 39;
            lblPredictedPPV.Text = "Predicted PPV at Set Distance (mm/s):";
            // 
            // cboSavedRecords
            // 
            cboSavedRecords.Location = new Point(8, 44);
            cboSavedRecords.Name = "cboSavedRecords";
            cboSavedRecords.Properties.Appearance.BackColor = Color.FromArgb(192, 255, 255);
            cboSavedRecords.Properties.Appearance.Font = new Font("Tahoma", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboSavedRecords.Properties.Appearance.ForeColor = Color.Black;
            cboSavedRecords.Properties.Appearance.Options.UseBackColor = true;
            cboSavedRecords.Properties.Appearance.Options.UseFont = true;
            cboSavedRecords.Properties.Appearance.Options.UseForeColor = true;
            cboSavedRecords.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cboSavedRecords.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            cboSavedRecords.Size = new Size(304, 20);
            cboSavedRecords.TabIndex = 54;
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
            btnNewRecord.TabIndex = 3;
            btnNewRecord.Text = "&New";
            btnNewRecord.Click += btnNewRecord_Click;
            // 
            // btnAddRecord
            // 
            btnAddRecord.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddRecord.Appearance.ForeColor = Color.Black;
            btnAddRecord.Appearance.Options.UseFont = true;
            btnAddRecord.Appearance.Options.UseForeColor = true;
            btnAddRecord.Location = new Point(318, 44);
            btnAddRecord.Name = "btnAddRecord";
            btnAddRecord.Size = new Size(62, 20);
            btnAddRecord.TabIndex = 4;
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
            btnUpdateRecord.TabIndex = 5;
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
            btnDeleteRecord.TabIndex = 5;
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
            grpSavedRecords.Controls.Add(btnExporttoExcel);
            grpSavedRecords.Controls.Add(label1);
            grpSavedRecords.Controls.Add(cboSavedRecords);
            grpSavedRecords.Controls.Add(btnNewRecord);
            grpSavedRecords.Controls.Add(btnAddRecord);
            grpSavedRecords.Controls.Add(btnUpdateRecord);
            grpSavedRecords.Controls.Add(btnDeleteRecord);
            grpSavedRecords.Location = new Point(436, 518);
            grpSavedRecords.Name = "grpSavedRecords";
            grpSavedRecords.Size = new Size(420, 103);
            grpSavedRecords.TabIndex = 53;
            grpSavedRecords.Text = "Save All Fields";
            grpSavedRecords.Paint += grpSavedRecords_Paint;
            // 
            // btnExporttoExcel
            // 
            btnExporttoExcel.Appearance.Font = new Font("Tahoma", 8F, FontStyle.Bold);
            btnExporttoExcel.Appearance.ForeColor = Color.Black;
            btnExporttoExcel.Appearance.Options.UseFont = true;
            btnExporttoExcel.Appearance.Options.UseForeColor = true;
            btnExporttoExcel.Location = new Point(256, 70);
            btnExporttoExcel.Name = "btnExporttoExcel";
            btnExporttoExcel.Size = new Size(124, 20);
            btnExporttoExcel.TabIndex = 505;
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
            label1.TabIndex = 8;
            label1.Text = "Database Name:";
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
            txtExplosiveName.TabIndex = 510;
            txtExplosiveName.EditValueChanged += txtExplosiveName_TextChanged;
            // 
            // txtExplosiveDensity
            // 
            txtExplosiveDensity.Location = new Point(114, 52);
            txtExplosiveDensity.Name = "txtExplosiveDensity";
            txtExplosiveDensity.Properties.Appearance.BackColor = Color.LightYellow;
            txtExplosiveDensity.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtExplosiveDensity.Properties.Appearance.Options.UseBackColor = true;
            txtExplosiveDensity.Properties.Appearance.Options.UseFont = true;
            txtExplosiveDensity.Size = new Size(55, 20);
            txtExplosiveDensity.TabIndex = 512;
            txtExplosiveDensity.EditValueChanged += txtExplosiveDensity_TextChanged;
            // 
            // txtDetonationVelocity
            // 
            txtDetonationVelocity.Location = new Point(114, 78);
            txtDetonationVelocity.Name = "txtDetonationVelocity";
            txtDetonationVelocity.Properties.Appearance.BackColor = Color.LightYellow;
            txtDetonationVelocity.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtDetonationVelocity.Properties.Appearance.Options.UseBackColor = true;
            txtDetonationVelocity.Properties.Appearance.Options.UseFont = true;
            txtDetonationVelocity.Size = new Size(55, 20);
            txtDetonationVelocity.TabIndex = 513;
            txtDetonationVelocity.EditValueChanged += txtDetonationVelocity_TextChanged;
            // 
            // txtImpedanceValueEnergy
            // 
            txtImpedanceValueEnergy.Location = new Point(325, 78);
            txtImpedanceValueEnergy.Name = "txtImpedanceValueEnergy";
            txtImpedanceValueEnergy.Properties.Appearance.BackColor = Color.LightYellow;
            txtImpedanceValueEnergy.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtImpedanceValueEnergy.Properties.Appearance.Options.UseBackColor = true;
            txtImpedanceValueEnergy.Properties.Appearance.Options.UseFont = true;
            txtImpedanceValueEnergy.Properties.ReadOnly = true;
            txtImpedanceValueEnergy.Size = new Size(55, 20);
            txtImpedanceValueEnergy.TabIndex = 515;
            txtImpedanceValueEnergy.TabStop = false;
            // 
            // lblExplosiveName
            // 
            lblExplosiveName.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);
            lblExplosiveName.Appearance.Options.UseFont = true;
            lblExplosiveName.Location = new Point(17, 29);
            lblExplosiveName.Name = "lblExplosiveName";
            lblExplosiveName.Size = new Size(91, 13);
            lblExplosiveName.TabIndex = 509;
            lblExplosiveName.Text = "Explosive Name:";
            // 
            // lblExplosiveDensity
            // 
            lblExplosiveDensity.Location = new Point(26, 56);
            lblExplosiveDensity.Name = "lblExplosiveDensity";
            lblExplosiveDensity.Size = new Size(82, 13);
            lblExplosiveDensity.TabIndex = 511;
            lblExplosiveDensity.Text = "Density (gm/mL):";
            // 
            // lblDetonationVelocity
            // 
            lblDetonationVelocity.Location = new Point(39, 81);
            lblDetonationVelocity.Name = "lblDetonationVelocity";
            lblDetonationVelocity.Size = new Size(69, 13);
            lblDetonationVelocity.TabIndex = 514;
            lblDetonationVelocity.Text = "Velocity (m/s):";
            // 
            // lblImpedanceValueEnergy
            // 
            lblImpedanceValueEnergy.Appearance.Options.UseTextOptions = true;
            lblImpedanceValueEnergy.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            lblImpedanceValueEnergy.Location = new Point(180, 81);
            lblImpedanceValueEnergy.Name = "lblImpedanceValueEnergy";
            lblImpedanceValueEnergy.Size = new Size(139, 13);
            lblImpedanceValueEnergy.TabIndex = 516;
            lblImpedanceValueEnergy.Text = "Impedance Value (MN·s/m³):";
            // 
            // grpEnergyDissipation
            // 
            grpEnergyDissipation.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpEnergyDissipation.Appearance.Options.UseFont = true;
            grpEnergyDissipation.AppearanceCaption.BorderColor = Color.Gainsboro;
            grpEnergyDissipation.AppearanceCaption.Options.UseBorderColor = true;
            grpEnergyDissipation.Controls.Add(btnAIExplosiveType);
            grpEnergyDissipation.Controls.Add(txtDistance);
            grpEnergyDissipation.Controls.Add(txtExplosiveName);
            grpEnergyDissipation.Controls.Add(txtExplosiveDensity);
            grpEnergyDissipation.Controls.Add(txtDetonationVelocity);
            grpEnergyDissipation.Controls.Add(txtImpedanceValueEnergy);
            grpEnergyDissipation.Controls.Add(lblExplosiveName);
            grpEnergyDissipation.Controls.Add(lblDistance);
            grpEnergyDissipation.Controls.Add(lblExplosiveDensity);
            grpEnergyDissipation.Controls.Add(lblDetonationVelocity);
            grpEnergyDissipation.Controls.Add(lblImpedanceValueEnergy);
            grpEnergyDissipation.Controls.Add(txtWeightStrength);
            grpEnergyDissipation.Controls.Add(lblWeightStrength);
            grpEnergyDissipation.Controls.Add(txtmSlope);
            grpEnergyDissipation.Controls.Add(lblmSlope);
            grpEnergyDissipation.Controls.Add(txtKIntercept);
            grpEnergyDissipation.Controls.Add(lblKIntercept);
            grpEnergyDissipation.Controls.Add(btnGraphScaledDistance);
            grpEnergyDissipation.Location = new Point(12, 309);
            grpEnergyDissipation.Name = "grpEnergyDissipation";
            grpEnergyDissipation.Size = new Size(418, 164);
            grpEnergyDissipation.TabIndex = 508;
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
            btnAIExplosiveType.TabIndex = 517;
            btnAIExplosiveType.Text = "A";
            btnAIExplosiveType.Click += btnAIExplosiveType_Click;
            // 
            // btnHelp
            // 
            btnHelp.Font = new Font("Tahoma", 8F, FontStyle.Bold);
            btnHelp.ForeColor = Color.Black;
            btnHelp.Location = new Point(783, 26);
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
            progressBarSave.Location = new Point(11, 776);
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
            labelControl1.Location = new Point(652, 20);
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
            ClientSize = new Size(868, 802);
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
            Controls.Add(grpResults);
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
            ((System.ComponentModel.ISupportInitialize)grpResults).EndInit();
            grpResults.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridResults).EndInit();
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
            ((System.ComponentModel.ISupportInitialize)cboSavedRecords.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)grpSavedRecords).EndInit();
            grpSavedRecords.ResumeLayout(false);
            grpSavedRecords.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)txtExplosiveName.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtExplosiveDensity.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtDetonationVelocity.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtImpedanceValueEnergy.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)grpEnergyDissipation).EndInit();
            grpEnergyDissipation.ResumeLayout(false);
            grpEnergyDissipation.PerformLayout();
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
        private DevExpress.XtraEditors.GroupControl grpResults;
        private System.Windows.Forms.DataGridView gridResults;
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
        private DevExpress.XtraEditors.LabelControl lblDynamicYoungsModulus;
        private DevExpress.XtraEditors.LabelControl lblDynamicBulkModulus;
        private DevExpress.XtraEditors.LabelControl lblDynamicShearModulus;
        private DevExpress.XtraEditors.LabelControl lblDynamicPoissonsRatio;
        private DevExpress.XtraEditors.LabelControl lblFractureIndex;
        private DevExpress.XtraEditors.LabelControl lblDynamicPWaveVelocity;
        private DevExpress.XtraEditors.LabelControl lblDynamicSWaveVelocity;
        private DevExpress.XtraEditors.LabelControl lblImpedanceValue;
        private DevExpress.XtraEditors.LabelControl lblPredictedPPV;
        private DevExpress.XtraEditors.TextEdit txtWeightStrength;
        private DevExpress.XtraEditors.LabelControl lblWeightStrength;
        private DevExpress.XtraEditors.ComboBoxEdit cboSavedRecords;
        private DevExpress.XtraEditors.SimpleButton btnNewRecord;
        private DevExpress.XtraEditors.SimpleButton btnAddRecord;
        private DevExpress.XtraEditors.SimpleButton btnUpdateRecord;
        private DevExpress.XtraEditors.SimpleButton btnDeleteRecord;
        private DevExpress.XtraEditors.GroupControl grpSavedRecords;
        private DevExpress.XtraEditors.GroupControl grpEnergyDissipation;
        private DevExpress.XtraEditors.ComboBoxEdit txtExplosiveName;
        private DevExpress.XtraEditors.TextEdit txtExplosiveDensity;
        private DevExpress.XtraEditors.TextEdit txtDetonationVelocity;
        private DevExpress.XtraEditors.TextEdit txtImpedanceValueEnergy;
        private DevExpress.XtraEditors.LabelControl lblExplosiveName;
        private DevExpress.XtraEditors.LabelControl lblExplosiveDensity;
        private DevExpress.XtraEditors.LabelControl lblDetonationVelocity;
        private DevExpress.XtraEditors.LabelControl lblImpedanceValueEnergy;
        private System.Windows.Forms.Button btnHelp;
        private RockOrePropertiesDatabase.RedProgressBar progressBarSave;
        private DevExpress.XtraEditors.LabelControl label1;
        private DevExpress.XtraEditors.SimpleButton btnExporttoExcel;        private DevExpress.XtraEditors.SimpleButton btnAIRockOreType;
        private LabelControl lblmSlope;
        private LabelControl lblKIntercept;
        private DevExpress.XtraEditors.SimpleButton btnGraphScaledDistance;
        private LabelControl labelControl1;
        private SimpleButton btnAIExplosiveType;
    }
}
