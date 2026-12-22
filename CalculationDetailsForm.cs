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

        private static readonly Size FixedWindowSize = new Size(927, 503);

        private readonly List<GroupControl> hostedGroups = new List<GroupControl>();
        private readonly Dictionary<string, GroupControl> hostedGroupsByName = new Dictionary<string, GroupControl>(StringComparer.OrdinalIgnoreCase);
        private bool hasRuntimeAttachedGroups;

        public CalculationDetailsForm()
        {
            InitializeComponent();
            ReindexDynamicCharacteristicsTextBoxesTopToBottom();
            ReindexLocalStrengthTextBoxesTopToBottom();
            ReindexEnergyDissipationControlsRowMajor();
            AutoScaleMode = AutoScaleMode.None;
            Size = FixedWindowSize;
            MinimumSize = FixedWindowSize;
            MaximumSize = FixedWindowSize;
            SetAllPreviewTextEditsEditable(this);
            EnsureControlsVisible(this);
            previewBtnAi.Visible = true;
            previewChkExplosive.Visible = true;
        }

        public GroupControl EnergyDissipationGroup => previewGrpEnergyDissipation;
        public GroupControl DynamicCharacteristicsGroup => previewGrpDynamicChar;
        public GroupControl LocalStrengthsGroup => previewGrpLocalStrengths;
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

        private static void SetAllPreviewTextEditsEditable(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is TextEdit textEdit)
                {
                    textEdit.Properties.ReadOnly = false;
                }

                if (control.HasChildren)
                {
                    SetAllPreviewTextEditsEditable(control);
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
            if (groups == null || groups.Length == 0)
                return;

            Point savedRecordsLocation = previewGrpSavedRecords.Location;

            SuspendLayout();
            try
            {
                hostedGroups.Clear();
                hostedGroupsByName.Clear();

                if (!hasRuntimeAttachedGroups)
                {
                    Controls.Clear();
                    hasRuntimeAttachedGroups = true;
                }

                if (previewProgressBar != null && !previewProgressBar.IsDisposed)
                {
                    previewProgressBar.Minimum = 0;
                    previewProgressBar.Maximum = 100;
                    previewProgressBar.Visible = true;
                    Controls.Add(previewProgressBar);
                }

                if (previewBtnClose != null && !previewBtnClose.IsDisposed)
                {
                    previewBtnClose.Visible = true;
                    Controls.Add(previewBtnClose);
                }

                foreach (GroupControl group in groups.Where(group => group != null))
                {
                    if (group.Parent != null)
                    {
                        group.Parent.Controls.Remove(group);
                    }

                    if (string.Equals(group.Name, "grpSavedRecords", StringComparison.OrdinalIgnoreCase))
                    {
                        group.Location = savedRecordsLocation;
                    }

                    group.Visible = true;
                    EnsureControlsVisible(group);
                    Controls.Add(group);
                    hostedGroups.Add(group);
                    hostedGroupsByName[group.Name] = group;
                }

                UpdateScrollArea();
            }
            finally
            {
                ResumeLayout(performLayout: true);
            }
        }

        public IEnumerable<Control> GetGroupControls(string groupName)
        {
            if (string.IsNullOrWhiteSpace(groupName))
                return Enumerable.Empty<Control>();

            if (!hostedGroupsByName.TryGetValue(groupName, out GroupControl group) || group == null)
                return Enumerable.Empty<Control>();

            return group.Controls.Cast<Control>();
        }

        public void ShowProgressBar()
        {
            if (previewProgressBar == null || previewProgressBar.IsDisposed)
                return;

            void show()
            {
                previewProgressBar.Minimum = 0;
                previewProgressBar.Maximum = 100;
                previewProgressBar.Value = 0;
                previewProgressBar.Visible = true;
                previewProgressBar.BringToFront();
                previewProgressBar.Refresh();
            }

            if (previewProgressBar.InvokeRequired)
                previewProgressBar.BeginInvoke((MethodInvoker)show);
            else
                show();
        }

        public void HideProgressBar()
        {
            if (previewProgressBar == null || previewProgressBar.IsDisposed)
                return;

            void hide()
            {
                previewProgressBar.Minimum = 0;
                previewProgressBar.Maximum = 100;
                previewProgressBar.Value = 0;
                previewProgressBar.Visible = false;
                previewProgressBar.Refresh();
            }

            if (previewProgressBar.InvokeRequired)
                previewProgressBar.BeginInvoke((MethodInvoker)hide);
            else
                hide();
        }

        public void SetProgress(int percent)
        {
            if (previewProgressBar == null || previewProgressBar.IsDisposed)
                return;

            void update()
            {
                int clampedPercent = Math.Max(previewProgressBar.Minimum, Math.Min(previewProgressBar.Maximum, percent));

                if (!previewProgressBar.Visible)
                    previewProgressBar.Visible = true;

                previewProgressBar.Value = clampedPercent;
                previewProgressBar.Refresh();

                if (clampedPercent >= previewProgressBar.Maximum)
                    HideProgressBar();
            }

            if (previewProgressBar.InvokeRequired)
                previewProgressBar.BeginInvoke((MethodInvoker)update);
            else
                update();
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

        private void UpdateScrollArea()
        {
            int requiredHeight = hostedGroups.Count == 0 ? 0 : hostedGroups.Max(group => group.Bottom) + 10;
            AutoScrollMinSize = new Size(0, requiredHeight);
        }

    }
}
