using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace RockOrePropertiesDatabase
{
    public partial class CalculationDetailsForm : XtraForm
    {
        public const string EnergyDissipationGroupName = "grpEnergyDissipation";
        public const string DynamicCharacteristicsGroupName = "grpDynamicChar";
        public const string LocalStrengthsGroupName = "grpLocalStrengths";

        public CalculationDetailsForm()
        {
            InitializeComponent();
            ReindexDynamicCharacteristicsTextBoxesTopToBottom();
            ReindexLocalStrengthTextBoxesTopToBottom();
            ReindexEnergyDissipationControlsRowMajor();
            SetPreviewTextEditModes(this);
            EnsureControlsVisible(this);
            ButtonSelectionHighlighter.Apply(this);
            previewBtnAi.Visible = true;
            previewChkExplosive.Visible = true;
        }

        public GroupControl EnergyDissipationGroup => previewGrpEnergyDissipation;
        public GroupControl DynamicCharacteristicsGroup => previewGrpDynamicChar;
        public GroupControl LocalStrengthsGroup => previewGrpLocalStrengths;
        public GroupControl SavedRecordsGroup => previewGrpSavedRecords;
        public ComboBoxEdit SavedRecordsControl => previewCboSavedRecords;
        public SimpleButton NewRecordButton => null;
        public SimpleButton DeleteRecordButton => previewBtnDelete;
        public SimpleButton SaveRecordButton => previewBtnSave;
        public SimpleButton ListRecordsButton => previewBtnList;
        public ComboBoxEdit ExplosiveNameControl => previewTxtExplosiveName;
        public TextEdit DiameterControl => previewTxtDiameter;
        public TextEdit BlastholeCollarControl => previewTxtBlastholeCollar;
        public TextEdit BlastholeDepthControl => previewTxtBlastholeDepth;
        public TextEdit LengthControl => previewTxtLength;
        public TextEdit LDRatioControl => previewTxtLDRatio;
        public TextEdit ExplosiveDensityControl => previewTxtExplosiveDensity;
        public TextEdit WeightStrengthControl => previewTxtWeightStrength;
        public TextEdit BulkStrengthControl => previewTxtBulkStrength;
        public TextEdit TotalMassControl => previewTxtTotalMass;
        public TextEdit TotalQControl => previewTxtTotalQ;
        public TextEdit DetonationVelocityControl => previewTxtDetonationVelocity;
        public TextEdit ImpedanceValueEnergyControl => previewTxtImpedanceValueEnergy;
        public TextEdit DetonationPressureControl => previewTxtDetonationPressure;
        public TextEdit GasPressureControl => previewTxtGasPressure;
        public TextEdit DistanceControl => previewTxtDistance;
        public TextEdit ChargePerDelayControl => previewTxtChargePerDelay;
        public TextEdit ScaledDistanceControl => previewTxtScaledDistance;
        public TextEdit ScaledTimeControl => previewTxtScaledTime;
        public TextEdit ChargeEnergyPerDelayControl => previewTxtChargeEnergyPerDelay;
        public SimpleButton ExplosiveAiButton => previewBtnAi;
        public SimpleButton RefreshCalculationsButton => previewBtnRefreshCalculations;
        public CheckEdit ExplosiveCheckbox => previewChkExplosive;
        public TextEdit DynamicYoungsModulusControl => previewTxtDynamicYoungs;
        public TextEdit DynamicBulkModulusControl => previewTxtDynamicBulk;
        public TextEdit DynamicShearModulusControl => previewTxtDynamicShear;
        public TextEdit DynamicPoissonsRatioControl => previewTxtDynamicPoisson;
        public TextEdit FractureIndexControl => previewTxtFracture;
        public TextEdit DynamicPWaveVelocityControl => previewTxtDynamicPWave;
        public TextEdit DynamicSWaveVelocityControl => previewTxtDynamicSWave;
        public TextEdit ImpedanceValueControl => previewTxtImpedance;
        public TextEdit PredictedPPVControl => previewTxtPpv;
        public TextEdit StressMPaControl => previewTxtStress;
        public TextEdit StressBoreholePressureControl => previewTxtStressBoreholePressure;
        public TextEdit StaticTensileControl => previewTxtStaticTensile;
        public TextEdit StaticCompressiveControl => previewTxtStaticCompressive;
        public TextEdit DynamicTensileControl => previewTxtDynamicTensile;
        public TextEdit DynamicCompressiveControl => previewTxtDynamicCompressive;
        public TextEdit InSituTensileControl => previewTxtInSituTensile;
        public TextEdit InSituCompressiveControl => previewTxtInSituCompressive;
        public SimpleButton ExportButton => previewBtnExport;
        public RedProgressBar ProgressBar => previewProgressBar;

        private void ReindexDynamicCharacteristicsTextBoxesTopToBottom()
        {
            if (previewGrpDynamicChar == null)
                return;

            var textBoxes = previewGrpDynamicChar.Controls.Cast<Control>()
                .Where(control => control is TextEdit)
                .OrderBy(control => control.Top)
                .ThenBy(control => control.Left)
                .ThenBy(control => control.Name, StringComparer.OrdinalIgnoreCase)
                .ToList();

            for (int index = 0; index < textBoxes.Count; index++)
            {
                textBoxes[index].TabIndex = index;
            }
        }

        private void ReindexEnergyDissipationControlsRowMajor()
        {
            if (previewGrpEnergyDissipation == null)
                return;

            var controls = previewGrpEnergyDissipation.Controls.Cast<Control>()
                .Where(control => control is TextEdit || control is SimpleButton || control is CheckEdit)
                .OrderBy(control => control.Top)
                .ThenBy(control => control.Left)
                .ThenBy(control => control.Name, StringComparer.OrdinalIgnoreCase)
                .ToList();

            for (int index = 0; index < controls.Count; index++)
            {
                controls[index].TabIndex = index;
            }
        }

        private void ReindexLocalStrengthTextBoxesTopToBottom()
        {
            if (previewGrpLocalStrengths == null)
                return;

            var textBoxes = previewGrpLocalStrengths.Controls.Cast<Control>()
                .Where(control => control is TextEdit)
                .OrderBy(control => control.Top)
                .ThenBy(control => control.Left)
                .ThenBy(control => control.Name, StringComparer.OrdinalIgnoreCase)
                .ToList();

            for (int index = 0; index < textBoxes.Count; index++)
            {
                textBoxes[index].TabIndex = index;
            }
        }

        private static void SetPreviewTextEditModes(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is TextEdit textEdit)
                {
                    bool isLightYellow = textEdit.Properties.Appearance.Options.UseBackColor
                        && textEdit.Properties.Appearance.BackColor == Color.LightYellow;

                    textEdit.Properties.ReadOnly = isLightYellow;
                    textEdit.TabStop = !isLightYellow;
                }

                if (control.HasChildren)
                {
                    SetPreviewTextEditModes(control);
                }
            }
        }

        private static void EnsureControlsVisible(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                control.Visible = true;

                if (control.HasChildren)
                {
                    EnsureControlsVisible(control);
                }
            }
        }

        public void AttachCalculationGroups(params GroupControl[] groups)
        {
        }

        public IEnumerable<Control> GetGroupControls(string groupName)
        {
            if (string.IsNullOrWhiteSpace(groupName))
                return Enumerable.Empty<Control>();

            GroupControl group = null;
            if (string.Equals(groupName, EnergyDissipationGroupName, StringComparison.OrdinalIgnoreCase))
                group = previewGrpEnergyDissipation;
            else if (string.Equals(groupName, DynamicCharacteristicsGroupName, StringComparison.OrdinalIgnoreCase))
                group = previewGrpDynamicChar;
            else if (string.Equals(groupName, LocalStrengthsGroupName, StringComparison.OrdinalIgnoreCase))
                group = previewGrpLocalStrengths;
            else if (string.Equals(groupName, "grpSavedRecords", StringComparison.OrdinalIgnoreCase))
                group = previewGrpSavedRecords;

            if (group == null || group.IsDisposed)
                return Enumerable.Empty<Control>();

            return group.Controls.Cast<Control>();
        }

        public void DetachCalculationGroups()
        {
        }

        private void ExecuteProgressBarAction(Action action)
        {
            if (previewProgressBar == null || previewProgressBar.IsDisposed || action == null)
                return;

            if (previewProgressBar.InvokeRequired)
                previewProgressBar.Invoke((MethodInvoker)(() => action()));
            else
                action();
        }

        public void ShowProgressBar()
        {
            ExecuteProgressBarAction(() =>
            {
                previewProgressBar.Minimum = 0;
                previewProgressBar.Maximum = 100;
                previewProgressBar.Value = 0;
                previewProgressBar.Visible = true;
                previewProgressBar.BringToFront();
                previewProgressBar.Refresh();
            });
        }

        public void HideProgressBar()
        {
            ExecuteProgressBarAction(() =>
            {
                previewProgressBar.Minimum = 0;
                previewProgressBar.Maximum = 100;
                previewProgressBar.Value = 0;
                previewProgressBar.Visible = false;
                previewProgressBar.Refresh();
            });
        }

        public void SetProgress(int percent)
        {
            ExecuteProgressBarAction(() =>
            {
                int clampedPercent = Math.Max(previewProgressBar.Minimum, Math.Min(previewProgressBar.Maximum, percent));

                if (!previewProgressBar.Visible)
                    previewProgressBar.Visible = true;

                previewProgressBar.Value = clampedPercent;
                previewProgressBar.Refresh();
            });
        }

        private void previewBtnClose_Click(object sender, EventArgs e)
        {
            Hide();

            if (Owner != null && !Owner.IsDisposed)
            {
                Owner.Activate();
                return;
            }

            Form1 mainForm = Application.OpenForms.OfType<Form1>().FirstOrDefault();
            mainForm?.Activate();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                Hide();
                return;
            }

            base.OnFormClosing(e);
        }

        private void previewTxtStress_EditValueChanged(object sender, EventArgs e)
        {

        }
    }
}
