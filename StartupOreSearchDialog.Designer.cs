using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace RockOrePropertiesDatabase
{
    internal sealed partial class StartupOreSearchDialog
    {
        private IContainer components = null;
        private PictureBox picIcon;
        private Label lblTitle;
        private Label lblHint;
        private Label lblStatus;
        private RedProgressBar progressBar;
        private Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                components?.Dispose();
                cancellationTokenSource.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            ComponentResourceManager resources = new ComponentResourceManager(typeof(StartupOreSearchDialog));
            picIcon = new PictureBox();
            lblTitle = new Label();
            lblStatus = new Label();
            progressBar = new RedProgressBar();
            lblHint = new Label();
            btnCancel = new Button();
            ((ISupportInitialize)picIcon).BeginInit();
            SuspendLayout();
            // 
            // picIcon
            // 
            picIcon.Image = (Image)resources.GetObject("picIcon.Image");
            picIcon.Location = new Point(12, 12);
            picIcon.Name = "picIcon";
            picIcon.Size = new Size(32, 32);
            picIcon.SizeMode = PictureBoxSizeMode.StretchImage;
            picIcon.TabIndex = 0;
            picIcon.TabStop = false;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Trebuchet MS", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.DarkBlue;
            lblTitle.Location = new Point(93, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(319, 24);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "AI - Ore Types and Properties Search";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Tahoma", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStatus.ForeColor = Color.Black;
            lblStatus.Location = new Point(12, 55);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(234, 13);
            lblStatus.TabIndex = 2;
            lblStatus.Text = "Querying AI - ore types and properties...";
            // 
            // progressBar
            // 
            progressBar.ForeColor = Color.Red;
            progressBar.Location = new Point(12, 70);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(480, 13);
            progressBar.TabIndex = 3;
            // 
            // lblHint
            // 
            lblHint.AutoSize = true;
            lblHint.Font = new Font("Tahoma", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHint.ForeColor = Color.Black;
            lblHint.Location = new Point(8, 85);
            lblHint.Name = "lblHint";
            lblHint.Size = new Size(318, 13);
            lblHint.TabIndex = 4;
            lblHint.Text = "This may take some time ... Click Cancel to stop search.";
            // 
            // btnCancel
            // 
            btnCancel.Font = new Font("Tahoma", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCancel.Location = new Point(404, 92);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(88, 30);
            btnCancel.TabIndex = 5;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += BtnCancel_Click;
            // 
            // StartupOreSearchDialog
            // 
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(504, 134);
            Controls.Add(btnCancel);
            Controls.Add(lblHint);
            Controls.Add(progressBar);
            Controls.Add(lblStatus);
            Controls.Add(lblTitle);
            Controls.Add(picIcon);
            Font = new Font("Tahoma", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "StartupOreSearchDialog";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AI - Ore Types and Properties Search";
            ((ISupportInitialize)picIcon).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
