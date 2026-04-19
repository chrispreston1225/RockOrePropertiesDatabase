using System;
using System.Drawing;
using System.Windows.Forms;

namespace RockOrePropertiesDatabase
{
    public partial class GraphicsValues : Form
    {
        private Random random;

        public GraphicsValues()
        {
            InitializeComponent();
            random = new Random();
            InitializeRMRGrid();
            InitializeRQDGrid();
        }

        private void InitializeRMRGrid()
        {
            // Configure grid settings
            gridRMR.AllowUserToAddRows = false;
            gridRMR.AllowUserToDeleteRows = false;
            gridRMR.ReadOnly = true;
            gridRMR.AutoGenerateColumns = false;
            gridRMR.RowHeadersVisible = false;
            gridRMR.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridRMR.BackgroundColor = System.Drawing.Color.White;
            gridRMR.Font = new System.Drawing.Font("Tahoma", 8.25F);

            // Clear any existing columns
            gridRMR.Columns.Clear();

            // Add RMR column
            DataGridViewTextBoxColumn colRMR = new DataGridViewTextBoxColumn();
            colRMR.Name = "RMR";
            colRMR.HeaderText = "RMR";
            colRMR.Width = 100;
            colRMR.ReadOnly = true;
            gridRMR.Columns.Add(colRMR);

            // Add Rock Quality column
            DataGridViewTextBoxColumn colRockQuality = new DataGridViewTextBoxColumn();
            colRockQuality.Name = "RockQuality";
            colRockQuality.HeaderText = "Rock Quality";
            colRockQuality.Width = 180;
            colRockQuality.ReadOnly = true;
            gridRMR.Columns.Add(colRockQuality);

            // Add third column for RMR values
            DataGridViewTextBoxColumn colColumn3 = new DataGridViewTextBoxColumn();
            colColumn3.Name = "Column3";
            colColumn3.HeaderText = "Value";
            colColumn3.Width = 40;
            colColumn3.ReadOnly = true;
            colColumn3.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            gridRMR.Columns.Add(colColumn3);

            // Add RMR data rows
            gridRMR.Rows.Add("1-20", "VERY POOR", "");
            gridRMR.Rows.Add("21-40", "POOR", "");
            gridRMR.Rows.Add("41-60", "FAIR", "");
            gridRMR.Rows.Add("61-80", "GOOD", "");
            gridRMR.Rows.Add("81-100", "VERY GOOD", "");
        }

        private void InitializeRQDGrid()
        {
            // Configure grid settings
            gridRQD.AllowUserToAddRows = false;
            gridRQD.AllowUserToDeleteRows = false;
            gridRQD.ReadOnly = true;
            gridRQD.AutoGenerateColumns = false;
            gridRQD.RowHeadersVisible = false;
            gridRQD.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridRQD.BackgroundColor = System.Drawing.Color.White;
            gridRQD.Font = new System.Drawing.Font("Tahoma", 8.25F);

            // Clear any existing columns
            gridRQD.Columns.Clear();

            // Add Rock Quality column
            DataGridViewTextBoxColumn colRockQuality = new DataGridViewTextBoxColumn();
            colRockQuality.Name = "RockQuality";
            colRockQuality.HeaderText = "Rock Quality";
            colRockQuality.Width = 200;
            colRockQuality.ReadOnly = true;
            gridRQD.Columns.Add(colRockQuality);

            // Add RQD column
            DataGridViewTextBoxColumn colRQD = new DataGridViewTextBoxColumn();
            colRQD.Name = "RQD";
            colRQD.HeaderText = "RQD";
            colRQD.Width = 100;
            colRQD.ReadOnly = true;
            gridRQD.Columns.Add(colRQD);

            // Add checkmark column
            DataGridViewTextBoxColumn colCheckmark = new DataGridViewTextBoxColumn();
            colCheckmark.Name = "Checkmark";
            colCheckmark.HeaderText = "";
            colCheckmark.Width = 35;
            colCheckmark.ReadOnly = true;
            gridRQD.Columns.Add(colCheckmark);

            // Add RQD data rows
            gridRQD.Rows.Add("Very Poor (completely weathered)", "<25%", "");
            gridRQD.Rows.Add("Poor (weathered)", "25% - 50%", "");
            gridRQD.Rows.Add("Fair (moderately weathered)", "51% - 75%", "");
            gridRQD.Rows.Add("Good (hard bulk)", "76% - 90%", "");
            gridRQD.Rows.Add("Very Good (fresh exposed)", "91% - 100%", "");
        }

        private void btnRMR1_Click(object sender, EventArgs e)
        {
            // Clear all values in column 3
            for (int i = 0; i < gridRMR.Rows.Count; i++)
            {
                gridRMR.Rows[i].Cells[2].Value = "";
                gridRMR.Rows[i].Cells[2].Style.ForeColor = Color.Black;
            }

            // RMR = 1-20, generate random number in this range
            int rmr = random.Next(1, 21);

            // Display the random RMR value in column 3 of first row (index 0)
            gridRMR.Rows[0].Cells[2].Value = rmr.ToString();
            gridRMR.Rows[0].Cells[2].Style.ForeColor = Color.DarkGreen;
            gridRMR.Rows[0].Cells[2].Style.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);

            string rqdText = GetRqdDesignationFromRmr(rmr);
            MessageBox.Show($"RMR Range: 1-20\nRandom RMR Value: {rmr}\nRQD: {rqdText}", "RMR to RQD Mapping", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnRMR2_Click(object sender, EventArgs e)
        {
            // Clear all values in column 3
            for (int i = 0; i < gridRMR.Rows.Count; i++)
            {
                gridRMR.Rows[i].Cells[2].Value = "";
                gridRMR.Rows[i].Cells[2].Style.ForeColor = Color.Black;
            }

            // RMR = 21-40, generate random number in this range
            int rmr = random.Next(21, 41);

            // Display the random RMR value in column 3 of second row (index 1)
            gridRMR.Rows[1].Cells[2].Value = rmr.ToString();
            gridRMR.Rows[1].Cells[2].Style.ForeColor = Color.DarkGreen;
            gridRMR.Rows[1].Cells[2].Style.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);

            string rqdText = GetRqdDesignationFromRmr(rmr);
            MessageBox.Show($"RMR Range: 21-40\nRandom RMR Value: {rmr}\nRQD: {rqdText}", "RMR to RQD Mapping", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnRMR3_Click(object sender, EventArgs e)
        {
            // Clear all values in column 3
            for (int i = 0; i < gridRMR.Rows.Count; i++)
            {
                gridRMR.Rows[i].Cells[2].Value = "";
                gridRMR.Rows[i].Cells[2].Style.ForeColor = Color.Black;
            }

            // RMR = 41-60, generate random number in this range
            int rmr = random.Next(41, 61);

            // Display the random RMR value in column 3 of third row (index 2)
            gridRMR.Rows[2].Cells[2].Value = rmr.ToString();
            gridRMR.Rows[2].Cells[2].Style.ForeColor = Color.DarkGreen;
            gridRMR.Rows[2].Cells[2].Style.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);

            string rqdText = GetRqdDesignationFromRmr(rmr);
            MessageBox.Show($"RMR Range: 41-60\nRandom RMR Value: {rmr}\nRQD: {rqdText}", "RMR to RQD Mapping", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnRMR4_Click(object sender, EventArgs e)
        {
            // Clear all values in column 3
            for (int i = 0; i < gridRMR.Rows.Count; i++)
            {
                gridRMR.Rows[i].Cells[2].Value = "";
                gridRMR.Rows[i].Cells[2].Style.ForeColor = Color.Black;
            }

            // RMR = 61-80, generate random number in this range
            int rmr = random.Next(61, 81);

            // Display the random RMR value in column 3 of fourth row (index 3)
            gridRMR.Rows[3].Cells[2].Value = rmr.ToString();
            gridRMR.Rows[3].Cells[2].Style.ForeColor = Color.DarkGreen;
            gridRMR.Rows[3].Cells[2].Style.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);

            string rqdText = GetRqdDesignationFromRmr(rmr);
            MessageBox.Show($"RMR Range: 61-80\nRandom RMR Value: {rmr}\nRQD: {rqdText}", "RMR to RQD Mapping", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnRMR5_Click(object sender, EventArgs e)
        {
            // Clear all values in column 3
            for (int i = 0; i < gridRMR.Rows.Count; i++)
            {
                gridRMR.Rows[i].Cells[2].Value = "";
                gridRMR.Rows[i].Cells[2].Style.ForeColor = Color.Black;
            }

            // RMR = 81-100, generate random number in this range
            int rmr = random.Next(81, 101);

            // Display the random RMR value in column 3 of fifth row (index 4)
            gridRMR.Rows[4].Cells[2].Value = rmr.ToString();
            gridRMR.Rows[4].Cells[2].Style.ForeColor = Color.DarkGreen;
            gridRMR.Rows[4].Cells[2].Style.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);

            string rqdText = GetRqdDesignationFromRmr(rmr);
            MessageBox.Show($"RMR Range: 81-100\nRandom RMR Value: {rmr}\nRQD: {rqdText}", "RMR to RQD Mapping", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnRMR6_Click(object sender, EventArgs e)
        {
            // Clear all checkmarks in column 3
            for (int i = 0; i < gridRMR.Rows.Count; i++)
            {
                gridRMR.Rows[i].Cells[2].Value = "";
                gridRMR.Rows[i].Cells[2].Style.ForeColor = Color.Black;
            }
        }

        private void btnRQD6_Click(object sender, EventArgs e)
        {
            // Clear all checkmarks in RQD grid column 3 (checkmark column)
            for (int i = 0; i < gridRQD.Rows.Count; i++)
            {
                gridRQD.Rows[i].Cells[2].Value = "";
                gridRQD.Rows[i].Cells[2].Style.ForeColor = Color.Black;
            }
        }

        private string GetRqdDesignationFromRmr(int rmr)
        {
            // Mapping based on typical RMR–RQD relationships
            if (rmr <= 20)
                return "0–25% (Very poor rock)";
            if (rmr <= 40)
                return "25%–50% (Poor rock)";
            if (rmr <= 60)
                return "51%–75% (Fair rock)";
            if (rmr <= 80)
                return "76%–90% (Good rock)";

            return "91%–100% (Very good rock)";
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
