using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace RockOrePropertiesDatabase
{
    public partial class FormCalculatedParameters : Form
    {
        private readonly BindingList<ResultRow> resultRows;

        public FormCalculatedParameters(IEnumerable<ResultRow> rows, string infoSource = null)
        {
            InitializeComponent();

            txtInfoSource.Text = string.IsNullOrWhiteSpace(infoSource)
                ? string.Empty
                : infoSource.ToUpperInvariant();

            resultRows = new BindingList<ResultRow>();
            if (rows != null)
            {
                foreach (ResultRow row in rows)
                    resultRows.Add(row);
            }

            InitializeGrid();
        }

        private void InitializeGrid()
        {
            gridCalculatedParameters.AutoGenerateColumns = false;
            gridCalculatedParameters.AllowUserToAddRows = false;
            gridCalculatedParameters.AllowUserToDeleteRows = false;
            gridCalculatedParameters.ReadOnly = true;
            gridCalculatedParameters.RowHeadersVisible = false;
            gridCalculatedParameters.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridCalculatedParameters.ColumnHeadersVisible = true;
            gridCalculatedParameters.MultiSelect = false;
            gridCalculatedParameters.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridCalculatedParameters.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            gridCalculatedParameters.BackgroundColor = Color.White;
            gridCalculatedParameters.GridColor = Color.Gainsboro;
            gridCalculatedParameters.EnableHeadersVisualStyles = false;
            gridCalculatedParameters.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            gridCalculatedParameters.ColumnHeadersDefaultCellStyle.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);
            gridCalculatedParameters.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            gridCalculatedParameters.DataSource = resultRows;

            SetColumnFillWeight("Parameters", 180);
            SetColumnFillWeight("Values", 90);
            SetColumnFillWeight("Units", 60);

            gridCalculatedParameters.DefaultCellStyle.Font = new Font("Tahoma", 8.25F, FontStyle.Regular);
            gridCalculatedParameters.DefaultCellStyle.ForeColor = Color.Black;
            gridCalculatedParameters.CellFormatting += GridCalculatedParameters_CellFormatting;
        }

        private void SetColumnFillWeight(string dataPropertyName, float fillWeight)
        {
            foreach (DataGridViewColumn column in gridCalculatedParameters.Columns)
            {
                if (column.DataPropertyName == dataPropertyName)
                {
                    column.FillWeight = fillWeight;
                    column.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                    return;
                }
            }
        }

        private void GridCalculatedParameters_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= resultRows.Count)
                return;

            e.CellStyle.ForeColor = Color.Black;
            ResultRow row = resultRows[e.RowIndex];
            if (row == null)
                return;

            FontStyle fontStyle = e.ColumnIndex == 0 && row.IsBold
                ? FontStyle.Bold
                : FontStyle.Regular;

            e.CellStyle.Font = new Font("Tahoma", 8.25F, fontStyle);
            e.CellStyle.ForeColor = Color.Black;
        }

        private void txtInfoSource_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            string url = txtInfoSource.Text?.Trim();
            if (!Uri.TryCreate(url, UriKind.Absolute, out Uri uri) ||
                (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
                return;

            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(uri.AbsoluteUri)
            {
                UseShellExecute = true
            });
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
