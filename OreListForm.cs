using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace RockOrePropertiesDatabase
{
    public class OreListForm : Form
    {
        public OreListForm(IEnumerable<RockPropertyData> rockProperties)
        {
            Text = "Rock and Ore Properties Database - Ore List";
            ClientSize = new Size(720, 520);
            MinimumSize = new Size(720, 520);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.Sizable;

            var titleLabel = new Label
            {
                Text = "Rock and Ore Types",
                Location = new Point(18, 12),
                Size = new Size(684, 24),
                Font = new Font("Tahoma", 10F, FontStyle.Bold),
                ForeColor = Color.Black
            };

            var oreGrid = new DataGridView
            {
                Location = new Point(18, 46),
                Size = new Size(684, 412),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = true,
                RowHeadersVisible = false,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.None,
                EnableHeadersVisualStyles = false,
                DefaultCellStyle =
                {
                    Font = new Font("Tahoma", 8.25F, FontStyle.Regular),
                    ForeColor = Color.Black,
                    BackColor = Color.White,
                    SelectionBackColor = Color.White,
                    SelectionForeColor = Color.Black,
                    WrapMode = DataGridViewTriState.True
                }
            };

            oreGrid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                Font = new Font("Tahoma", 8.25F, FontStyle.Bold),
                ForeColor = Color.Black,
                BackColor = Color.Gainsboro,
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                WrapMode = DataGridViewTriState.True
            };

            oreGrid.Columns.Add("OreName", "Ore / Rock Name");
            oreGrid.Columns.Add("Alias", "Alias");
            oreGrid.Columns.Add("RockType", "Rock / Ore Type");
            oreGrid.Columns.Add("Category", "Relative Strength");
            oreGrid.Columns[0].FillWeight = 30;
            oreGrid.Columns[1].FillWeight = 25;
            oreGrid.Columns[2].FillWeight = 25;
            oreGrid.Columns[3].FillWeight = 20;
            oreGrid.CellPainting += DrawDottedGridCell;

            foreach (RockPropertyData record in (rockProperties ?? Enumerable.Empty<RockPropertyData>())
                .Where(record => record != null && !string.IsNullOrWhiteSpace(record.RockName))
                .GroupBy(record => record.RockName.Trim(), StringComparer.OrdinalIgnoreCase)
                .Select(group => group.First())
                .OrderBy(record => record.RockName, StringComparer.OrdinalIgnoreCase))
            {
                int rowIndex = oreGrid.Rows.Add(
                    record.RockName,
                    record.Alias ?? string.Empty,
                    record.RockType ?? string.Empty,
                    record.Category ?? string.Empty);

                oreGrid.Rows[rowIndex].Height = 30;
                oreGrid.Rows[rowIndex].Cells[0].Style.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);
            }

            oreGrid.ClearSelection();

            var closeButton = new Button
            {
                Text = "Close",
                Location = new Point(612, 468),
                Size = new Size(90, 25),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
                DialogResult = DialogResult.OK
            };

            AcceptButton = closeButton;
            CancelButton = closeButton;

            Controls.Add(titleLabel);
            Controls.Add(oreGrid);
            Controls.Add(closeButton);
            ButtonSelectionHighlighter.Apply(this);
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
                e.Graphics.DrawLine(gridPen, right, e.CellBounds.Top, right, e.CellBounds.Bottom);
                e.Graphics.DrawLine(gridPen, e.CellBounds.Left, bottom, e.CellBounds.Right, bottom);
            }

            e.Handled = true;
        }
    }
}
