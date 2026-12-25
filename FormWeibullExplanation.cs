using System.ComponentModel;
using DevExpress.XtraEditors;

namespace RockOrePropertiesDatabase
{
    [DesignerCategory("Form")]
    public partial class FormWeibullExplanation : XtraForm
    {
        public FormWeibullExplanation(string explanation)
        {
            InitializeComponent();
            ButtonSelectionHighlighter.Apply(this);
            txtExplanation.Text = string.IsNullOrWhiteSpace(explanation)
                ? "Weibull explanation not available."
                : explanation;
        }

        private void btnClose_Click(object sender, System.EventArgs e)
        {
            Close();
        }
    }
}
