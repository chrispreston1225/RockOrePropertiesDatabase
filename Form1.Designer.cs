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
            this.grpInput = new DevExpress.XtraEditors.GroupControl();
            this.txtDistance = new DevExpress.XtraEditors.TextEdit();
            this.txtDensity = new DevExpress.XtraEditors.TextEdit();
            this.txtPoissonsRatio = new DevExpress.XtraEditors.TextEdit();
            this.txtYoungsModulus = new DevExpress.XtraEditors.TextEdit();
            this.lblDistance = new DevExpress.XtraEditors.LabelControl();
            this.lblDensity = new DevExpress.XtraEditors.LabelControl();
            this.lblPoissonsRatio = new DevExpress.XtraEditors.LabelControl();
            this.lblYoungsModulus = new DevExpress.XtraEditors.LabelControl();
            this.btnCalculate = new DevExpress.XtraEditors.SimpleButton();
            this.btnClear = new DevExpress.XtraEditors.SimpleButton();
            this.grpResults = new DevExpress.XtraEditors.GroupControl();
            this.gridResults = new System.Windows.Forms.DataGridView();
            this.btnCopyToClipboard = new DevExpress.XtraEditors.SimpleButton();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.grpVelocityInput = new DevExpress.XtraEditors.GroupControl();
            this.txtVelocityDensity = new DevExpress.XtraEditors.TextEdit();
            this.txtSWaveVelocity = new DevExpress.XtraEditors.TextEdit();
            this.txtPWaveVelocity = new DevExpress.XtraEditors.TextEdit();
            this.txtDistanceToFace = new DevExpress.XtraEditors.TextEdit();
            this.btnClearVelocity = new DevExpress.XtraEditors.SimpleButton();
            this.btnCalculateFromVelocity = new DevExpress.XtraEditors.SimpleButton();
            this.lblVelocityDensity = new DevExpress.XtraEditors.LabelControl();
            this.lblSWaveVelocity = new DevExpress.XtraEditors.LabelControl();
            this.lblPWaveVelocity = new DevExpress.XtraEditors.LabelControl();
            this.lblDistanceToFace = new DevExpress.XtraEditors.LabelControl();
            this.grpRockInfo = new DevExpress.XtraEditors.GroupControl();
            this.btnAIRockOreType = new DevExpress.XtraEditors.SimpleButton();
            this.txtRockName = new DevExpress.XtraEditors.ComboBoxEdit();
            this.txtAlias = new DevExpress.XtraEditors.TextEdit();
            this.txtRockType = new DevExpress.XtraEditors.TextEdit();
            this.txtInfoSource = new DevExpress.XtraEditors.TextEdit();
            this.lblRockName = new DevExpress.XtraEditors.LabelControl();
            this.lblAlias = new DevExpress.XtraEditors.LabelControl();
            this.lblRockType = new DevExpress.XtraEditors.LabelControl();
            this.lblInfoSource = new DevExpress.XtraEditors.LabelControl();
            this.grpGeology = new DevExpress.XtraEditors.GroupControl();
            this.lblmSlope = new DevExpress.XtraEditors.LabelControl();
            this.lblKIntercept = new DevExpress.XtraEditors.LabelControl();
            this.txtGeologyDensity = new DevExpress.XtraEditors.TextEdit();
            this.txtRMR = new DevExpress.XtraEditors.TextEdit();
            this.txtRQD = new DevExpress.XtraEditors.TextEdit();
            this.txtSpecificVolume = new DevExpress.XtraEditors.TextEdit();
            this.txtJRC = new DevExpress.XtraEditors.TextEdit();
            this.btnRMR = new DevExpress.XtraEditors.SimpleButton();
            this.btnRQD = new DevExpress.XtraEditors.SimpleButton();
            this.btnJRC = new DevExpress.XtraEditors.SimpleButton();
            this.lblGeologyDensity = new DevExpress.XtraEditors.LabelControl();
            this.lblRMR = new DevExpress.XtraEditors.LabelControl();
            this.lblRQD = new DevExpress.XtraEditors.LabelControl();
            this.lblSpecificDensity = new DevExpress.XtraEditors.LabelControl();
            this.lblJRC = new DevExpress.XtraEditors.LabelControl();
            this.lblDecayParameters = new DevExpress.XtraEditors.LabelControl();
            this.txtKIntercept = new DevExpress.XtraEditors.TextEdit();
            this.txtmSlope = new DevExpress.XtraEditors.TextEdit();
            this.btnGraphScaledDistance = new DevExpress.XtraEditors.SimpleButton();
            this.grpLocalStrengths = new DevExpress.XtraEditors.GroupControl();
            this.txtStaticTensile = new DevExpress.XtraEditors.TextEdit();
            this.txtStaticCompressive = new DevExpress.XtraEditors.TextEdit();
            this.txtDynamicTensile = new DevExpress.XtraEditors.TextEdit();
            this.txtDynamicCompressive = new DevExpress.XtraEditors.TextEdit();
            this.txtInSituTensile = new DevExpress.XtraEditors.TextEdit();
            this.txtInSituCompressive = new DevExpress.XtraEditors.TextEdit();
            this.lblStaticTensile = new DevExpress.XtraEditors.LabelControl();
            this.lblStaticCompressive = new DevExpress.XtraEditors.LabelControl();
            this.lblDynamicTensile = new DevExpress.XtraEditors.LabelControl();
            this.lblDynamicCompressive = new DevExpress.XtraEditors.LabelControl();
            this.lblInSituTensile = new DevExpress.XtraEditors.LabelControl();
            this.lblInSituCompressive = new DevExpress.XtraEditors.LabelControl();
            this.grpDynamicChar = new DevExpress.XtraEditors.GroupControl();
            this.txtDynamicYoungsModulus = new DevExpress.XtraEditors.TextEdit();
            this.txtDynamicBulkModulus = new DevExpress.XtraEditors.TextEdit();
            this.txtDynamicShearModulus = new DevExpress.XtraEditors.TextEdit();
            this.txtDynamicPoissonsRatio = new DevExpress.XtraEditors.TextEdit();
            this.txtFractureIndex = new DevExpress.XtraEditors.TextEdit();
            this.txtDynamicPWaveVelocity = new DevExpress.XtraEditors.TextEdit();
            this.txtDynamicSWaveVelocity = new DevExpress.XtraEditors.TextEdit();
            this.lblDynamicYoungsModulus = new DevExpress.XtraEditors.LabelControl();
            this.lblDynamicBulkModulus = new DevExpress.XtraEditors.LabelControl();
            this.lblDynamicShearModulus = new DevExpress.XtraEditors.LabelControl();
            this.lblDynamicPoissonsRatio = new DevExpress.XtraEditors.LabelControl();
            this.lblFractureIndex = new DevExpress.XtraEditors.LabelControl();
            this.lblDynamicPWaveVelocity = new DevExpress.XtraEditors.LabelControl();
            this.lblDynamicSWaveVelocity = new DevExpress.XtraEditors.LabelControl();
            this.cboSavedRecords = new DevExpress.XtraEditors.ComboBoxEdit();
            this.btnNewRecord = new DevExpress.XtraEditors.SimpleButton();
            this.btnAddRecord = new DevExpress.XtraEditors.SimpleButton();
            this.btnUpdateRecord = new DevExpress.XtraEditors.SimpleButton();
            this.btnDeleteRecord = new DevExpress.XtraEditors.SimpleButton();
            this.grpSavedRecords = new DevExpress.XtraEditors.GroupControl();
            this.btnExporttoExcel = new DevExpress.XtraEditors.SimpleButton();
            this.label1 = new DevExpress.XtraEditors.LabelControl();
            this.btnHelp = new System.Windows.Forms.Button();
            this.progressBarSave = new RockOrePropertiesDatabase.CustomProgressBar();
            ((System.ComponentModel.ISupportInitialize)(this.grpInput)).BeginInit();
            this.grpInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtDistance.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDensity.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPoissonsRatio.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtYoungsModulus.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpResults)).BeginInit();
            this.grpResults.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridResults)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpVelocityInput)).BeginInit();
            this.grpVelocityInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtVelocityDensity.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSWaveVelocity.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPWaveVelocity.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDistanceToFace.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpRockInfo)).BeginInit();
            this.grpRockInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtRockName.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtAlias.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtRockType.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtInfoSource.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpGeology)).BeginInit();
            this.grpGeology.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtGeologyDensity.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtRMR.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtRQD.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSpecificVolume.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtJRC.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtKIntercept.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtmSlope.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpLocalStrengths)).BeginInit();
            this.grpLocalStrengths.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtStaticTensile.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtStaticCompressive.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDynamicTensile.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDynamicCompressive.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtInSituTensile.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtInSituCompressive.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpDynamicChar)).BeginInit();
            this.grpDynamicChar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtDynamicYoungsModulus.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDynamicBulkModulus.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDynamicShearModulus.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDynamicPoissonsRatio.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtFractureIndex.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDynamicPWaveVelocity.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDynamicSWaveVelocity.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboSavedRecords.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpSavedRecords)).BeginInit();
            this.grpSavedRecords.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpInput
            // 
            this.grpInput.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpInput.Appearance.Options.UseFont = true;
            this.grpInput.AppearanceCaption.BorderColor = System.Drawing.Color.Gainsboro;
            this.grpInput.AppearanceCaption.Options.UseBorderColor = true;
            this.grpInput.Controls.Add(this.txtDistance);
            this.grpInput.Controls.Add(this.txtDensity);
            this.grpInput.Controls.Add(this.txtPoissonsRatio);
            this.grpInput.Controls.Add(this.txtYoungsModulus);
            this.grpInput.Controls.Add(this.lblDistance);
            this.grpInput.Controls.Add(this.lblDensity);
            this.grpInput.Controls.Add(this.lblPoissonsRatio);
            this.grpInput.Controls.Add(this.lblYoungsModulus);
            this.grpInput.Controls.Add(this.btnCalculate);
            this.grpInput.Controls.Add(this.btnClear);
            this.grpInput.Location = new System.Drawing.Point(12, 375);
            this.grpInput.Name = "grpInput";
            this.grpInput.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.grpInput.Size = new System.Drawing.Size(400, 175);
            this.grpInput.TabIndex = 200;
            this.grpInput.Text = "Calculate Wave Velocities from Modulus";
            // 
            // txtDistance
            // 
            this.txtDistance.EditValue = "1.0";
            this.txtDistance.Location = new System.Drawing.Point(181, 104);
            this.txtDistance.Name = "txtDistance";
            this.txtDistance.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.txtDistance.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtDistance.Properties.Appearance.ForeColor = System.Drawing.Color.Black;
            this.txtDistance.Properties.Appearance.Options.UseBackColor = true;
            this.txtDistance.Properties.Appearance.Options.UseFont = true;
            this.txtDistance.Properties.Appearance.Options.UseForeColor = true;
            this.txtDistance.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtDistance.Size = new System.Drawing.Size(55, 20);
            this.txtDistance.TabIndex = 208;
            // 
            // txtDensity
            // 
            this.txtDensity.Location = new System.Drawing.Point(150, 78);
            this.txtDensity.Name = "txtDensity";
            this.txtDensity.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.txtDensity.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtDensity.Properties.Appearance.ForeColor = System.Drawing.Color.Black;
            this.txtDensity.Properties.Appearance.Options.UseBackColor = true;
            this.txtDensity.Properties.Appearance.Options.UseFont = true;
            this.txtDensity.Properties.Appearance.Options.UseForeColor = true;
            this.txtDensity.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtDensity.Size = new System.Drawing.Size(230, 20);
            this.txtDensity.TabIndex = 206;
            this.txtDensity.EditValueChanged += new System.EventHandler(this.txtDensity_TextChanged);
            // 
            // txtPoissonsRatio
            // 
            this.txtPoissonsRatio.Location = new System.Drawing.Point(150, 52);
            this.txtPoissonsRatio.Name = "txtPoissonsRatio";
            this.txtPoissonsRatio.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.txtPoissonsRatio.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtPoissonsRatio.Properties.Appearance.ForeColor = System.Drawing.Color.Black;
            this.txtPoissonsRatio.Properties.Appearance.Options.UseBackColor = true;
            this.txtPoissonsRatio.Properties.Appearance.Options.UseFont = true;
            this.txtPoissonsRatio.Properties.Appearance.Options.UseForeColor = true;
            this.txtPoissonsRatio.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtPoissonsRatio.Size = new System.Drawing.Size(230, 20);
            this.txtPoissonsRatio.TabIndex = 204;
            this.txtPoissonsRatio.EditValueChanged += new System.EventHandler(this.txtPoissonsRatio_TextChanged);
            // 
            // txtYoungsModulus
            // 
            this.txtYoungsModulus.Location = new System.Drawing.Point(150, 26);
            this.txtYoungsModulus.Name = "txtYoungsModulus";
            this.txtYoungsModulus.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.txtYoungsModulus.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtYoungsModulus.Properties.Appearance.ForeColor = System.Drawing.Color.Black;
            this.txtYoungsModulus.Properties.Appearance.Options.UseBackColor = true;
            this.txtYoungsModulus.Properties.Appearance.Options.UseFont = true;
            this.txtYoungsModulus.Properties.Appearance.Options.UseForeColor = true;
            this.txtYoungsModulus.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtYoungsModulus.Size = new System.Drawing.Size(230, 20);
            this.txtYoungsModulus.TabIndex = 202;
            this.txtYoungsModulus.EditValueChanged += new System.EventHandler(this.txtYoungsModulus_TextChanged);
            // 
            // lblDistance
            // 
            this.lblDistance.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lblDistance.Appearance.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblDistance.Appearance.Options.UseFont = true;
            this.lblDistance.Appearance.Options.UseForeColor = true;
            this.lblDistance.Location = new System.Drawing.Point(24, 107);
            this.lblDistance.Name = "lblDistance";
            this.lblDistance.Size = new System.Drawing.Size(151, 13);
            this.lblDistance.TabIndex = 207;
            this.lblDistance.Text = "Set Distance to Open Face (m):";
            // 
            // lblDensity
            // 
            this.lblDensity.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lblDensity.Appearance.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblDensity.Appearance.Options.UseFont = true;
            this.lblDensity.Appearance.Options.UseForeColor = true;
            this.lblDensity.Location = new System.Drawing.Point(43, 81);
            this.lblDensity.Name = "lblDensity";
            this.lblDensity.Size = new System.Drawing.Size(101, 13);
            this.lblDensity.TabIndex = 205;
            this.lblDensity.Text = "Bulk Density (kg/m³):";
            // 
            // lblPoissonsRatio
            // 
            this.lblPoissonsRatio.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lblPoissonsRatio.Appearance.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblPoissonsRatio.Appearance.Options.UseFont = true;
            this.lblPoissonsRatio.Appearance.Options.UseForeColor = true;
            this.lblPoissonsRatio.Location = new System.Drawing.Point(70, 55);
            this.lblPoissonsRatio.Name = "lblPoissonsRatio";
            this.lblPoissonsRatio.Size = new System.Drawing.Size(75, 13);
            this.lblPoissonsRatio.TabIndex = 203;
            this.lblPoissonsRatio.Text = "Poisson\'s Ratio:";
            // 
            // lblYoungsModulus
            // 
            this.lblYoungsModulus.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lblYoungsModulus.Appearance.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblYoungsModulus.Appearance.Options.UseFont = true;
            this.lblYoungsModulus.Appearance.Options.UseForeColor = true;
            this.lblYoungsModulus.Location = new System.Drawing.Point(31, 29);
            this.lblYoungsModulus.Name = "lblYoungsModulus";
            this.lblYoungsModulus.Size = new System.Drawing.Size(113, 13);
            this.lblYoungsModulus.TabIndex = 201;
            this.lblYoungsModulus.Text = "Young\'s Modulus (GPa):";
            // 
            // btnCalculate
            // 
            this.btnCalculate.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCalculate.Appearance.ForeColor = System.Drawing.Color.Black;
            this.btnCalculate.Appearance.Options.UseFont = true;
            this.btnCalculate.Appearance.Options.UseForeColor = true;
            this.btnCalculate.Location = new System.Drawing.Point(22, 130);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(153, 35);
            this.btnCalculate.TabIndex = 209;
            this.btnCalculate.Text = "&Calculate";
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // btnClear
            // 
            this.btnClear.Appearance.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.btnClear.Appearance.ForeColor = System.Drawing.Color.Black;
            this.btnClear.Appearance.Options.UseFont = true;
            this.btnClear.Appearance.Options.UseForeColor = true;
            this.btnClear.Location = new System.Drawing.Point(181, 130);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(148, 35);
            this.btnClear.TabIndex = 210;
            this.btnClear.Text = "Clear All";
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // grpResults
            // 
            this.grpResults.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpResults.Appearance.Options.UseFont = true;
            this.grpResults.AppearanceCaption.BorderColor = System.Drawing.Color.Gainsboro;
            this.grpResults.AppearanceCaption.Options.UseBorderColor = true;
            this.grpResults.Controls.Add(this.gridResults);
            this.grpResults.Controls.Add(this.btnCopyToClipboard);
            this.grpResults.Location = new System.Drawing.Point(422, 584);
            this.grpResults.Name = "grpResults";
            this.grpResults.Size = new System.Drawing.Size(400, 180);
            this.grpResults.TabIndex = 500;
            this.grpResults.Text = "Calculated Parameters";
            // 
            // gridResults
            // 
            this.gridResults.AllowUserToAddRows = false;
            this.gridResults.AllowUserToDeleteRows = false;
            this.gridResults.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.ColumnHeader;
            this.gridResults.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.gridResults.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridResults.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridResults.ColumnHeadersVisible = false;
            this.gridResults.EnableHeadersVisualStyles = false;
            this.gridResults.GridColor = System.Drawing.Color.Gainsboro;
            this.gridResults.Location = new System.Drawing.Point(6, 20);
            this.gridResults.Name = "gridResults";
            this.gridResults.ReadOnly = true;
            this.gridResults.RowHeadersVisible = false;
            this.gridResults.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridResults.ShowCellErrors = false;
            this.gridResults.ShowCellToolTips = false;
            this.gridResults.ShowEditingIcon = false;
            this.gridResults.ShowRowErrors = false;
            this.gridResults.Size = new System.Drawing.Size(388, 126);
            this.gridResults.TabIndex = 60;
            // 
            // btnCopyToClipboard
            // 
            this.btnCopyToClipboard.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCopyToClipboard.Appearance.ForeColor = System.Drawing.Color.Black;
            this.btnCopyToClipboard.Appearance.Options.UseFont = true;
            this.btnCopyToClipboard.Appearance.Options.UseForeColor = true;
            this.btnCopyToClipboard.Location = new System.Drawing.Point(5, 152);
            this.btnCopyToClipboard.Name = "btnCopyToClipboard";
            this.btnCopyToClipboard.Size = new System.Drawing.Size(128, 20);
            this.btnCopyToClipboard.TabIndex = 504;
            this.btnCopyToClipboard.Text = "&Copy to Clipboard ...";
            this.btnCopyToClipboard.Click += new System.EventHandler(this.btnCopyToClipboard_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Arial Rounded MT Bold", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblTitle.Location = new System.Drawing.Point(146, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(441, 26);
            this.lblTitle.TabIndex = 400;
            this.lblTitle.Text = "Rock/Ore Properties Database Analyzer";
            this.lblTitle.Click += new System.EventHandler(this.lblTitle_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.ErrorImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.ErrorImage")));
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.InitialImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.InitialImage")));
            this.pictureBox1.Location = new System.Drawing.Point(12, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(116, 50);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 5;
            this.pictureBox1.TabStop = false;
            // 
            // grpVelocityInput
            // 
            this.grpVelocityInput.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpVelocityInput.Appearance.Options.UseFont = true;
            this.grpVelocityInput.AppearanceCaption.BorderColor = System.Drawing.Color.Gainsboro;
            this.grpVelocityInput.AppearanceCaption.Options.UseBorderColor = true;
            this.grpVelocityInput.Controls.Add(this.txtVelocityDensity);
            this.grpVelocityInput.Controls.Add(this.txtSWaveVelocity);
            this.grpVelocityInput.Controls.Add(this.txtPWaveVelocity);
            this.grpVelocityInput.Controls.Add(this.txtDistanceToFace);
            this.grpVelocityInput.Controls.Add(this.btnClearVelocity);
            this.grpVelocityInput.Controls.Add(this.btnCalculateFromVelocity);
            this.grpVelocityInput.Controls.Add(this.lblVelocityDensity);
            this.grpVelocityInput.Controls.Add(this.lblSWaveVelocity);
            this.grpVelocityInput.Controls.Add(this.lblPWaveVelocity);
            this.grpVelocityInput.Controls.Add(this.lblDistanceToFace);
            this.grpVelocityInput.Location = new System.Drawing.Point(16, 556);
            this.grpVelocityInput.Name = "grpVelocityInput";
            this.grpVelocityInput.Size = new System.Drawing.Size(400, 173);
            this.grpVelocityInput.TabIndex = 300;
            this.grpVelocityInput.Text = "Calculate Modulus from Wave Velocities";
            // 
            // txtVelocityDensity
            // 
            this.txtVelocityDensity.Location = new System.Drawing.Point(150, 78);
            this.txtVelocityDensity.Name = "txtVelocityDensity";
            this.txtVelocityDensity.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.txtVelocityDensity.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtVelocityDensity.Properties.Appearance.ForeColor = System.Drawing.Color.Black;
            this.txtVelocityDensity.Properties.Appearance.Options.UseBackColor = true;
            this.txtVelocityDensity.Properties.Appearance.Options.UseFont = true;
            this.txtVelocityDensity.Properties.Appearance.Options.UseForeColor = true;
            this.txtVelocityDensity.Size = new System.Drawing.Size(230, 20);
            this.txtVelocityDensity.TabIndex = 306;
            this.txtVelocityDensity.EditValueChanged += new System.EventHandler(this.txtVelocityDensity_TextChanged);
            this.txtVelocityDensity.Validating += new System.ComponentModel.CancelEventHandler(this.txtVelocityDensity_Validating);
            // 
            // txtSWaveVelocity
            // 
            this.txtSWaveVelocity.Location = new System.Drawing.Point(150, 52);
            this.txtSWaveVelocity.Name = "txtSWaveVelocity";
            this.txtSWaveVelocity.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.txtSWaveVelocity.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtSWaveVelocity.Properties.Appearance.ForeColor = System.Drawing.Color.Black;
            this.txtSWaveVelocity.Properties.Appearance.Options.UseBackColor = true;
            this.txtSWaveVelocity.Properties.Appearance.Options.UseFont = true;
            this.txtSWaveVelocity.Properties.Appearance.Options.UseForeColor = true;
            this.txtSWaveVelocity.Size = new System.Drawing.Size(230, 20);
            this.txtSWaveVelocity.TabIndex = 304;
            this.txtSWaveVelocity.EditValueChanged += new System.EventHandler(this.txtSWaveVelocity_TextChanged);
            // 
            // txtPWaveVelocity
            // 
            this.txtPWaveVelocity.Location = new System.Drawing.Point(150, 26);
            this.txtPWaveVelocity.Name = "txtPWaveVelocity";
            this.txtPWaveVelocity.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.txtPWaveVelocity.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtPWaveVelocity.Properties.Appearance.ForeColor = System.Drawing.Color.Black;
            this.txtPWaveVelocity.Properties.Appearance.Options.UseBackColor = true;
            this.txtPWaveVelocity.Properties.Appearance.Options.UseFont = true;
            this.txtPWaveVelocity.Properties.Appearance.Options.UseForeColor = true;
            this.txtPWaveVelocity.Size = new System.Drawing.Size(230, 20);
            this.txtPWaveVelocity.TabIndex = 302;
            this.txtPWaveVelocity.EditValueChanged += new System.EventHandler(this.txtPWaveVelocity_TextChanged);
            // 
            // txtDistanceToFace
            // 
            this.txtDistanceToFace.EditValue = "1.0";
            this.txtDistanceToFace.Location = new System.Drawing.Point(181, 104);
            this.txtDistanceToFace.Name = "txtDistanceToFace";
            this.txtDistanceToFace.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.txtDistanceToFace.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtDistanceToFace.Properties.Appearance.ForeColor = System.Drawing.Color.Black;
            this.txtDistanceToFace.Properties.Appearance.Options.UseBackColor = true;
            this.txtDistanceToFace.Properties.Appearance.Options.UseFont = true;
            this.txtDistanceToFace.Properties.Appearance.Options.UseForeColor = true;
            this.txtDistanceToFace.Size = new System.Drawing.Size(55, 20);
            this.txtDistanceToFace.TabIndex = 308;
            // 
            // btnClearVelocity
            // 
            this.btnClearVelocity.Appearance.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.btnClearVelocity.Appearance.ForeColor = System.Drawing.Color.Black;
            this.btnClearVelocity.Appearance.Options.UseFont = true;
            this.btnClearVelocity.Appearance.Options.UseForeColor = true;
            this.btnClearVelocity.Location = new System.Drawing.Point(181, 130);
            this.btnClearVelocity.Name = "btnClearVelocity";
            this.btnClearVelocity.Size = new System.Drawing.Size(148, 35);
            this.btnClearVelocity.TabIndex = 310;
            this.btnClearVelocity.Text = "Clear All";
            this.btnClearVelocity.Click += new System.EventHandler(this.btnClearVelocity_Click);
            // 
            // btnCalculateFromVelocity
            // 
            this.btnCalculateFromVelocity.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCalculateFromVelocity.Appearance.ForeColor = System.Drawing.Color.Black;
            this.btnCalculateFromVelocity.Appearance.Options.UseFont = true;
            this.btnCalculateFromVelocity.Appearance.Options.UseForeColor = true;
            this.btnCalculateFromVelocity.Location = new System.Drawing.Point(22, 130);
            this.btnCalculateFromVelocity.Name = "btnCalculateFromVelocity";
            this.btnCalculateFromVelocity.Size = new System.Drawing.Size(153, 35);
            this.btnCalculateFromVelocity.TabIndex = 309;
            this.btnCalculateFromVelocity.Text = "&Calculate";
            this.btnCalculateFromVelocity.Click += new System.EventHandler(this.btnCalculateFromVelocity_Click);
            // 
            // lblVelocityDensity
            // 
            this.lblVelocityDensity.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lblVelocityDensity.Appearance.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblVelocityDensity.Appearance.Options.UseFont = true;
            this.lblVelocityDensity.Appearance.Options.UseForeColor = true;
            this.lblVelocityDensity.Location = new System.Drawing.Point(43, 81);
            this.lblVelocityDensity.Name = "lblVelocityDensity";
            this.lblVelocityDensity.Size = new System.Drawing.Size(101, 13);
            this.lblVelocityDensity.TabIndex = 305;
            this.lblVelocityDensity.Text = "Bulk Density (kg/m³):";
            // 
            // lblSWaveVelocity
            // 
            this.lblSWaveVelocity.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lblSWaveVelocity.Appearance.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblSWaveVelocity.Appearance.Options.UseFont = true;
            this.lblSWaveVelocity.Appearance.Options.UseForeColor = true;
            this.lblSWaveVelocity.Location = new System.Drawing.Point(34, 55);
            this.lblSWaveVelocity.Name = "lblSWaveVelocity";
            this.lblSWaveVelocity.Size = new System.Drawing.Size(110, 13);
            this.lblSWaveVelocity.TabIndex = 303;
            this.lblSWaveVelocity.Text = "S-Wave Velocity (m/s):";
            // 
            // lblPWaveVelocity
            // 
            this.lblPWaveVelocity.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lblPWaveVelocity.Appearance.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblPWaveVelocity.Appearance.Options.UseFont = true;
            this.lblPWaveVelocity.Appearance.Options.UseForeColor = true;
            this.lblPWaveVelocity.Location = new System.Drawing.Point(34, 29);
            this.lblPWaveVelocity.Name = "lblPWaveVelocity";
            this.lblPWaveVelocity.Size = new System.Drawing.Size(110, 13);
            this.lblPWaveVelocity.TabIndex = 301;
            this.lblPWaveVelocity.Text = "P-Wave Velocity (m/s):";
            // 
            // lblDistanceToFace
            // 
            this.lblDistanceToFace.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lblDistanceToFace.Appearance.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblDistanceToFace.Appearance.Options.UseFont = true;
            this.lblDistanceToFace.Appearance.Options.UseForeColor = true;
            this.lblDistanceToFace.Location = new System.Drawing.Point(24, 107);
            this.lblDistanceToFace.Name = "lblDistanceToFace";
            this.lblDistanceToFace.Size = new System.Drawing.Size(151, 13);
            this.lblDistanceToFace.TabIndex = 307;
            this.lblDistanceToFace.Text = "Set Distance to Open Face (m):";
            // 
            // grpRockInfo
            // 
            this.grpRockInfo.Appearance.BackColor = System.Drawing.Color.Gainsboro;
            this.grpRockInfo.Appearance.BorderColor = System.Drawing.Color.PeachPuff;
            this.grpRockInfo.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpRockInfo.Appearance.Options.UseBackColor = true;
            this.grpRockInfo.Appearance.Options.UseBorderColor = true;
            this.grpRockInfo.Appearance.Options.UseFont = true;
            this.grpRockInfo.Appearance.Options.UseForeColor = true;
            this.grpRockInfo.AppearanceCaption.BorderColor = System.Drawing.Color.Gainsboro;
            this.grpRockInfo.AppearanceCaption.Options.UseBorderColor = true;
            this.grpRockInfo.Controls.Add(this.btnAIRockOreType);
            this.grpRockInfo.Controls.Add(this.txtRockName);
            this.grpRockInfo.Controls.Add(this.txtAlias);
            this.grpRockInfo.Controls.Add(this.txtRockType);
            this.grpRockInfo.Controls.Add(this.txtInfoSource);
            this.grpRockInfo.Controls.Add(this.lblRockName);
            this.grpRockInfo.Controls.Add(this.lblAlias);
            this.grpRockInfo.Controls.Add(this.lblRockType);
            this.grpRockInfo.Controls.Add(this.lblInfoSource);
            this.grpRockInfo.Location = new System.Drawing.Point(12, 68);
            this.grpRockInfo.Name = "grpRockInfo";
            this.grpRockInfo.Size = new System.Drawing.Size(400, 133);
            this.grpRockInfo.TabIndex = 1;
            this.grpRockInfo.Text = "Rock/Ore Information";
            // 
            // btnAIRockOreType
            // 
            this.btnAIRockOreType.Appearance.Font = new System.Drawing.Font("Tahoma", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAIRockOreType.Appearance.ForeColor = System.Drawing.Color.DarkBlue;
            this.btnAIRockOreType.Appearance.Options.UseFont = true;
            this.btnAIRockOreType.Appearance.Options.UseForeColor = true;
            this.btnAIRockOreType.Location = new System.Drawing.Point(362, 26);
            this.btnAIRockOreType.Name = "btnAIRockOreType";
            this.btnAIRockOreType.Size = new System.Drawing.Size(18, 20);
            this.btnAIRockOreType.TabIndex = 24;
            this.btnAIRockOreType.Text = "A";
            this.btnAIRockOreType.Click += new System.EventHandler(this.btnAIRockOreType_Click);
            // 
            // txtRockName
            // 
            this.txtRockName.Location = new System.Drawing.Point(150, 26);
            this.txtRockName.Name = "txtRockName";
            this.txtRockName.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.txtRockName.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtRockName.Properties.Appearance.Options.UseBackColor = true;
            this.txtRockName.Properties.Appearance.Options.UseFont = true;
            this.txtRockName.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.txtRockName.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtRockName.Size = new System.Drawing.Size(206, 20);
            this.txtRockName.TabIndex = 3;
            this.txtRockName.EditValueChanged += new System.EventHandler(this.txtRockName_TextChanged);
            // 
            // txtAlias
            // 
            this.txtAlias.Location = new System.Drawing.Point(150, 52);
            this.txtAlias.Name = "txtAlias";
            this.txtAlias.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.txtAlias.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtAlias.Properties.Appearance.Options.UseBackColor = true;
            this.txtAlias.Properties.Appearance.Options.UseFont = true;
            this.txtAlias.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtAlias.Size = new System.Drawing.Size(230, 20);
            this.txtAlias.TabIndex = 5;
            // 
            // txtRockType
            // 
            this.txtRockType.Location = new System.Drawing.Point(150, 78);
            this.txtRockType.Name = "txtRockType";
            this.txtRockType.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.txtRockType.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtRockType.Properties.Appearance.Options.UseBackColor = true;
            this.txtRockType.Properties.Appearance.Options.UseFont = true;
            this.txtRockType.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtRockType.Size = new System.Drawing.Size(230, 20);
            this.txtRockType.TabIndex = 7;
            // 
            // txtInfoSource
            // 
            this.txtInfoSource.Location = new System.Drawing.Point(150, 104);
            this.txtInfoSource.Name = "txtInfoSource";
            this.txtInfoSource.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.txtInfoSource.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtInfoSource.Properties.Appearance.Options.UseBackColor = true;
            this.txtInfoSource.Properties.Appearance.Options.UseFont = true;
            this.txtInfoSource.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtInfoSource.Size = new System.Drawing.Size(230, 20);
            this.txtInfoSource.TabIndex = 9;
            // 
            // lblRockName
            // 
            this.lblRockName.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lblRockName.Appearance.Options.UseFont = true;
            this.lblRockName.Location = new System.Drawing.Point(65, 29);
            this.lblRockName.Name = "lblRockName";
            this.lblRockName.Size = new System.Drawing.Size(79, 13);
            this.lblRockName.TabIndex = 2;
            this.lblRockName.Text = "Rock/Ore Name:";
            // 
            // lblAlias
            // 
            this.lblAlias.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lblAlias.Appearance.Options.UseFont = true;
            this.lblAlias.Location = new System.Drawing.Point(87, 55);
            this.lblAlias.Name = "lblAlias";
            this.lblAlias.Size = new System.Drawing.Size(57, 13);
            this.lblAlias.TabIndex = 4;
            this.lblAlias.Text = "Other Alias:";
            // 
            // lblRockType
            // 
            this.lblRockType.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lblRockType.Appearance.Options.UseFont = true;
            this.lblRockType.Location = new System.Drawing.Point(68, 82);
            this.lblRockType.Name = "lblRockType";
            this.lblRockType.Size = new System.Drawing.Size(76, 13);
            this.lblRockType.TabIndex = 6;
            this.lblRockType.Text = "Rock/Ore Type:";
            // 
            // lblInfoSource
            // 
            this.lblInfoSource.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lblInfoSource.Appearance.Options.UseFont = true;
            this.lblInfoSource.Location = new System.Drawing.Point(48, 107);
            this.lblInfoSource.Name = "lblInfoSource";
            this.lblInfoSource.Size = new System.Drawing.Size(96, 13);
            this.lblInfoSource.TabIndex = 8;
            this.lblInfoSource.Text = "Information Source:";
            // 
            // grpGeology
            // 
            this.grpGeology.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpGeology.Appearance.Options.UseFont = true;
            this.grpGeology.AppearanceCaption.BorderColor = System.Drawing.Color.Gainsboro;
            this.grpGeology.AppearanceCaption.Options.UseBorderColor = true;
            this.grpGeology.Controls.Add(this.lblmSlope);
            this.grpGeology.Controls.Add(this.lblKIntercept);
            this.grpGeology.Controls.Add(this.txtGeologyDensity);
            this.grpGeology.Controls.Add(this.txtRMR);
            this.grpGeology.Controls.Add(this.txtRQD);
            this.grpGeology.Controls.Add(this.txtSpecificVolume);
            this.grpGeology.Controls.Add(this.txtJRC);
            this.grpGeology.Controls.Add(this.btnRMR);
            this.grpGeology.Controls.Add(this.btnRQD);
            this.grpGeology.Controls.Add(this.btnJRC);
            this.grpGeology.Controls.Add(this.lblGeologyDensity);
            this.grpGeology.Controls.Add(this.lblRMR);
            this.grpGeology.Controls.Add(this.lblRQD);
            this.grpGeology.Controls.Add(this.lblSpecificDensity);
            this.grpGeology.Controls.Add(this.lblJRC);
            this.grpGeology.Controls.Add(this.lblDecayParameters);
            this.grpGeology.Controls.Add(this.txtKIntercept);
            this.grpGeology.Controls.Add(this.txtmSlope);
            this.grpGeology.Controls.Add(this.btnGraphScaledDistance);
            this.grpGeology.Location = new System.Drawing.Point(12, 207);
            this.grpGeology.Name = "grpGeology";
            this.grpGeology.Size = new System.Drawing.Size(400, 162);
            this.grpGeology.TabIndex = 10;
            this.grpGeology.Text = "Geology and Structure";
            // 
            // lblmSlope
            // 
            this.lblmSlope.Location = new System.Drawing.Point(268, 81);
            this.lblmSlope.Name = "lblmSlope";
            this.lblmSlope.Size = new System.Drawing.Size(49, 13);
            this.lblmSlope.TabIndex = 28;
            this.lblmSlope.Text = "Slope (m):";
            // 
            // lblKIntercept
            // 
            this.lblKIntercept.Location = new System.Drawing.Point(115, 81);
            this.lblKIntercept.Name = "lblKIntercept";
            this.lblKIntercept.Size = new System.Drawing.Size(66, 13);
            this.lblKIntercept.TabIndex = 27;
            this.lblKIntercept.Text = "Intercept (K):";
            // 
            // txtGeologyDensity
            // 
            this.txtGeologyDensity.Location = new System.Drawing.Point(150, 26);
            this.txtGeologyDensity.Name = "txtGeologyDensity";
            this.txtGeologyDensity.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.txtGeologyDensity.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtGeologyDensity.Properties.Appearance.Options.UseBackColor = true;
            this.txtGeologyDensity.Properties.Appearance.Options.UseFont = true;
            this.txtGeologyDensity.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtGeologyDensity.Size = new System.Drawing.Size(230, 20);
            this.txtGeologyDensity.TabIndex = 12;
            this.txtGeologyDensity.EditValueChanged += new System.EventHandler(this.txtGeologyDensity_TextChanged);
            this.txtGeologyDensity.Validating += new System.ComponentModel.CancelEventHandler(this.txtGeologyDensity_Validating);
            // 
            // txtRMR
            // 
            this.txtRMR.Location = new System.Drawing.Point(70, 137);
            this.txtRMR.Name = "txtRMR";
            this.txtRMR.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.txtRMR.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtRMR.Properties.Appearance.Options.UseBackColor = true;
            this.txtRMR.Properties.Appearance.Options.UseFont = true;
            this.txtRMR.Size = new System.Drawing.Size(55, 20);
            this.txtRMR.TabIndex = 18;
            this.txtRMR.EditValueChanged += new System.EventHandler(this.txtRMR_TextChanged);
            // 
            // txtRQD
            // 
            this.txtRQD.Location = new System.Drawing.Point(190, 136);
            this.txtRQD.Name = "txtRQD";
            this.txtRQD.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.txtRQD.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtRQD.Properties.Appearance.Options.UseBackColor = true;
            this.txtRQD.Properties.Appearance.Options.UseFont = true;
            this.txtRQD.Size = new System.Drawing.Size(55, 20);
            this.txtRQD.TabIndex = 20;
            this.txtRQD.EditValueChanged += new System.EventHandler(this.txtRQD_TextChanged);
            // 
            // txtSpecificVolume
            // 
            this.txtSpecificVolume.Location = new System.Drawing.Point(150, 52);
            this.txtSpecificVolume.Name = "txtSpecificVolume";
            this.txtSpecificVolume.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.txtSpecificVolume.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtSpecificVolume.Properties.Appearance.Options.UseBackColor = true;
            this.txtSpecificVolume.Properties.Appearance.Options.UseFont = true;
            this.txtSpecificVolume.Properties.ReadOnly = true;
            this.txtSpecificVolume.Size = new System.Drawing.Size(230, 20);
            this.txtSpecificVolume.TabIndex = 14;
            // 
            // txtJRC
            // 
            this.txtJRC.Location = new System.Drawing.Point(307, 136);
            this.txtJRC.Name = "txtJRC";
            this.txtJRC.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.txtJRC.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtJRC.Properties.Appearance.Options.UseBackColor = true;
            this.txtJRC.Properties.Appearance.Options.UseFont = true;
            this.txtJRC.Size = new System.Drawing.Size(55, 20);
            this.txtJRC.TabIndex = 22;
            this.txtJRC.EditValueChanged += new System.EventHandler(this.txtJRC_TextChanged);
            // 
            // btnRMR
            // 
            this.btnRMR.Appearance.Font = new System.Drawing.Font("Tahoma", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRMR.Appearance.ForeColor = System.Drawing.Color.DarkBlue;
            this.btnRMR.Appearance.Options.UseFont = true;
            this.btnRMR.Appearance.Options.UseForeColor = true;
            this.btnRMR.Location = new System.Drawing.Point(127, 137);
            this.btnRMR.Name = "btnRMR";
            this.btnRMR.Size = new System.Drawing.Size(18, 20);
            this.btnRMR.TabIndex = 19;
            this.btnRMR.Text = "A";
            this.btnRMR.Click += new System.EventHandler(this.btnRMR_Click);
            // 
            // btnRQD
            // 
            this.btnRQD.Appearance.Font = new System.Drawing.Font("Tahoma", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRQD.Appearance.ForeColor = System.Drawing.Color.DarkBlue;
            this.btnRQD.Appearance.Options.UseFont = true;
            this.btnRQD.Appearance.Options.UseForeColor = true;
            this.btnRQD.Location = new System.Drawing.Point(247, 136);
            this.btnRQD.Name = "btnRQD";
            this.btnRQD.Size = new System.Drawing.Size(18, 20);
            this.btnRQD.TabIndex = 21;
            this.btnRQD.Text = "A";
            this.btnRQD.Click += new System.EventHandler(this.btnRQD_Click);
            // 
            // btnJRC
            // 
            this.btnJRC.Appearance.Font = new System.Drawing.Font("Tahoma", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnJRC.Appearance.ForeColor = System.Drawing.Color.DarkBlue;
            this.btnJRC.Appearance.Options.UseFont = true;
            this.btnJRC.Appearance.Options.UseForeColor = true;
            this.btnJRC.Location = new System.Drawing.Point(364, 136);
            this.btnJRC.Name = "btnJRC";
            this.btnJRC.Size = new System.Drawing.Size(18, 20);
            this.btnJRC.TabIndex = 23;
            this.btnJRC.Text = "A";
            this.btnJRC.Click += new System.EventHandler(this.btnJRC_Click);
            // 
            // lblGeologyDensity
            // 
            this.lblGeologyDensity.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lblGeologyDensity.Appearance.Options.UseFont = true;
            this.lblGeologyDensity.Location = new System.Drawing.Point(43, 29);
            this.lblGeologyDensity.Name = "lblGeologyDensity";
            this.lblGeologyDensity.Size = new System.Drawing.Size(101, 13);
            this.lblGeologyDensity.TabIndex = 11;
            this.lblGeologyDensity.Text = "Bulk Density (kg/m³):";
            // 
            // lblRMR
            // 
            this.lblRMR.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lblRMR.Appearance.Options.UseFont = true;
            this.lblRMR.Location = new System.Drawing.Point(38, 140);
            this.lblRMR.Name = "lblRMR";
            this.lblRMR.Size = new System.Drawing.Size(26, 13);
            this.lblRMR.TabIndex = 17;
            this.lblRMR.Text = "RMR:";
            // 
            // lblRQD
            // 
            this.lblRQD.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lblRQD.Appearance.Options.UseFont = true;
            this.lblRQD.Location = new System.Drawing.Point(159, 140);
            this.lblRQD.Name = "lblRQD";
            this.lblRQD.Size = new System.Drawing.Size(26, 13);
            this.lblRQD.TabIndex = 19;
            this.lblRQD.Text = "RQD:";
            // 
            // lblSpecificDensity
            // 
            this.lblSpecificDensity.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lblSpecificDensity.Appearance.Options.UseFont = true;
            this.lblSpecificDensity.Location = new System.Drawing.Point(26, 55);
            this.lblSpecificDensity.Name = "lblSpecificDensity";
            this.lblSpecificDensity.Size = new System.Drawing.Size(119, 13);
            this.lblSpecificDensity.TabIndex = 13;
            this.lblSpecificDensity.Text = "Specific Volume (mL/gm):";
            // 
            // lblJRC
            // 
            this.lblJRC.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lblJRC.Appearance.Options.UseFont = true;
            this.lblJRC.Location = new System.Drawing.Point(278, 140);
            this.lblJRC.Name = "lblJRC";
            this.lblJRC.Size = new System.Drawing.Size(23, 13);
            this.lblJRC.TabIndex = 21;
            this.lblJRC.Text = "JRC:";
            // 
            // lblDecayParameters
            // 
            this.lblDecayParameters.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lblDecayParameters.Appearance.Options.UseFont = true;
            this.lblDecayParameters.Location = new System.Drawing.Point(20, 81);
            this.lblDecayParameters.Name = "lblDecayParameters";
            this.lblDecayParameters.Size = new System.Drawing.Size(68, 13);
            this.lblDecayParameters.TabIndex = 24;
            this.lblDecayParameters.Text = "Decay Values:";
            // 
            // txtKIntercept
            // 
            this.txtKIntercept.Location = new System.Drawing.Point(187, 78);
            this.txtKIntercept.Name = "txtKIntercept";
            this.txtKIntercept.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.txtKIntercept.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtKIntercept.Properties.Appearance.Options.UseBackColor = true;
            this.txtKIntercept.Properties.Appearance.Options.UseFont = true;
            this.txtKIntercept.Size = new System.Drawing.Size(69, 20);
            this.txtKIntercept.TabIndex = 25;
            this.txtKIntercept.ToolTip = "k (Intercept)";
            // 
            // txtmSlope
            // 
            this.txtmSlope.Location = new System.Drawing.Point(325, 78);
            this.txtmSlope.Name = "txtmSlope";
            this.txtmSlope.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.txtmSlope.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtmSlope.Properties.Appearance.Options.UseBackColor = true;
            this.txtmSlope.Properties.Appearance.Options.UseFont = true;
            this.txtmSlope.Size = new System.Drawing.Size(55, 20);
            this.txtmSlope.TabIndex = 26;
            this.txtmSlope.ToolTip = "m (Slope)";
            // 
            // btnGraphScaledDistance
            // 
            this.btnGraphScaledDistance.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGraphScaledDistance.Appearance.ForeColor = System.Drawing.Color.Black;
            this.btnGraphScaledDistance.Appearance.Options.UseFont = true;
            this.btnGraphScaledDistance.Appearance.Options.UseForeColor = true;
            this.btnGraphScaledDistance.Location = new System.Drawing.Point(187, 103);
            this.btnGraphScaledDistance.Name = "btnGraphScaledDistance";
            this.btnGraphScaledDistance.Size = new System.Drawing.Size(193, 23);
            this.btnGraphScaledDistance.TabIndex = 27;
            this.btnGraphScaledDistance.Text = "Graph Scaled Distance";
            this.btnGraphScaledDistance.Click += new System.EventHandler(this.btnGraphScaledDistance_Click);
            // 
            // grpLocalStrengths
            // 
            this.grpLocalStrengths.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpLocalStrengths.Appearance.Options.UseFont = true;
            this.grpLocalStrengths.AppearanceCaption.BorderColor = System.Drawing.Color.Gainsboro;
            this.grpLocalStrengths.AppearanceCaption.Options.UseBorderColor = true;
            this.grpLocalStrengths.Controls.Add(this.txtStaticTensile);
            this.grpLocalStrengths.Controls.Add(this.txtStaticCompressive);
            this.grpLocalStrengths.Controls.Add(this.txtDynamicTensile);
            this.grpLocalStrengths.Controls.Add(this.txtDynamicCompressive);
            this.grpLocalStrengths.Controls.Add(this.txtInSituTensile);
            this.grpLocalStrengths.Controls.Add(this.txtInSituCompressive);
            this.grpLocalStrengths.Controls.Add(this.lblStaticTensile);
            this.grpLocalStrengths.Controls.Add(this.lblStaticCompressive);
            this.grpLocalStrengths.Controls.Add(this.lblDynamicTensile);
            this.grpLocalStrengths.Controls.Add(this.lblDynamicCompressive);
            this.grpLocalStrengths.Controls.Add(this.lblInSituTensile);
            this.grpLocalStrengths.Controls.Add(this.lblInSituCompressive);
            this.grpLocalStrengths.Location = new System.Drawing.Point(422, 284);
            this.grpLocalStrengths.Name = "grpLocalStrengths";
            this.grpLocalStrengths.Size = new System.Drawing.Size(400, 185);
            this.grpLocalStrengths.TabIndex = 38;
            this.grpLocalStrengths.Text = "Local Strength Values";
            // 
            // txtStaticTensile
            // 
            this.txtStaticTensile.Location = new System.Drawing.Point(230, 26);
            this.txtStaticTensile.Name = "txtStaticTensile";
            this.txtStaticTensile.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.txtStaticTensile.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtStaticTensile.Properties.Appearance.Options.UseBackColor = true;
            this.txtStaticTensile.Properties.Appearance.Options.UseFont = true;
            this.txtStaticTensile.Size = new System.Drawing.Size(150, 20);
            this.txtStaticTensile.TabIndex = 40;
            this.txtStaticTensile.EditValueChanged += new System.EventHandler(this.txtStaticTensile_TextChanged);
            // 
            // txtStaticCompressive
            // 
            this.txtStaticCompressive.Location = new System.Drawing.Point(230, 52);
            this.txtStaticCompressive.Name = "txtStaticCompressive";
            this.txtStaticCompressive.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.txtStaticCompressive.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtStaticCompressive.Properties.Appearance.Options.UseBackColor = true;
            this.txtStaticCompressive.Properties.Appearance.Options.UseFont = true;
            this.txtStaticCompressive.Size = new System.Drawing.Size(150, 20);
            this.txtStaticCompressive.TabIndex = 42;
            this.txtStaticCompressive.EditValueChanged += new System.EventHandler(this.txtStaticCompressive_TextChanged);
            // 
            // txtDynamicTensile
            // 
            this.txtDynamicTensile.Location = new System.Drawing.Point(230, 78);
            this.txtDynamicTensile.Name = "txtDynamicTensile";
            this.txtDynamicTensile.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.txtDynamicTensile.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtDynamicTensile.Properties.Appearance.Options.UseBackColor = true;
            this.txtDynamicTensile.Properties.Appearance.Options.UseFont = true;
            this.txtDynamicTensile.Properties.ReadOnly = true;
            this.txtDynamicTensile.Size = new System.Drawing.Size(150, 20);
            this.txtDynamicTensile.TabIndex = 44;
            // 
            // txtDynamicCompressive
            // 
            this.txtDynamicCompressive.Location = new System.Drawing.Point(230, 104);
            this.txtDynamicCompressive.Name = "txtDynamicCompressive";
            this.txtDynamicCompressive.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.txtDynamicCompressive.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtDynamicCompressive.Properties.Appearance.Options.UseBackColor = true;
            this.txtDynamicCompressive.Properties.Appearance.Options.UseFont = true;
            this.txtDynamicCompressive.Properties.ReadOnly = true;
            this.txtDynamicCompressive.Size = new System.Drawing.Size(150, 20);
            this.txtDynamicCompressive.TabIndex = 46;
            // 
            // txtInSituTensile
            // 
            this.txtInSituTensile.Location = new System.Drawing.Point(230, 130);
            this.txtInSituTensile.Name = "txtInSituTensile";
            this.txtInSituTensile.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.txtInSituTensile.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtInSituTensile.Properties.Appearance.Options.UseBackColor = true;
            this.txtInSituTensile.Properties.Appearance.Options.UseFont = true;
            this.txtInSituTensile.Size = new System.Drawing.Size(150, 20);
            this.txtInSituTensile.TabIndex = 48;
            this.txtInSituTensile.EditValueChanged += new System.EventHandler(this.txtInSituTensile_TextChanged);
            // 
            // txtInSituCompressive
            // 
            this.txtInSituCompressive.Location = new System.Drawing.Point(230, 156);
            this.txtInSituCompressive.Name = "txtInSituCompressive";
            this.txtInSituCompressive.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.txtInSituCompressive.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtInSituCompressive.Properties.Appearance.Options.UseBackColor = true;
            this.txtInSituCompressive.Properties.Appearance.Options.UseFont = true;
            this.txtInSituCompressive.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtInSituCompressive.Size = new System.Drawing.Size(150, 20);
            this.txtInSituCompressive.TabIndex = 50;
            this.txtInSituCompressive.EditValueChanged += new System.EventHandler(this.txtInSituCompressive_TextChanged);
            // 
            // lblStaticTensile
            // 
            this.lblStaticTensile.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lblStaticTensile.Appearance.Options.UseFont = true;
            this.lblStaticTensile.Location = new System.Drawing.Point(52, 31);
            this.lblStaticTensile.Name = "lblStaticTensile";
            this.lblStaticTensile.Size = new System.Drawing.Size(172, 13);
            this.lblStaticTensile.TabIndex = 39;
            this.lblStaticTensile.Text = "Static Tensile Strength - UTS (MPa):";
            this.lblStaticTensile.Click += new System.EventHandler(this.lblStaticTensile_Click);
            // 
            // lblStaticCompressive
            // 
            this.lblStaticCompressive.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lblStaticCompressive.Appearance.Options.UseFont = true;
            this.lblStaticCompressive.Location = new System.Drawing.Point(23, 55);
            this.lblStaticCompressive.Name = "lblStaticCompressive";
            this.lblStaticCompressive.Size = new System.Drawing.Size(201, 13);
            this.lblStaticCompressive.TabIndex = 41;
            this.lblStaticCompressive.Text = "Static Compressive Strength - UCS (MPa):";
            // 
            // lblDynamicTensile
            // 
            this.lblDynamicTensile.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lblDynamicTensile.Appearance.Options.UseFont = true;
            this.lblDynamicTensile.Location = new System.Drawing.Point(68, 81);
            this.lblDynamicTensile.Name = "lblDynamicTensile";
            this.lblDynamicTensile.Size = new System.Drawing.Size(156, 13);
            this.lblDynamicTensile.TabIndex = 43;
            this.lblDynamicTensile.Text = "Dynamic Tensile Strength (MPa):";
            // 
            // lblDynamicCompressive
            // 
            this.lblDynamicCompressive.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lblDynamicCompressive.Appearance.Options.UseFont = true;
            this.lblDynamicCompressive.Location = new System.Drawing.Point(40, 107);
            this.lblDynamicCompressive.Name = "lblDynamicCompressive";
            this.lblDynamicCompressive.Size = new System.Drawing.Size(184, 13);
            this.lblDynamicCompressive.TabIndex = 45;
            this.lblDynamicCompressive.Text = "Dynamic Compressive Strength (MPa):";
            // 
            // lblInSituTensile
            // 
            this.lblInSituTensile.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lblInSituTensile.Appearance.Options.UseFont = true;
            this.lblInSituTensile.Location = new System.Drawing.Point(76, 133);
            this.lblInSituTensile.Name = "lblInSituTensile";
            this.lblInSituTensile.Size = new System.Drawing.Size(148, 13);
            this.lblInSituTensile.TabIndex = 47;
            this.lblInSituTensile.Text = "In-Situ Tensile Strength (MPa):";
            // 
            // lblInSituCompressive
            // 
            this.lblInSituCompressive.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lblInSituCompressive.Appearance.Options.UseFont = true;
            this.lblInSituCompressive.Location = new System.Drawing.Point(48, 159);
            this.lblInSituCompressive.Name = "lblInSituCompressive";
            this.lblInSituCompressive.Size = new System.Drawing.Size(176, 13);
            this.lblInSituCompressive.TabIndex = 49;
            this.lblInSituCompressive.Text = "In-Situ Compressive Strength (MPa):";
            // 
            // grpDynamicChar
            // 
            this.grpDynamicChar.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpDynamicChar.Appearance.Options.UseFont = true;
            this.grpDynamicChar.AppearanceCaption.BorderColor = System.Drawing.Color.Gainsboro;
            this.grpDynamicChar.AppearanceCaption.Options.UseBorderColor = true;
            this.grpDynamicChar.Controls.Add(this.txtDynamicYoungsModulus);
            this.grpDynamicChar.Controls.Add(this.txtDynamicBulkModulus);
            this.grpDynamicChar.Controls.Add(this.txtDynamicShearModulus);
            this.grpDynamicChar.Controls.Add(this.txtDynamicPoissonsRatio);
            this.grpDynamicChar.Controls.Add(this.txtFractureIndex);
            this.grpDynamicChar.Controls.Add(this.txtDynamicPWaveVelocity);
            this.grpDynamicChar.Controls.Add(this.txtDynamicSWaveVelocity);
            this.grpDynamicChar.Controls.Add(this.lblDynamicYoungsModulus);
            this.grpDynamicChar.Controls.Add(this.lblDynamicBulkModulus);
            this.grpDynamicChar.Controls.Add(this.lblDynamicShearModulus);
            this.grpDynamicChar.Controls.Add(this.lblDynamicPoissonsRatio);
            this.grpDynamicChar.Controls.Add(this.lblFractureIndex);
            this.grpDynamicChar.Controls.Add(this.lblDynamicPWaveVelocity);
            this.grpDynamicChar.Controls.Add(this.lblDynamicSWaveVelocity);
            this.grpDynamicChar.Location = new System.Drawing.Point(422, 68);
            this.grpDynamicChar.Name = "grpDynamicChar";
            this.grpDynamicChar.Size = new System.Drawing.Size(400, 210);
            this.grpDynamicChar.TabIndex = 23;
            this.grpDynamicChar.Text = "Dynamic Characteristics";
            // 
            // txtDynamicYoungsModulus
            // 
            this.txtDynamicYoungsModulus.Location = new System.Drawing.Point(230, 26);
            this.txtDynamicYoungsModulus.Name = "txtDynamicYoungsModulus";
            this.txtDynamicYoungsModulus.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.txtDynamicYoungsModulus.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtDynamicYoungsModulus.Properties.Appearance.Options.UseBackColor = true;
            this.txtDynamicYoungsModulus.Properties.Appearance.Options.UseFont = true;
            this.txtDynamicYoungsModulus.Size = new System.Drawing.Size(150, 20);
            this.txtDynamicYoungsModulus.TabIndex = 25;
            this.txtDynamicYoungsModulus.EditValueChanged += new System.EventHandler(this.txtDynamicYoungsModulus_TextChanged);
            // 
            // txtDynamicBulkModulus
            // 
            this.txtDynamicBulkModulus.Location = new System.Drawing.Point(230, 52);
            this.txtDynamicBulkModulus.Name = "txtDynamicBulkModulus";
            this.txtDynamicBulkModulus.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.txtDynamicBulkModulus.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtDynamicBulkModulus.Properties.Appearance.Options.UseBackColor = true;
            this.txtDynamicBulkModulus.Properties.Appearance.Options.UseFont = true;
            this.txtDynamicBulkModulus.Size = new System.Drawing.Size(150, 20);
            this.txtDynamicBulkModulus.TabIndex = 27;
            this.txtDynamicBulkModulus.EditValueChanged += new System.EventHandler(this.txtDynamicBulkModulus_TextChanged);
            // 
            // txtDynamicShearModulus
            // 
            this.txtDynamicShearModulus.Location = new System.Drawing.Point(230, 78);
            this.txtDynamicShearModulus.Name = "txtDynamicShearModulus";
            this.txtDynamicShearModulus.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.txtDynamicShearModulus.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtDynamicShearModulus.Properties.Appearance.Options.UseBackColor = true;
            this.txtDynamicShearModulus.Properties.Appearance.Options.UseFont = true;
            this.txtDynamicShearModulus.Size = new System.Drawing.Size(150, 20);
            this.txtDynamicShearModulus.TabIndex = 29;
            this.txtDynamicShearModulus.EditValueChanged += new System.EventHandler(this.txtDynamicShearModulus_TextChanged);
            // 
            // txtDynamicPoissonsRatio
            // 
            this.txtDynamicPoissonsRatio.Location = new System.Drawing.Point(230, 104);
            this.txtDynamicPoissonsRatio.Name = "txtDynamicPoissonsRatio";
            this.txtDynamicPoissonsRatio.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.txtDynamicPoissonsRatio.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtDynamicPoissonsRatio.Properties.Appearance.Options.UseBackColor = true;
            this.txtDynamicPoissonsRatio.Properties.Appearance.Options.UseFont = true;
            this.txtDynamicPoissonsRatio.Size = new System.Drawing.Size(150, 20);
            this.txtDynamicPoissonsRatio.TabIndex = 31;
            this.txtDynamicPoissonsRatio.EditValueChanged += new System.EventHandler(this.txtDynamicPoissonsRatio_TextChanged);
            // 
            // txtFractureIndex
            // 
            this.txtFractureIndex.Location = new System.Drawing.Point(230, 130);
            this.txtFractureIndex.Name = "txtFractureIndex";
            this.txtFractureIndex.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.txtFractureIndex.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtFractureIndex.Properties.Appearance.Options.UseBackColor = true;
            this.txtFractureIndex.Properties.Appearance.Options.UseFont = true;
            this.txtFractureIndex.Size = new System.Drawing.Size(150, 20);
            this.txtFractureIndex.TabIndex = 33;
            this.txtFractureIndex.EditValueChanged += new System.EventHandler(this.txtFractureIndex_TextChanged);
            // 
            // txtDynamicPWaveVelocity
            // 
            this.txtDynamicPWaveVelocity.Location = new System.Drawing.Point(230, 156);
            this.txtDynamicPWaveVelocity.Name = "txtDynamicPWaveVelocity";
            this.txtDynamicPWaveVelocity.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.txtDynamicPWaveVelocity.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtDynamicPWaveVelocity.Properties.Appearance.Options.UseBackColor = true;
            this.txtDynamicPWaveVelocity.Properties.Appearance.Options.UseFont = true;
            this.txtDynamicPWaveVelocity.Properties.ReadOnly = true;
            this.txtDynamicPWaveVelocity.Size = new System.Drawing.Size(150, 20);
            this.txtDynamicPWaveVelocity.TabIndex = 35;
            this.txtDynamicPWaveVelocity.TabStop = false;
            // 
            // txtDynamicSWaveVelocity
            // 
            this.txtDynamicSWaveVelocity.Location = new System.Drawing.Point(230, 182);
            this.txtDynamicSWaveVelocity.Name = "txtDynamicSWaveVelocity";
            this.txtDynamicSWaveVelocity.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.txtDynamicSWaveVelocity.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtDynamicSWaveVelocity.Properties.Appearance.Options.UseBackColor = true;
            this.txtDynamicSWaveVelocity.Properties.Appearance.Options.UseFont = true;
            this.txtDynamicSWaveVelocity.Properties.ReadOnly = true;
            this.txtDynamicSWaveVelocity.Size = new System.Drawing.Size(150, 20);
            this.txtDynamicSWaveVelocity.TabIndex = 37;
            this.txtDynamicSWaveVelocity.TabStop = false;
            // 
            // lblDynamicYoungsModulus
            // 
            this.lblDynamicYoungsModulus.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lblDynamicYoungsModulus.Appearance.Options.UseFont = true;
            this.lblDynamicYoungsModulus.Location = new System.Drawing.Point(111, 29);
            this.lblDynamicYoungsModulus.Name = "lblDynamicYoungsModulus";
            this.lblDynamicYoungsModulus.Size = new System.Drawing.Size(113, 13);
            this.lblDynamicYoungsModulus.TabIndex = 24;
            this.lblDynamicYoungsModulus.Text = "Young\'s Modulus (GPa):";
            // 
            // lblDynamicBulkModulus
            // 
            this.lblDynamicBulkModulus.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lblDynamicBulkModulus.Appearance.Options.UseFont = true;
            this.lblDynamicBulkModulus.Location = new System.Drawing.Point(129, 55);
            this.lblDynamicBulkModulus.Name = "lblDynamicBulkModulus";
            this.lblDynamicBulkModulus.Size = new System.Drawing.Size(95, 13);
            this.lblDynamicBulkModulus.TabIndex = 26;
            this.lblDynamicBulkModulus.Text = "Bulk Modulus (GPa):";
            // 
            // lblDynamicShearModulus
            // 
            this.lblDynamicShearModulus.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lblDynamicShearModulus.Appearance.Options.UseFont = true;
            this.lblDynamicShearModulus.Location = new System.Drawing.Point(120, 82);
            this.lblDynamicShearModulus.Name = "lblDynamicShearModulus";
            this.lblDynamicShearModulus.Size = new System.Drawing.Size(104, 13);
            this.lblDynamicShearModulus.TabIndex = 28;
            this.lblDynamicShearModulus.Text = "Shear Modulus (GPa):";
            // 
            // lblDynamicPoissonsRatio
            // 
            this.lblDynamicPoissonsRatio.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lblDynamicPoissonsRatio.Appearance.Options.UseFont = true;
            this.lblDynamicPoissonsRatio.Location = new System.Drawing.Point(149, 107);
            this.lblDynamicPoissonsRatio.Name = "lblDynamicPoissonsRatio";
            this.lblDynamicPoissonsRatio.Size = new System.Drawing.Size(75, 13);
            this.lblDynamicPoissonsRatio.TabIndex = 30;
            this.lblDynamicPoissonsRatio.Text = "Poisson\'s Ratio:";
            // 
            // lblFractureIndex
            // 
            this.lblFractureIndex.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lblFractureIndex.Appearance.Options.UseFont = true;
            this.lblFractureIndex.Location = new System.Drawing.Point(148, 133);
            this.lblFractureIndex.Name = "lblFractureIndex";
            this.lblFractureIndex.Size = new System.Drawing.Size(76, 13);
            this.lblFractureIndex.TabIndex = 32;
            this.lblFractureIndex.Text = "Fracture Index:";
            // 
            // lblDynamicPWaveVelocity
            // 
            this.lblDynamicPWaveVelocity.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lblDynamicPWaveVelocity.Appearance.Options.UseFont = true;
            this.lblDynamicPWaveVelocity.Location = new System.Drawing.Point(114, 159);
            this.lblDynamicPWaveVelocity.Name = "lblDynamicPWaveVelocity";
            this.lblDynamicPWaveVelocity.Size = new System.Drawing.Size(110, 13);
            this.lblDynamicPWaveVelocity.TabIndex = 34;
            this.lblDynamicPWaveVelocity.Text = "P-Wave Velocity (m/s):";
            // 
            // lblDynamicSWaveVelocity
            // 
            this.lblDynamicSWaveVelocity.Appearance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lblDynamicSWaveVelocity.Appearance.Options.UseFont = true;
            this.lblDynamicSWaveVelocity.Location = new System.Drawing.Point(114, 185);
            this.lblDynamicSWaveVelocity.Name = "lblDynamicSWaveVelocity";
            this.lblDynamicSWaveVelocity.Size = new System.Drawing.Size(110, 13);
            this.lblDynamicSWaveVelocity.TabIndex = 36;
            this.lblDynamicSWaveVelocity.Text = "S-Wave Velocity (m/s):";
            // 
            // cboSavedRecords
            // 
            this.cboSavedRecords.Location = new System.Drawing.Point(8, 44);
            this.cboSavedRecords.Name = "cboSavedRecords";
            this.cboSavedRecords.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cboSavedRecords.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboSavedRecords.Properties.Appearance.ForeColor = System.Drawing.Color.Black;
            this.cboSavedRecords.Properties.Appearance.Options.UseBackColor = true;
            this.cboSavedRecords.Properties.Appearance.Options.UseFont = true;
            this.cboSavedRecords.Properties.Appearance.Options.UseForeColor = true;
            this.cboSavedRecords.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cboSavedRecords.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.cboSavedRecords.Size = new System.Drawing.Size(304, 20);
            this.cboSavedRecords.TabIndex = 54;
            this.cboSavedRecords.SelectedIndexChanged += new System.EventHandler(this.cboSavedRecords_SelectedIndexChanged);
            // 
            // btnNewRecord
            // 
            this.btnNewRecord.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNewRecord.Appearance.ForeColor = System.Drawing.Color.Black;
            this.btnNewRecord.Appearance.Options.UseFont = true;
            this.btnNewRecord.Appearance.Options.UseForeColor = true;
            this.btnNewRecord.Location = new System.Drawing.Point(8, 70);
            this.btnNewRecord.Name = "btnNewRecord";
            this.btnNewRecord.Size = new System.Drawing.Size(68, 20);
            this.btnNewRecord.TabIndex = 3;
            this.btnNewRecord.Text = "&New";
            this.btnNewRecord.Click += new System.EventHandler(this.btnNewRecord_Click);
            // 
            // btnAddRecord
            // 
            this.btnAddRecord.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddRecord.Appearance.ForeColor = System.Drawing.Color.Black;
            this.btnAddRecord.Appearance.Options.UseFont = true;
            this.btnAddRecord.Appearance.Options.UseForeColor = true;
            this.btnAddRecord.Location = new System.Drawing.Point(318, 44);
            this.btnAddRecord.Name = "btnAddRecord";
            this.btnAddRecord.Size = new System.Drawing.Size(68, 20);
            this.btnAddRecord.TabIndex = 4;
            this.btnAddRecord.Text = "&Add";
            this.btnAddRecord.Click += new System.EventHandler(this.btnAddRecord_Click);
            // 
            // btnUpdateRecord
            // 
            this.btnUpdateRecord.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdateRecord.Appearance.ForeColor = System.Drawing.Color.Black;
            this.btnUpdateRecord.Appearance.Options.UseFont = true;
            this.btnUpdateRecord.Appearance.Options.UseForeColor = true;
            this.btnUpdateRecord.Location = new System.Drawing.Point(82, 70);
            this.btnUpdateRecord.Name = "btnUpdateRecord";
            this.btnUpdateRecord.Size = new System.Drawing.Size(68, 20);
            this.btnUpdateRecord.TabIndex = 5;
            this.btnUpdateRecord.Text = "&Update";
            this.btnUpdateRecord.Click += new System.EventHandler(this.btnUpdateRecord_Click);
            // 
            // btnDeleteRecord
            // 
            this.btnDeleteRecord.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteRecord.Appearance.ForeColor = System.Drawing.Color.Black;
            this.btnDeleteRecord.Appearance.Options.UseFont = true;
            this.btnDeleteRecord.Appearance.Options.UseForeColor = true;
            this.btnDeleteRecord.Location = new System.Drawing.Point(156, 70);
            this.btnDeleteRecord.Name = "btnDeleteRecord";
            this.btnDeleteRecord.Size = new System.Drawing.Size(68, 20);
            this.btnDeleteRecord.TabIndex = 5;
            this.btnDeleteRecord.Text = "&Delete";
            this.btnDeleteRecord.Click += new System.EventHandler(this.btnDeleteRecord_Click);
            // 
            // grpSavedRecords
            // 
            this.grpSavedRecords.Appearance.BackColor = System.Drawing.Color.WhiteSmoke;
            this.grpSavedRecords.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpSavedRecords.Appearance.ForeColor = System.Drawing.Color.Black;
            this.grpSavedRecords.Appearance.Options.UseBackColor = true;
            this.grpSavedRecords.Appearance.Options.UseFont = true;
            this.grpSavedRecords.Appearance.Options.UseForeColor = true;
            this.grpSavedRecords.AppearanceCaption.BorderColor = System.Drawing.Color.Gainsboro;
            this.grpSavedRecords.AppearanceCaption.Options.UseBorderColor = true;
            this.grpSavedRecords.Controls.Add(this.btnExporttoExcel);
            this.grpSavedRecords.Controls.Add(this.label1);
            this.grpSavedRecords.Controls.Add(this.cboSavedRecords);
            this.grpSavedRecords.Controls.Add(this.btnNewRecord);
            this.grpSavedRecords.Controls.Add(this.btnAddRecord);
            this.grpSavedRecords.Controls.Add(this.btnUpdateRecord);
            this.grpSavedRecords.Controls.Add(this.btnDeleteRecord);
            this.grpSavedRecords.Location = new System.Drawing.Point(422, 475);
            this.grpSavedRecords.Name = "grpSavedRecords";
            this.grpSavedRecords.Size = new System.Drawing.Size(399, 103);
            this.grpSavedRecords.TabIndex = 53;
            this.grpSavedRecords.Text = "Saved Records:";
            // 
            // btnExporttoExcel
            // 
            this.btnExporttoExcel.Appearance.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.btnExporttoExcel.Appearance.ForeColor = System.Drawing.Color.Black;
            this.btnExporttoExcel.Appearance.Options.UseFont = true;
            this.btnExporttoExcel.Appearance.Options.UseForeColor = true;
            this.btnExporttoExcel.Location = new System.Drawing.Point(256, 70);
            this.btnExporttoExcel.Name = "btnExporttoExcel";
            this.btnExporttoExcel.Size = new System.Drawing.Size(130, 20);
            this.btnExporttoExcel.TabIndex = 505;
            this.btnExporttoExcel.Text = "&Export to Excel";
            this.btnExporttoExcel.Click += new System.EventHandler(this.button1_Click);
            // 
            // label1
            // 
            this.label1.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Appearance.Options.UseFont = true;
            this.label1.Location = new System.Drawing.Point(5, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(79, 13);
            this.label1.TabIndex = 8;
            this.label1.Text = "Rock/Ore Name:";
            // 
            // btnHelp
            // 
            this.btnHelp.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.btnHelp.ForeColor = System.Drawing.Color.Black;
            this.btnHelp.Location = new System.Drawing.Point(746, 38);
            this.btnHelp.Name = "btnHelp";
            this.btnHelp.Size = new System.Drawing.Size(72, 24);
            this.btnHelp.TabIndex = 506;
            this.btnHelp.Text = "&Help";
            this.btnHelp.UseVisualStyleBackColor = true;
            this.btnHelp.Click += new System.EventHandler(this.btnHelp_Click);
            // 
            // progressBarSave
            // 
            this.progressBarSave.Location = new System.Drawing.Point(16, 735);
            this.progressBarSave.Name = "progressBarSave";
            this.progressBarSave.Size = new System.Drawing.Size(400, 27);
            this.progressBarSave.TabIndex = 400;
            this.progressBarSave.Visible = false;
            // 
            // Form1
            // 
            this.Appearance.BackColor = System.Drawing.Color.Gainsboro;
            this.Appearance.Options.UseBackColor = true;
            this.Appearance.Options.UseFont = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(833, 776);
            this.Controls.Add(this.progressBarSave);
            this.Controls.Add(this.btnHelp);
            this.Controls.Add(this.grpSavedRecords);
            this.Controls.Add(this.grpDynamicChar);
            this.Controls.Add(this.grpLocalStrengths);
            this.Controls.Add(this.grpGeology);
            this.Controls.Add(this.grpRockInfo);
            this.Controls.Add(this.grpVelocityInput);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.grpResults);
            this.Controls.Add(this.grpInput);
            this.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.IconOptions.Image = ((System.Drawing.Image)(resources.GetObject("Form1.IconOptions.Image")));
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Rock/Ore Properties Database Analyzer";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grpInput)).EndInit();
            this.grpInput.ResumeLayout(false);
            this.grpInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtDistance.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDensity.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPoissonsRatio.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtYoungsModulus.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpResults)).EndInit();
            this.grpResults.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridResults)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpVelocityInput)).EndInit();
            this.grpVelocityInput.ResumeLayout(false);
            this.grpVelocityInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtVelocityDensity.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSWaveVelocity.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPWaveVelocity.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDistanceToFace.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpRockInfo)).EndInit();
            this.grpRockInfo.ResumeLayout(false);
            this.grpRockInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtRockName.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtAlias.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtRockType.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtInfoSource.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpGeology)).EndInit();
            this.grpGeology.ResumeLayout(false);
            this.grpGeology.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtGeologyDensity.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtRMR.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtRQD.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSpecificVolume.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtJRC.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtKIntercept.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtmSlope.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpLocalStrengths)).EndInit();
            this.grpLocalStrengths.ResumeLayout(false);
            this.grpLocalStrengths.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtStaticTensile.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtStaticCompressive.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDynamicTensile.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDynamicCompressive.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtInSituTensile.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtInSituCompressive.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpDynamicChar)).EndInit();
            this.grpDynamicChar.ResumeLayout(false);
            this.grpDynamicChar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtDynamicYoungsModulus.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDynamicBulkModulus.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDynamicShearModulus.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDynamicPoissonsRatio.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtFractureIndex.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDynamicPWaveVelocity.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDynamicSWaveVelocity.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboSavedRecords.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpSavedRecords)).EndInit();
            this.grpSavedRecords.ResumeLayout(false);
            this.grpSavedRecords.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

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
        private DevExpress.XtraEditors.TextEdit txtDistanceToFace;
        private DevExpress.XtraEditors.SimpleButton btnClearVelocity;
        private DevExpress.XtraEditors.SimpleButton btnCalculateFromVelocity;
        private DevExpress.XtraEditors.LabelControl lblVelocityDensity;
        private DevExpress.XtraEditors.LabelControl lblSWaveVelocity;
        private DevExpress.XtraEditors.LabelControl lblPWaveVelocity;
        private DevExpress.XtraEditors.LabelControl lblDistanceToFace;
        private DevExpress.XtraEditors.SimpleButton btnCopyToClipboard;
        private DevExpress.XtraEditors.GroupControl grpRockInfo;
        private DevExpress.XtraEditors.ComboBoxEdit txtRockName;
        private DevExpress.XtraEditors.TextEdit txtAlias;
        private DevExpress.XtraEditors.TextEdit txtRockType;
        private DevExpress.XtraEditors.TextEdit txtInfoSource;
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
        private DevExpress.XtraEditors.LabelControl lblDecayParameters;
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
        private DevExpress.XtraEditors.LabelControl lblDynamicYoungsModulus;
        private DevExpress.XtraEditors.LabelControl lblDynamicBulkModulus;
        private DevExpress.XtraEditors.LabelControl lblDynamicShearModulus;
        private DevExpress.XtraEditors.LabelControl lblDynamicPoissonsRatio;
        private DevExpress.XtraEditors.LabelControl lblFractureIndex;
        private DevExpress.XtraEditors.LabelControl lblDynamicPWaveVelocity;
        private DevExpress.XtraEditors.LabelControl lblDynamicSWaveVelocity;
        private DevExpress.XtraEditors.ComboBoxEdit cboSavedRecords;
        private DevExpress.XtraEditors.SimpleButton btnNewRecord;
        private DevExpress.XtraEditors.SimpleButton btnAddRecord;
        private DevExpress.XtraEditors.SimpleButton btnUpdateRecord;
        private DevExpress.XtraEditors.SimpleButton btnDeleteRecord;
        private DevExpress.XtraEditors.GroupControl grpSavedRecords;
        private System.Windows.Forms.Button btnHelp;
        private RockOrePropertiesDatabase.CustomProgressBar progressBarSave;
        private DevExpress.XtraEditors.LabelControl label1;
        private DevExpress.XtraEditors.SimpleButton btnExporttoExcel;        private DevExpress.XtraEditors.SimpleButton btnAIRockOreType;
        private LabelControl lblmSlope;
        private LabelControl lblKIntercept;
        private DevExpress.XtraEditors.SimpleButton btnGraphScaledDistance;
    }
}
