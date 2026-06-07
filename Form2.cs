using System;
using System.Windows.Forms;

namespace RockOrePropertiesDatabase
{
    public partial class Form2 : Form
    {
        private string rockName;

        public Form2(string rockName)
        {
            InitializeComponent();
            this.rockName = rockName;
            this.Text = "Select Properties Range";
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            // Display the rock name in the label
            if (!string.IsNullOrWhiteSpace(rockName))
            {
                lblRockName.Text = $"Rock/Ore Name: {rockName}";
            }
            else
            {
                lblRockName.Text = "Rock/Ore Name: (Not specified)";
            }
        }
    }
}
