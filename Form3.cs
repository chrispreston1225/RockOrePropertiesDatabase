using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RockOrePropertiesDatabase
{
    /// <summary>
    /// Help documentation form with topic selector
    /// Replaces the Dr. Explain external help system
    /// </summary>
    public partial class Form3 : Form
    {
        private Dictionary<string, string> helpTopics;

        public Form3()
        {
            try
            {
                InitializeComponent();
                ButtonSelectionHighlighter.Apply(this);
                LoadHelpContent();
                PopulateTopics();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error initializing Help Form:\n\n{ex.Message}\n\n{ex.StackTrace}",
                    "Help Initialization Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Loads all help content from markdown documentation files
        /// </summary>
        private void LoadHelpContent()
        {
            helpTopics = new Dictionary<string, string>();

            try
            {
                // Consolidated complete solution guide (required)
                LoadMarkdownFile("Help_1.md", "Complete User Guide", true);

                // Additional complete guide (optional)
                LoadMarkdownFile("Help_0.md", "Solution Overview");

                // Core docs (required)
                LoadMarkdownFile("USER_GUIDE.md", "User Guide", true);
                LoadMarkdownFile("ROCK_MECHANICS_TERMS.md", "Rock Mechanics Terms", true);

                // Extended docs (optional, loaded when present)
                LoadMarkdownFile("HELP_MANUAL.md", "Complete Manual");
                LoadMarkdownFile("KNOWLEDGE_BASE_MANUAL.md", "Knowledge Base");
                LoadMarkdownFile("ROCK_PROPERTIES_DATABASE_GUIDE.md", "Database Guide");
                LoadMarkdownFile("Help_Source\\FORMULA_REFERENCE.md", "Formula Reference");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error loading help content:\n\n{ex.Message}",
                    "Help Loading Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        /// <summary>
        /// Loads a markdown file and extracts topics based on headers
        /// </summary>
        private void LoadMarkdownFile(string relativePath, string sourcePrefix, bool isRequired = false)
        {
            string filePath = ResolveHelpFilePath(relativePath);

            if (string.IsNullOrWhiteSpace(filePath))
            {
                if (isRequired)
                {
                    MessageBox.Show(
                        $"Could not find required help file: {relativePath}\n\n" +
                        "Core help content will be incomplete.",
                        "Help File Not Found",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }

                System.Diagnostics.Debug.WriteLine($"Help file not found: {relativePath}");
                return;
            }

            try
            {
                string content = File.ReadAllText(filePath);
                ParseMarkdownContent(content, sourcePrefix);

                System.Diagnostics.Debug.WriteLine($"✓ Loaded {sourcePrefix} from: {filePath}");
            }
            catch (Exception ex)
            {
                if (isRequired)
                {
                    MessageBox.Show(
                        $"Error loading required help file: {relativePath}\n\n" +
                        $"Error: {ex.Message}\n\n" +
                        $"Path: {filePath}",
                        "Help Loading Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }

                System.Diagnostics.Debug.WriteLine($"✗ Error loading {relativePath}: {ex.Message}");
            }
        }

        private string ResolveHelpFilePath(string relativePath)
        {
            string[] candidatePaths = new[]
            {
                Path.Combine(Application.StartupPath, relativePath),
                Path.Combine(Application.StartupPath, "..", "..", relativePath),
                Path.Combine(Application.StartupPath, "..", "..", "..", relativePath),
                Path.Combine(Directory.GetCurrentDirectory(), relativePath),
                Path.Combine(Path.GetFullPath(Path.Combine(Application.StartupPath, "..", "..")), relativePath)
            };

            foreach (string path in candidatePaths)
            {
                if (File.Exists(path))
                {
                    return path;
                }
            }

            return null;
        }

        /// <summary>
        /// Parses markdown content and extracts topics based on headers
        /// </summary>
        private void ParseMarkdownContent(string content, string sourcePrefix)
        {
            string[] lines = content.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);
            StringBuilder currentSection = new StringBuilder();
            string currentTopic = null;
            bool inCodeBlock = false;

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i];

                // Track code blocks
                if (line.TrimStart().StartsWith("```"))
                {
                    inCodeBlock = !inCodeBlock;
                    if (currentTopic != null)
                        currentSection.AppendLine(line);
                    continue;
                }

                // Check for headers (# Header or ## Header)
                if (!inCodeBlock && line.StartsWith("#"))
                {
                    // Save previous topic if exists
                    if (currentTopic != null && currentSection.Length > 0)
                    {
                        string rawContent = currentSection.ToString();
                        if (!string.IsNullOrWhiteSpace(rawContent))
                        {
                            helpTopics[currentTopic] = rawContent;
                        }
                    }

                    // Start new topic
                    string headerText = line.TrimStart('#').Trim();
                    if (!string.IsNullOrWhiteSpace(headerText))
                    {
                        currentTopic = $"{sourcePrefix}: {headerText}";
                        currentSection.Clear();
                        currentSection.AppendLine(line); // Keep the header with markdown
                        currentSection.AppendLine();
                    }
                }
                else if (currentTopic != null)
                {
                    // Add content to current topic
                    currentSection.AppendLine(line);
                }
            }

            // Save last topic
            if (currentTopic != null && currentSection.Length > 0)
            {
                string rawContent = currentSection.ToString();
                if (!string.IsNullOrWhiteSpace(rawContent))
                {
                    helpTopics[currentTopic] = rawContent;
                }
            }
        }

        /// <summary>
        /// Formats markdown content with Microsoft Fluent Design styling
        /// </summary>
        private void FormatMarkdownContent(string markdown)
        {
            if (string.IsNullOrWhiteSpace(markdown))
            {
                txtHelpContent.Clear();
                return;
            }

            // Microsoft Fluent Design Color Palette - Enhanced for Attractiveness
            Color msBlue = Color.FromArgb(0, 120, 212);        // Microsoft Blue (primary)
            Color msDarkBlue = Color.FromArgb(0, 90, 158);     // Darker blue for emphasis
            Color msAccentBlue = Color.FromArgb(0, 99, 177);   // Accent blue
            Color msGray = Color.FromArgb(50, 49, 48);         // Microsoft Gray (text)
            Color msLightGray = Color.FromArgb(96, 94, 92);    // Light gray for secondary
            Color msCodeGray = Color.FromArgb(243, 242, 241);  // Code background
            Color msTextGray = Color.FromArgb(32, 31, 30);     // Primary text color

            // Additional vibrant colors for visual appeal
            Color msGreen = Color.FromArgb(16, 124, 16);       // Success green
            Color msTeal = Color.FromArgb(0, 183, 195);        // Teal accent
            Color msPurple = Color.FromArgb(136, 23, 152);     // Purple accent
            Color msOrange = Color.FromArgb(218, 59, 1);       // Orange for warnings/emphasis
            Color msDarkGray = Color.FromArgb(68, 68, 68);     // Dark gray for body text

            txtHelpContent.Clear();
            string[] lines = markdown.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);
            bool inCodeBlock = false;

            foreach (string line in lines)
            {
                string processedLine = line;

                // Handle code blocks
                if (line.TrimStart().StartsWith("```"))
                {
                    inCodeBlock = !inCodeBlock;
                    continue;
                }

                if (inCodeBlock)
                {
                    // Code block - Microsoft style with green monospace text
                    AppendText("    " + processedLine + "\n", 
                        new Font("Consolas", 9.5F), 
                        msGreen, 
                        FontStyle.Regular);
                    continue;
                }

                // Check for headers
                if (processedLine.TrimStart().StartsWith("# "))
                {
                    // H1 - Microsoft Display/Hero Title
                    string headerText = processedLine.TrimStart('#').Trim();
                    AppendText(headerText + "\n", 
                        new Font("Segoe UI Light", 20F, FontStyle.Regular), 
                        msBlue, 
                        FontStyle.Regular);
                    continue;
                }
                else if (processedLine.TrimStart().StartsWith("## "))
                {
                    // H2 - Microsoft Section Header
                    string headerText = processedLine.TrimStart('#').Trim();
                    AppendText(headerText + "\n", 
                        new Font("Segoe UI Semibold", 16F, FontStyle.Bold), 
                        msDarkBlue, 
                        FontStyle.Bold);
                    continue;
                }
                else if (processedLine.TrimStart().StartsWith("### "))
                {
                    // H3 - Microsoft Subsection with purple accent
                    string headerText = processedLine.TrimStart('#').Trim();
                    AppendText(headerText + "\n", 
                        new Font("Segoe UI Semibold", 12F, FontStyle.Bold), 
                        msPurple, 
                        FontStyle.Bold);
                    continue;
                }

                // Handle bold text **text** or __text__
                processedLine = ProcessInlineFormatting(processedLine);

                // Handle list items
                if (processedLine.TrimStart().StartsWith("- ") || processedLine.TrimStart().StartsWith("* "))
                {
                    string indent = new string(' ', processedLine.Length - processedLine.TrimStart().Length);
                    string listText = processedLine.TrimStart().Substring(2);

                    // Microsoft style bullet with vibrant teal color
                    AppendText(indent + "• ", 
                        new Font("Segoe UI", 10F), 
                        msTeal, 
                        FontStyle.Regular);
                    AppendText(listText + "\n", 
                        new Font("Segoe UI", 10F), 
                        msDarkGray, 
                        FontStyle.Regular);
                    continue;
                }
                else if (System.Text.RegularExpressions.Regex.IsMatch(processedLine.TrimStart(), @"^\d+\.\s"))
                {
                    // Numbered list - Microsoft style with vibrant green numbers - keep each step on separate line
                    var match = System.Text.RegularExpressions.Regex.Match(processedLine.TrimStart(), @"^(\d+\.\s)(.*)");
                    if (match.Success)
                    {
                        string indent = new string(' ', processedLine.Length - processedLine.TrimStart().Length);
                        AppendText(indent + match.Groups[1].Value, 
                            new Font("Segoe UI Semibold", 10F, FontStyle.Bold), 
                            msGreen, 
                            FontStyle.Bold);
                        AppendText(match.Groups[2].Value + "\n", 
                            new Font("Segoe UI", 10F), 
                            msDarkGray, 
                            FontStyle.Regular);
                        continue;
                    }
                }

                // Handle horizontal rules
                if (processedLine.Trim() == "---" || processedLine.Trim() == "___")
                {
                    AppendText(new string('─', 80) + " ", 
                        new Font("Segoe UI", 8F), 
                        msTeal, 
                        FontStyle.Regular);
                    continue;
                }

                // Append regular text - Microsoft body text style
                if (!string.IsNullOrWhiteSpace(processedLine) || line.Length == 0)
                {
                    AppendText(processedLine + " ", 
                        new Font("Segoe UI", 10F), 
                        msDarkGray, 
                        FontStyle.Regular);
                }
            }

            // Scroll to top
            txtHelpContent.SelectionStart = 0;
            txtHelpContent.SelectionLength = 0;
            txtHelpContent.ScrollToCaret();
        }

        /// <summary>
        /// Appends formatted text to the RichTextBox
        /// </summary>
        private void AppendText(string text, Font font, Color color, FontStyle style)
        {
            int start = txtHelpContent.TextLength;
            txtHelpContent.AppendText(text);
            txtHelpContent.Select(start, text.Length);
            txtHelpContent.SelectionFont = font;
            txtHelpContent.SelectionColor = color;
            txtHelpContent.SelectionStart = txtHelpContent.TextLength;
            txtHelpContent.SelectionLength = 0;
        }

        /// <summary>
        /// Processes inline markdown formatting like bold and italic
        /// </summary>
        private string ProcessInlineFormatting(string text)
        {
            // For now, we'll strip markdown but keep the text
            // In a RichTextBox we could apply actual bold/italic formatting
            text = text.Replace("**", "").Replace("__", "");
            text = text.Replace("*", "").Replace("_", "");

            // Remove markdown links [text](url) -> text
            while (text.Contains("[") && text.Contains("]("))
            {
                int start = text.IndexOf('[');
                int middle = text.IndexOf("](", start);
                int end = text.IndexOf(')', middle);

                if (start >= 0 && middle > start && end > middle)
                {
                    string linkText = text.Substring(start + 1, middle - start - 1);
                    text = text.Substring(0, start) + linkText + text.Substring(end + 1);
                }
                else
                {
                    break;
                }
            }

            return text;
        }

        /// <summary>
        /// Populates the combobox with alphabetically sorted topics
        /// </summary>
        private void PopulateTopics()
        {
            // Debug: Show topic count
            System.Diagnostics.Debug.WriteLine($"PopulateTopics called. Total topics loaded: {helpTopics?.Count ?? 0}");

            if (helpTopics == null || helpTopics.Count == 0)
            {
                cboTopics.Items.Add("No help topics available");
                cboTopics.SelectedIndex = 0;

                // Microsoft error styling
                txtHelpContent.Clear();
                AppendText("Help Documentation Not Found\n", 
                    new Font("Segoe UI Light", 18F, FontStyle.Regular), 
                    Color.FromArgb(196, 43, 28), // Microsoft Red
                    FontStyle.Regular);
                AppendText("The following documentation files are required:\n", 
                    new Font("Segoe UI", 10F), 
                    Color.FromArgb(50, 49, 48), 
                    FontStyle.Regular);
                AppendText("  • ", 
                    new Font("Segoe UI", 10F), 
                    Color.FromArgb(0, 120, 212), 
                    FontStyle.Regular);
                AppendText("Help_1.md\n", 
                    new Font("Segoe UI Semibold", 10F, FontStyle.Bold), 
                    Color.FromArgb(50, 49, 48), 
                    FontStyle.Bold);
                AppendText("  • ", 
                    new Font("Segoe UI", 10F), 
                    Color.FromArgb(0, 120, 212), 
                    FontStyle.Regular);
                AppendText("USER_GUIDE.md\n", 
                    new Font("Segoe UI Semibold", 10F, FontStyle.Bold), 
                    Color.FromArgb(50, 49, 48), 
                    FontStyle.Bold);
                AppendText("  • ", 
                    new Font("Segoe UI", 10F), 
                    Color.FromArgb(0, 120, 212), 
                    FontStyle.Regular);
                AppendText("ROCK_MECHANICS_TERMS.md\n", 
                    new Font("Segoe UI Semibold", 10F, FontStyle.Bold), 
                    Color.FromArgb(50, 49, 48), 
                    FontStyle.Bold);
                AppendText("Location Information\n", 
                    new Font("Segoe UI Semibold", 11F, FontStyle.Bold), 
                    Color.FromArgb(0, 99, 177), 
                    FontStyle.Bold);
                AppendText($"Application path: {Application.StartupPath}\n", 
                    new Font("Consolas", 9F), 
                    Color.FromArgb(96, 94, 92), 
                    FontStyle.Regular);
                AppendText($"Current directory: {Directory.GetCurrentDirectory()}", 
                    new Font("Consolas", 9F), 
                    Color.FromArgb(96, 94, 92), 
                    FontStyle.Regular);
                return;
            }

            // Add a welcome/overview item with Microsoft styling
            cboTopics.Items.Add("=== WELCOME: Help System Overview ===");
            helpTopics["=== WELCOME: Help System Overview ==="] = 
                "# Rock/Ore Properties Analyzer\n\n" +
                "Welcome to the help documentation system.\n\n" +
                "## Getting Started\n\n" +
                "Select any topic from the dropdown menu above to view detailed help information.\n\n" +
                "### Available Help Sections\n\n" +
                "**User Guide**\n" +
                "Step-by-step instructions for using the application. Learn how to:\n" +
                "- Add new rocks and ores\n" +
                "- Enter properties and geology parameters\n" +
                "- Use the AI estimation tools\n" +
                "- Perform calculations\n" +
                "- Save and manage records\n" +
                "- Export data to Excel\n\n" +
                "**Rock Mechanics Terms**\n" +
                "Comprehensive definitions of rock mechanics terminology including:\n" +
                "- RMR (Rock Mass Rating)\n" +
                "- RQD (Rock Quality Designation)\n" +
                "- JRC (Joint Roughness Coefficient)\n" +
                "- Young's Modulus and elastic properties\n" +
                "- Wave velocities and strength properties\n" +
                "- Classification and structural terms\n\n" +
                "**Complete User Guide**\n" +
                "Comprehensive end-to-end instructions for every major feature in the complete solution, including:\n" +
                "- Input groups and required fields\n" +
                "- Database operations (new/add/update/delete)\n" +
                "- Calculation interpretation and quality checks\n" +
                "- Excel export behavior and troubleshooting\n\n" +
                "**Formula Reference**\n" +
                "Engineering formulas and constants used throughout the application.\n\n" +
                "## Quick Start Guide\n\n" +
                "1. Enter rock or ore name and basic information\n" +
                "2. Click **Estimate Values** for AI-powered property suggestions\n" +
                "3. Enter or verify geology parameters (RMR, RQD, JRC)\n" +
                "4. Add physical properties, strengths, and elastic values\n" +
                "5. Review calculated results\n" +
                "6. Click **Add to Database** to save your record\n" +
                "7. Use **Export to Excel** to export data for analysis\n\n" +
                "## Using This Help\n\n" +
                "- **Browse Topics**: Select from the dropdown menu above\n" +
                "- **Search**: Use the search box to find specific information\n" +
                "- **Navigate**: Scroll through topics using your mouse or keyboard\n\n" +
                "Select a topic above to begin.";

            // Add all topics alphabetically
            var sortedTopics = helpTopics.Keys.Where(k => !k.StartsWith("===")).OrderBy(k => k).ToList();

            System.Diagnostics.Debug.WriteLine($"Adding {sortedTopics.Count} topics to combobox:");

            foreach (string topic in sortedTopics)
            {
                cboTopics.Items.Add(topic);
                System.Diagnostics.Debug.WriteLine($"  • {topic}");
            }

            // Set default selection
            if (cboTopics.Items.Count > 0)
            {
                cboTopics.SelectedIndex = 0;
                System.Diagnostics.Debug.WriteLine($"Selected default topic: {cboTopics.SelectedItem}");
            }
        }

        /// <summary>
        /// Handles topic selection change
        /// </summary>
        private void cboTopics_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboTopics.SelectedItem == null)
                return;

            string selectedTopic = cboTopics.SelectedItem.ToString();

            if (helpTopics.ContainsKey(selectedTopic))
            {
                FormatMarkdownContent(helpTopics[selectedTopic]);
            }
            else
            {
                // Microsoft error styling
                txtHelpContent.Clear();
                AppendText("Content Unavailable\n", 
                    new Font("Segoe UI Light", 18F, FontStyle.Regular), 
                    Color.FromArgb(196, 43, 28), // Microsoft Red
                    FontStyle.Regular);
                AppendText("\nThe selected topic content could not be loaded.\n", 
                    new Font("Segoe UI", 10F), 
                    Color.FromArgb(50, 49, 48), 
                    FontStyle.Regular);
                AppendText("Please try selecting a different topic.", 
                    new Font("Segoe UI", 10F), 
                    Color.FromArgb(96, 94, 92), 
                    FontStyle.Italic);
            }
        }

        /// <summary>
        /// Handles the Close button click
        /// </summary>
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        /// <summary>
        /// Handles the Search button click - filters topics
        /// </summary>
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchTerm = txtSearch.Text.Trim().ToLower();

            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                // Reset to show all topics
                cboTopics.Items.Clear();
                PopulateTopics();
                return;
            }

            // Filter topics
            cboTopics.Items.Clear();
            var matchingTopics = helpTopics.Keys
                .Where(k => k.ToLower().Contains(searchTerm) || 
                           helpTopics[k].ToLower().Contains(searchTerm))
                .OrderBy(k => k)
                .ToList();

            if (matchingTopics.Count > 0)
            {
                foreach (string topic in matchingTopics)
                {
                    cboTopics.Items.Add(topic);
                }
                cboTopics.SelectedIndex = 0;
            }
            else
            {
                cboTopics.Items.Add("No matching topics found");
                cboTopics.SelectedIndex = 0;

                // Microsoft no-results styling
                txtHelpContent.Clear();
                AppendText("No Results Found\n", 
                    new Font("Segoe UI Light", 18F, FontStyle.Regular), 
                    Color.FromArgb(0, 120, 212), // Microsoft Blue
                    FontStyle.Regular);
                AppendText($"No topics match the search term: ", 
                    new Font("Segoe UI", 10F), 
                    Color.FromArgb(50, 49, 48), 
                    FontStyle.Regular);
                AppendText($"'{searchTerm}'\n", 
                    new Font("Segoe UI Semibold", 10F, FontStyle.Bold), 
                    Color.FromArgb(0, 120, 212), 
                    FontStyle.Bold);
                AppendText("Try These Suggestions\n", 
                    new Font("Segoe UI Semibold", 12F, FontStyle.Bold), 
                    Color.FromArgb(0, 99, 177), 
                    FontStyle.Bold);
                AppendText("  • ", 
                    new Font("Segoe UI", 10F), 
                    Color.FromArgb(0, 120, 212), 
                    FontStyle.Regular);
                AppendText("Check your spelling\n", 
                    new Font("Segoe UI", 10F), 
                    Color.FromArgb(50, 49, 48), 
                    FontStyle.Regular);
                AppendText("  • ", 
                    new Font("Segoe UI", 10F), 
                    Color.FromArgb(0, 120, 212), 
                    FontStyle.Regular);
                AppendText("Try different or more general keywords\n", 
                    new Font("Segoe UI", 10F), 
                    Color.FromArgb(50, 49, 48), 
                    FontStyle.Regular);
                AppendText("  • ", 
                    new Font("Segoe UI", 10F), 
                    Color.FromArgb(0, 120, 212), 
                    FontStyle.Regular);
                AppendText("Click ", 
                    new Font("Segoe UI", 10F), 
                    Color.FromArgb(50, 49, 48), 
                    FontStyle.Regular);
                AppendText("Clear", 
                    new Font("Segoe UI Semibold", 10F, FontStyle.Bold), 
                    Color.FromArgb(0, 120, 212), 
                    FontStyle.Bold);
                AppendText(" to view all available topics", 
                    new Font("Segoe UI", 10F), 
                    Color.FromArgb(50, 49, 48), 
                    FontStyle.Regular);
            }
        }

        /// <summary>
        /// Allows Enter key to trigger search
        /// </summary>
        private void txtSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnSearch_Click(sender, e);
                e.Handled = true;
            }
        }

        /// <summary>
        /// Clears the search and shows all topics
        /// </summary>
        private void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Text = string.Empty;
            cboTopics.Items.Clear();
            PopulateTopics();
        }
    }
}
