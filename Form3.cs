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
                // Load USER_GUIDE.md content
                LoadMarkdownFile("USER_GUIDE.md", "User Guide");

                // Load FORMULA_REFERENCE.md content
                LoadMarkdownFile(Path.Combine("Help_Source", "FORMULA_REFERENCE.md"), "Formula Reference");

                // Load KNOWLEDGE_BASE_MANUAL.md content
                LoadMarkdownFile("KNOWLEDGE_BASE_MANUAL.md", "Knowledge Base");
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
        private void LoadMarkdownFile(string relativePath, string sourcePrefix)
        {
            string filePath = Path.Combine(Application.StartupPath, relativePath);

            if (!File.Exists(filePath))
            {
                // Try one level up (development environment)
                filePath = Path.Combine(Application.StartupPath, "..", "..", relativePath);

                if (!File.Exists(filePath))
                {
                    // Try two levels up
                    filePath = Path.Combine(Application.StartupPath, "..", "..", "..", relativePath);

                    if (!File.Exists(filePath))
                    {
                        // Try current directory
                        string currentDir = Directory.GetCurrentDirectory();
                        filePath = Path.Combine(currentDir, relativePath);

                        if (!File.Exists(filePath))
                        {
                            // Try project root (most common in debug)
                            string projectRoot = Path.GetFullPath(Path.Combine(Application.StartupPath, "..", ".."));
                            filePath = Path.Combine(projectRoot, relativePath);

                            if (!File.Exists(filePath))
                            {
                                MessageBox.Show(
                                    $"Could not find help file: {relativePath}\n\n" +
                                    $"Searched in:\n" +
                                    $"  • {Path.Combine(Application.StartupPath, relativePath)}\n" +
                                    $"  • {Path.Combine(currentDir, relativePath)}\n" +
                                    $"  • {Path.Combine(projectRoot, relativePath)}\n\n" +
                                    "Help content for this section will not be available.",
                                    "Help File Not Found",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                                return; // Skip if file doesn't exist
                            }
                        }
                    }
                }
            }

            try
            {
                string content = File.ReadAllText(filePath);
                ParseMarkdownContent(content, sourcePrefix);

                // Debug: Show successful load
                System.Diagnostics.Debug.WriteLine($"✓ Loaded {sourcePrefix} from: {filePath}");
            }
            catch (Exception ex)
            {
                // Show error to user for critical help files
                MessageBox.Show(
                    $"Error loading help file: {relativePath}\n\n" +
                    $"Error: {ex.Message}\n\n" +
                    $"Path: {filePath}",
                    "Help Loading Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                System.Diagnostics.Debug.WriteLine($"✗ Error loading {relativePath}: {ex.Message}");
            }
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
                        string cleanContent = CleanMarkdownContent(currentSection.ToString());
                        if (!string.IsNullOrWhiteSpace(cleanContent))
                        {
                            helpTopics[currentTopic] = cleanContent;
                        }
                    }

                    // Start new topic
                    string headerText = line.TrimStart('#').Trim();
                    if (!string.IsNullOrWhiteSpace(headerText))
                    {
                        currentTopic = $"{sourcePrefix}: {headerText}";
                        currentSection.Clear();
                        currentSection.AppendLine($"=== {headerText} ===");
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
                string cleanContent = CleanMarkdownContent(currentSection.ToString());
                if (!string.IsNullOrWhiteSpace(cleanContent))
                {
                    helpTopics[currentTopic] = cleanContent;
                }
            }
        }

        /// <summary>
        /// Cleans markdown syntax for plain text display
        /// </summary>
        private string CleanMarkdownContent(string markdown)
        {
            if (string.IsNullOrWhiteSpace(markdown))
                return string.Empty;

            StringBuilder cleaned = new StringBuilder();
            string[] lines = markdown.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);
            bool inCodeBlock = false;

            foreach (string line in lines)
            {
                string processedLine = line;

                // Handle code blocks
                if (line.TrimStart().StartsWith("```"))
                {
                    inCodeBlock = !inCodeBlock;
                    continue; // Skip the ``` markers
                }

                if (inCodeBlock)
                {
                    // Keep code block content as-is with indentation
                    cleaned.AppendLine("    " + processedLine);
                    continue;
                }

                // Remove markdown bold/italic syntax
                processedLine = processedLine.Replace("**", "").Replace("__", "");
                processedLine = processedLine.Replace("*", "").Replace("_", "");

                // Remove markdown links [text](url) -> text
                while (processedLine.Contains("[") && processedLine.Contains("]("))
                {
                    int start = processedLine.IndexOf('[');
                    int middle = processedLine.IndexOf("](", start);
                    int end = processedLine.IndexOf(')', middle);

                    if (start >= 0 && middle > start && end > middle)
                    {
                        string linkText = processedLine.Substring(start + 1, middle - start - 1);
                        processedLine = processedLine.Substring(0, start) + linkText + processedLine.Substring(end + 1);
                    }
                    else
                    {
                        break;
                    }
                }

                // Remove remaining markdown headers
                if (processedLine.TrimStart().StartsWith("#"))
                {
                    processedLine = processedLine.TrimStart('#').Trim();
                    if (!string.IsNullOrWhiteSpace(processedLine))
                    {
                        cleaned.AppendLine();
                        cleaned.AppendLine(processedLine.ToUpper());
                        cleaned.AppendLine(new string('-', Math.Min(processedLine.Length, 50)));
                        continue;
                    }
                }

                // Clean list markers
                if (processedLine.TrimStart().StartsWith("- "))
                {
                    processedLine = "  • " + processedLine.TrimStart().Substring(2);
                }
                else if (processedLine.TrimStart().StartsWith("* "))
                {
                    processedLine = "  • " + processedLine.TrimStart().Substring(2);
                }

                cleaned.AppendLine(processedLine);
            }

            return cleaned.ToString();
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
                txtHelpContent.Text = "Help documentation files could not be loaded.\n\n" +
                    "Please ensure the following files exist:\n" +
                    "  • USER_GUIDE.md\n" +
                    "  • Help_Source\\FORMULA_REFERENCE.md\n" +
                    "  • KNOWLEDGE_BASE_MANUAL.md\n\n" +
                    $"Application startup path: {Application.StartupPath}\n" +
                    $"Current directory: {Directory.GetCurrentDirectory()}";
                return;
            }

            // Add a welcome/overview item
            cboTopics.Items.Add("=== WELCOME: Help System Overview ===");
            helpTopics["=== WELCOME: Help System Overview ==="] = 
                "ROCK/ORE PROPERTIES ANALYZER - HELP SYSTEM\n" +
                "==========================================\n\n" +
                "Welcome to the built-in help system!\n\n" +
                "HOW TO USE THIS HELP:\n" +
                "  • Select a topic from the dropdown above\n" +
                "  • Topics are organized alphabetically by category\n" +
                "  • Use the scroll bar to read long topics\n\n" +
                "HELP CATEGORIES:\n" +
                "  • User Guide: General application usage and workflows\n" +
                "  • Formula Reference: Calculation formulas and equations\n" +
                "  • Knowledge Base: Technical reference and detailed documentation\n\n" +
                "QUICK START:\n" +
                "  1. Enter rock/ore name and properties\n" +
                "  2. Use AI buttons for automatic recommendations\n" +
                "  3. Click Calculate to run analysis\n" +
                "  4. Save records to database\n" +
                "  5. Export results to Excel\n\n" +
                "For detailed instructions, select a topic above.";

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
                txtHelpContent.Text = helpTopics[selectedTopic];
                txtHelpContent.SelectionStart = 0;
                txtHelpContent.SelectionLength = 0;
                txtHelpContent.ScrollToCaret();
            }
            else
            {
                txtHelpContent.Text = "Topic content not available.";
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
                txtHelpContent.Text = $"No topics matching '{searchTerm}' were found.\n\n" +
                    "Try different search terms or clear the search to see all topics.";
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
