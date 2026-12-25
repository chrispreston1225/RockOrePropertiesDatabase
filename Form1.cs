using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Runtime.InteropServices;
using System.Reflection;
using DevExpress.UITemplates.Collection.Utilities;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace RockOrePropertiesDatabase
{
    public partial class Form1 : DevExpress.XtraEditors.XtraForm
    {
        private DatabaseHelper dbHelper;
        private RockData currentRecord;
        private RockData baselineRecord;
        private bool isUpdatingComboBox = false;
        private bool isUpdatingDensity = false;
        private bool isLoadingRecord = false;
        private bool isNewRecordEntryMode = false;
        private bool unsavedChangesDirty = false;
        private bool rockInfoValidationInProgress = false;
        private bool localStrengthRecalculationInProgress = false;
        private bool boreholeRadiusWarningActive = false;
        private bool? pendingEnergyDissipationChoice;
        private BindingList<ResultRow> resultsData;
        private RockPropertiesDatabase rockPropsDb;
        private readonly Dictionary<Control, Color> originalTextEntryBackColors = new Dictionary<Control, Color>();
        private string[] aiExplosiveTradeNames = Array.Empty<string>();

        private string previousYoungsModulus = string.Empty;
        private string previousPoissonsRatio = string.Empty;
        private string previousDensity = string.Empty;
        private string previousPWaveVelocity = string.Empty;
        private string previousSWaveVelocity = string.Empty;
        private string previousVelocityDensity = string.Empty;
        private string previousDiameter = string.Empty;
        private string previousBlastholeDepth = string.Empty;
        private string previousColumnLength = string.Empty;
        private string previousSetDistance = string.Empty;

        private const double DefaultDistanceMeters = 1.0;
        private const double MinValidKIntercept = 100d;
        private const double MaxValidKIntercept = 1000d;
        private const double MinValidMSlope = 1.0d;
        private const double MaxValidMSlope = 2.5d;

        // Cached fonts to avoid creating new font objects on every cell formatting
        private Font normalFont;
        private Font boldFont9;
        private Font boldFont10;
        private CalculationDetailsForm calculationDetailsForm;
        private bool isUpdatingKInterceptRangeSelection;
        private readonly List<KInterceptRangeOption> kInterceptRangeOptions = new List<KInterceptRangeOption>();

        public string SelectedRockOrOreName => txtRockName?.Text?.Trim() ?? string.Empty;
        public string SelectedRmrText => txtRMR?.Text?.Trim() ?? string.Empty;
        public string SelectedRqdText => txtRQD?.Text?.Trim() ?? string.Empty;
        public string SelectedJrcText => txtJRC?.Text?.Trim() ?? string.Empty;
        public string SelectedFractureIndexText => txtFractureIndex?.Text?.Trim() ?? string.Empty;

        public Form1()
        {
            InitializeComponent();
            ButtonSelectionHighlighter.Apply(this);
            CacheTextEntryBackColors(this);

            // Initialize cached fonts BEFORE InitializeGridView
            normalFont = new Font("Tahoma", 8.25F, FontStyle.Bold);
            boldFont9 = new Font("Tahoma", 8.25F, FontStyle.Bold);
            boldFont10 = new Font("Tahoma", 8.25F, FontStyle.Bold);

            InitializeResultsData();
            InitializeRegionCountryControls();
            dbHelper = new DatabaseHelper();
            NormalizeSavedRockNames();
            RemoveDeprecatedExplosiveRecords();
            RemoveDuplicateOreTypeRecords();
            EnsureCalculationDetailsFormInitialized();
            rockPropsDb = new RockPropertiesDatabase();
            StartupOreSearchCache.MergeInto(rockPropsDb);
            PopulateRockNameComboBox();
            LoadSavedRecords();
            _ = PopulateExplosiveNameComboBoxFromOpenAiAsync();

            // Set initial enabled state for record action buttons (no record loaded yet).
            UpdateRecordActionButtons();

            // Wire up FormClosing event
            this.FormClosing += Form1_FormClosing;

            // Wire up rock name field event
            this.txtRockName.EditValueChanged += TxtRockName_EditValueChanged;
            this.txtRockName.CustomDisplayText += TxtRockName_CustomDisplayText;

            // When New is selected, allow the saved-record name to be typed and propagate it.
            this.cboSavedRecords.EditValueChanged += CboSavedRecords_EditValueChanged;

            // When a rock/ore type is selected from the combobox, complete its properties
            // from the local database or OpenAI.
            this.txtRockName.Properties.SelectedIndexChanged += txtRockName_SelectedValueChanged;

            // When an explosive tradename is selected or typed, complete explosive properties.
            this.txtExplosiveName.Properties.SelectedIndexChanged -= txtExplosiveName_SelectedValueChanged;
            this.txtExplosiveName.Properties.SelectedIndexChanged += txtExplosiveName_SelectedValueChanged;

            UpdateExplosiveSelectionCheckbox();

            // Recalculate total explosive mass from geometry and density inputs.
            this.txtDiameter.EditValueChanged += txtDiameter_TextChanged;
            this.txtBlastholeDepth.EditValueChanged += txtBlastholeDepth_TextChanged;
            this.txtLength.EditValueChanged += txtLength_TextChanged;
            this.txtTotalMass.EditValueChanged += txtTotalMass_TextChanged;
            this.txtPredictedPPV.EditValueChanged += txtPredictedPPV_TextChanged;

            SetSavedRecordsEntryMode(isNewRecordMode: false);
            ApplyTwoDecimalFormattingToTextEdits(this);
            WireNewEntryChangeIndicators(this);

            txtYoungsModulus.Leave -= ValidateYoungsModulusRangeOnLeave;
            txtYoungsModulus.Leave += ValidateYoungsModulusRangeOnLeave;
            txtPoissonsRatio.Leave -= ValidatePoissonsRatioRangeOnLeave;
            txtPoissonsRatio.Leave += ValidatePoissonsRatioRangeOnLeave;
            txtDensity.Leave -= ValidateDensityRangeOnLeave;
            txtDensity.Leave += ValidateDensityRangeOnLeave;

            txtYoungsModulus.Enter -= CaptureYoungsModulusPreviousValue;
            txtYoungsModulus.Enter += CaptureYoungsModulusPreviousValue;
            txtPoissonsRatio.Enter -= CapturePoissonsRatioPreviousValue;
            txtPoissonsRatio.Enter += CapturePoissonsRatioPreviousValue;
            txtDensity.Enter -= CaptureDensityPreviousValue;
            txtDensity.Enter += CaptureDensityPreviousValue;

            txtPWaveVelocity.Leave -= ValidatePWaveVelocityRangeOnLeave;
            txtPWaveVelocity.Leave += ValidatePWaveVelocityRangeOnLeave;
            txtSWaveVelocity.Leave -= ValidateSWaveVelocityRangeOnLeave;
            txtSWaveVelocity.Leave += ValidateSWaveVelocityRangeOnLeave;
            txtVelocityDensity.Leave -= ValidateVelocityDensityRangeOnLeave;
            txtVelocityDensity.Leave += ValidateVelocityDensityRangeOnLeave;

            txtPWaveVelocity.Enter -= CapturePWaveVelocityPreviousValue;
            txtPWaveVelocity.Enter += CapturePWaveVelocityPreviousValue;
            txtSWaveVelocity.Enter -= CaptureSWaveVelocityPreviousValue;
            txtSWaveVelocity.Enter += CaptureSWaveVelocityPreviousValue;
            txtVelocityDensity.Enter -= CaptureVelocityDensityPreviousValue;
            txtVelocityDensity.Enter += CaptureVelocityDensityPreviousValue;

            WireEnergyDissipationValidationEvents();

            UpdateRockNameUnsavedIndicator();
            ApplyRequestedTabOrder();
            EnsureCalculationDetailsFormInitialized();
        }

        private void EnsureCalculationDetailsFormInitialized(bool forceRecreate = false)
        {
            Dictionary<string, object> capturedEditValues = null;
            if (calculationDetailsForm != null)
            {
                if (!calculationDetailsForm.IsDisposed)
                {
                    if (!forceRecreate)
                        return;

                    capturedEditValues = CaptureCalculationDetailsEditValues(calculationDetailsForm);
                    calculationDetailsForm.Hide();
                    calculationDetailsForm.DetachCalculationGroups();
                    calculationDetailsForm.Dispose();
                }

                calculationDetailsForm = null;
            }

            calculationDetailsForm = new CalculationDetailsForm();

            grpEnergyDissipation = calculationDetailsForm.EnergyDissipationGroup;
            grpDynamicChar = calculationDetailsForm.DynamicCharacteristicsGroup;
            grpLocalStrengths = calculationDetailsForm.LocalStrengthsGroup;
            grpSavedRecords = calculationDetailsForm.SavedRecordsGroup;
            cboSavedRecords = calculationDetailsForm.SavedRecordsControl;
            btnNewRecord = calculationDetailsForm.NewRecordButton;
            btnDeleteRecord = calculationDetailsForm.DeleteRecordButton;
            btnSave = calculationDetailsForm.SaveRecordButton;
            btnOreList = calculationDetailsForm.ListRecordsButton;

            txtExplosiveName = calculationDetailsForm.ExplosiveNameControl;
            txtExplosiveName.Properties.ReadOnly = false;
            txtExplosiveName.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard;

            txtDiameter = calculationDetailsForm.DiameterControl;
            txtBlastholeCollar = calculationDetailsForm.BlastholeCollarControl;
            txtBlastholeDepth = calculationDetailsForm.BlastholeDepthControl;
            txtLength = calculationDetailsForm.LengthControl;
            txtLDRatio = calculationDetailsForm.LDRatioControl;
            txtExplosiveDensity = calculationDetailsForm.ExplosiveDensityControl;
            txtWeightStrength = calculationDetailsForm.WeightStrengthControl;
            txtBulkStrength = calculationDetailsForm.BulkStrengthControl;
            txtTotalMass = calculationDetailsForm.TotalMassControl;
            txtTotalQ = calculationDetailsForm.TotalQControl;
            txtDetonationVelocity = calculationDetailsForm.DetonationVelocityControl;
            txtImpedanceValueEnergy = calculationDetailsForm.ImpedanceValueEnergyControl;
            txtDetonationPressure = calculationDetailsForm.DetonationPressureControl;
            txtGasPressure = calculationDetailsForm.GasPressureControl;
            txtDistance = calculationDetailsForm.DistanceControl;
            txtChargePerDelay = calculationDetailsForm.ChargePerDelayControl;
            txtScaledDistance = calculationDetailsForm.ScaledDistanceControl;
            txtScaledTime = calculationDetailsForm.ScaledTimeControl;
            txtChargeEnergyPerDelay = calculationDetailsForm.ChargeEnergyPerDelayControl;
            btnAIExplosiveType = calculationDetailsForm.ExplosiveAiButton;
            if (btnAIExplosiveType != null)
            {
                btnAIExplosiveType.Click -= btnAIExplosiveType_Click;
                btnAIExplosiveType.Click += btnAIExplosiveType_Click;
            }
            chkExplosive = calculationDetailsForm.ExplosiveCheckbox;

            SimpleButton refreshCalculationsButton = calculationDetailsForm.RefreshCalculationsButton;
            if (refreshCalculationsButton != null)
            {
                refreshCalculationsButton.Click -= RefreshAllCalculationsButton_Click;
                refreshCalculationsButton.Click += RefreshAllCalculationsButton_Click;
            }

            txtDynamicYoungsModulus = calculationDetailsForm.DynamicYoungsModulusControl;
            txtDynamicBulkModulus = calculationDetailsForm.DynamicBulkModulusControl;
            txtDynamicShearModulus = calculationDetailsForm.DynamicShearModulusControl;
            txtDynamicPoissonsRatio = calculationDetailsForm.DynamicPoissonsRatioControl;
            txtFractureIndex = calculationDetailsForm.FractureIndexControl;
            txtDynamicPWaveVelocity = calculationDetailsForm.DynamicPWaveVelocityControl;
            txtDynamicSWaveVelocity = calculationDetailsForm.DynamicSWaveVelocityControl;
            txtImpedanceValue = calculationDetailsForm.ImpedanceValueControl;
            txtPredictedPPV = calculationDetailsForm.PredictedPPVControl;
            txtStressMPa = calculationDetailsForm.StressMPaControl;
            txtStressBoreholePressure = calculationDetailsForm.StressBoreholePressureControl;
            txtGasPressureSetDistance = calculationDetailsForm.GasPressureSetDistanceControl;

            txtStaticTensile = calculationDetailsForm.StaticTensileControl;
            txtStaticCompressive = calculationDetailsForm.StaticCompressiveControl;
            txtDynamicTensile = calculationDetailsForm.DynamicTensileControl;
            txtDynamicCompressive = calculationDetailsForm.DynamicCompressiveControl;
            txtInSituTensile = calculationDetailsForm.InSituTensileControl;
            txtInSituCompressive = calculationDetailsForm.InSituCompressiveControl;

            RefreshExplosiveNameComboBoxFromDatabase();
            txtExplosiveName.EditValueChanged -= txtExplosiveName_TextChanged;
            txtExplosiveName.EditValueChanged += txtExplosiveName_TextChanged;

            if (calculationDetailsForm.ExportButton != null)
            {
                calculationDetailsForm.ExportButton.Enabled = true;
                calculationDetailsForm.ExportButton.Click -= button1_Click;
                calculationDetailsForm.ExportButton.Click += button1_Click;
            }

            btnExporttoExcel = calculationDetailsForm.ExportButton;

            if (btnNewRecord != null)
            {
                btnNewRecord.Click -= btnNewRecord_Click;
                btnNewRecord.Click += btnNewRecord_Click;
            }

            if (btnDeleteRecord != null)
            {
                btnDeleteRecord.Click -= btnDeleteRecord_Click;
                btnDeleteRecord.Click += btnDeleteRecord_Click;
            }

            if (btnSave != null)
            {
                btnSave.Click -= btnSave_Click;
                btnSave.Click += btnSave_Click;
            }

            if (btnOreList != null)
            {
                btnOreList.Click -= btnOreList_Click;
                btnOreList.Click += btnOreList_Click;
            }

            if (cboSavedRecords != null)
            {
                cboSavedRecords.SelectedIndexChanged -= cboSavedRecords_SelectedIndexChanged;
                cboSavedRecords.SelectedIndexChanged += cboSavedRecords_SelectedIndexChanged;
                cboSavedRecords.EditValueChanged -= CboSavedRecords_EditValueChanged;
                cboSavedRecords.EditValueChanged += CboSavedRecords_EditValueChanged;
            }

            WirePpvAndStressCalculationEvents();
            WireEnergyDissipationValidationEvents();

            txtStaticTensile.EditValueChanged -= txtStaticTensile_TextChanged;
            txtStaticTensile.EditValueChanged += txtStaticTensile_TextChanged;
            txtStaticCompressive.EditValueChanged -= txtStaticCompressive_TextChanged;
            txtStaticCompressive.EditValueChanged += txtStaticCompressive_TextChanged;
            txtDynamicTensile.EditValueChanged -= txtDynamicTensile_TextChanged;
            txtDynamicTensile.EditValueChanged += txtDynamicTensile_TextChanged;
            txtDynamicCompressive.EditValueChanged -= txtDynamicCompressive_TextChanged;
            txtDynamicCompressive.EditValueChanged += txtDynamicCompressive_TextChanged;
            txtInSituTensile.EditValueChanged -= txtInSituTensile_TextChanged;
            txtInSituTensile.EditValueChanged += txtInSituTensile_TextChanged;
            txtInSituCompressive.EditValueChanged -= txtInSituCompressive_TextChanged;
            txtInSituCompressive.EditValueChanged += txtInSituCompressive_TextChanged;

            ApplyTwoDecimalFormattingToTextEdits(calculationDetailsForm);
            TryCalculateBlastholeCollar();
            TryCalculateScaledDistance();
            TryCalculateScaledTime();
            TryCalculateChargeEnergyPerDelay();

            if (capturedEditValues != null && capturedEditValues.Count > 0)
            {
                bool previousLoadingState = isLoadingRecord;
                try
                {
                    isLoadingRecord = true;
                    RestoreCalculationDetailsEditValues(calculationDetailsForm, capturedEditValues);
                }
                finally
                {
                    isLoadingRecord = previousLoadingState;
                }
            }
        }

        private static Dictionary<string, object> CaptureCalculationDetailsEditValues(Control parent)
        {
            var values = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
            CaptureCalculationDetailsEditValuesRecursive(parent, values);
            return values;
        }

        private static void CaptureCalculationDetailsEditValuesRecursive(Control parent, Dictionary<string, object> values)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is DevExpress.XtraEditors.BaseEdit baseEdit && !string.IsNullOrWhiteSpace(control.Name))
                {
                    values[control.Name] = baseEdit.EditValue;
                }

                if (control.HasChildren)
                {
                    CaptureCalculationDetailsEditValuesRecursive(control, values);
                }
            }
        }

        private static void RestoreCalculationDetailsEditValues(Control parent, IReadOnlyDictionary<string, object> values)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is DevExpress.XtraEditors.BaseEdit baseEdit && !string.IsNullOrWhiteSpace(control.Name) && values.TryGetValue(control.Name, out object editValue))
                {
                    baseEdit.EditValue = editValue;
                }

                if (control.HasChildren)
                {
                    RestoreCalculationDetailsEditValues(control, values);
                }
            }
        }

        private IEnumerable<Control> GetEnergyDissipationControls()
        {
            EnsureCalculationDetailsFormInitialized();
            return calculationDetailsForm?.GetGroupControls(CalculationDetailsForm.EnergyDissipationGroupName) ?? Enumerable.Empty<Control>();
        }

        private void ApplyRequestedTabOrder()
        {
            int rootTabIndex = 0;

            var groupBoxes = Controls.Cast<Control>()
                .OfType<DevExpress.XtraEditors.GroupControl>()
                .Where(group => group != null && group != grpSavedRecords)
                .OrderBy(group => group.Top)
                .ThenBy(group => group.Left)
                .ThenBy(group => group.Name, StringComparer.OrdinalIgnoreCase)
                .ToList();

            foreach (DevExpress.XtraEditors.GroupControl group in groupBoxes)
            {
                group.TabIndex = rootTabIndex++;

                if (ReferenceEquals(group, grpGeology))
                {
                    ReindexGroupControlsLeftToRightByRow(group);
                }
                else
                {
                    ReindexGroupControlsLeftToRight(group);
                }
            }

            var otherTopLevelControls = Controls.Cast<Control>()
                .Where(control => control != null)
                .Where(control => !(control is DevExpress.XtraEditors.GroupControl))
                .Where(control => control != progressBarSave)
                .OrderBy(control => control.Top)
                .ThenBy(control => control.Left)
                .ThenBy(control => control.Name, StringComparer.OrdinalIgnoreCase)
                .ToList();

            foreach (Control control in otherTopLevelControls)
            {
                control.TabIndex = rootTabIndex++;
            }

            if (grpSavedRecords != null)
            {
                grpSavedRecords.TabIndex = rootTabIndex++;
                ReindexGroupControlsLeftToRight(grpSavedRecords);
            }

            if (progressBarSave != null)
            {
                progressBarSave.TabIndex = rootTabIndex;
            }
        }

        private static void ReindexGroupControlsLeftToRight(Control group)
        {
            if (group == null)
                return;

            int tabIndex = 0;
            var controls = group.Controls.Cast<Control>()
                .Where(control => control != null && control.CanSelect)
                .OrderBy(control => control.Left)
                .ThenBy(control => control.Top)
                .ThenBy(control => control.Name, StringComparer.OrdinalIgnoreCase)
                .ToList();

            foreach (Control control in controls)
            {
                control.TabIndex = tabIndex++;
            }
        }

        private static void ReindexGroupControlsLeftToRightByRow(Control group)
        {
            if (group == null)
                return;

            int tabIndex = 0;
            var controls = group.Controls.Cast<Control>()
                .Where(control => control != null && control.CanSelect)
                .OrderBy(control => control.Top)
                .ThenBy(control => control.Left)
                .ThenBy(control => control.Name, StringComparer.OrdinalIgnoreCase)
                .ToList();

            foreach (Control control in controls)
            {
                control.TabIndex = tabIndex++;
            }
        }

        private void ApplyTwoDecimalFormattingToTextEdits(Control root)
        {
            foreach (Control control in root.Controls)
            {
                if (control is DevExpress.XtraEditors.TextEdit textEdit)
                {
                    textEdit.Leave -= NumericTextEdit_Leave;
                    textEdit.Leave += NumericTextEdit_Leave;
                }

                if (control.HasChildren)
                {
                    ApplyTwoDecimalFormattingToTextEdits(control);
                }
            }
        }

        private void CaptureYoungsModulusPreviousValue(object sender, EventArgs e)
        {
            previousYoungsModulus = txtYoungsModulus.Text?.Trim() ?? string.Empty;
        }

        private void CapturePoissonsRatioPreviousValue(object sender, EventArgs e)
        {
            previousPoissonsRatio = txtPoissonsRatio.Text?.Trim() ?? string.Empty;
        }

        private void CaptureDensityPreviousValue(object sender, EventArgs e)
        {
            previousDensity = txtDensity.Text?.Trim() ?? string.Empty;
        }

        private void CapturePWaveVelocityPreviousValue(object sender, EventArgs e)
        {
            previousPWaveVelocity = txtPWaveVelocity.Text?.Trim() ?? string.Empty;
        }

        private void CaptureSWaveVelocityPreviousValue(object sender, EventArgs e)
        {
            previousSWaveVelocity = txtSWaveVelocity.Text?.Trim() ?? string.Empty;
        }

        private void CaptureVelocityDensityPreviousValue(object sender, EventArgs e)
        {
            previousVelocityDensity = txtVelocityDensity.Text?.Trim() ?? string.Empty;
        }

        private void CaptureDiameterPreviousValue(object sender, EventArgs e)
        {
            previousDiameter = txtDiameter?.Text?.Trim() ?? string.Empty;
        }

        private void CaptureBlastholeDepthPreviousValue(object sender, EventArgs e)
        {
            previousBlastholeDepth = txtBlastholeDepth?.Text?.Trim() ?? string.Empty;
        }

        private void CaptureColumnLengthPreviousValue(object sender, EventArgs e)
        {
            previousColumnLength = txtLength?.Text?.Trim() ?? string.Empty;
        }

        private void CaptureSetDistancePreviousValue(object sender, EventArgs e)
        {
            previousSetDistance = txtDistance?.Text?.Trim() ?? string.Empty;
        }

        private void WireEnergyDissipationValidationEvents()
        {
            if (txtDiameter != null)
            {
                txtDiameter.Enter -= CaptureDiameterPreviousValue;
                txtDiameter.Enter += CaptureDiameterPreviousValue;
                txtDiameter.Leave -= ValidateDiameterRangeOnLeave;
                txtDiameter.Leave += ValidateDiameterRangeOnLeave;
            }

            if (txtBlastholeDepth != null)
            {
                txtBlastholeDepth.Enter -= CaptureBlastholeDepthPreviousValue;
                txtBlastholeDepth.Enter += CaptureBlastholeDepthPreviousValue;
                txtBlastholeDepth.Leave -= ValidateBlastholeDepthRangeOnLeave;
                txtBlastholeDepth.Leave += ValidateBlastholeDepthRangeOnLeave;
            }

            if (txtLength != null)
            {
                txtLength.Enter -= CaptureColumnLengthPreviousValue;
                txtLength.Enter += CaptureColumnLengthPreviousValue;
                txtLength.Leave -= ValidateColumnLengthRangeOnLeave;
                txtLength.Leave += ValidateColumnLengthRangeOnLeave;
            }

            if (txtDistance != null)
            {
                txtDistance.Enter -= CaptureSetDistancePreviousValue;
                txtDistance.Enter += CaptureSetDistancePreviousValue;
                txtDistance.Leave -= ValidateSetDistanceRangeOnLeave;
                txtDistance.Leave += ValidateSetDistanceRangeOnLeave;
            }
        }

        private void ValidateDiameterRangeOnLeave(object sender, EventArgs e)
        {
            ValidateEnergyDissipationInputRangeOnLeave(
                txtDiameter,
                25d,
                450d,
                "Hole Diameter",
                "mm",
                2,
                out _);
        }

        private void ValidateBlastholeDepthRangeOnLeave(object sender, EventArgs e)
        {
            ValidateEnergyDissipationInputRangeOnLeave(
                txtBlastholeDepth,
                2.00d,
                40d,
                "Blasthole Depth",
                "m",
                2,
                out _);
        }

        private void ValidateColumnLengthRangeOnLeave(object sender, EventArgs e)
        {
            ValidateEnergyDissipationInputRangeOnLeave(
                txtLength,
                1.00d,
                40d,
                "Column Length",
                "m",
                2,
                out double columnLength);

            if (txtLength == null || string.IsNullOrWhiteSpace(txtLength.Text))
                return;

            if (!double.TryParse(txtBlastholeDepth?.Text, out double blastholeDepth) || !double.IsFinite(blastholeDepth) || blastholeDepth <= 0)
                return;

            if (columnLength > blastholeDepth)
            {
                MessageBox.Show(
                    "Column Length cannot exceed Blasthole Depth.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                RestorePreviousInputValue(txtLength);
                txtLength.Focus();
                return;
            }

            previousColumnLength = txtLength.Text.Trim();
        }

        private void ValidateSetDistanceRangeOnLeave(object sender, EventArgs e)
        {
            ValidateEnergyDissipationInputRangeOnLeave(
                txtDistance,
                0.50d,
                5.00d,
                "Set Distance",
                "m",
                2,
                out _);
        }

        private void ValidateEnergyDissipationInputRangeOnLeave(
            DevExpress.XtraEditors.TextEdit textEdit,
            double min,
            double max,
            string fieldName,
            string units,
            int decimals,
            out double value)
        {
            value = 0d;
            string raw = textEdit?.Text?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(raw))
                return;

            if (!double.TryParse(raw, out value) || !double.IsFinite(value))
            {
                MessageBox.Show($"Please enter a valid numeric value for {fieldName}.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                RestorePreviousInputValue(textEdit);
                textEdit.Focus();
                return;
            }

            if (value < min || value > max)
            {
                MessageBox.Show(
                    $"{fieldName} is out of range.\n\nAllowed range: {min.ToString($"F{decimals}")} to {max.ToString($"F{decimals}")} {units}.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                RestorePreviousInputValue(textEdit);
                textEdit.Focus();
                return;
            }

            if (textEdit == txtDiameter)
                previousDiameter = textEdit.Text.Trim();
            else if (textEdit == txtBlastholeDepth)
                previousBlastholeDepth = textEdit.Text.Trim();
            else if (textEdit == txtLength)
                previousColumnLength = textEdit.Text.Trim();
            else if (textEdit == txtDistance)
                previousSetDistance = textEdit.Text.Trim();
        }

        private void ValidateYoungsModulusRangeOnLeave(object sender, EventArgs e)
        {
            ValidateInputRangeOnLeave(
                txtYoungsModulus,
                10d,
                500d,
                "Young's Modulus",
                "GPa",
                2,
                out _);
        }

        private void ValidatePoissonsRatioRangeOnLeave(object sender, EventArgs e)
        {
            ValidateInputRangeOnLeave(
                txtPoissonsRatio,
                0.04d,
                0.50d,
                "Poisson's Ratio",
                string.Empty,
                3,
                out _);
        }

        private void ValidateDensityRangeOnLeave(object sender, EventArgs e)
        {
            ValidateInputRangeOnLeave(
                txtDensity,
                1500d,
                10500d,
                "Density",
                "kg/m³",
                2,
                out _);
        }

        private void ValidatePWaveVelocityRangeOnLeave(object sender, EventArgs e)
        {
            ValidateVelocityInputRangeOnLeave(
                txtPWaveVelocity,
                2000d,
                7300d,
                "P-Wave Velocity",
                out _);
        }

        private void ValidateSWaveVelocityRangeOnLeave(object sender, EventArgs e)
        {
            ValidateVelocityInputRangeOnLeave(
                txtSWaveVelocity,
                1000d,
                5000d,
                "S-Wave Velocity",
                out _);
        }

        private void ValidateVelocityDensityRangeOnLeave(object sender, EventArgs e)
        {
            ValidateVelocityInputRangeOnLeave(
                txtVelocityDensity,
                1500d,
                10500d,
                "Velocity Density",
                out _);
        }

        private void ValidateInputRangeOnLeave(
            DevExpress.XtraEditors.TextEdit textEdit,
            double generalMin,
            double generalMax,
            string fieldName,
            string units,
            int decimals,
            out double value)
        {
            value = 0d;
            string raw = textEdit.Text?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(raw))
                return;

            if (!double.TryParse(raw, out value) || !double.IsFinite(value))
            {
                MessageBox.Show($"Please enter a valid numeric value for {fieldName}.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                RestorePreviousInputValue(textEdit);
                textEdit.Focus();
                return;
            }

            GetInputValidationRanges(
                out double youngsMin,
                out double youngsMax,
                out double poissonMin,
                out double poissonMax,
                out double densityMin,
                out double densityMax,
                out string rangeLabel);

            double low;
            double high;
            if (textEdit == txtYoungsModulus)
            {
                low = youngsMin;
                high = youngsMax;
            }
            else if (textEdit == txtPoissonsRatio)
            {
                low = poissonMin;
                high = poissonMax;
            }
            else
            {
                low = densityMin;
                high = densityMax;
            }

            low = Math.Max(generalMin, low);
            high = Math.Min(generalMax, high);

            if (NormalizeValidationRange(ref low, ref high, generalMin, generalMax))
            {
                rangeLabel = "general rock/ore limits";
            }

            if (value < low || value > high)
            {
                string unitText = string.IsNullOrWhiteSpace(units) ? string.Empty : $" {units}";
                MessageBox.Show(
                    $"{fieldName} is out of range for {rangeLabel}.\n\nAllowed range: {low.ToString($"F{decimals}")} to {high.ToString($"F{decimals}")}{unitText}.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                RestorePreviousInputValue(textEdit);
                textEdit.Focus();
                return;
            }

            if (textEdit == txtYoungsModulus)
                previousYoungsModulus = textEdit.Text.Trim();
            else if (textEdit == txtPoissonsRatio)
                previousPoissonsRatio = textEdit.Text.Trim();
            else
                previousDensity = textEdit.Text.Trim();
        }

        private void ValidateVelocityInputRangeOnLeave(
            DevExpress.XtraEditors.TextEdit textEdit,
            double generalMin,
            double generalMax,
            string fieldName,
            out double value)
        {
            value = 0d;
            string raw = textEdit.Text?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(raw))
                return;

            if (!double.TryParse(raw, out value) || !double.IsFinite(value))
            {
                MessageBox.Show($"Please enter a valid numeric value for {fieldName}.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                RestorePreviousInputValue(textEdit);
                textEdit.Focus();
                return;
            }

            GetVelocityInputValidationRanges(
                out double pWaveMin,
                out double pWaveMax,
                out double sWaveMin,
                out double sWaveMax,
                out double densityMin,
                out double densityMax,
                out string rangeLabel);

            double low;
            double high;
            if (textEdit == txtPWaveVelocity)
            {
                low = pWaveMin;
                high = pWaveMax;
            }
            else if (textEdit == txtSWaveVelocity)
            {
                low = sWaveMin;
                high = sWaveMax;
            }
            else
            {
                low = densityMin;
                high = densityMax;
            }

            low = Math.Max(generalMin, low);
            high = Math.Min(generalMax, high);

            if (NormalizeValidationRange(ref low, ref high, generalMin, generalMax))
            {
                rangeLabel = "general rock/ore limits";
            }

            if (value < low || value > high)
            {
                string units = textEdit == txtVelocityDensity ? "kg/m³" : "m/s";
                MessageBox.Show(
                    $"{fieldName} is out of range for {rangeLabel}.\n\nAllowed range: {low:F2} to {high:F2} {units}.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                RestorePreviousInputValue(textEdit);
                textEdit.Focus();
                return;
            }

            if (textEdit == txtPWaveVelocity)
                previousPWaveVelocity = textEdit.Text.Trim();
            else if (textEdit == txtSWaveVelocity)
                previousSWaveVelocity = textEdit.Text.Trim();
            else
                previousVelocityDensity = textEdit.Text.Trim();
        }

        private void RestorePreviousInputValue(DevExpress.XtraEditors.TextEdit textEdit)
        {
            if (textEdit == txtYoungsModulus)
                textEdit.Text = previousYoungsModulus;
            else if (textEdit == txtPoissonsRatio)
                textEdit.Text = previousPoissonsRatio;
            else if (textEdit == txtDensity)
                textEdit.Text = previousDensity;
            else if (textEdit == txtPWaveVelocity)
                textEdit.Text = previousPWaveVelocity;
            else if (textEdit == txtSWaveVelocity)
                textEdit.Text = previousSWaveVelocity;
            else if (textEdit == txtVelocityDensity)
                textEdit.Text = previousVelocityDensity;
            else if (textEdit == txtDiameter)
                textEdit.Text = previousDiameter;
            else if (textEdit == txtBlastholeDepth)
                textEdit.Text = previousBlastholeDepth;
            else if (textEdit == txtLength)
                textEdit.Text = previousColumnLength;
            else if (textEdit == txtDistance)
                textEdit.Text = previousSetDistance;
        }

        private static bool NormalizeValidationRange(ref double min, ref double max, double fallbackMin, double fallbackMax)
        {
            bool usedFallback = false;

            if (!double.IsFinite(min) || !double.IsFinite(max))
            {
                min = fallbackMin;
                max = fallbackMax;
                usedFallback = true;
            }

            min = Math.Max(fallbackMin, min);
            max = Math.Min(fallbackMax, max);

            if (min > max)
            {
                min = fallbackMin;
                max = fallbackMax;
                usedFallback = true;
            }

            return usedFallback;
        }

        private void NumericTextEdit_Leave(object sender, EventArgs e)
        {
            if (sender is not DevExpress.XtraEditors.TextEdit textEdit)
                return;

            string raw = textEdit.Text?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(raw))
                return;

            if (double.TryParse(raw, out double numericValue))
            {
                textEdit.Text = numericValue.ToString("F2");
            }
        }

        /// <summary>
        /// Populates the Rock/Ore Name combobox with all rock and ore types.
        /// The list is retrieved from the OpenAI API; if the call fails, it falls
        /// back to the local properties database. The combobox remains editable so
        /// users can still type custom names.
        /// </summary>
        private async void PopulateRockNameComboBox()
        {
            // Keep existing-record selection as a combo; new-record mode enables typing separately.
            txtRockName.Properties.TextEditStyle = isNewRecordEntryMode
                ? DevExpress.XtraEditors.Controls.TextEditStyles.Standard
                : DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;

            // Start with the local database so the control is immediately usable.
            var rockNames = GetLocalRockNames();
            SetRockNameItems(rockNames);

            if (StartupOreSearchCache.HasPrefetchedRockProperties)
                return;

            ShowProgressBar();
            SetProgress(15);

            try
            {
                SetProgress(35);
                var service = CreateOpenAIRockService();
                SetProgress(60);

                List<string> aiNames = await service.GetRockAndOreTypesAsync().ConfigureAwait(true);
                SetProgress(85);

                if (aiNames != null && aiNames.Count > 0)
                {
                    var merged = rockNames
                        .Concat(aiNames)
                        .Where(name => !string.IsNullOrWhiteSpace(name))
                        .Distinct(StringComparer.OrdinalIgnoreCase)
                        .OrderBy(name => name, StringComparer.OrdinalIgnoreCase)
                        .ToArray();

                    SetRockNameItems(merged);
                }

                SetProgress(100);
            }
            catch (Exception ex)
            {
                // Non-fatal: the local database list is already loaded.
                System.Diagnostics.Debug.WriteLine($"=== OpenAI rock type fetch failed: {ex.Message} ===");
                SetProgress(100);
            }
            finally
            {
                HideProgressBar();
            }
        }

        /// <summary>
        /// Returns the distinct, alphabetically sorted rock/ore names from the local database.
        /// </summary>
        private string[] GetLocalRockNames()
        {
            return rockPropsDb.RockProperties
                .Select(r => RockNameSanitizer.SanitizeRockOrMineralText(r.RockName))
                .Where(name => !string.IsNullOrWhiteSpace(name))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(name => name, StringComparer.OrdinalIgnoreCase)
                .ToArray();
        }

        /// <summary>
        /// Replaces the combobox items while preserving any text the user has typed.
        /// </summary>
        private void SetRockNameItems(IEnumerable<string> names)
        {
            string current = txtRockName.Text;
            string[] rockNames = (names ?? Enumerable.Empty<string>())
                .Select(RockNameSanitizer.SanitizeRockOrMineralText)
                .Where(name => !string.IsNullOrWhiteSpace(name))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(name => name, StringComparer.OrdinalIgnoreCase)
                .ToArray();

            txtRockName.Properties.BeginUpdate();
            try
            {
                txtRockName.Properties.Items.Clear();
                txtRockName.Properties.Items.AddRange(rockNames);
            }
            finally
            {
                txtRockName.Properties.EndUpdate();
            }

            txtRockName.Text = current;
        }

        private void PersistRockPropertyToCatalog(RockPropertyData rock)
        {
            if (rockPropsDb == null || rock == null || string.IsNullOrWhiteSpace(rock.RockName))
                return;

            rockPropsDb.UpsertRockProperty(rock);
            SetRockNameItems(GetLocalRockNames());
        }

        /// <summary>
        /// Populates the Explosive Name combobox from saved records.
        /// Keeps the combobox editable and preserves any text currently typed by the user.
        /// </summary>
        private void SetExplosiveNameItems(IEnumerable<string> names)
        {
            txtExplosiveName.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard;

            string current = txtExplosiveName.Text;
            string[] explosiveNames = (names ?? Enumerable.Empty<string>()).ToArray();

            txtExplosiveName.Properties.BeginUpdate();
            try
            {
                txtExplosiveName.Properties.Items.Clear();
                txtExplosiveName.Properties.Items.Add(string.Empty);
                txtExplosiveName.Properties.Items.AddRange(explosiveNames);
            }
            finally
            {
                txtExplosiveName.Properties.EndUpdate();
            }

            txtExplosiveName.Text = current;
            UpdateExplosiveSelectionCheckbox();
        }

        private void PopulateExplosiveNameComboBox(IEnumerable<RockData> records)
        {
            var localExplosiveNames = (records ?? Enumerable.Empty<RockData>())
                .Select(r => r?.ExplosiveName)
                .Where(name => !string.IsNullOrWhiteSpace(name))
                .Select(name => name.Trim());

            var catalogNames = (dbHelper?.GetExplosiveCatalogItems() ?? new List<ExplosiveCatalogItem>())
                .Select(item => item?.TradeName)
                .Where(name => !string.IsNullOrWhiteSpace(name))
                .Select(name => name.Trim());

            var mergedExplosiveNames = localExplosiveNames
                .Concat(catalogNames)
                .Concat(aiExplosiveTradeNames ?? Array.Empty<string>())
                .Where(name => !string.IsNullOrWhiteSpace(name))
                .Select(name => name.Trim().ToUpperInvariant())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(name => name, StringComparer.OrdinalIgnoreCase)
                .ToArray();

            SetExplosiveNameItems(mergedExplosiveNames);
        }

        private void RefreshExplosiveNameComboBoxFromDatabase()
        {
            PopulateExplosiveNameComboBox(dbHelper?.GetAllRockData() ?? new List<RockData>());
        }

        private async Task PopulateExplosiveNameComboBoxFromOpenAiAsync()
        {
            try
            {
                var service = CreateOpenAIRockService();
                List<string> aiNames = await service.GetExplosiveTradeNamesAsync().ConfigureAwait(true);

                if (aiNames != null && aiNames.Count > 0)
                {
                    aiExplosiveTradeNames = aiNames
                        .Where(name => !string.IsNullOrWhiteSpace(name))
                        .Select(name => name.Trim().ToUpperInvariant())
                        .Distinct(StringComparer.OrdinalIgnoreCase)
                        .OrderBy(name => name, StringComparer.OrdinalIgnoreCase)
                        .ToArray();

                    RefreshExplosiveNameComboBoxFromDatabase();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"=== OpenAI explosive tradename fetch failed: {ex.Message} ===");
            }
        }

        private void InitializeResultsData()
        {
            resultsData = new BindingList<ResultRow>();
        }

        private void btnViewCalculatedParameters_Click(object sender, EventArgs e)
        {
            if (!EnsureRockInfoRegionAndCountrySelected(showMessage: true))
            {
                if (string.IsNullOrWhiteSpace((txtRegion?.Text ?? string.Empty).Trim()))
                    txtRegion?.Focus();
                else
                    cboCountry?.Focus();

                return;
            }

            ShowProgressBar();
            try
            {
                SetProgress(25);
                ShowCalculationDetailsForm();
                SetProgress(100);
            }
            finally
            {
                HideProgressBar();
            }
        }

        private void AddHeaderRow(string text, Color color)
        {
            resultsData.Add(new ResultRow
            {
                Parameters = text,
                Values = "",
                Units = "",
                IsBold = true,
                TextColor = Color.DarkBlue,
                FontSize = 8.25F
            });
        }

        private void AddHeaderRow(string text, Color color, float fontSize)
        {
            resultsData.Add(new ResultRow
            {
                Parameters = text,
                Values = "",
                Units = "",
                IsBold = true,
                TextColor = Color.DarkBlue,
                FontSize = 8.25F
            });
        }

        private void AddDataRow(string parameter, string value, string units)
        {
            resultsData.Add(new ResultRow
            {
                Parameters = parameter,
                Values = value,
                Units = units
            });
        }

        private void AddBlankRow()
        {
            resultsData.Add(new ResultRow
            {
                Parameters = "",
                Values = "",
                Units = ""
            });
        }

        private static string ValueOrNA(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? "N/A" : value.Trim();
        }

        private void PopulateResultsGridWithAllParameters()
        {
            if (resultsData == null)
                return;

            resultsData.Clear();

            string savedRecordName = null;
            if (cboSavedRecords?.SelectedItem is ComboBoxItem selectedItem)
            {
                savedRecordName = selectedItem.Text;
            }

            if (string.IsNullOrWhiteSpace(savedRecordName))
                savedRecordName = currentRecord?.RockName;

            if (string.IsNullOrWhiteSpace(savedRecordName))
                savedRecordName = txtRockName.Text;

            AddHeaderRow("DATABASE RECORD", Color.DarkBlue, 8.25F);
            AddDataRow("  Database Record Name:", ValueOrNA(savedRecordName), "");
            AddDataRow("  Database Record Id:", currentRecord != null && currentRecord.Id > 0 ? currentRecord.Id.ToString() : "N/A", "");
            AddHeaderRow("ROCK/ORE INFORMATION", Color.DarkBlue, 8.25F);
            AddDataRow("  Rock/Ore Name:", ValueOrNA(txtRockName.Text), "");
            AddDataRow("  Alias:", ValueOrNA(txtAlias.Text), "");
            AddDataRow("  Rock/Ore Type:", ValueOrNA(txtRockType.Text), "");
            AddDataRow("  Relative Strength:", ValueOrNA(cboRelativeStrength.Text), "");
            AddDataRow("  Region:", ValueOrNA(txtRegion.Text), "");
            AddDataRow("  Country:", ValueOrNA((cboCountry.Text ?? string.Empty).Trim().ToUpperInvariant()), "");
            AddHeaderRow("GEOLOGY AND STRUCTURE", Color.DarkBlue, 8.25F);
            AddDataRow("  Geology Density:", ValueOrNA(txtGeologyDensity.Text), "kg/m³");
            AddDataRow("  RMR:", ValueOrNA(txtRMR.Text), "");
            AddDataRow("  RQD:", ValueOrNA(txtRQD.Text), "");
            AddDataRow("  Specific Volume:", ValueOrNA(txtSpecificVolume.Text), "mL/g");
            AddDataRow("  JRC:", ValueOrNA(txtJRC.Text), "");
            AddHeaderRow("ENERGY DISSIPATION CHARACTERISTICS", Color.DarkBlue, 8.25F);
            AddDataRow("  Explosive Name:", ValueOrNA(txtExplosiveName.Text), "");
            AddDataRow("  Diameter:", ValueOrNA(txtDiameter.Text), "mm");
            AddDataRow("  Length:", ValueOrNA(txtLength.Text), "mm");
            AddDataRow("  L/D Ratio:", ValueOrNA(txtLDRatio.Text), "");
            AddDataRow("  Explosive Density:", ValueOrNA(txtExplosiveDensity.Text), "g/mL");
            AddDataRow("  Energy - WS (%):", ValueOrNA(txtWeightStrength.Text), "");
            AddDataRow("  Energy - BS (%):", ValueOrNA(txtBulkStrength.Text), "");
            AddDataRow("  Total Mass:", ValueOrNA(txtTotalMass.Text), "kg");
            AddDataRow("  Charge per Delay:", ValueOrNA(txtChargePerDelay.Text), "kg");
            AddDataRow("  Total Q:", ValueOrNA(txtTotalQ.Text), "MJ");
            AddDataRow("  Detonation Velocity:", ValueOrNA(txtDetonationVelocity.Text), "m/s");
            AddDataRow("  Detonation Pressure:", ValueOrNA(txtDetonationPressure.Text), "GPa");
            AddDataRow("  Gas Pressure:", ValueOrNA(txtGasPressure.Text), "GPa");
            AddDataRow("  Gas Pressure at Set Distance:", ValueOrNA(txtGasPressureSetDistance?.Text), "MPa");
            AddDataRow("  Explosive Impedance:", ValueOrNA(txtImpedanceValueEnergy.Text), "MN·s/m^3");
            AddDataRow("  Distance:", ValueOrNA(txtDistance.Text), "m");
            AddDataRow("  K Intercept:", ValueOrNA(txtKIntercept.Text), "");
            AddDataRow("  m Slope:", ValueOrNA(txtmSlope.Text), "");
            AddHeaderRow("CALCULATE WAVE VELOCITIES", Color.DarkBlue, 8.25F);
            AddDataRow("  Young's Modulus:", ValueOrNA(txtYoungsModulus.Text), "GPa");
            AddDataRow("  Poisson's Ratio:", ValueOrNA(txtPoissonsRatio.Text), "");
            AddDataRow("  Density:", ValueOrNA(txtDensity.Text), "kg/m³");
            AddHeaderRow("CALCULATE MODULUS FROM WAVE VELOCITIES", Color.DarkBlue, 8.25F);
            AddDataRow("  P-Wave Velocity:", ValueOrNA(txtPWaveVelocity.Text), "m/s");
            AddDataRow("  S-Wave Velocity:", ValueOrNA(txtSWaveVelocity.Text), "m/s");
            AddDataRow("  Velocity Density:", ValueOrNA(txtVelocityDensity.Text), "kg/m³");
            AddHeaderRow("DYNAMIC CHARACTERISTICS", Color.DarkBlue, 8.25F);
            AddDataRow("  Dynamic Young's Modulus:", ValueOrNA(txtDynamicYoungsModulus.Text), "GPa");
            AddDataRow("  Dynamic Bulk Modulus:", ValueOrNA(txtDynamicBulkModulus.Text), "GPa");
            AddDataRow("  Dynamic Shear Modulus:", ValueOrNA(txtDynamicShearModulus.Text), "GPa");
            AddDataRow("  Dynamic Poisson's Ratio:", ValueOrNA(txtDynamicPoissonsRatio.Text), "");
            AddDataRow("  Fracture Index:", ValueOrNA(txtFractureIndex.Text), "");
            AddDataRow("  Dynamic P-Wave Velocity:", ValueOrNA(txtDynamicPWaveVelocity.Text), "m/s");
            AddDataRow("  Dynamic S-Wave Velocity:", ValueOrNA(txtDynamicSWaveVelocity.Text), "m/s");
            AddDataRow("  Rock Impedance Value:", ValueOrNA(txtImpedanceValue.Text), "MN·s/m^3");
            AddDataRow("  Explosive Impedance Value:", ValueOrNA(txtImpedanceValueEnergy.Text), "MN·s/m^3");
            AddDataRow("  Predicted PPV:", ValueOrNA(txtPredictedPPV.Text), "mm/s");
            AddHeaderRow("LOCAL STRENGTHS", Color.DarkBlue, 8.25F);
            AddDataRow("  Static Tensile:", ValueOrNA(txtStaticTensile.Text), "MPa");
            AddDataRow("  Static Compressive:", ValueOrNA(txtStaticCompressive.Text), "MPa");
            AddDataRow("  Dynamic Tensile:", ValueOrNA(txtDynamicTensile.Text), "MPa");
            AddDataRow("  Dynamic Compressive:", ValueOrNA(txtDynamicCompressive.Text), "MPa");
            AddDataRow("  In-Situ Tensile:", ValueOrNA(txtInSituTensile.Text), "MPa");
            AddDataRow("  In-Situ Compressive:", ValueOrNA(txtInSituCompressive.Text), "MPa");
        }

        private void AppendBoldText(string text)
        {
            AddHeaderRow(text.TrimEnd('\n'), Color.Red);
        }

        private void AppendBoldDarkBlueText(string text)
        {
            AddHeaderRow(text.TrimEnd('\n'), Color.DarkBlue);
        }

        private void AppendNormalText(string text)
        {
        }

        /// <summary>
        /// Handles the FormClosing event to check for unsaved changes
        /// </summary>
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Closing/unsaved dialog is not a progress-bar operation.
            HideProgressBar();

            // Close only opens the dialog after a real post-selection field change.
            if (unsavedChangesDirty)
            {
                List<string> changedFields = GetChangedFieldDetails();

                DialogResult result;
                using (var unsavedDialog = new UnsavedChangesDialog(changedFields))
                {
                    unsavedDialog.Owner = this;
                    result = unsavedDialog.ShowDialog(this);
                }

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        RockData recordToSave = GetRockDataFromForm();
                        int? excludeId = (currentRecord != null && currentRecord.Id > 0) ? currentRecord.Id : (int?)null;
                        if (!TryApplyExplosiveSaveChoice(recordToSave, excludeId, out bool includeExplosiveCalculations))
                        {
                            e.Cancel = true;
                            return;
                        }

                        bool createdNewRecord = false;

                        if (currentRecord == null || currentRecord.Id == 0)
                        {
                            recordToSave.DateCreated = DateTime.Now;
                            recordToSave.DateModified = DateTime.Now;
                            int newId = dbHelper.AddRockData(recordToSave);
                            recordToSave.Id = newId;
                            currentRecord = recordToSave;
                            createdNewRecord = newId > 0;
                        }
                        else if (includeExplosiveCalculations)
                        {
                            recordToSave.Id = 0;
                            recordToSave.DateCreated = DateTime.Now;
                            recordToSave.DateModified = DateTime.Now;
                            int newId = dbHelper.AddRockData(recordToSave);
                            recordToSave.Id = newId;
                            currentRecord = recordToSave;
                            createdNewRecord = newId > 0;
                        }
                        else
                        {
                            recordToSave.Id = currentRecord.Id;
                            recordToSave.DateCreated = currentRecord.DateCreated;
                            recordToSave.DateModified = DateTime.Now;
                            dbHelper.UpdateRockData(recordToSave);
                            currentRecord = recordToSave;
                        }

                        if (createdNewRecord)
                        {
                            RefreshCompleteDatabase();
                        }

                        baselineRecord = CloneRockData(currentRecord);
                        unsavedChangesDirty = false;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error saving record: {ex.Message}",
                            "Save Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                        e.Cancel = true;
                    }
                }
                else if (result == DialogResult.Cancel)
                {
                    // Cancel the close operation
                    e.Cancel = true;
                }
                // If No, proceed with closing without saving
            }
        }

        /// <summary>
        /// Checks if there are any unsaved changes in the form
        /// </summary>
        /// <returns>True if there are unsaved changes, false otherwise</returns>
        private bool HasUnsavedChanges()
        {
            if (isLoadingRecord)
                return false;

            if (!unsavedChangesDirty)
                return false;

            // Existing and new records both use the explicit user-edit dirty flag.
            // No snapshot or calculated-field inference is used at close time.
            if (currentRecord == null || currentRecord.Id == 0)
            {
                bool hasData = HasAnyDataEntered();
                unsavedChangesDirty = hasData;
                return hasData;
            }

            return true;
        }

        /// <summary>
        /// Checks if any data has been entered in the form fields
        /// </summary>
        /// <returns>True if any field contains data, false otherwise</returns>
        private bool HasAnyDataEntered()
        {
            // Check Rock/Ore Information
            if (!string.IsNullOrWhiteSpace(txtRockName.Text) ||
                !string.IsNullOrWhiteSpace(txtAlias.Text) ||
                !string.IsNullOrWhiteSpace(txtRockType.Text) ||
                !string.IsNullOrWhiteSpace(cboRelativeStrength.Text) ||
                !string.IsNullOrWhiteSpace(txtRegion.Text) ||
                !string.IsNullOrWhiteSpace(cboCountry.Text))
            {
                return true;
            }

            // Check Geology and Structure (exclude SpecificDensity as it may be calculated)
            if (!string.IsNullOrWhiteSpace(txtGeologyDensity.Text) ||
                !string.IsNullOrWhiteSpace(txtRMR.Text) ||
                !string.IsNullOrWhiteSpace(txtRQD.Text) ||
                !string.IsNullOrWhiteSpace(txtJRC.Text) ||
                !string.IsNullOrWhiteSpace(txtWeightStrength.Text) ||
                !string.IsNullOrWhiteSpace(txtBulkStrength.Text) ||
                !string.IsNullOrWhiteSpace(txtExplosiveName.Text) ||
                !string.IsNullOrWhiteSpace(txtExplosiveDensity.Text) ||
                !string.IsNullOrWhiteSpace(txtDetonationVelocity.Text) ||
                !string.IsNullOrWhiteSpace(txtKIntercept.Text) ||
                !string.IsNullOrWhiteSpace(txtmSlope.Text))
            {
                return true;
            }

            // Check Dynamic Characteristics
            if (!string.IsNullOrWhiteSpace(txtDynamicYoungsModulus.Text) ||
                !string.IsNullOrWhiteSpace(txtDynamicBulkModulus.Text) ||
                !string.IsNullOrWhiteSpace(txtDynamicShearModulus.Text) ||
                !string.IsNullOrWhiteSpace(txtDynamicPoissonsRatio.Text) ||
                !string.IsNullOrWhiteSpace(txtDynamicPWaveVelocity.Text) ||
                !string.IsNullOrWhiteSpace(txtDynamicSWaveVelocity.Text) ||
                !string.IsNullOrWhiteSpace(txtPredictedPPV.Text) ||
                !string.IsNullOrWhiteSpace(txtFractureIndex.Text))
            {
                return true;
            }

            // Check Local Strengths
            if (!string.IsNullOrWhiteSpace(txtStaticTensile.Text) ||
                !string.IsNullOrWhiteSpace(txtStaticCompressive.Text) ||
                !string.IsNullOrWhiteSpace(txtDynamicTensile.Text) ||
                !string.IsNullOrWhiteSpace(txtDynamicCompressive.Text) ||
                !string.IsNullOrWhiteSpace(txtInSituTensile.Text) ||
                !string.IsNullOrWhiteSpace(txtInSituCompressive.Text))
            {
                return true;
            }

            // Note: We intentionally don't check txtDistance and other calculated/default fields
            // as they may have default values but don't represent user data entry

            return false;
        }

        /// <summary>
        /// Calculates the Specific Volume from Bulk Density.
        /// Formula: Specific Volume = 1000 / BulkDensity
        /// </summary>
        /// <param name="bulkDensity">Bulk Density (kg/m³)</param>
        /// <returns>Calculated Specific Volume (mL/g)</returns>
        private double CalculateSpecificVolume(double bulkDensity)
        {
            if (bulkDensity <= 0)
            {
                throw new ArgumentException("Bulk Density must be greater than zero.", nameof(bulkDensity));
            }
            return 1000.0 / bulkDensity;
        }

        /// <summary>
        /// Computes the Fracture Index based on dynamic properties.
        /// Formula: FractureIndex = [1 - e^(-(1 / (3(1 - 2ν))))] × e^(-(E / K))
        /// where ν is Poisson's Ratio, E is Young's Modulus, and K is Bulk Modulus
        /// </summary>
        /// <param name="youngsModulus">Young's Modulus in GPa</param>
        /// <param name="bulkModulus">Bulk Modulus in GPa</param>
        /// <param name="poissonsRatio">Poisson's Ratio (dimensionless)</param>
        /// <returns>Calculated Fracture Index (dimensionless)</returns>
        public static double ComputeFractureIndex(
            double youngsModulus,
            double bulkModulus,
            double poissonsRatio)
        {
            // First term: 1 - e^( -1 / (3 * (1 - 2 * PoissonsRatio)) )
            double term1 = 1.0 - Math.Exp(-(1.0 / (3.0 * (1.0 - 2.0 * poissonsRatio))));

            // Second term: e^(-YoungsModulus / BulkModulus)
            // NOTE: This uses a NEGATIVE exponent
            double term2 = Math.Exp(-(youngsModulus / bulkModulus));

            return term1 * term2;
        }

        /// <summary>
        /// Computes the Decay Factor PP using:
        /// DF_PP = e^(1 - ν) / e^(1 + ν)
        /// </summary>
        /// <param name="poissonsRatio">Poisson's Ratio (dimensionless)</param>
        /// <returns>Decay Factor PP (dimensionless)</returns>
        private double ComputeDecayFactorPP(double poissonsRatio)
        {
            double numerator = Math.Pow(Math.E, 1.0 - poissonsRatio);
            double denominator = Math.Pow(Math.E, 1.0 + poissonsRatio);
            return numerator / denominator;
        }

        /// <summary>
        /// Computes the Decay Factor PT using:
        /// DF_PT = e^(1 - FractureIndex) / e^(1 + FractureIndex)
        /// </summary>
        /// <param name="fractureIndex">Fracture Index (dimensionless)</param>
        /// <returns>Decay Factor PT (dimensionless)</returns>
        private double ComputeDecayFactorPT(double fractureIndex)
        {
            double numerator = Math.Pow(Math.E, 1.0 - fractureIndex);
            double denominator = Math.Pow(Math.E, 1.0 + fractureIndex);
            return numerator / denominator;
        }

        /// <summary>
        /// Computes the Decay Factor FI (for Fracture Index) using:
        /// DF_FI = e^(1 - FractureIndex) / e^(1 + FractureIndex)
        /// </summary>
        /// <param name="fractureIndex">Fracture Index (dimensionless)</param>
        /// <returns>Decay Factor FI (dimensionless)</returns>
        private double ComputeDecayFactorFI(double fractureIndex)
        {
            double numerator = Math.Pow(Math.E, 1.0 - fractureIndex);
            double denominator = Math.Pow(Math.E, 1.0 + fractureIndex);
            return numerator / denominator;
        }

        // REMOVED: ComputeDecayFactorPR - All strength calculation methods deleted

        // REMOVED: ComputeDecayFactorPI - All strength calculation methods deleted

        /// <summary>
        /// Computes the Dynamic Tensile Strength (MPa) using:
        /// DTS = (StaticTensileStrength × e^(1 - ν)) / √(DF_PP + DF_PT)
        /// </summary>
        /// <param name="staticTensileStrength">Static Tensile Strength (MPa)</param>
        /// <param name="poissonsRatio">Poisson's Ratio (dimensionless)</param>
        /// <param name="fractureIndex">Fracture Index (dimensionless)</param>
        /// <returns>Dynamic Tensile Strength (MPa)</returns>
        private double ComputeDynamicTensileStrength(
            double staticTensileStrength,
            double poissonsRatio,
            double fractureIndex)
        {
            // Calculate decay factors
            double decayFactorPP = ComputeDecayFactorPP(poissonsRatio);
            double decayFactorPT = ComputeDecayFactorPT(fractureIndex);

            // Calculate numerator: StaticTensile × e^(1 - ν)
            double numerator = staticTensileStrength * Math.Pow(Math.E, 1.0 - poissonsRatio);

            // Calculate denominator: √(DF_PP + DF_PT)
            double denominator = Math.Sqrt(decayFactorPP + decayFactorPT);

            return numerator / denominator;
        }

        // REMOVED: ComputeDynamicTensileStrengthRange - All strength calculation methods deleted

        /// <summary>
        /// Computes the Dynamic Compressive Strength (MPa) using:
        /// DCS = (StaticCompressiveStrength × e^(1 - DynamicPoissonsRatio)) / √(DF_PP + DF_PT)
        /// </summary>
        /// <param name="staticCompressiveStrength">Static Compressive Strength (MPa)</param>
        /// <param name="dynamicPoissonsRatio">Dynamic Poisson's Ratio (dimensionless)</param>
        /// <param name="fractureIndex">Fracture Index (dimensionless)</param>
        /// <returns>Dynamic Compressive Strength (MPa)</returns>
        private double ComputeDynamicCompressiveStrength(
            double staticCompressiveStrength,
            double dynamicPoissonsRatio,
            double fractureIndex)
        {
            // Calculate decay factors using Dynamic Poisson's Ratio
            double decayFactorPP = ComputeDecayFactorPP(dynamicPoissonsRatio);
            double decayFactorPT = ComputeDecayFactorPT(fractureIndex);

            // Calculate numerator: StaticCompressive × e^(1 - DynamicPoissonsRatio)
            double numerator = staticCompressiveStrength * Math.Pow(Math.E, 1.0 - dynamicPoissonsRatio);

            // Calculate denominator: √(DF_PP + DF_PT)
            double denominator = Math.Sqrt(decayFactorPP + decayFactorPT);

            return numerator / denominator;
        }

        /// <summary>
        /// Computes the Decay Factor PR using Poisson's Ratio
        /// DF_PR = e^(1 - ν) / e^(1 + ν)
        /// </summary>
        /// <param name="poissonsRatio">Poisson's Ratio (dimensionless)</param>
        /// <returns>Decay Factor PR (dimensionless)</returns>
        public double GetDecayFactorPR(double poissonsRatio)
        {
            double numerator = Math.Pow(Math.E, 1.0 - poissonsRatio);
            double denominator = Math.Pow(Math.E, 1.0 + poissonsRatio);
            return numerator / denominator;
        }

        /// <summary>

        /// <summary>
        /// Computes the break rate using:
        /// BreakRate = e^(1 - FractureIndex) / e^(1 - PoissonsRatio)
        /// </summary>
        /// <param name="fractureIndex">Fracture Index (dimensionless)</param>
        /// <param name="poissonsRatio">Poisson's Ratio (dimensionless)</param>
        /// <returns>Break Rate (dimensionless)</returns>
        public static double ComputeBreakRate(
            double fractureIndex,
            double poissonsRatio)
        {
            // e^(1 - FractureIndex)
            double numerator = Math.Pow(Math.E, 1.0 - fractureIndex);

            // e^(1 - PoissonsRatio)
            double denominator = Math.Pow(Math.E, 1.0 - poissonsRatio);

            if (denominator == 0)
                throw new DivideByZeroException("Denominator in BreakRate calculation cannot be zero.");

            return numerator / denominator;
        }

        /// <summary>
        /// Computes the Stiffness Factor for S-Wave using:
        /// StiffnessFactor = E / G
        /// </summary>
        /// <param name="dynamicYoungsModulus">Dynamic Young's Modulus (GPa)</param>
        /// <param name="dynamicShearModulus">Dynamic Shear Modulus (GPa)</param>
        /// <returns>Stiffness Factor S-Wave (dimensionless)</returns>
        public static double ComputeStiffnessFactorSWave(
            double dynamicYoungsModulus,
            double dynamicShearModulus)
        {
            if (dynamicShearModulus == 0)
                throw new DivideByZeroException("Dynamic shear modulus cannot be zero.");

            return dynamicYoungsModulus / dynamicShearModulus;
        }

        /// <summary>
        /// Computes the Elasticity Index using:
        /// ElasticityIndex = E / K
        /// </summary>
        /// <param name="dynamicYoungsModulus">Dynamic Young's Modulus (GPa)</param>
        /// <param name="dynamicBulkModulus">Dynamic Bulk Modulus (GPa)</param>
        /// <returns>Elasticity Index (dimensionless)</returns>
        public static double ComputeElasticityIndex(
            double dynamicYoungsModulus,
            double dynamicBulkModulus)
        {
            return dynamicYoungsModulus / dynamicBulkModulus;
        }

        // REMOVED: GetInSituTensileStrength - All strength calculation methods deleted

        /// <summary>
        /// Computes the In-Situ Dynamic Tensile Strength (MPa) using:
        /// InSituDynamicTS = StaticTensile × (e^(1-FI) / e^(1+ν)) × √((JRC/20)² + (RMR/100)² + (RQD/100)²) × ln(BR + EI)
        /// </summary>
        /// <param name="staticTensileStrength">Static Tensile Strength (MPa)</param>
        /// <param name="fractureIndex">Fracture Index (dimensionless)</param>
        /// <param name="poissonsRatio">Poisson's Ratio (dimensionless)</param>
        /// <param name="jrcValue">JRC Value (0-20)</param>
        /// <param name="rmrValue">RMR Value (0-100)</param>
        /// <param name="rqdValue">RQD Value (0-100)</param>
        /// <param name="breakRate">Break Rate (dimensionless)</param>
        /// <param name="elasticityIndex">Elasticity Index (dimensionless)</param>
        /// <returns>In-Situ Dynamic Tensile Strength (MPa)</returns>
        private double ComputeInSituDynamicTensileStrength(
            double staticTensileStrength,
            double fractureIndex,
            double poissonsRatio,
            double jrcValue,
            double rmrValue,
            double rqdValue,
            double breakRate,
            double elasticityIndex)
        {
            // First term: e^(1 - FractureIndex) / e^(1 + PoissonRatio)
            double expRatio = Math.Pow(Math.E, 1.0 - fractureIndex) / Math.Pow(Math.E, 1.0 + poissonsRatio);

            // Second term: √((JRC/20)² + (RMR/100)² + (RQD/100)²)
            double inner =
                Math.Pow(jrcValue / 20.0, 2) +
                Math.Pow(rmrValue / 100.0, 2) +
                Math.Pow(rqdValue / 100.0, 2);
            double sqrtTerm = Math.Sqrt(inner);

            // Third term: ln(BreakRate + ElasticityIndex)
            double logTerm = Math.Log(breakRate + elasticityIndex);

            // Final calculation
            return staticTensileStrength * expRatio * sqrtTerm * logTerm;
        }

        /// <summary>
        /// Computes the In-Situ Dynamic Compressive Strength (MPa) using:
        /// InSituDynamicCS = StaticCompressive × (e^(1-FI) / e^(1+ν)) × √((JRC/20)² + (RMR/100)² + (RQD/100)²) × ln(BR + EI)
        /// </summary>
        /// <param name="staticCompressiveStrength">Static Compressive Strength (MPa)</param>
        /// <param name="fractureIndex">Fracture Index (dimensionless)</param>
        /// <param name="poissonsRatio">Poisson's Ratio (dimensionless)</param>
        /// <param name="jrcValue">JRC Value (0-20)</param>
        /// <param name="rmrValue">RMR Value (0-100)</param>
        /// <param name="rqdValue">RQD Value (0-100)</param>
        /// <param name="breakRate">Break Rate (dimensionless)</param>
        /// <param name="elasticityIndex">Elasticity Index (dimensionless)</param>
        /// <returns>In-Situ Dynamic Compressive Strength (MPa)</returns>
        private double ComputeInSituDynamicCompressiveStrength(
            double staticCompressiveStrength,
            double fractureIndex,
            double poissonsRatio,
            double jrcValue,
            double rmrValue,
            double rqdValue,
            double breakRate,
            double elasticityIndex)
        {
            // First term: e^(1 - FractureIndex) / e^(1 + PoissonRatio)
            double expRatio = Math.Pow(Math.E, 1.0 - fractureIndex) / Math.Pow(Math.E, 1.0 + poissonsRatio);

            // Second term: √((JRC/20)² + (RMR/100)² + (RQD/100)²)
            double inner =
                Math.Pow(jrcValue / 20.0, 2) +
                Math.Pow(rmrValue / 100.0, 2) +
                Math.Pow(rqdValue / 100.0, 2);
            double sqrtTerm = Math.Sqrt(inner);

            // Third term: ln(BreakRate + ElasticityIndex)
            double logTerm = Math.Log(breakRate + elasticityIndex);

            // Final calculation
            return staticCompressiveStrength * expRatio * sqrtTerm * logTerm;
        }

        /// <summary>
        /// Attempts to calculate impedance values in MegaNewtons.
        /// Rock Impedance Formula: Geology Density × P-Wave Velocity.
        /// Explosive Impedance Formula: Explosive Density × Detonation Velocity.
        /// </summary>
        private void TryCalculateImpedanceValue()
        {
            bool hasRockDensity = double.TryParse(txtGeologyDensity.Text, out double rockDensity) && rockDensity > 0;
            bool hasPWaveVelocity = double.TryParse(txtDynamicPWaveVelocity.Text, out double pWaveVelocity) && pWaveVelocity > 0;

            if (hasRockDensity && hasPWaveVelocity)
            {
                double rockImpedance = rockDensity * pWaveVelocity;
                double rockImpedanceMegaNewtons = rockImpedance / 1_000_000d;
                txtImpedanceValue.Text = rockImpedanceMegaNewtons.ToString("F2");
            }
            else
            {
                txtImpedanceValue.Clear();
            }

            bool hasExplosiveDensity = double.TryParse(txtExplosiveDensity.Text, out double explosiveDensity) && explosiveDensity > 0;
            bool hasDetonationVelocity = double.TryParse(txtDetonationVelocity.Text, out double detonationVelocity) && detonationVelocity > 0;

            if (hasExplosiveDensity && hasDetonationVelocity)
            {
                // Explosive density is entered in g/mL (= 1000 kg/m³), so convert to SI before impedance.
                double explosiveDensityKgPerM3 = explosiveDensity * 1000d;
                double explosiveImpedance = explosiveDensityKgPerM3 * detonationVelocity;
                double explosiveImpedanceMegaNewtons = explosiveImpedance / 1_000_000d;
                txtImpedanceValueEnergy.Text = explosiveImpedanceMegaNewtons.ToString("F2");

                // Common engineering estimates:
                // Pdet (Pa) = 0.25 * rho * D^2 (SI), then converted to GPa.
                double detonationPressureGPa = (0.25d * explosiveDensityKgPerM3 * detonationVelocity * detonationVelocity) / 1_000_000_000d;
                double gasPressureGPa = 0.3d * detonationPressureGPa;

                txtDetonationPressure.Text = detonationPressureGPa.ToString("F2");
                txtGasPressure.Text = gasPressureGPa.ToString("F2");
                TryCalculateStressBoreholePressure();
            }
            else
            {
                txtImpedanceValueEnergy.Clear();
                txtDetonationPressure.Clear();
                txtGasPressure.Clear();
                TryCalculateStressBoreholePressure();
            }
        }

        private void TryCalculateLDRatio()
        {
            bool hasDiameter = double.TryParse(txtDiameter.Text, out double diameterMillimeters) && diameterMillimeters > 0;
            bool hasLength = double.TryParse(txtLength.Text, out double lengthMeters) && lengthMeters > 0;

            if (!hasDiameter || !hasLength)
            {
                txtLDRatio.Clear();
                return;
            }

            double diameterMeters = diameterMillimeters / 1000d;
            double ldRatio = lengthMeters / diameterMeters;
            txtLDRatio.Text = ldRatio.ToString("F2");
        }

        private void TryCalculateTotalMass()
        {
            bool hasDiameter = double.TryParse(txtDiameter.Text, out double diameterMillimeters) && diameterMillimeters > 0;
            bool hasLength = double.TryParse(txtLength.Text, out double lengthMeters) && lengthMeters > 0;
            bool hasDensity = double.TryParse(txtExplosiveDensity.Text, out double densityGramsPerMilliliter) && densityGramsPerMilliliter > 0;

            if (!hasDiameter || !hasLength || !hasDensity)
            {
                txtTotalMass.Clear();
                txtChargePerDelay.Clear();
                TryCalculateTotalEnergy();
                return;
            }

            double radiusMeters = (diameterMillimeters / 1000d) / 2d;
            double cylinderVolumeCubicMeters = Math.PI * radiusMeters * radiusMeters * lengthMeters;
            double densityKilogramsPerCubicMeter = densityGramsPerMilliliter * 1000d;
            double totalMassKilograms = cylinderVolumeCubicMeters * densityKilogramsPerCubicMeter;

            txtTotalMass.Text = totalMassKilograms.ToString("F2");
            txtChargePerDelay.Text = totalMassKilograms.ToString("F2");
            TryCalculateTotalEnergy();
        }

        private void TryCalculateBulkStrength()
        {
            bool hasWeightStrength = double.TryParse(txtWeightStrength.Text, out double weightStrengthPercent) && weightStrengthPercent > 0;
            bool hasExplosiveDensity = double.TryParse(txtExplosiveDensity.Text, out double explosiveDensity) && explosiveDensity > 0;

            if (!hasWeightStrength || !hasExplosiveDensity)
            {
                txtBulkStrength.Clear();
                return;
            }

            double bulkStrengthPercent = weightStrengthPercent * explosiveDensity / 0.83d;
            txtBulkStrength.Text = bulkStrengthPercent.ToString("F2");
        }

        private void TryCalculateTotalEnergy()
        {
            bool hasWeightStrength = double.TryParse(txtWeightStrength.Text, out double weightStrengthPercent) && weightStrengthPercent > 0;
            bool hasTotalMass = double.TryParse(txtTotalMass.Text, out double totalMassKilograms) && totalMassKilograms > 0;

            if (!hasWeightStrength || !hasTotalMass)
            {
                txtTotalQ.Clear();
                TryCalculateChargeEnergyPerDelay();
                return;
            }

            double energyCalPerGram = (weightStrengthPercent / 100d) * 880d;
            double energyMegajoulesPerKilogram = energyCalPerGram * 0.004184d;
            double totalEnergyMegajoules = energyMegajoulesPerKilogram * totalMassKilograms;

            txtTotalQ.Text = totalEnergyMegajoules.ToString("F2");
            TryCalculateChargeEnergyPerDelay();
        }

        private void WirePpvAndStressCalculationEvents()
        {
            if (txtDistance != null)
            {
                txtDistance.EditValueChanged -= txtDistance_TextChanged;
                txtDistance.EditValueChanged += txtDistance_TextChanged;
            }

            if (txtChargePerDelay != null)
            {
                txtChargePerDelay.EditValueChanged -= txtChargePerDelay_TextChanged;
                txtChargePerDelay.EditValueChanged += txtChargePerDelay_TextChanged;
            }

            if (txtDetonationVelocity != null)
            {
                txtDetonationVelocity.EditValueChanged -= txtDetonationVelocity_TextChanged;
                txtDetonationVelocity.EditValueChanged += txtDetonationVelocity_TextChanged;
            }

            if (txtWeightStrength != null)
            {
                txtWeightStrength.EditValueChanged -= txtWeightStrength_TextChanged;
                txtWeightStrength.EditValueChanged += txtWeightStrength_TextChanged;
            }

            if (txtExplosiveDensity != null)
            {
                txtExplosiveDensity.EditValueChanged -= txtExplosiveDensity_TextChanged;
                txtExplosiveDensity.EditValueChanged += txtExplosiveDensity_TextChanged;
            }

            if (txtTotalMass != null)
            {
                txtTotalMass.EditValueChanged -= txtTotalMass_TextChanged;
                txtTotalMass.EditValueChanged += txtTotalMass_TextChanged;
            }

            if (txtKIntercept != null)
            {
                txtKIntercept.EditValueChanged -= txtKIntercept_TextChanged;
                txtKIntercept.EditValueChanged += txtKIntercept_TextChanged;
            }

            if (txtmSlope != null)
            {
                txtmSlope.EditValueChanged -= txtmSlope_TextChanged;
                txtmSlope.EditValueChanged += txtmSlope_TextChanged;
            }

            if (txtGeologyDensity != null)
            {
                txtGeologyDensity.EditValueChanged -= txtGeologyDensity_TextChanged;
                txtGeologyDensity.EditValueChanged += txtGeologyDensity_TextChanged;
            }

            if (txtVelocityDensity != null)
            {
                txtVelocityDensity.EditValueChanged -= txtVelocityDensity_TextChanged;
                txtVelocityDensity.EditValueChanged += txtVelocityDensity_TextChanged;
            }

            if (txtPWaveVelocity != null)
            {
                txtPWaveVelocity.EditValueChanged -= txtPWaveVelocity_TextChanged;
                txtPWaveVelocity.EditValueChanged += txtPWaveVelocity_TextChanged;
            }

            if (txtDynamicPWaveVelocity != null)
            {
                txtDynamicPWaveVelocity.EditValueChanged -= txtDynamicPWaveVelocity_TextChanged;
                txtDynamicPWaveVelocity.EditValueChanged += txtDynamicPWaveVelocity_TextChanged;
            }

            if (txtPredictedPPV != null)
            {
                txtPredictedPPV.EditValueChanged -= txtPredictedPPV_TextChanged;
                txtPredictedPPV.EditValueChanged += txtPredictedPPV_TextChanged;
            }
        }

        private void TryCalculatePredictedPpv()
        {
            bool hasKIntercept = TryGetSelectedKInterceptValue(out double kIntercept) && kIntercept > 0;
            bool hasMSlope = double.TryParse(txtmSlope.Text, out double mSlope);
            bool hasDistance = double.TryParse(txtDistance.Text, out double distance) && distance > 0;
            bool hasChargePerDelay = double.TryParse(txtChargePerDelay.Text, out double chargePerDelay) && chargePerDelay > 0;

            TryCalculateScaledDistance();
            TryCalculateScaledTime();
            TryCalculateChargeEnergyPerDelay();

            if (!hasKIntercept || !hasMSlope || !hasDistance || !hasChargePerDelay)
            {
                txtPredictedPPV.Clear();
                TryCalculateStressMpa();
                return;
            }

            double attenuationExponent = -Math.Abs(mSlope);
            if (attenuationExponent == 0)
            {
                txtPredictedPPV.Clear();
                TryCalculateStressMpa();
                return;
            }

            double scaledDistance = distance / Math.Sqrt(chargePerDelay);
            if (scaledDistance <= 0)
            {
                txtPredictedPPV.Clear();
                TryCalculateStressMpa();
                return;
            }

            double predictedPpv = kIntercept * Math.Pow(scaledDistance, attenuationExponent);
            if (double.IsNaN(predictedPpv) || double.IsInfinity(predictedPpv) || predictedPpv <= 0)
            {
                txtPredictedPPV.Clear();
                TryCalculateStressMpa();
                return;
            }

            txtPredictedPPV.Text = predictedPpv.ToString("F2");
            TryCalculateStressMpa();
        }

        private void TryCalculateScaledDistance()
        {
            bool hasDistance = double.TryParse(txtDistance?.Text, out double distance) && distance > 0;
            bool hasChargePerDelay = double.TryParse(txtChargePerDelay?.Text, out double chargePerDelay) && chargePerDelay > 0;

            if (!hasDistance || !hasChargePerDelay)
            {
                txtScaledDistance?.Clear();
                return;
            }

            double scaledDistance = distance / Math.Sqrt(chargePerDelay);
            if (double.IsNaN(scaledDistance) || double.IsInfinity(scaledDistance) || scaledDistance <= 0)
            {
                txtScaledDistance?.Clear();
                return;
            }

            txtScaledDistance.Text = scaledDistance.ToString("F2");
        }

        private void TryCalculateScaledTime()
        {
            TryCalculateChargeEnergyPerDelay();

            bool hasDistance = double.TryParse(txtDistance?.Text, out double distance) && distance > 0;

            bool hasPWaveVelocity = double.TryParse(txtPWaveVelocity?.Text, out double pWaveVelocity) && pWaveVelocity > 0;
            if (!hasPWaveVelocity)
            {
                hasPWaveVelocity = double.TryParse(txtDynamicPWaveVelocity?.Text, out pWaveVelocity) && pWaveVelocity > 0;
            }

            bool hasChargeEnergyPerDelay = double.TryParse(txtChargeEnergyPerDelay?.Text, out double chargeEnergyMegajoules) && chargeEnergyMegajoules > 0;

            if (!hasDistance || !hasPWaveVelocity || !hasChargeEnergyPerDelay)
            {
                txtScaledTime?.Clear();
                return;
            }

            double scaledTimeSeconds = distance / (pWaveVelocity * Math.Sqrt(chargeEnergyMegajoules));
            if (double.IsNaN(scaledTimeSeconds) || double.IsInfinity(scaledTimeSeconds) || scaledTimeSeconds <= 0)
            {
                txtScaledTime?.Clear();
                return;
            }

            double scaledTimeMicroseconds = scaledTimeSeconds * 1_000_000d;
            txtScaledTime.Text = scaledTimeMicroseconds.ToString("F2");
        }

        private void TryCalculateChargeEnergyPerDelay()
        {
            bool hasWeightStrength = double.TryParse(txtWeightStrength?.Text, out double weightStrengthPercent) && weightStrengthPercent > 0;
            bool hasChargePerDelay = double.TryParse(txtChargePerDelay?.Text, out double chargePerDelay) && chargePerDelay > 0;

            if (!hasWeightStrength || !hasChargePerDelay)
            {
                txtChargeEnergyPerDelay?.Clear();
                return;
            }

            double energyCalPerGram = (weightStrengthPercent / 100d) * 880d;
            double energyMegajoulesPerKilogram = energyCalPerGram * 0.004184d;
            double chargeEnergyPerDelay = energyMegajoulesPerKilogram * chargePerDelay;

            if (double.IsNaN(chargeEnergyPerDelay) || double.IsInfinity(chargeEnergyPerDelay) || chargeEnergyPerDelay <= 0)
            {
                txtChargeEnergyPerDelay?.Clear();
                return;
            }

            txtChargeEnergyPerDelay.Text = chargeEnergyPerDelay.ToString("F2");
        }

        private void TryCalculateStressMpa()
        {
            TryCalculateStressBoreholePressure();

            bool hasRockDensity = double.TryParse(txtGeologyDensity.Text, out double rockDensity) && rockDensity > 0;

            bool hasPWaveVelocity = double.TryParse(txtPWaveVelocity.Text, out double pWaveVelocity) && pWaveVelocity > 0;
            if (!hasPWaveVelocity)
            {
                hasPWaveVelocity = double.TryParse(txtDynamicPWaveVelocity.Text, out pWaveVelocity) && pWaveVelocity > 0;
            }

            bool hasPredictedPpv = double.TryParse(txtPredictedPPV.Text, out double predictedPpvMmPerSecond) && predictedPpvMmPerSecond > 0;

            if (!hasRockDensity || !hasPWaveVelocity || !hasPredictedPpv)
            {
                txtStressMPa.Clear();
                return;
            }

            double predictedPpvMetersPerSecond = predictedPpvMmPerSecond / 1000d;
            double stressPa = rockDensity * pWaveVelocity * predictedPpvMetersPerSecond;
            double stressMpa = stressPa / 1_000_000d;
            if (double.IsNaN(stressMpa) || double.IsInfinity(stressMpa) || stressMpa < 0)
            {
                txtStressMPa.Clear();
                return;
            }

            txtStressMPa.Text = stressMpa.ToString("F2");
        }

        private void TryCalculateStressBoreholePressure()
        {
            if (txtStressBoreholePressure == null)
                return;

            bool hasDetonationPressure = double.TryParse(txtDetonationPressure?.Text, out double detonationPressureGPa) && detonationPressureGPa > 0;
            bool hasDiameter = double.TryParse(txtDiameter?.Text, out double diameterMillimeters) && diameterMillimeters > 0;
            bool hasDistance = double.TryParse(txtDistance?.Text, out double distanceMeters) && distanceMeters > 0;

            if (!hasDetonationPressure || !hasDiameter || !hasDistance)
            {
                boreholeRadiusWarningActive = false;
                txtStressBoreholePressure.Clear();
                txtGasPressureSetDistance?.Clear();
                return;
            }

            double boreholeRadiusMeters = diameterMillimeters / 2000d;
            if (boreholeRadiusMeters <= 0)
            {
                boreholeRadiusWarningActive = false;
                txtStressBoreholePressure.Clear();
                txtGasPressureSetDistance?.Clear();
                return;
            }

            if (distanceMeters < boreholeRadiusMeters)
            {
                if (!isLoadingRecord && !boreholeRadiusWarningActive)
                {
                    boreholeRadiusWarningActive = true;
                    MessageBox.Show(
                        $"The set distance ({distanceMeters:F2} m) is less than the borehole radius ({boreholeRadiusMeters:F3} m).\n\n" +
                        "The borehole radius will be used as the effective radius for this calculation.",
                        "Distance Below Borehole Radius",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            else
            {
                boreholeRadiusWarningActive = false;
            }

            double effectiveRadiusMeters = Math.Max(distanceMeters, boreholeRadiusMeters);
            double pressureAttenuation = Math.Pow(boreholeRadiusMeters / effectiveRadiusMeters, 2d);
            double detonationPressureMpa = detonationPressureGPa * 1000d;
            double boreholeStressMpa = detonationPressureMpa * pressureAttenuation;
            double gasPressureAtSetDistanceMpa = detonationPressureMpa * 0.3d * pressureAttenuation;

            if (double.IsNaN(boreholeStressMpa) || double.IsInfinity(boreholeStressMpa) || boreholeStressMpa < 0)
            {
                txtStressBoreholePressure.Clear();
                txtGasPressureSetDistance?.Clear();
                return;
            }

            if (double.IsNaN(gasPressureAtSetDistanceMpa) || double.IsInfinity(gasPressureAtSetDistanceMpa) || gasPressureAtSetDistanceMpa < 0)
            {
                txtGasPressureSetDistance?.Clear();
                txtStressBoreholePressure.Text = boreholeStressMpa.ToString("F2");
                return;
            }

            txtStressBoreholePressure.Text = boreholeStressMpa.ToString("F2");
            txtGasPressureSetDistance.Text = gasPressureAtSetDistanceMpa.ToString("F2");
        }

        /// <summary>
        /// Attempts to calculate Dynamic Tensile Strength when all required parameters are available.
        /// Requires: Static Tensile, Poisson's Ratio, Fracture Index
        /// </summary>
        private void TryCalculateDynamicTensileStrength()
        {
            // Check if all required parameters are available
            bool hasStaticTensile = double.TryParse(txtStaticTensile.Text, out double staticTensile) && staticTensile > 0;
            bool hasPoissonsRatio = double.TryParse(txtDynamicPoissonsRatio.Text, out double poissonsRatio) && poissonsRatio > 0;
            bool hasFractureIndex = double.TryParse(txtFractureIndex.Text, out double fractureIndex) && fractureIndex > 0;

            if (hasStaticTensile && hasPoissonsRatio && hasFractureIndex)
            {
                try
                {
                    double dynamicTensile = ComputeDynamicTensileStrength(
                        staticTensile,
                        poissonsRatio,
                        fractureIndex);

                    txtDynamicTensile.Text = dynamicTensile.ToString("F2");
                }
                catch (Exception)
                {
                    txtDynamicTensile.Clear();
                }
            }
            else
            {
                txtDynamicTensile.Clear();
            }
        }

        /// <summary>
        /// Attempts to calculate Dynamic Compressive Strength when all required parameters are available.
        /// Requires: Static Compressive, Dynamic Poisson's Ratio, Fracture Index
        /// </summary>
        private void TryCalculateDynamicCompressiveStrength()
        {
            // Check if all required parameters are available
            bool hasStaticCompressive = double.TryParse(txtStaticCompressive.Text, out double staticCompressive) && staticCompressive > 0;
            bool hasDynamicPoissonsRatio = double.TryParse(txtDynamicPoissonsRatio.Text, out double dynamicPoissonsRatio) && dynamicPoissonsRatio > 0;
            bool hasFractureIndex = double.TryParse(txtFractureIndex.Text, out double fractureIndex) && fractureIndex > 0;

            if (hasStaticCompressive && hasDynamicPoissonsRatio && hasFractureIndex)
            {
                try
                {
                    double dynamicCompressive = ComputeDynamicCompressiveStrength(
                        staticCompressive,
                        dynamicPoissonsRatio,
                        fractureIndex);

                    txtDynamicCompressive.Text = dynamicCompressive.ToString("F2");
                }
                catch (Exception)
                {
                    txtDynamicCompressive.Clear();
                }
            }
            else
            {
                txtDynamicCompressive.Clear();
            }
        }

        /// <summary>
        /// Attempts to calculate In-Situ Dynamic Tensile Strength when all required parameters are available.
        /// Requires: Static Tensile, Fracture Index, Poisson's Ratio, JRC, RMR, RQD, Young's Modulus, Bulk Modulus
        /// </summary>
        private void TryCalculateInSituDynamicTensileStrength()
        {
            // Check if all required parameters are available
            bool hasStaticTensile = double.TryParse(txtStaticTensile.Text, out double staticTensile) && staticTensile > 0;
            bool hasDynamicTensile = double.TryParse(txtDynamicTensile.Text, out double dynamicTensile) && dynamicTensile > 0;
            bool hasFractureIndex = double.TryParse(txtFractureIndex.Text, out double fractureIndex) && fractureIndex > 0;
            bool hasPoissonsRatio = double.TryParse(txtDynamicPoissonsRatio.Text, out double poissonsRatio) && poissonsRatio > 0;
            bool hasJRC = double.TryParse(txtJRC.Text, out double jrcValue) && jrcValue >= 0;
            bool hasRMR = double.TryParse(txtRMR.Text, out double rmrValue) && rmrValue >= 0;
            bool hasRQD = double.TryParse(txtRQD.Text, out double rqdValue) && rqdValue >= 0;
            bool hasYoungsModulus = double.TryParse(txtDynamicYoungsModulus.Text, out double youngsModulus) && youngsModulus > 0;
            bool hasBulkModulus = double.TryParse(txtDynamicBulkModulus.Text, out double bulkModulus) && bulkModulus > 0;

            // Clear the field if we don't have the minimum required parameters
            if (!hasFractureIndex || !hasPoissonsRatio || !hasYoungsModulus || !hasBulkModulus)
            {
                txtInSituTensile.Clear();
                return;
            }

            // Use default values for optional rock mass parameters if not provided
            if (!hasJRC) jrcValue = 10.0;  // Default medium joint roughness
            if (!hasRMR) rmrValue = 50.0;  // Default fair rock mass
            if (!hasRQD) rqdValue = 50.0;  // Default fair rock quality

            // Use static tensile if available, otherwise estimate from dynamic tensile
            double tensileStrength = staticTensile;
            if (!hasStaticTensile && hasDynamicTensile)
            {
                // Approximate reverse calculation: Static ≈ Dynamic × √(DF_PP + DF_PT) / e^(1-ν)
                double decayFactorPP = ComputeDecayFactorPP(poissonsRatio);
                double decayFactorPT = ComputeDecayFactorPT(fractureIndex);
                tensileStrength = dynamicTensile * Math.Sqrt(decayFactorPP + decayFactorPT) / Math.Pow(Math.E, 1.0 - poissonsRatio);
            }

            // If we have tensile strength (static or estimated from dynamic), calculate in-situ tensile
            if (hasStaticTensile || hasDynamicTensile)
            {
                try
                {
                    // Calculate Break Rate and Elasticity Index
                    double breakRate = ComputeBreakRate(fractureIndex, poissonsRatio);
                    double elasticityIndex = ComputeElasticityIndex(youngsModulus, bulkModulus);

                    double inSituTensile = ComputeInSituDynamicTensileStrength(
                        tensileStrength,
                        fractureIndex,
                        poissonsRatio,
                        jrcValue,
                        rmrValue,
                        rqdValue,
                        breakRate,
                        elasticityIndex);

                    txtInSituTensile.Text = inSituTensile.ToString("F2");
                }
                catch (Exception)
                {
                    txtInSituTensile.Clear();
                }
            }
            else
            {
                txtInSituTensile.Clear();
            }
        }

        /// <summary>
        /// Attempts to calculate In-Situ Dynamic Compressive Strength when all required parameters are available.
        /// Requires: Static Compressive, Fracture Index, Poisson's Ratio, JRC, RMR, RQD, Young's Modulus, Bulk Modulus
        /// </summary>
        private void TryCalculateInSituDynamicCompressiveStrength()
        {
            // Check if all required parameters are available
            bool hasStaticCompressive = double.TryParse(txtStaticCompressive.Text, out double staticCompressive) && staticCompressive > 0;
            bool hasDynamicCompressive = double.TryParse(txtDynamicCompressive.Text, out double dynamicCompressive) && dynamicCompressive > 0;
            bool hasFractureIndex = double.TryParse(txtFractureIndex.Text, out double fractureIndex) && fractureIndex > 0;
            bool hasPoissonsRatio = double.TryParse(txtDynamicPoissonsRatio.Text, out double poissonsRatio) && poissonsRatio > 0;
            bool hasJRC = double.TryParse(txtJRC.Text, out double jrcValue) && jrcValue >= 0;
            bool hasRMR = double.TryParse(txtRMR.Text, out double rmrValue) && rmrValue >= 0;
            bool hasRQD = double.TryParse(txtRQD.Text, out double rqdValue) && rqdValue >= 0;
            bool hasYoungsModulus = double.TryParse(txtDynamicYoungsModulus.Text, out double youngsModulus) && youngsModulus > 0;
            bool hasBulkModulus = double.TryParse(txtDynamicBulkModulus.Text, out double bulkModulus) && bulkModulus > 0;

            // Clear the field if we don't have the minimum required parameters
            if (!hasFractureIndex || !hasPoissonsRatio || !hasYoungsModulus || !hasBulkModulus)
            {
                txtInSituCompressive.Clear();
                return;
            }

            // Use default values for optional rock mass parameters if not provided
            if (!hasJRC) jrcValue = 10.0;  // Default medium joint roughness
            if (!hasRMR) rmrValue = 50.0;  // Default fair rock mass
            if (!hasRQD) rqdValue = 50.0;  // Default fair rock quality

            // Use static compressive if available, otherwise estimate from dynamic compressive
            double compressiveStrength = staticCompressive;
            if (!hasStaticCompressive && hasDynamicCompressive)
            {
                // Approximate reverse calculation: Static ≈ Dynamic × √(DF_PP + DF_PT) / e^(1-ν)
                double decayFactorPP = ComputeDecayFactorPP(poissonsRatio);
                double decayFactorPT = ComputeDecayFactorPT(fractureIndex);
                compressiveStrength = dynamicCompressive * Math.Sqrt(decayFactorPP + decayFactorPT) / Math.Pow(Math.E, 1.0 - poissonsRatio);
            }

            // If we have compressive strength (static or estimated from dynamic), calculate in-situ compressive
            if (hasStaticCompressive || hasDynamicCompressive)
            {
                try
                {
                    // Calculate Break Rate and Elasticity Index
                    double breakRate = ComputeBreakRate(fractureIndex, poissonsRatio);
                    double elasticityIndex = ComputeElasticityIndex(youngsModulus, bulkModulus);

                    double inSituCompressive = ComputeInSituDynamicCompressiveStrength(
                        compressiveStrength,
                        fractureIndex,
                        poissonsRatio,
                        jrcValue,
                        rmrValue,
                        rqdValue,
                        breakRate,
                        elasticityIndex);

                    txtInSituCompressive.Text = inSituCompressive.ToString("F2");
                }
                catch (Exception)
                {
                    txtInSituCompressive.Clear();
                }
            }
            else
            {
                txtInSituCompressive.Clear();
            }
        }



        private void GetInputValidationRanges(
            out double youngsMin,
            out double youngsMax,
            out double poissonMin,
            out double poissonMax,
            out double densityMin,
            out double densityMax,
            out string rangeLabel)
        {
            // Keep hard validation anchored to global limits so a selected rock/ore
            // cannot collapse allowed input to unrealistically narrow windows.
            youngsMin = 10d;
            youngsMax = 500d;
            poissonMin = 0.04d;
            poissonMax = 0.50d;
            densityMin = 1500d;
            densityMax = 10500d;
            rangeLabel = "general rock/ore limits";

            NormalizeValidationRange(ref youngsMin, ref youngsMax, 10d, 500d);
            NormalizeValidationRange(ref poissonMin, ref poissonMax, 0.04d, 0.50d);
            NormalizeValidationRange(ref densityMin, ref densityMax, 1500d, 10500d);
        }

        private void GetVelocityInputValidationRanges(
            out double pWaveMin,
            out double pWaveMax,
            out double sWaveMin,
            out double sWaveMax,
            out double densityMin,
            out double densityMax,
            out string rangeLabel)
        {
            // Keep hard validation anchored to global limits so a selected rock/ore
            // cannot collapse allowed velocity/density inputs to narrow windows.
            pWaveMin = 2000d;
            pWaveMax = 7300d;
            sWaveMin = 1000d;
            sWaveMax = 5000d;
            densityMin = 1500d;
            densityMax = 10500d;
            rangeLabel = "general rock/ore limits";

            NormalizeValidationRange(ref pWaveMin, ref pWaveMax, 2000d, 7300d);
            NormalizeValidationRange(ref sWaveMin, ref sWaveMax, 1000d, 5000d);
            NormalizeValidationRange(ref densityMin, ref densityMax, 1500d, 10500d);
        }

        private static bool TryGetRockSpecificInputRanges(
            RockPropertyData rock,
            out double youngsMin,
            out double youngsMax,
            out double poissonMin,
            out double poissonMax,
            out double densityMin,
            out double densityMax)
        {
            youngsMin = 0d;
            youngsMax = 0d;
            poissonMin = 0d;
            poissonMax = 0d;
            densityMin = 0d;
            densityMax = 0d;

            if (rock?.PWaveVelocity == null || rock.SWaveVelocity == null || rock.Density == null)
                return false;

            densityMin = Math.Min(rock.Density.Min, rock.Density.Max);
            densityMax = Math.Max(rock.Density.Min, rock.Density.Max);
            if (densityMin <= 0 || densityMax <= 0)
                return false;

            double[] vpValues = { rock.PWaveVelocity.Min, rock.PWaveVelocity.Max };
            double[] vsValues = { rock.SWaveVelocity.Min, rock.SWaveVelocity.Max };
            double[] densityValues = { densityMin, densityMax };

            List<double> poissonValues = new List<double>();
            List<double> youngsValues = new List<double>();

            foreach (double vp in vpValues)
            {
                foreach (double vs in vsValues)
                {
                    if (TryCalculatePoissonsRatioFromWaveVelocities(vp, vs, out double poisson))
                    {
                        poissonValues.Add(poisson);
                    }

                    foreach (double density in densityValues)
                    {
                        if (TryCalculateYoungsModulusFromWaveVelocities(vp, vs, density, out double youngs))
                        {
                            youngsValues.Add(youngs);
                        }
                    }
                }
            }

            if (poissonValues.Count == 0 || youngsValues.Count == 0)
                return false;

            poissonMin = poissonValues.Min();
            poissonMax = poissonValues.Max();
            youngsMin = youngsValues.Min();
            youngsMax = youngsValues.Max();

            return youngsMin > 0 && youngsMax > 0 && poissonMin >= 0 && poissonMax <= 0.5;
        }

        private static bool TryCalculatePoissonsRatioFromWaveVelocities(double vp, double vs, out double poissonsRatio)
        {
            poissonsRatio = 0d;
            if (vp <= 0 || vs <= 0 || vp <= vs)
                return false;

            double vp2 = vp * vp;
            double vs2 = vs * vs;
            double denominator = 2d * (vp2 - vs2);
            if (Math.Abs(denominator) < 1e-9)
                return false;

            poissonsRatio = (vp2 - (2d * vs2)) / denominator;
            return !double.IsNaN(poissonsRatio)
                && !double.IsInfinity(poissonsRatio)
                && poissonsRatio >= 0d
                && poissonsRatio <= 0.5d;
        }

        private static bool TryCalculateYoungsModulusFromWaveVelocities(double vp, double vs, double density, out double youngsModulusGPa)
        {
            youngsModulusGPa = 0d;
            if (density <= 0 || vp <= 0 || vs <= 0 || vp <= vs)
                return false;

            double vp2 = vp * vp;
            double vs2 = vs * vs;
            double denominator = vp2 - vs2;
            if (Math.Abs(denominator) < 1e-9)
                return false;

            double numerator = density * vs2 * (3d * vp2 - (4d * vs2));
            double youngsPa = numerator / denominator;
            if (youngsPa <= 0 || double.IsNaN(youngsPa) || double.IsInfinity(youngsPa))
                return false;

            youngsModulusGPa = youngsPa / 1e9;
            return youngsModulusGPa > 0;
        }

        // NOTE: TryCalculateDynamicStrengths() method has been REMOVED
        // Dynamic Tensile is ONLY calculated in txtStaticTensile_TextChanged
        // Dynamic Compressive is ONLY calculated in txtStaticCompressive_TextChanged
        // This prevents unwanted cross-calculations between strength types

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                ShowProgressBar();
                SetProgress(10);
                // Clear previous results
                resultsData.Clear();

                // Get input values
                if (!double.TryParse(txtYoungsModulus.Text, out double youngsModulusGPa))
                {
                    MessageBox.Show("Please enter a valid numeric value for Young's Modulus.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    RestorePreviousInputValue(txtYoungsModulus);
                    txtYoungsModulus.Focus();
                    return;
                }

                if (!double.TryParse(txtPoissonsRatio.Text, out double poissonsRatio))
                {
                    MessageBox.Show("Please enter a valid numeric value for Poisson's Ratio.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    RestorePreviousInputValue(txtPoissonsRatio);
                    txtPoissonsRatio.Focus();
                    return;
                }

                if (!double.TryParse(txtDensity.Text, out double density))
                {
                    MessageBox.Show("Please enter a valid numeric value for Density.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    RestorePreviousInputValue(txtDensity);
                    txtDensity.Focus();
                    return;
                }

                double distance = GetDistanceOrDefault(applyToTextBox: true);

                // Validate ranges (rock/ore-specific when available; otherwise global).
                GetInputValidationRanges(
                    out double youngsMin,
                    out double youngsMax,
                    out double poissonMin,
                    out double poissonMax,
                    out double densityMin,
                    out double densityMax,
                    out string rangeLabel);

                bool usedGeneralRange = false;
                usedGeneralRange |= NormalizeValidationRange(ref youngsMin, ref youngsMax, 10d, 500d);
                usedGeneralRange |= NormalizeValidationRange(ref poissonMin, ref poissonMax, 0.04d, 0.50d);
                usedGeneralRange |= NormalizeValidationRange(ref densityMin, ref densityMax, 1500d, 10500d);
                if (usedGeneralRange)
                {
                    rangeLabel = "general rock/ore limits";
                }

                if (youngsModulusGPa < youngsMin || youngsModulusGPa > youngsMax)
                {
                    MessageBox.Show(
                        $"Young's Modulus is out of range for {rangeLabel}.\n\nAllowed range: {youngsMin:F2} to {youngsMax:F2} GPa.",
                        "Validation Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    RestorePreviousInputValue(txtYoungsModulus);
                    txtYoungsModulus.Focus();
                    return;
                }

                if (poissonsRatio < poissonMin || poissonsRatio > poissonMax)
                {
                    MessageBox.Show(
                        $"Poisson's Ratio is out of range for {rangeLabel}.\n\nAllowed range: {poissonMin:F3} to {poissonMax:F3}.",
                        "Validation Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    RestorePreviousInputValue(txtPoissonsRatio);
                    txtPoissonsRatio.Focus();
                    return;
                }

                if (density < densityMin || density > densityMax)
                {
                    MessageBox.Show(
                        $"Density is out of range for {rangeLabel}.\n\nAllowed range: {densityMin:F2} to {densityMax:F2} kg/m³.",
                        "Validation Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    RestorePreviousInputValue(txtDensity);
                    txtDensity.Focus();
                    return;
                }

                SetProgress(35);

                // Convert GPa to Pa for velocity calculations only (1 GPa = 1e9 Pa)
                double youngsModulusPa = youngsModulusGPa * 1e9;

                // Calculate S-wave velocity (Vs) from Young's modulus and Poisson's ratio
                // Vs = sqrt(E / (2 * ρ * (1 + ν)))
                double vs = Math.Sqrt(youngsModulusPa / (2 * density * (1 + poissonsRatio)));

                // Calculate P-wave velocity (Vp) from Young's modulus and Poisson's ratio
                // Vp = sqrt(E * (1 - ν) / (ρ * (1 + ν) * (1 - 2ν)))
                double vp = Math.Sqrt(youngsModulusPa * (1 - poissonsRatio) / (density * (1 + poissonsRatio) * (1 - 2 * poissonsRatio)));

                // Validate calculated wave velocities
                if (vp < 2000 || vp > 7300)
                {
                    MessageBox.Show($"Calculated P-wave velocity ({vp:F2} m/s) is outside the expected range (2000-7300 m/s).\n\nPlease check your input values.", "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                if (vs < 1000 || vs > 5500)
                {
                    MessageBox.Show($"Calculated S-wave velocity ({vs:F2} m/s) is outside the expected range (1000-5500 m/s).\n\nPlease check your input values.", "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                // Propagate calculated velocities to the velocity input section
                txtPWaveVelocity.Text = vp.ToString("F2");
                txtSWaveVelocity.Text = vs.ToString("F2");
                txtVelocityDensity.Text = density.ToString("F2");

                // Calculate bulk modulus from Young's modulus and Poisson's ratio (in GPa)
                double bulkModulusGPa = youngsModulusGPa / (3 * (1 - 2 * poissonsRatio));

                // Calculate shear modulus from Young's modulus and Poisson's ratio (in GPa)
                double shearModulusGPa = youngsModulusGPa / (2 * (1 + poissonsRatio));

                // Propagate values to Dynamic Characteristics groupbox
                txtDynamicYoungsModulus.Text = youngsModulusGPa.ToString("F2");
                txtDynamicPoissonsRatio.Text = poissonsRatio.ToString("F2");
                txtDynamicBulkModulus.Text = bulkModulusGPa.ToString("F2");
                txtDynamicShearModulus.Text = shearModulusGPa.ToString("F2");
                txtDynamicPWaveVelocity.Text = vp.ToString("F2");
                txtDynamicSWaveVelocity.Text = vs.ToString("F2");
                TryCalculateImpedanceValue();

                // Calculate Fracture Index
                double fractureIndex = ComputeFractureIndex(youngsModulusGPa, bulkModulusGPa, poissonsRatio);
                txtFractureIndex.Text = fractureIndex.ToString("F2");

                // Trigger local strength calculations now that dynamic characteristics are known.
                TryCalculateDynamicTensileStrength();
                TryCalculateDynamicCompressiveStrength();

                SetProgress(70);

                // Trigger In-Situ strength calculations if all required inputs are available
                TryCalculateInSituDynamicTensileStrength();
                TryCalculateInSituDynamicCompressiveStrength();

                SetProgress(85);

                // Calculate Lamé's first parameter (λ) (in GPa)
                double lameFirstParameterGPa = youngsModulusGPa * poissonsRatio / ((1 + poissonsRatio) * (1 - 2 * poissonsRatio));

                // Calculate P-wave modulus (M = λ + 2μ = K + 4/3μ) (in GPa)
                double pWaveModulusGPa = lameFirstParameterGPa + 2 * shearModulusGPa;

                SetProgress(90);

                // Display results with bold black headers
                AddHeaderRow("DYNAMIC TEST RESULTS", Color.Black, 10F);
                AddHeaderRow("Input Parameters:", Color.Black);
                AddDataRow("  Young's Modulus:", $"{youngsModulusGPa:F2}", "GPa");
                AddDataRow("  Poisson's Ratio:", $"{poissonsRatio:F4}", "");
                AddDataRow("  Density:", $"{density:F2}", "kg/m³");

                AddHeaderRow("Calculated Moduli:", Color.Black);
                AddDataRow("  Bulk Modulus:", $"{bulkModulusGPa:F2}", "GPa");
                AddDataRow("  Shear Modulus:", $"{shearModulusGPa:F2}", "GPa");

                AddHeaderRow("Stiffness Properties:", Color.Black);
                AddDataRow("  Bulk Stiffness (K):", $"{bulkModulusGPa:F2}", "GPa");
                AddDataRow("  Shear Stiffness (G):", $"{shearModulusGPa:F2}", "GPa");
                AddDataRow("  Lamé's First Parameter (λ):", $"{lameFirstParameterGPa:F2}", "GPa");
                AddDataRow("  P-Wave Modulus (M):", $"{pWaveModulusGPa:F2}", "GPa");
                AddDataRow("  Young's Modulus (E):", $"{youngsModulusGPa:F2}", "GPa");

                AddHeaderRow("Wave Velocities:", Color.Black);
                AddDataRow("  P-Wave Velocity (Vp):", $"{vp:F2}", "m/s");
                AddDataRow("  S-Wave Velocity (Vs):", $"{vs:F2}", "m/s");
                AddDataRow("  Vp/Vs Ratio:", $"{(vp / vs):F3}", "");
                AddDataRow("  Fracture Index:", $"{fractureIndex:F4}", "");

                // Calculate travel times if distance is provided
                if (distance > 0)
                {
                    // Calculate single trip and round trip times for P-wave
                    double pWaveSingleTrip = distance / vp;
                    double pWaveRoundTrip = (2 * distance) / vp;

                    // Calculate single trip and round trip times for S-wave
                    double sWaveSingleTrip = distance / vs;
                    double sWaveRoundTrip = (2 * distance) / vs;

                    AddHeaderRow("Travel Times:", Color.Black);
                    AddDataRow("  Distance:", $"{distance:F2}", "m");
                    AddDataRow("  P-Wave Single Trip:", $"{pWaveSingleTrip:F6}", "seconds");
                    AddDataRow("  P-Wave Round Trip:", $"{pWaveRoundTrip:F6}", "seconds");
                    AddDataRow("  S-Wave Single Trip:", $"{sWaveSingleTrip:F6}", "seconds");
                    AddDataRow("  S-Wave Round Trip:", $"{sWaveRoundTrip:F6}", "seconds");
                }

                PopulateResultsGridWithAllParameters();

                SetProgress(100);
                HideProgressBar();

                // Set focus to Rock/Ore Name textbox
                txtRockName.Focus();
            }
            catch (FormatException)
            {
                HideProgressBar();
                MessageBox.Show("Please enter valid numeric values for all fields.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtYoungsModulus.Clear();
                txtPoissonsRatio.Clear();
                txtDensity.Clear();
            }
            catch (Exception ex)
            {
                HideProgressBar();
                MessageBox.Show($"Error: {ex.Message}", "Calculation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtYoungsModulus.Clear();
                txtPoissonsRatio.Clear();
                txtDensity.Clear();
            }
            finally
            {
                HideProgressBar();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Do you want to clear all calculation and geology fields?\n\n" +
                "This will clear:\n" +
                "• Geology and Structure (Density, RMR, RQD, JRC, etc.)\n" +
                "• Calculate Wave Velocities section\n" +
                "• Calculate Modulus from Wave Velocities section\n" +
                "• Dynamic Characteristics\n" +
                "• Local Strengths\n" +
                "• Results\n\n" +
                "Rock/Ore Information will be preserved.",
                "Confirm Clear",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                ShowProgressBar();
                try
                {
                    SetProgress(10);
                    System.Diagnostics.Debug.WriteLine("=== btnClear - Clearing specified groupboxes ===");

                    // Geology and Structure (grpGeology)
                    txtGeologyDensity.Clear();
                    txtRMR.Clear();
                    txtRQD.Clear();
                    txtSpecificVolume.Clear();
                    txtJRC.Clear();
                    txtWeightStrength.Clear();
                    txtExplosiveName.Clear();
                    txtExplosiveDensity.Clear();
                    txtDiameter.Clear();
                    txtLength.Clear();
                    txtLDRatio.Clear();
                    txtTotalQ.Clear();
                    txtTotalMass.Clear();
                    txtDetonationVelocity.Clear();
                    txtDetonationPressure.Clear();
                    txtGasPressure.Clear();
                    txtImpedanceValueEnergy.Clear();
                    txtKIntercept.Clear();
                    txtmSlope.Clear();

                    SetProgress(40);

                    // Calculate Wave Velocities (grpInput)
                    txtYoungsModulus.Clear();
                    txtPoissonsRatio.Clear();
                    txtDensity.Clear();
                    txtDistance.Text = "1.00";

                    // Calculate Modulus from Wave Velocities (grpVelocityInput)
                    txtPWaveVelocity.Clear();
                    txtSWaveVelocity.Clear();
                    txtVelocityDensity.Clear();

                    // Dynamic Characteristics
                    txtDynamicYoungsModulus.Clear();
                    txtDynamicBulkModulus.Clear();
                    txtDynamicShearModulus.Clear();
                    txtDynamicPoissonsRatio.Clear();
                    txtFractureIndex.Clear();
                    txtDynamicPWaveVelocity.Clear();
                    txtDynamicSWaveVelocity.Clear();
                    txtImpedanceValue.Clear();
                    txtImpedanceValueEnergy.Clear();
                    txtPredictedPPV.Clear();
                    txtStressMPa.Clear();
                    txtStressBoreholePressure.Clear();
                    txtGasPressureSetDistance?.Clear();

                    SetProgress(75);

                    // Local Strengths
                    txtStaticTensile.Clear();
                    txtStaticCompressive.Clear();
                    txtDynamicTensile.Clear();
                    txtDynamicCompressive.Clear();
                    txtInSituTensile.Clear();
                    txtInSituCompressive.Clear();

                    // Results (grpResults)
                    resultsData.Clear();

                    System.Diagnostics.Debug.WriteLine("=== btnClear - Clear complete, Rock/Ore Info preserved ===");
                    SetProgress(100);

                    // Focus on first geology field
                    txtGeologyDensity.Focus();
                }
                finally
                {
                    HideProgressBar();
                }
            }
        }

        private void btnCalculateFromVelocity_Click(object sender, EventArgs e)
        {
            try
            {
                ShowProgressBar();
                SetProgress(10);
                // Clear previous results
                SetProgress(20);
                resultsData.Clear();

                // Get input values
                if (!double.TryParse(txtPWaveVelocity.Text, out double vp))
                {
                    MessageBox.Show("Please enter a valid numeric value for P-Wave Velocity.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    RestorePreviousInputValue(txtPWaveVelocity);
                    txtPWaveVelocity.Focus();
                    return;
                }

                if (!double.TryParse(txtSWaveVelocity.Text, out double vs))
                {
                    MessageBox.Show("Please enter a valid numeric value for S-Wave Velocity.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    RestorePreviousInputValue(txtSWaveVelocity);
                    txtSWaveVelocity.Focus();
                    return;
                }

                if (!double.TryParse(txtVelocityDensity.Text, out double density))
                {
                    MessageBox.Show("Please enter a valid numeric value for Density.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    RestorePreviousInputValue(txtVelocityDensity);
                    txtVelocityDensity.Focus();
                    return;
                }

                GetVelocityInputValidationRanges(
                    out double pWaveMin,
                    out double pWaveMax,
                    out double sWaveMin,
                    out double sWaveMax,
                    out double densityMin,
                    out double densityMax,
                    out string rangeLabel);

                bool usedGeneralVelocityRange = false;
                usedGeneralVelocityRange |= NormalizeValidationRange(ref pWaveMin, ref pWaveMax, 2000d, 7300d);
                usedGeneralVelocityRange |= NormalizeValidationRange(ref sWaveMin, ref sWaveMax, 1000d, 5000d);
                usedGeneralVelocityRange |= NormalizeValidationRange(ref densityMin, ref densityMax, 1500d, 10500d);
                if (usedGeneralVelocityRange)
                {
                    rangeLabel = "general rock/ore limits";
                }

                // Validate ranges
                if (vp < pWaveMin || vp > pWaveMax)
                {
                    MessageBox.Show($"P-Wave Velocity is out of range for {rangeLabel}.\n\nAllowed range: {pWaveMin:F2} to {pWaveMax:F2} m/s.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    RestorePreviousInputValue(txtPWaveVelocity);
                    txtPWaveVelocity.Focus();
                    return;
                }

                if (vs < sWaveMin || vs > sWaveMax)
                {
                    MessageBox.Show($"S-Wave Velocity is out of range for {rangeLabel}.\n\nAllowed range: {sWaveMin:F2} to {sWaveMax:F2} m/s.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    RestorePreviousInputValue(txtSWaveVelocity);
                    txtSWaveVelocity.Focus();
                    return;
                }

                if (density < densityMin || density > densityMax)
                {
                    MessageBox.Show($"Velocity Density is out of range for {rangeLabel}.\n\nAllowed range: {densityMin:F2} to {densityMax:F2} kg/m³.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    RestorePreviousInputValue(txtVelocityDensity);
                    txtVelocityDensity.Focus();
                    return;
                }

                // Validate Vp > Vs
                if (vp <= vs)
                {
                    MessageBox.Show("P-Wave Velocity must be greater than S-Wave Velocity.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    RestorePreviousInputValue(txtPWaveVelocity);
                    RestorePreviousInputValue(txtSWaveVelocity);
                    txtPWaveVelocity.Focus();
                    return;
                }

                previousPWaveVelocity = txtPWaveVelocity.Text?.Trim() ?? string.Empty;
                previousSWaveVelocity = txtSWaveVelocity.Text?.Trim() ?? string.Empty;
                previousVelocityDensity = txtVelocityDensity.Text?.Trim() ?? string.Empty;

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

                SetProgress(35);

                // Propagate calculated properties to the elastic properties input section
                txtYoungsModulus.Text = youngsModulusGPa.ToString("F2");
                txtPoissonsRatio.Text = poissonsRatio.ToString("F2");
                isUpdatingDensity = true;
                txtDensity.Text = density.ToString("F2");
                txtGeologyDensity.Text = density.ToString("F2");
                isUpdatingDensity = false;

                // Calculate Specific Volume since isUpdatingDensity flag blocks the TextChanged handler
                try
                {
                    double specificVolume = CalculateSpecificVolume(density);
                    txtSpecificVolume.Text = specificVolume.ToString("F2");
                }
                catch (ArgumentException)
                {
                    txtSpecificVolume.Clear();
                }

                // Propagate values to Dynamic Characteristics groupbox
                txtDynamicYoungsModulus.Text = youngsModulusGPa.ToString("F2");
                txtDynamicPoissonsRatio.Text = poissonsRatio.ToString("F2");
                txtDynamicBulkModulus.Text = bulkModulusGPa.ToString("F2");
                txtDynamicShearModulus.Text = shearModulusGPa.ToString("F2");
                txtDynamicPWaveVelocity.Text = vp.ToString("F2");
                txtDynamicSWaveVelocity.Text = vs.ToString("F2");
                TryCalculateImpedanceValue();

                // Calculate Fracture Index
                double fractureIndex = ComputeFractureIndex(youngsModulusGPa, bulkModulusGPa, poissonsRatio);
                txtFractureIndex.Text = fractureIndex.ToString("F2");

                // Trigger local strength calculations now that dynamic characteristics are known.
                TryCalculateDynamicTensileStrength();
                TryCalculateDynamicCompressiveStrength();

                SetProgress(70);

                // Trigger In-Situ strength calculations if all required inputs are available
                TryCalculateInSituDynamicTensileStrength();
                TryCalculateInSituDynamicCompressiveStrength();

                SetProgress(85);

                // Validate calculated properties
                if (youngsModulusGPa < 10 || youngsModulusGPa > 500)
                {
                    MessageBox.Show($"Calculated Young's Modulus ({youngsModulusGPa:F2} GPa) is outside the expected range (10-500 GPa).\n\nPlease check your input values.", "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                if (poissonsRatio < 0.04 || poissonsRatio > 0.50)
                {
                    MessageBox.Show($"Calculated Poisson's Ratio ({poissonsRatio:F4}) is outside the expected range (0.04-0.50).\n\nPlease check your input values.", "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                SetProgress(90);

                // Display results with bold black headers
                AddHeaderRow("ELASTIC PROPERTIES CALCULATION", Color.Black);
                AddHeaderRow("Input Parameters:", Color.Black);
                AddDataRow("  P-Wave Velocity (Vp):", $"{vp:F2}", "m/s");
                AddDataRow("  S-Wave Velocity (Vs):", $"{vs:F2}", "m/s");
                AddDataRow("  Density:", $"{density:F2}", "kg/m³");
                AddDataRow("  Vp/Vs Ratio:", $"{(vp / vs):F3}", "");

                AddHeaderRow("Calculated Elastic Properties:", Color.Black);
                AddDataRow("  Young's Modulus:", $"{youngsModulusGPa:F2}", "GPa");
                AddDataRow("  Poisson's Ratio:", $"{poissonsRatio:F4}", "");
                AddDataRow("  Bulk Modulus:", $"{bulkModulusGPa:F2}", "GPa");
                AddDataRow("  Shear Modulus:", $"{shearModulusGPa:F2}", "GPa");
                AddDataRow("  Fracture Index:", $"{fractureIndex:F4}", "");

                AddHeaderRow("Stiffness Properties:", Color.Black);
                AddDataRow("  Bulk Stiffness (K):", $"{bulkModulusGPa:F2}", "GPa");
                AddDataRow("  Shear Stiffness (G):", $"{shearModulusGPa:F2}", "GPa");
                AddDataRow("  Lamé's First Parameter (λ):", $"{lameFirstParameterGPa:F2}", "GPa");
                AddDataRow("  P-Wave Modulus (M):", $"{pWaveModulusGPa:F2}", "GPa");
                AddDataRow("  Young's Modulus (E):", $"{youngsModulusGPa:F2}", "GPa");

                PopulateResultsGridWithAllParameters();

                SetProgress(100);
                HideProgressBar();

                // Set focus to Rock/Ore Name textbox
                txtRockName.Focus();
            }
            catch (FormatException)
            {
                HideProgressBar();
                MessageBox.Show("Please enter valid numeric values for all fields.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                HideProgressBar();
                MessageBox.Show($"Error: {ex.Message}", "Calculation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                HideProgressBar();
            }
        }

        private void btnClearVelocity_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Do you want to clear all calculation and geology fields?\n\n" +
                "This will clear:\n" +
                "• Geology and Structure (Density, RMR, RQD, JRC, etc.)\n" +
                "• Calculate Wave Velocities section\n" +
                "• Calculate Modulus from Wave Velocities section\n" +
                "• Dynamic Characteristics\n" +
                "• Local Strengths\n" +
                "• Results\n\n" +
                "Rock/Ore Information will be preserved.",
                "Confirm Clear",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                ShowProgressBar();
                try
                {
                    SetProgress(10);
                    System.Diagnostics.Debug.WriteLine("=== btnClearVelocity - Clearing specified groupboxes ===");

                    // Geology and Structure (grpGeology)
                    txtGeologyDensity.Clear();
                    txtRMR.Clear();
                    txtRQD.Clear();
                    txtSpecificVolume.Clear();
                    txtJRC.Clear();
                    txtWeightStrength.Clear();
                    txtExplosiveName.Clear();
                    txtExplosiveDensity.Clear();
                    txtDiameter.Clear();
                    txtLength.Clear();
                    txtLDRatio.Clear();
                    txtTotalQ.Clear();
                    txtTotalMass.Clear();
                    txtDetonationVelocity.Clear();
                    txtDetonationPressure.Clear();
                    txtGasPressure.Clear();
                    txtImpedanceValueEnergy.Clear();
                    txtKIntercept.Clear();
                    txtmSlope.Clear();

                    SetProgress(40);

                    // Calculate Wave Velocities (grpInput)
                    txtYoungsModulus.Clear();
                    txtPoissonsRatio.Clear();
                    txtDensity.Clear();
                    txtDistance.Text = "1.00";

                    // Calculate Modulus from Wave Velocities (grpVelocityInput)
                    txtPWaveVelocity.Clear();
                    txtSWaveVelocity.Clear();
                    txtVelocityDensity.Clear();

                    // Dynamic Characteristics
                    txtDynamicYoungsModulus.Clear();
                    txtDynamicBulkModulus.Clear();
                    txtDynamicShearModulus.Clear();
                    txtDynamicPoissonsRatio.Clear();
                    txtFractureIndex.Clear();
                    txtDynamicPWaveVelocity.Clear();
                    txtDynamicSWaveVelocity.Clear();
                    txtImpedanceValue.Clear();
                    txtImpedanceValueEnergy.Clear();
                    txtPredictedPPV.Clear();
                    txtStressMPa.Clear();
                    txtStressBoreholePressure.Clear();
                    txtGasPressureSetDistance?.Clear();

                    SetProgress(75);

                    // Local Strengths
                    txtStaticTensile.Clear();
                    txtStaticCompressive.Clear();
                    txtDynamicTensile.Clear();
                    txtDynamicCompressive.Clear();
                    txtInSituTensile.Clear();
                    txtInSituCompressive.Clear();

                    // Results (grpResults)
                    resultsData.Clear();

                    System.Diagnostics.Debug.WriteLine("=== btnClearVelocity - Clear complete, Rock/Ore Info preserved ===");
                    SetProgress(100);

                    // Focus on first velocity input field
                    txtPWaveVelocity.Focus();
                }
                finally
                {
                    HideProgressBar();
                }
            }
        }




        private void Form1_Load(object sender, EventArgs e)
        {
            HideProgressBar();
            // Bring window to front and activate it
            this.Activate();
            this.BringToFront();
            this.Focus();

            // Force Left-to-Right text direction for ALL controls to fix reversed text display
            // This fixes the issue where typing "2700" shows as "0072"

            // Set form-level
            this.RightToLeft = RightToLeft.No;

            // Calculate Wave Velocities from Modulus groupbox
            grpInput.RightToLeft = RightToLeft.No;
            txtYoungsModulus.RightToLeft = RightToLeft.No;
            txtPoissonsRatio.RightToLeft = RightToLeft.No;
            txtDensity.RightToLeft = RightToLeft.No;
            txtDistance.RightToLeft = RightToLeft.No;

            // Geology and Structure groupbox
            grpGeology.RightToLeft = RightToLeft.No;
            txtGeologyDensity.RightToLeft = RightToLeft.No;
            txtRMR.RightToLeft = RightToLeft.No;
            txtRQD.RightToLeft = RightToLeft.No;
            txtSpecificVolume.RightToLeft = RightToLeft.No;
            txtJRC.RightToLeft = RightToLeft.No;
            txtWeightStrength.RightToLeft = RightToLeft.No;
            txtBulkStrength.RightToLeft = RightToLeft.No;

            // Calculate Modulus from Wave Velocities groupbox
            grpVelocityInput.RightToLeft = RightToLeft.No;
            txtPWaveVelocity.RightToLeft = RightToLeft.No;
            txtSWaveVelocity.RightToLeft = RightToLeft.No;
            txtVelocityDensity.RightToLeft = RightToLeft.No;

            // Dynamic Characteristics controls
            txtDynamicYoungsModulus.RightToLeft = RightToLeft.No;
            txtDynamicBulkModulus.RightToLeft = RightToLeft.No;
            txtDynamicShearModulus.RightToLeft = RightToLeft.No;
            txtDynamicPoissonsRatio.RightToLeft = RightToLeft.No;
            txtFractureIndex.RightToLeft = RightToLeft.No;
            txtDynamicPWaveVelocity.RightToLeft = RightToLeft.No;
            txtDynamicSWaveVelocity.RightToLeft = RightToLeft.No;
            txtImpedanceValue.RightToLeft = RightToLeft.No;
            txtPredictedPPV.RightToLeft = RightToLeft.No;
            txtStressMPa.RightToLeft = RightToLeft.No;
            txtStressBoreholePressure.RightToLeft = RightToLeft.No;
            txtGasPressureSetDistance.RightToLeft = RightToLeft.No;

            // Local Strength Values controls
            txtStaticTensile.RightToLeft = RightToLeft.No;
            txtStaticCompressive.RightToLeft = RightToLeft.No;
            txtDynamicTensile.RightToLeft = RightToLeft.No;
            txtDynamicCompressive.RightToLeft = RightToLeft.No;
            txtInSituTensile.RightToLeft = RightToLeft.No;
            txtInSituCompressive.RightToLeft = RightToLeft.No;

            // Rock/Ore Information groupbox
            grpRockInfo.RightToLeft = RightToLeft.No;
            txtRockName.RightToLeft = RightToLeft.No;
            txtAlias.RightToLeft = RightToLeft.No;
            txtRockType.RightToLeft = RightToLeft.No;
            cboRelativeStrength.RightToLeft = RightToLeft.No;
            txtRegion.RightToLeft = RightToLeft.No;
            cboCountry.RightToLeft = RightToLeft.No;

            AttachUserEditTracking(this);

            if (calculationDetailsForm != null)
            {
                AttachUserEditTracking(calculationDetailsForm);
            }
        }

        private void InitializeRegionCountryControls()
        {
            if (cboCountry == null)
                return;

            cboCountry.RegionFilter = txtRegion?.Text;

            if (grpRockInfo != null)
            {
                grpRockInfo.Leave -= grpRockInfo_Leave;
                grpRockInfo.Leave += grpRockInfo_Leave;
            }
        }

        private bool EnsureRockInfoRegionAndCountrySelected(bool showMessage)
        {
            string region = (txtRegion?.Text ?? string.Empty).Trim();
            string country = (cboCountry?.Text ?? string.Empty).Trim();

            bool missingRegion = string.IsNullOrWhiteSpace(region);
            bool missingCountry = string.IsNullOrWhiteSpace(country);

            if (!missingRegion && !missingCountry)
                return true;

            if (showMessage)
            {
                string message = missingRegion && missingCountry
                    ? "Please select both Region and Country before leaving Rock/Ore Information."
                    : missingRegion
                        ? "Please select a Region before leaving Rock/Ore Information."
                        : "Please select a Country before leaving Rock/Ore Information.";

                MessageBox.Show(
                    message,
                    "Region/Country Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

            return false;
        }

        private void grpRockInfo_Leave(object sender, EventArgs e)
        {
            if (isLoadingRecord || rockInfoValidationInProgress || !Visible)
                return;

            if (EnsureRockInfoRegionAndCountrySelected(showMessage: true))
                return;

            rockInfoValidationInProgress = true;
            BeginInvoke((System.Windows.Forms.MethodInvoker)(() =>
            {
                try
                {
                    if (string.IsNullOrWhiteSpace((txtRegion?.Text ?? string.Empty).Trim()))
                    {
                        txtRegion?.Focus();
                    }
                    else
                    {
                        cboCountry?.Focus();
                    }
                }
                finally
                {
                    rockInfoValidationInProgress = false;
                }
            }));
        }

        private void txtRegion_EditValueChanged(object sender, EventArgs e)
        {
            if (txtRegion.EditValue is string region && region != region.ToUpperInvariant())
            {
                txtRegion.EditValue = region.ToUpperInvariant();
                return;
            }

            PopulateCountriesForRegion(txtRegion?.Text);
        }

        private void cboCountry_EditValueChanged(object sender, EventArgs e)
        {
            if (cboCountry.EditValue is string country && country != country.ToUpperInvariant())
            {
                cboCountry.EditValue = country.ToUpperInvariant();
            }
        }

        private void PopulateCountriesForRegion(string region)
        {
            if (cboCountry == null)
                return;

            cboCountry.RegionFilter = (region ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(cboCountry.RegionFilter))
            {
                cboCountry.EditValue = null;
                return;
            }

            Countries.Info selectedCountry = Countries.GetCountryByName(cboCountry.Text);
            if (selectedCountry == null ||
                !string.Equals(selectedCountry.Continent, cboCountry.RegionFilter, StringComparison.OrdinalIgnoreCase))
            {
                cboCountry.EditValue = null;
            }
        }

        private void AttachUserEditTracking(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is DevExpress.XtraEditors.TextEdit textEdit)
                {
                    if (!textEdit.Properties.ReadOnly)
                    {
                        textEdit.EditValueChanged -= MarkFormAsChanged;
                        textEdit.EditValueChanged += MarkFormAsChanged;
                    }
                }
                else if (control is DevExpress.XtraEditors.ComboBoxEdit comboBox)
                {
                    if (comboBox.Name != "cboSavedRecords")
                    {
                        comboBox.EditValueChanged -= MarkFormAsChanged;
                        comboBox.EditValueChanged += MarkFormAsChanged;
                    }
                }

                AttachUserEditTracking(control);
            }
        }

        private void MarkFormAsChanged(object sender, EventArgs e)
        {
            if (isLoadingRecord)
                return;

            if (baselineRecord != null)
            {
                RockData formData = GetRockDataFromForm();
                formData.Id = currentRecord?.Id ?? 0;
                formData.DateCreated = baselineRecord.DateCreated;
                formData.DateModified = baselineRecord.DateModified;
                unsavedChangesDirty = !AreRecordsEqual(baselineRecord, formData);
            }
            else
            {
                unsavedChangesDirty = HasAnyDataEntered();
            }

            UpdateRockNameUnsavedIndicator();
        }

        private void TxtRockName_CustomDisplayText(object sender, CustomDisplayTextEventArgs e)
        {
            string displayText = e.DisplayText ?? string.Empty;
            if (displayText.StartsWith("! ", StringComparison.Ordinal))
                displayText = displayText.Substring(2);

            e.DisplayText = unsavedChangesDirty && !string.IsNullOrWhiteSpace(displayText)
                ? $"! {displayText}"
                : displayText;
        }

        private void UpdateRockNameUnsavedIndicator()
        {
            if (txtRockName == null)
                return;

            txtRockName.Refresh();
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void txtRockName_TextChanged(object sender, EventArgs e)
        {
            if (isUpdatingComboBox || isLoadingRecord)
                return;

            string enteredRockName = (txtRockName.Text ?? string.Empty).Trim();

            if (!isNewRecordEntryMode)
            {
                // Existing-record mode is combo-selection only; do not turn a selection into a new record.
                return;
            }

            if (string.IsNullOrWhiteSpace(enteredRockName))
            {
                PropagateRockNameToSavedRecords(string.Empty);
                PrepareForNewRockEntry(clearRockName: true, preserveRockName: null);
                return;
            }

            if (currentRecord == null)
            {
                PropagateRockNameToSavedRecords(enteredRockName);
            }
        }

        private void PrepareForNewRockEntry(bool clearRockName, string preserveRockName = null)
        {
            if (isLoadingRecord)
                return;

            bool previousLoadingState = isLoadingRecord;
            isLoadingRecord = true;
            try
            {
                ClearAllFields();

                if (!clearRockName)
                    txtRockName.Clear();
                else if (!string.IsNullOrWhiteSpace(preserveRockName))
                    txtRockName.Text = preserveRockName.ToUpperInvariant();

                currentRecord = null;
                baselineRecord = null;
                unsavedChangesDirty = false;
                SetSavedRecordsEntryMode(isNewRecordMode: true);
                UpdateRecordActionButtons();
            }
            finally
            {
                isLoadingRecord = previousLoadingState;
            }
        }

        // Database Methods
        private void RefreshCompleteDatabase()
        {
            if (dbHelper == null)
                return;

            LoadSavedRecords();
        }

        private void LoadSavedRecords()
        {
            try
            {
                if (dbHelper == null)
                    return;

                ShowProgressBar();
                SetProgress(20);

                List<RockData> records = dbHelper.GetAllRockData();
                SetProgress(40);
                PopulateExplosiveNameComboBox(records);
                SetProgress(55);
                var items = new List<ComboBoxItem>();

                foreach (var record in records)
                {
                    string displayText = $"{record.RockName ?? "Unnamed"} - {record.RockType ?? "Unknown Type"}";
                    items.Add(new ComboBoxItem { Text = displayText, Value = record.Id });
                }

                if (cboSavedRecords != null)
                {
                    // Temporarily disable the event handler to prevent triggering during binding
                    cboSavedRecords.SelectedIndexChanged -= cboSavedRecords_SelectedIndexChanged;

                    cboSavedRecords.Properties.Items.Clear();
                    foreach (var item in items)
                    {
                        cboSavedRecords.Properties.Items.Add(item);
                    }
                    cboSavedRecords.SelectedIndex = -1;

                    SetProgress(90);

                    // Re-enable the event handler
                    cboSavedRecords.SelectedIndexChanged += cboSavedRecords_SelectedIndexChanged;
                }

                SetProgress(100);
                HideProgressBar();
            }
            catch (Exception ex)
            {
                HideProgressBar();
                MessageBox.Show($"Error loading saved records: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cboSavedRecords_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Prevent re-entrancy during combobox updates
            if (isUpdatingComboBox)
                return;

            if (cboSavedRecords == null)
                return;

            ShowProgressBar();
            try
            {
                SetProgress(10);

                // Check if there's a valid selection
                if (cboSavedRecords.SelectedIndex >= 0 && cboSavedRecords.SelectedItem != null)
                {
                    try
                    {
                        ComboBoxItem selectedItem = cboSavedRecords.SelectedItem as ComboBoxItem;
                        if (selectedItem != null)
                        {
                            SetProgress(20);
                            PropagateSavedRecordNameToRockName(selectedItem.Text);
                            SetSavedRecordsEntryMode(isNewRecordMode: false);

                            int id = selectedItem.Value;
                            LoadRecord(id);
                            SetProgress(70);

                            // Trigger calculations to populate gridview after loading record
                            TriggerCalculationsFromLoadedRecord();
                            SetProgress(85);

                            // Capture the final form state after all database values and load-time calculations complete.
                            isLoadingRecord = false;
                            unsavedChangesDirty = false;
                            baselineRecord = GetRockDataFromForm();
                            baselineRecord.Id = currentRecord?.Id ?? 0;
                            baselineRecord.DateCreated = currentRecord?.DateCreated ?? DateTime.MinValue;
                            baselineRecord.DateModified = currentRecord?.DateModified ?? DateTime.MinValue;

                            if (currentRecord != null)
                            {
                                txtRegion.EditValue = currentRecord.InfoSource ?? string.Empty;
                                PopulateCountriesForRegion(txtRegion.Text);
                                cboCountry.EditValue = string.IsNullOrWhiteSpace(currentRecord.Country)
                                    ? null
                                    : currentRecord.Country.Trim().ToUpperInvariant();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error loading selected record: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    // No selection - new record mode
                    // Only clear if not currently typing
                    if (currentRecord != null)
                    {
                        SetProgress(40);
                        ClearAllFields();
                    }
                }

                // Enable/disable record action buttons based on whether a record is active.
                UpdateRecordActionButtons();
                SetProgress(100);
            }
            finally
            {
                HideProgressBar();
            }
        }

        /// <summary>
        /// Enables the New, Delete and Export to Excel buttons based on state.
        /// Export to Excel is always enabled so the user can print properties to a spreadsheet
        /// at any time.
        /// </summary>
        private void UpdateRecordActionButtons()
        {
            if (btnNewRecord != null)
            {
                btnNewRecord.Visible = true;
                btnNewRecord.Enabled = true;
            }

            if (btnDeleteRecord != null)
            {
                btnDeleteRecord.Visible = true;
                btnDeleteRecord.Enabled = true;
            }

            if (btnSave != null)
            {
                btnSave.Visible = true;
                btnSave.Enabled = true;
            }

            if (btnExporttoExcel != null)
            {
                btnExporttoExcel.Visible = true;
                btnExporttoExcel.Enabled = true;
            }

            if (calculationDetailsForm?.ExportButton != null)
            {
                calculationDetailsForm.ExportButton.Visible = true;
                calculationDetailsForm.ExportButton.Enabled = true;
            }

            UpdateRockNameUnsavedIndicator();
        }

        /// <summary>
        /// Returns true when the Rock/Ore Name on the form matches an existing database
        /// record and at least one saved property differs from the stored values. This is a
        /// side-effect-free check (no field highlighting), suitable for button-state updates.
        /// </summary>
        private bool HasMatchingChangedRecord()
        {
            try
            {
                if (dbHelper == null)
                    return false;

                string rockName = (txtRockName.Text ?? string.Empty).Trim();
                RockData existing = FindMatchingRecord(rockName);
                if (existing == null)
                    return false;

                RockData formData = GetRockDataFromForm();
                return !AreRecordsEqual(existing, formData);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"HasMatchingChangedRecord error: {ex.Message}");
                return false;
            }
        }

        private RockData FindMatchingRecord(string rockName)
        {
            if (dbHelper == null || string.IsNullOrWhiteSpace(rockName))
                return null;

            return dbHelper.GetAllRockData()?.FirstOrDefault(record =>
                string.Equals((record.RockName ?? string.Empty).Trim(), rockName.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (dbHelper == null)
            {
                MessageBox.Show("Database helper is not initialized.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtRockName.Text))
            {
                MessageBox.Show("Please enter a Rock/Ore Name before saving.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRockName.Focus();
                return;
            }

            if (!EnsureRockInfoRegionAndCountrySelected(showMessage: true))
            {
                if (string.IsNullOrWhiteSpace((txtRegion?.Text ?? string.Empty).Trim()))
                {
                    txtRegion?.Focus();
                }
                else
                {
                    cboCountry?.Focus();
                }

                return;
            }

            bool hasLoadedRecord = currentRecord != null && currentRecord.Id > 0;
            RockData matchingRecord = FindMatchingRecord(txtRockName.Text);

            if (hasLoadedRecord || matchingRecord != null)
            {
                UpdateExistingRecord();
            }
            else
            {
                AddNewRecord();
            }
        }

        /// <summary>
        /// Compares the saved properties of two records for equality (ignores Id and date fields).
        /// </summary>
        private bool AreRecordsEqual(RockData a, RockData b)
        {
            if (a == null || b == null)
                return false;

            return string.Equals((a.RockName ?? "").Trim(), (b.RockName ?? "").Trim(), StringComparison.OrdinalIgnoreCase)
                && string.Equals((a.Alias ?? "").Trim(), (b.Alias ?? "").Trim(), StringComparison.OrdinalIgnoreCase)
                && string.Equals(NormalizeRockTypeClassification(a.RockType), NormalizeRockTypeClassification(b.RockType), StringComparison.Ordinal)
                && string.Equals(NormalizeRelativeStrength(a.RelativeStrength), NormalizeRelativeStrength(b.RelativeStrength), StringComparison.Ordinal)
                && string.Equals((a.InfoSource ?? "").Trim(), (b.InfoSource ?? "").Trim(), StringComparison.OrdinalIgnoreCase)
                && string.Equals((a.Country ?? "").Trim().ToUpperInvariant(), (b.Country ?? "").Trim().ToUpperInvariant(), StringComparison.Ordinal)
                && NullableEquals(a.GeologyDensity, b.GeologyDensity)
                && NullableEquals(a.RMR, b.RMR)
                && NullableEquals(a.RQD, b.RQD)
                && NullableEquals(a.SpecificDensity, b.SpecificDensity)
                && NullableEquals(a.JRC, b.JRC)
                && NullableEquals(a.WeightStrength, b.WeightStrength)
                && NullableEquals(a.BulkStrength, b.BulkStrength)
                && NullableEquals(a.Distance, b.Distance)
                && string.Equals(a.ExplosiveName, b.ExplosiveName, StringComparison.Ordinal)
                && NullableEquals(a.ExplosiveWeight, b.ExplosiveWeight)
                && NullableEquals(a.KIntercept, b.KIntercept)
                && NullableEquals(a.MSlope, b.MSlope)
                && NullableEquals(a.DynamicYoungsModulus, b.DynamicYoungsModulus)
                && NullableEquals(a.DynamicBulkModulus, b.DynamicBulkModulus)
                && NullableEquals(a.DynamicShearModulus, b.DynamicShearModulus)
                && NullableEquals(a.DynamicPoissonsRatio, b.DynamicPoissonsRatio)
                && NullableEquals(a.DynamicPWaveVelocity, b.DynamicPWaveVelocity)
                && NullableEquals(a.DynamicSWaveVelocity, b.DynamicSWaveVelocity)
                && NullableEquals(a.PredictedPPV, b.PredictedPPV)
                && NullableEquals(a.FractureIndex, b.FractureIndex)
                && NullableEquals(a.StaticTensile, b.StaticTensile)
                && NullableEquals(a.StaticCompressive, b.StaticCompressive)
                && NullableEquals(a.DynamicTensile, b.DynamicTensile)
                && NullableEquals(a.DynamicCompressive, b.DynamicCompressive)
                && NullableEquals(a.InSituTensile, b.InSituTensile)
                && NullableEquals(a.InSituCompressive, b.InSituCompressive)
                && NullableEquals(a.Distance, b.Distance)
                && string.Equals(a.ExplosiveName ?? "", b.ExplosiveName ?? "", StringComparison.OrdinalIgnoreCase)
                && NullableEquals(a.ExplosiveWeight, b.ExplosiveWeight)
                && NullableEquals(a.KIntercept, b.KIntercept)
                && NullableEquals(a.MSlope, b.MSlope);
        }

        private static bool NullableEquals(double? x, double? y)
        {
            if (!x.HasValue && !y.HasValue)
                return true;
            if (x.HasValue != y.HasValue)
                return false;
            return Math.Abs(x.Value - y.Value) < 0.0001;
        }

        /// <summary>
        /// Triggers wave velocity and modulus calculations to populate the gridview
        /// when a record is loaded from the combobox.
        /// </summary>
        private void TriggerCalculationsFromLoadedRecord()
        {
            // Check if we have enough data from the loaded record to perform calculations
            bool hasYoungsModulus = double.TryParse(txtDynamicYoungsModulus.Text, out double youngsModulus) && youngsModulus > 0;
            bool hasPoissonsRatio = double.TryParse(txtDynamicPoissonsRatio.Text, out double poissonsRatio) && poissonsRatio > 0;
            bool hasPWaveVelocity = double.TryParse(txtDynamicPWaveVelocity.Text, out double pWaveVelocity) && pWaveVelocity > 0;
            bool hasSWaveVelocity = double.TryParse(txtDynamicSWaveVelocity.Text, out double sWaveVelocity) && sWaveVelocity > 0;
            bool hasDensity = double.TryParse(txtGeologyDensity.Text, out double density) && density > 0;

            // If we have Young's Modulus, Poisson's Ratio, and Density from the loaded record,
            // trigger the wave velocity calculation (which populates gridview)
            if (hasYoungsModulus && hasPoissonsRatio && hasDensity)
            {
                // Populate the Calculate Wave Velocities section inputs
                txtYoungsModulus.Text = youngsModulus.ToString("F2");
                txtPoissonsRatio.Text = poissonsRatio.ToString("F2");
                txtDensity.Text = density.ToString("F2");

                // Trigger the calculation which populates the gridview
                btnCalculate_Click(this, EventArgs.Empty);
            }
            // Alternatively, if we have P-Wave, S-Wave velocities and Density,
            // trigger the modulus calculation from velocities
            else if (hasPWaveVelocity && hasSWaveVelocity && hasDensity)
            {
                // Populate the Calculate Modulus from Wave Velocities section inputs
                txtPWaveVelocity.Text = pWaveVelocity.ToString("F2");
                txtSWaveVelocity.Text = sWaveVelocity.ToString("F2");
                txtVelocityDensity.Text = density.ToString("F2");

                // Trigger the calculation which populates the gridview
                btnCalculateFromVelocity_Click(this, EventArgs.Empty);
            }

            // Ensure the results grid always reflects all parameters from every groupbox.
            PopulateResultsGridWithAllParameters();

            // Reset the loading flag AFTER all calculations are complete
            isLoadingRecord = false;
            unsavedChangesDirty = false;
            baselineRecord = GetRockDataFromForm();
            if (currentRecord != null)
            {
                baselineRecord.Id = currentRecord.Id;
                baselineRecord.DateCreated = currentRecord.DateCreated;
                baselineRecord.DateModified = currentRecord.DateModified;
            }
        }

        private void CboSavedRecords_EditValueChanged(object sender, EventArgs e)
        {
            if (isUpdatingComboBox || isLoadingRecord || cboSavedRecords.SelectedIndex >= 0)
                return;

            if (cboSavedRecords.Properties.TextEditStyle == DevExpress.XtraEditors.Controls.TextEditStyles.Standard)
            {
                string typedName = (cboSavedRecords.Text ?? string.Empty).Trim();
                PropagateSavedRecordNameToRockName(typedName);
            }
        }

        private void btnNewRecord_Click(object sender, EventArgs e)
        {
            bool progressShown = false;
            try
            {
                DialogResult createNewTypeResult = MessageBox.Show(
                    "Create a new Rock/Ore type?",
                    "New Rock/Ore Type",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (createNewTypeResult != DialogResult.Yes)
                {
                    return;
                }

                DialogResult includeEnergyResult = MessageBox.Show(
                    "Include Energy Dissipation Characteristics as part of this new record?",
                    "Energy Dissipation Characteristics",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                bool includeEnergyDissipationCharacteristics = includeEnergyResult == DialogResult.Yes;

                ShowProgressBar();
                progressShown = true;
                SetProgress(15);

                // Clear all fields and prepare for new record entry
                ClearAllFields();
                baselineRecord = null;
                SetEnergyDissipationParametersEnabled(includeEnergyDissipationCharacteristics);
                SetProgress(45);

                txtRockName.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard;

                // Clear the combobox selection and allow a new database name to be typed.
                if (cboSavedRecords != null)
                {
                    isUpdatingComboBox = true;
                    SetSavedRecordsEntryMode(
                        isNewRecordMode: true,
                        applyTextEntryHighlighting: includeEnergyDissipationCharacteristics);
                    cboSavedRecords.SelectedIndex = -1;
                    cboSavedRecords.Text = string.Empty;
                    isUpdatingComboBox = false;
                    cboSavedRecords.Focus();
                }

                SetProgress(75);

                if (!includeEnergyDissipationCharacteristics)
                {
                    PrepareForNewExplosiveEntry(clearExplosiveName: true, preserveExplosiveName: null);
                }

                // Set default values for distance fields
                txtDistance.Text = "1.00";

                // Set focus to Rock Name for data entry
                SetProgress(100);
                txtRockName.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error preparing new record: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (progressShown)
                {
                    HideProgressBar();
                }
            }
        }

        private void SetSavedRecordsEntryMode(bool isNewRecordMode, bool applyTextEntryHighlighting = true)
        {
            isNewRecordEntryMode = isNewRecordMode;

            if (isNewRecordMode)
            {
                ClearFieldHighlights();
            }
            else
            {
                ResetTextEntryFontStyles(this);
            }

            if (cboSavedRecords != null)
            {
                cboSavedRecords.Properties.TextEditStyle = isNewRecordMode
                    ? DevExpress.XtraEditors.Controls.TextEditStyles.Standard
                    : DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;

                cboSavedRecords.Properties.ReadOnly = false;
                cboSavedRecords.Properties.AutoComplete = !isNewRecordMode;
                cboSavedRecords.Properties.ImmediatePopup = !isNewRecordMode;

                if (cboSavedRecords.Properties.Buttons.Count > 0)
                {
                    cboSavedRecords.Properties.Buttons[0].Visible = !isNewRecordMode;
                }
            }

            if (txtRockName != null)
            {
                txtRockName.Properties.TextEditStyle = isNewRecordMode
                    ? DevExpress.XtraEditors.Controls.TextEditStyles.Standard
                    : DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
                txtRockName.Properties.ReadOnly = false;
                txtRockName.Properties.AutoComplete = !isNewRecordMode;
                txtRockName.Properties.ImmediatePopup = !isNewRecordMode;

                if (txtRockName.Properties.Buttons.Count > 0)
                {
                    txtRockName.Properties.Buttons[0].Visible = true;
                }
            }

            ApplyTextEntryBackgroundColors(isNewRecordMode && applyTextEntryHighlighting);
            UpdateRockNameUnsavedIndicator();
        }

        private void CacheTextEntryBackColors(Control parent)
        {
            if (parent == null)
                return;

            foreach (Control control in parent.Controls)
            {
                if (control is DevExpress.XtraEditors.BaseEdit editor && IsTextEntryEditor(editor))
                {
                    if (!originalTextEntryBackColors.ContainsKey(control))
                    {
                        originalTextEntryBackColors[control] = editor.Properties.Appearance.BackColor;
                    }
                }

                if (control.HasChildren)
                {
                    CacheTextEntryBackColors(control);
                }
            }
        }

        private void ApplyTextEntryBackgroundColors(bool isNewRecordMode)
        {
            Color newEntryColor = Color.FromArgb(192, 255, 255);

            foreach (var colorEntry in originalTextEntryBackColors)
            {
                Control control = colorEntry.Key;
                if (control == null || control.IsDisposed)
                    continue;

                if (control is DevExpress.XtraEditors.BaseEdit editor)
                {
                    editor.Properties.Appearance.BackColor = isNewRecordMode ? newEntryColor : colorEntry.Value;
                    editor.Properties.Appearance.Options.UseBackColor = true;
                    editor.Refresh();
                }
            }
        }

        private static bool IsTextEntryEditor(DevExpress.XtraEditors.BaseEdit editor)
        {
            return editor is DevExpress.XtraEditors.TextEdit
                || editor is DevExpress.XtraEditors.ComboBoxEdit
                || editor is DevExpress.XtraEditors.ButtonEdit
                || editor is DevExpress.XtraEditors.MemoEdit;
        }

        private void WireNewEntryChangeIndicators(Control parent)
        {
            if (parent == null)
                return;

            foreach (Control control in parent.Controls)
            {
                if (control is DevExpress.XtraEditors.BaseEdit editor && IsTextEntryEditor(editor))
                {
                    editor.EditValueChanged -= OnNewEntryFieldEdited;
                    editor.EditValueChanged += OnNewEntryFieldEdited;
                }

                if (control.HasChildren)
                {
                    WireNewEntryChangeIndicators(control);
                }
            }
        }

        private void OnNewEntryFieldEdited(object sender, EventArgs e)
        {
            if (isLoadingRecord || !isNewRecordEntryMode)
                return;

            if (sender is DevExpress.XtraEditors.BaseEdit editor)
            {
                editor.ForeColor = Color.Black;
                editor.Font = new Font(editor.Font, FontStyle.Bold);
            }
        }

        private void ResetTextEntryFontStyles(Control parent)
        {
            if (parent == null)
                return;

            foreach (Control control in parent.Controls)
            {
                if (control is DevExpress.XtraEditors.BaseEdit editor && IsTextEntryEditor(editor))
                {
                    editor.ForeColor = Color.Black;
                    editor.Font = editor == txtRockName
                        ? new Font(editor.Font, FontStyle.Bold)
                        : new Font(editor.Font, FontStyle.Regular);
                }

                if (control.HasChildren)
                {
                    ResetTextEntryFontStyles(control);
                }
            }
        }

        private void AddNewRecord()
        {
            try
            {
                if (dbHelper == null)
                {
                    MessageBox.Show("Database helper is not initialized.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Validate that Rock Name is provided
                if (string.IsNullOrWhiteSpace(txtRockName.Text))
                {
                    MessageBox.Show("Please enter a Rock/Ore Name before adding a record.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtRockName.Focus();
                    return;
                }

                // Validate that RMR, RQD, and JRC are provided
                List<string> missingFields = new List<string>();

                if (string.IsNullOrWhiteSpace(txtRMR.Text))
                {
                    missingFields.Add("RMR (Rock Mass Rating)");
                }

                if (string.IsNullOrWhiteSpace(txtRQD.Text))
                {
                    missingFields.Add("RQD (Rock Quality Designation)");
                }

                if (string.IsNullOrWhiteSpace(txtJRC.Text))
                {
                    missingFields.Add("JRC (Joint Roughness Coefficient)");
                }

                if (missingFields.Count > 0)
                {
                    string missingFieldsList = string.Join("\n• ", missingFields);
                    MessageBox.Show(
                        $"The following required fields must be filled in before adding a record:\n\n• {missingFieldsList}\n\n" +
                        "These rock mass characterization parameters are required for in-situ strength calculations.",
                        "Required Fields Missing",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    // Focus on the first missing field
                    if (string.IsNullOrWhiteSpace(txtRMR.Text))
                        txtRMR.Focus();
                    else if (string.IsNullOrWhiteSpace(txtRQD.Text))
                        txtRQD.Focus();
                    else if (string.IsNullOrWhiteSpace(txtJRC.Text))
                        txtJRC.Focus();

                    return;
                }

                RockData newRecord = GetRockDataFromForm();
                if (!TryApplyExplosiveSaveChoice(newRecord, null, out _))
                {
                    return;
                }

                if (cboSavedRecords != null)
                {
                    bool previousUpdatingFlag = isUpdatingComboBox;
                    isUpdatingComboBox = true;
                    cboSavedRecords.SelectedIndex = -1;
                    cboSavedRecords.Text = newRecord.RockName;
                    isUpdatingComboBox = previousUpdatingFlag;
                }

                txtRockName.Text = newRecord.RockName;
                string rockName = newRecord.RockName;

                // Show progress bar
                ShowProgressBar();
                SetProgress(10);

                System.Diagnostics.Debug.WriteLine($"=== AddNewRecord - Starting Add Record for '{rockName}' ===");
                SetProgress(25);
                newRecord.DateCreated = DateTime.Now;
                newRecord.DateModified = DateTime.Now;

                SetProgress(50);
                System.Diagnostics.Debug.WriteLine("=== AddNewRecord - Calling dbHelper.AddRockData() ==="); int newId = dbHelper.AddRockData(newRecord);
                newRecord.Id = newId;
                currentRecord = newRecord;
                baselineRecord = CloneRockData(newRecord);
                unsavedChangesDirty = false;
                SetProgress(80);
                System.Diagnostics.Debug.WriteLine($"=== AddNewRecord - Record Added Successfully! New ID: {newId} ==="); SetProgress(100);

                // Hide progress bar
                HideProgressBar();

                MessageBox.Show($"Record added successfully!\nRecord ID: {newId}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Refresh the complete database view after saving the new record.
                RefreshCompleteDatabase();

                // Select the newly added record in the dropdown
                if (cboSavedRecords != null)
                {
                    for (int i = 0; i < cboSavedRecords.Properties.Items.Count; i++)
                    {
                        ComboBoxItem item = cboSavedRecords.Properties.Items[i] as ComboBoxItem;
                        if (item != null && item.Value == newId)
                        {
                            bool previousUpdatingFlag = isUpdatingComboBox;
                            isUpdatingComboBox = true;
                            cboSavedRecords.SelectedIndex = i;
                            cboSavedRecords.Text = newRecord.RockName;
                            txtRockName.Text = newRecord.RockName;
                            isUpdatingComboBox = previousUpdatingFlag;
                            SetSavedRecordsEntryMode(isNewRecordMode: false);
                            System.Diagnostics.Debug.WriteLine($"=== AddNewRecord - Selected newly added record in dropdown (ID: {newId}) ==="); break;
                        }
                    }
                }

                System.Diagnostics.Debug.WriteLine("=== AddNewRecord - Add Record Complete ===");
                // Refresh record action button states after add.
                UpdateRecordActionButtons();
            }
            catch (Exception ex)
            {
                // Hide progress bar on error
                HideProgressBar();
                MessageBox.Show($"Error adding record: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Updates any or all fields in the current database record.
        /// </summary>
        private void UpdateExistingRecord()
        {
            try
            {
                if (dbHelper == null)
                {
                    MessageBox.Show("Database helper is not initialized.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (currentRecord == null || currentRecord.Id == 0)
                {
                    string rockName = txtRockName.Text?.Trim();
                    RockData matchingRecord = FindMatchingRecord(rockName);
                    if (matchingRecord == null)
                    {
                        MessageBox.Show(
                            "No record is currently loaded for update.\n\n" +
                            "Select an existing record or enter the name of an existing saved record.",
                            "No Record Selected",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }

                    currentRecord = matchingRecord;
                    baselineRecord = CloneRockData(matchingRecord);
                }

                // Validate that Rock Name is provided
                if (string.IsNullOrWhiteSpace(txtRockName.Text))
                {
                    MessageBox.Show(
                        "Please enter a Rock/Ore Name before updating the record.",
                        "Validation Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    txtRockName.Focus();
                    return;
                }

                // Detect every changed form field, including calculated and numeric fields.
                List<string> changedFields = GetChangedFieldDetails();

                if (changedFields.Count == 0)
                {
                    MessageBox.Show(
                        "No changes detected.\n\n" +
                        "The current values match the database record.\n\n" +
                        "Modify one or more fields before updating.",
                        "No Changes to Save",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                RockData updatedRecord = GetRockDataFromForm();

                bool saveAsNewRecord;
                if (chkExplosive == null || !chkExplosive.Checked)
                {
                    // Rock-property edits use the Update button to modify the original record.
                    saveAsNewRecord = false;
                    updatedRecord.RockName = currentRecord.RockName;
                }
                else if (!TryApplyExplosiveSaveChoice(updatedRecord, currentRecord.Id, out saveAsNewRecord))
                {
                    return;
                }

                DialogResult result;
                using (var confirmDialog = new ConfirmUpdateDialog(
                    changedFields,
                    saveAsNewRecord,
                    currentRecord?.Id ?? 0,
                    updatedRecord.RockName))
                {
                    confirmDialog.Owner = this;
                    result = confirmDialog.ShowDialog(this);
                }

                if (result == DialogResult.No)
                {
                    return;
                }

                // Show progress bar
                ShowProgressBar();
                SetProgress(20);

                updatedRecord.DateModified = DateTime.Now;

                bool success;
                if (saveAsNewRecord)
                {
                    updatedRecord.Id = 0;
                    updatedRecord.DateCreated = DateTime.Now;
                    int copyId = dbHelper.AddRockData(updatedRecord);
                    success = copyId > 0;
                    if (success)
                    {
                        updatedRecord.Id = copyId;
                    }
                }
                else
                {
                    updatedRecord.Id = currentRecord.Id;
                    updatedRecord.DateCreated = currentRecord.DateCreated;
                    success = dbHelper.UpdateRockData(updatedRecord);
                }

                SetProgress(55);
                if (success)
                {
                    // Reload from the database to ensure every saved field is represented
                    // exactly as persisted, rather than relying only on the form payload.
                    RockData persistedRecord = dbHelper.GetRockDataById(updatedRecord.Id);
                    if (persistedRecord == null)
                    {
                        success = false;
                    }
                    else
                    {
                        List<string> mismatchedFields = GetPersistedMismatchFields(updatedRecord, persistedRecord, changedFields);
                        if (mismatchedFields.Count > 0)
                        {
                            success = false;
                            string mismatchList = string.Join("\n• ", mismatchedFields);
                            MessageBox.Show(
                                "The following updated field(s) were not persisted as expected:\n\n• " + mismatchList + "\n\n" +
                                "Please review the values and retry the update.",
                                "Update Verification Failed",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                        }
                    }

                    if (success)
                    {
                        currentRecord = persistedRecord;
                        baselineRecord = CloneRockData(persistedRecord);
                        unsavedChangesDirty = false;
                    }
                }
                SetProgress(90);

                SetProgress(100);
                // Hide progress bar
                HideProgressBar();

                if (success)
                {
                    // Clear all red/bold highlighting since changes are now saved
                    ClearFieldHighlights();

                    int persistedRecordId = currentRecord?.Id ?? updatedRecord.Id;
                    string persistedRockName = currentRecord?.RockName ?? updatedRecord.RockName ?? string.Empty;
                    DateTime persistedDateModified = currentRecord?.DateModified ?? updatedRecord.DateModified;

                    using (var successDialog = new UpdateSuccessDialog(
                        saveAsNewRecord,
                        persistedRecordId,
                        persistedRockName,
                        changedFields.Count,
                        persistedDateModified))
                    {
                        successDialog.Owner = this;
                        successDialog.ShowDialog(this);
                    }

                    // Reload and refresh the complete saved-record database view.
                    RefreshCompleteDatabase();

                    // Re-select the updated record to keep it active and restore currentRecord.
                    if (cboSavedRecords != null)
                    {
                        for (int i = 0; i < cboSavedRecords.Properties.Items.Count; i++)
                        {
                            ComboBoxItem item = cboSavedRecords.Properties.Items[i] as ComboBoxItem;
                            if (item != null && item.Value == persistedRecordId)
                            {
                                cboSavedRecords.SelectedIndex = i;
                                break;
                            }
                        }
                    }

                    if (dbHelper != null && (currentRecord == null || currentRecord.Id != persistedRecordId))
                    {
                        RockData refreshedRecord = dbHelper.GetRockDataById(persistedRecordId);
                        if (refreshedRecord != null)
                        {
                            currentRecord = refreshedRecord;
                            baselineRecord = CloneRockData(refreshedRecord);
                            unsavedChangesDirty = false;
                        }
                    }

                    PopulateResultsGridWithAllParameters();

                    // Refresh record action button states after update.
                    UpdateRecordActionButtons();
                }
                else
                {
                    MessageBox.Show(
                        "Failed to update the record in the database.\n\n" +
                        "The record may have been deleted by another process.\n\n" +
                        "Please refresh and try again.",
                        "Update Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                // Hide progress bar on error
                HideProgressBar();

                MessageBox.Show(
                    $"Error updating record:\n\n{ex.Message}\n\n{ex.StackTrace}",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Detects which fields have been changed from the currently loaded record
        /// and marks them with bold red text.
        /// </summary>
        /// <returns>List of field names that have been changed</returns>
        private List<string> DetectChangedFields(RockData comparisonRecord = null)
        {
            List<string> changedFields = new List<string>();

            if (isLoadingRecord)
                return changedFields;

            RockData recordToCompare = comparisonRecord ?? baselineRecord ?? currentRecord;
            if (recordToCompare == null)
                return changedFields;

            // Check Rock/Ore Information
            if ((txtRockName.Text ?? "").Trim() != (recordToCompare.RockName ?? "").Trim())
            {
                changedFields.Add("Rock/Ore Name");
                txtRockName.ForeColor = Color.Red;
                txtRockName.Font = new Font(txtRockName.Font, FontStyle.Bold);
            }

            if ((txtAlias.Text ?? "").Trim() != (recordToCompare.Alias ?? "").Trim())
            {
                changedFields.Add("Alias");
                txtAlias.ForeColor = Color.Red;
                txtAlias.Font = new Font(txtAlias.Font, FontStyle.Bold);
            }

            if (!string.Equals(NormalizeRockTypeClassification(txtRockType.Text), NormalizeRockTypeClassification(recordToCompare.RockType), StringComparison.Ordinal))
            {
                changedFields.Add("Type");
            }

            if (!string.Equals(NormalizeRelativeStrength(cboRelativeStrength.Text), NormalizeRelativeStrength(recordToCompare.RelativeStrength), StringComparison.Ordinal))
            {
                changedFields.Add("Relative Strength");
                cboRelativeStrength.ForeColor = Color.Red;
                cboRelativeStrength.Font = new Font(cboRelativeStrength.Font, FontStyle.Bold);
            }

            if (!string.Equals((txtRegion.Text ?? "").Trim(), (recordToCompare.InfoSource ?? "").Trim(), StringComparison.OrdinalIgnoreCase))
            {
                changedFields.Add("Region");
                txtRegion.ForeColor = Color.Red;
                txtRegion.Font = new Font(txtRegion.Font, FontStyle.Bold);
            }

            if (!string.Equals((cboCountry.Text ?? "").Trim().ToUpperInvariant(), (recordToCompare.Country ?? "").Trim().ToUpperInvariant(), StringComparison.Ordinal))
            {
                changedFields.Add("Country");
                cboCountry.ForeColor = Color.Red;
                cboCountry.Font = new Font(cboCountry.Font, FontStyle.Bold);
            }

            // Check Geology and Structure
            if (IsFieldChanged(txtGeologyDensity.Text, recordToCompare.GeologyDensity, "F2"))
            {
                changedFields.Add("Geology Density");
                txtGeologyDensity.ForeColor = Color.Red;
                txtGeologyDensity.Font = new Font(txtGeologyDensity.Font, FontStyle.Bold);
            }

            if (IsFieldChanged(txtRMR.Text, recordToCompare.RMR, "F2"))
            {
                changedFields.Add("RMR");
                txtRMR.ForeColor = Color.Red;
                txtRMR.Font = new Font(txtRMR.Font, FontStyle.Bold);
            }

            if (IsFieldChanged(txtRQD.Text, recordToCompare.RQD, "F2"))
            {
                changedFields.Add("RQD");
                txtRQD.ForeColor = Color.Red;
                txtRQD.Font = new Font(txtRQD.Font, FontStyle.Bold);
            }

            if (IsFieldChanged(txtSpecificVolume.Text, recordToCompare.SpecificDensity, "F2"))
            {
                changedFields.Add("Specific Density");
                txtSpecificVolume.ForeColor = Color.Red;
                txtSpecificVolume.Font = new Font(txtSpecificVolume.Font, FontStyle.Bold);
            }

            if (IsFieldChanged(txtJRC.Text, recordToCompare.JRC, "F2"))
            {
                changedFields.Add("JRC");
                txtJRC.ForeColor = Color.Red;
                txtJRC.Font = new Font(txtJRC.Font, FontStyle.Bold);
            }

            if (IsFieldChanged(txtWeightStrength.Text, recordToCompare.WeightStrength, "F2"))
            {
                changedFields.Add("Weight Strength");
                txtWeightStrength.ForeColor = Color.Red;
                txtWeightStrength.Font = new Font(txtWeightStrength.Font, FontStyle.Bold);
            }

            if (IsFieldChanged(txtBulkStrength.Text, recordToCompare.BulkStrength, "F2"))
            {
                changedFields.Add("Bulk Strength");
                txtBulkStrength.ForeColor = Color.Red;
                txtBulkStrength.Font = new Font(txtBulkStrength.Font, FontStyle.Bold);
            }

            if (IsFieldChanged(txtDistance.Text, recordToCompare.Distance, "F2"))
            {
                changedFields.Add("Distance");
                txtDistance.ForeColor = Color.Red;
                txtDistance.Font = new Font(txtDistance.Font, FontStyle.Bold);
            }

            if ((txtExplosiveName.Text ?? string.Empty) != (recordToCompare.ExplosiveName ?? string.Empty))
            {
                changedFields.Add("Explosive Name");
                txtExplosiveName.ForeColor = Color.Red;
                txtExplosiveName.Font = new Font(txtExplosiveName.Font, FontStyle.Bold);
            }

            if (IsFieldChanged(txtExplosiveDensity.Text, recordToCompare.ExplosiveWeight, "F2"))
            {
                changedFields.Add("Explosive Density");
                txtExplosiveDensity.ForeColor = Color.Red;
                txtExplosiveDensity.Font = new Font(txtExplosiveDensity.Font, FontStyle.Bold);
            }

            if (IsFieldChanged(txtDiameter.Text, recordToCompare.Diameter, "F2"))
                changedFields.Add("Diameter");
            if (IsFieldChanged(txtLength.Text, recordToCompare.Length, "F2"))
                changedFields.Add("Length");
            if (IsFieldChanged(txtLDRatio.Text, recordToCompare.LDRatio, "F2"))
                changedFields.Add("LD Ratio");
            if (IsFieldChanged(txtTotalQ.Text, recordToCompare.TotalQ, "F2"))
                changedFields.Add("Total Q");
            if (IsFieldChanged(txtTotalMass.Text, recordToCompare.TotalMass, "F2"))
                changedFields.Add("Total Mass");
            if (IsFieldChanged(txtDetonationPressure.Text, recordToCompare.DetonationPressure, "F2"))
                changedFields.Add("Detonation Pressure");
            if (IsFieldChanged(txtGasPressure.Text, recordToCompare.GasPressure, "F2"))
                changedFields.Add("Gas Pressure");

            if (!string.IsNullOrWhiteSpace(txtDetonationVelocity.Text))
            {
                changedFields.Add("Detonation Velocity");
                txtDetonationVelocity.ForeColor = Color.Red;
                txtDetonationVelocity.Font = new Font(txtDetonationVelocity.Font, FontStyle.Bold);
            }

            if (IsKInterceptFieldChanged(recordToCompare.KIntercept))
            {
                changedFields.Add("K Intercept");
                txtKIntercept.ForeColor = Color.Red;
                txtKIntercept.Font = new Font(txtKIntercept.Font, FontStyle.Bold);
            }

            if (IsFieldChanged(txtmSlope.Text, recordToCompare.MSlope, "F2"))
            {
                changedFields.Add("m Slope");
                txtmSlope.ForeColor = Color.Red;
                txtmSlope.Font = new Font(txtmSlope.Font, FontStyle.Bold);
            }

            // Check Dynamic Characteristics
            if (IsFieldChanged(txtDynamicYoungsModulus.Text, recordToCompare.DynamicYoungsModulus, "F2"))
            {
                changedFields.Add("Dynamic Young's Modulus");
                txtDynamicYoungsModulus.ForeColor = Color.Red;
                txtDynamicYoungsModulus.Font = new Font(txtDynamicYoungsModulus.Font, FontStyle.Bold);
            }

            // NOTE: Dynamic Bulk Modulus and Dynamic Shear Modulus are calculated fields
            // They are auto-calculated from Young's Modulus and Poisson's Ratio during btnCalculate
            // Therefore they should NOT be flagged as user changes

            if (IsFieldChanged(txtPredictedPPV.Text, recordToCompare.PredictedPPV, "F2"))
            {
                changedFields.Add("Predicted PPV");
                txtPredictedPPV.ForeColor = Color.Red;
                txtPredictedPPV.Font = new Font(txtPredictedPPV.Font, FontStyle.Bold);
            }

            if (IsFieldChanged(txtDynamicPoissonsRatio.Text, recordToCompare.DynamicPoissonsRatio, "F2"))
            {
                changedFields.Add("Dynamic Poisson's Ratio");
                txtDynamicPoissonsRatio.ForeColor = Color.Red;
                txtDynamicPoissonsRatio.Font = new Font(txtDynamicPoissonsRatio.Font, FontStyle.Bold);
            }

            // NOTE: Dynamic P-Wave Velocity and Dynamic S-Wave Velocity are read-only calculated fields
            // They should not be flagged as changed since they are auto-calculated from other values
            // Same applies to Fracture Index which is also calculated

            // Check Local Strengths
            if (IsFieldChanged(txtStaticTensile.Text, recordToCompare.StaticTensile, "F2"))
            {
                changedFields.Add("Static Tensile Strength");
                txtStaticTensile.ForeColor = Color.Red;
                txtStaticTensile.Font = new Font(txtStaticTensile.Font, FontStyle.Bold);
            }

            if (IsFieldChanged(txtStaticCompressive.Text, recordToCompare.StaticCompressive, "F2"))
            {
                changedFields.Add("Static Compressive Strength");
                txtStaticCompressive.ForeColor = Color.Red;
                txtStaticCompressive.Font = new Font(txtStaticCompressive.Font, FontStyle.Bold);
            }

            // NOTE: Dynamic Tensile, Dynamic Compressive, In-Situ Tensile, and In-Situ Compressive
            // are calculated fields and should not be flagged as changed

            if (changedFields.Count > 0)
                unsavedChangesDirty = true;
            else
                unsavedChangesDirty = false;

            UpdateRockNameUnsavedIndicator();
            return changedFields;
        }

        /// <summary>
        /// Helper method to check if a field value has changed from the database value
        /// </summary>
        private List<string> GetChangedFieldDetails()
        {
            RockData baseline = baselineRecord;
            RockData formData = GetRockDataFromForm();
            var changes = new List<string>();

            void AddTextChange(string label, string current, string original)
            {
                current = (current ?? string.Empty).Trim();
                original = (original ?? string.Empty).Trim();
                if (!string.Equals(current, original, StringComparison.OrdinalIgnoreCase))
                    changes.Add($"{label}: '{original}' -> '{current}'");
            }

            void AddNumberChange(string label, double? current, double? original, string format = "F2")
            {
                string currentText = current.HasValue ? current.Value.ToString(format) : "";
                string originalText = original.HasValue ? original.Value.ToString(format) : "";
                if (!string.Equals(currentText, originalText, StringComparison.OrdinalIgnoreCase))
                    changes.Add($"{label}: '{(string.IsNullOrEmpty(originalText) ? "-" : originalText)}' -> '{(string.IsNullOrEmpty(currentText) ? "-" : currentText)}'");
            }

            AddTextChange("Rock/Ore Name", formData.RockName, baseline?.RockName);
            AddTextChange("Alias", formData.Alias, baseline?.Alias);
            AddTextChange("Rock/Ore Type", formData.RockType, baseline?.RockType);
            AddTextChange("Relative Strength", formData.RelativeStrength, baseline?.RelativeStrength);
            AddTextChange("Region", formData.InfoSource, baseline?.InfoSource);
            AddTextChange("Country", formData.Country, baseline?.Country);

            AddNumberChange("Bulk Density", formData.GeologyDensity, baseline?.GeologyDensity);
            AddNumberChange("RMR", formData.RMR, baseline?.RMR);
            AddNumberChange("RQD", formData.RQD, baseline?.RQD);
            AddNumberChange("Specific Volume", formData.SpecificDensity, baseline?.SpecificDensity, "F2");
            AddNumberChange("JRC", formData.JRC, baseline?.JRC);
            AddNumberChange("Weight Strength", formData.WeightStrength, baseline?.WeightStrength);
            AddNumberChange("Bulk Strength", formData.BulkStrength, baseline?.BulkStrength);
            AddNumberChange("Distance", formData.Distance, baseline?.Distance);
            AddTextChange("Explosive Name", formData.ExplosiveName, baseline?.ExplosiveName);
            AddNumberChange("Explosive Density", formData.ExplosiveWeight, baseline?.ExplosiveWeight);
            AddNumberChange("Diameter", formData.Diameter, baseline?.Diameter);
            AddNumberChange("Length", formData.Length, baseline?.Length);
            AddNumberChange("LD Ratio", formData.LDRatio, baseline?.LDRatio);
            AddNumberChange("Total Q", formData.TotalQ, baseline?.TotalQ);
            AddNumberChange("Total Mass", formData.TotalMass, baseline?.TotalMass);
            AddNumberChange("Detonation Velocity", formData.DetonationVelocity, baseline?.DetonationVelocity);
            AddNumberChange("Detonation Pressure", formData.DetonationPressure, baseline?.DetonationPressure);
            AddNumberChange("Gas Pressure", formData.GasPressure, baseline?.GasPressure);
            AddNumberChange("K Intercept", formData.KIntercept, baseline?.KIntercept);
            AddNumberChange("m Slope", formData.MSlope, baseline?.MSlope);

            AddNumberChange("Dynamic Young's Modulus", formData.DynamicYoungsModulus, baseline?.DynamicYoungsModulus);
            AddNumberChange("Dynamic Bulk Modulus", formData.DynamicBulkModulus, baseline?.DynamicBulkModulus);
            AddNumberChange("Dynamic Shear Modulus", formData.DynamicShearModulus, baseline?.DynamicShearModulus);
            AddNumberChange("Dynamic Poisson's Ratio", formData.DynamicPoissonsRatio, baseline?.DynamicPoissonsRatio, "F2");
            AddNumberChange("Dynamic P-Wave Velocity", formData.DynamicPWaveVelocity, baseline?.DynamicPWaveVelocity);
            AddNumberChange("Dynamic S-Wave Velocity", formData.DynamicSWaveVelocity, baseline?.DynamicSWaveVelocity);
            AddNumberChange("Predicted PPV", formData.PredictedPPV, baseline?.PredictedPPV);
            AddNumberChange("Fracture Index", formData.FractureIndex, baseline?.FractureIndex, "F2");

            AddNumberChange("Static Tensile Strength", formData.StaticTensile, baseline?.StaticTensile);
            AddNumberChange("Static Compressive Strength", formData.StaticCompressive, baseline?.StaticCompressive);
            AddNumberChange("Dynamic Tensile Strength", formData.DynamicTensile, baseline?.DynamicTensile);
            AddNumberChange("Dynamic Compressive Strength", formData.DynamicCompressive, baseline?.DynamicCompressive);
            AddNumberChange("In-Situ Tensile Strength", formData.InSituTensile, baseline?.InSituTensile);
            AddNumberChange("In-Situ Compressive Strength", formData.InSituCompressive, baseline?.InSituCompressive);

            return changes;
        }

        private List<string> GetPersistedMismatchFields(RockData expectedRecord, RockData persistedRecord, IEnumerable<string> changedFieldDetails)
        {
            var mismatches = new List<string>();
            if (expectedRecord == null || persistedRecord == null || changedFieldDetails == null)
                return mismatches;

            Dictionary<string, string> expectedValues = BuildPersistenceVerificationValues(expectedRecord);
            Dictionary<string, string> persistedValues = BuildPersistenceVerificationValues(persistedRecord);

            foreach (string fieldDetail in changedFieldDetails)
            {
                string fieldName = ExtractChangedFieldName(fieldDetail);
                if (string.IsNullOrWhiteSpace(fieldName))
                    continue;

                if (!expectedValues.TryGetValue(fieldName, out string expectedValue) ||
                    !persistedValues.TryGetValue(fieldName, out string persistedValue))
                {
                    continue;
                }

                if (!string.Equals(expectedValue, persistedValue, StringComparison.OrdinalIgnoreCase))
                {
                    mismatches.Add(fieldName);
                }
            }

            return mismatches
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        private static string ExtractChangedFieldName(string changeDetail)
        {
            if (string.IsNullOrWhiteSpace(changeDetail))
                return string.Empty;

            int separatorIndex = changeDetail.IndexOf(':');
            return separatorIndex >= 0
                ? changeDetail.Substring(0, separatorIndex).Trim()
                : changeDetail.Trim();
        }

        private static Dictionary<string, string> BuildPersistenceVerificationValues(RockData record)
        {
            return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["Rock/Ore Name"] = NormalizeVerificationText(record?.RockName),
                ["Alias"] = NormalizeVerificationText(record?.Alias),
                ["Rock/Ore Type"] = NormalizeVerificationText(NormalizeRockTypeClassification(record?.RockType)),
                ["Relative Strength"] = NormalizeVerificationText(record?.RelativeStrength),
                ["Region"] = NormalizeVerificationText(record?.InfoSource),
                ["Country"] = NormalizeVerificationText(record?.Country),
                ["Bulk Density"] = FormatVerificationNumber(record?.GeologyDensity),
                ["RMR"] = FormatVerificationNumber(record?.RMR),
                ["RQD"] = FormatVerificationNumber(record?.RQD),
                ["Specific Volume"] = FormatVerificationNumber(record?.SpecificDensity),
                ["JRC"] = FormatVerificationNumber(record?.JRC),
                ["Weight Strength"] = FormatVerificationNumber(record?.WeightStrength),
                ["Bulk Strength"] = FormatVerificationNumber(record?.BulkStrength),
                ["Distance"] = FormatVerificationNumber(record?.Distance),
                ["Explosive Name"] = NormalizeVerificationText(record?.ExplosiveName),
                ["Explosive Density"] = FormatVerificationNumber(record?.ExplosiveWeight),
                ["Diameter"] = FormatVerificationNumber(record?.Diameter),
                ["Length"] = FormatVerificationNumber(record?.Length),
                ["LD Ratio"] = FormatVerificationNumber(record?.LDRatio),
                ["Total Q"] = FormatVerificationNumber(record?.TotalQ),
                ["Total Mass"] = FormatVerificationNumber(record?.TotalMass),
                ["Detonation Velocity"] = FormatVerificationNumber(record?.DetonationVelocity),
                ["Detonation Pressure"] = FormatVerificationNumber(record?.DetonationPressure),
                ["Gas Pressure"] = FormatVerificationNumber(record?.GasPressure),
                ["K Intercept"] = FormatVerificationNumber(record?.KIntercept),
                ["m Slope"] = FormatVerificationNumber(record?.MSlope),
                ["Dynamic Young's Modulus"] = FormatVerificationNumber(record?.DynamicYoungsModulus),
                ["Dynamic Bulk Modulus"] = FormatVerificationNumber(record?.DynamicBulkModulus),
                ["Dynamic Shear Modulus"] = FormatVerificationNumber(record?.DynamicShearModulus),
                ["Dynamic Poisson's Ratio"] = FormatVerificationNumber(record?.DynamicPoissonsRatio, "F2"),
                ["Dynamic P-Wave Velocity"] = FormatVerificationNumber(record?.DynamicPWaveVelocity),
                ["Dynamic S-Wave Velocity"] = FormatVerificationNumber(record?.DynamicSWaveVelocity),
                ["Predicted PPV"] = FormatVerificationNumber(record?.PredictedPPV),
                ["Fracture Index"] = FormatVerificationNumber(record?.FractureIndex, "F2"),
                ["Static Tensile Strength"] = FormatVerificationNumber(record?.StaticTensile),
                ["Static Compressive Strength"] = FormatVerificationNumber(record?.StaticCompressive),
                ["Dynamic Tensile Strength"] = FormatVerificationNumber(record?.DynamicTensile),
                ["Dynamic Compressive Strength"] = FormatVerificationNumber(record?.DynamicCompressive),
                ["In-Situ Tensile Strength"] = FormatVerificationNumber(record?.InSituTensile),
                ["In-Situ Compressive Strength"] = FormatVerificationNumber(record?.InSituCompressive)
            };
        }

        private static string NormalizeVerificationText(string value)
        {
            return (value ?? string.Empty).Trim();
        }

        private static string FormatVerificationNumber(double? value, string format = "F2")
        {
            return value.HasValue ? value.Value.ToString(format) : "-";
        }

        private bool ContainsEnergyDissipationChanges(IEnumerable<string> changedFieldDetails)
        {
            if (changedFieldDetails == null)
                return false;

            string[] energyDissipationFieldNames =
            {
                "Distance",
                "Weight Strength",
                "Bulk Strength",
                "Explosive Name",
                "Explosive Density",
                "Detonation Velocity",
                "K Intercept",
                "m Slope",
                "Diameter",
                "Length",
                "Total Q",
                "Total Mass",
                "Detonation Pressure",
                "Gas Pressure",
                "Explosive Impedance Value"
            };

            foreach (string fieldChange in changedFieldDetails)
            {
                if (string.IsNullOrWhiteSpace(fieldChange))
                    continue;

                int separatorIndex = fieldChange.IndexOf(':');
                string fieldName = separatorIndex >= 0
                    ? fieldChange.Substring(0, separatorIndex).Trim()
                    : fieldChange.Trim();

                foreach (string energyFieldName in energyDissipationFieldNames)
                {
                    if (string.Equals(fieldName, energyFieldName, StringComparison.OrdinalIgnoreCase))
                        return true;
                }
            }

            return false;
        }

        private bool TryApplyExplosiveSaveChoice(RockData record, int? excludeRecordId, out bool includeExplosiveCalculations)
        {
            includeExplosiveCalculations = true;

            if (record == null)
                return false;

            string baseRockName = (txtRockName.Text ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(baseRockName))
            {
                MessageBox.Show("Please enter a Rock/Ore Name before saving.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRockName.Focus();
                return false;
            }

            bool explosiveSelected = (chkExplosive != null && chkExplosive.Checked)
                || HasExplosiveRecordInputs();
            bool hasLoadedRecord = currentRecord != null && currentRecord.Id > 0;
            List<string> changedFieldDetails = GetChangedFieldDetails();
            bool hasChanges = changedFieldDetails.Count > 0;

            if (!explosiveSelected && hasLoadedRecord && hasChanges)
            {
                DialogResult decision;
                using (var saveChoiceDialog = new SaveRockOreChangesDialog(changedFieldDetails))
                {
                    saveChoiceDialog.Owner = this;
                    decision = saveChoiceDialog.ShowDialog(this);
                }

                if (decision == DialogResult.Cancel)
                    return false;

                if (decision == DialogResult.Yes)
                {
                    includeExplosiveCalculations = false;
                    record.RockName = currentRecord.RockName;
                    return true;
                }

                includeExplosiveCalculations = true;
                string requestedName = (txtRockName.Text ?? string.Empty).Trim();
                string candidateName;

                if (!string.IsNullOrWhiteSpace(requestedName) &&
                    !string.Equals(requestedName, currentRecord.RockName, StringComparison.OrdinalIgnoreCase))
                {
                    candidateName = requestedName;
                }
                else
                {
                    candidateName = GetNextAvailableRecordName(currentRecord.RockName, null);
                }

                if (!TryResolveDuplicateNameForSave(candidateName, excludeRecordId, out string resolvedCandidateName))
                    return false;

                record.RockName = resolvedCandidateName;
                txtRockName.Text = record.RockName;
                return true;
            }

            if (explosiveSelected)
            {
                baseRockName = EnsureExplosiveSuffix(baseRockName);
            }

            if (!TryResolveDuplicateNameForSave(baseRockName, excludeRecordId, out string resolvedBaseName))
                return false;

            record.RockName = resolvedBaseName;
            txtRockName.Text = record.RockName;
            return true;
        }

        private bool HasExplosiveRecordInputs()
        {
            return !string.IsNullOrWhiteSpace(txtExplosiveName.Text)
                || !string.IsNullOrWhiteSpace(txtExplosiveDensity.Text)
                || !string.IsNullOrWhiteSpace(txtDetonationVelocity.Text)
                || !string.IsNullOrWhiteSpace(txtDetonationPressure.Text)
                || !string.IsNullOrWhiteSpace(txtGasPressure.Text)
                || !string.IsNullOrWhiteSpace(txtImpedanceValueEnergy.Text)
                || !string.IsNullOrWhiteSpace(txtDiameter.Text)
                || !string.IsNullOrWhiteSpace(txtLength.Text)
                || !string.IsNullOrWhiteSpace(txtLDRatio.Text)
                || !string.IsNullOrWhiteSpace(txtTotalQ.Text)
                || !string.IsNullOrWhiteSpace(txtTotalMass.Text)
                || !string.IsNullOrWhiteSpace(txtWeightStrength.Text)
                || !string.IsNullOrWhiteSpace(txtBulkStrength.Text);
        }

        private bool HasEnergyDissipationValues()
        {
            return HasExplosiveRecordInputs()
                || !string.IsNullOrWhiteSpace(txtDistance.Text)
                || !string.IsNullOrWhiteSpace(txtKIntercept.Text)
                || !string.IsNullOrWhiteSpace(txtmSlope.Text)
                || !string.IsNullOrWhiteSpace(txtPredictedPPV.Text)
                || !string.IsNullOrWhiteSpace(txtFractureIndex.Text);
        }

        private static string EnsureExplosiveSuffix(string rockName)
        {
            if (string.IsNullOrWhiteSpace(rockName))
                return rockName;

            string normalized = RemoveExplosiveSuffix(rockName);
            return $"{normalized}_EXP";
        }

        private static string RemoveExplosiveSuffix(string rockName)
        {
            if (string.IsNullOrWhiteSpace(rockName))
                return rockName;

            string withoutDateSuffix = RemoveDateAndDuplicateSuffix(rockName);
            return System.Text.RegularExpressions.Regex.Replace(
                withoutDateSuffix,
                @"_(?:EXPLOSIVE|EXP)$",
                string.Empty,
                System.Text.RegularExpressions.RegexOptions.IgnoreCase).Trim();
        }

        private static string RemoveDateAndDuplicateSuffix(string recordName)
        {
            if (string.IsNullOrWhiteSpace(recordName))
                return string.Empty;

            string trimmed = recordName.Trim();
            string withoutDateStamps = System.Text.RegularExpressions.Regex.Replace(
                trimmed,
                @"(?:_?\(\d{2}[-/]\d{2}[-/]\d{2}\))+",
                string.Empty,
                System.Text.RegularExpressions.RegexOptions.IgnoreCase);

            return System.Text.RegularExpressions.Regex.Replace(
                withoutDateStamps,
                @"(?:_\d+)+$",
                string.Empty,
                System.Text.RegularExpressions.RegexOptions.IgnoreCase).Trim();
        }

        private static string NormalizeRecordBaseName(string recordName)
        {
            if (string.IsNullOrWhiteSpace(recordName))
                return string.Empty;

            string withoutCopySuffix = System.Text.RegularExpressions.Regex.Replace(
                recordName.Trim(),
                @"\s+copy\s+\d+$",
                string.Empty,
                System.Text.RegularExpressions.RegexOptions.IgnoreCase).Trim();

            return RemoveDateAndDuplicateSuffix(withoutCopySuffix);
        }

        private string GetIncrementedCopyNameIfDuplicate(string requestedName)
        {
            string trimmedRequested = (requestedName ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(trimmedRequested) || dbHelper == null)
                return trimmedRequested;

            List<RockData> allRecords = dbHelper.GetAllRockData() ?? new List<RockData>();
            HashSet<string> existingRoots = new HashSet<string>(
                allRecords
                    .Where(record => !string.IsNullOrWhiteSpace(record?.RockName))
                    .Select(record => RemoveDateAndDuplicateSuffix(record.RockName).Trim()),
                StringComparer.OrdinalIgnoreCase);

            string baseName = System.Text.RegularExpressions.Regex.Replace(
                trimmedRequested,
                @"\s+copy\s+\d+$",
                string.Empty,
                System.Text.RegularExpressions.RegexOptions.IgnoreCase).Trim();

            if (!existingRoots.Contains(baseName))
                return trimmedRequested;

            int copyIndex = 2;
            string candidate;
            do
            {
                candidate = $"{baseName} copy {copyIndex}";
                copyIndex++;
            }
            while (existingRoots.Contains(candidate));

            return candidate;
        }

        private static DateTime GetRecordRecencyUtc(RockData record)
        {
            if (record == null)
                return DateTime.MinValue;

            if (record.DateModified != DateTime.MinValue)
                return record.DateModified.ToUniversalTime();

            if (record.DateCreated != DateTime.MinValue)
                return record.DateCreated.ToUniversalTime();

            return DateTime.MinValue;
        }

        private void NormalizeSavedRockNames()
        {
            if (dbHelper == null)
                return;

            try
            {
                List<RockData> records = dbHelper.GetAllRockData() ?? new List<RockData>();
                if (records.Count == 0)
                    return;

                bool updatedAny = false;
                foreach (RockData record in records)
                {
                    string originalName = (record?.RockName ?? string.Empty).Trim();
                    if (string.IsNullOrWhiteSpace(originalName))
                        continue;

                    bool explosiveRecord = HasExplosiveData(record);
                    string sanitizedName = RockNameSanitizer.SanitizeRockOrMineralText(originalName);
                    string normalizedName = NormalizeExistingRecordNameForStorage(sanitizedName, explosiveRecord);
                    if (string.IsNullOrWhiteSpace(normalizedName))
                        continue;

                    string originalType = (record?.RockType ?? string.Empty).Trim();
                    string sanitizedType = RockNameSanitizer.SanitizeRockOrMineralText(originalType);
                    string normalizedType = NormalizeRockTypeClassification(sanitizedType)
                        ?? sanitizedType?.Trim().ToUpperInvariant();

                    bool nameChanged = !string.Equals(originalName, normalizedName, StringComparison.OrdinalIgnoreCase);
                    bool typeChanged = !string.Equals(originalType, normalizedType, StringComparison.OrdinalIgnoreCase);

                    bool seismicChanged = NormalizeSeismicAttenuationForRecord(record);
                    if (!nameChanged && !typeChanged && !seismicChanged)
                        continue;

                    record.RockName = normalizedName;
                    record.RockType = normalizedType;
                    record.DateModified = DateTime.Now;
                    if (dbHelper.UpdateRockData(record))
                        updatedAny = true;
                }

                if (updatedAny)
                {
                    System.Diagnostics.Debug.WriteLine("Normalized saved rock/mineral names, types, and seismic attenuation constants.");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to normalize saved rock names: {ex.Message}");
            }
        }

        private bool NormalizeSeismicAttenuationForRecord(RockData record)
        {
            if (record == null)
                return false;

            double normalizedK = record.KIntercept ?? 0d;
            if (!double.IsFinite(normalizedK) || normalizedK < MinValidKIntercept || normalizedK > MaxValidKIntercept)
                normalizedK = ResolveDefaultKInterceptForRecord(record);

            double normalizedM = record.MSlope ?? 0d;
            if (!double.IsFinite(normalizedM) || normalizedM < MinValidMSlope || normalizedM > MaxValidMSlope)
                normalizedM = ResolveDefaultMSlopeForRecord(record);

            bool kChanged = !record.KIntercept.HasValue || !NullableEquals(record.KIntercept, normalizedK);
            bool mChanged = !record.MSlope.HasValue || !NullableEquals(record.MSlope, normalizedM);

            if (!kChanged && !mChanged)
                return false;

            record.KIntercept = normalizedK;
            record.MSlope = normalizedM;
            return true;
        }

        private double ResolveDefaultKInterceptForRecord(RockData record)
        {
            string normalizedStrength = NormalizeRelativeStrength(record?.RelativeStrength);
            if (!string.IsNullOrWhiteSpace(normalizedStrength))
                return ClampKIntercept(GetDefaultKIntercept(normalizedStrength));

            string normalizedRockType = NormalizeRockTypeClassification(record?.RockType);
            switch (normalizedRockType)
            {
                case "IGNEOUS":
                    return 400d;
                case "SEDIMENTARY":
                    return 225d;
                case "METAMORPHIC":
                    return 255d;
                case "MINERAL ONLY":
                    return 295d;
                default:
                    return 250d;
            }
        }

        private double ResolveDefaultMSlopeForRecord(RockData record)
        {
            string normalizedStrength = NormalizeRelativeStrength(record?.RelativeStrength);
            if (!string.IsNullOrWhiteSpace(normalizedStrength))
                return ClampMSlope(GetDefaultMSlope(normalizedStrength));

            string normalizedRockType = NormalizeRockTypeClassification(record?.RockType);
            switch (normalizedRockType)
            {
                case "IGNEOUS":
                    return 1.50d;
                case "SEDIMENTARY":
                    return 1.80d;
                case "METAMORPHIC":
                    return 1.55d;
                case "MINERAL ONLY":
                    return 1.68d;
                default:
                    return 1.70d;
            }
        }

        private static double ClampKIntercept(double value)
        {
            return Math.Max(MinValidKIntercept, Math.Min(MaxValidKIntercept, value));
        }

        private static double ClampMSlope(double value)
        {
            return Math.Max(MinValidMSlope, Math.Min(MaxValidMSlope, value));
        }

        private static bool HasExplosiveData(RockData record)
        {
            if (record == null)
                return false;

            return !string.IsNullOrWhiteSpace(record.ExplosiveName)
                || (record.ExplosiveWeight.HasValue && record.ExplosiveWeight.Value > 0)
                || (record.DetonationVelocity.HasValue && record.DetonationVelocity.Value > 0)
                || (record.DetonationPressure.HasValue && record.DetonationPressure.Value > 0)
                || (record.GasPressure.HasValue && record.GasPressure.Value > 0)
                || (record.Diameter.HasValue && record.Diameter.Value > 0)
                || (record.Length.HasValue && record.Length.Value > 0)
                || (record.TotalQ.HasValue && record.TotalQ.Value > 0)
                || (record.TotalMass.HasValue && record.TotalMass.Value > 0)
                || (record.WeightStrength.HasValue && record.WeightStrength.Value > 0)
                || (record.BulkStrength.HasValue && record.BulkStrength.Value > 0);
        }

        private static string NormalizeExistingRecordNameForStorage(string recordName, bool explosiveRecord)
        {
            string normalized = RemoveDateAndDuplicateSuffix(recordName);
            normalized = System.Text.RegularExpressions.Regex.Replace(normalized, @"_{2,}", "_");
            normalized = normalized.Trim().Trim('_');

            if (string.IsNullOrWhiteSpace(normalized))
                return normalized;

            if (explosiveRecord)
                return EnsureExplosiveSuffix(normalized);

            return RemoveExplosiveSuffix(normalized);
        }

        private void RemoveDeprecatedExplosiveRecords()
        {
            if (dbHelper == null)
                return;

            try
            {
                List<RockData> records = dbHelper.GetAllRockData() ?? new List<RockData>();
                if (records.Count == 0)
                    return;

                bool removedAny = false;

                foreach (RockData record in records)
                {
                    string recordName = (record?.RockName ?? string.Empty).Trim();
                    if (string.IsNullOrWhiteSpace(recordName))
                        continue;

                    if (!System.Text.RegularExpressions.Regex.IsMatch(
                        recordName,
                        @"^!?\s*IRON\s+ORE_(?:EXPLOSIVE|EXP)(?:$|_)",
                        System.Text.RegularExpressions.RegexOptions.IgnoreCase))
                    {
                        continue;
                    }

                    if (dbHelper.DeleteRockData(record.Id))
                        removedAny = true;
                }

                if (removedAny)
                {
                    System.Diagnostics.Debug.WriteLine("Removed deprecated explosive-suffix records from RockData.");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to remove deprecated explosive records: {ex.Message}");
            }
        }

        private void RemoveDuplicateOreTypeRecords()
        {
            if (dbHelper == null)
                return;

            try
            {
                List<RockData> records = dbHelper.GetAllRockData() ?? new List<RockData>();
                if (records.Count == 0)
                    return;

                List<RockData> namedRecords = records
                    .Where(record => !string.IsNullOrWhiteSpace(record?.RockName))
                    .OrderByDescending(GetRecordRecencyUtc)
                    .ThenByDescending(record => record.Id)
                    .ToList();

                if (namedRecords.Count == 0)
                    return;

                var keepersByName = new Dictionary<string, RockData>(StringComparer.OrdinalIgnoreCase);
                var duplicatesToDelete = new List<RockData>();

                foreach (RockData record in namedRecords)
                {
                    string normalizedName = NormalizeRecordBaseName(record.RockName);
                    if (string.IsNullOrWhiteSpace(normalizedName))
                    {
                        normalizedName = (record.RockName ?? string.Empty).Trim();
                    }

                    if (keepersByName.ContainsKey(normalizedName))
                    {
                        duplicatesToDelete.Add(record);
                    }
                    else
                    {
                        keepersByName[normalizedName] = record;
                    }
                }

                bool changedAny = false;

                foreach (RockData duplicate in duplicatesToDelete)
                {
                    if (dbHelper.DeleteRockData(duplicate.Id))
                    {
                        changedAny = true;
                    }
                }

                foreach (KeyValuePair<string, RockData> entry in keepersByName)
                {
                    RockData keeper = entry.Value;
                    string desiredName = entry.Key;

                    if (string.IsNullOrWhiteSpace(desiredName))
                    {
                        desiredName = $"Record_{keeper.Id}";
                    }

                    string nextName = GetNextAvailableRecordName(desiredName, keeper.Id);
                    string currentName = (keeper.RockName ?? string.Empty).Trim();

                    if (!string.Equals(currentName, nextName, StringComparison.OrdinalIgnoreCase))
                    {
                        keeper.RockName = nextName;
                        keeper.DateModified = DateTime.Now;
                        if (dbHelper.UpdateRockData(keeper))
                        {
                            changedAny = true;
                        }
                    }
                }

                if (changedAny)
                {
                    System.Diagnostics.Debug.WriteLine("Duplicate ore-type records removed and names normalized.");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to remove duplicate ore-type records: {ex.Message}");
                MessageBox.Show(
                    $"Failed to clean duplicate ore-type records.\n\n{ex.Message}",
                    "Duplicate Cleanup Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void StripExplosiveFields(RockData record)
        {
            record.ExplosiveName = null;
            record.ExplosiveWeight = null;
            record.Diameter = null;
            record.Length = null;
            record.LDRatio = null;
            record.TotalQ = null;
            record.TotalMass = null;
            record.DetonationVelocity = null;
            record.DetonationPressure = null;
            record.GasPressure = null;
            record.ExplosiveImpedance = null;
            record.KIntercept = null;
            record.MSlope = null;
            record.Distance = DefaultDistanceMeters;
            record.WeightStrength = null;
            record.BulkStrength = null;
            record.PredictedPPV = null;
            record.FractureIndex = null;
        }

        private bool TryResolveDuplicateNameForSave(string baseName, int? excludeRecordId, out string resolvedName)
        {
            resolvedName = GetNextAvailableRecordName(baseName, excludeRecordId);

            string normalizedBaseName = NormalizeRecordBaseName(baseName);
            if (string.IsNullOrWhiteSpace(normalizedBaseName))
                normalizedBaseName = (baseName ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(normalizedBaseName))
                normalizedBaseName = "New Record";

            if (string.Equals(resolvedName, normalizedBaseName, StringComparison.OrdinalIgnoreCase))
                return true;

            DialogResult decision = MessageBox.Show(
                $"A duplicate record name was found:\n\n{normalizedBaseName}\n\n" +
                $"Save as '{resolvedName}' instead?",
                "Duplicate Name Found",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (decision != DialogResult.Yes)
                return false;

            return true;
        }

        private string GetNextAvailableRecordName(string baseName, int? excludeRecordId)
        {
            if (dbHelper == null)
                return baseName;

            List<RockData> allRecords = dbHelper.GetAllRockData();
            HashSet<string> existingNames = new HashSet<string>(
                allRecords.Where(record => !excludeRecordId.HasValue || record.Id != excludeRecordId.Value)
                          .Where(record => !string.IsNullOrWhiteSpace(record.RockName))
                          .Select(record => record.RockName.Trim()),
                StringComparer.OrdinalIgnoreCase);

            string normalizedBaseName = NormalizeRecordBaseName(baseName);
            if (string.IsNullOrWhiteSpace(normalizedBaseName))
                normalizedBaseName = (baseName ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(normalizedBaseName))
                normalizedBaseName = "New Record";

            if (!existingNames.Contains(normalizedBaseName))
                return normalizedBaseName;

            int duplicateIndex = 2;
            string candidateName;
            do
            {
                candidateName = $"{normalizedBaseName}_{duplicateIndex}";
                duplicateIndex++;
            }
            while (existingNames.Contains(candidateName));

            return candidateName;
        }

        private static RockData CloneRockData(RockData source)
        {
            if (source == null)
                return null;

            return new RockData
            {
                Id = source.Id,
                RockName = source.RockName,
                Alias = source.Alias,
                RockType = source.RockType,
                RelativeStrength = source.RelativeStrength,
                InfoSource = source.InfoSource,
                Country = source.Country,
                GeologyDensity = source.GeologyDensity,
                RMR = source.RMR,
                RQD = source.RQD,
                SpecificDensity = source.SpecificDensity,
                JRC = source.JRC,
                WeightStrength = source.WeightStrength,
                BulkStrength = source.BulkStrength,
                Distance = source.Distance,
                ExplosiveName = source.ExplosiveName,
                ExplosiveWeight = source.ExplosiveWeight,
                Diameter = source.Diameter,
                Length = source.Length,
                LDRatio = source.LDRatio,
                TotalQ = source.TotalQ,
                TotalMass = source.TotalMass,
                DetonationVelocity = source.DetonationVelocity,
                DetonationPressure = source.DetonationPressure,
                GasPressure = source.GasPressure,
                ExplosiveImpedance = source.ExplosiveImpedance,
                KIntercept = source.KIntercept,
                MSlope = source.MSlope,
                DynamicYoungsModulus = source.DynamicYoungsModulus,
                DynamicBulkModulus = source.DynamicBulkModulus,
                DynamicShearModulus = source.DynamicShearModulus,
                DynamicPoissonsRatio = source.DynamicPoissonsRatio,
                DynamicPWaveVelocity = source.DynamicPWaveVelocity,
                DynamicSWaveVelocity = source.DynamicSWaveVelocity,
                PredictedPPV = source.PredictedPPV,
                FractureIndex = source.FractureIndex,
                StaticTensile = source.StaticTensile,
                StaticCompressive = source.StaticCompressive,
                DynamicTensile = source.DynamicTensile,
                DynamicCompressive = source.DynamicCompressive,
                InSituTensile = source.InSituTensile,
                InSituCompressive = source.InSituCompressive,
                DateCreated = source.DateCreated,
                DateModified = source.DateModified
            };
        }

        private static string NormalizeRockTypeClassification(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            string normalized = value.Trim().ToUpperInvariant();
            if (normalized == "IGNEOUS" || normalized == "SEDIMENTARY" || normalized == "METAMORPHIC")
                return normalized;

            if (normalized == "ORE" || normalized == "INDUSTRIAL MINERAL" || normalized.Contains("MINERAL", StringComparison.Ordinal))
                return "MINERAL ONLY";

            return "MINERAL ONLY";
        }

        private string ResolveRelativeStrengthForRecord(RockData record)
        {
            string normalizedStrength = NormalizeRelativeStrength(record?.RelativeStrength);
            if (!string.IsNullOrWhiteSpace(normalizedStrength))
                return normalizedStrength;

            string recordName = (record?.RockName ?? string.Empty).Trim();
            if (!string.IsNullOrWhiteSpace(recordName) && rockPropsDb != null)
            {
                RockPropertyData catalogMatch = rockPropsDb.GetByName(recordName);
                normalizedStrength = NormalizeRelativeStrength(catalogMatch?.Category);
                if (!string.IsNullOrWhiteSpace(normalizedStrength))
                    return normalizedStrength;
            }

            return string.Empty;
        }

        private static string NormalizeRelativeStrength(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            string normalized = value.Trim().ToUpperInvariant();
            if (normalized == "SOFT" || normalized == "MEDIUM" || normalized == "HARD")
                return normalized;

            return null;
        }

        private static double? ParseNullable(string text)
        {
            return double.TryParse((text ?? string.Empty).Trim(), out double value) ? value : (double?)null;
        }

        private bool IsFieldChanged(string fieldText, double? databaseValue, string format)
        {
            // Trim the field text to handle any whitespace issues
            fieldText = (fieldText ?? "").Trim();

            // If field is empty
            if (string.IsNullOrWhiteSpace(fieldText))
            {
                // Changed if database had a value
                return databaseValue.HasValue;
            }

            // If field has a value
            if (double.TryParse(fieldText, out double fieldValue))
            {
                // Changed if database had no value
                if (!databaseValue.HasValue)
                    return true;

                // Format both values using the same format string for comparison
                string fieldFormatted = fieldValue.ToString(format);
                string dbFormatted = databaseValue.Value.ToString(format);

                // If the formatted strings match exactly, no change
                if (fieldFormatted == dbFormatted)
                    return false;

                // Additional check: parse both formatted strings and compare with small tolerance
                // This handles edge cases where formatting might differ slightly
                if (double.TryParse(fieldFormatted, out double fieldFormattedValue) &&
                    double.TryParse(dbFormatted, out double dbFormattedValue))
                {
                    // Use a small epsilon for comparison in two-decimal mode.
                    double epsilon = 0.01;
                    return Math.Abs(fieldFormattedValue - dbFormattedValue) > epsilon;
                }

                // If we can't parse, fall back to string comparison
                return fieldFormatted != dbFormatted;
            }

            return false;
        }

        /// <summary>
        /// Clears the bold red text styling from all fields
        /// </summary>
        private void ClearFieldHighlights()
        {
            // Create default font (regular style)
            Font regularFont = new Font("Tahoma", 8F, FontStyle.Regular);

            // Rock/Ore Information
            txtRockName.ForeColor = Color.Black;
            txtRockName.Font = new Font(txtRockName.Font, FontStyle.Bold);
            txtAlias.ForeColor = Color.Black;
            txtAlias.Font = regularFont;
            txtRockType.ForeColor = Color.Black;
            txtRockType.Font = regularFont;
            cboRelativeStrength.ForeColor = Color.Black;
            cboRelativeStrength.Font = regularFont;
            txtRegion.ForeColor = Color.Black;
            txtRegion.Font = regularFont;
            cboCountry.ForeColor = Color.Black;
            cboCountry.Font = regularFont;

            // Geology and Structure
            txtGeologyDensity.ForeColor = Color.Black;
            txtGeologyDensity.Font = regularFont;
            txtRMR.ForeColor = Color.Black;
            txtRMR.Font = regularFont;
            txtRQD.ForeColor = Color.Black;
            txtRQD.Font = regularFont;
            txtSpecificVolume.ForeColor = Color.Black;
            txtSpecificVolume.Font = regularFont;
            txtJRC.ForeColor = Color.Black;
            txtJRC.Font = regularFont;
            txtWeightStrength.ForeColor = Color.Black;
            txtWeightStrength.Font = regularFont;
            txtBulkStrength.ForeColor = Color.Black;
            txtBulkStrength.Font = regularFont;
            txtDistance.ForeColor = Color.Black;
            txtDistance.Font = regularFont;
            txtExplosiveName.ForeColor = Color.Black;
            txtExplosiveName.Font = regularFont;
            txtExplosiveDensity.ForeColor = Color.Black;
            txtExplosiveDensity.Font = regularFont;
            txtDetonationVelocity.ForeColor = Color.Black;
            txtDetonationVelocity.Font = regularFont;
            txtKIntercept.ForeColor = Color.Black;
            txtKIntercept.Font = regularFont;
            txtmSlope.ForeColor = Color.Black;
            txtmSlope.Font = regularFont;

            // Dynamic Characteristics
            txtDynamicYoungsModulus.ForeColor = Color.Black;
            txtDynamicYoungsModulus.Font = regularFont;
            txtDynamicBulkModulus.ForeColor = Color.Black;
            txtDynamicBulkModulus.Font = regularFont;
            txtDynamicShearModulus.ForeColor = Color.Black;
            txtDynamicShearModulus.Font = regularFont;
            txtDynamicPoissonsRatio.ForeColor = Color.Black;
            txtDynamicPoissonsRatio.Font = regularFont;
            txtFractureIndex.ForeColor = Color.Black;
            txtFractureIndex.Font = regularFont;
            txtDynamicPWaveVelocity.ForeColor = Color.Black;
            txtDynamicPWaveVelocity.Font = regularFont;
            txtDynamicSWaveVelocity.ForeColor = Color.Black;
            txtDynamicSWaveVelocity.Font = regularFont;
            txtPredictedPPV.ForeColor = Color.Black;
            txtPredictedPPV.Font = regularFont;

            // Local Strengths
            txtStaticTensile.ForeColor = Color.Black;
            txtStaticTensile.Font = regularFont;
            txtStaticCompressive.ForeColor = Color.Black;
            txtStaticCompressive.Font = regularFont;
            txtDynamicTensile.ForeColor = Color.Black;
            txtDynamicTensile.Font = regularFont;
            txtDynamicCompressive.ForeColor = Color.Black;
            txtDynamicCompressive.Font = regularFont;
            txtInSituTensile.ForeColor = Color.Black;
            txtInSituTensile.Font = regularFont;
            txtInSituCompressive.ForeColor = Color.Black;
            txtInSituCompressive.Font = regularFont;
        }

        private void btnDeleteRecord_Click(object sender, EventArgs e)
        {
            try
            {
                if (dbHelper == null)
                {
                    MessageBox.Show("Database helper is not initialized.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (currentRecord == null || currentRecord.Id == 0)
                {
                    RockData matchingRecord = FindMatchingRecord(txtRockName.Text);
                    if (matchingRecord == null)
                    {
                        MessageBox.Show("Please select or enter the name of a record to delete.", "No Record Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    currentRecord = matchingRecord;
                    baselineRecord = CloneRockData(matchingRecord);
                }

                DialogResult result = MessageBox.Show(
                    $"Are you sure you want to delete the record '{currentRecord.RockName}'?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    // Show progress bar
                    ShowProgressBar();
                    SetProgress(25);

                    bool success = dbHelper.DeleteRockData(currentRecord.Id);
                    SetProgress(success ? 100 : 75);

                    // Hide progress bar
                    HideProgressBar();

                    if (success)
                    {
                        MessageBox.Show("Record deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearAllFields();

                        // Set default values for distance fields
                        txtDistance.Text = "1.00";

                        RefreshCompleteDatabase();

                        // Refresh record action button states after delete (no record loaded).
                        UpdateRecordActionButtons();
                    }
                    else
                    {
                        MessageBox.Show("Failed to delete record.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                // Hide progress bar on error
                HideProgressBar();
                MessageBox.Show($"Error deleting record: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadRecord(int id)
        {
            try
            {
                if (dbHelper == null)
                    return;

                SetProgress(30);
                currentRecord = dbHelper.GetRockDataById(id);

                if (currentRecord != null)
                {
                    // Set flag to prevent auto-calculations and change detection during load
                    isLoadingRecord = true;
                    unsavedChangesDirty = false;

                    // Clear any field highlights before loading
                    ClearFieldHighlights();
                    SetProgress(40);

                    // Rock/Ore Information
                    txtRockName.Text = currentRecord.RockName ?? "";
                    txtAlias.Text = currentRecord.Alias ?? "";
                    txtRockType.EditValue = NormalizeRockTypeClassification(currentRecord.RockType) ?? string.Empty;
                    cboRelativeStrength.EditValue = ResolveRelativeStrengthForRecord(currentRecord);
                    txtRegion.EditValue = string.IsNullOrWhiteSpace(currentRecord.InfoSource)
                        ? null
                        : currentRecord.InfoSource.Trim().ToUpperInvariant();
                    PopulateCountriesForRegion(txtRegion.Text);
                    cboCountry.EditValue = string.IsNullOrWhiteSpace(currentRecord.Country)
                        ? null
                        : currentRecord.Country.Trim().ToUpperInvariant();

                    SetProgress(55);

                    // Geology and Structure
                    txtGeologyDensity.Text = currentRecord.GeologyDensity?.ToString("F2") ?? "";
                    txtRMR.Text = currentRecord.RMR?.ToString("F2") ?? "";
                    txtRQD.Text = currentRecord.RQD?.ToString("F2") ?? "";
                    txtSpecificVolume.Text = currentRecord.SpecificDensity?.ToString("F2") ?? "";
                    txtJRC.Text = currentRecord.JRC?.ToString("F2") ?? "";
                    txtWeightStrength.Text = currentRecord.WeightStrength?.ToString("F2") ?? "";
                    txtBulkStrength.Text = currentRecord.BulkStrength?.ToString("F2") ?? "";
                    if (!currentRecord.Distance.HasValue || currentRecord.Distance.Value <= 0)
                    {
                        currentRecord.Distance = DefaultDistanceMeters;
                    }
                    txtDistance.Text = currentRecord.Distance?.ToString("F2") ?? DefaultDistanceMeters.ToString("F2");
                    txtExplosiveName.Text = currentRecord.ExplosiveName ?? "";
                    UpdateExplosiveSelectionCheckbox();
                    txtExplosiveDensity.Text = currentRecord.ExplosiveWeight?.ToString("F2") ?? "";
                    txtDiameter.Text = currentRecord.Diameter?.ToString("F2") ?? "";
                    txtLength.Text = currentRecord.Length?.ToString("F2") ?? "";
                    txtLDRatio.Text = currentRecord.LDRatio?.ToString("F2") ?? "";
                    txtTotalQ.Text = currentRecord.TotalQ?.ToString("F2") ?? "";
                    txtTotalMass.Text = currentRecord.TotalMass?.ToString("F2") ?? "";
                    txtDetonationVelocity.Text = currentRecord.DetonationVelocity?.ToString("F2") ?? "";
                    txtDetonationPressure.Text = currentRecord.DetonationPressure?.ToString("F2") ?? "";
                    txtGasPressure.Text = currentRecord.GasPressure?.ToString("F2") ?? "";
                    txtImpedanceValueEnergy.Text = currentRecord.ExplosiveImpedance?.ToString("F2") ?? "";
                    RockPropertyData catalogRockForRanges = rockPropsDb?.GetByName(currentRecord.RockName ?? string.Empty);
                    ConfigureKInterceptRangeSelection(
                        catalogRockForRanges?.KIntercept,
                        catalogRockForRanges?.MSlope,
                        "TYPICAL",
                        currentRecord.KIntercept,
                        currentRecord.MSlope,
                        currentRecord.RelativeStrength,
                        currentRecord.RockType);

                    SetProgress(70);

                    // Dynamic Characteristics
                    txtDynamicYoungsModulus.Text = currentRecord.DynamicYoungsModulus?.ToString("F2") ?? "";
                    txtDynamicBulkModulus.Text = currentRecord.DynamicBulkModulus?.ToString("F2") ?? "";
                    txtDynamicShearModulus.Text = currentRecord.DynamicShearModulus?.ToString("F2") ?? "";
                    txtDynamicPoissonsRatio.Text = currentRecord.DynamicPoissonsRatio?.ToString("F2") ?? "";
                    txtDynamicPWaveVelocity.Text = currentRecord.DynamicPWaveVelocity?.ToString("F2") ?? "";
                    txtDynamicSWaveVelocity.Text = currentRecord.DynamicSWaveVelocity?.ToString("F2") ?? "";
                    if (currentRecord.DynamicPWaveVelocity.HasValue)
                    {
                        txtPWaveVelocity.Text = currentRecord.DynamicPWaveVelocity.Value.ToString("F2");
                    }
                    TryCalculateImpedanceValue();
                    txtPredictedPPV.Text = currentRecord.PredictedPPV?.ToString("F2") ?? "";
                    TryCalculateStressMpa();
                    txtFractureIndex.Text = currentRecord.FractureIndex?.ToString("F2") ?? "";

                    // Local Strengths
                    txtStaticTensile.Text = currentRecord.StaticTensile?.ToString("F2") ?? "";
                    txtStaticCompressive.Text = currentRecord.StaticCompressive?.ToString("F2") ?? "";
                    txtDynamicTensile.Text = currentRecord.DynamicTensile?.ToString("F2") ?? "";
                    txtDynamicCompressive.Text = currentRecord.DynamicCompressive?.ToString("F2") ?? "";
                    txtInSituTensile.Text = currentRecord.InSituTensile?.ToString("F2") ?? "";
                    txtInSituCompressive.Text = currentRecord.InSituCompressive?.ToString("F2") ?? "";

                    SetProgress(90);

                    // Capture the exact loaded form state as the no-change baseline.
                    baselineRecord = GetRockDataFromForm();
                    baselineRecord.Id = currentRecord.Id;
                    baselineRecord.DateCreated = currentRecord.DateCreated;
                    baselineRecord.DateModified = currentRecord.DateModified;

                    // Enable record-dependent action buttons now that a record is loaded.
                    UpdateRecordActionButtons();

                    // NOTE: Keep isLoadingRecord = true while triggering calculations
                    // This prevents the calculations from being detected as user changes
                }
            }
            catch (Exception ex)
            {
                isLoadingRecord = false; // Ensure flag is reset even on error
                MessageBox.Show($"Error loading record: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private RockData GetRockDataFromForm()
        {
            var rockData = new RockData
            {
                // Rock/Ore Information
                RockName = string.IsNullOrWhiteSpace(txtRockName.Text) ? null : txtRockName.Text,
                Alias = string.IsNullOrWhiteSpace(txtAlias.Text) ? null : txtAlias.Text,
                RockType = NormalizeRockTypeClassification(txtRockType.Text),
                RelativeStrength = NormalizeRelativeStrength(cboRelativeStrength.Text),
                Region = string.IsNullOrWhiteSpace(txtRegion.Text)
                    ? null
                    : txtRegion.Text.Trim().ToUpperInvariant(),
                Country = string.IsNullOrWhiteSpace(cboCountry.Text)
                    ? null
                    : cboCountry.Text.Trim().ToUpperInvariant(),

                // Geology and Structure
                GeologyDensity = double.TryParse(txtGeologyDensity.Text, out double gd) ? gd : (double?)null,
                RMR = double.TryParse(txtRMR.Text, out double rmr) ? rmr : (double?)null,
                RQD = double.TryParse(txtRQD.Text, out double rqd) ? rqd : (double?)null,
                SpecificDensity = double.TryParse(txtSpecificVolume.Text, out double sd) ? sd : (double?)null,
                JRC = double.TryParse(txtJRC.Text, out double jrc) ? jrc : (double?)null,
                WeightStrength = double.TryParse(txtWeightStrength.Text, out double ws) ? ws : (double?)null,
                BulkStrength = double.TryParse(txtBulkStrength.Text, out double bs) ? bs : (double?)null,
                Distance = GetDistanceOrDefault(applyToTextBox: true),
                ExplosiveName = string.IsNullOrWhiteSpace(txtExplosiveName.Text) ? null : txtExplosiveName.Text.Trim(),
                ExplosiveWeight = double.TryParse(txtExplosiveDensity.Text, out double explosiveWeight) ? explosiveWeight : (double?)null,
                Diameter = double.TryParse(txtDiameter.Text, out double diameter) ? diameter : (double?)null,
                Length = double.TryParse(txtLength.Text, out double length) ? length : (double?)null,
                LDRatio = double.TryParse(txtLDRatio.Text, out double ldRatio) ? ldRatio : (double?)null,
                TotalQ = double.TryParse(txtTotalQ.Text, out double totalQ) ? totalQ : (double?)null,
                TotalMass = double.TryParse(txtTotalMass.Text, out double totalMass) ? totalMass : (double?)null,
                DetonationVelocity = double.TryParse(txtDetonationVelocity.Text, out double detonationVelocity) ? detonationVelocity : (double?)null,
                DetonationPressure = double.TryParse(txtDetonationPressure.Text, out double detonationPressure) ? detonationPressure : (double?)null,
                GasPressure = double.TryParse(txtGasPressure.Text, out double gasPressure) ? gasPressure : (double?)null,
                ExplosiveImpedance = double.TryParse(txtImpedanceValueEnergy.Text, out double explosiveImpedance) ? explosiveImpedance : (double?)null,
                KIntercept = TryGetSelectedKInterceptValue(out double kIntercept) ? kIntercept : (double?)null,
                MSlope = double.TryParse(txtmSlope.Text, out double mSlope) ? mSlope : (double?)null,

                // Dynamic Characteristics
                DynamicYoungsModulus = double.TryParse(txtDynamicYoungsModulus.Text, out double dym) ? dym : (double?)null,
                DynamicBulkModulus = double.TryParse(txtDynamicBulkModulus.Text, out double dbm) ? dbm : (double?)null,
                DynamicShearModulus = double.TryParse(txtDynamicShearModulus.Text, out double dsm) ? dsm : (double?)null,
                DynamicPoissonsRatio = double.TryParse(txtDynamicPoissonsRatio.Text, out double dpr) ? dpr : (double?)null,
                DynamicPWaveVelocity = double.TryParse(txtDynamicPWaveVelocity.Text, out double dpv) ? dpv : (double?)null,
                DynamicSWaveVelocity = double.TryParse(txtDynamicSWaveVelocity.Text, out double dsv) ? dsv : (double?)null,
                PredictedPPV = double.TryParse(txtPredictedPPV.Text, out double ppv) ? ppv : (double?)null,
                FractureIndex = double.TryParse(txtFractureIndex.Text, out double fi) ? fi : (double?)null,

                // Local Strengths
                StaticTensile = double.TryParse(txtStaticTensile.Text, out double st) ? st : (double?)null,
                StaticCompressive = double.TryParse(txtStaticCompressive.Text, out double sc) ? sc : (double?)null,
                DynamicTensile = double.TryParse(txtDynamicTensile.Text, out double dt) ? dt : (double?)null,
                DynamicCompressive = double.TryParse(txtDynamicCompressive.Text, out double dc) ? dc : (double?)null,
                InSituTensile = double.TryParse(txtInSituTensile.Text, out double ist) ? ist : (double?)null,
                InSituCompressive = double.TryParse(txtInSituCompressive.Text, out double isc) ? isc : (double?)null
            };

            // Debug logging to verify all fields are captured
            System.Diagnostics.Debug.WriteLine("=== GetRockDataFromForm - Capturing Data ===");
            System.Diagnostics.Debug.WriteLine($"Rock/Ore Info: Name={rockData.RockName}, Alias={rockData.Alias}, Type={rockData.RockType}, Strength={rockData.RelativeStrength}, Source={rockData.InfoSource}");
            System.Diagnostics.Debug.WriteLine($"Geology: Density={rockData.GeologyDensity}, RMR={rockData.RMR}, RQD={rockData.RQD}, SpecDensity={rockData.SpecificDensity}, JRC={rockData.JRC}");
            System.Diagnostics.Debug.WriteLine($"Dynamic: YM={rockData.DynamicYoungsModulus}, BM={rockData.DynamicBulkModulus}, SM={rockData.DynamicShearModulus}, PR={rockData.DynamicPoissonsRatio}");
            System.Diagnostics.Debug.WriteLine($"Wave Velocities: Vp={rockData.DynamicPWaveVelocity}, Vs={rockData.DynamicSWaveVelocity}, FI={rockData.FractureIndex}");
            System.Diagnostics.Debug.WriteLine($"Strengths: StaticT={rockData.StaticTensile}, StaticC={rockData.StaticCompressive}, DynT={rockData.DynamicTensile}, DynC={rockData.DynamicCompressive}");
            System.Diagnostics.Debug.WriteLine($"In-Situ: InSituT={rockData.InSituTensile}, InSituC={rockData.InSituCompressive}");

            return rockData;
        }

        private void ClearAllFields()
        {
            currentRecord = null;
            baselineRecord = null;
            unsavedChangesDirty = false;
            previousYoungsModulus = string.Empty;
            previousPoissonsRatio = string.Empty;
            previousDensity = string.Empty;
            previousPWaveVelocity = string.Empty;
            previousSWaveVelocity = string.Empty;
            previousVelocityDensity = string.Empty;

            // Rock/Ore Information
            txtRockName.Clear();
            txtAlias.Clear();
            txtRockType.Clear();
            cboRelativeStrength.EditValue = null;
            txtRegion.EditValue = null;
            cboCountry.RegionFilter = null;
            cboCountry.EditValue = null;

            // Geology and Structure
            txtGeologyDensity.Clear();
            txtRMR.Clear();
            txtRQD.Clear();
            txtSpecificVolume.Clear();
            txtJRC.Clear();
            txtWeightStrength.Clear();
            txtBulkStrength.Clear();
            txtDistance.Text = "1.00";
            txtExplosiveName.Clear();
            txtExplosiveDensity.Clear();
            txtDiameter.Clear();
            txtLength.Clear();
            txtLDRatio.Clear();
            txtTotalQ.Clear();
            txtTotalMass.Clear();
            txtChargePerDelay.Clear();
            txtDetonationVelocity.Clear();
            txtDetonationPressure.Clear();
            txtGasPressure.Clear();
            txtImpedanceValueEnergy.Clear();
            txtKIntercept.Clear();
            txtmSlope.Clear();

            // Dynamic Characteristics
            txtDynamicYoungsModulus.Clear();
            txtDynamicBulkModulus.Clear();
            txtDynamicShearModulus.Clear();
            txtDynamicPoissonsRatio.Clear();
            txtFractureIndex.Clear();
            txtDynamicPWaveVelocity.Clear();
            txtDynamicSWaveVelocity.Clear();
            txtImpedanceValue.Clear();
            txtImpedanceValueEnergy.Clear();
            txtPredictedPPV.Clear();
            txtStressMPa.Clear();
            txtStressBoreholePressure.Clear();
            txtGasPressureSetDistance?.Clear();

            // Local Strengths
            txtStaticTensile.Clear();
            txtStaticCompressive.Clear();
            txtDynamicTensile.Clear();
            txtDynamicCompressive.Clear();
            txtInSituTensile.Clear();
            txtInSituCompressive.Clear();

            // Calculate Wave Velocities section
            txtYoungsModulus.Clear();
            txtPoissonsRatio.Clear();
            txtDensity.Clear();
            txtDistance.Text = "1.00";

            // Calculate Modulus from Wave Velocities section
            txtPWaveVelocity.Clear();
            txtSWaveVelocity.Clear();
            txtVelocityDensity.Clear();

            // Clear every remaining editor recursively so newly added fields cannot be missed.
            ClearAllEditorControls(this);
            txtDistance.Text = DefaultDistanceMeters.ToString("F2");

            // Clear results grid
            resultsData.Clear();

            // Update action button states (no record loaded now).
            UpdateRecordActionButtons();

            // Set focus to Rock/Ore Name for new record entry
            txtRockName.Focus();
        }

        private static void ClearAllEditorControls(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is DevExpress.XtraEditors.BaseEdit editor)
                {
                    editor.EditValue = null;
                }

                if (control.HasChildren)
                {
                    ClearAllEditorControls(control);
                }
            }
        }

        private void txtGeologyDensity_TextChanged(object sender, EventArgs e)
        {
            // Prevent circular propagation and auto-calculations during record loading
            if (isUpdatingDensity || isLoadingRecord)
                return;

            // Auto-calculate Specific Volume when Bulk Density is entered
            // Note: This calculation should happen regardless of isUpdatingDensity flag
            if (double.TryParse(txtGeologyDensity.Text, out double bulkDensity) && bulkDensity > 0)
            {
                // Validate bulk density range: 1500-10500 kg/m³
                if (bulkDensity < 1500 || bulkDensity > 10500)
                {
                    txtGeologyDensity.Properties.Appearance.BackColor = Color.LightPink;
                    txtSpecificVolume.EditValue = null;
                    return;
                }
                else
                {
                    txtGeologyDensity.Properties.Appearance.BackColor = SystemColors.Window;
                }

                try
                {
                    double specificVolume = CalculateSpecificVolume(bulkDensity);
                    txtSpecificVolume.Text = specificVolume.ToString("F2");
                }
                catch (ArgumentException)
                {
                    txtSpecificVolume.Clear();
                }

                // Propagate to Velocity Density field
                isUpdatingDensity = true;
                txtVelocityDensity.Text = bulkDensity.ToString("F2");
                txtDensity.Text = bulkDensity.ToString("F2");
                isUpdatingDensity = false;

                TryCalculateImpedanceValue();
                TryCalculateStressMpa();
            }
            else
            {
                txtGeologyDensity.Properties.Appearance.BackColor = SystemColors.Window;
                txtSpecificVolume.EditValue = null;

                // Clear the Velocity Density field as well
                if (!isUpdatingDensity)
                {
                    isUpdatingDensity = true;
                    txtVelocityDensity.Clear();
                    txtDensity.Clear();
                    isUpdatingDensity = false;
                }

                TryCalculateImpedanceValue();
                TryCalculateStressMpa();
            }
        }

        private void txtPredictedPPV_TextChanged(object sender, EventArgs e)
        {
            if (isLoadingRecord)
                return;

            TryCalculateStressMpa();
        }

        private void txtGeologyDensity_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            // Validate bulk density range when user leaves the field
            if (!string.IsNullOrWhiteSpace(txtGeologyDensity.Text))
            {
                if (double.TryParse(txtGeologyDensity.Text, out double bulkDensity))
                {
                    if (bulkDensity < 1500 || bulkDensity > 10500)
                    {
                        MessageBox.Show(
                            $"Bulk Density must be between 1500 and 10500 kg/m³.\n\n" +
                            $"Current value: {bulkDensity:F2} kg/m³\n\n" +
                            "Typical ranges:\n" +
                            "• Coal: 1200-1500 kg/m³\n" +
                            "• Limestone: 2300-2700 kg/m³\n" +
                            "• Granite: 2600-2700 kg/m³\n" +
                            "• Basalt: 2800-3000 kg/m³\n" +
                            "• Iron Ore (Hematite): 3500-4000 kg/m³\n" +
                            "• High-density Ores: 4000-10500 kg/m³",
                            "Bulk Density Out of Range",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        txtGeologyDensity.Properties.Appearance.BackColor = Color.LightPink;
                        e.Cancel = true; // Keep focus on the field
                    }
                    else
                    {
                        txtGeologyDensity.Properties.Appearance.BackColor = SystemColors.Window;
                    }
                }
            }
            else
            {
                txtGeologyDensity.Properties.Appearance.BackColor = SystemColors.Window;
            }
        }

        private void txtVelocityDensity_TextChanged(object sender, EventArgs e)
        {
            // Prevent circular propagation and auto-propagation during record loading
            if (isUpdatingDensity || isLoadingRecord)
                return;

            // Validate velocity density range: 1500-10500 kg/m³
            if (double.TryParse(txtVelocityDensity.Text, out double density) && density > 0)
            {
                if (density < 1500 || density > 10500)
                {
                    txtVelocityDensity.BackColor = Color.LightPink;
                }
                else
                {
                    txtVelocityDensity.BackColor = SystemColors.Window;
                }

                // Propagate to Geology Density field
                isUpdatingDensity = true;
                txtGeologyDensity.Text = density.ToString("F2");
                txtDensity.Text = density.ToString("F2");
                isUpdatingDensity = false;

                // Calculate Specific Volume since isUpdatingDensity flag blocks the TextChanged handler
                try
                {
                    double specificVolume = CalculateSpecificVolume(density);
                    txtSpecificVolume.Text = specificVolume.ToString("F2");
                }
                catch (ArgumentException)
                {
                    txtSpecificVolume.Clear();
                }
            }
            else
            {
                txtVelocityDensity.BackColor = SystemColors.Window;

                // Clear the Geology Density field as well
                if (!isUpdatingDensity)
                {
                    isUpdatingDensity = true;
                    txtGeologyDensity.Clear();
                    txtDensity.Clear();
                    isUpdatingDensity = false;
                }
            }

            TryCalculateStressMpa();
        }

        private void txtVelocityDensity_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            ValidateVelocityInputRangeOnLeave(
                txtVelocityDensity,
                1500d,
                10500d,
                "Velocity Density",
                out _);

            txtVelocityDensity.BackColor = SystemColors.Window;
            e.Cancel = false;
        }

        private static void FormatTwoDecimalIfNumeric(DevExpress.XtraEditors.TextEdit textEdit)
        {
            if (textEdit == null)
                return;

            string raw = textEdit.Text?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(raw))
                return;

            if (double.TryParse(raw, out double value))
            {
                textEdit.Text = value.ToString("F2");
            }
        }

        private void NormalizeLocalStrengthCalculatedOutputsToTwoDecimals()
        {
            FormatTwoDecimalIfNumeric(txtDynamicTensile);
            FormatTwoDecimalIfNumeric(txtDynamicCompressive);
            FormatTwoDecimalIfNumeric(txtInSituTensile);
            FormatTwoDecimalIfNumeric(txtInSituCompressive);
        }

        private void RecalculateAllLocalStrengthValues()
        {
            if (isLoadingRecord || localStrengthRecalculationInProgress)
                return;

            localStrengthRecalculationInProgress = true;
            try
            {
                TryCalculateDynamicTensileStrength();
                TryCalculateDynamicCompressiveStrength();
                TryCalculateInSituDynamicTensileStrength();
                TryCalculateInSituDynamicCompressiveStrength();
                NormalizeLocalStrengthCalculatedOutputsToTwoDecimals();
            }
            finally
            {
                localStrengthRecalculationInProgress = false;
            }
        }

        private void RefreshAllCalculationsButton_Click(object sender, EventArgs e)
        {
            RecalculateAllCalculations();
        }

        private void RecalculateAllCalculations()
        {
            bool previousLoadingState = isLoadingRecord;
            isLoadingRecord = true;
            try
            {
                if (double.TryParse(txtYoungsModulus?.Text, out double youngsModulus) && youngsModulus > 0)
                    txtDynamicYoungsModulus.Text = youngsModulus.ToString("F2");

                if (double.TryParse(txtPoissonsRatio?.Text, out double poissonsRatio) && poissonsRatio > 0)
                    txtDynamicPoissonsRatio.Text = poissonsRatio.ToString("F2");

                TryCalculateBlastholeCollar();
                TryCalculateLDRatio();
                TryCalculateTotalMass();
                TryCalculateBulkStrength();
                TryCalculateTotalEnergy();
                TryCalculateChargeEnergyPerDelay();
                TryCalculateImpedanceValue();
                TryCalculateScaledDistance();
                TryCalculateScaledTime();
                TryCalculatePredictedPpv();
                TryCalculateStressMpa();
                TryCalculateStressBoreholePressure();

                TryCalculateDynamicTensileStrength();
                TryCalculateDynamicCompressiveStrength();
                TryCalculateInSituDynamicTensileStrength();
                TryCalculateInSituDynamicCompressiveStrength();
                NormalizeLocalStrengthCalculatedOutputsToTwoDecimals();

                ApplyTwoDecimalFormattingToTextEdits(calculationDetailsForm);
            }
            finally
            {
                isLoadingRecord = previousLoadingState;
            }
        }

        private void txtStaticTensile_TextChanged(object sender, EventArgs e)
        {
            RecalculateAllLocalStrengthValues();
        }

        private void txtStaticCompressive_TextChanged(object sender, EventArgs e)
        {
            RecalculateAllLocalStrengthValues();
        }

        private void txtDynamicTensile_TextChanged(object sender, EventArgs e)
        {
            RecalculateAllLocalStrengthValues();
        }

        private void txtDynamicCompressive_TextChanged(object sender, EventArgs e)
        {
            RecalculateAllLocalStrengthValues();
        }

        private void txtPWaveVelocity_TextChanged(object sender, EventArgs e)
        {
            // Skip auto-propagation during record loading
            if (isLoadingRecord)
                return;

            // Propagate P-Wave Velocity to Dynamic Characteristics groupbox
            if (double.TryParse(txtPWaveVelocity.Text, out double vp) && vp > 0)
            {
                txtDynamicPWaveVelocity.Text = vp.ToString("F2");
            }
            else
            {
                txtDynamicPWaveVelocity.Clear();
            }

            TryCalculateImpedanceValue();
            TryCalculateScaledTime();
            TryCalculateStressMpa();
        }

        private void txtDynamicPWaveVelocity_TextChanged(object sender, EventArgs e)
        {
            TryCalculateScaledTime();
            TryCalculateStressMpa();
        }

        private void txtSWaveVelocity_TextChanged(object sender, EventArgs e)
        {
            // Skip auto-propagation during record loading
            if (isLoadingRecord)
                return;

            // Propagate S-Wave Velocity to Dynamic Characteristics groupbox
            if (double.TryParse(txtSWaveVelocity.Text, out double vs) && vs > 0)
            {
                txtDynamicSWaveVelocity.Text = vs.ToString("F2");
            }
            else
            {
                txtDynamicSWaveVelocity.Clear();
            }
        }

        private void txtYoungsModulus_TextChanged(object sender, EventArgs e)
        {
            // Skip auto-propagation during record loading
            if (isLoadingRecord)
                return;

            // Propagate Young's Modulus directly to Dynamic Characteristics groupbox
            if (double.TryParse(txtYoungsModulus.Text, out double youngsModulus) && youngsModulus > 0)
            {
                txtDynamicYoungsModulus.Text = youngsModulus.ToString("F2");
            }
            else
            {
                txtDynamicYoungsModulus.Clear();
            }
        }

        private void txtPoissonsRatio_TextChanged(object sender, EventArgs e)
        {
            // Skip auto-propagation during record loading
            if (isLoadingRecord)
                return;

            // Propagate Poisson's Ratio directly to Dynamic Characteristics groupbox
            if (double.TryParse(txtPoissonsRatio.Text, out double poissonsRatio) && poissonsRatio > 0)
            {
                txtDynamicPoissonsRatio.Text = poissonsRatio.ToString("F2");
            }
            else
            {
                txtDynamicPoissonsRatio.Clear();
            }
        }

        private void txtDensity_TextChanged(object sender, EventArgs e)
        {
            // Prevent circular propagation and auto-propagation during record loading
            if (isUpdatingDensity || isLoadingRecord)
                return;

            // Propagate Density to Geology groupbox and velocity calculation section
            if (double.TryParse(txtDensity.Text, out double density) && density > 0)
            {
                isUpdatingDensity = true;
                txtGeologyDensity.Text = density.ToString("F2");
                txtVelocityDensity.Text = density.ToString("F2");
                isUpdatingDensity = false;

                // Calculate Specific Volume since isUpdatingDensity flag blocks the TextChanged handler
                try
                {
                    double specificVolume = CalculateSpecificVolume(density);
                    txtSpecificVolume.Text = specificVolume.ToString("F2");
                }
                catch (ArgumentException)
                {
                    txtSpecificVolume.Clear();
                }
            }
            else
            {
                isUpdatingDensity = true;
                txtGeologyDensity.Clear();
                txtVelocityDensity.Clear();
                isUpdatingDensity = false;
            }
        }

        private void txtRMR_TextChanged(object sender, EventArgs e)
        {
            // Skip auto-calculations during record loading
            if (isLoadingRecord)
                return;

            // Recalculate In-Situ strengths when RMR changes
            TryCalculateInSituDynamicTensileStrength();
            TryCalculateInSituDynamicCompressiveStrength();
        }

        private void txtRQD_TextChanged(object sender, EventArgs e)
        {
            // Skip auto-calculations during record loading
            if (isLoadingRecord)
                return;

            // Recalculate In-Situ strengths when RQD changes
            TryCalculateInSituDynamicTensileStrength();
            TryCalculateInSituDynamicCompressiveStrength();
        }

        private void txtDistance_TextChanged(object sender, EventArgs e)
        {
            if (!isLoadingRecord && currentRecord != null) DetectChangedFields();
            TryCalculatePredictedPpv();
        }

        private double GetDistanceOrDefault(bool applyToTextBox)
        {
            bool hasValidDistance = double.TryParse(txtDistance.Text, out double distance) && distance > 0;
            if (hasValidDistance)
                return distance;

            if (applyToTextBox && txtDistance != null)
            {
                txtDistance.Text = DefaultDistanceMeters.ToString("F2");
            }

            return DefaultDistanceMeters;
        }

        private void txtExplosiveName_TextChanged(object sender, EventArgs e)
        {
            UpdateExplosiveSelectionCheckbox();

            if (!isLoadingRecord)
            {
                string explosiveName = (txtExplosiveName.Text ?? string.Empty).Trim();
                if (string.IsNullOrWhiteSpace(explosiveName))
                {
                    PrepareForNewExplosiveEntry(clearExplosiveName: true, preserveExplosiveName: null);
                }
                else if (!IsExplosiveNameInItems(explosiveName))
                {
                    PrepareForNewExplosiveEntry(clearExplosiveName: true, preserveExplosiveName: explosiveName);
                }
            }

            if (!isLoadingRecord && currentRecord != null) DetectChangedFields();
        }

        private bool IsExplosiveNameInItems(string explosiveName)
        {
            if (string.IsNullOrWhiteSpace(explosiveName) || txtExplosiveName?.Properties?.Items == null)
                return false;

            string normalized = explosiveName.Trim();
            foreach (object item in txtExplosiveName.Properties.Items)
            {
                string itemText = (item?.ToString() ?? string.Empty).Trim();
                if (string.Equals(itemText, normalized, StringComparison.OrdinalIgnoreCase))
                    return true;
            }

            return false;
        }

        private void PrepareForNewExplosiveEntry(bool clearExplosiveName, string preserveExplosiveName = null)
        {
            if (isLoadingRecord)
                return;

            bool previousLoadingState = isLoadingRecord;
            isLoadingRecord = true;
            try
            {
                List<Control> energyControls = GetEnergyDissipationControls().ToList();
                if (energyControls.Count == 0)
                    return;

                foreach (Control control in energyControls)
                {
                    if (control is DevExpress.XtraEditors.TextEdit textEdit)
                    {
                        textEdit.Clear();
                    }
                }

                if (txtDistance != null)
                    txtDistance.Text = DefaultDistanceMeters.ToString("F2");

                if (clearExplosiveName && txtExplosiveName != null)
                {
                    txtExplosiveName.Text = string.IsNullOrWhiteSpace(preserveExplosiveName)
                        ? string.Empty
                        : preserveExplosiveName;
                }

                UpdateExplosiveSelectionCheckbox();
                TryCalculateImpedanceValue();
                TryCalculateTotalMass();
                TryCalculateTotalEnergy();
                TryCalculatePredictedPpv();
            }
            finally
            {
                isLoadingRecord = previousLoadingState;
            }
        }

        private void UpdateExplosiveSelectionCheckbox()
        {
            if (chkExplosive == null)
                return;

            string explosiveName = (txtExplosiveName?.Text ?? string.Empty).Trim();
            bool hasExplosiveSelection = !string.IsNullOrWhiteSpace(explosiveName);
            chkExplosive.EditValue = hasExplosiveSelection;
            chkExplosive.Checked = hasExplosiveSelection;
            chkExplosive.Refresh();
        }

        private bool ShouldCalculateEnergyDissipationForRockSelection()
        {
            if (pendingEnergyDissipationChoice.HasValue)
            {
                bool choice = pendingEnergyDissipationChoice.Value;
                pendingEnergyDissipationChoice = null;
                return choice;
            }

            DialogResult result = MessageBox.Show(
                "Do you want to calculate the explosive parameters in the Energy Dissipation group?",
                "Energy Dissipation Parameters",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            return result == DialogResult.Yes;
        }

        private void SetEnergyDissipationParametersEnabled(bool enabled)
        {
            List<Control> energyControls = GetEnergyDissipationControls().ToList();
            if (energyControls.Count == 0)
                return;

            foreach (Control control in energyControls)
            {
                control.Enabled = enabled;
            }

            if (btnAIExplosiveType != null)
            {
                btnAIExplosiveType.Visible = true;
                btnAIExplosiveType.BringToFront();
            }

            if (chkExplosive != null)
            {
                chkExplosive.Visible = true;
                chkExplosive.BringToFront();
            }

            if (txtPredictedPPV != null)
                txtPredictedPPV.Enabled = enabled;

            if (lblPredictedPPV != null)
                lblPredictedPPV.Enabled = enabled;

            if (txtStressMPa != null)
                txtStressMPa.Enabled = enabled;

            if (lblStressMPa != null)
                lblStressMPa.Enabled = enabled;

            if (txtDistance != null)
            {
                txtDistance.Enabled = enabled;
                txtDistance.Properties.ReadOnly = !enabled;
                txtDistance.Properties.Appearance.BackColor = Color.FromArgb(192, 255, 255);
                txtDistance.Properties.Appearance.ForeColor = enabled ? Color.Black : SystemColors.GrayText;
                txtDistance.Properties.Appearance.Options.UseBackColor = true;
                txtDistance.Properties.Appearance.Options.UseForeColor = true;
            }

            if (lblDistance != null)
            {
                lblDistance.Enabled = enabled;
                lblDistance.Appearance.ForeColor = enabled ? Color.Black : SystemColors.GrayText;
                lblDistance.Appearance.Options.UseForeColor = true;
            }

            if (!enabled)
            {
                PrepareForNewExplosiveEntry(clearExplosiveName: true, preserveExplosiveName: null);
            }

            UpdateExplosiveSelectionCheckbox();

            if (chkExplosive != null)
            {
                chkExplosive.EditValue = enabled;
                chkExplosive.Checked = enabled;
                chkExplosive.Refresh();
            }
        }

        private void txtExplosiveDensity_TextChanged(object sender, EventArgs e)
        {
            if (!isLoadingRecord && currentRecord != null) DetectChangedFields();
            TryCalculateBulkStrength();
            TryCalculateImpedanceValue();
            TryCalculateTotalMass();
        }

        private void txtDiameter_TextChanged(object sender, EventArgs e)
        {
            if (!isLoadingRecord && currentRecord != null) DetectChangedFields();
            TryCalculateLDRatio();
            TryCalculateTotalMass();
            TryCalculateStressBoreholePressure();
        }

        private void txtLength_TextChanged(object sender, EventArgs e)
        {
            if (!isLoadingRecord && currentRecord != null) DetectChangedFields();
            TryCalculateLDRatio();
            TryCalculateTotalMass();
            TryCalculateBlastholeCollar();
        }

        private void txtBlastholeDepth_TextChanged(object sender, EventArgs e)
        {
            TryCalculateBlastholeCollar();
        }

        private void TryCalculateBlastholeCollar()
        {
            bool hasDepth = double.TryParse(txtBlastholeDepth?.Text, out double blastholeDepth);
            bool hasLength = double.TryParse(txtLength?.Text, out double columnLength);

            if (!hasDepth || !hasLength)
            {
                txtBlastholeCollar?.Clear();
                return;
            }

            double blastholeCollar = blastholeDepth - columnLength;
            txtBlastholeCollar.Text = blastholeCollar.ToString("F2");
        }

        private void txtTotalMass_TextChanged(object sender, EventArgs e)
        {
            if (!isLoadingRecord && currentRecord != null) DetectChangedFields();
            TryCalculateTotalEnergy();
            TryCalculatePredictedPpv();
        }

        private void txtChargePerDelay_TextChanged(object sender, EventArgs e)
        {
            if (!isLoadingRecord && currentRecord != null) DetectChangedFields();
            TryCalculateChargeEnergyPerDelay();
            TryCalculateScaledTime();
            TryCalculatePredictedPpv();
        }

        private void txtDetonationVelocity_TextChanged(object sender, EventArgs e)
        {
            if (!isLoadingRecord && currentRecord != null) DetectChangedFields();
            TryCalculateImpedanceValue();
        }

        private void txtKIntercept_TextChanged(object sender, EventArgs e)
        {
            SyncMSlopeToKInterceptSelection();
            if (!isLoadingRecord && currentRecord != null) DetectChangedFields();
            TryCalculatePredictedPpv();
        }

        private void txtmSlope_TextChanged(object sender, EventArgs e)
        {
            if (!isLoadingRecord && currentRecord != null) DetectChangedFields();
            TryCalculatePredictedPpv();
        }

        private void txtWeightStrength_TextChanged(object sender, EventArgs e)
        {
            if (!isLoadingRecord && currentRecord != null && txtWeightStrength != null)
            {
                DetectChangedFields();
            }

            TryCalculateBulkStrength();
            TryCalculateTotalEnergy();
            TryCalculateChargeEnergyPerDelay();
            TryCalculateScaledTime();
        }

        private void txtBulkStrength_TextChanged(object sender, EventArgs e)
        {
            if (!isLoadingRecord && currentRecord != null && txtBulkStrength != null)
            {
                DetectChangedFields();
            }
        }

        private void txtJRC_TextChanged(object sender, EventArgs e)
        {
            // Skip auto-calculations during record loading
            if (isLoadingRecord)
                return;

            // Recalculate In-Situ strengths when JRC changes
            TryCalculateInSituDynamicTensileStrength();
            TryCalculateInSituDynamicCompressiveStrength();
        }

        private void txtDynamicYoungsModulus_TextChanged(object sender, EventArgs e)
        {
            // Skip auto-calculations during record loading
            if (isLoadingRecord)
                return;

            // Recalculate In-Situ strengths when Young's Modulus changes
            TryCalculateInSituDynamicTensileStrength();
            TryCalculateInSituDynamicCompressiveStrength();
        }

        private void txtDynamicBulkModulus_TextChanged(object sender, EventArgs e)
        {
            // Skip auto-calculations during record loading
            if (isLoadingRecord)
                return;

            // Recalculate In-Situ strengths when Bulk Modulus changes
            TryCalculateInSituDynamicTensileStrength();
            TryCalculateInSituDynamicCompressiveStrength();
        }

        private void txtDynamicShearModulus_TextChanged(object sender, EventArgs e)
        {
        }

        private void txtDynamicPoissonsRatio_TextChanged(object sender, EventArgs e)
        {
            // Skip auto-calculations during record loading
            if (isLoadingRecord)
                return;

            // Recalculate In-Situ strengths when Poisson's Ratio changes
            // Note: Dynamic strengths are NOT recalculated here - they only calculate when Static values change
            TryCalculateInSituDynamicTensileStrength();
            TryCalculateInSituDynamicCompressiveStrength();
        }

        private void txtFractureIndex_TextChanged(object sender, EventArgs e)
        {
            // Skip auto-calculations during record loading
            if (isLoadingRecord)
                return;

            // Recalculate In-Situ strengths when Fracture Index changes
            // Note: Dynamic strengths are NOT recalculated here - they only calculate when Static values change
            TryCalculateInSituDynamicTensileStrength();
            TryCalculateInSituDynamicCompressiveStrength();
        }





        /// <summary>
        /// Sets the RMR value in the txtRMR textbox
        /// </summary>
        public void SetRMRValue(int rmrValue)
        {
            txtRMR.Text = rmrValue.ToString();
        }

        /// <summary>
        /// Sets the RQD value in the txtRQD textbox
        /// </summary>
        public void SetRQDValue(double rqdValue)
        {
            txtRQD.Text = rqdValue.ToString("F1");
        }

        /// <summary>
        /// Sets the JRC value in the txtJRC textbox
        /// </summary>
        public void SetJRCValue(double jrcValue)
        {
            txtJRC.Text = jrcValue.ToString("F1");
        }

        /// <summary>
        /// AI-powered RMR recommendation button click handler
        /// </summary>
        private void btnRMR_Click(object sender, EventArgs e)
        {
            ShowProgressBar();
            try
            {
                SetProgress(10);

                // Validate that Rock Name is provided
                if (string.IsNullOrWhiteSpace(txtRockName.Text))
                {
                    MessageBox.Show(
                        "⚠️ Rock Name Required\n\n" +
                        "Please enter a rock or ore name before requesting AI recommendations.\n\n" +
                        "Examples: 'Granite', 'Copper Ore', 'Weathered Basalt', 'Gold-bearing Quartzite'",
                        "AI Recommendation - Rock Name Required",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    txtRockName.Focus();
                    return;
                }

                SetProgress(35);

                // Get AI recommendation
                var recommendation = RockPropertyAI.RecommendRMR(
                    txtRockName.Text,
                    txtRockType.Text,
                    txtAlias.Text);

                SetProgress(70);

                // Show detailed recommendation dialog
                string message =
                    $"🤖 AI-Powered RMR Recommendation\n\n" +
                    $"Rock/Ore: {txtRockName.Text}\n" +
                    $"Type: {txtRockType.Text ?? "Not specified"}\n\n" +
                    $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
                    $"Recommended RMR: {recommendation.value:F0}\n\n" +
                    $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
                    $"AI Analysis:\n{recommendation.reasoning}\n\n" +
                    $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
                    $"Apply this recommendation to RMR field?";

                DialogResult result = MessageBox.Show(
                    message,
                    "AI RMR Recommendation",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information);

                if (result == DialogResult.Yes)
                {
                    txtRMR.Text = recommendation.value.ToString("F0");
                    txtRMR.Focus();
                }

                SetProgress(100);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error generating AI recommendation:\n\n{ex.Message}",
                    "AI Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                HideProgressBar();
            }
        }

        /// <summary>
        /// AI-powered RQD recommendation button click handler
        /// </summary>
        private void btnRQD_Click(object sender, EventArgs e)
        {
            ShowProgressBar();
            try
            {
                SetProgress(10);

                // Validate that Rock Name is provided
                if (string.IsNullOrWhiteSpace(txtRockName.Text))
                {
                    MessageBox.Show(
                        "⚠️ Rock Name Required\n\n" +
                        "Please enter a rock or ore name before requesting AI recommendations.\n\n" +
                        "Examples: 'Granite', 'Copper Ore', 'Weathered Basalt', 'Gold-bearing Quartzite'",
                        "AI Recommendation - Rock Name Required",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    txtRockName.Focus();
                    return;
                }

                SetProgress(35);

                // Get AI recommendation
                var recommendation = RockPropertyAI.RecommendRQD(
                    txtRockName.Text,
                    txtRockType.Text,
                    txtAlias.Text);

                SetProgress(70);

                // Show detailed recommendation dialog
                string message =
                    $"🤖 AI-Powered RQD Recommendation\n\n" +
                    $"Rock/Ore: {txtRockName.Text}\n" +
                    $"Type: {txtRockType.Text ?? "Not specified"}\n\n" +
                    $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
                    $"Recommended RQD: {recommendation.value:F0}%\n\n" +
                    $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
                    $"AI Analysis:\n{recommendation.reasoning}\n\n" +
                    $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
                    $"Apply this recommendation to RQD field?";

                DialogResult result = MessageBox.Show(
                    message,
                    "AI RQD Recommendation",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information);

                if (result == DialogResult.Yes)
                {
                    txtRQD.Text = recommendation.value.ToString("F0");
                    txtRQD.Focus();
                }

                SetProgress(100);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error generating AI recommendation:\n\n{ex.Message}",
                    "AI Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                HideProgressBar();
            }
        }

        /// <summary>
        /// AI-powered JRC recommendation button click handler
        /// </summary>
        private void btnJRC_Click(object sender, EventArgs e)
        {
            ShowProgressBar();
            try
            {
                SetProgress(10);

                // Validate that Rock Name is provided
                if (string.IsNullOrWhiteSpace(txtRockName.Text))
                {
                    MessageBox.Show(
                        "⚠️ Rock Name Required\n\n" +
                        "Please enter a rock or ore name before requesting AI recommendations.\n\n" +
                        "Examples: 'Granite', 'Copper Ore', 'Weathered Basalt', 'Gold-bearing Quartzite'",
                        "AI Recommendation - Rock Name Required",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    txtRockName.Focus();
                    return;
                }

                SetProgress(35);

                // Get AI recommendation
                var recommendation = RockPropertyAI.RecommendJRC(
                    txtRockName.Text,
                    txtRockType.Text,
                    txtAlias.Text);

                SetProgress(70);

                // Show detailed recommendation dialog
                string message =
                    $"🤖 AI-Powered JRC Recommendation\n\n" +
                    $"Rock/Ore: {txtRockName.Text}\n" +
                    $"Type: {txtRockType.Text ?? "Not specified"}\n\n" +
                    $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
                    $"Recommended JRC: {recommendation.value:F0}\n\n" +
                    $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
                    $"AI Analysis:\n{recommendation.reasoning}\n\n" +
                    $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
                    $"Note: JRC typically ranges from 0 (smooth) to 20 (very rough)\n\n" +
                    $"Apply this recommendation to JRC field?";

                DialogResult result = MessageBox.Show(
                    message,
                    "AI JRC Recommendation",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information);

                if (result == DialogResult.Yes)
                {
                    txtJRC.Text = recommendation.value.ToString("F0");
                    txtJRC.Focus();
                }

                SetProgress(100);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error generating AI recommendation:\n\n{ex.Message}",
                    "AI Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                HideProgressBar();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Track whether we temporarily synthesized currentRecord from the form so we can
            // restore the original state afterwards (avoids leaving a stale non-null currentRecord
            // which would break new-record detection and duplicate checks).
            RockData previousRecord = currentRecord;
            bool synthesizedRecord = false;

            if (currentRecord == null)
            {
                // No saved record is loaded, but the form may hold properties the user wants to
                // export/print. If a Rock/Ore Name is present, build an export record from the form.
                if (!string.IsNullOrWhiteSpace(txtRockName.Text))
                {
                    currentRecord = GetRockDataFromForm();
                    synthesizedRecord = true;
                }
                else
                {
                    MessageBox.Show("No record loaded. Please load or create a record first.", "No Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            // Check if Excel is installed
            Type excelType = Type.GetTypeFromProgID("Excel.Application");
            if (excelType == null)
            {
                DialogResult result = MessageBox.Show(
                    "Microsoft Excel is not installed on this computer.\n\n" +
                    "Excel is required to use this export feature. Would you like to:\n" +
                    "- Install Microsoft Excel, or\n" +
                    "- Use an alternative export method?\n\n" +
                    "Click OK to learn more about Excel installation.",
                    "Excel Not Found",
                    MessageBoxButtons.OKCancel,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.OK)
                {
                    try
                    {
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("https://www.microsoft.com/en-us/microsoft-365/excel") { UseShellExecute = true });
                    }
                    catch { }
                }
                return;
            }

            try
            {
                ShowProgressBar();
                SetProgress(1);

                bool excelAlreadyRunning = IsExcelRunning() || IsExcelProcessRunning();
                SetProgress(2);

                bool exportToCurrentWorkbook = false;
                string exportedFilePath = null;

                if (excelAlreadyRunning)
                {
                    DialogResult destinationChoice = MessageBox.Show(
                        "Excel appears to already be open.\n\n" +
                        "Do you want to save this export to the EXISTING open spreadsheet (as a new tab),\n" +
                        "or save to a NEW spreadsheet file?\n\n" +
                        "• Yes = Existing open spreadsheet (new tab)\n" +
                        "• No = New spreadsheet file\n" +
                        "• Cancel = Abort export",
                        "Export Destination",
                        MessageBoxButtons.YesNoCancel,
                        MessageBoxIcon.Question);

                    if (destinationChoice == DialogResult.Cancel)
                        return;

                    SetProgress(3);

                    if (destinationChoice == DialogResult.Yes)
                    {
                        // Always target the currently open Excel instance.
                        // ExportToExcel will add a new worksheet/tab to the active workbook.
                        exportToCurrentWorkbook = true;
                        exportedFilePath = GetActiveWorkbookPath();
                    }
                    else
                    {
                        if (!TryGetNewExcelExportPath(out exportedFilePath))
                            return;
                    }
                }
                else
                {
                    if (!TryGetNewExcelExportPath(out exportedFilePath))
                        return;
                }

                SetProgress(4);

                bool fileExists = File.Exists(exportedFilePath);

                // If user selected a file path manually and it exists, confirm adding a new worksheet.
                if (fileExists && !exportToCurrentWorkbook)
                {
                    DialogResult addSheetResult = MessageBox.Show(
                        $"📄 File Already Exists\n\n" +
                        $"{Path.GetFileName(exportedFilePath)}\n\n" +
                        "Would you like to add a new worksheet to this file?\n\n" +
                        "• Click YES to add a new tab\n" +
                        "• Click NO to cancel and choose a different file",
                        "Add to Existing Workbook?",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (addSheetResult != DialogResult.Yes)
                        return;
                }

                SetProgress(5);

                // Export to selected destination.
                // keepExcelOpen=true only when user explicitly chose the current open workbook.
                bool workbookLeftOpen = ExportToExcel(exportedFilePath, exportToCurrentWorkbook);
                SetProgress(100);

                // Hide progress bar
                HideProgressBar();

                // Show appropriate success message
                if (workbookLeftOpen)
                {
                    string targetWorkbookName = string.IsNullOrWhiteSpace(exportedFilePath)
                        ? "Current Workbook"
                        : Path.GetFileName(exportedFilePath);

                    string message = exportToCurrentWorkbook
                        ? $"✅ New worksheet added successfully to the current workbook.\n\n{targetWorkbookName}"
                        : (fileExists
                            ? $"✅ New worksheet added successfully!\n\n{Path.GetFileName(exportedFilePath)}\n\nThe workbook is now active in Excel."
                            : $"✅ Data exported successfully!\n\n{Path.GetFileName(exportedFilePath)}\n\nThe workbook is now open in Excel.");

                    MessageBox.Show(message, "Export Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // Workbook was closed, ask to open
                    string message = fileExists
                        ? $"New worksheet added successfully to:\n{exportedFilePath}\n\nWould you like to open the Excel file now?"
                        : $"Data exported successfully to:\n{exportedFilePath}\n\nWould you like to open the Excel file now?";

                    if (MessageBox.Show(message, "Export Successful", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                    {
                        try
                        {
                            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(exportedFilePath) { UseShellExecute = true });
                        }
                        catch (Exception openEx)
                        {
                            MessageBox.Show($"Could not open the file:\n{openEx.Message}", "Open Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Check if this is a URL/OneDrive path issue
                if (ex is ArgumentException && ex.Message.Contains("web URL"))
                {
                    MessageBox.Show(ex.Message, "Invalid File Path", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show($"Error exporting to Excel:\n{ex.Message}", "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            finally
            {
                // Restore original currentRecord if it was only synthesized for this export.
                if (synthesizedRecord)
                {
                    currentRecord = previousRecord;
                }

                // Ensure progress bar is hidden and reset
                HideProgressBar();
            }
        }

        private bool TryGetNewExcelExportPath(out string exportedFilePath)
        {
            exportedFilePath = null;

            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Excel Workbook (*.xlsx)|*.xlsx|Excel 97-2003 Workbook (*.xls)|*.xls";
                saveFileDialog.FilterIndex = 1;
                saveFileDialog.FileName = $"{currentRecord?.RockName ?? "RockData"}_Export_{DateTime.Now:yyyyMMdd_HHmmss}";
                saveFileDialog.Title = "Export to Excel - Save to Local Machine";
                saveFileDialog.CheckFileExists = false;

                // Set initial directory to LOCAL Documents folder (NOT OneDrive)
                string documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                string exportFolder = Path.Combine(documentsPath, "RockOreExports");

                // Create the export folder if it doesn't exist
                try
                {
                    if (!Directory.Exists(exportFolder))
                    {
                        Directory.CreateDirectory(exportFolder);
                    }
                    saveFileDialog.InitialDirectory = exportFolder;
                }
                catch
                {
                    // If we can't create the folder, just use Documents
                    saveFileDialog.InitialDirectory = documentsPath;
                }

                if (saveFileDialog.ShowDialog() != DialogResult.OK)
                    return false;

                string selectedPath = saveFileDialog.FileName;

                // Validate that the path is not a URL (OneDrive/SharePoint)
                if (selectedPath.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                    selectedPath.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show(
                        "❌ Cannot Export to Cloud URL\n\n" +
                        "The selected location is a cloud URL and cannot be used for Excel export.\n\n" +
                        "Please save to a LOCAL folder instead:\n\n" +
                        "📁 Recommended locations:\n" +
                        "• Documents\\RockOreExports (default)\n" +
                        "• Desktop\n" +
                        "• Any local drive (C:\\, D:\\, etc.)",
                        "Cloud Path Not Supported",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return false;
                }

                exportedFilePath = selectedPath;
                return true;
            }
        }

        [System.Runtime.InteropServices.DllImport("ole32.dll")]
        private static extern int CLSIDFromProgID(
            [System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.LPWStr)] string lpszProgID,
            out Guid lpclsid);

        [System.Runtime.InteropServices.DllImport("oleaut32.dll", EntryPoint = "GetActiveObject", PreserveSig = true)]
        private static extern int GetActiveObjectNative(
            ref Guid rclsid,
            IntPtr pvReserved,
            [System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.IUnknown)] out object ppunk);

        /// <summary>
        /// .NET replacement for the removed Marshal.GetActiveObject: returns the running
        /// COM object registered under the given ProgID (e.g. "Excel.Application").
        /// </summary>
        private static object GetActiveObject(string progId)
        {
            int hr = CLSIDFromProgID(progId, out Guid clsid);
            if (hr < 0)
                System.Runtime.InteropServices.Marshal.ThrowExceptionForHR(hr);

            hr = GetActiveObjectNative(ref clsid, IntPtr.Zero, out object obj);
            if (hr < 0)
                System.Runtime.InteropServices.Marshal.ThrowExceptionForHR(hr);

            return obj;
        }

        /// <summary>
        /// Checks if Excel is currently running as a COM automation instance.
        /// </summary>
        private bool IsExcelRunning()
        {
            try
            {
                object excelApp = GetActiveObject("Excel.Application");
                if (excelApp != null)
                {
                    Marshal.ReleaseComObject(excelApp);
                    return true;
                }
            }
            catch
            {
                // Excel COM automation instance not available.
            }
            return false;
        }

        /// <summary>
        /// Checks if any Excel process is running.
        /// </summary>
        private bool IsExcelProcessRunning()
        {
            try
            {
                return System.Diagnostics.Process.GetProcessesByName("EXCEL").Length > 0;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Gets the path of the currently active workbook in Excel
        /// </summary>
        private string GetActiveWorkbookPath()
        {
            object excelApp = null;
            object activeWorkbook = null;

            try
            {
                excelApp = GetActiveObject("Excel.Application");
                if (excelApp == null)
                    return null;

                Type excelType = excelApp.GetType();

                // Get the active workbook
                activeWorkbook = excelType.InvokeMember("ActiveWorkbook", BindingFlags.GetProperty, null, excelApp, null);

                if (activeWorkbook == null)
                    return null;

                // Get the full path of the active workbook
                string path = (string)activeWorkbook.GetType().InvokeMember("FullName", BindingFlags.GetProperty, null, activeWorkbook, null);

                return path;
            }
            catch
            {
                return null;
            }
            finally
            {
                if (activeWorkbook != null)
                    Marshal.ReleaseComObject(activeWorkbook);
                if (excelApp != null)
                    Marshal.ReleaseComObject(excelApp);
            }
        }

        private bool ExportToExcel(string filePath, bool keepExcelOpen = false)
        {
            // Validate that the file path is not a URL (when a path is provided)
            if (!string.IsNullOrWhiteSpace(filePath) &&
                (filePath.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                 filePath.StartsWith("https://", StringComparison.OrdinalIgnoreCase)))
            {
                throw new ArgumentException(
                    "Cannot save Excel file to a web URL (OneDrive, SharePoint, etc.).\n\n" +
                    "The file path must be a local drive path or UNC network path.\n\n" +
                    "Please select a location on your local hard drive:\n" +
                    "• Documents folder: " + Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "\n" +
                    "• Desktop: " + Environment.GetFolderPath(Environment.SpecialFolder.Desktop) + "\n" +
                    "• Or any other local drive (C:\\, D:\\, etc.)\n\n" +
                    $"You provided: {filePath}",
                    nameof(filePath));
            }

            object excelApp = null;
            object workbook = null;
            object worksheet = null;
            bool workbookLeftOpen = false;
            bool useExistingInstance = false;
            bool fileExists = false; // Track if the file exists
            string currentStep = "Initializing";

            try
            {
                // Register a COM message filter so that calls rejected by a busy Excel
                // (RPC_E_CALL_REJECTED / RPC_E_SERVERCALL_RETRYLATER) are automatically retried
                // instead of throwing "Call was rejected by callee".
                MessageFilter.Register();

                // Initialize and show progress bar
                ShowProgressBar();

                // Update progress: Starting Excel
                currentStep = "Starting Excel";
                UpdateProgress(5, "Starting Excel...");

                // Create Excel application using late binding
                Type excelType = Type.GetTypeFromProgID("Excel.Application");
                if (excelType == null)
                {
                    throw new Exception("Microsoft Excel is not installed on this computer.");
                }

                currentStep = "Connecting to Excel";
                // Check if Excel is already running
                if (keepExcelOpen)
                {
                    // User explicitly chose the existing open Excel instance.
                    // Do not fall back to a new hidden instance.
                    try
                    {
                        currentStep = "Getting active Excel instance";
                        excelApp = GetActiveObject("Excel.Application");
                        useExistingInstance = true;
                        UpdateProgress(10, "Connecting to existing Excel...");

                        // Disable alerts to prevent save prompts
                        currentStep = "Disabling Excel alerts";
                        excelApp.GetType().InvokeMember("DisplayAlerts", BindingFlags.SetProperty, null, excelApp, new object[] { false });
                    }
                    catch (Exception ex)
                    {
                        throw new Exception("Could not connect to the existing open Excel instance. Please make sure Excel is open with a workbook, then try again.", ex);
                    }
                }
                else
                {
                    // Excel was not running, create a new instance
                    currentStep = "Creating new Excel instance";
                    excelApp = Activator.CreateInstance(excelType);
                    currentStep = "Setting Excel visibility (new instance)";
                    excelApp.GetType().InvokeMember("Visible", BindingFlags.SetProperty, null, excelApp, new object[] { false });
                    currentStep = "Setting Excel display alerts (new instance)";
                    excelApp.GetType().InvokeMember("DisplayAlerts", BindingFlags.SetProperty, null, excelApp, new object[] { false });
                }

                currentStep = "Getting workbooks collection";
                UpdateProgress(15, "Creating/Opening workbook...");

                // Get Workbooks collection
                object workbooks = excelApp.GetType().InvokeMember("Workbooks", BindingFlags.GetProperty, null, excelApp, null);

                // If we're using an existing Excel instance, use the active workbook
                if (useExistingInstance)
                {
                    currentStep = "Getting active workbook from Excel";

                    // Must use the currently active workbook when keepExcelOpen is true.
                    workbook = excelApp.GetType().InvokeMember("ActiveWorkbook", BindingFlags.GetProperty, null, excelApp, null);
                    if (workbook == null)
                    {
                        throw new Exception("No active workbook is open in Excel. Please open or activate a workbook in Excel, then try export again.");
                    }

                    UpdateProgress(20, "Using active workbook...");
                }
                else
                {
                    // Excel was not running, standard file handling
                    fileExists = File.Exists(filePath);
                    if (fileExists)
                    {
                        // Open existing workbook
                        currentStep = "Opening existing workbook";
                        UpdateProgress(20, "Opening existing workbook...");
                        workbook = workbooks.GetType().InvokeMember("Open", BindingFlags.InvokeMethod, null, workbooks, new object[] { filePath });
                    }
                    else
                    {
                        // Create new workbook
                        currentStep = "Creating new workbook";
                        workbook = workbooks.GetType().InvokeMember("Add", BindingFlags.InvokeMethod, null, workbooks, null);
                    }
                }

                currentStep = "Getting worksheets collection";
                UpdateProgress(25, "Setting up worksheet...");

                // Get worksheets collection from the workbook
                object worksheets = workbook.GetType().InvokeMember("Worksheets", BindingFlags.GetProperty, null, workbook, null);

                // IMPORTANT: Add a NEW worksheet (tab) to the SAME workbook
                // This creates a new tab in the existing workbook - does NOT overwrite existing tabs
                // Each export adds a new tab with a unique name (Granite, Basalt, Granite_1, etc.)
                currentStep = "Adding new worksheet";
                UpdateProgress(25, "Adding new worksheet tab...");
                worksheet = worksheets.GetType().InvokeMember("Add", BindingFlags.InvokeMethod, null, worksheets, null);

                // Generate unique worksheet name based on rock name
                currentStep = "Generating worksheet name";
                string baseSheetName = !string.IsNullOrEmpty(currentRecord.RockName) ? currentRecord.RockName : "Rock";
                // Sanitize sheet name (Excel has 31 char limit and doesn't allow certain characters)
                baseSheetName = SanitizeSheetName(baseSheetName);

                currentStep = "Getting unique worksheet name";
                string sheetName = GetUniqueSheetName(worksheets, baseSheetName);

                // Set worksheet name
                currentStep = "Setting worksheet name";
                UpdateProgress(30, $"Naming worksheet: {sheetName}...");
                worksheet.GetType().InvokeMember("Name", BindingFlags.SetProperty, null, worksheet, new object[] { sheetName });

                currentStep = "Preparing data";
                UpdateProgress(30, "Preparing data...");

                // Define all parameters with their values and units
                // Tuple<Parameter Name, Value, Units>
                var parameters = new List<Tuple<string, string, string>>
                {
                    // Rock/Ore Information
                    new Tuple<string, string, string>("Id", currentRecord.Id.ToString(), ""),
                    new Tuple<string, string, string>("Rock Name", currentRecord.RockName ?? "", ""),
                    new Tuple<string, string, string>("Alias", currentRecord.Alias ?? "", ""),
                    new Tuple<string, string, string>("Rock Type", currentRecord.RockType ?? "", ""),
                    new Tuple<string, string, string>("Relative Strength", currentRecord.RelativeStrength ?? "", ""),
                    new Tuple<string, string, string>("Region", currentRecord.InfoSource ?? "", ""),
                    new Tuple<string, string, string>("Country", currentRecord.Country ?? "", ""),

                    // Geology and Structure
                    new Tuple<string, string, string>("Geology Density", FormatValue(currentRecord.GeologyDensity), "kg/m³"),
                    new Tuple<string, string, string>("RMR", FormatValue(currentRecord.RMR), ""),
                    new Tuple<string, string, string>("RQD", FormatValue(currentRecord.RQD), "%"),
                    new Tuple<string, string, string>("Specific Density", FormatValue(currentRecord.SpecificDensity), "mL/gm"),
                    new Tuple<string, string, string>("JRC", FormatValue(currentRecord.JRC), ""),
                    new Tuple<string, string, string>("Weight Strength (WS - 100)", FormatValue(currentRecord.WeightStrength), "%"),
                    new Tuple<string, string, string>("Bulk Strength (BS - 100)", FormatValue(currentRecord.BulkStrength), "%"),
                    new Tuple<string, string, string>("Distance", FormatValue(currentRecord.Distance), "m"),
                    new Tuple<string, string, string>("Explosive Name", currentRecord.ExplosiveName ?? "", ""),
                    new Tuple<string, string, string>("Explosive Density", FormatValue(currentRecord.ExplosiveWeight), ""),

                    // Seismic Attenuation Parameters (from form, not in database)
                    new Tuple<string, string, string>("K Intercept", FormatValue(currentRecord.KIntercept), ""),
                    new Tuple<string, string, string>("m Slope", FormatValue(currentRecord.MSlope), ""),
                    new Tuple<string, string, string>("Charge per Delay", string.IsNullOrWhiteSpace(txtChargePerDelay.Text) ? "" : txtChargePerDelay.Text.Trim(), "kg"),
                    new Tuple<string, string, string>("Detonation Velocity", txtDetonationVelocity.Text ?? "", "m/s"),

                    // Dynamic Characteristics
                    new Tuple<string, string, string>("Dynamic Young's Modulus", FormatValue(currentRecord.DynamicYoungsModulus), "GPa"),
                    new Tuple<string, string, string>("Dynamic Bulk Modulus", FormatValue(currentRecord.DynamicBulkModulus), "GPa"),
                    new Tuple<string, string, string>("Dynamic Shear Modulus", FormatValue(currentRecord.DynamicShearModulus), "GPa"),
                    new Tuple<string, string, string>("Dynamic Poisson's Ratio", FormatValue(currentRecord.DynamicPoissonsRatio), ""),
                    new Tuple<string, string, string>("Dynamic P-Wave Velocity", FormatValue(currentRecord.DynamicPWaveVelocity), "m/s"),
                    new Tuple<string, string, string>("Dynamic S-Wave Velocity", FormatValue(currentRecord.DynamicSWaveVelocity), "m/s"),
                    new Tuple<string, string, string>("Predicted PPV at Set Distance", FormatValue(currentRecord.PredictedPPV), "mm/s"),
                    new Tuple<string, string, string>("Fracture Index", FormatValue(currentRecord.FractureIndex), ""),

                    // Local Strengths
                    new Tuple<string, string, string>("Static Tensile", FormatValue(currentRecord.StaticTensile), "MPa"),
                    new Tuple<string, string, string>("Static Compressive", FormatValue(currentRecord.StaticCompressive), "MPa"),
                    new Tuple<string, string, string>("Dynamic Tensile", FormatValue(currentRecord.DynamicTensile), "MPa"),
                    new Tuple<string, string, string>("Dynamic Compressive", FormatValue(currentRecord.DynamicCompressive), "MPa"),
                    new Tuple<string, string, string>("In-Situ Tensile", FormatValue(currentRecord.InSituTensile), "MPa"),
                    new Tuple<string, string, string>("In-Situ Compressive", FormatValue(currentRecord.InSituCompressive), "MPa"),

                    // Calculate Wave Velocities Section (from form, not in database)
                    new Tuple<string, string, string>("Young's Modulus (Calc)", txtYoungsModulus.Text ?? "", "GPa"),
                    new Tuple<string, string, string>("Poisson's Ratio (Calc)", txtPoissonsRatio.Text ?? "", ""),
                    new Tuple<string, string, string>("Density (Calc)", txtDensity.Text ?? "", "kg/m³"),
                    new Tuple<string, string, string>("Distance", txtDistance.Text ?? "", "m"),

                    // Calculate Modulus from Wave Velocities Section (from form, not in database)
                    new Tuple<string, string, string>("P-Wave Velocity (Calc)", txtPWaveVelocity.Text ?? "", "m/s"),
                    new Tuple<string, string, string>("S-Wave Velocity (Calc)", txtSWaveVelocity.Text ?? "", "m/s"),
                    new Tuple<string, string, string>("Velocity Density (Calc)", txtVelocityDensity.Text ?? "", "kg/m³"),

                    // Timestamps
                    new Tuple<string, string, string>("Date Created", currentRecord.DateCreated.ToString("yyyy-MM-dd HH:mm:ss"), ""),
                    new Tuple<string, string, string>("Date Modified", currentRecord.DateModified.ToString("yyyy-MM-dd HH:mm:ss"), "")
                };

                currentStep = "Writing headers";
                UpdateProgress(40, "Writing headers...");

                // Get Cells object
                object cells = worksheet.GetType().InvokeMember("Cells", BindingFlags.GetProperty, null, worksheet, null);

                // Write headers (4 columns now: #, Parameter, Value, Units)
                SetCellValue(cells, 1, 1, "#");
                SetCellValue(cells, 1, 2, "Parameter");
                SetCellValue(cells, 1, 3, "Value");
                SetCellValue(cells, 1, 4, "Units");

                currentStep = "Formatting headers";
                UpdateProgress(45, "Formatting headers...");

                // Format header row - Set font to Aptos Display 11pt Bold Black
                object headerRange = GetRange(worksheet, 1, 1, 1, 4);
                object headerFont = headerRange.GetType().InvokeMember("Font", BindingFlags.GetProperty, null, headerRange, null);

                currentStep = "Setting header font name";
                headerFont.GetType().InvokeMember("Name", BindingFlags.SetProperty, null, headerFont, new object[] { "Aptos Display" });

                currentStep = "Setting header font size";
                headerFont.GetType().InvokeMember("Size", BindingFlags.SetProperty, null, headerFont, new object[] { 11.0 });

                currentStep = "Setting header font bold";
                headerFont.GetType().InvokeMember("Bold", BindingFlags.SetProperty, null, headerFont, new object[] { true });

                currentStep = "Setting header font color to black";
                headerFont.GetType().InvokeMember("Color", BindingFlags.SetProperty, null, headerFont, new object[] { System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.Black) });

                currentStep = "Setting header background color";
                object headerInterior = headerRange.GetType().InvokeMember("Interior", BindingFlags.GetProperty, null, headerRange, null);
                headerInterior.GetType().InvokeMember("Color", BindingFlags.SetProperty, null, headerInterior,
                    new object[] { System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.LightGray) });

                UpdateProgress(50, "Writing data...");

                // Write data with progress updates
                int row = 2;
                int totalParams = parameters.Count;
                for (int i = 0; i < parameters.Count; i++)
                {
                    SetCellValue(cells, row, 1, (i + 1).ToString()); // Numbering in column A
                    SetCellValue(cells, row, 2, parameters[i].Item1); // Parameter name in column B
                    SetCellValue(cells, row, 3, parameters[i].Item2); // Value in column C
                    SetCellValue(cells, row, 4, parameters[i].Item3); // Units in column D
                    row++;

                    // Update progress for data writing (50% to 75%)
                    if (i % 3 == 0) // Update every 3 rows to reduce overhead
                    {
                        int progress = 50 + (int)((i / (double)totalParams) * 25);
                        UpdateProgress(progress, $"Writing data ({i + 1}/{totalParams})...");
                    }
                }

                currentStep = "Auto-fitting columns";
                UpdateProgress(80, "Auto-fitting columns...");

                // Auto-fit columns (now 4 columns)
                object columns = worksheet.GetType().InvokeMember("Columns", BindingFlags.GetProperty, null, worksheet, null);
                for (int col = 1; col <= 4; col++)
                {
                    object column = columns.GetType().InvokeMember("Item", BindingFlags.GetProperty, null, columns, new object[] { col });
                    column.GetType().InvokeMember("AutoFit", BindingFlags.InvokeMethod, null, column, null);
                    Marshal.ReleaseComObject(column);
                }

                currentStep = "Formatting data cells";
                UpdateProgress(85, "Formatting parameters...");

                // Format all data cells (columns 1, 2, 3, and 4) with Aptos Display 11pt regular Black
                object allDataRange = GetRange(worksheet, 2, 1, row - 1, 4);
                object allDataFont = allDataRange.GetType().InvokeMember("Font", BindingFlags.GetProperty, null, allDataRange, null);

                currentStep = "Setting data font name";
                allDataFont.GetType().InvokeMember("Name", BindingFlags.SetProperty, null, allDataFont, new object[] { "Aptos Display" });

                currentStep = "Setting data font size";
                allDataFont.GetType().InvokeMember("Size", BindingFlags.SetProperty, null, allDataFont, new object[] { 11.0 });

                currentStep = "Setting data font to regular (not bold)";
                allDataFont.GetType().InvokeMember("Bold", BindingFlags.SetProperty, null, allDataFont, new object[] { false });

                currentStep = "Setting data font color to black";
                allDataFont.GetType().InvokeMember("Color", BindingFlags.SetProperty, null, allDataFont, new object[] { System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.Black) });

                Marshal.ReleaseComObject(allDataFont);
                Marshal.ReleaseComObject(allDataRange);

                currentStep = "Saving workbook";
                UpdateProgress(90, "Saving workbook...");

                // Save workbook - different approach based on scenario
                try
                {
                    // If using existing Excel instance, save when a path exists.
                    // If workbook is unsaved/new, leave it open with the new tab and let the user save manually.
                    if (useExistingInstance)
                    {
                        object pathProperty = workbook.GetType().InvokeMember("Path", BindingFlags.GetProperty, null, workbook, null);
                        string workbookPath = pathProperty as string;

                        if (!string.IsNullOrWhiteSpace(workbookPath))
                        {
                            currentStep = "Saving to existing workbook";
                            workbook.GetType().InvokeMember("Save", BindingFlags.InvokeMethod, null, workbook, null);
                        }
                    }
                    else
                    {
                        // Check if the workbook has been saved before (has a path)
                        object savedProperty = workbook.GetType().InvokeMember("Saved", BindingFlags.GetProperty, null, workbook, null);
                        object pathProperty = workbook.GetType().InvokeMember("Path", BindingFlags.GetProperty, null, workbook, null);
                        string workbookPath = pathProperty as string;

                        // If workbook has a path and it matches our target, just Save
                        if (!string.IsNullOrEmpty(workbookPath) && workbookPath.Equals(System.IO.Path.GetDirectoryName(filePath), StringComparison.OrdinalIgnoreCase))
                        {
                            currentStep = "Saving existing workbook";
                            workbook.GetType().InvokeMember("Save", BindingFlags.InvokeMethod, null, workbook, null);
                        }
                        else
                        {
                            // Use SaveAs for new workbooks or different paths
                            currentStep = "SaveAs new workbook";

                            // Check if target file exists and delete it if so (to avoid prompts)
                            if (File.Exists(filePath))
                            {
                                currentStep = "Deleting existing file";
                                File.Delete(filePath);
                            }

                            // Determine file format based on extension
                            int xlFileFormat = filePath.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase) ? 51 : 56; // 51 = xlsx, 56 = xls

                            // Use simpler SaveAs call
                            workbook.GetType().InvokeMember("SaveAs", BindingFlags.InvokeMethod, null, workbook, new object[] { filePath, xlFileFormat });
                        }
                    }
                }
                catch (Exception saveEx)
                {
                    // For existing open Excel workbooks, the export is already written to a new tab.
                    // If save fails (for example, unsaved/readonly workbook), keep Excel open and let
                    // the user save manually from Excel instead of forcing a SaveAs with a null path.
                    if (useExistingInstance)
                    {
                        currentStep = "Save failed for existing workbook; leaving workbook open";
                        System.Diagnostics.Debug.WriteLine($"=== Excel Save warning (existing workbook): {saveEx.Message} ===");
                    }
                    else
                    {
                        currentStep = "Save failed - attempting alternative method";

                        // Alternative: Try simple SaveAs without file format parameter
                        try
                        {
                            if (string.IsNullOrWhiteSpace(filePath))
                                throw new Exception("No file path was provided for SaveAs.");

                            if (File.Exists(filePath))
                            {
                                File.Delete(filePath);
                            }
                            workbook.GetType().InvokeMember("SaveAs", BindingFlags.InvokeMethod, null, workbook, new object[] { filePath });
                        }
                        catch
                        {
                            // Re-throw the original exception with more context
                            throw new Exception($"Failed to save workbook. Original error: {saveEx.Message}\nFile path: {filePath}", saveEx);
                        }
                    }
                }

                currentStep = "Finalizing";
                UpdateProgress(95, "Finalizing...");

                // Handle workbook visibility and cleanup based on whether we're using an existing instance
                if (useExistingInstance)
                {
                    // Using existing Excel instance - re-enable alerts and make visible
                    currentStep = "Re-enabling Excel alerts";
                    excelApp.GetType().InvokeMember("DisplayAlerts", BindingFlags.SetProperty, null, excelApp, new object[] { true });

                    currentStep = "Setting Excel visible";
                    excelApp.GetType().InvokeMember("Visible", BindingFlags.SetProperty, null, excelApp, new object[] { true });

                    currentStep = "Activating workbook";
                    workbook.GetType().InvokeMember("Activate", BindingFlags.InvokeMethod, null, workbook, null);
                    workbookLeftOpen = true;
                    UpdateProgress(100, "Export complete!");
                }
                else
                {
                    // Excel was not running or user chose file dialog - close everything
                    currentStep = "Closing workbook";
                    workbook.GetType().InvokeMember("Close", BindingFlags.InvokeMethod, null, workbook, new object[] { false }); // false = don't save changes (already saved)

                    currentStep = "Quitting Excel";
                    excelApp.GetType().InvokeMember("Quit", BindingFlags.InvokeMethod, null, excelApp, null);
                    UpdateProgress(100, "Export complete!");
                }

                Marshal.ReleaseComObject(headerFont);
                Marshal.ReleaseComObject(headerInterior);
                Marshal.ReleaseComObject(headerRange);
                Marshal.ReleaseComObject(cells);
                Marshal.ReleaseComObject(columns);

                return workbookLeftOpen;
            }
            catch (Exception ex)
            {
                // Provide more detailed error information including inner exception
                string errorMessage = $"Error during '{currentStep}': {ex.Message}";

                // Check for inner exception (common with COM interop)
                if (ex.InnerException != null)
                {
                    errorMessage += $"\n\nInner Exception: {ex.InnerException.Message}";

                    // Check for deeper nested exceptions
                    if (ex.InnerException.InnerException != null)
                    {
                        errorMessage += $"\n\nNested Exception: {ex.InnerException.InnerException.Message}";
                    }
                }

                // Include stack trace for debugging
#if DEBUG
                errorMessage += $"\n\nStack Trace:\n{ex.StackTrace}";
#endif

                throw new Exception(errorMessage, ex);
            }
            finally
            {
                // Release COM objects - but don't release excelApp if we're using an existing instance
                if (worksheet != null) Marshal.ReleaseComObject(worksheet);
                if (workbook != null && !workbookLeftOpen) Marshal.ReleaseComObject(workbook);
                if (excelApp != null && !useExistingInstance) Marshal.ReleaseComObject(excelApp);

                GC.Collect();
                GC.WaitForPendingFinalizers();

                // Revoke the COM message filter now that automation is complete.
                MessageFilter.Revoke();
            }
        }

        private void ShowProgressBar()
        {
            if (progressBarSave != null && !progressBarSave.IsDisposed)
            {
                void show()
                {
                    progressBarSave.Minimum = 0;
                    progressBarSave.Maximum = 100;
                    progressBarSave.Value = 0;
                    progressBarSave.Visible = true;
                    progressBarSave.BringToFront();
                    progressBarSave.Refresh();
                }

                if (progressBarSave.InvokeRequired)
                {
                    progressBarSave.BeginInvoke((System.Windows.Forms.MethodInvoker)show);
                }
                else
                {
                    show();
                }
            }

        }

        private void HideProgressBar()
        {
            if (progressBarSave != null && !progressBarSave.IsDisposed)
            {
                void hide()
                {
                    progressBarSave.Minimum = 0;
                    progressBarSave.Maximum = 100;
                    progressBarSave.Value = 0;
                    progressBarSave.Visible = false;
                    progressBarSave.Refresh();
                }

                if (progressBarSave.InvokeRequired)
                {
                    progressBarSave.BeginInvoke((System.Windows.Forms.MethodInvoker)hide);
                }
                else
                {
                    hide();
                }
            }

        }

        private void SetProgress(int percent)
        {
            if (progressBarSave != null && !progressBarSave.IsDisposed)
            {
                void update()
                {
                    int clampedPercent = Math.Max(progressBarSave.Minimum, Math.Min(progressBarSave.Maximum, percent));

                    if (!progressBarSave.Visible)
                    {
                        progressBarSave.Visible = true;
                    }

                    progressBarSave.Value = clampedPercent;
                    progressBarSave.Refresh();

                    if (clampedPercent >= progressBarSave.Maximum)
                    {
                        progressBarSave.Minimum = 0;
                        progressBarSave.Maximum = 100;
                        progressBarSave.Value = 0;
                        progressBarSave.Visible = false;
                        progressBarSave.Refresh();
                    }
                }

                if (progressBarSave.InvokeRequired)
                {
                    progressBarSave.BeginInvoke((System.Windows.Forms.MethodInvoker)update);
                }
                else
                {
                    update();
                }
            }

        }

        private void UpdateProgress(int value, string status = "")
        {
            SetProgress(value);
            Application.DoEvents(); // Allow UI to update
        }

        private void SetCellValue(object cells, int row, int col, string value)
        {
            object cell = cells.GetType().InvokeMember("Item", BindingFlags.GetProperty, null, cells, new object[] { row, col });
            cell.GetType().InvokeMember("Value", BindingFlags.SetProperty, null, cell, new object[] { value });
            Marshal.ReleaseComObject(cell);
        }

        private object GetRange(object worksheet, int row1, int col1, int row2, int col2)
        {
            object cells = worksheet.GetType().InvokeMember("Cells", BindingFlags.GetProperty, null, worksheet, null);
            object startCell = cells.GetType().InvokeMember("Item", BindingFlags.GetProperty, null, cells, new object[] { row1, col1 });
            object endCell = cells.GetType().InvokeMember("Item", BindingFlags.GetProperty, null, cells, new object[] { row2, col2 });

            object range = worksheet.GetType().InvokeMember("Range", BindingFlags.GetProperty, null, worksheet, new object[] { startCell, endCell });

            Marshal.ReleaseComObject(startCell);
            Marshal.ReleaseComObject(endCell);
            Marshal.ReleaseComObject(cells);

            return range;
        }

        private string FormatValue(double? value)
        {
            return value.HasValue ? value.Value.ToString("F2") : "";
        }

        /// <summary>
        /// Sanitizes a sheet name to comply with Excel naming rules
        /// </summary>
        private string SanitizeSheetName(string name)
        {
            if (string.IsNullOrEmpty(name))
                return "Sheet";

            // Excel doesn't allow these characters in sheet names: \ / ? * [ ]
            char[] invalidChars = new char[] { '\\', '/', '?', '*', '[', ']', ':' };
            foreach (char c in invalidChars)
            {
                name = name.Replace(c, '_');
            }

            // Excel has a 31 character limit for sheet names
            if (name.Length > 31)
                name = name.Substring(0, 31);

            return name;
        }

        /// <summary>
        /// Gets a unique sheet name by appending a number if the name already exists
        /// </summary>
        private string GetUniqueSheetName(object worksheets, string baseName)
        {
            try
            {
                int sheetCount = (int)worksheets.GetType().InvokeMember("Count", BindingFlags.GetProperty, null, worksheets, null);
                string uniqueName = baseName;
                int counter = 1;

                // Check if sheet name already exists
                bool nameExists = true;
                while (nameExists)
                {
                    nameExists = false;
                    for (int i = 1; i <= sheetCount; i++)
                    {
                        object sheet = null;
                        try
                        {
                            sheet = worksheets.GetType().InvokeMember("Item", BindingFlags.GetProperty, null, worksheets, new object[] { i });
                            string existingName = (string)sheet.GetType().InvokeMember("Name", BindingFlags.GetProperty, null, sheet, null);

                            if (existingName.Equals(uniqueName, StringComparison.OrdinalIgnoreCase))
                            {
                                nameExists = true;
                                // Append counter to make it unique, ensuring we stay within 31 char limit
                                string suffix = $"_{counter}";
                                int maxBaseLength = 31 - suffix.Length;
                                uniqueName = baseName.Substring(0, Math.Min(baseName.Length, maxBaseLength)) + suffix;
                                counter++;
                                break;
                            }
                        }
                        finally
                        {
                            if (sheet != null)
                                Marshal.ReleaseComObject(sheet);
                        }
                    }
                }

                return uniqueName;
            }
            catch
            {
                // If there's any error, just return the base name with a timestamp
                return baseName + "_" + DateTime.Now.ToString("HHmmss");
            }
        }

        private void ShowCalculationDetailsForm()
        {
            EnsureCalculationDetailsFormInitialized();
            DisposeStaleCalculationDetailsForms();

            if (calculationDetailsForm == null || calculationDetailsForm.IsDisposed)
                return;

            RefreshExplosiveNameComboBoxFromDatabase();

            if (!calculationDetailsForm.Visible)
                calculationDetailsForm.Show(this);

            calculationDetailsForm.BringToFront();
            calculationDetailsForm.Activate();
            calculationDetailsForm.Focus();
        }

        private void DisposeStaleCalculationDetailsForms()
        {
            var staleForms = Application.OpenForms
                .OfType<CalculationDetailsForm>()
                .Where(form => form != calculationDetailsForm)
                .ToList();

            foreach (CalculationDetailsForm staleForm in staleForms)
            {
                staleForm.Hide();
                staleForm.DetachCalculationGroups();
                staleForm.Dispose();
            }
        }

        private void FocusExplosiveInputForIncludedEnergyDissipation()
        {
            if (btnAIExplosiveType != null)
            {
                btnAIExplosiveType.Visible = true;
                btnAIExplosiveType.BringToFront();
            }

            if (chkExplosive != null)
            {
                chkExplosive.Visible = true;
                chkExplosive.EditValue = true;
                chkExplosive.Checked = true;
                chkExplosive.BringToFront();
                chkExplosive.Refresh();
            }

            if (txtExplosiveName != null && !txtExplosiveName.IsDisposed)
            {
                txtExplosiveName.Properties.ReadOnly = false;
                txtExplosiveName.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard;

                if (calculationDetailsForm != null && !calculationDetailsForm.IsDisposed && calculationDetailsForm.Visible)
                {
                    BeginInvoke((System.Windows.Forms.MethodInvoker)delegate
                    {
                        if (txtExplosiveName != null && !txtExplosiveName.IsDisposed && txtExplosiveName.CanFocus)
                        {
                            txtExplosiveName.Focus();
                            txtExplosiveName.SelectAll();
                        }
                    });
                }
            }
        }

        /// <summary>
        /// Opens the built-in help documentation form when the Help button is clicked
        /// Displays all help content in a searchable, topic-organized interface
        /// </summary>
        private void btnHelp_Click(object sender, EventArgs e)
        {
            ShowProgressBar();
            try
            {
                SetProgress(25);

                // Open the new built-in help form (Form3)
                using (Form3 helpForm = new Form3())
                {
                    SetProgress(100);
                    helpForm.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"❌ Error Opening Help Documentation\n\n" +
                    $"Error: {ex.Message}\n\n" +
                    $"Please ensure help documentation files are available:\n" +
                    "  • Help_1.md (complete consolidated guide)\n" +
                    "  • Help_0.md (solution overview)",
                    "Help Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                HideProgressBar();
            }
        }

        private void btnOreList_Click(object sender, EventArgs e)
        {
            ShowProgressBar();
            try
            {
                SetProgress(30);
                var rockProperties = rockPropsDb?.RockProperties;
                using (var oreListForm = new OreListForm(rockProperties))
                {
                    SetProgress(100);
                    oreListForm.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to open the ore list.\n\n{ex.Message}",
                    "Ore List Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                HideProgressBar();
            }
        }

        private void txtInSituCompressive_TextChanged(object sender, EventArgs e)
        {
            RecalculateAllLocalStrengthValues();
        }

        private void txtInSituTensile_TextChanged(object sender, EventArgs e)
        {
            RecalculateAllLocalStrengthValues();
        }

        private void lblStaticTensile_Click(object sender, EventArgs e)
        {

        }

        private async void btnAIRockOreType_Click(object sender, EventArgs e)
        {
            try
            {
                ShowProgressBar();
                SetProgress(10);
                // Get the rock name from the txtRockName textbox
                string rockName = txtRockName.Text.Trim();
                bool didPopulateRockFromAi = false;

                // Create and show Form2
                using (Form2 form2 = new Form2(rockName))
                {
                    SetProgress(30);
                    if (form2.ShowDialog(this) == DialogResult.OK)
                    {
                        // Get the selected rock and range
                        RockPropertyData selectedRock = form2.SelectedRock;
                        string selectedRange = form2.SelectedRange;

                        if (selectedRock != null)
                        {
                            PersistRockPropertyToCatalog(selectedRock);
                            didPopulateRockFromAi = true;
                            SetProgress(60);
                            // Return to Form1, then ask from the main form whether to include
                            // Energy Dissipation (explosive component) for this selection.
                            bool includeEnergyDissipation = ShouldCalculateEnergyDissipationForRockSelection();
                            pendingEnergyDissipationChoice = includeEnergyDissipation;
                            try
                            {
                                txtRockName.Text = selectedRock.RockName;
                            }
                            finally
                            {
                                if (pendingEnergyDissipationChoice.HasValue)
                                {
                                    pendingEnergyDissipationChoice = null;
                                    SetEnergyDissipationParametersEnabled(includeEnergyDissipation);
                                    if (includeEnergyDissipation)
                                        FocusExplosiveInputForIncludedEnergyDissipation();
                                }
                            }

                            string effectiveRange = string.IsNullOrWhiteSpace(selectedRange)
                                ? "TYPICAL"
                                : selectedRange;

                            // Apply every mapped property and dependent calculations to Form1 controls.
                            ApplyRockProperties(selectedRock, effectiveRange);

                            // Get values based on selected range for summary messaging.
                            double pWaveVel = GetValueByRange(selectedRock.PWaveVelocity, effectiveRange);
                            double sWaveVel = GetValueByRange(selectedRock.SWaveVelocity, effectiveRange);
                            double density = GetValueByRange(selectedRock.Density, effectiveRange);
                            double staticTensile = GetValueByRange(selectedRock.StaticTensile, effectiveRange);
                            double staticCompressive = GetValueByRange(selectedRock.StaticCompressive, effectiveRange);
                            double dynTensile = GetValueByRange(selectedRock.DynamicTensile, effectiveRange);
                            double dynCompressive = GetValueByRange(selectedRock.DynamicCompressive, effectiveRange);

                            // Calculate Young's Modulus and Poisson's Ratio from wave velocities
                            // E = ρ * Vs² * (3Vp² - 4Vs²) / (Vp² - Vs²)
                            // ν = (Vp² - 2Vs²) / (2(Vp² - Vs²))

                            double vp2 = pWaveVel * pWaveVel;
                            double vs2 = sWaveVel * sWaveVel;
                            double rho = density;

                            // Calculate Poisson's Ratio
                            double poissonsRatio = (vp2 - 2 * vs2) / (2 * (vp2 - vs2));

                            // Calculate Young's Modulus (in GPa)
                            // Formula gives Pa, convert to GPa by dividing by 10^9
                            // E (Pa) = ρ (kg/m³) * Vs² (m²/s²) * (3Vp² - 4Vs²) / (Vp² - Vs²)
                            // E (GPa) = E (Pa) / 1,000,000,000
                            double youngsModulus = (rho * vs2 * (3 * vp2 - 4 * vs2)) / (vp2 - vs2) / 1000000000.0;

                            System.Diagnostics.Debug.WriteLine($"=== btnAIRockOreType - Populating fields for {selectedRock.RockName} ===");
                            System.Diagnostics.Debug.WriteLine($"Range: {effectiveRange}, Density: {density:F2} kg/m³");

                            // Populate the form fields - Use isUpdatingDensity flag to prevent circular updates
                            isUpdatingDensity = true;
                            txtGeologyDensity.Text = density.ToString("F2");
                            txtDensity.Text = density.ToString("F2");
                            txtVelocityDensity.Text = density.ToString("F2");
                            isUpdatingDensity = false;

                            // Manually calculate Specific Volume since isUpdatingDensity flag blocks the TextChanged handler
                            try
                            {
                                double specificVolume = CalculateSpecificVolume(density);
                                txtSpecificVolume.Text = specificVolume.ToString("F2");
                                System.Diagnostics.Debug.WriteLine($"Specific Volume calculated: {specificVolume:F2} mL/g");
                            }
                            catch (ArgumentException ex)
                            {
                                txtSpecificVolume.Clear();
                                System.Diagnostics.Debug.WriteLine($"Failed to calculate Specific Volume: {ex.Message}");
                            }

                            txtDynamicPWaveVelocity.Text = pWaveVel.ToString("F2");
                            txtDynamicSWaveVelocity.Text = sWaveVel.ToString("F2");
                            txtStaticTensile.Text = staticTensile.ToString("F2");
                            txtStaticCompressive.Text = staticCompressive.ToString("F2");
                            txtDynamicTensile.Text = dynTensile.ToString("F2");
                            txtDynamicCompressive.Text = dynCompressive.ToString("F2");

                            // Populate the calculation inputs
                            txtYoungsModulus.Text = youngsModulus.ToString("F2");
                            txtPoissonsRatio.Text = poissonsRatio.ToString("F2");

                            // Also populate velocity-based calculation inputs
                            txtPWaveVelocity.Text = pWaveVel.ToString("F2");
                            txtSWaveVelocity.Text = sWaveVel.ToString("F2");

                            // Populate RMR, RQD, and JRC with values from the rock database
                            double rmr = GetValueByRange(selectedRock.RMR, effectiveRange);
                            double rqd = GetValueByRange(selectedRock.RQD, effectiveRange);
                            double jrc = GetValueByRange(selectedRock.JRC, effectiveRange);

                            txtRMR.Text = rmr.ToString("F0");
                            txtRQD.Text = rqd.ToString("F0");
                            txtJRC.Text = jrc.ToString("F0");

                            // Populate seismic attenuation constants K and m using linked range selections.
                            ConfigureKInterceptRangeSelection(
                                selectedRock.KIntercept,
                                selectedRock.MSlope,
                                effectiveRange,
                                preferredKIntercept: null,
                                preferredMSlope: null,
                                category: selectedRock.Category,
                                rockType: selectedRock.RockType);

                            double kIntercept = TryGetSelectedKInterceptValue(out double selectedKIntercept)
                                ? selectedKIntercept
                                : GetValueByRange(selectedRock.KIntercept, effectiveRange);
                            double mSlope = double.TryParse(txtmSlope.Text, out double selectedMSlope)
                                ? selectedMSlope
                                : GetValueByRange(selectedRock.MSlope, effectiveRange);
                            SetProgress(90);

                            System.Diagnostics.Debug.WriteLine($"=== btnAIRockOreType - txtGeologyDensity populated: {txtGeologyDensity.Text} ===");
                            System.Diagnostics.Debug.WriteLine($"=== btnAIRockOreType - RMR: {rmr:F0}, RQD: {rqd:F0}, JRC: {jrc:F0} ===");
                            System.Diagnostics.Debug.WriteLine($"=== btnAIRockOreType - K: {kIntercept:F1}, m: {mSlope:F2} ===");

                            // Show success message
                            SetProgress(100);
                            HideProgressBar();
                            using (var loadedDialog = new PropertiesLoadedDialog(
                                selectedRock.RockName,
                                effectiveRange,
                                density,
                                youngsModulus,
                                poissonsRatio,
                                pWaveVel,
                                sWaveVel,
                                rmr,
                                rqd,
                                jrc,
                                kIntercept,
                                mSlope))
                            {
                                loadedDialog.Owner = this;
                                loadedDialog.ShowDialog(this);
                            }

                            if (isNewRecordEntryMode)
                            {
                                DialogResult saveResult = MessageBox.Show(
                                    "Would you like to save this new Rock/Ore type to the database now?",
                                    "Save New Rock/Ore Record",
                                    MessageBoxButtons.YesNo,
                                    MessageBoxIcon.Question);

                                if (saveResult == DialogResult.Yes)
                                {
                                    AddNewRecord();
                                }
                            }
                        }
                    }

                    if (didPopulateRockFromAi)
                    {
                        isLoadingRecord = false;

                        if (currentRecord != null && currentRecord.Id > 0)
                        {
                            isNewRecordEntryMode = false;
                            unsavedChangesDirty = false;
                            baselineRecord = CloneRockData(currentRecord);
                        }
                        else
                        {
                            unsavedChangesDirty = true;
                            baselineRecord = null;
                        }
                    }
                }
                HideProgressBar();
            }
            catch (Exception ex)
            {
                HideProgressBar();
                MessageBox.Show(
                    $"Error opening properties range selector:\n\n{ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void btnAIExplosiveType_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                ShowProgressBar();
                SetProgress(10);

                string currentExplosiveName = (txtExplosiveName.Text ?? string.Empty).Trim();
                var service = CreateOpenAIRockService();

                SetProgress(25);
                List<ExplosivePropertyData> candidates = await BuildExplosiveSelectionDataAsync(service, currentExplosiveName).ConfigureAwait(true);

                if (candidates == null || candidates.Count == 0)
                {
                    MessageBox.Show(
                        "No explosive tradenames are available yet. Enter a tradename and try again.",
                        "No Explosives Available",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                SetProgress(45);
                using (var selector = new FormExplosiveSelection(currentExplosiveName, candidates))
                {
                    if (selector.ShowDialog(this) != DialogResult.OK || selector.SelectedExplosive == null)
                        return;

                    ExplosivePropertyData selected = selector.SelectedExplosive;

                    bool needsEnrichment = !selected.DensityOfExplosive.HasValue ||
                                           !selected.DetonationVelocity.HasValue ||
                                           !selected.WeightStrength.HasValue;

                    if (needsEnrichment)
                    {
                        SetProgress(70);
                        ExplosivePropertyData aiExplosive = await service.GetExplosivePropertiesAsync(selected.TradeName).ConfigureAwait(true);
                        if (aiExplosive != null)
                        {
                            selected = new ExplosivePropertyData
                            {
                                TradeName = string.IsNullOrWhiteSpace(aiExplosive.TradeName) ? selected.TradeName : aiExplosive.TradeName,
                                Source = aiExplosive.Source ?? selected.Source,
                                DensityOfExplosive = aiExplosive.DensityOfExplosive ?? selected.DensityOfExplosive,
                                DetonationVelocity = aiExplosive.DetonationVelocity ?? selected.DetonationVelocity,
                                WeightStrength = aiExplosive.WeightStrength ?? selected.WeightStrength
                            };
                        }
                    }

                    ApplyExplosiveProperties(selected, selector.SelectedRange);
                }

                SetProgress(100);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error opening explosive properties selector:\n\n{ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                HideProgressBar();
                Cursor = Cursors.Default;
            }
        }

        private async Task<List<ExplosivePropertyData>> BuildExplosiveSelectionDataAsync(OpenAIRockService service, string currentExplosiveName)
        {
            var candidates = new List<ExplosivePropertyData>();

            var localRecords = dbHelper?.GetAllRockData() ?? new List<RockData>();
            var localCandidates = localRecords
                .Where(r => !string.IsNullOrWhiteSpace(r?.ExplosiveName))
                .GroupBy(r => r.ExplosiveName.Trim(), StringComparer.OrdinalIgnoreCase)
                .Select(g => g
                    .OrderByDescending(r => r.DateModified)
                    .ThenByDescending(r => r.DateCreated)
                    .First())
                .Select(r => new ExplosivePropertyData
                {
                    TradeName = r.ExplosiveName.Trim().ToUpperInvariant(),
                    Source = "LOCAL DATABASE",
                    ProductForm = "UNKNOWN",
                    DensityOfExplosive = r.ExplosiveWeight,
                    WeightStrength = r.WeightStrength,
                    DetonationVelocity = null
                })
                .ToList();

            candidates.AddRange(localCandidates);

            var catalogCandidates = dbHelper?.GetExplosiveCatalogItems()
                .Select(item => new ExplosivePropertyData
                {
                    TradeName = item.TradeName?.Trim().ToUpperInvariant(),
                    Manufacturer = item.Manufacturer,
                    ExplosiveType = item.ExplosiveType,
                    ProductForm = string.IsNullOrWhiteSpace(item.ProductForm) ? "UNKNOWN" : item.ProductForm.Trim().ToUpperInvariant(),
                    Source = string.IsNullOrWhiteSpace(item.Source) ? "GLOBAL EXPLOSIVES CATALOG" : item.Source,
                    DensityOfExplosive = item.DensityOfExplosive,
                    DetonationVelocity = item.DetonationVelocity,
                    WeightStrength = item.WeightStrength
                })
                .Where(item => !string.IsNullOrWhiteSpace(item.TradeName))
                .ToList() ?? new List<ExplosivePropertyData>();

            candidates.AddRange(catalogCandidates);

            if (aiExplosiveTradeNames == null || aiExplosiveTradeNames.Length == 0)
            {
                try
                {
                    List<string> aiNames = await service.GetExplosiveTradeNamesAsync().ConfigureAwait(true);
                    if (aiNames != null)
                    {
                        aiExplosiveTradeNames = aiNames
                            .Where(name => !string.IsNullOrWhiteSpace(name))
                            .Select(name => name.Trim().ToUpperInvariant())
                            .Distinct(StringComparer.OrdinalIgnoreCase)
                            .OrderBy(name => name, StringComparer.OrdinalIgnoreCase)
                            .ToArray();
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"=== OpenAI explosive tradename fetch failed: {ex.Message} ===");
                }
            }

            candidates.AddRange((aiExplosiveTradeNames ?? Array.Empty<string>())
                .Where(name => !string.IsNullOrWhiteSpace(name))
                .Select(name => new ExplosivePropertyData
                {
                    TradeName = name.Trim().ToUpperInvariant(),
                    Source = "OPENAI CATALOG",
                    ProductForm = "UNKNOWN"
                }));

            if (!string.IsNullOrWhiteSpace(currentExplosiveName))
            {
                candidates.Add(new ExplosivePropertyData
                {
                    TradeName = currentExplosiveName.Trim().ToUpperInvariant(),
                    Source = "CURRENT ENTRY",
                    ProductForm = "UNKNOWN",
                    DensityOfExplosive = double.TryParse(txtExplosiveDensity.Text, out double density) ? density : (double?)null,
                    DetonationVelocity = double.TryParse(txtDetonationVelocity.Text, out double velocity) ? velocity : (double?)null,
                    WeightStrength = double.TryParse(txtWeightStrength.Text, out double ws) ? ws : (double?)null
                });
            }

            var merged = candidates
                .Where(c => !string.IsNullOrWhiteSpace(c.TradeName))
                .GroupBy(c => c.TradeName.Trim(), StringComparer.OrdinalIgnoreCase)
                .Select(group =>
                {
                    ExplosivePropertyData best = group
                        .OrderByDescending(GetExplosiveDataScore)
                        .ThenBy(c => c.Source)
                        .First();

                    foreach (var candidate in group)
                    {
                        if (!best.DensityOfExplosive.HasValue && candidate.DensityOfExplosive.HasValue)
                            best.DensityOfExplosive = candidate.DensityOfExplosive;

                        if (!best.DetonationVelocity.HasValue && candidate.DetonationVelocity.HasValue)
                            best.DetonationVelocity = candidate.DetonationVelocity;

                        if (!best.WeightStrength.HasValue && candidate.WeightStrength.HasValue)
                            best.WeightStrength = candidate.WeightStrength;
                    }

                    best.TradeName = best.TradeName.Trim().ToUpperInvariant();
                    best.ProductForm = string.IsNullOrWhiteSpace(best.ProductForm)
                        ? "UNKNOWN"
                        : best.ProductForm.Trim().ToUpperInvariant();
                    return best;
                })
                .OrderBy(c => c.TradeName, StringComparer.OrdinalIgnoreCase)
                .ToList();

            return merged;
        }

        private static int GetExplosiveDataScore(ExplosivePropertyData explosive)
        {
            if (explosive == null)
                return 0;

            int score = 0;
            if (explosive.DensityOfExplosive.HasValue && explosive.DensityOfExplosive.Value > 0) score++;
            if (explosive.DetonationVelocity.HasValue && explosive.DetonationVelocity.Value > 0) score++;
            if (explosive.WeightStrength.HasValue && explosive.WeightStrength.Value > 0) score++;
            return score;
        }

        private void ApplyExplosiveProperties(ExplosivePropertyData explosive, string selectedRange)
        {
            if (explosive == null)
                return;

            bool previousLoading = isLoadingRecord;
            isLoadingRecord = true;
            try
            {
                txtExplosiveName.Text = (explosive.TradeName ?? string.Empty).Trim().ToUpperInvariant();
                UpdateExplosiveSelectionCheckbox();

                if (explosive.DensityOfExplosive.HasValue)
                    txtExplosiveDensity.Text = explosive.DensityOfExplosive.Value.ToString("F2");

                if (explosive.DetonationVelocity.HasValue)
                    txtDetonationVelocity.Text = explosive.DetonationVelocity.Value.ToString("F0");

                if (explosive.WeightStrength.HasValue)
                    txtWeightStrength.Text = explosive.WeightStrength.Value.ToString("F2");
            }
            finally
            {
                isLoadingRecord = previousLoading;
            }

            if (!string.IsNullOrWhiteSpace(explosive.TradeName))
            {
                aiExplosiveTradeNames = (aiExplosiveTradeNames ?? Array.Empty<string>())
                    .Concat(new[] { explosive.TradeName.Trim().ToUpperInvariant() })
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .OrderBy(name => name, StringComparer.OrdinalIgnoreCase)
                    .ToArray();

                RefreshExplosiveNameComboBoxFromDatabase();
            }

            TryCalculateImpedanceValue();

            MessageBox.Show(
                $"Explosive properties loaded for {txtExplosiveName.Text}.\n\n" +
                $"Range: {(string.IsNullOrWhiteSpace(selectedRange) ? "TYPICAL" : selectedRange)}\n" +
                $"Density: {txtExplosiveDensity.Text}\n" +
                $"Detonation Velocity: {txtDetonationVelocity.Text}\n" +
                $"Weight Strength: {txtWeightStrength.Text}%",
                "Explosive Properties Loaded",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private double GetValueByRange(Range range, string selectedRange)
        {
            if (range == null)
                return 0.0;

            switch (selectedRange)
            {
                case "MIN":
                    return range.Min;
                case "MAX":
                    return range.Max;
                case "TYPICAL":
                default:
                    return range.Typical;
            }
        }

        private void ConfigureKInterceptRangeSelection(
            Range kRange,
            Range mRange,
            string selectedRange,
            double? preferredKIntercept,
            double? preferredMSlope,
            string category,
            string rockType)
        {
            Range fallbackKRange = GetDefaultKInterceptRangeForSelection(category, rockType);
            Range fallbackMRange = GetDefaultMSlopeRangeForSelection(category, rockType);

            Range normalizedKRange = NormalizeRangeForSelection(kRange, fallbackKRange, MinValidKIntercept, MaxValidKIntercept);
            Range normalizedMRange = NormalizeRangeForSelection(mRange, fallbackMRange, MinValidMSlope, MaxValidMSlope);

            kInterceptRangeOptions.Clear();
            kInterceptRangeOptions.Add(new KInterceptRangeOption("L", normalizedKRange.Min, normalizedMRange.Min));
            kInterceptRangeOptions.Add(new KInterceptRangeOption("M", normalizedKRange.Typical, normalizedMRange.Typical));
            kInterceptRangeOptions.Add(new KInterceptRangeOption("H", normalizedKRange.Max, normalizedMRange.Max));

            string preferredCode = ResolvePreferredKRangeCode(selectedRange, preferredKIntercept);

            isUpdatingKInterceptRangeSelection = true;
            try
            {
                txtKIntercept.Properties.Items.Clear();
                foreach (KInterceptRangeOption option in kInterceptRangeOptions)
                {
                    txtKIntercept.Properties.Items.Add(option.DisplayText);
                }

                int selectedIndex = kInterceptRangeOptions.FindIndex(option => option.Code == preferredCode);
                if (selectedIndex < 0)
                    selectedIndex = 1;
                if (selectedIndex < 0)
                    selectedIndex = 0;

                txtKIntercept.SelectedIndex = selectedIndex;
                KInterceptRangeOption selectedOption = kInterceptRangeOptions[selectedIndex];
                txtKIntercept.EditValue = selectedOption.DisplayText;
                txtmSlope.Text = selectedOption.MSlope.ToString("F2");
            }
            finally
            {
                isUpdatingKInterceptRangeSelection = false;
            }
        }

        private static Range NormalizeRangeForSelection(Range range, Range fallback, double minBound, double maxBound)
        {
            if (range == null)
                return fallback;

            double min = range.Min;
            double max = range.Max;
            double typical = range.Typical;

            bool invalid = !double.IsFinite(min) || !double.IsFinite(max) || !double.IsFinite(typical);
            if (invalid)
                return fallback;

            if (Math.Abs(min - max) < 0.0001d && Math.Abs(typical - min) < 0.0001d)
                return fallback;

            min = Math.Max(minBound, Math.Min(maxBound, min));
            max = Math.Max(minBound, Math.Min(maxBound, max));
            if (min > max)
            {
                double temp = min;
                min = max;
                max = temp;
            }

            typical = Math.Max(minBound, Math.Min(maxBound, typical));
            if (typical < min)
                typical = min;
            if (typical > max)
                typical = max;

            return new Range { Min = min, Typical = typical, Max = max };
        }

        private Range GetDefaultKInterceptRangeForSelection(string category, string rockType)
        {
            string normalizedStrength = NormalizeRelativeStrength(category) ?? "MEDIUM";
            string normalizedType = NormalizeRockTypeClassification(rockType) ?? string.Empty;
            bool isIgneous = string.Equals(normalizedType, "IGNEOUS", StringComparison.OrdinalIgnoreCase);
            bool isMetamorphic = string.Equals(normalizedType, "METAMORPHIC", StringComparison.OrdinalIgnoreCase);
            bool isOre = string.Equals(normalizedType, "MINERAL ONLY", StringComparison.OrdinalIgnoreCase)
                || string.Equals(normalizedType, "ORE", StringComparison.OrdinalIgnoreCase)
                || normalizedType.IndexOf("MINERAL", StringComparison.OrdinalIgnoreCase) >= 0
                || normalizedType.IndexOf("ORE", StringComparison.OrdinalIgnoreCase) >= 0;

            switch (normalizedStrength)
            {
                case "HARD":
                    if (isIgneous) return new Range { Min = 300d, Max = 500d, Typical = 400d };
                    if (isMetamorphic) return new Range { Min = 280d, Max = 480d, Typical = 380d };
                    if (isOre) return new Range { Min = 320d, Max = 550d, Typical = 435d };
                    return new Range { Min = 250d, Max = 450d, Typical = 350d };

                case "SOFT":
                    if (isIgneous) return new Range { Min = 100d, Max = 200d, Typical = 150d };
                    if (isMetamorphic) return new Range { Min = 90d, Max = 180d, Typical = 135d };
                    if (isOre) return new Range { Min = 80d, Max = 150d, Typical = 115d };
                    return new Range { Min = 70d, Max = 150d, Typical = 110d };

                case "MEDIUM":
                default:
                    if (isIgneous) return new Range { Min = 200d, Max = 350d, Typical = 275d };
                    if (isMetamorphic) return new Range { Min = 180d, Max = 330d, Typical = 255d };
                    if (isOre) return new Range { Min = 210d, Max = 380d, Typical = 295d };
                    return new Range { Min = 150d, Max = 300d, Typical = 225d };
            }
        }

        private Range GetDefaultMSlopeRangeForSelection(string category, string rockType)
        {
            string normalizedStrength = NormalizeRelativeStrength(category) ?? "MEDIUM";
            string normalizedType = NormalizeRockTypeClassification(rockType) ?? string.Empty;
            bool isIgneous = string.Equals(normalizedType, "IGNEOUS", StringComparison.OrdinalIgnoreCase);
            bool isMetamorphic = string.Equals(normalizedType, "METAMORPHIC", StringComparison.OrdinalIgnoreCase);
            bool isOre = string.Equals(normalizedType, "MINERAL ONLY", StringComparison.OrdinalIgnoreCase)
                || string.Equals(normalizedType, "ORE", StringComparison.OrdinalIgnoreCase)
                || normalizedType.IndexOf("MINERAL", StringComparison.OrdinalIgnoreCase) >= 0
                || normalizedType.IndexOf("ORE", StringComparison.OrdinalIgnoreCase) >= 0;

            switch (normalizedStrength)
            {
                case "HARD":
                    if (isIgneous) return new Range { Min = 1.30d, Max = 1.70d, Typical = 1.50d };
                    if (isMetamorphic) return new Range { Min = 1.35d, Max = 1.75d, Typical = 1.55d };
                    if (isOre) return new Range { Min = 1.30d, Max = 1.65d, Typical = 1.48d };
                    return new Range { Min = 1.40d, Max = 1.80d, Typical = 1.60d };

                case "SOFT":
                    if (isIgneous) return new Range { Min = 1.70d, Max = 2.10d, Typical = 1.90d };
                    if (isMetamorphic) return new Range { Min = 1.75d, Max = 2.15d, Typical = 1.95d };
                    if (isOre) return new Range { Min = 1.80d, Max = 2.20d, Typical = 2.00d };
                    return new Range { Min = 1.80d, Max = 2.30d, Typical = 2.05d };

                case "MEDIUM":
                default:
                    if (isIgneous) return new Range { Min = 1.50d, Max = 1.90d, Typical = 1.70d };
                    if (isMetamorphic) return new Range { Min = 1.55d, Max = 1.95d, Typical = 1.75d };
                    if (isOre) return new Range { Min = 1.50d, Max = 1.85d, Typical = 1.68d };
                    return new Range { Min = 1.60d, Max = 2.00d, Typical = 1.80d };
            }
        }

        private string ResolvePreferredKRangeCode(string selectedRange, double? preferredKIntercept)
        {
            if (preferredKIntercept.HasValue && kInterceptRangeOptions.Count > 0)
            {
                KInterceptRangeOption closest = kInterceptRangeOptions
                    .OrderBy(option => Math.Abs(option.KIntercept - preferredKIntercept.Value))
                    .FirstOrDefault();
                if (closest != null)
                    return closest.Code;
            }

            switch ((selectedRange ?? string.Empty).Trim().ToUpperInvariant())
            {
                case "MIN":
                    return "L";
                case "MAX":
                    return "H";
                case "TYPICAL":
                default:
                    return "M";
            }
        }

        private void SyncMSlopeToKInterceptSelection()
        {
            if (isUpdatingKInterceptRangeSelection)
                return;

            if (!TryGetSelectedKInterceptRangeOption(out KInterceptRangeOption selectedOption))
                return;

            isUpdatingKInterceptRangeSelection = true;
            try
            {
                txtmSlope.Text = selectedOption.MSlope.ToString("F2");
            }
            finally
            {
                isUpdatingKInterceptRangeSelection = false;
            }
        }

        private bool TryGetSelectedKInterceptValue(out double value)
        {
            value = 0d;
            if (!TryGetSelectedKInterceptRangeOption(out KInterceptRangeOption selectedOption))
                return false;

            value = selectedOption.KIntercept;
            return true;
        }

        private bool TryGetSelectedKInterceptRangeOption(out KInterceptRangeOption selectedOption)
        {
            selectedOption = null;

            string text = (txtKIntercept?.Text ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(text))
                return false;

            selectedOption = kInterceptRangeOptions.FirstOrDefault(option =>
                string.Equals(option.DisplayText, text, StringComparison.OrdinalIgnoreCase));
            if (selectedOption != null)
                return true;

            int separatorIndex = text.IndexOf('-');
            if (separatorIndex >= 0)
            {
                string numericPart = text.Substring(separatorIndex + 1).Trim();
                if (double.TryParse(numericPart, out double parsedK))
                {
                    selectedOption = kInterceptRangeOptions.FirstOrDefault(option => Math.Abs(option.KIntercept - parsedK) < 0.0001);
                    if (selectedOption != null)
                        return true;
                }
            }

            return false;
        }

        private bool IsKInterceptFieldChanged(double? databaseValue)
        {
            if (!TryGetSelectedKInterceptValue(out double selectedKIntercept))
                return databaseValue.HasValue;

            if (!databaseValue.HasValue)
                return true;

            return Math.Abs(selectedKIntercept - databaseValue.Value) > 0.0001;
        }

        private sealed class KInterceptRangeOption
        {
            public KInterceptRangeOption(string code, double kIntercept, double mSlope)
            {
                Code = code;
                KIntercept = kIntercept;
                MSlope = mSlope;
            }

            public string Code { get; }
            public double KIntercept { get; }
            public double MSlope { get; }
            public string DisplayText => $"{Code} - {KIntercept:F2}";
        }

        /// <summary>
        /// Event handler for when rock name is entered - populates RMR, RQD, and JRC from database
        /// </summary>
        private void TxtRockName_EditValueChanged(object sender, EventArgs e)
        {
            // Skip if loading a record or if field is empty
            if (isLoadingRecord || string.IsNullOrWhiteSpace(txtRockName.Text))
            {
                return;
            }

            // In New mode the rock/ore name must remain a free text entry and must not
            // auto-select/load a previously saved record.
            if (isNewRecordEntryMode)
            {
                return;
            }

            try
            {
                string rockName = txtRockName.Text.Trim().ToUpper();

                // Propagate the rock/ore name to the Saved Records combobox.
                PropagateRockNameToSavedRecords(txtRockName.Text.Trim());

                // Search for the rock in the database
                var rockData = rockPropsDb.GetByName(rockName);

                if (rockData != null)
                {
                    // Populate RMR, RQD, and JRC with typical values if they exist
                    if (rockData.RMR != null)
                    {
                        txtRMR.Text = rockData.RMR.Typical.ToString("F0");
                    }
                    else
                    {
                        // Generate default values based on category if not in database
                        txtRMR.Text = GetDefaultRMR(rockData.Category).ToString("F0");
                    }

                    if (rockData.RQD != null)
                    {
                        txtRQD.Text = rockData.RQD.Typical.ToString("F0");
                    }
                    else
                    {
                        txtRQD.Text = GetDefaultRQD(rockData.Category).ToString("F0");
                    }

                    if (rockData.JRC != null)
                    {
                        txtJRC.Text = rockData.JRC.Typical.ToString("F0");
                    }
                    else
                    {
                        txtJRC.Text = GetDefaultJRC(rockData.Category).ToString("F0");
                    }

                    // Populate seismic attenuation constants K and m as linked Low/Typical/High selections.
                    ConfigureKInterceptRangeSelection(
                        rockData.KIntercept,
                        rockData.MSlope,
                        "TYPICAL",
                        preferredKIntercept: null,
                        preferredMSlope: null,
                        category: rockData.Category,
                        rockType: rockData.RockType);

                    // Keep rock type, strength, and alias synchronized with the selected rock/ore.
                    txtRockType.EditValue = NormalizeRockTypeClassification(rockData.RockType) ?? string.Empty;
                    cboRelativeStrength.EditValue = NormalizeRelativeStrength(rockData.Category) ?? string.Empty;
                    txtAlias.Text = rockData.Alias ?? string.Empty;

                    unsavedChangesDirty = false;
                    baselineRecord = GetRockDataFromForm();
                    if (currentRecord != null)
                    {
                        baselineRecord.Id = currentRecord.Id;
                        baselineRecord.DateCreated = currentRecord.DateCreated;
                        baselineRecord.DateModified = currentRecord.DateModified;
                    }
                }
            }
            catch (Exception ex)
            {
                // Silently handle errors to avoid interrupting user input
                System.Diagnostics.Debug.WriteLine($"Error populating geological data: {ex.Message}");
            }
        }

        private async void txtExplosiveName_SelectedValueChanged(object sender, EventArgs e)
        {
            UpdateExplosiveSelectionCheckbox();
            if (isLoadingRecord)
                return;

            string explosiveName = (txtExplosiveName.Text ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(explosiveName))
            {
                PrepareForNewExplosiveEntry(clearExplosiveName: true, preserveExplosiveName: null);
                return;
            }

            if (chkExplosive != null)
                chkExplosive.Checked = true;

            bool previousLoadingState = isLoadingRecord;
            isLoadingRecord = true;
            unsavedChangesDirty = false;

            try
            {
                // Clear prior values so selected explosive values are applied deterministically.
                txtExplosiveDensity.Text = string.Empty;
                txtWeightStrength.Text = string.Empty;
                txtDetonationVelocity.Text = string.Empty;

                // 1) Prefer the synced global explosive catalog values.
                ExplosiveCatalogItem catalogMatch = (dbHelper?.GetExplosiveCatalogItems() ?? new List<ExplosiveCatalogItem>())
                    .Where(item => !string.IsNullOrWhiteSpace(item?.TradeName) &&
                                   string.Equals(item.TradeName.Trim(), explosiveName, StringComparison.OrdinalIgnoreCase))
                    .OrderByDescending(item => item.DensityOfExplosive.HasValue ? 1 : 0)
                    .ThenByDescending(item => item.WeightStrength.HasValue ? 1 : 0)
                    .ThenByDescending(item => item.DetonationVelocity.HasValue ? 1 : 0)
                    .ThenByDescending(item => item.DateImported)
                    .FirstOrDefault();

                if (catalogMatch != null)
                {
                    if (catalogMatch.DensityOfExplosive.HasValue)
                        txtExplosiveDensity.Text = catalogMatch.DensityOfExplosive.Value.ToString("F2");

                    if (catalogMatch.WeightStrength.HasValue)
                        txtWeightStrength.Text = catalogMatch.WeightStrength.Value.ToString("F2");

                    if (catalogMatch.DetonationVelocity.HasValue)
                        txtDetonationVelocity.Text = catalogMatch.DetonationVelocity.Value.ToString("F0");
                }

                // 2) Fill any remaining gaps from local saved records.
                List<RockData> records = dbHelper?.GetAllRockData() ?? new List<RockData>();
                RockData match = records
                    .Where(r => !string.IsNullOrWhiteSpace(r?.ExplosiveName) &&
                                string.Equals(r.ExplosiveName.Trim(), explosiveName, StringComparison.OrdinalIgnoreCase))
                    .OrderByDescending(r => r.DateModified)
                    .ThenByDescending(r => r.DateCreated)
                    .FirstOrDefault();

                if (match != null)
                {
                    if (string.IsNullOrWhiteSpace(txtExplosiveDensity.Text) && match.ExplosiveWeight.HasValue)
                        txtExplosiveDensity.Text = match.ExplosiveWeight.Value.ToString("F2");

                    if (string.IsNullOrWhiteSpace(txtWeightStrength.Text) && match.WeightStrength.HasValue)
                        txtWeightStrength.Text = match.WeightStrength.Value.ToString("F2");
                }

                bool hasDensity = double.TryParse(txtExplosiveDensity.Text, out double parsedDensity) && parsedDensity > 0;
                bool hasWeightStrength = double.TryParse(txtWeightStrength.Text, out double parsedWeightStrength) && parsedWeightStrength > 0;
                bool hasDetonationVelocity = double.TryParse(txtDetonationVelocity.Text, out double parsedDetonationVelocity) && parsedDetonationVelocity > 0;

                bool needsAiEnrichment = !hasDensity || !hasWeightStrength || !hasDetonationVelocity;

                if (needsAiEnrichment)
                {
                    try
                    {
                        var service = CreateOpenAIRockService();
                        ExplosivePropertyData aiExplosive = await service.GetExplosivePropertiesAsync(explosiveName).ConfigureAwait(true);

                        if (aiExplosive != null)
                        {
                            if (!hasDensity && aiExplosive.DensityOfExplosive.HasValue)
                                txtExplosiveDensity.Text = aiExplosive.DensityOfExplosive.Value.ToString("F2");

                            if (!hasDetonationVelocity && aiExplosive.DetonationVelocity.HasValue)
                                txtDetonationVelocity.Text = aiExplosive.DetonationVelocity.Value.ToString("F0");

                            if (!hasWeightStrength && aiExplosive.WeightStrength.HasValue)
                                txtWeightStrength.Text = aiExplosive.WeightStrength.Value.ToString("F2");
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"=== OpenAI explosive lookup failed for '{explosiveName}': {ex.Message} ===");
                    }
                }

                // Ensure explosive energy-dependent values are recalculated from selected explosive values.
                TryCalculateBulkStrength();
                TryCalculateImpedanceValue();
                TryCalculateTotalMass();
                TryCalculateTotalEnergy();
            }
            finally
            {
                isLoadingRecord = previousLoadingState;
                unsavedChangesDirty = false;
                baselineRecord = GetRockDataFromForm();
                if (currentRecord != null)
                {
                    baselineRecord.Id = currentRecord.Id;
                    baselineRecord.DateCreated = currentRecord.DateCreated;
                    baselineRecord.DateModified = currentRecord.DateModified;
                }
            }
        }

        /// <summary>
        /// Handler wired to the Rock/Ore Name combobox selection. When the user picks (or
        /// commits) a rock/ore type, this completes its properties from the local database
        /// if available, otherwise it queries OpenAI and applies the returned properties.
        /// Also asks whether Energy Dissipation explosive parameters should be included.
        /// </summary>
        private async void txtRockName_SelectedValueChanged(object sender, EventArgs e)
        {
            if (isLoadingRecord || isNewRecordEntryMode)
                return;

            string rockName = (txtRockName.Text ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(rockName))
            {
                PrepareForNewRockEntry(clearRockName: true, preserveRockName: null);
                return;
            }

            bool calculateEnergyDissipation = ShouldCalculateEnergyDissipationForRockSelection();
            SetEnergyDissipationParametersEnabled(calculateEnergyDissipation);
            if (calculateEnergyDissipation)
                FocusExplosiveInputForIncludedEnergyDissipation();

            bool previousLoadingState = isLoadingRecord;
            isLoadingRecord = true;
            unsavedChangesDirty = false;

            // Propagate the selected rock/ore name to the Saved Records combobox.
            PropagateRockNameToSavedRecords(rockName);

            // 1) Try the local database first.
            RockPropertyData rock = rockPropsDb.GetByName(rockName);
            if (rock != null)
            {
                ShowProgressBar();
                SetProgress(40);
                ApplyRockProperties(rock, "TYPICAL");
                SetProgress(100);
                HideProgressBar();

                isLoadingRecord = previousLoadingState;
                unsavedChangesDirty = false;
                baselineRecord = GetRockDataFromForm();
                if (currentRecord != null)
                {
                    baselineRecord.Id = currentRecord.Id;
                    baselineRecord.DateCreated = currentRecord.DateCreated;
                    baselineRecord.DateModified = currentRecord.DateModified;
                }
                return;
            }

            // 2) Not found locally - ask OpenAI to supply the properties.
            try
            {
                Cursor = Cursors.WaitCursor;
                ShowProgressBar();
                SetProgress(15);

                var service = CreateOpenAIRockService();
                SetProgress(40);
                RockPropertyData aiRock = await service.GetRockPropertiesAsync(rockName).ConfigureAwait(true);

                if (aiRock != null)
                {
                    PersistRockPropertyToCatalog(aiRock);
                    SetProgress(75);
                    ApplyRockProperties(aiRock, "TYPICAL");
                    SetProgress(100);
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"=== OpenAI returned no properties for '{rockName}' ===");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"=== OpenAI property lookup failed for '{rockName}': {ex.Message} ===");
            }
            finally
            {
                isLoadingRecord = previousLoadingState;
                unsavedChangesDirty = false;
                baselineRecord = GetRockDataFromForm();
                if (currentRecord != null)
                {
                    baselineRecord.Id = currentRecord.Id;
                    baselineRecord.DateCreated = currentRecord.DateCreated;
                    baselineRecord.DateModified = currentRecord.DateModified;
                }
                HideProgressBar();
                Cursor = Cursors.Default;
            }
        }

        /// <summary>
        /// Selects the matching entry in the Saved Records combobox for the given rock/ore name.
        /// Saved record items are displayed as "RockName - RockType", so the name is matched
        /// against the portion before the " - " separator (case-insensitive).
        /// </summary>
        private void PropagateRockNameToSavedRecords(string rockName)
        {
            if (cboSavedRecords == null)
                return;

            try
            {
                bool previousUpdatingFlag = isUpdatingComboBox;
                isUpdatingComboBox = true;

                if (string.IsNullOrWhiteSpace(rockName))
                {
                    cboSavedRecords.SelectedIndex = -1;
                    cboSavedRecords.Text = string.Empty;
                    isUpdatingComboBox = previousUpdatingFlag;
                    return;
                }

                int matchIndex = -1;
                for (int i = 0; i < cboSavedRecords.Properties.Items.Count; i++)
                {
                    ComboBoxItem item = cboSavedRecords.Properties.Items[i] as ComboBoxItem;
                    if (item == null || string.IsNullOrEmpty(item.Text))
                        continue;

                    int separatorIndex = item.Text.IndexOf(" - ", StringComparison.Ordinal);
                    string itemName = separatorIndex >= 0 ? item.Text.Substring(0, separatorIndex) : item.Text;

                    if (string.Equals(itemName.Trim(), rockName.Trim(), StringComparison.OrdinalIgnoreCase))
                    {
                        matchIndex = i;
                        break;
                    }
                }

                cboSavedRecords.SelectedIndex = matchIndex;

                // If no saved record matches, still show the rock/ore name in the control
                // so the selection is visibly propagated.
                if (matchIndex < 0)
                {
                    cboSavedRecords.Text = rockName;
                }

                isUpdatingComboBox = previousUpdatingFlag;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error propagating rock name to saved records: {ex.Message}");
            }
        }

        private void PropagateSavedRecordNameToRockName(string savedRecordName)
        {
            if (txtRockName == null)
                return;

            string rockName = (savedRecordName ?? string.Empty).Trim();
            int separatorIndex = rockName.IndexOf(" - ", StringComparison.Ordinal);
            if (separatorIndex >= 0)
                rockName = rockName.Substring(0, separatorIndex).Trim();

            if (string.Equals(txtRockName.Text?.Trim(), rockName, StringComparison.Ordinal))
                return;

            bool previousLoadingState = isLoadingRecord;
            bool previousUpdatingFlag = isUpdatingComboBox;
            try
            {
                isLoadingRecord = true;
                isUpdatingComboBox = true;
                txtRockName.Text = rockName;
            }
            finally
            {
                isUpdatingComboBox = previousUpdatingFlag;
                isLoadingRecord = previousLoadingState;
            }
        }

        private static OpenAIRockService CreateOpenAIRockService()
        {
            string apiKey = LocalSecretStore.TryGetOpenAiKey();
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                apiKey = LocalSecretStore.PromptAndSaveOpenAiKey();
            }

            if (string.IsNullOrWhiteSpace(apiKey))
                throw new InvalidOperationException("An OpenAI API key was not provided or saved locally.");

            return new OpenAIRockService(apiKey);
        }


        /// <summary>
        /// Populates all rock/ore property fields from the supplied <see cref="RockPropertyData"/>
        /// using the requested range (MIN/MAX/TYPICAL), then runs the dependent calculations so
        /// the Dynamic Characteristics and Local Strengths groupboxes are completed.
        /// </summary>
        private void ApplyRockProperties(RockPropertyData rock, string range)
        {
            if (rock == null)
                return;

            // Rock/Ore identification
            txtRockType.EditValue = NormalizeRockTypeClassification(rock.RockType) ?? string.Empty;

            cboRelativeStrength.EditValue = NormalizeRelativeStrength(rock.Category) ?? string.Empty;

            if (!string.IsNullOrWhiteSpace(rock.Alias))
                txtAlias.Text = rock.Alias;

            double pWaveVel = GetValueByRange(rock.PWaveVelocity, range);
            double sWaveVel = GetValueByRange(rock.SWaveVelocity, range);
            double density = GetValueByRange(rock.Density, range);
            double staticTensile = GetValueByRange(rock.StaticTensile, range);
            double staticCompressive = GetValueByRange(rock.StaticCompressive, range);
            double dynTensile = GetValueByRange(rock.DynamicTensile, range);
            double dynCompressive = GetValueByRange(rock.DynamicCompressive, range);

            // Density fields (guard against circular TextChanged updates)
            isUpdatingDensity = true;
            if (density > 0)
            {
                txtGeologyDensity.Text = density.ToString("F2");
                txtDensity.Text = density.ToString("F2");
                txtVelocityDensity.Text = density.ToString("F2");
            }
            isUpdatingDensity = false;

            if (density > 0)
            {
                try
                {
                    double specificVolume = CalculateSpecificVolume(density);
                    txtSpecificVolume.Text = specificVolume.ToString("F2");
                }
                catch (ArgumentException)
                {
                    txtSpecificVolume.Clear();
                }
            }

            // Velocities and strengths
            if (pWaveVel > 0) txtDynamicPWaveVelocity.Text = pWaveVel.ToString("F2");
            if (sWaveVel > 0) txtDynamicSWaveVelocity.Text = sWaveVel.ToString("F2");
            if (staticTensile > 0) txtStaticTensile.Text = staticTensile.ToString("F2");
            if (staticCompressive > 0) txtStaticCompressive.Text = staticCompressive.ToString("F2");
            if (dynTensile > 0) txtDynamicTensile.Text = dynTensile.ToString("F2");
            if (dynCompressive > 0) txtDynamicCompressive.Text = dynCompressive.ToString("F2");

            if (pWaveVel > 0) txtPWaveVelocity.Text = pWaveVel.ToString("F2");
            if (sWaveVel > 0) txtSWaveVelocity.Text = sWaveVel.ToString("F2");

            // Derive Young's Modulus and Poisson's Ratio from wave velocities when possible
            if (pWaveVel > 0 && sWaveVel > 0 && density > 0 && pWaveVel > sWaveVel)
            {
                double vp2 = pWaveVel * pWaveVel;
                double vs2 = sWaveVel * sWaveVel;
                double poissonsRatio = (vp2 - 2 * vs2) / (2 * (vp2 - vs2));
                double youngsModulus = (density * vs2 * (3 * vp2 - 4 * vs2)) / (vp2 - vs2) / 1000000000.0;

                txtYoungsModulus.Text = youngsModulus.ToString("F2");
                txtPoissonsRatio.Text = poissonsRatio.ToString("F2");
            }

            // Geology and attenuation constants
            double rmr = GetValueByRange(rock.RMR, range);
            double rqd = GetValueByRange(rock.RQD, range);
            double jrc = GetValueByRange(rock.JRC, range);

            if (rmr > 0) txtRMR.Text = rmr.ToString("F0");
            if (rqd > 0) txtRQD.Text = rqd.ToString("F0");
            if (jrc > 0) txtJRC.Text = jrc.ToString("F0");

            ConfigureKInterceptRangeSelection(
                rock.KIntercept,
                rock.MSlope,
                range,
                preferredKIntercept: null,
                preferredMSlope: null,
                category: rock.Category,
                rockType: rock.RockType);

            // Run the full calculation chain so dynamic/local-strength outputs complete.
            if (!string.IsNullOrWhiteSpace(txtYoungsModulus.Text) &&
                !string.IsNullOrWhiteSpace(txtPoissonsRatio.Text) &&
                !string.IsNullOrWhiteSpace(txtDensity.Text))
            {
                btnCalculate_Click(this, EventArgs.Empty);
            }

            // Force attenuation recompute after rock selection so PPV/Stress always refresh
            // even when intermediate TextChanged handlers are skipped during loading.
            TryCalculatePredictedPpv();
            TryCalculateStressMpa();
        }

        /// <summary>
        /// Get default RMR value based on rock category
        /// </summary>
        private double GetDefaultRMR(string category)
        {
            switch (category?.ToUpper())
            {
                case "HARD":
                    return 75; // Good rock quality
                case "MEDIUM":
                    return 55; // Fair rock quality
                case "SOFT":
                    return 35; // Poor rock quality
                default:
                    return 50; // Average
            }
        }

        /// <summary>
        /// Get default RQD value based on rock category
        /// </summary>
        private double GetDefaultRQD(string category)
        {
            switch (category?.ToUpper())
            {
                case "HARD":
                    return 85; // Excellent quality
                case "MEDIUM":
                    return 62; // Good quality
                case "SOFT":
                    return 38; // Fair quality
                default:
                    return 60; // Average
            }
        }

        /// <summary>
        /// Get default JRC value based on rock category
        /// </summary>
        private double GetDefaultJRC(string category)
        {
            switch (category?.ToUpper())
            {
                case "HARD":
                    return 11; // Rough, undulating joints
                case "MEDIUM":
                    return 9; // Smooth, undulating joints
                case "SOFT":
                    return 7; // Smooth, nearly planar joints
                default:
                    return 9; // Average
            }
        }

        /// <summary>
        /// Get default K intercept value based on rock category
        /// K represents the site constant for seismic attenuation
        /// </summary>
        private double GetDefaultKIntercept(string category)
        {
            switch (category?.ToUpper())
            {
                case "HARD":
                    return 350; // Higher K - better wave transmission
                case "MEDIUM":
                    return 225; // Moderate K
                case "SOFT":
                    return 110; // Lower K - poor wave transmission
                default:
                    return 250; // Average
            }
        }

        /// <summary>
        /// Get default m slope value based on rock category
        /// m represents the attenuation exponent (higher m = faster attenuation)
        /// </summary>
        private double GetDefaultMSlope(string category)
        {
            switch (category?.ToUpper())
            {
                case "HARD":
                    return 1.6; // Lower m - slower attenuation
                case "MEDIUM":
                    return 1.8; // Moderate m
                case "SOFT":
                    return 2.05; // Higher m - faster attenuation
                default:
                    return 1.7; // Average
            }
        }

        private void grpSavedRecords_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtStressMPa_EditValueChanged(object sender, EventArgs e)
        {

        }

        private void grpInput_Paint(object sender, PaintEventArgs e)
        {

        }
    }

    // Helper class for ComboBox items
    public class ComboBoxItem
    {
        public string Text { get; set; }
        public int Value { get; set; }

        public override string ToString()
        {
            return Text;
        }
    }

    // Helper class for Grid Results
    public class ResultRow
    {
        public string Parameters { get; set; }
        public string Values { get; set; }
        public string Units { get; set; }
        public bool IsBold { get; set; }
        public Color TextColor { get; set; } = Color.Black;
        public float FontSize { get; set; } = 9F;
    }

    /// <summary>
    /// COM IOleMessageFilter implementation that automatically retries COM calls rejected by a
    /// busy server (such as Excel), preventing "Call was rejected by callee"
    /// (RPC_E_CALL_REJECTED / RPC_E_SERVERCALL_RETRYLATER) errors during automation.
    /// Based on the Microsoft-recommended pattern (KB 201724).
    /// </summary>
    internal class MessageFilter : IOleMessageFilter
    {
        [DllImport("Ole32.dll")]
        private static extern int CoRegisterMessageFilter(IOleMessageFilter newFilter, out IOleMessageFilter oldFilter);

        public static void Register()
        {
            IOleMessageFilter newFilter = new MessageFilter();
            int ret = CoRegisterMessageFilter(newFilter, out _);
        }

        public static void Revoke()
        {
            CoRegisterMessageFilter(null, out _);
        }

        // Handle incoming calls - allow them through.
        int IOleMessageFilter.HandleInComingCall(int dwCallType, System.IntPtr hTaskCaller, int dwTickCount, System.IntPtr lpInterfaceInfo)
        {
            // SERVERCALL_ISHANDLED
            return 0;
        }

        // Called when a COM call is rejected because the server is busy.
        int IOleMessageFilter.RetryRejectedCall(System.IntPtr hTaskCallee, int dwTickCount, int dwRejectType)
        {
            // SERVERCALL_RETRYLATER == 2: ask COM to retry the call after 99 ms.
            if (dwRejectType == 2)
            {
                return 99;
            }
            // -1: cancel the call.
            return -1;
        }

        int IOleMessageFilter.MessagePending(System.IntPtr hTaskCallee, int dwTickCount, int dwPendingType)
        {
            // PENDINGMSG_WAITDEFPROCESS
            return 2;
        }
    }

    [ComImport, Guid("00000016-0000-0000-C000-000000000046"),
     InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface IOleMessageFilter
    {
        [PreserveSig]
        int HandleInComingCall(int dwCallType, System.IntPtr hTaskCaller, int dwTickCount, System.IntPtr lpInterfaceInfo);

        [PreserveSig]
        int RetryRejectedCall(System.IntPtr hTaskCallee, int dwTickCount, int dwRejectType);

        [PreserveSig]
        int MessagePending(System.IntPtr hTaskCallee, int dwTickCount, int dwPendingType);
    }
}
