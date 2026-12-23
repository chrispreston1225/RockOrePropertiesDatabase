using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace RockOrePropertiesDatabase
{
    internal sealed class UnsavedChangesDialog : Form
    {
        private readonly DataGridView changeGrid;

        public UnsavedChangesDialog(IReadOnlyCollection<string> changedFields)
        {
            Text = "Unsaved Changes";
            Icon = SystemIcons.Information;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(560, 330);

            var infoIcon = new PictureBox
            {
                Image = SystemIcons.Information.ToBitmap(),
                SizeMode = PictureBoxSizeMode.StretchImage,
                Location = new Point(18, 10),
                Size = new Size(24, 24)
            };

            var warningLabel = new Label
            {
                Text = "You have unsaved changes.",
                Location = new Point(50, 12),
                Size = new Size(468, 24),
                Font = new Font("Tahoma", 9F, FontStyle.Bold),
                ForeColor = Color.Black
            };

            changeGrid = new DataGridView
            {
                Location = new Point(18, 44),
                Size = new Size(524, 222),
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
                CellBorderStyle = DataGridViewCellBorderStyle.None
            };

            changeGrid.Columns.Add("Parameter", "Parameter");
            changeGrid.Columns.Add("OldValue", "Old Value");
            changeGrid.Columns.Add("NewValue", "New Value");
            changeGrid.Columns[0].FillWeight = 42;
            changeGrid.Columns[1].FillWeight = 29;
            changeGrid.Columns[2].FillWeight = 29;
            changeGrid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                Font = new Font("Tahoma", 8.25F, FontStyle.Bold),
                ForeColor = Color.Black,
                BackColor = Color.Gainsboro,
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                WrapMode = DataGridViewTriState.False
            };
            changeGrid.DefaultCellStyle.SelectionBackColor = Color.White;
            changeGrid.DefaultCellStyle.SelectionForeColor = Color.Black;
            changeGrid.EnableHeadersVisualStyles = false;
            changeGrid.CellPainting += DrawDottedGridCell;
            changeGrid.ClearSelection();

            foreach (string detail in changedFields)
            {
                ParseChangedDetail(detail, out string parameter, out string oldValue, out string newValue);
                int rowIndex = changeGrid.Rows.Add(parameter, oldValue, newValue);
                bool isChanged = !string.Equals(oldValue, newValue, StringComparison.OrdinalIgnoreCase);

                changeGrid.Rows[rowIndex].DefaultCellStyle.Font = new Font(
                    "Tahoma",
                    8.25F,
                    isChanged ? FontStyle.Bold : FontStyle.Regular);
                changeGrid.Rows[rowIndex].Height = 22;
            }

            var questionLabel = new Label
            {
                Text = "Would you like to save to the database before closing?",
                Location = new Point(18, 278),
                Size = new Size(524, 18),
                Font = new Font("Tahoma", 8.25F, FontStyle.Bold)
            };

            var yesButton = CreateDialogButton("Yes", 298, DialogResult.Yes);
            var noButton = CreateDialogButton("No", 378, DialogResult.No);
            var cancelButton = CreateDialogButton("Cancel", 458, DialogResult.Cancel);

            Controls.Add(infoIcon);
            Controls.Add(warningLabel);
            Controls.Add(changeGrid);
            Controls.Add(questionLabel);
            Controls.Add(yesButton);
            Controls.Add(noButton);
            Controls.Add(cancelButton);

            AcceptButton = yesButton;
            CancelButton = cancelButton;
            ButtonSelectionHighlighter.Apply(this);
        }

        private Button CreateDialogButton(string text, int left, DialogResult result)
        {
            var button = new Button
            {
                Text = text,
                Location = new Point(left, 296),
                Size = new Size(66, 24),
                DialogResult = result,
                FlatStyle = FlatStyle.Standard
            };
            return button;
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

        private static void ParseChangedDetail(string detail, out string parameter, out string oldValue, out string newValue)
        {
            parameter = detail;
            oldValue = "";
            newValue = "";

            if (string.IsNullOrWhiteSpace(detail))
                return;

            int colonIndex = detail.IndexOf(':');
            if (colonIndex > 0)
            {
                parameter = detail.Substring(0, colonIndex).Trim();
                string values = detail.Substring(colonIndex + 1).Trim();
                int arrowIndex = values.IndexOf("->", StringComparison.Ordinal);
                if (arrowIndex >= 0)
                {
                    oldValue = values.Substring(0, arrowIndex).Trim().Trim('\'', '"');
                    newValue = values.Substring(arrowIndex + 2).Trim().Trim('\'', '"');
                    return;
                }
            }
        }
    }
}
