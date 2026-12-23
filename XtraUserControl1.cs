using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RockOrePropertiesDatabase
{
    public partial class XtraUserControl1 : System.Windows.Forms.UserControl
    {
        public XtraUserControl1()
        {
            InitializeComponent();
            ButtonSelectionHighlighter.Apply(this);
        }
    }
}
