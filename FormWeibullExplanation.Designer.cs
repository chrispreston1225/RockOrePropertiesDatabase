using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace RockOrePropertiesDatabase
{
    partial class FormWeibullExplanation
    {
        private System.ComponentModel.IContainer components = null;
        private MemoEdit txtExplanation;
        private SimpleButton btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            txtExplanation = new MemoEdit();
            btnClose = new SimpleButton();
            ((System.ComponentModel.ISupportInitialize)txtExplanation.Properties).BeginInit();
            SuspendLayout();
            // 
            // txtExplanation
            // 
            txtExplanation.Location = new Point(12, 12);
            txtExplanation.Name = "txtExplanation";
            txtExplanation.Properties.Appearance.BackColor = Color.White;
            txtExplanation.Properties.Appearance.ForeColor = Color.Black;
            txtExplanation.Properties.Appearance.Options.UseBackColor = true;
            txtExplanation.Properties.Appearance.Options.UseForeColor = true;
            txtExplanation.Properties.ReadOnly = true;
            txtExplanation.Size = new Size(736, 437);
            txtExplanation.TabIndex = 0;
            // 
            // btnClose
            // 
            btnClose.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);
            btnClose.Appearance.Options.UseFont = true;
            btnClose.Location = new Point(12, 460);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(100, 20);
            btnClose.TabIndex = 1;
            btnClose.Text = "Close";
            btnClose.Click += btnClose_Click;
            // 
            // FormWeibullExplanation
            // 
            ClientSize = new Size(760, 500);
            Controls.Add(txtExplanation);
            Controls.Add(btnClose);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormWeibullExplanation";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Weibull Calculation Explanation";
            ((System.ComponentModel.ISupportInitialize)txtExplanation.Properties).EndInit();
            ResumeLayout(false);
        }
    }
}
