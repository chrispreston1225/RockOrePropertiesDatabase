using System.Windows.Forms;
using System.Drawing;

namespace RockOrePropertiesDatabase
{
    partial class Form1 : System.Windows.Forms.Form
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
            this.grpInput = new System.Windows.Forms.GroupBox();
            this.txtDistance = new System.Windows.Forms.TextBox();
            this.txtDensity = new System.Windows.Forms.TextBox();
            this.txtPoissonsRatio = new System.Windows.Forms.TextBox();
            this.txtYoungsModulus = new System.Windows.Forms.TextBox();
            this.lblDistance = new System.Windows.Forms.Label();
            this.lblDensity = new System.Windows.Forms.Label();
            this.lblPoissonsRatio = new System.Windows.Forms.Label();
            this.lblYoungsModulus = new System.Windows.Forms.Label();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.grpResults = new System.Windows.Forms.GroupBox();
            this.gridResults = new System.Windows.Forms.DataGridView();
            this.btnCopyToClipboard = new System.Windows.Forms.Button();
            this.btnSaveAs = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.grpVelocityInput = new System.Windows.Forms.GroupBox();
            this.txtVelocityDensity = new System.Windows.Forms.TextBox();
            this.txtSWaveVelocity = new System.Windows.Forms.TextBox();
            this.txtPWaveVelocity = new System.Windows.Forms.TextBox();
            this.txtDistanceToFace = new System.Windows.Forms.TextBox();
            this.btnClearVelocity = new System.Windows.Forms.Button();
            this.btnCalculateFromVelocity = new System.Windows.Forms.Button();
            this.lblVelocityDensity = new System.Windows.Forms.Label();
            this.lblSWaveVelocity = new System.Windows.Forms.Label();
            this.lblPWaveVelocity = new System.Windows.Forms.Label();
            this.lblDistanceToFace = new System.Windows.Forms.Label();
            this.grpRockInfo = new System.Windows.Forms.GroupBox();
            this.txtRockName = new System.Windows.Forms.TextBox();
            this.txtAlias = new System.Windows.Forms.TextBox();
            this.txtRockType = new System.Windows.Forms.TextBox();
            this.txtInfoSource = new System.Windows.Forms.TextBox();
            this.lblRockName = new System.Windows.Forms.Label();
            this.lblAlias = new System.Windows.Forms.Label();
            this.lblRockType = new System.Windows.Forms.Label();
            this.lblInfoSource = new System.Windows.Forms.Label();
            this.grpGeology = new System.Windows.Forms.GroupBox();
            this.txtGeologyDensity = new System.Windows.Forms.TextBox();
            this.txtRMR = new System.Windows.Forms.TextBox();
            this.txtRQD = new System.Windows.Forms.TextBox();
            this.txtSpecificDensity = new System.Windows.Forms.TextBox();
            this.txtJRC = new System.Windows.Forms.TextBox();
            this.btnGraphicsValues = new System.Windows.Forms.Button();
            this.btnEstimateValues = new System.Windows.Forms.Button();
            this.lblGeologyDensity = new System.Windows.Forms.Label();
            this.lblRMR = new System.Windows.Forms.Label();
            this.lblRQD = new System.Windows.Forms.Label();
            this.lblSpecificDensity = new System.Windows.Forms.Label();
            this.lblJRC = new System.Windows.Forms.Label();
            this.grpLocalStrengths = new System.Windows.Forms.GroupBox();
            this.txtStaticTensile = new System.Windows.Forms.TextBox();
            this.txtStaticCompressive = new System.Windows.Forms.TextBox();
            this.txtInSituCrackVelocity = new System.Windows.Forms.TextBox();
            this.txtDynamicTensile = new System.Windows.Forms.TextBox();
            this.txtDynamicCompressive = new System.Windows.Forms.TextBox();
            this.lblInSituCrackVelocity = new System.Windows.Forms.Label();
            this.txtInSituTensile = new System.Windows.Forms.TextBox();
            this.txtInSituCompressive = new System.Windows.Forms.TextBox();
            this.lblStaticTensile = new System.Windows.Forms.Label();
            this.lblStaticCompressive = new System.Windows.Forms.Label();
            this.lblDynamicTensile = new System.Windows.Forms.Label();
            this.lblDynamicCompressive = new System.Windows.Forms.Label();
            this.lblInSituTensile = new System.Windows.Forms.Label();
            this.lblInSituCompressive = new System.Windows.Forms.Label();
            this.grpDynamicChar = new System.Windows.Forms.GroupBox();
            this.txtDynamicYoungsModulus = new System.Windows.Forms.TextBox();
            this.txtDynamicBulkModulus = new System.Windows.Forms.TextBox();
            this.txtDynamicShearModulus = new System.Windows.Forms.TextBox();
            this.txtDynamicPoissonsRatio = new System.Windows.Forms.TextBox();
            this.txtFractureIndex = new System.Windows.Forms.TextBox();
            this.txtDynamicPWaveVelocity = new System.Windows.Forms.TextBox();
            this.txtDynamicSWaveVelocity = new System.Windows.Forms.TextBox();
            this.lblDynamicYoungsModulus = new System.Windows.Forms.Label();
            this.lblDynamicBulkModulus = new System.Windows.Forms.Label();
            this.lblDynamicShearModulus = new System.Windows.Forms.Label();
            this.lblDynamicPoissonsRatio = new System.Windows.Forms.Label();
            this.lblFractureIndex = new System.Windows.Forms.Label();
            this.lblDynamicPWaveVelocity = new System.Windows.Forms.Label();
            this.lblDynamicSWaveVelocity = new System.Windows.Forms.Label();
            this.cboSavedRecords = new System.Windows.Forms.ComboBox();
            this.btnNewRecord = new System.Windows.Forms.Button();
            this.btnAddRecord = new System.Windows.Forms.Button();
            this.btnSaveRecord = new System.Windows.Forms.Button();
            this.btnDeleteRecord = new System.Windows.Forms.Button();
            this.btnRefreshRecords = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnHelp = new System.Windows.Forms.Button();
            this.progressBarSave = new System.Windows.Forms.ProgressBar();
            this.btnExporttoExcel = new System.Windows.Forms.Button();
            this.grpInput.SuspendLayout();
            this.grpResults.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridResults)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.grpVelocityInput.SuspendLayout();
            this.grpRockInfo.SuspendLayout();
            this.grpGeology.SuspendLayout();
            this.grpLocalStrengths.SuspendLayout();
            this.grpDynamicChar.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpInput
            // 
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
            this.grpInput.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpInput.ForeColor = System.Drawing.Color.Indigo;
            this.grpInput.Location = new System.Drawing.Point(12, 359);
            this.grpInput.Name = "grpInput";
            this.grpInput.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.grpInput.Size = new System.Drawing.Size(400, 171);
            this.grpInput.TabIndex = 200;
            this.grpInput.TabStop = false;
            this.grpInput.Text = "Calculate Wave Velocities from Modulus";
            // 
            // txtDistance
            // 
            this.txtDistance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtDistance.ForeColor = System.Drawing.Color.Black;
            this.txtDistance.Location = new System.Drawing.Point(181, 97);
            this.txtDistance.Name = "txtDistance";
            this.txtDistance.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtDistance.Size = new System.Drawing.Size(199, 20);
            this.txtDistance.TabIndex = 208;
            this.txtDistance.Text = "1.0";
            // 
            // txtDensity
            // 
            this.txtDensity.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtDensity.ForeColor = System.Drawing.Color.Black;
            this.txtDensity.Location = new System.Drawing.Point(150, 71);
            this.txtDensity.Name = "txtDensity";
            this.txtDensity.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtDensity.Size = new System.Drawing.Size(230, 20);
            this.txtDensity.TabIndex = 206;
            this.txtDensity.TextChanged += new System.EventHandler(this.txtDensity_TextChanged);
            // 
            // txtPoissonsRatio
            // 
            this.txtPoissonsRatio.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtPoissonsRatio.ForeColor = System.Drawing.Color.Black;
            this.txtPoissonsRatio.Location = new System.Drawing.Point(150, 45);
            this.txtPoissonsRatio.Name = "txtPoissonsRatio";
            this.txtPoissonsRatio.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtPoissonsRatio.Size = new System.Drawing.Size(230, 20);
            this.txtPoissonsRatio.TabIndex = 204;
            this.txtPoissonsRatio.TextChanged += new System.EventHandler(this.txtPoissonsRatio_TextChanged);
            // 
            // txtYoungsModulus
            // 
            this.txtYoungsModulus.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtYoungsModulus.ForeColor = System.Drawing.Color.Black;
            this.txtYoungsModulus.Location = new System.Drawing.Point(150, 19);
            this.txtYoungsModulus.Name = "txtYoungsModulus";
            this.txtYoungsModulus.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtYoungsModulus.Size = new System.Drawing.Size(230, 20);
            this.txtYoungsModulus.TabIndex = 202;
            this.txtYoungsModulus.TextChanged += new System.EventHandler(this.txtYoungsModulus_TextChanged);
            // 
            // lblDistance
            // 
            this.lblDistance.AutoSize = true;
            this.lblDistance.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lblDistance.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblDistance.Location = new System.Drawing.Point(20, 100);
            this.lblDistance.Name = "lblDistance";
            this.lblDistance.Size = new System.Drawing.Size(158, 13);
            this.lblDistance.TabIndex = 207;
            this.lblDistance.Text = "Set Distance to Open Face (m):";
            // 
            // lblDensity
            // 
            this.lblDensity.AutoSize = true;
            this.lblDensity.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lblDensity.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblDensity.Location = new System.Drawing.Point(20, 74);
            this.lblDensity.Name = "lblDensity";
            this.lblDensity.Size = new System.Drawing.Size(108, 13);
            this.lblDensity.TabIndex = 205;
            this.lblDensity.Text = "Bulk Density (kg/m³):";
            // 
            // lblPoissonsRatio
            // 
            this.lblPoissonsRatio.AutoSize = true;
            this.lblPoissonsRatio.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lblPoissonsRatio.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblPoissonsRatio.Location = new System.Drawing.Point(20, 48);
            this.lblPoissonsRatio.Name = "lblPoissonsRatio";
            this.lblPoissonsRatio.Size = new System.Drawing.Size(82, 13);
            this.lblPoissonsRatio.TabIndex = 203;
            this.lblPoissonsRatio.Text = "Poisson\'s Ratio:";
            // 
            // lblYoungsModulus
            // 
            this.lblYoungsModulus.AutoSize = true;
            this.lblYoungsModulus.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lblYoungsModulus.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblYoungsModulus.Location = new System.Drawing.Point(20, 22);
            this.lblYoungsModulus.Name = "lblYoungsModulus";
            this.lblYoungsModulus.Size = new System.Drawing.Size(120, 13);
            this.lblYoungsModulus.TabIndex = 201;
            this.lblYoungsModulus.Text = "Young\'s Modulus (GPa):";
            // 
            // btnCalculate
            // 
            this.btnCalculate.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCalculate.ForeColor = System.Drawing.Color.Indigo;
            this.btnCalculate.Location = new System.Drawing.Point(22, 123);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(153, 35);
            this.btnCalculate.TabIndex = 209;
            this.btnCalculate.Text = "&Calculate";
            this.btnCalculate.UseVisualStyleBackColor = true;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // btnClear
            // 
            this.btnClear.Font = new System.Drawing.Font("Tahoma", 8F);
            this.btnClear.ForeColor = System.Drawing.Color.Indigo;
            this.btnClear.Location = new System.Drawing.Point(181, 123);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(148, 35);
            this.btnClear.TabIndex = 210;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // grpResults
            // 
            this.grpResults.Controls.Add(this.gridResults);
            this.grpResults.Controls.Add(this.btnCopyToClipboard);
            this.grpResults.Controls.Add(this.btnSaveAs);
            this.grpResults.Controls.Add(this.btnPrint);
            this.grpResults.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpResults.Location = new System.Drawing.Point(422, 594);
            this.grpResults.Name = "grpResults";
            this.grpResults.Size = new System.Drawing.Size(400, 158);
            this.grpResults.TabIndex = 500;
            this.grpResults.TabStop = false;
            this.grpResults.Text = "Calculated Parameters";
            // 
            // gridResults
            // 
            this.gridResults.AllowUserToAddRows = false;
            this.gridResults.AllowUserToDeleteRows = false;
            this.gridResults.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.ColumnHeader;
            this.gridResults.BackgroundColor = System.Drawing.Color.White;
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
            this.gridResults.Size = new System.Drawing.Size(388, 82);
            this.gridResults.TabIndex = 501;
            // 
            // btnCopyToClipboard
            // 
            this.btnCopyToClipboard.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCopyToClipboard.ForeColor = System.Drawing.Color.MidnightBlue;
            this.btnCopyToClipboard.Location = new System.Drawing.Point(220, 110);
            this.btnCopyToClipboard.Name = "btnCopyToClipboard";
            this.btnCopyToClipboard.Size = new System.Drawing.Size(174, 35);
            this.btnCopyToClipboard.TabIndex = 504;
            this.btnCopyToClipboard.Text = "&Copy to Clipboard ...";
            this.btnCopyToClipboard.UseVisualStyleBackColor = true;
            this.btnCopyToClipboard.Click += new System.EventHandler(this.btnCopyToClipboard_Click);
            // 
            // btnSaveAs
            // 
            this.btnSaveAs.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveAs.ForeColor = System.Drawing.Color.MidnightBlue;
            this.btnSaveAs.Location = new System.Drawing.Point(114, 110);
            this.btnSaveAs.Name = "btnSaveAs";
            this.btnSaveAs.Size = new System.Drawing.Size(100, 35);
            this.btnSaveAs.TabIndex = 503;
            this.btnSaveAs.Text = "&Save As ...";
            this.btnSaveAs.UseVisualStyleBackColor = true;
            this.btnSaveAs.Click += new System.EventHandler(this.btnSaveAs_Click);
            // 
            // btnPrint
            // 
            this.btnPrint.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrint.ForeColor = System.Drawing.Color.MidnightBlue;
            this.btnPrint.Location = new System.Drawing.Point(6, 110);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(100, 35);
            this.btnPrint.TabIndex = 502;
            this.btnPrint.Text = "&Print ...";
            this.btnPrint.UseVisualStyleBackColor = true;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblTitle.Location = new System.Drawing.Point(81, 29);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(294, 23);
            this.lblTitle.TabIndex = 400;
            this.lblTitle.Text = "Rock/Ore Properties Analyzer";
            this.lblTitle.Click += new System.EventHandler(this.lblTitle_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(27, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(48, 61);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 5;
            this.pictureBox1.TabStop = false;
            // 
            // grpVelocityInput
            // 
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
            this.grpVelocityInput.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpVelocityInput.ForeColor = System.Drawing.Color.Indigo;
            this.grpVelocityInput.Location = new System.Drawing.Point(12, 536);
            this.grpVelocityInput.Name = "grpVelocityInput";
            this.grpVelocityInput.Size = new System.Drawing.Size(400, 173);
            this.grpVelocityInput.TabIndex = 300;
            this.grpVelocityInput.TabStop = false;
            this.grpVelocityInput.Text = "Calculate Modulus From Wave Velocities";
            // 
            // txtVelocityDensity
            // 
            this.txtVelocityDensity.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtVelocityDensity.ForeColor = System.Drawing.Color.Black;
            this.txtVelocityDensity.Location = new System.Drawing.Point(150, 71);
            this.txtVelocityDensity.Name = "txtVelocityDensity";
            this.txtVelocityDensity.Size = new System.Drawing.Size(230, 20);
            this.txtVelocityDensity.TabIndex = 306;
            // 
            // txtSWaveVelocity
            // 
            this.txtSWaveVelocity.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtSWaveVelocity.ForeColor = System.Drawing.Color.Black;
            this.txtSWaveVelocity.Location = new System.Drawing.Point(150, 45);
            this.txtSWaveVelocity.Name = "txtSWaveVelocity";
            this.txtSWaveVelocity.Size = new System.Drawing.Size(230, 20);
            this.txtSWaveVelocity.TabIndex = 304;
            this.txtSWaveVelocity.TextChanged += new System.EventHandler(this.txtSWaveVelocity_TextChanged);
            // 
            // txtPWaveVelocity
            // 
            this.txtPWaveVelocity.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtPWaveVelocity.ForeColor = System.Drawing.Color.Black;
            this.txtPWaveVelocity.Location = new System.Drawing.Point(150, 19);
            this.txtPWaveVelocity.Name = "txtPWaveVelocity";
            this.txtPWaveVelocity.Size = new System.Drawing.Size(230, 20);
            this.txtPWaveVelocity.TabIndex = 302;
            this.txtPWaveVelocity.TextChanged += new System.EventHandler(this.txtPWaveVelocity_TextChanged);
            // 
            // txtDistanceToFace
            // 
            this.txtDistanceToFace.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtDistanceToFace.ForeColor = System.Drawing.Color.Black;
            this.txtDistanceToFace.Location = new System.Drawing.Point(181, 97);
            this.txtDistanceToFace.Name = "txtDistanceToFace";
            this.txtDistanceToFace.Size = new System.Drawing.Size(199, 20);
            this.txtDistanceToFace.TabIndex = 308;
            this.txtDistanceToFace.Text = "1.0";
            // 
            // btnClearVelocity
            // 
            this.btnClearVelocity.Font = new System.Drawing.Font("Tahoma", 8F);
            this.btnClearVelocity.ForeColor = System.Drawing.Color.Indigo;
            this.btnClearVelocity.Location = new System.Drawing.Point(181, 123);
            this.btnClearVelocity.Name = "btnClearVelocity";
            this.btnClearVelocity.Size = new System.Drawing.Size(148, 35);
            this.btnClearVelocity.TabIndex = 310;
            this.btnClearVelocity.Text = "Clear";
            this.btnClearVelocity.UseVisualStyleBackColor = true;
            this.btnClearVelocity.Click += new System.EventHandler(this.btnClearVelocity_Click);
            // 
            // btnCalculateFromVelocity
            // 
            this.btnCalculateFromVelocity.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCalculateFromVelocity.ForeColor = System.Drawing.Color.Indigo;
            this.btnCalculateFromVelocity.Location = new System.Drawing.Point(22, 123);
            this.btnCalculateFromVelocity.Name = "btnCalculateFromVelocity";
            this.btnCalculateFromVelocity.Size = new System.Drawing.Size(153, 35);
            this.btnCalculateFromVelocity.TabIndex = 309;
            this.btnCalculateFromVelocity.Text = "&Calculate";
            this.btnCalculateFromVelocity.UseVisualStyleBackColor = true;
            this.btnCalculateFromVelocity.Click += new System.EventHandler(this.btnCalculateFromVelocity_Click);
            // 
            // lblVelocityDensity
            // 
            this.lblVelocityDensity.AutoSize = true;
            this.lblVelocityDensity.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lblVelocityDensity.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblVelocityDensity.Location = new System.Drawing.Point(20, 74);
            this.lblVelocityDensity.Name = "lblVelocityDensity";
            this.lblVelocityDensity.Size = new System.Drawing.Size(108, 13);
            this.lblVelocityDensity.TabIndex = 305;
            this.lblVelocityDensity.Text = "Bulk Density (kg/m³):";
            // 
            // lblSWaveVelocity
            // 
            this.lblSWaveVelocity.AutoSize = true;
            this.lblSWaveVelocity.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lblSWaveVelocity.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblSWaveVelocity.Location = new System.Drawing.Point(20, 48);
            this.lblSWaveVelocity.Name = "lblSWaveVelocity";
            this.lblSWaveVelocity.Size = new System.Drawing.Size(117, 13);
            this.lblSWaveVelocity.TabIndex = 303;
            this.lblSWaveVelocity.Text = "S-Wave Velocity (m/s):";
            // 
            // lblPWaveVelocity
            // 
            this.lblPWaveVelocity.AutoSize = true;
            this.lblPWaveVelocity.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lblPWaveVelocity.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblPWaveVelocity.Location = new System.Drawing.Point(20, 22);
            this.lblPWaveVelocity.Name = "lblPWaveVelocity";
            this.lblPWaveVelocity.Size = new System.Drawing.Size(117, 13);
            this.lblPWaveVelocity.TabIndex = 301;
            this.lblPWaveVelocity.Text = "P-Wave Velocity (m/s):";
            // 
            // lblDistanceToFace
            // 
            this.lblDistanceToFace.AutoSize = true;
            this.lblDistanceToFace.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lblDistanceToFace.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblDistanceToFace.Location = new System.Drawing.Point(20, 102);
            this.lblDistanceToFace.Name = "lblDistanceToFace";
            this.lblDistanceToFace.Size = new System.Drawing.Size(158, 13);
            this.lblDistanceToFace.TabIndex = 307;
            this.lblDistanceToFace.Text = "Set Distance to Open Face (m):";
            // 
            // grpRockInfo
            // 
            this.grpRockInfo.Controls.Add(this.txtRockName);
            this.grpRockInfo.Controls.Add(this.txtAlias);
            this.grpRockInfo.Controls.Add(this.txtRockType);
            this.grpRockInfo.Controls.Add(this.txtInfoSource);
            this.grpRockInfo.Controls.Add(this.lblRockName);
            this.grpRockInfo.Controls.Add(this.lblAlias);
            this.grpRockInfo.Controls.Add(this.lblRockType);
            this.grpRockInfo.Controls.Add(this.lblInfoSource);
            this.grpRockInfo.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpRockInfo.Location = new System.Drawing.Point(12, 79);
            this.grpRockInfo.Name = "grpRockInfo";
            this.grpRockInfo.Size = new System.Drawing.Size(400, 130);
            this.grpRockInfo.TabIndex = 6;
            this.grpRockInfo.TabStop = false;
            this.grpRockInfo.Text = "Rock/Ore Information";
            // 
            // txtRockName
            // 
            this.txtRockName.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtRockName.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtRockName.Location = new System.Drawing.Point(150, 19);
            this.txtRockName.Name = "txtRockName";
            this.txtRockName.Size = new System.Drawing.Size(230, 20);
            this.txtRockName.TabIndex = 8;
            this.txtRockName.TextChanged += new System.EventHandler(this.txtRockName_TextChanged);
            // 
            // txtAlias
            // 
            this.txtAlias.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtAlias.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtAlias.Location = new System.Drawing.Point(150, 45);
            this.txtAlias.Name = "txtAlias";
            this.txtAlias.Size = new System.Drawing.Size(230, 20);
            this.txtAlias.TabIndex = 10;
            // 
            // txtRockType
            // 
            this.txtRockType.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtRockType.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtRockType.Location = new System.Drawing.Point(150, 71);
            this.txtRockType.Name = "txtRockType";
            this.txtRockType.Size = new System.Drawing.Size(230, 20);
            this.txtRockType.TabIndex = 12;
            // 
            // txtInfoSource
            // 
            this.txtInfoSource.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtInfoSource.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtInfoSource.Location = new System.Drawing.Point(150, 97);
            this.txtInfoSource.Name = "txtInfoSource";
            this.txtInfoSource.Size = new System.Drawing.Size(230, 20);
            this.txtInfoSource.TabIndex = 14;
            // 
            // lblRockName
            // 
            this.lblRockName.AutoSize = true;
            this.lblRockName.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lblRockName.Location = new System.Drawing.Point(20, 22);
            this.lblRockName.Name = "lblRockName";
            this.lblRockName.Size = new System.Drawing.Size(86, 13);
            this.lblRockName.TabIndex = 7;
            this.lblRockName.Text = "Rock/Ore Name:";
            // 
            // lblAlias
            // 
            this.lblAlias.AutoSize = true;
            this.lblAlias.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lblAlias.Location = new System.Drawing.Point(20, 48);
            this.lblAlias.Name = "lblAlias";
            this.lblAlias.Size = new System.Drawing.Size(64, 13);
            this.lblAlias.TabIndex = 9;
            this.lblAlias.Text = "Other Alias:";
            // 
            // lblRockType
            // 
            this.lblRockType.AutoSize = true;
            this.lblRockType.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lblRockType.Location = new System.Drawing.Point(20, 74);
            this.lblRockType.Name = "lblRockType";
            this.lblRockType.Size = new System.Drawing.Size(83, 13);
            this.lblRockType.TabIndex = 11;
            this.lblRockType.Text = "Rock/Ore Type:";
            // 
            // lblInfoSource
            // 
            this.lblInfoSource.AutoSize = true;
            this.lblInfoSource.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lblInfoSource.Location = new System.Drawing.Point(20, 100);
            this.lblInfoSource.Name = "lblInfoSource";
            this.lblInfoSource.Size = new System.Drawing.Size(103, 13);
            this.lblInfoSource.TabIndex = 13;
            this.lblInfoSource.Text = "Information Source:";
            // 
            // grpGeology
            // 
            this.grpGeology.Controls.Add(this.txtGeologyDensity);
            this.grpGeology.Controls.Add(this.txtRMR);
            this.grpGeology.Controls.Add(this.txtRQD);
            this.grpGeology.Controls.Add(this.txtSpecificDensity);
            this.grpGeology.Controls.Add(this.txtJRC);
            this.grpGeology.Controls.Add(this.btnGraphicsValues);
            this.grpGeology.Controls.Add(this.btnEstimateValues);
            this.grpGeology.Controls.Add(this.lblGeologyDensity);
            this.grpGeology.Controls.Add(this.lblRMR);
            this.grpGeology.Controls.Add(this.lblRQD);
            this.grpGeology.Controls.Add(this.lblSpecificDensity);
            this.grpGeology.Controls.Add(this.lblJRC);
            this.grpGeology.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpGeology.Location = new System.Drawing.Point(12, 215);
            this.grpGeology.Name = "grpGeology";
            this.grpGeology.Size = new System.Drawing.Size(400, 138);
            this.grpGeology.TabIndex = 15;
            this.grpGeology.TabStop = false;
            this.grpGeology.Text = "Geology and Structure";
            // 
            // txtGeologyDensity
            // 
            this.txtGeologyDensity.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtGeologyDensity.Location = new System.Drawing.Point(150, 20);
            this.txtGeologyDensity.Name = "txtGeologyDensity";
            this.txtGeologyDensity.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtGeologyDensity.Size = new System.Drawing.Size(230, 20);
            this.txtGeologyDensity.TabIndex = 17;
            this.txtGeologyDensity.WordWrap = false;
            this.txtGeologyDensity.TextChanged += new System.EventHandler(this.txtGeologyDensity_TextChanged);
            // 
            // txtRMR
            // 
            this.txtRMR.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtRMR.Location = new System.Drawing.Point(57, 105);
            this.txtRMR.Name = "txtRMR";
            this.txtRMR.Size = new System.Drawing.Size(75, 20);
            this.txtRMR.TabIndex = 19;
            this.txtRMR.TextChanged += new System.EventHandler(this.txtRMR_TextChanged);
            // 
            // txtRQD
            // 
            this.txtRQD.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtRQD.Location = new System.Drawing.Point(177, 104);
            this.txtRQD.Name = "txtRQD";
            this.txtRQD.Size = new System.Drawing.Size(75, 20);
            this.txtRQD.TabIndex = 21;
            this.txtRQD.TextChanged += new System.EventHandler(this.txtRQD_TextChanged);
            // 
            // txtSpecificDensity
            // 
            this.txtSpecificDensity.BackColor = System.Drawing.SystemColors.Control;
            this.txtSpecificDensity.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtSpecificDensity.Location = new System.Drawing.Point(150, 46);
            this.txtSpecificDensity.Name = "txtSpecificDensity";
            this.txtSpecificDensity.ReadOnly = true;
            this.txtSpecificDensity.Size = new System.Drawing.Size(230, 20);
            this.txtSpecificDensity.TabIndex = 25;
            // 
            // txtJRC
            // 
            this.txtJRC.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtJRC.Location = new System.Drawing.Point(294, 104);
            this.txtJRC.Name = "txtJRC";
            this.txtJRC.Size = new System.Drawing.Size(75, 20);
            this.txtJRC.TabIndex = 23;
            this.txtJRC.TextChanged += new System.EventHandler(this.txtJRC_TextChanged);
            // 
            // btnGraphicsValues
            // 
            this.btnGraphicsValues.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGraphicsValues.ForeColor = System.Drawing.Color.MidnightBlue;
            this.btnGraphicsValues.Location = new System.Drawing.Point(21, 71);
            this.btnGraphicsValues.Name = "btnGraphicsValues";
            this.btnGraphicsValues.Size = new System.Drawing.Size(128, 23);
            this.btnGraphicsValues.TabIndex = 26;
            this.btnGraphicsValues.Text = "Fixed Values";
            this.btnGraphicsValues.UseVisualStyleBackColor = true;
            this.btnGraphicsValues.Click += new System.EventHandler(this.btnGraphicsValues_Click);
            // 
            // btnEstimateValues
            // 
            this.btnEstimateValues.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEstimateValues.ForeColor = System.Drawing.Color.MidnightBlue;
            this.btnEstimateValues.Location = new System.Drawing.Point(155, 71);
            this.btnEstimateValues.Name = "btnEstimateValues";
            this.btnEstimateValues.Size = new System.Drawing.Size(128, 23);
            this.btnEstimateValues.TabIndex = 27;
            this.btnEstimateValues.Text = "Estimate Values";
            this.btnEstimateValues.UseVisualStyleBackColor = true;
            this.btnEstimateValues.Click += new System.EventHandler(this.btnEstimateValues_Click);
            // 
            // lblGeologyDensity
            // 
            this.lblGeologyDensity.AutoSize = true;
            this.lblGeologyDensity.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lblGeologyDensity.Location = new System.Drawing.Point(20, 23);
            this.lblGeologyDensity.Name = "lblGeologyDensity";
            this.lblGeologyDensity.Size = new System.Drawing.Size(108, 13);
            this.lblGeologyDensity.TabIndex = 16;
            this.lblGeologyDensity.Text = "Bulk Density (kg/m³):";
            // 
            // lblRMR
            // 
            this.lblRMR.AutoSize = true;
            this.lblRMR.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lblRMR.Location = new System.Drawing.Point(18, 108);
            this.lblRMR.Name = "lblRMR";
            this.lblRMR.Size = new System.Drawing.Size(33, 13);
            this.lblRMR.TabIndex = 18;
            this.lblRMR.Text = "RMR:";
            // 
            // lblRQD
            // 
            this.lblRQD.AutoSize = true;
            this.lblRQD.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lblRQD.Location = new System.Drawing.Point(138, 108);
            this.lblRQD.Name = "lblRQD";
            this.lblRQD.Size = new System.Drawing.Size(33, 13);
            this.lblRQD.TabIndex = 20;
            this.lblRQD.Text = "RQD:";
            // 
            // lblSpecificDensity
            // 
            this.lblSpecificDensity.AutoSize = true;
            this.lblSpecificDensity.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lblSpecificDensity.Location = new System.Drawing.Point(20, 49);
            this.lblSpecificDensity.Name = "lblSpecificDensity";
            this.lblSpecificDensity.Size = new System.Drawing.Size(126, 13);
            this.lblSpecificDensity.TabIndex = 24;
            this.lblSpecificDensity.Text = "Specific Volume (mL/gm):";
            // 
            // lblJRC
            // 
            this.lblJRC.AutoSize = true;
            this.lblJRC.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lblJRC.Location = new System.Drawing.Point(258, 107);
            this.lblJRC.Name = "lblJRC";
            this.lblJRC.Size = new System.Drawing.Size(30, 13);
            this.lblJRC.TabIndex = 22;
            this.lblJRC.Text = "JRC:";
            // 
            // grpLocalStrengths
            // 
            this.grpLocalStrengths.Controls.Add(this.txtStaticTensile);
            this.grpLocalStrengths.Controls.Add(this.txtStaticCompressive);
            this.grpLocalStrengths.Controls.Add(this.txtInSituCrackVelocity);
            this.grpLocalStrengths.Controls.Add(this.txtDynamicTensile);
            this.grpLocalStrengths.Controls.Add(this.txtDynamicCompressive);
            this.grpLocalStrengths.Controls.Add(this.lblInSituCrackVelocity);
            this.grpLocalStrengths.Controls.Add(this.txtInSituTensile);
            this.grpLocalStrengths.Controls.Add(this.txtInSituCompressive);
            this.grpLocalStrengths.Controls.Add(this.lblStaticTensile);
            this.grpLocalStrengths.Controls.Add(this.lblStaticCompressive);
            this.grpLocalStrengths.Controls.Add(this.lblDynamicTensile);
            this.grpLocalStrengths.Controls.Add(this.lblDynamicCompressive);
            this.grpLocalStrengths.Controls.Add(this.lblInSituTensile);
            this.grpLocalStrengths.Controls.Add(this.lblInSituCompressive);
            this.grpLocalStrengths.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpLocalStrengths.Location = new System.Drawing.Point(422, 377);
            this.grpLocalStrengths.Name = "grpLocalStrengths";
            this.grpLocalStrengths.Size = new System.Drawing.Size(400, 211);
            this.grpLocalStrengths.TabIndex = 41;
            this.grpLocalStrengths.TabStop = false;
            this.grpLocalStrengths.Text = "Local Strength Vaues";
            // 
            // txtStaticTensile
            // 
            this.txtStaticTensile.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtStaticTensile.Location = new System.Drawing.Point(230, 19);
            this.txtStaticTensile.Name = "txtStaticTensile";
            this.txtStaticTensile.Size = new System.Drawing.Size(150, 20);
            this.txtStaticTensile.TabIndex = 43;
            this.txtStaticTensile.TextChanged += new System.EventHandler(this.txtStaticTensile_TextChanged);
            // 
            // txtStaticCompressive
            // 
            this.txtStaticCompressive.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtStaticCompressive.Location = new System.Drawing.Point(230, 45);
            this.txtStaticCompressive.Name = "txtStaticCompressive";
            this.txtStaticCompressive.Size = new System.Drawing.Size(150, 20);
            this.txtStaticCompressive.TabIndex = 45;
            this.txtStaticCompressive.TextChanged += new System.EventHandler(this.txtStaticCompressive_TextChanged);
            // 
            // txtInSituCrackVelocity
            // 
            this.txtInSituCrackVelocity.BackColor = System.Drawing.SystemColors.Control;
            this.txtInSituCrackVelocity.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtInSituCrackVelocity.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txtInSituCrackVelocity.Location = new System.Drawing.Point(230, 175);
            this.txtInSituCrackVelocity.Name = "txtInSituCrackVelocity";
            this.txtInSituCrackVelocity.ReadOnly = true;
            this.txtInSituCrackVelocity.Size = new System.Drawing.Size(150, 20);
            this.txtInSituCrackVelocity.TabIndex = 55;
            this.txtInSituCrackVelocity.TabStop = false;
            // 
            // txtDynamicTensile
            // 
            this.txtDynamicTensile.BackColor = System.Drawing.SystemColors.Control;
            this.txtDynamicTensile.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtDynamicTensile.Location = new System.Drawing.Point(230, 71);
            this.txtDynamicTensile.Name = "txtDynamicTensile";
            this.txtDynamicTensile.ReadOnly = true;
            this.txtDynamicTensile.Size = new System.Drawing.Size(150, 20);
            this.txtDynamicTensile.TabIndex = 47;
            // 
            // txtDynamicCompressive
            // 
            this.txtDynamicCompressive.BackColor = System.Drawing.SystemColors.Control;
            this.txtDynamicCompressive.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtDynamicCompressive.Location = new System.Drawing.Point(230, 97);
            this.txtDynamicCompressive.Name = "txtDynamicCompressive";
            this.txtDynamicCompressive.ReadOnly = true;
            this.txtDynamicCompressive.Size = new System.Drawing.Size(150, 20);
            this.txtDynamicCompressive.TabIndex = 49;
            // 
            // lblInSituCrackVelocity
            // 
            this.lblInSituCrackVelocity.AutoSize = true;
            this.lblInSituCrackVelocity.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lblInSituCrackVelocity.Location = new System.Drawing.Point(20, 178);
            this.lblInSituCrackVelocity.Name = "lblInSituCrackVelocity";
            this.lblInSituCrackVelocity.Size = new System.Drawing.Size(141, 13);
            this.lblInSituCrackVelocity.TabIndex = 54;
            this.lblInSituCrackVelocity.Text = "In-Situ Crack Velocity (m/s):";
            // 
            // txtInSituTensile
            // 
            this.txtInSituTensile.BackColor = System.Drawing.SystemColors.Control;
            this.txtInSituTensile.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtInSituTensile.Location = new System.Drawing.Point(230, 123);
            this.txtInSituTensile.Name = "txtInSituTensile";
            this.txtInSituTensile.Size = new System.Drawing.Size(150, 20);
            this.txtInSituTensile.TabIndex = 51;
            // 
            // txtInSituCompressive
            // 
            this.txtInSituCompressive.BackColor = System.Drawing.SystemColors.Control;
            this.txtInSituCompressive.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtInSituCompressive.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtInSituCompressive.Location = new System.Drawing.Point(230, 149);
            this.txtInSituCompressive.Name = "txtInSituCompressive";
            this.txtInSituCompressive.Size = new System.Drawing.Size(150, 20);
            this.txtInSituCompressive.TabIndex = 53;
            this.txtInSituCompressive.TextChanged += new System.EventHandler(this.txtInSituCompressive_TextChanged);
            // 
            // lblStaticTensile
            // 
            this.lblStaticTensile.AutoSize = true;
            this.lblStaticTensile.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lblStaticTensile.Location = new System.Drawing.Point(20, 22);
            this.lblStaticTensile.Name = "lblStaticTensile";
            this.lblStaticTensile.Size = new System.Drawing.Size(179, 13);
            this.lblStaticTensile.TabIndex = 42;
            this.lblStaticTensile.Text = "Static Tensile Strength - UTS (MPa):";
            this.lblStaticTensile.Click += new System.EventHandler(this.lblStaticTensile_Click);
            // 
            // lblStaticCompressive
            // 
            this.lblStaticCompressive.AutoSize = true;
            this.lblStaticCompressive.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lblStaticCompressive.Location = new System.Drawing.Point(20, 48);
            this.lblStaticCompressive.Name = "lblStaticCompressive";
            this.lblStaticCompressive.Size = new System.Drawing.Size(208, 13);
            this.lblStaticCompressive.TabIndex = 44;
            this.lblStaticCompressive.Text = "Static Compressive Strength - UCS (MPa):";
            // 
            // lblDynamicTensile
            // 
            this.lblDynamicTensile.AutoSize = true;
            this.lblDynamicTensile.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lblDynamicTensile.Location = new System.Drawing.Point(20, 74);
            this.lblDynamicTensile.Name = "lblDynamicTensile";
            this.lblDynamicTensile.Size = new System.Drawing.Size(163, 13);
            this.lblDynamicTensile.TabIndex = 46;
            this.lblDynamicTensile.Text = "Dynamic Tensile Strength (MPa):";
            // 
            // lblDynamicCompressive
            // 
            this.lblDynamicCompressive.AutoSize = true;
            this.lblDynamicCompressive.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lblDynamicCompressive.Location = new System.Drawing.Point(20, 100);
            this.lblDynamicCompressive.Name = "lblDynamicCompressive";
            this.lblDynamicCompressive.Size = new System.Drawing.Size(191, 13);
            this.lblDynamicCompressive.TabIndex = 48;
            this.lblDynamicCompressive.Text = "Dynamic Compressive Strength (MPa):";
            // 
            // lblInSituTensile
            // 
            this.lblInSituTensile.AutoSize = true;
            this.lblInSituTensile.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lblInSituTensile.Location = new System.Drawing.Point(20, 126);
            this.lblInSituTensile.Name = "lblInSituTensile";
            this.lblInSituTensile.Size = new System.Drawing.Size(155, 13);
            this.lblInSituTensile.TabIndex = 50;
            this.lblInSituTensile.Text = "In-Situ Tensile Strength (MPa):";
            // 
            // lblInSituCompressive
            // 
            this.lblInSituCompressive.AutoSize = true;
            this.lblInSituCompressive.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lblInSituCompressive.Location = new System.Drawing.Point(20, 152);
            this.lblInSituCompressive.Name = "lblInSituCompressive";
            this.lblInSituCompressive.Size = new System.Drawing.Size(183, 13);
            this.lblInSituCompressive.TabIndex = 52;
            this.lblInSituCompressive.Text = "In-Situ Compressive Strength (MPa):";
            // 
            // grpDynamicChar
            // 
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
            this.grpDynamicChar.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpDynamicChar.Location = new System.Drawing.Point(422, 163);
            this.grpDynamicChar.Name = "grpDynamicChar";
            this.grpDynamicChar.Size = new System.Drawing.Size(400, 208);
            this.grpDynamicChar.TabIndex = 26;
            this.grpDynamicChar.TabStop = false;
            this.grpDynamicChar.Text = "Dynamic Characteristics";
            // 
            // txtDynamicYoungsModulus
            // 
            this.txtDynamicYoungsModulus.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtDynamicYoungsModulus.Location = new System.Drawing.Point(230, 19);
            this.txtDynamicYoungsModulus.Name = "txtDynamicYoungsModulus";
            this.txtDynamicYoungsModulus.Size = new System.Drawing.Size(150, 20);
            this.txtDynamicYoungsModulus.TabIndex = 28;
            this.txtDynamicYoungsModulus.TextChanged += new System.EventHandler(this.txtDynamicYoungsModulus_TextChanged);
            // 
            // txtDynamicBulkModulus
            // 
            this.txtDynamicBulkModulus.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtDynamicBulkModulus.Location = new System.Drawing.Point(230, 45);
            this.txtDynamicBulkModulus.Name = "txtDynamicBulkModulus";
            this.txtDynamicBulkModulus.Size = new System.Drawing.Size(150, 20);
            this.txtDynamicBulkModulus.TabIndex = 30;
            this.txtDynamicBulkModulus.TextChanged += new System.EventHandler(this.txtDynamicBulkModulus_TextChanged);
            // 
            // txtDynamicShearModulus
            // 
            this.txtDynamicShearModulus.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtDynamicShearModulus.Location = new System.Drawing.Point(230, 71);
            this.txtDynamicShearModulus.Name = "txtDynamicShearModulus";
            this.txtDynamicShearModulus.Size = new System.Drawing.Size(150, 20);
            this.txtDynamicShearModulus.TabIndex = 32;
            this.txtDynamicShearModulus.TextChanged += new System.EventHandler(this.txtDynamicShearModulus_TextChanged);
            // 
            // txtDynamicPoissonsRatio
            // 
            this.txtDynamicPoissonsRatio.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtDynamicPoissonsRatio.Location = new System.Drawing.Point(230, 97);
            this.txtDynamicPoissonsRatio.Name = "txtDynamicPoissonsRatio";
            this.txtDynamicPoissonsRatio.Size = new System.Drawing.Size(150, 20);
            this.txtDynamicPoissonsRatio.TabIndex = 34;
            this.txtDynamicPoissonsRatio.TextChanged += new System.EventHandler(this.txtDynamicPoissonsRatio_TextChanged);
            // 
            // txtFractureIndex
            // 
            this.txtFractureIndex.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtFractureIndex.Location = new System.Drawing.Point(230, 125);
            this.txtFractureIndex.Name = "txtFractureIndex";
            this.txtFractureIndex.Size = new System.Drawing.Size(150, 20);
            this.txtFractureIndex.TabIndex = 36;
            this.txtFractureIndex.TextChanged += new System.EventHandler(this.txtFractureIndex_TextChanged);
            // 
            // txtDynamicPWaveVelocity
            // 
            this.txtDynamicPWaveVelocity.BackColor = System.Drawing.SystemColors.Window;
            this.txtDynamicPWaveVelocity.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtDynamicPWaveVelocity.Location = new System.Drawing.Point(230, 151);
            this.txtDynamicPWaveVelocity.Name = "txtDynamicPWaveVelocity";
            this.txtDynamicPWaveVelocity.ReadOnly = true;
            this.txtDynamicPWaveVelocity.Size = new System.Drawing.Size(150, 20);
            this.txtDynamicPWaveVelocity.TabIndex = 38;
            this.txtDynamicPWaveVelocity.TabStop = false;
            // 
            // txtDynamicSWaveVelocity
            // 
            this.txtDynamicSWaveVelocity.BackColor = System.Drawing.SystemColors.Window;
            this.txtDynamicSWaveVelocity.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtDynamicSWaveVelocity.Location = new System.Drawing.Point(230, 177);
            this.txtDynamicSWaveVelocity.Name = "txtDynamicSWaveVelocity";
            this.txtDynamicSWaveVelocity.ReadOnly = true;
            this.txtDynamicSWaveVelocity.Size = new System.Drawing.Size(150, 20);
            this.txtDynamicSWaveVelocity.TabIndex = 40;
            this.txtDynamicSWaveVelocity.TabStop = false;
            // 
            // lblDynamicYoungsModulus
            // 
            this.lblDynamicYoungsModulus.AutoSize = true;
            this.lblDynamicYoungsModulus.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lblDynamicYoungsModulus.Location = new System.Drawing.Point(20, 22);
            this.lblDynamicYoungsModulus.Name = "lblDynamicYoungsModulus";
            this.lblDynamicYoungsModulus.Size = new System.Drawing.Size(120, 13);
            this.lblDynamicYoungsModulus.TabIndex = 27;
            this.lblDynamicYoungsModulus.Text = "Young\'s Modulus (GPa):";
            // 
            // lblDynamicBulkModulus
            // 
            this.lblDynamicBulkModulus.AutoSize = true;
            this.lblDynamicBulkModulus.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lblDynamicBulkModulus.Location = new System.Drawing.Point(20, 48);
            this.lblDynamicBulkModulus.Name = "lblDynamicBulkModulus";
            this.lblDynamicBulkModulus.Size = new System.Drawing.Size(102, 13);
            this.lblDynamicBulkModulus.TabIndex = 29;
            this.lblDynamicBulkModulus.Text = "Bulk Modulus (GPa):";
            // 
            // lblDynamicShearModulus
            // 
            this.lblDynamicShearModulus.AutoSize = true;
            this.lblDynamicShearModulus.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lblDynamicShearModulus.Location = new System.Drawing.Point(20, 74);
            this.lblDynamicShearModulus.Name = "lblDynamicShearModulus";
            this.lblDynamicShearModulus.Size = new System.Drawing.Size(111, 13);
            this.lblDynamicShearModulus.TabIndex = 31;
            this.lblDynamicShearModulus.Text = "Shear Modulus (GPa):";
            // 
            // lblDynamicPoissonsRatio
            // 
            this.lblDynamicPoissonsRatio.AutoSize = true;
            this.lblDynamicPoissonsRatio.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lblDynamicPoissonsRatio.Location = new System.Drawing.Point(20, 100);
            this.lblDynamicPoissonsRatio.Name = "lblDynamicPoissonsRatio";
            this.lblDynamicPoissonsRatio.Size = new System.Drawing.Size(82, 13);
            this.lblDynamicPoissonsRatio.TabIndex = 33;
            this.lblDynamicPoissonsRatio.Text = "Poisson\'s Ratio:";
            // 
            // lblFractureIndex
            // 
            this.lblFractureIndex.AutoSize = true;
            this.lblFractureIndex.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lblFractureIndex.Location = new System.Drawing.Point(20, 128);
            this.lblFractureIndex.Name = "lblFractureIndex";
            this.lblFractureIndex.Size = new System.Drawing.Size(83, 13);
            this.lblFractureIndex.TabIndex = 35;
            this.lblFractureIndex.Text = "Fracture Index:";
            // 
            // lblDynamicPWaveVelocity
            // 
            this.lblDynamicPWaveVelocity.AutoSize = true;
            this.lblDynamicPWaveVelocity.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lblDynamicPWaveVelocity.Location = new System.Drawing.Point(20, 154);
            this.lblDynamicPWaveVelocity.Name = "lblDynamicPWaveVelocity";
            this.lblDynamicPWaveVelocity.Size = new System.Drawing.Size(117, 13);
            this.lblDynamicPWaveVelocity.TabIndex = 37;
            this.lblDynamicPWaveVelocity.Text = "P-Wave Velocity (m/s):";
            // 
            // lblDynamicSWaveVelocity
            // 
            this.lblDynamicSWaveVelocity.AutoSize = true;
            this.lblDynamicSWaveVelocity.Font = new System.Drawing.Font("Tahoma", 8F);
            this.lblDynamicSWaveVelocity.Location = new System.Drawing.Point(20, 180);
            this.lblDynamicSWaveVelocity.Name = "lblDynamicSWaveVelocity";
            this.lblDynamicSWaveVelocity.Size = new System.Drawing.Size(117, 13);
            this.lblDynamicSWaveVelocity.TabIndex = 39;
            this.lblDynamicSWaveVelocity.Text = "S-Wave Velocity (m/s):";
            // 
            // cboSavedRecords
            // 
            this.cboSavedRecords.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSavedRecords.Font = new System.Drawing.Font("Tahoma", 8F);
            this.cboSavedRecords.ForeColor = System.Drawing.Color.MidnightBlue;
            this.cboSavedRecords.FormattingEnabled = true;
            this.cboSavedRecords.Location = new System.Drawing.Point(10, 35);
            this.cboSavedRecords.Name = "cboSavedRecords";
            this.cboSavedRecords.Size = new System.Drawing.Size(378, 21);
            this.cboSavedRecords.TabIndex = 2;
            this.cboSavedRecords.SelectedIndexChanged += new System.EventHandler(this.cboSavedRecords_SelectedIndexChanged);
            // 
            // btnNewRecord
            // 
            this.btnNewRecord.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNewRecord.ForeColor = System.Drawing.Color.MidnightBlue;
            this.btnNewRecord.Location = new System.Drawing.Point(10, 62);
            this.btnNewRecord.Name = "btnNewRecord";
            this.btnNewRecord.Size = new System.Drawing.Size(68, 23);
            this.btnNewRecord.TabIndex = 3;
            this.btnNewRecord.Text = "&New";
            this.btnNewRecord.UseVisualStyleBackColor = true;
            this.btnNewRecord.Click += new System.EventHandler(this.btnNewRecord_Click);
            // 
            // btnAddRecord
            // 
            this.btnAddRecord.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddRecord.ForeColor = System.Drawing.Color.MidnightBlue;
            this.btnAddRecord.Location = new System.Drawing.Point(84, 62);
            this.btnAddRecord.Name = "btnAddRecord";
            this.btnAddRecord.Size = new System.Drawing.Size(68, 23);
            this.btnAddRecord.TabIndex = 4;
            this.btnAddRecord.Text = "&Add";
            this.btnAddRecord.UseVisualStyleBackColor = true;
            this.btnAddRecord.Click += new System.EventHandler(this.btnAddRecord_Click);
            // 
            // btnSaveRecord
            // 
            this.btnSaveRecord.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveRecord.ForeColor = System.Drawing.Color.MidnightBlue;
            this.btnSaveRecord.Location = new System.Drawing.Point(230, 62);
            this.btnSaveRecord.Name = "btnSaveRecord";
            this.btnSaveRecord.Size = new System.Drawing.Size(68, 23);
            this.btnSaveRecord.TabIndex = 6;
            this.btnSaveRecord.Text = "&Save";
            this.btnSaveRecord.UseVisualStyleBackColor = true;
            this.btnSaveRecord.Click += new System.EventHandler(this.btnSaveRecord_Click);
            // 
            // btnDeleteRecord
            // 
            this.btnDeleteRecord.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteRecord.ForeColor = System.Drawing.Color.MidnightBlue;
            this.btnDeleteRecord.Location = new System.Drawing.Point(160, 62);
            this.btnDeleteRecord.Name = "btnDeleteRecord";
            this.btnDeleteRecord.Size = new System.Drawing.Size(68, 23);
            this.btnDeleteRecord.TabIndex = 5;
            this.btnDeleteRecord.Text = "&Delete";
            this.btnDeleteRecord.UseVisualStyleBackColor = true;
            this.btnDeleteRecord.Click += new System.EventHandler(this.btnDeleteRecord_Click);
            // 
            // btnRefreshRecords
            // 
            this.btnRefreshRecords.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefreshRecords.ForeColor = System.Drawing.Color.MidnightBlue;
            this.btnRefreshRecords.Location = new System.Drawing.Point(320, 62);
            this.btnRefreshRecords.Name = "btnRefreshRecords";
            this.btnRefreshRecords.Size = new System.Drawing.Size(68, 23);
            this.btnRefreshRecords.TabIndex = 7;
            this.btnRefreshRecords.Text = "&Refresh";
            this.btnRefreshRecords.UseVisualStyleBackColor = true;
            this.btnRefreshRecords.Click += new System.EventHandler(this.btnRefreshRecords_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.cboSavedRecords);
            this.groupBox1.Controls.Add(this.btnNewRecord);
            this.groupBox1.Controls.Add(this.btnAddRecord);
            this.groupBox1.Controls.Add(this.btnDeleteRecord);
            this.groupBox1.Controls.Add(this.btnSaveRecord);
            this.groupBox1.Controls.Add(this.btnRefreshRecords);
            this.groupBox1.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.Color.MidnightBlue;
            this.groupBox1.Location = new System.Drawing.Point(428, 62);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(400, 95);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Saved Records:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(7, 17);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(86, 13);
            this.label1.TabIndex = 8;
            this.label1.Text = "Rock/Ore Name:";
            // 
            // btnHelp
            // 
            this.btnHelp.Font = new System.Drawing.Font("Tahoma", 8F);
            this.btnHelp.ForeColor = System.Drawing.Color.MidnightBlue;
            this.btnHelp.Location = new System.Drawing.Point(746, 29);
            this.btnHelp.Name = "btnHelp";
            this.btnHelp.Size = new System.Drawing.Size(72, 24);
            this.btnHelp.TabIndex = 302;
            this.btnHelp.Text = "&Help";
            this.btnHelp.UseVisualStyleBackColor = true;
            // 
            // progressBarSave
            // 
            this.progressBarSave.ForeColor = System.Drawing.Color.DarkBlue;
            this.progressBarSave.Location = new System.Drawing.Point(12, 756);
            this.progressBarSave.Name = "progressBarSave";
            this.progressBarSave.Size = new System.Drawing.Size(805, 20);
            this.progressBarSave.TabIndex = 400;
            // 
            // btnExporttoExcel
            // 
            this.btnExporttoExcel.Font = new System.Drawing.Font("Tahoma", 8F);
            this.btnExporttoExcel.ForeColor = System.Drawing.Color.MidnightBlue;
            this.btnExporttoExcel.Location = new System.Drawing.Point(610, 28);
            this.btnExporttoExcel.Name = "btnExporttoExcel";
            this.btnExporttoExcel.Size = new System.Drawing.Size(130, 24);
            this.btnExporttoExcel.TabIndex = 501;
            this.btnExporttoExcel.Text = "&Export to Excel";
            this.btnExporttoExcel.UseVisualStyleBackColor = true;
            this.btnExporttoExcel.Click += new System.EventHandler(this.button1_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(829, 785);
            this.Controls.Add(this.btnExporttoExcel);
            this.Controls.Add(this.progressBarSave);
            this.Controls.Add(this.btnHelp);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.grpDynamicChar);
            this.Controls.Add(this.grpLocalStrengths);
            this.Controls.Add(this.grpGeology);
            this.Controls.Add(this.grpRockInfo);
            this.Controls.Add(this.grpVelocityInput);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.grpResults);
            this.Controls.Add(this.grpInput);
            this.Name = "Form1";
            this.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Text = "Rock/Ore Properties Database";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.grpInput.ResumeLayout(false);
            this.grpInput.PerformLayout();
            this.grpResults.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridResults)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.grpVelocityInput.ResumeLayout(false);
            this.grpVelocityInput.PerformLayout();
            this.grpRockInfo.ResumeLayout(false);
            this.grpRockInfo.PerformLayout();
            this.grpGeology.ResumeLayout(false);
            this.grpGeology.PerformLayout();
            this.grpLocalStrengths.ResumeLayout(false);
            this.grpLocalStrengths.PerformLayout();
            this.grpDynamicChar.ResumeLayout(false);
            this.grpDynamicChar.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpInput;
        private System.Windows.Forms.TextBox txtDistance;
        private System.Windows.Forms.TextBox txtDensity;
        private System.Windows.Forms.TextBox txtPoissonsRatio;
        private System.Windows.Forms.TextBox txtYoungsModulus;
        private System.Windows.Forms.Label lblDistance;
        private System.Windows.Forms.Label lblDensity;
        private System.Windows.Forms.Label lblPoissonsRatio;
        private System.Windows.Forms.Label lblYoungsModulus;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.GroupBox grpResults;
        private System.Windows.Forms.DataGridView gridResults;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.GroupBox grpVelocityInput;
        private System.Windows.Forms.TextBox txtVelocityDensity;
        private System.Windows.Forms.TextBox txtSWaveVelocity;
        private System.Windows.Forms.TextBox txtPWaveVelocity;
        private System.Windows.Forms.TextBox txtDistanceToFace;
        private System.Windows.Forms.Button btnClearVelocity;
        private System.Windows.Forms.Button btnCalculateFromVelocity;
        private System.Windows.Forms.Label lblVelocityDensity;
        private System.Windows.Forms.Label lblSWaveVelocity;
        private System.Windows.Forms.Label lblPWaveVelocity;
        private System.Windows.Forms.Label lblDistanceToFace;
        private System.Windows.Forms.Button btnCopyToClipboard;
        private System.Windows.Forms.Button btnSaveAs;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.GroupBox grpRockInfo;
        private System.Windows.Forms.TextBox txtRockName;
        private System.Windows.Forms.TextBox txtAlias;
        private System.Windows.Forms.TextBox txtRockType;
        private System.Windows.Forms.TextBox txtInfoSource;
        private System.Windows.Forms.Label lblRockName;
        private System.Windows.Forms.Label lblAlias;
        private System.Windows.Forms.Label lblRockType;
        private System.Windows.Forms.Label lblInfoSource;
        private System.Windows.Forms.GroupBox grpGeology;
        private System.Windows.Forms.TextBox txtGeologyDensity;
        private System.Windows.Forms.TextBox txtRMR;
        private System.Windows.Forms.TextBox txtRQD;
        private System.Windows.Forms.TextBox txtSpecificDensity;
        private System.Windows.Forms.TextBox txtJRC;
        private System.Windows.Forms.Label lblGeologyDensity;
        private System.Windows.Forms.Label lblRMR;
        private System.Windows.Forms.Label lblRQD;
        private System.Windows.Forms.Label lblSpecificDensity;
        private System.Windows.Forms.Label lblJRC;
        private System.Windows.Forms.Button btnGraphicsValues;
        private System.Windows.Forms.Button btnEstimateValues;
        private System.Windows.Forms.GroupBox grpLocalStrengths;
        private System.Windows.Forms.TextBox txtStaticTensile;
        private System.Windows.Forms.TextBox txtStaticCompressive;
        private System.Windows.Forms.TextBox txtDynamicTensile;
        private System.Windows.Forms.TextBox txtDynamicCompressive;
        private System.Windows.Forms.TextBox txtInSituTensile;
        private System.Windows.Forms.TextBox txtInSituCompressive;
        private System.Windows.Forms.Label lblStaticTensile;
        private System.Windows.Forms.Label lblStaticCompressive;
        private System.Windows.Forms.Label lblDynamicTensile;
        private System.Windows.Forms.Label lblDynamicCompressive;
        private System.Windows.Forms.Label lblInSituTensile;
        private System.Windows.Forms.Label lblInSituCompressive;
        private System.Windows.Forms.GroupBox grpDynamicChar;
        private System.Windows.Forms.TextBox txtDynamicYoungsModulus;
        private System.Windows.Forms.TextBox txtDynamicBulkModulus;
        private System.Windows.Forms.TextBox txtDynamicShearModulus;
        private System.Windows.Forms.TextBox txtDynamicPoissonsRatio;
        private System.Windows.Forms.TextBox txtFractureIndex;
        private System.Windows.Forms.TextBox txtInSituCrackVelocity;
        private System.Windows.Forms.TextBox txtDynamicPWaveVelocity;
        private System.Windows.Forms.TextBox txtDynamicSWaveVelocity;
        private System.Windows.Forms.Label lblDynamicYoungsModulus;
        private System.Windows.Forms.Label lblDynamicBulkModulus;
        private System.Windows.Forms.Label lblDynamicShearModulus;
        private System.Windows.Forms.Label lblDynamicPoissonsRatio;
        private System.Windows.Forms.Label lblFractureIndex;
        private System.Windows.Forms.Label lblInSituCrackVelocity;
        private System.Windows.Forms.Label lblDynamicPWaveVelocity;
        private System.Windows.Forms.Label lblDynamicSWaveVelocity;
        private System.Windows.Forms.ComboBox cboSavedRecords;
        private System.Windows.Forms.Button btnNewRecord;
        private System.Windows.Forms.Button btnAddRecord;
        private System.Windows.Forms.Button btnSaveRecord;
        private System.Windows.Forms.Button btnDeleteRecord;
        private System.Windows.Forms.Button btnRefreshRecords;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnHelp;
        private System.Windows.Forms.ProgressBar progressBarSave;
        private Label label1;
        private Button btnExporttoExcel;
    }
}
