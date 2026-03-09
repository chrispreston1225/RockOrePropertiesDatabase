namespace SeismicWaveCalculator
{
    partial class Form1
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
            this.txtResults = new System.Windows.Forms.RichTextBox();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.grpVelocityInput = new System.Windows.Forms.GroupBox();
            this.txtVelocityDensity = new System.Windows.Forms.TextBox();
            this.txtSWaveVelocity = new System.Windows.Forms.TextBox();
            this.txtPWaveVelocity = new System.Windows.Forms.TextBox();
            this.lblVelocityDensity = new System.Windows.Forms.Label();
            this.lblSWaveVelocity = new System.Windows.Forms.Label();
            this.lblPWaveVelocity = new System.Windows.Forms.Label();
            this.btnCalculateFromVelocity = new System.Windows.Forms.Button();
            this.btnClearVelocity = new System.Windows.Forms.Button();
            this.btnCopyToClipboard = new System.Windows.Forms.Button();
            this.btnSaveAs = new System.Windows.Forms.Button();
            this.btnPrintToFile = new System.Windows.Forms.Button();
            this.grpInput.SuspendLayout();
            this.grpResults.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.grpVelocityInput.SuspendLayout();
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
            this.grpInput.Location = new System.Drawing.Point(12, 76);
            this.grpInput.Name = "grpInput";
            this.grpInput.Size = new System.Drawing.Size(360, 171);
            this.grpInput.TabIndex = 0;
            this.grpInput.TabStop = false;
            this.grpInput.Text = "Calculate Wave Velocities";
            // 
            // txtDistance
            // 
            this.txtDistance.Location = new System.Drawing.Point(180, 97);
            this.txtDistance.Name = "txtDistance";
            this.txtDistance.Size = new System.Drawing.Size(150, 20);
            this.txtDistance.TabIndex = 7;
            // 
            // txtDensity
            // 
            this.txtDensity.Location = new System.Drawing.Point(180, 71);
            this.txtDensity.Name = "txtDensity";
            this.txtDensity.Size = new System.Drawing.Size(150, 20);
            this.txtDensity.TabIndex = 6;
            // 
            // txtPoissonsRatio
            // 
            this.txtPoissonsRatio.Location = new System.Drawing.Point(180, 45);
            this.txtPoissonsRatio.Name = "txtPoissonsRatio";
            this.txtPoissonsRatio.Size = new System.Drawing.Size(150, 20);
            this.txtPoissonsRatio.TabIndex = 5;
            // 
            // txtYoungsModulus
            // 
            this.txtYoungsModulus.Location = new System.Drawing.Point(180, 19);
            this.txtYoungsModulus.Name = "txtYoungsModulus";
            this.txtYoungsModulus.Size = new System.Drawing.Size(150, 20);
            this.txtYoungsModulus.TabIndex = 4;
            // 
            // lblDistance
            // 
            this.lblDistance.AutoSize = true;
            this.lblDistance.Location = new System.Drawing.Point(20, 100);
            this.lblDistance.Name = "lblDistance";
            this.lblDistance.Size = new System.Drawing.Size(69, 13);
            this.lblDistance.TabIndex = 3;
            this.lblDistance.Text = "Distance (m):";
            // 
            // lblDensity
            // 
            this.lblDensity.AutoSize = true;
            this.lblDensity.Location = new System.Drawing.Point(20, 74);
            this.lblDensity.Name = "lblDensity";
            this.lblDensity.Size = new System.Drawing.Size(82, 13);
            this.lblDensity.TabIndex = 2;
            this.lblDensity.Text = "Density (kg/m³):";
            // 
            // lblPoissonsRatio
            // 
            this.lblPoissonsRatio.AutoSize = true;
            this.lblPoissonsRatio.Location = new System.Drawing.Point(20, 48);
            this.lblPoissonsRatio.Name = "lblPoissonsRatio";
            this.lblPoissonsRatio.Size = new System.Drawing.Size(82, 13);
            this.lblPoissonsRatio.TabIndex = 1;
            this.lblPoissonsRatio.Text = "Poisson\'s Ratio:";
            // 
            // lblYoungsModulus
            // 
            this.lblYoungsModulus.AutoSize = true;
            this.lblYoungsModulus.Location = new System.Drawing.Point(20, 22);
            this.lblYoungsModulus.Name = "lblYoungsModulus";
            this.lblYoungsModulus.Size = new System.Drawing.Size(121, 13);
            this.lblYoungsModulus.TabIndex = 0;
            this.lblYoungsModulus.Text = "Young\'s Modulus (GPa):";
            // 
            // btnCalculate
            // 
            this.btnCalculate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnCalculate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnCalculate.Location = new System.Drawing.Point(23, 123);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(153, 35);
            this.btnCalculate.TabIndex = 1;
            this.btnCalculate.Text = "Calculate";
            this.btnCalculate.UseVisualStyleBackColor = true;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // btnClear
            // 
            this.btnClear.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnClear.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnClear.Location = new System.Drawing.Point(182, 123);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(148, 35);
            this.btnClear.TabIndex = 2;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // grpResults
            // 
            this.grpResults.Controls.Add(this.txtResults);
            this.grpResults.Location = new System.Drawing.Point(390, 76);
            this.grpResults.Name = "grpResults";
            this.grpResults.Size = new System.Drawing.Size(400, 434);
            this.grpResults.TabIndex = 3;
            this.grpResults.TabStop = false;
            this.grpResults.Text = "Results";
            // 
            // txtResults
            // 
            this.txtResults.BackColor = System.Drawing.Color.White;
            this.txtResults.Font = new System.Drawing.Font("Consolas", 9.75F);
            this.txtResults.Location = new System.Drawing.Point(15, 25);
            this.txtResults.Name = "txtResults";
            this.txtResults.ReadOnly = true;
            this.txtResults.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.txtResults.Size = new System.Drawing.Size(370, 390);
            this.txtResults.TabIndex = 0;
            this.txtResults.Text = "";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(146, 24);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(519, 29);
            this.lblTitle.TabIndex = 4;
            this.lblTitle.Text = "Seismic Wave Calculator with Time Dilation";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(84, 9);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(48, 61);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pictureBox1.TabIndex = 5;
            this.pictureBox1.TabStop = false;
            // 
            // grpVelocityInput
            // 
            this.grpVelocityInput.Controls.Add(this.txtVelocityDensity);
            this.grpVelocityInput.Controls.Add(this.txtSWaveVelocity);
            this.grpVelocityInput.Controls.Add(this.txtPWaveVelocity);
            this.grpVelocityInput.Controls.Add(this.btnClearVelocity);
            this.grpVelocityInput.Controls.Add(this.btnCalculateFromVelocity);
            this.grpVelocityInput.Controls.Add(this.lblVelocityDensity);
            this.grpVelocityInput.Controls.Add(this.lblSWaveVelocity);
            this.grpVelocityInput.Controls.Add(this.lblPWaveVelocity);
            this.grpVelocityInput.Location = new System.Drawing.Point(12, 253);
            this.grpVelocityInput.Name = "grpVelocityInput";
            this.grpVelocityInput.Size = new System.Drawing.Size(360, 145);
            this.grpVelocityInput.TabIndex = 6;
            this.grpVelocityInput.TabStop = false;
            this.grpVelocityInput.Text = "Calculate Elastic Properties";
            // 
            // txtVelocityDensity
            // 
            this.txtVelocityDensity.Location = new System.Drawing.Point(180, 71);
            this.txtVelocityDensity.Name = "txtVelocityDensity";
            this.txtVelocityDensity.Size = new System.Drawing.Size(150, 20);
            this.txtVelocityDensity.TabIndex = 5;
            // 
            // txtSWaveVelocity
            // 
            this.txtSWaveVelocity.Location = new System.Drawing.Point(180, 45);
            this.txtSWaveVelocity.Name = "txtSWaveVelocity";
            this.txtSWaveVelocity.Size = new System.Drawing.Size(150, 20);
            this.txtSWaveVelocity.TabIndex = 4;
            // 
            // txtPWaveVelocity
            // 
            this.txtPWaveVelocity.Location = new System.Drawing.Point(180, 19);
            this.txtPWaveVelocity.Name = "txtPWaveVelocity";
            this.txtPWaveVelocity.Size = new System.Drawing.Size(150, 20);
            this.txtPWaveVelocity.TabIndex = 3;
            // 
            // lblVelocityDensity
            // 
            this.lblVelocityDensity.AutoSize = true;
            this.lblVelocityDensity.Location = new System.Drawing.Point(20, 74);
            this.lblVelocityDensity.Name = "lblVelocityDensity";
            this.lblVelocityDensity.Size = new System.Drawing.Size(82, 13);
            this.lblVelocityDensity.TabIndex = 2;
            this.lblVelocityDensity.Text = "Density (kg/m³):";
            // 
            // lblSWaveVelocity
            // 
            this.lblSWaveVelocity.AutoSize = true;
            this.lblSWaveVelocity.Location = new System.Drawing.Point(20, 48);
            this.lblSWaveVelocity.Name = "lblSWaveVelocity";
            this.lblSWaveVelocity.Size = new System.Drawing.Size(116, 13);
            this.lblSWaveVelocity.TabIndex = 1;
            this.lblSWaveVelocity.Text = "S-Wave Velocity (m/s):";
            // 
            // lblPWaveVelocity
            // 
            this.lblPWaveVelocity.AutoSize = true;
            this.lblPWaveVelocity.Location = new System.Drawing.Point(20, 22);
            this.lblPWaveVelocity.Name = "lblPWaveVelocity";
            this.lblPWaveVelocity.Size = new System.Drawing.Size(116, 13);
            this.lblPWaveVelocity.TabIndex = 0;
            this.lblPWaveVelocity.Text = "P-Wave Velocity (m/s):";
            // 
            // btnCalculateFromVelocity
            // 
            this.btnCalculateFromVelocity.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnCalculateFromVelocity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnCalculateFromVelocity.Location = new System.Drawing.Point(23, 97);
            this.btnCalculateFromVelocity.Name = "btnCalculateFromVelocity";
            this.btnCalculateFromVelocity.Size = new System.Drawing.Size(151, 35);
            this.btnCalculateFromVelocity.TabIndex = 7;
            this.btnCalculateFromVelocity.Text = "Calculate";
            this.btnCalculateFromVelocity.UseVisualStyleBackColor = true;
            this.btnCalculateFromVelocity.Click += new System.EventHandler(this.btnCalculateFromVelocity_Click);
            // 
            // btnClearVelocity
            // 
            this.btnClearVelocity.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnClearVelocity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnClearVelocity.Location = new System.Drawing.Point(180, 97);
            this.btnClearVelocity.Name = "btnClearVelocity";
            this.btnClearVelocity.Size = new System.Drawing.Size(150, 35);
            this.btnClearVelocity.TabIndex = 8;
            this.btnClearVelocity.Text = "Clear";
            this.btnClearVelocity.UseVisualStyleBackColor = true;
            this.btnClearVelocity.Click += new System.EventHandler(this.btnClearVelocity_Click);
            // 
            // btnCopyToClipboard
            // 
            this.btnCopyToClipboard.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.btnCopyToClipboard.ForeColor = System.Drawing.Color.Black;
            this.btnCopyToClipboard.Location = new System.Drawing.Point(390, 516);
            this.btnCopyToClipboard.Name = "btnCopyToClipboard";
            this.btnCopyToClipboard.Size = new System.Drawing.Size(120, 35);
            this.btnCopyToClipboard.TabIndex = 9;
            this.btnCopyToClipboard.Text = "Copy to Clipboard";
            this.btnCopyToClipboard.UseVisualStyleBackColor = true;
            this.btnCopyToClipboard.Click += new System.EventHandler(this.btnCopyToClipboard_Click);
            // 
            // btnSaveAs
            // 
            this.btnSaveAs.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnSaveAs.ForeColor = System.Drawing.Color.Black;
            this.btnSaveAs.Location = new System.Drawing.Point(529, 517);
            this.btnSaveAs.Name = "btnSaveAs";
            this.btnSaveAs.Size = new System.Drawing.Size(120, 35);
            this.btnSaveAs.TabIndex = 10;
            this.btnSaveAs.Text = "Save As...";
            this.btnSaveAs.UseVisualStyleBackColor = true;
            this.btnSaveAs.Click += new System.EventHandler(this.btnSaveAs_Click);
            // 
            // btnPrintToFile
            // 
            this.btnPrintToFile.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnPrintToFile.ForeColor = System.Drawing.Color.Black;
            this.btnPrintToFile.Location = new System.Drawing.Point(670, 517);
            this.btnPrintToFile.Name = "btnPrintToFile";
            this.btnPrintToFile.Size = new System.Drawing.Size(120, 35);
            this.btnPrintToFile.TabIndex = 11;
            this.btnPrintToFile.Text = "Print to File...";
            this.btnPrintToFile.UseVisualStyleBackColor = true;
            this.btnPrintToFile.Click += new System.EventHandler(this.btnPrintToFile_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(810, 585);
            this.Controls.Add(this.btnPrintToFile);
            this.Controls.Add(this.btnSaveAs);
            this.Controls.Add(this.btnCopyToClipboard);
            this.Controls.Add(this.grpVelocityInput);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.grpResults);
            this.Controls.Add(this.grpInput);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Seismic Wave Calculator with Time Dilation";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.grpInput.ResumeLayout(false);
            this.grpInput.PerformLayout();
            this.grpResults.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.grpVelocityInput.ResumeLayout(false);
            this.grpVelocityInput.PerformLayout();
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
        private System.Windows.Forms.RichTextBox txtResults;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.GroupBox grpVelocityInput;
        private System.Windows.Forms.TextBox txtVelocityDensity;
        private System.Windows.Forms.TextBox txtSWaveVelocity;
        private System.Windows.Forms.TextBox txtPWaveVelocity;
        private System.Windows.Forms.Label lblVelocityDensity;
        private System.Windows.Forms.Label lblSWaveVelocity;
        private System.Windows.Forms.Label lblPWaveVelocity;
        private System.Windows.Forms.Button btnCalculateFromVelocity;
        private System.Windows.Forms.Button btnClearVelocity;
        private System.Windows.Forms.Button btnCopyToClipboard;
        private System.Windows.Forms.Button btnSaveAs;
        private System.Windows.Forms.Button btnPrintToFile;
    }
}

