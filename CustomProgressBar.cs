using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace RockOrePropertiesDatabase
{
    /// <summary>
    /// Custom ProgressBar that supports navy blue color
    /// </summary>
    [ToolboxItem(true)]
    [DesignerCategory("Code")]
    public class CustomProgressBar : ProgressBar
    {
        public CustomProgressBar()
        {
            this.SetStyle(ControlStyles.UserPaint, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Rectangle rect = e.ClipRectangle;
            rect.Width = (int)(rect.Width * ((double)Value / Maximum)) - 4;

            if (ProgressBarRenderer.IsSupported)
                ProgressBarRenderer.DrawHorizontalBar(e.Graphics, e.ClipRectangle);

            // Fill the progress bar with navy blue
            rect.Height = rect.Height - 4;
            using (SolidBrush brush = new SolidBrush(Color.Navy))
            {
                e.Graphics.FillRectangle(brush, 2, 2, rect.Width, rect.Height);
            }
        }
    }
}
