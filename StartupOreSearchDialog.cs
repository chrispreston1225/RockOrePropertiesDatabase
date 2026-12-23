using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RockOrePropertiesDatabase
{
    internal sealed partial class StartupOreSearchDialog : Form
    {
        private readonly CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
        private bool searchStarted;

        public StartupOreSearchDialog()
        {
            InitializeComponent();
            ButtonSelectionHighlighter.Apply(this);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            if (searchStarted)
                return;

            UpdateUi("Querying AI - ore types and properties...", 0);
            searchStarted = true;
            _ = RunSearchAsync();
        }

        private async Task RunSearchAsync()
        {
            List<RockPropertyData> mergedRockProperties = new List<RockPropertyData>();

            try
            {
                UpdateUi("Querying AI - ore types and properties 1/2: LOCAL CATALOG...", 15);
                RockPropertiesDatabase localDatabase = new RockPropertiesDatabase();
                mergedRockProperties.AddRange(localDatabase.RockProperties.Select(StartupOreSearchCache.CloneRockProperty));

                cancellationTokenSource.Token.ThrowIfCancellationRequested();

                string apiKey = LocalSecretStore.TryGetOpenAiKey();
                if (string.IsNullOrWhiteSpace(apiKey))
                {
                    UpdateUi("OpenAI key not found. Loading local ore types and properties...", 100);
                    await Task.Delay(250).ConfigureAwait(true);
                    StartupOreSearchCache.SetPrefetchedRockProperties(mergedRockProperties);
                    CloseDialog(DialogResult.OK);
                    return;
                }

                UpdateUi("Querying AI - ore types and properties 2/2: COMPLETE CATALOG...", 45);
                var service = new OpenAIRockService(apiKey);
                List<RockPropertyData> aiCatalog = await service
                    .GetRockAndOreCatalogAsync(cancellationTokenSource.Token)
                    .ConfigureAwait(true);

                cancellationTokenSource.Token.ThrowIfCancellationRequested();

                var existingNames = BuildExistingRockNameSet(mergedRockProperties);
                List<RockPropertyData> newOreMineralTypes = BuildNewOreMineralTypes(aiCatalog, existingNames);

                if (newOreMineralTypes.Count == 0)
                {
                    MessageBox.Show(
                        this,
                        "No new ore or mineral types were found.",
                        "AI - Ore Types and Properties Search",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    bool saveNewTypes = ShowSaveNewOreMineralTypesDialog(newOreMineralTypes);
                    if (saveNewTypes)
                    {
                        mergedRockProperties.AddRange(newOreMineralTypes.Select(StartupOreSearchCache.CloneRockProperty));
                        SaveNewTypesToLocalDatabase(newOreMineralTypes);
                    }
                }

                UpdateUi("Query complete. Loading main form...", 100);
                await Task.Delay(200).ConfigureAwait(true);

                StartupOreSearchCache.SetPrefetchedRockProperties(mergedRockProperties);
                CloseDialog(DialogResult.OK);
            }
            catch (OperationCanceledException)
            {
                StartupOreSearchCache.SetPrefetchedRockProperties(mergedRockProperties);
                CloseDialog(DialogResult.Cancel);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"=== Startup ore search failed: {ex.Message} ===");
                StartupOreSearchCache.SetPrefetchedRockProperties(mergedRockProperties);
                UpdateUi("AI search unavailable. Loading local ore types and properties...", 100);
                await Task.Delay(200).ConfigureAwait(true);
                CloseDialog(DialogResult.OK);
            }
        }

        private void UpdateUi(string status, int progress)
        {
            if (IsDisposed)
                return;

            lblStatus.Text = status;
            progressBar.Value = Math.Max(progressBar.Minimum, Math.Min(progressBar.Maximum, progress));
            lblStatus.Refresh();
            progressBar.Refresh();
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            btnCancel.Enabled = false;
            cancellationTokenSource.Cancel();
        }

        private bool ShowSaveNewOreMineralTypesDialog(IReadOnlyCollection<RockPropertyData> newTypes)
        {
            using (var dialog = new Form
            {
                Text = "Save New Ore/Mineral Types",
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MinimizeBox = false,
                MaximizeBox = false,
                ShowInTaskbar = false,
                Font = new Font("Tahoma", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0),
                ClientSize = new Size(560, 320)
            })
            {
                var lblTitle = new Label
                {
                    AutoSize = true,
                    Font = new Font("Tahoma", 9F, FontStyle.Bold, GraphicsUnit.Point, 0),
                    Location = new Point(14, 14),
                    Text = "New ore/mineral types were found from AI search:"
                };

                var grid = new DataGridView
                {
                    Location = new Point(16, 40),
                    Size = new Size(528, 210),
                    ReadOnly = true,
                    AllowUserToAddRows = false,
                    AllowUserToDeleteRows = false,
                    AllowUserToResizeRows = false,
                    RowHeadersVisible = false,
                    MultiSelect = false,
                    SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                    BackgroundColor = Color.White,
                    BorderStyle = BorderStyle.None,
                    CellBorderStyle = DataGridViewCellBorderStyle.None,
                    EnableHeadersVisualStyles = false
                };

                grid.Columns.Add("RockName", "Ore/Mineral Type");
                grid.Columns.Add("RelativeStrength", "Relative Strength");
                grid.Columns[0].FillWeight = 72;
                grid.Columns[1].FillWeight = 28;
                grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = new Font("Tahoma", 8.25F, FontStyle.Bold),
                    ForeColor = Color.Black,
                    BackColor = Color.Gainsboro,
                    Alignment = DataGridViewContentAlignment.MiddleLeft,
                    WrapMode = DataGridViewTriState.False
                };
                grid.DefaultCellStyle.SelectionBackColor = Color.White;
                grid.DefaultCellStyle.SelectionForeColor = Color.Black;
                grid.DefaultCellStyle.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
                grid.CellPainting += DrawDottedGridCell;

                foreach (RockPropertyData rock in newTypes)
                {
                    int row = grid.Rows.Add(
                        (rock.RockName ?? string.Empty).Trim().ToUpperInvariant(),
                        NormalizeRelativeStrength(rock.Category));
                    grid.Rows[row].Height = 22;
                }

                grid.ClearSelection();

                var lblPrompt = new Label
                {
                    AutoSize = true,
                    Location = new Point(16, 260),
                    Font = new Font("Tahoma", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0),
                    Text = "Save these new ore/mineral types to the rock properties database?"
                };

                var btnYes = new Button
                {
                    Text = "Yes",
                    DialogResult = DialogResult.Yes,
                    Location = new Point(376, 288),
                    Size = new Size(80, 24)
                };

                var btnNo = new Button
                {
                    Text = "No",
                    DialogResult = DialogResult.No,
                    Location = new Point(464, 288),
                    Size = new Size(80, 24)
                };

                dialog.Controls.Add(lblTitle);
                dialog.Controls.Add(grid);
                dialog.Controls.Add(lblPrompt);
                dialog.Controls.Add(btnYes);
                dialog.Controls.Add(btnNo);
                dialog.AcceptButton = btnYes;
                dialog.CancelButton = btnNo;

                DialogResult result = dialog.ShowDialog(this);
                return result == DialogResult.Yes;
            }
        }

        private static void DrawDottedGridCell(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < -1 || e.ColumnIndex < -1)
                return;

            e.Paint(e.CellBounds, e.PaintParts & ~DataGridViewPaintParts.Border);

            using (var gridPen = new Pen(Color.LightGray) { DashStyle = DashStyle.Dot })
            {
                int right = e.CellBounds.Right - 1;
                int bottom = e.CellBounds.Bottom - 1;

                if (e.ColumnIndex == 0)
                    e.Graphics.DrawLine(gridPen, e.CellBounds.Left, e.CellBounds.Top, e.CellBounds.Left, bottom);
                if (e.RowIndex == -1)
                    e.Graphics.DrawLine(gridPen, e.CellBounds.Left, e.CellBounds.Top, right, e.CellBounds.Top);

                e.Graphics.DrawLine(gridPen, right, e.CellBounds.Top, right, bottom);
                e.Graphics.DrawLine(gridPen, e.CellBounds.Left, bottom, right, bottom);
            }

            e.Handled = true;
        }

        private static string NormalizeRelativeStrength(string value)
        {
            string normalized = (value ?? string.Empty).Trim().ToUpperInvariant();
            return normalized switch
            {
                "HARD" => "HARD",
                "MEDIUM" => "MEDIUM",
                "SOFT" => "SOFT",
                _ => "MEDIUM"
            };
        }

        private static HashSet<string> BuildExistingRockNameSet(IEnumerable<RockPropertyData> mergedRockProperties)
        {
            var existingNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (RockPropertyData rock in mergedRockProperties ?? Enumerable.Empty<RockPropertyData>())
            {
                if (!string.IsNullOrWhiteSpace(rock?.RockName))
                    existingNames.Add(rock.RockName.Trim());
            }

            try
            {
                var dbHelper = new DatabaseHelper();
                foreach (RockData record in dbHelper.GetAllRockData())
                {
                    if (!string.IsNullOrWhiteSpace(record?.RockName))
                        existingNames.Add(record.RockName.Trim());
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"=== Startup saved-rock lookup failed: {ex.Message} ===");
            }

            return existingNames;
        }

        private static List<RockPropertyData> BuildNewOreMineralTypes(IEnumerable<RockPropertyData> aiCatalog, HashSet<string> existingNames)
        {
            var newTypes = new List<RockPropertyData>();
            var baselineExistingNames = new HashSet<string>(existingNames, StringComparer.OrdinalIgnoreCase);

            var sourceItems = (aiCatalog ?? Enumerable.Empty<RockPropertyData>())
                .Where(rock => rock != null && !string.IsNullOrWhiteSpace(rock.RockName))
                .OrderBy(rock => rock.RockName.Trim(), StringComparer.OrdinalIgnoreCase)
                .ToList();

            foreach (RockPropertyData source in sourceItems)
            {
                string baseName = source.RockName.Trim().ToUpperInvariant();
                if (baselineExistingNames.Contains(baseName))
                    continue;

                string uniqueName = baseName;
                int duplicateCounter = 1;
                while (existingNames.Contains(uniqueName))
                {
                    duplicateCounter++;
                    uniqueName = $"{baseName} {duplicateCounter}";
                }

                RockPropertyData clone = StartupOreSearchCache.CloneRockProperty(source) ?? new RockPropertyData();
                clone.RockName = uniqueName;
                clone.Category = NormalizeRelativeStrength(clone.Category);
                if (string.IsNullOrWhiteSpace(clone.RockType))
                    clone.RockType = "ORE";

                newTypes.Add(clone);
                existingNames.Add(uniqueName);
            }

            return newTypes;
        }

        private static void SaveNewTypesToLocalDatabase(IEnumerable<RockPropertyData> newTypes)
        {
            var dbHelper = new DatabaseHelper();
            HashSet<string> existingSavedNames = dbHelper.GetAllRockData()
                .Where(record => !string.IsNullOrWhiteSpace(record?.RockName))
                .Select(record => record.RockName.Trim())
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            foreach (RockPropertyData rock in newTypes ?? Enumerable.Empty<RockPropertyData>())
            {
                if (string.IsNullOrWhiteSpace(rock?.RockName))
                    continue;

                string name = rock.RockName.Trim();
                if (existingSavedNames.Contains(name))
                    continue;

                DateTime now = DateTime.Now;
                var record = new RockData
                {
                    RockName = name,
                    Alias = rock.Alias,
                    RockType = string.IsNullOrWhiteSpace(rock.RockType) ? "ORE" : rock.RockType,
                    RelativeStrength = NormalizeRelativeStrength(rock.Category),
                    InfoSource = "AI STARTUP SEARCH",
                    DateCreated = now,
                    DateModified = now
                };

                dbHelper.AddRockData(record);
                existingSavedNames.Add(name);
            }
        }

        private void CloseDialog(DialogResult result)
        {
            if (IsDisposed)
                return;

            DialogResult = result;
            Close();
        }
    }
}
