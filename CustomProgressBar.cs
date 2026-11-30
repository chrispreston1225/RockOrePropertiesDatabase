using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace RockOrePropertiesDatabase
{
    [ToolboxItem(true)]
    [DesignerCategory("Code")]
    public class RedProgressBar : ProgressBar
    {
        public RedProgressBar()
        {
            SetStyle(ControlStyles.UserPaint, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Rectangle rect = e.ClipRectangle;

            int maximum = Maximum <= 0 ? 1 : Maximum;
            int clampedValue = Math.Max(Minimum, Math.Min(maximum, Value));
            double percent = (double)(clampedValue - Minimum) / Math.Max(1, maximum - Minimum);
            rect.Width = (int)(rect.Width * percent);

            if (ProgressBarRenderer.IsSupported)
                ProgressBarRenderer.DrawHorizontalBar(e.Graphics, e.ClipRectangle);

            rect.Height = rect.Height - 4;
            using (SolidBrush brush = new SolidBrush(ForeColor))
            {
                e.Graphics.FillRectangle(brush, 2, 2, rect.Width, rect.Height);
            }
        }
    }

    public class CustomProgressBar : RedProgressBar
    {
    }
}
