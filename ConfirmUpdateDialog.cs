using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace RockOrePropertiesDatabase
{
    internal sealed class ConfirmUpdateDialog : Form
    {
        public ConfirmUpdateDialog(IReadOnlyCollection<string> changedFields, bool saveAsNewRecord, int recordId, string rockName)
        {
            Text = saveAsNewRecord ? "Confirm Save As New Record" : "Confirm Update";
            Icon = SystemIcons.Question;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(620, 410);

            var questionIcon = new PictureBox
            {
                Image = SystemIcons.Question.ToBitmap(),
                SizeMode = PictureBoxSizeMode.StretchImage,
                Location = new Point(18, 10),
                Size = new Size(24, 24)
            };

            var titleLabel = new Label
            {
                Text = saveAsNewRecord
                    ? "Save As New Record"
                    : "Update the current database record?",
                Location = new Point(50, 12),
                Size = new Size(552, 24),
                Font = new Font("Tahoma", 9F, FontStyle.Bold),
                ForeColor = Color.Black
            };

            var recordLabel = new Label
            {
                Text = saveAsNewRecord
                    ? $"Rock/Ore: {rockName ?? string.Empty}"
                    : $"Record ID: {recordId}    Rock/Ore: {rockName ?? string.Empty}",
                Location = new Point(18, 42),
                Size = new Size(584, 20),
                Font = new Font("Tahoma", 8.25F, FontStyle.Regular),
                ForeColor = Color.Black
            };

            var changeGrid = new DataGridView
            {
                Location = new Point(18, 68),
                Size = new Size(584, 274),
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

            changeGrid.Columns.Add("Parameter", "Field");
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
            changeGrid.DefaultCellStyle.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
            changeGrid.CellPainting += DrawDottedGridCell;

            foreach (string detail in changedFields)
            {
                ParseChangedDetail(detail, out string parameter, out string oldValue, out string newValue);
                int rowIndex = changeGrid.Rows.Add(parameter, oldValue, newValue);
                bool isChanged = !string.Equals(oldValue, newValue, StringComparison.OrdinalIgnoreCase);

                changeGrid.Rows[rowIndex].Height = 22;
                changeGrid.Rows[rowIndex].DefaultCellStyle.Font = new Font(
                    "Tahoma",
                    8.25F,
                    isChanged ? FontStyle.Bold : FontStyle.Regular);
                changeGrid.Rows[rowIndex].Cells[1].Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
                changeGrid.Rows[rowIndex].Cells[2].Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
            }

            changeGrid.ClearSelection();

            var questionLabel = new Label
            {
                Text = saveAsNewRecord
                    ? "Do you want to save these changes to a new record?"
                    : "Do you want to save these changes to the database?",
                Location = new Point(18, 352),
                Size = new Size(584, 18),
                Font = new Font("Tahoma", 8.25F, FontStyle.Bold)
            };

            var yesButton = CreateDialogButton("Yes", 450, 376, DialogResult.Yes);
            var noButton = CreateDialogButton("No", 536, 376, DialogResult.No);

            Controls.Add(questionIcon);
            Controls.Add(titleLabel);
            Controls.Add(recordLabel);
            Controls.Add(changeGrid);
            Controls.Add(questionLabel);
            Controls.Add(yesButton);
            Controls.Add(noButton);

            AcceptButton = yesButton;
            CancelButton = noButton;
            ButtonSelectionHighlighter.Apply(this);
        }

        private static Button CreateDialogButton(string text, int left, int top, DialogResult result)
        {
            return new Button
            {
                Text = text,
                Location = new Point(left, top),
                Size = new Size(66, 24),
                DialogResult = result,
                FlatStyle = FlatStyle.Standard
            };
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
                }
            }
        }
    }
}
