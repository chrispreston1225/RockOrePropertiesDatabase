using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace SeismicWaveCalculator
{
    public partial class Form1 : Form
    {
        private PrintDocument printDocument;
        private string printContent;

        public Form1()
        {
            InitializeComponent();
            printDocument = new PrintDocument();
            printDocument.PrintPage += new PrintPageEventHandler(PrintDocument_PrintPage);
        }

        private void AppendBoldText(string text)
        {
            int start = txtResults.TextLength;
            txtResults.AppendText(text);
            int end = txtResults.TextLength;
            txtResults.Select(start, end - start);
            txtResults.SelectionFont = new Font("Microsoft Sans Serif", 8F, FontStyle.Bold);
            txtResults.SelectionColor = Color.Red;
            txtResults.Select(end, 0);
            txtResults.SelectionColor = txtResults.ForeColor; // Reset to default color
        }

        private void AppendBoldDarkBlueText(string text)
        {
            int start = txtResults.TextLength;
            txtResults.AppendText(text);
            int end = txtResults.TextLength;
            txtResults.Select(start, end - start);
            txtResults.SelectionFont = new Font("Microsoft Sans Serif", 8F, FontStyle.Bold);
            txtResults.SelectionColor = Color.DarkBlue;
            txtResults.Select(end, 0);
            txtResults.SelectionColor = txtResults.ForeColor; // Reset to default color
        }

        private void AppendNormalText(string text)
        {
            txtResults.AppendText(text);
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                // Clear previous results
                txtResults.Clear();

                // Get input values
                if (!double.TryParse(txtYoungsModulus.Text, out double youngsModulusGPa))
                {
                    MessageBox.Show("Please enter a valid numeric value for Young's Modulus.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtYoungsModulus.Clear();
                    txtPoissonsRatio.Clear();
                    txtDensity.Clear();
                    txtYoungsModulus.Focus();
                    return;
                }

                if (!double.TryParse(txtPoissonsRatio.Text, out double poissonsRatio))
                {
                    MessageBox.Show("Please enter a valid numeric value for Poisson's Ratio.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtYoungsModulus.Clear();
                    txtPoissonsRatio.Clear();
                    txtDensity.Clear();
                    txtPoissonsRatio.Focus();
                    return;
                }

                if (!double.TryParse(txtDensity.Text, out double density))
                {
                    MessageBox.Show("Please enter a valid numeric value for Density.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtYoungsModulus.Clear();
                    txtPoissonsRatio.Clear();
                    txtDensity.Clear();
                    txtDensity.Focus();
                    return;
                }

                if (!double.TryParse(txtDistance.Text, out double distance))
                {
                    MessageBox.Show("Please enter a valid numeric value for Distance.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtDistance.Focus();
                    return;
                }

                // Validate ranges
                if (youngsModulusGPa < 10 || youngsModulusGPa > 120)
                {
                    MessageBox.Show("Young's Modulus must be between 10 and 120 GPa.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtYoungsModulus.Clear();
                    txtPoissonsRatio.Clear();
                    txtDensity.Clear();
                    txtYoungsModulus.Focus();
                    return;
                }

                if (poissonsRatio < 0.05 || poissonsRatio > 0.40)
                {
                    MessageBox.Show("Poisson's Ratio must be between 0.05 and 0.40.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtYoungsModulus.Clear();
                    txtPoissonsRatio.Clear();
                    txtDensity.Clear();
                    txtPoissonsRatio.Focus();
                    return;
                }

                if (density < 1500 || density > 3500)
                {
                    MessageBox.Show("Density must be between 1500 and 3500 kg/m³.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtYoungsModulus.Clear();
                    txtPoissonsRatio.Clear();
                    txtDensity.Clear();
                    txtDensity.Focus();
                    return;
                }

                if (distance < 0)
                {
                    MessageBox.Show("Distance must be a positive value.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDistance.Focus();
                    return;
                }

                // Convert GPa to Pa for velocity calculations only (1 GPa = 1e9 Pa)
                double youngsModulusPa = youngsModulusGPa * 1e9;

                // Calculate S-wave velocity (Vs) from Young's modulus and Poisson's ratio
                // Vs = sqrt(E / (2 * ρ * (1 + ν)))
                double vs = Math.Sqrt(youngsModulusPa / (2 * density * (1 + poissonsRatio)));

                // Calculate P-wave velocity (Vp) from Young's modulus and Poisson's ratio
                // Vp = sqrt(E * (1 - ν) / (ρ * (1 + ν) * (1 - 2ν)))
                double vp = Math.Sqrt(youngsModulusPa * (1 - poissonsRatio) / (density * (1 + poissonsRatio) * (1 - 2 * poissonsRatio)));

                // Validate calculated wave velocities
                if (vp < 2500 || vp > 7000)
                {
                    MessageBox.Show($"Calculated P-wave velocity ({vp:F2} m/s) is outside the expected range (2500-7000 m/s).\n\nPlease check your input values.", "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                if (vs < 2000 || vs > 5500)
                {
                    MessageBox.Show($"Calculated S-wave velocity ({vs:F2} m/s) is outside the expected range (2000-5500 m/s).\n\nPlease check your input values.", "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                // Propagate calculated velocities to the velocity input section
                txtPWaveVelocity.Text = vp.ToString("F2");
                txtSWaveVelocity.Text = vs.ToString("F2");
                txtVelocityDensity.Text = density.ToString("F2");

                // Calculate travel times if distance is provided
                double travelTimeP = distance > 0 ? distance / vp : 0;
                double travelTimeS = distance > 0 ? distance / vs : 0;
                double timeDifference = travelTimeS - travelTimeP;

                // Calculate bulk modulus from Young's modulus and Poisson's ratio (in GPa)
                double bulkModulusGPa = youngsModulusGPa / (3 * (1 - 2 * poissonsRatio));

                // Calculate shear modulus from Young's modulus and Poisson's ratio (in GPa)
                double shearModulusGPa = youngsModulusGPa / (2 * (1 + poissonsRatio));

                // Calculate Lamé's first parameter (λ) (in GPa)
                double lameFirstParameterGPa = youngsModulusGPa * poissonsRatio / ((1 + poissonsRatio) * (1 - 2 * poissonsRatio));

                // Calculate P-wave modulus (M = λ + 2μ = K + 4/3μ) (in GPa)
                double pWaveModulusGPa = lameFirstParameterGPa + 2 * shearModulusGPa;

                // Display results with bold red headers
                AppendBoldText("=== WAVE VELOCITY CALCULATION ===\n\n");
                AppendBoldText("Input Parameters:\n");
                AppendNormalText($"  Young's Modulus: {youngsModulusGPa:F2} GPa\n");
                AppendNormalText($"  Poisson's Ratio: {poissonsRatio:F4}\n");
                AppendNormalText($"  Density: {density:F2} kg/m³\n\n");
                
                AppendBoldText("Calculated Moduli:\n");
                AppendNormalText($"  Bulk Modulus: {bulkModulusGPa:F2} GPa\n");
                AppendNormalText($"  Shear Modulus: {shearModulusGPa:F2} GPa\n\n");
                
                AppendBoldText("Stiffness Properties:\n");
                AppendNormalText($"  Bulk Stiffness (K): {bulkModulusGPa:F2} GPa\n");
                AppendNormalText($"  Shear Stiffness (G): {shearModulusGPa:F2} GPa\n");
                AppendNormalText($"  Lamé's First Parameter (λ): {lameFirstParameterGPa:F2} GPa\n");
                AppendNormalText($"  P-Wave Modulus (M): {pWaveModulusGPa:F2} GPa\n");
                AppendNormalText($"  Young's Modulus (E): {youngsModulusGPa:F2} GPa\n\n");
                
                AppendBoldText("Wave Velocities:\n");
                AppendNormalText($"  P-Wave Velocity (Vp): {vp:F2} m/s\n");
                AppendNormalText($"  S-Wave Velocity (Vs): {vs:F2} m/s\n");
                AppendNormalText($"  Vp/Vs Ratio: {(vp / vs):F3}\n\n");

                if (distance > 0)
                {
                    AppendBoldText("Travel Times:\n");
                    AppendNormalText($"  Distance: {distance:F2} m\n");
                    AppendNormalText($"  P-Wave Travel Time: {travelTimeP:F6} seconds\n");
                    AppendNormalText($"  S-Wave Travel Time: {travelTimeS:F6} seconds\n");
                    AppendNormalText($"  Time Difference (S-P): {timeDifference:F6} seconds\n");
                }

                // Scroll to top
                txtResults.Select(0, 0);
                txtResults.ScrollToCaret();
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numeric values for all fields.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtYoungsModulus.Clear();
                txtPoissonsRatio.Clear();
                txtDensity.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Calculation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtYoungsModulus.Clear();
                txtPoissonsRatio.Clear();
                txtDensity.Clear();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Do you want to clear all fields in the Calculate Wave Velocities section?",
                "Confirm Clear",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // User clicked Yes - clear all textboxes
                txtYoungsModulus.Clear();
                txtPoissonsRatio.Clear();
                txtDensity.Clear();
                txtDistance.Clear();
                txtResults.Clear();
                txtYoungsModulus.Focus();
            }
            else
            {
                // User clicked No - set to default values with 3 decimal places
                txtYoungsModulus.Text = "60.000";
                txtPoissonsRatio.Text = "0.350";
                txtDensity.Text = "2700.000";
                txtDistance.Text = "1.000";
                txtYoungsModulus.Focus();
            }
        }

        private void btnCalculateFromVelocity_Click(object sender, EventArgs e)
        {
            try
            {
                // Clear previous results
                txtResults.Clear();

                // Get input values
                if (!double.TryParse(txtPWaveVelocity.Text, out double vp))
                {
                    MessageBox.Show("Please enter a valid numeric value for P-Wave Velocity.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPWaveVelocity.Focus();
                    return;
                }

                if (!double.TryParse(txtSWaveVelocity.Text, out double vs))
                {
                    MessageBox.Show("Please enter a valid numeric value for S-Wave Velocity.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtSWaveVelocity.Focus();
                    return;
                }

                if (!double.TryParse(txtVelocityDensity.Text, out double density))
                {
                    MessageBox.Show("Please enter a valid numeric value for Density.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtVelocityDensity.Focus();
                    return;
                }

                // Validate ranges
                if (vp < 2500 || vp > 7000)
                {
                    MessageBox.Show("P-Wave Velocity must be between 2500 and 7000 m/s.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPWaveVelocity.Focus();
                    return;
                }

                if (vs < 2500 || vs > 5000)
                {
                    MessageBox.Show("S-Wave Velocity must be between 2500 and 5000 m/s.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtSWaveVelocity.Focus();
                    return;
                }

                if (density < 1500 || density > 3500)
                {
                    MessageBox.Show("Density must be between 1500 and 3500 kg/m³.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtVelocityDensity.Focus();
                    return;
                }

                // Validate Vp > Vs
                if (vp <= vs)
                {
                    MessageBox.Show("P-Wave Velocity must be greater than S-Wave Velocity.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPWaveVelocity.Focus();
                    return;
                }

                // Calculate Poisson's ratio from velocity ratio
                // ν = (Vp² - 2Vs²) / (2(Vp² - Vs²))
                double poissonsRatio = (vp * vp - 2 * vs * vs) / (2 * (vp * vp - vs * vs));

                // Calculate shear modulus from S-wave velocity (in Pa, then convert to GPa)
                // μ = ρ * Vs²
                double shearModulusPa = density * vs * vs;
                double shearModulusGPa = shearModulusPa / 1e9;

                // Calculate Young's modulus from shear modulus and Poisson's ratio (in GPa)
                // E = 2μ(1 + ν)
                double youngsModulusGPa = 2 * shearModulusGPa * (1 + poissonsRatio);

                // Calculate bulk modulus from Young's modulus and Poisson's ratio (in GPa)
                // K = E / (3(1 - 2ν))
                double bulkModulusGPa = youngsModulusGPa / (3 * (1 - 2 * poissonsRatio));

                // Calculate Lamé's first parameter (λ) (in GPa)
                double lameFirstParameterGPa = youngsModulusGPa * poissonsRatio / ((1 + poissonsRatio) * (1 - 2 * poissonsRatio));

                // Calculate P-wave modulus (M = λ + 2μ = K + 4/3μ) (in GPa)
                double pWaveModulusGPa = lameFirstParameterGPa + 2 * shearModulusGPa;

                // Propagate calculated properties to the elastic properties input section
                txtYoungsModulus.Text = youngsModulusGPa.ToString("F2");
                txtPoissonsRatio.Text = poissonsRatio.ToString("F4");
                txtDensity.Text = density.ToString("F2");

                // Validate calculated properties
                if (youngsModulusGPa < 10 || youngsModulusGPa > 120)
                {
                    MessageBox.Show($"Calculated Young's Modulus ({youngsModulusGPa:F2} GPa) is outside the expected range (10-120 GPa).\n\nPlease check your input values.", "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                if (poissonsRatio < 0.05 || poissonsRatio > 0.40)
                {
                    MessageBox.Show($"Calculated Poisson's Ratio ({poissonsRatio:F4}) is outside the expected range (0.05-0.40).\n\nPlease check your input values.", "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                // Display results with bold dark blue headers
                AppendBoldDarkBlueText("=== ELASTIC PROPERTIES CALCULATION ===\n\n");
                AppendBoldDarkBlueText("Input Parameters:\n");
                AppendNormalText($"  P-Wave Velocity (Vp): {vp:F2} m/s\n");
                AppendNormalText($"  S-Wave Velocity (Vs): {vs:F2} m/s\n");
                AppendNormalText($"  Density: {density:F2} kg/m³\n");
                AppendNormalText($"  Vp/Vs Ratio: {(vp / vs):F3}\n\n");

                AppendBoldDarkBlueText("Calculated Elastic Properties:\n");
                AppendNormalText($"  Young's Modulus: {youngsModulusGPa:F2} GPa\n");
                AppendNormalText($"  Poisson's Ratio: {poissonsRatio:F4}\n");
                AppendNormalText($"  Bulk Modulus: {bulkModulusGPa:F2} GPa\n");
                AppendNormalText($"  Shear Modulus: {shearModulusGPa:F2} GPa\n\n");

                AppendBoldDarkBlueText("Stiffness Properties:\n");
                AppendNormalText($"  Bulk Stiffness (K): {bulkModulusGPa:F2} GPa\n");
                AppendNormalText($"  Shear Stiffness (G): {shearModulusGPa:F2} GPa\n");
                AppendNormalText($"  Lamé's First Parameter (λ): {lameFirstParameterGPa:F2} GPa\n");
                AppendNormalText($"  P-Wave Modulus (M): {pWaveModulusGPa:F2} GPa\n");
                AppendNormalText($"  Young's Modulus (E): {youngsModulusGPa:F2} GPa\n");

                // Scroll to top
                txtResults.Select(0, 0);
                txtResults.ScrollToCaret();
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numeric values for all fields.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Calculation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClearVelocity_Click(object sender, EventArgs e)
        {
            txtPWaveVelocity.Clear();
            txtSWaveVelocity.Clear();
            txtVelocityDensity.Clear();
            txtResults.Clear();
            txtPWaveVelocity.Focus();
        }

        private void btnCopyToClipboard_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtResults.Text))
                {
                    MessageBox.Show("No results to copy. Please perform a calculation first.", "No Results", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                Clipboard.SetText(txtResults.Text);
                MessageBox.Show("Results copied to clipboard successfully.", "Copy Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error copying to clipboard: {ex.Message}", "Copy Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSaveAs_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtResults.Text))
                {
                    MessageBox.Show("No results to save. Please perform a calculation first.", "No Results", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Text Files (*.txt)|*.txt|Rich Text Format (*.rtf)|*.rtf|All Files (*.*)|*.*";
                saveFileDialog.DefaultExt = "txt";
                saveFileDialog.FileName = $"SeismicCalculation_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
                saveFileDialog.Title = "Save Results As";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    if (saveFileDialog.FileName.EndsWith(".rtf", StringComparison.OrdinalIgnoreCase))
                    {
                        txtResults.SaveFile(saveFileDialog.FileName, RichTextBoxStreamType.RichText);
                    }
                    else
                    {
                        File.WriteAllText(saveFileDialog.FileName, txtResults.Text);
                    }
                    
                    MessageBox.Show($"Results saved successfully to:\n{saveFileDialog.FileName}", "Save Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Ask if user wants to open the saved file
                    DialogResult openFile = MessageBox.Show(
                        "Do you want to open the saved file?",
                        "Open File",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (openFile == DialogResult.Yes)
                    {
                        try
                        {
                            System.Diagnostics.Process.Start(saveFileDialog.FileName);
                        }
                        catch (Exception openEx)
                        {
                            MessageBox.Show($"Error opening file: {openEx.Message}", "Open Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving file: {ex.Message}", "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtResults.Text))
                {
                    MessageBox.Show("No results to print. Please perform a calculation first.", "No Results", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Prepare the content for printing
                StringBuilder printBuilder = new StringBuilder();
                printBuilder.AppendLine("================================================================================");
                printBuilder.AppendLine("                    SEISMIC WAVE CALCULATOR");
                printBuilder.AppendLine("                  WITH TIME DISPLACEMENT");
                printBuilder.AppendLine("================================================================================");
                printBuilder.AppendLine($"Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                printBuilder.AppendLine("================================================================================");
                printBuilder.AppendLine();
                printBuilder.AppendLine(txtResults.Text);
                printBuilder.AppendLine();
                printBuilder.AppendLine("================================================================================");
                printBuilder.AppendLine("End of Report");
                printBuilder.AppendLine("================================================================================");

                printContent = printBuilder.ToString();

                // Show print dialog
                PrintDialog printDialog = new PrintDialog();
                printDialog.Document = printDocument;

                if (printDialog.ShowDialog() == DialogResult.OK)
                {
                    printDocument.Print();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error printing: {ex.Message}", "Print Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            // Set up fonts
            Font headerFont = new Font("Arial", 10, FontStyle.Bold);
            Font bodyFont = new Font("Courier New", 9);

            // Set up brushes
            Brush brush = Brushes.Black;

            // Set margins
            float leftMargin = e.MarginBounds.Left;
            float topMargin = e.MarginBounds.Top;
            float yPos = topMargin;
            float lineHeight = bodyFont.GetHeight(e.Graphics);

            // Print the content
            string[] lines = printContent.Split('\n');
            
            foreach (string line in lines)
            {
                // Check if we need a new page
                if (yPos + lineHeight > e.MarginBounds.Bottom)
                {
                    e.HasMorePages = true;
                    return;
                }

                // Print the line
                e.Graphics.DrawString(line, bodyFont, brush, leftMargin, yPos);
                yPos += lineHeight;
            }

            e.HasMorePages = false;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
