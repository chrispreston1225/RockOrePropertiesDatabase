using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace RockOrePropertiesDatabase
{
    public partial class Form2 : Form
    {
        private string rockName;
        private RockPropertiesDatabase database;
        private List<RockPropertyData> currentRocks;

        public RockPropertyData SelectedRock { get; private set; }
        public string SelectedRange { get; private set; }

        public Form2(string rockName)
        {
            InitializeComponent();
            this.rockName = rockName;
            this.Text = "Select Properties Range";
            database = new RockPropertiesDatabase();
            currentRocks = new List<RockPropertyData>();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            // Display the rock name in the label
            if (!string.IsNullOrWhiteSpace(rockName))
            {
                lblRockName.Text = $"Current Rock/Ore: {rockName}";
            }
            else
            {
                lblRockName.Text = "Current Rock/Ore: (Not specified)";
            }

            // Load filters
            LoadFilters();

            // Load all rocks initially
            LoadRocks();

            // Try to select the current rock if it exists in database
            TrySelectCurrentRock();
        }

        private void LoadFilters()
        {
            // Load Rock Types
            cmbRockType.Items.Clear();
            cmbRockType.Items.Add("ALL");
            foreach (var type in database.GetRockTypes())
            {
                cmbRockType.Items.Add(type);
            }
            cmbRockType.SelectedIndex = 0;

            // Load Categories
            cmbCategory.Items.Clear();
            cmbCategory.Items.Add("ALL");
            foreach (var category in database.GetCategories())
            {
                cmbCategory.Items.Add(category);
            }
            cmbCategory.SelectedIndex = 0;
        }

        private void LoadRocks()
        {
            string selectedType = cmbRockType.SelectedItem?.ToString() ?? "ALL";
            string selectedCategory = cmbCategory.SelectedItem?.ToString() ?? "ALL";

            // Apply filters
            currentRocks = database.RockProperties.ToList();

            if (selectedType != "ALL")
            {
                currentRocks = currentRocks.Where(r => r.RockType == selectedType).ToList();
            }

            if (selectedCategory != "ALL")
            {
                currentRocks = currentRocks.Where(r => r.Category == selectedCategory).ToList();
            }

            // Update listbox
            lstRocks.Items.Clear();
            foreach (var rock in currentRocks)
            {
                lstRocks.Items.Add($"{rock.RockName} ({rock.RockType} - {rock.Category})");
            }
        }

        private void TrySelectCurrentRock()
        {
            if (string.IsNullOrWhiteSpace(rockName))
                return;

            // Try to find and select the current rock in the list
            for (int i = 0; i < lstRocks.Items.Count; i++)
            {
                string item = lstRocks.Items[i].ToString();
                if (item.StartsWith(rockName, StringComparison.OrdinalIgnoreCase))
                {
                    lstRocks.SelectedIndex = i;
                    break;
                }
            }
        }

        private void cmbRockType_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadRocks();
        }

        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadRocks();
        }

        private void lstRocks_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstRocks.SelectedIndex >= 0 && lstRocks.SelectedIndex < currentRocks.Count)
            {
                SelectedRock = currentRocks[lstRocks.SelectedIndex];
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (SelectedRock == null)
            {
                MessageBox.Show(
                    "Please select a rock/ore type from the list.",
                    "No Selection",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                this.DialogResult = DialogResult.None;
                return;
            }

            // Determine which range was selected
            if (rbMin.Checked)
                SelectedRange = "MIN";
            else if (rbMax.Checked)
                SelectedRange = "MAX";
            else
                SelectedRange = "TYPICAL";

            this.DialogResult = DialogResult.OK;
        }
    }
}
