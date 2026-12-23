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
                calculationDetailsForm?.Dispose();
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
            txtRockType = new ComboBoxEdit();
            cboRelativeStrength = new ComboBoxEdit();
            txtRegion = new ComboBoxEdit();
            cboCountry = new DevExpress.UITemplates.Collection.Editors.CountryChooser();
            lblRockName = new LabelControl();
            lblAlias = new LabelControl();
            lblRockType = new LabelControl();
            lblRelativeStrength = new LabelControl();
            lblRegion = new LabelControl();
            lblCountry = new LabelControl();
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
            txtKIntercept = new ComboBoxEdit();
            lblKIntercept = new LabelControl();
            txtmSlope = new TextEdit();
            lblmSlope = new LabelControl();
            cboSavedRecords = new ComboBoxEdit();
            btnNewRecord = new SimpleButton();
            btnDeleteRecord = new SimpleButton();
            grpSavedRecords = new GroupControl();
            btnSave = new SimpleButton();
            btnOreList = new SimpleButton();
            btnExporttoExcel = new SimpleButton();
            label1 = new LabelControl();
            btnHelp = new Button();
            progressBarSave = new RedProgressBar();
            labelControl1 = new LabelControl();
            ((System.ComponentModel.ISupportInitialize)grpInput).BeginInit();
            grpInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txtDensity.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtPoissonsRatio.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtYoungsModulus.Properties).BeginInit();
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
            ((System.ComponentModel.ISupportInitialize)cboRelativeStrength.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtRegion.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cboCountry).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grpGeology).BeginInit();
            grpGeology.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txtGeologyDensity.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtRMR.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtRQD.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtSpecificVolume.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtJRC.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtKIntercept.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtmSlope.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cboSavedRecords.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grpSavedRecords).BeginInit();
            grpSavedRecords.SuspendLayout();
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
            grpInput.Location = new Point(438, 73);
            grpInput.Name = "grpInput";
            grpInput.RightToLeft = RightToLeft.No;
            grpInput.Size = new Size(418, 141);
            grpInput.TabIndex = 26;
            grpInput.Text = "Calculate Wave Velocities from Modulus";
            grpInput.Paint += grpInput_Paint;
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
            txtDensity.Size = new Size(55, 20);
            txtDensity.TabIndex = 32;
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
            txtPoissonsRatio.Size = new Size(55, 20);
            txtPoissonsRatio.TabIndex = 30;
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
            // btnViewCalculatedParameters
            // 
            btnViewCalculatedParameters.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnViewCalculatedParameters.Appearance.ForeColor = Color.Black;
            btnViewCalculatedParameters.Appearance.Options.UseFont = true;
            btnViewCalculatedParameters.Appearance.Options.UseForeColor = true;
            btnViewCalculatedParameters.Location = new Point(12, 326);
            btnViewCalculatedParameters.Name = "btnViewCalculatedParameters";
            btnViewCalculatedParameters.Size = new Size(418, 35);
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
            grpVelocityInput.Location = new Point(437, 220);
            grpVelocityInput.Name = "grpVelocityInput";
            grpVelocityInput.Size = new Size(419, 141);
            grpVelocityInput.TabIndex = 35;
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
            txtVelocityDensity.Size = new Size(55, 20);
            txtVelocityDensity.TabIndex = 41;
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
            txtSWaveVelocity.Size = new Size(55, 20);
            txtSWaveVelocity.TabIndex = 39;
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
            grpRockInfo.Controls.Add(cboRelativeStrength);
            grpRockInfo.Controls.Add(txtRegion);
            grpRockInfo.Controls.Add(cboCountry);
            grpRockInfo.Controls.Add(lblRockName);
            grpRockInfo.Controls.Add(lblAlias);
            grpRockInfo.Controls.Add(lblRockType);
            grpRockInfo.Controls.Add(lblRelativeStrength);
            grpRockInfo.Controls.Add(lblRegion);
            grpRockInfo.Controls.Add(lblCountry);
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
            btnAIRockOreType.Location = new Point(394, 27);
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
            txtRockName.Size = new Size(274, 20);
            txtRockName.TabIndex = 3;
            txtRockName.EditValueChanged += txtRockName_TextChanged;
            // 
            // txtAlias
            // 
            txtAlias.Location = new Point(114, 52);
            txtAlias.Name = "txtAlias";
            txtAlias.Properties.Appearance.BackColor = Color.FromArgb(192, 255, 255);
            txtAlias.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtAlias.Properties.Appearance.Options.UseBackColor = true;
            txtAlias.Properties.Appearance.Options.UseFont = true;
            txtAlias.Properties.CharacterCasing = CharacterCasing.Upper;
            txtAlias.Size = new Size(298, 20);
            txtAlias.TabIndex = 6;
            // 
            // txtRockType
            // 
            txtRockType.Location = new Point(114, 78);
            txtRockType.Name = "txtRockType";
            txtRockType.Properties.Appearance.BackColor = Color.FromArgb(192, 255, 255);
            txtRockType.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtRockType.Properties.Appearance.Options.UseBackColor = true;
            txtRockType.Properties.Appearance.Options.UseFont = true;
            txtRockType.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            txtRockType.Properties.Items.AddRange(new object[] { "IGNEOUS", "SEDIMENTARY", "METAMORPHIC", "MINERAL ONLY" });
            txtRockType.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            txtRockType.Size = new Size(212, 20);
            txtRockType.TabIndex = 8;
            // 
            // cboRelativeStrength
            // 
            cboRelativeStrength.Location = new Point(332, 78);
            cboRelativeStrength.Name = "cboRelativeStrength";
            cboRelativeStrength.Properties.Appearance.BackColor = Color.FromArgb(192, 255, 255);
            cboRelativeStrength.Properties.Appearance.Font = new Font("Tahoma", 8F);
            cboRelativeStrength.Properties.Appearance.Options.UseBackColor = true;
            cboRelativeStrength.Properties.Appearance.Options.UseFont = true;
            cboRelativeStrength.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cboRelativeStrength.Properties.Items.AddRange(new object[] { "SOFT", "MEDIUM", "HARD" });
            cboRelativeStrength.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            cboRelativeStrength.Size = new Size(80, 20);
            cboRelativeStrength.TabIndex = 10;
            // 
            // txtRegion
            // 
            txtRegion.Location = new Point(114, 104);
            txtRegion.Name = "txtRegion";
            txtRegion.Properties.Appearance.BackColor = Color.White;
            txtRegion.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtRegion.Properties.Appearance.Options.UseBackColor = true;
            txtRegion.Properties.Appearance.Options.UseFont = true;
            txtRegion.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            txtRegion.Properties.CharacterCasing = CharacterCasing.Upper;
            txtRegion.Properties.Items.AddRange(new object[] { "AFRICA", "ANTARCTICA", "ASIA", "EUROPE", "NORTH AMERICA", "OCEANIA", "SOUTH AMERICA" });
            txtRegion.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            txtRegion.Size = new Size(120, 20);
            txtRegion.TabIndex = 12;
            txtRegion.EditValueChanged += txtRegion_EditValueChanged;
            // 
            // cboCountry
            // 
            cboCountry.Location = new Point(291, 104);
            cboCountry.Name = "cboCountry";
            cboCountry.Placeholder = "SELECT COUNTRY";
            cboCountry.Size = new Size(121, 20);
            cboCountry.TabIndex = 14;
            cboCountry.EditValueChanged += cboCountry_EditValueChanged;
            // 
            // lblRockName
            // 
            lblRockName.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);
            lblRockName.Appearance.Options.UseFont = true;
            lblRockName.Location = new Point(16, 29);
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
            lblRockType.Appearance.Options.UseTextOptions = true;
            lblRockType.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            lblRockType.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            lblRockType.AutoSizeMode = LabelAutoSizeMode.None;
            lblRockType.Location = new Point(18, 69);
            lblRockType.Name = "lblRockType";
            lblRockType.Size = new Size(90, 33);
            lblRockType.TabIndex = 7;
            lblRockType.Text = "Ore Type and Relative Strength:";
            // 
            // lblRelativeStrength
            // 
            lblRelativeStrength.Location = new Point(0, 0);
            lblRelativeStrength.Name = "lblRelativeStrength";
            lblRelativeStrength.Size = new Size(0, 13);
            lblRelativeStrength.TabIndex = 13;
            // 
            // lblRegion
            // 
            lblRegion.Location = new Point(71, 107);
            lblRegion.Name = "lblRegion";
            lblRegion.Size = new Size(37, 13);
            lblRegion.TabIndex = 11;
            lblRegion.Text = "Region:";
            // 
            // lblCountry
            // 
            lblCountry.Location = new Point(242, 107);
            lblCountry.Name = "lblCountry";
            lblCountry.Size = new Size(43, 13);
            lblCountry.TabIndex = 13;
            lblCountry.Text = "Country:";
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
            txtGeologyDensity.Location = new Point(137, 26);
            txtGeologyDensity.Name = "txtGeologyDensity";
            txtGeologyDensity.Properties.Appearance.BackColor = Color.FromArgb(192, 255, 255);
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
            txtRMR.Location = new Point(63, 78);
            txtRMR.Name = "txtRMR";
            txtRMR.Properties.Appearance.BackColor = Color.FromArgb(192, 255, 255);
            txtRMR.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtRMR.Properties.Appearance.Options.UseBackColor = true;
            txtRMR.Properties.Appearance.Options.UseFont = true;
            txtRMR.Size = new Size(55, 20);
            txtRMR.TabIndex = 20;
            txtRMR.EditValueChanged += txtRMR_TextChanged;
            // 
            // txtRQD
            // 
            txtRQD.Location = new Point(186, 77);
            txtRQD.Name = "txtRQD";
            txtRQD.Properties.Appearance.BackColor = Color.FromArgb(192, 255, 255);
            txtRQD.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtRQD.Properties.Appearance.Options.UseBackColor = true;
            txtRQD.Properties.Appearance.Options.UseFont = true;
            txtRQD.Size = new Size(55, 20);
            txtRQD.TabIndex = 23;
            txtRQD.EditValueChanged += txtRQD_TextChanged;
            // 
            // txtSpecificVolume
            // 
            txtSpecificVolume.Location = new Point(137, 52);
            txtSpecificVolume.Name = "txtSpecificVolume";
            txtSpecificVolume.Properties.Appearance.BackColor = Color.FromArgb(192, 255, 255);
            txtSpecificVolume.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtSpecificVolume.Properties.Appearance.Options.UseBackColor = true;
            txtSpecificVolume.Properties.Appearance.Options.UseFont = true;
            txtSpecificVolume.Properties.ReadOnly = true;
            txtSpecificVolume.Size = new Size(55, 20);
            txtSpecificVolume.TabIndex = 16;
            // 
            // txtJRC
            // 
            txtJRC.Location = new Point(306, 78);
            txtJRC.Name = "txtJRC";
            txtJRC.Properties.Appearance.BackColor = Color.FromArgb(192, 255, 255);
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
            btnRMR.Location = new Point(126, 78);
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
            btnRQD.Location = new Point(249, 77);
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
            btnJRC.Location = new Point(369, 78);
            btnJRC.Name = "btnJRC";
            btnJRC.Size = new Size(18, 20);
            btnJRC.TabIndex = 26;
            btnJRC.Text = "A";
            btnJRC.Click += btnJRC_Click;
            // 
            // lblGeologyDensity
            // 
            lblGeologyDensity.Location = new Point(30, 29);
            lblGeologyDensity.Name = "lblGeologyDensity";
            lblGeologyDensity.Size = new Size(101, 13);
            lblGeologyDensity.TabIndex = 11;
            lblGeologyDensity.Text = "Bulk Density (kg/m³):";
            // 
            // lblRMR
            // 
            lblRMR.Location = new Point(29, 81);
            lblRMR.Name = "lblRMR";
            lblRMR.Size = new Size(26, 13);
            lblRMR.TabIndex = 19;
            lblRMR.Text = "RMR:";
            // 
            // lblRQD
            // 
            lblRQD.Location = new Point(152, 81);
            lblRQD.Name = "lblRQD";
            lblRQD.Size = new Size(26, 13);
            lblRQD.TabIndex = 22;
            lblRQD.Text = "RQD:";
            // 
            // lblSpecificDensity
            // 
            lblSpecificDensity.Location = new Point(13, 55);
            lblSpecificDensity.Name = "lblSpecificDensity";
            lblSpecificDensity.Size = new Size(119, 13);
            lblSpecificDensity.TabIndex = 15;
            lblSpecificDensity.Text = "Specific Volume (mL/gm):";
            // 
            // lblJRC
            // 
            lblJRC.Location = new Point(275, 82);
            lblJRC.Name = "lblJRC";
            lblJRC.Size = new Size(23, 13);
            lblJRC.TabIndex = 25;
            lblJRC.Text = "JRC:";
            // 
            // txtKIntercept
            // 
            txtKIntercept.Location = new Point(320, 26);
            txtKIntercept.Name = "txtKIntercept";
            txtKIntercept.Properties.Appearance.BackColor = Color.FromArgb(192, 255, 255);
            txtKIntercept.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtKIntercept.Properties.Appearance.Options.UseBackColor = true;
            txtKIntercept.Properties.Appearance.Options.UseFont = true;
            txtKIntercept.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            txtKIntercept.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            txtKIntercept.Size = new Size(92, 20);
            txtKIntercept.TabIndex = 14;
            txtKIntercept.ToolTip = "k (Intercept)";
            txtKIntercept.EditValueChanged += txtKIntercept_TextChanged;
            // 
            // lblKIntercept
            // 
            lblKIntercept.Location = new Point(211, 29);
            lblKIntercept.Name = "lblKIntercept";
            lblKIntercept.Size = new Size(103, 13);
            lblKIntercept.TabIndex = 13;
            lblKIntercept.Text = "Seismic Intercept (K):";
            // 
            // txtmSlope
            // 
            txtmSlope.Location = new Point(320, 52);
            txtmSlope.Name = "txtmSlope";
            txtmSlope.Properties.Appearance.BackColor = Color.FromArgb(192, 255, 255);
            txtmSlope.Properties.Appearance.Font = new Font("Tahoma", 8F);
            txtmSlope.Properties.Appearance.Options.UseBackColor = true;
            txtmSlope.Properties.Appearance.Options.UseFont = true;
            txtmSlope.Size = new Size(92, 20);
            txtmSlope.TabIndex = 18;
            txtmSlope.ToolTip = "m (Slope)";
            txtmSlope.EditValueChanged += txtmSlope_TextChanged;
            // 
            // lblmSlope
            // 
            lblmSlope.Location = new Point(233, 55);
            lblmSlope.Name = "lblmSlope";
            lblmSlope.Size = new Size(81, 13);
            lblmSlope.TabIndex = 17;
            lblmSlope.Text = "Graph Slope (m):";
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
            grpSavedRecords.Controls.Add(btnOreList);
            grpSavedRecords.Controls.Add(btnExporttoExcel);
            grpSavedRecords.Controls.Add(label1);
            grpSavedRecords.Controls.Add(cboSavedRecords);
            grpSavedRecords.Controls.Add(btnNewRecord);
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
            btnSave.Location = new Point(82, 70);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(68, 20);
            btnSave.TabIndex = 115;
            btnSave.Text = "&Save";
            btnSave.Click += btnSave_Click;
            // 
            // btnOreList
            // 
            btnOreList.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnOreList.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);
            btnOreList.Appearance.ForeColor = Color.Black;
            btnOreList.Appearance.Options.UseFont = true;
            btnOreList.Appearance.Options.UseForeColor = true;
            btnOreList.Location = new Point(305, 70);
            btnOreList.Name = "btnOreList";
            btnOreList.Size = new Size(107, 20);
            btnOreList.TabIndex = 508;
            btnOreList.Text = "&List All Ores";
            btnOreList.Click += btnOreList_Click;
            // 
            // btnExporttoExcel
            // 
            btnExporttoExcel.Appearance.Font = new Font("Tahoma", 8F, FontStyle.Bold);
            btnExporttoExcel.Appearance.ForeColor = Color.Black;
            btnExporttoExcel.Appearance.Options.UseFont = true;
            btnExporttoExcel.Appearance.Options.UseForeColor = true;
            btnExporttoExcel.Location = new Point(305, 44);
            btnExporttoExcel.Name = "btnExporttoExcel";
            btnExporttoExcel.Size = new Size(107, 20);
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
            progressBarSave.Location = new Point(12, 367);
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
            Appearance.Options.UseTextOptions = true;
            Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(868, 395);
            Controls.Add(labelControl1);
            Controls.Add(progressBarSave);
            Controls.Add(btnHelp);
            Controls.Add(grpGeology);
            Controls.Add(grpRockInfo);
            Controls.Add(grpVelocityInput);
            Controls.Add(pictureBox1);
            Controls.Add(btnViewCalculatedParameters);
            Controls.Add(lblTitle);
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
            ((System.ComponentModel.ISupportInitialize)cboRelativeStrength.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtRegion.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cboCountry).EndInit();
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
            ((System.ComponentModel.ISupportInitialize)cboSavedRecords.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)grpSavedRecords).EndInit();
            grpSavedRecords.ResumeLayout(false);
            grpSavedRecords.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private DevExpress.XtraEditors.GroupControl grpInput;
        private DevExpress.XtraEditors.TextEdit txtDensity;
        private DevExpress.XtraEditors.TextEdit txtPoissonsRatio;
        private DevExpress.XtraEditors.TextEdit txtYoungsModulus;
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
        private DevExpress.XtraEditors.ComboBoxEdit txtRockType;
        private DevExpress.XtraEditors.ComboBoxEdit cboRelativeStrength;
        private DevExpress.XtraEditors.ComboBoxEdit txtRegion;
        private DevExpress.UITemplates.Collection.Editors.CountryChooser cboCountry;
        private DevExpress.XtraEditors.LabelControl lblRockName;
        private DevExpress.XtraEditors.LabelControl lblAlias;
        private DevExpress.XtraEditors.LabelControl lblRockType;
        private DevExpress.XtraEditors.LabelControl lblRelativeStrength;
        private DevExpress.XtraEditors.LabelControl lblRegion;
        private DevExpress.XtraEditors.LabelControl lblCountry;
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
        private DevExpress.XtraEditors.ComboBoxEdit txtKIntercept;
        private DevExpress.XtraEditors.TextEdit txtmSlope;
        private DevExpress.XtraEditors.ComboBoxEdit cboSavedRecords;
        private DevExpress.XtraEditors.SimpleButton btnNewRecord;
        private DevExpress.XtraEditors.SimpleButton btnDeleteRecord;
        private DevExpress.XtraEditors.GroupControl grpSavedRecords;
        private System.Windows.Forms.Button btnHelp;
        private DevExpress.XtraEditors.SimpleButton btnOreList;
        private RockOrePropertiesDatabase.RedProgressBar progressBarSave;
        private DevExpress.XtraEditors.LabelControl label1;
        private DevExpress.XtraEditors.SimpleButton btnExporttoExcel;
        private DevExpress.XtraEditors.SimpleButton btnAIRockOreType;
        private LabelControl lblmSlope;
        private LabelControl lblKIntercept;
        private LabelControl labelControl1;
        private SimpleButton btnSave;
    }
}
