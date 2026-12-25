using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.Utils;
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
            ReindexPredictedBlastingParametersTextBoxesTopToBottom();
            SetPreviewTextEditModes(this);
            EnsureControlsVisible(this);
            ConfigurePredictedPpvTechTip();
            ConfigureScaledTimeTechTip();
            ConfigurePredictedRockStressTechTip();
            ConfigurePredictedBoreholeStressTechTip();
            ConfigureGasPressureSetDistanceTechTip();
            previewBtnWeibullCrackProbability.Enabled = true;
            previewBtnWeibullCrackProbability.Visible = true;
            previewBtnWeibullCrackProbability.BringToFront();
            previewBtnWeibullCrackProbability.Click -= previewBtnWeibullCrackProbability_Click;
            previewBtnWeibullCrackProbability.Click += previewBtnWeibullCrackProbability_Click;
            ButtonSelectionHighlighter.Apply(this);
            previewBtnAi.Visible = true;
            previewChkExplosive.Visible = true;
        }

        public GroupControl EnergyDissipationGroup => previewGrpEnergyDissipation;
        public GroupControl PredictedBlastingParametersGroup => previewGrpPredictedBlastingParameters;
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
        public SimpleButton WeibullCrackProbabilityButton => previewBtnWeibullCrackProbability;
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
        public TextEdit GasPressureSetDistanceControl => previewTxtGasPressureSetDistance;
        public TextEdit StaticTensileControl => previewTxtStaticTensile;
        public TextEdit StaticCompressiveControl => previewTxtStaticCompressive;
        public TextEdit DynamicTensileControl => previewTxtDynamicTensile;
        public TextEdit DynamicCompressiveControl => previewTxtDynamicCompressive;
        public TextEdit InSituTensileControl => previewTxtInSituTensile;
        public TextEdit InSituCompressiveControl => previewTxtInSituCompressive;
        public SimpleButton ExportButton => previewBtnExport;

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

        private void ReindexPredictedBlastingParametersTextBoxesTopToBottom()
        {
            if (previewGrpPredictedBlastingParameters == null)
                return;

            var textBoxes = previewGrpPredictedBlastingParameters.Controls.Cast<Control>()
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

        private void ConfigurePredictedPpvTechTip()
        {
            if (previewTxtPpv == null)
                return;

            var superTip = new SuperToolTip();
            var title = new ToolTipTitleItem();
            var content = new ToolTipItem();

            title.Text = "Predicted PPV at Set Distance";
            title.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);
            title.Appearance.BackColor = Color.LightYellow;
            title.Appearance.Options.UseFont = true;
            title.Appearance.Options.UseBackColor = true;

            content.Text = "PPV estimates the predicted peak ground vibration velocity at the set distance, based on the attenuation relationship k-Intercept, m-Slope, scaled distance, and charge weight per delay. Its significance is that it indicates the likely vibration intensity reaching surrounding rock, structures, or monitoring locations: higher PPV suggests greater ground excitation and a higher potential for structural damage, disturbance to nearby workings, or rock-mass degradation.";
            content.Appearance.BackColor = Color.LightYellow;
            content.Appearance.Options.UseBackColor = true;

            superTip.Items.Add(title);
            superTip.Items.Add(content);
            previewTxtPpv.SuperTip = superTip;
        }

        private void ConfigureScaledTimeTechTip()
        {
            if (previewTxtScaledTime == null)
                return;

            var superTip = new SuperToolTip();
            var title = new ToolTipTitleItem();
            var content = new ToolTipItem();

            title.Text = "Scaled Time (Energy-Normalized)";
            title.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);
            title.Appearance.BackColor = Color.LightYellow;
            title.Appearance.Options.UseFont = true;
            title.Appearance.Options.UseBackColor = true;

            content.Text = "Represents travel time normalized by charge energy per delay (MJ), showing how wave transit time scales with explosive energy.";
            content.Appearance.BackColor = Color.LightYellow;
            content.Appearance.Options.UseBackColor = true;

            superTip.Items.Add(title);
            superTip.Items.Add(content);
            previewTxtScaledTime.SuperTip = superTip;
        }

        private void ConfigurePredictedRockStressTechTip()
        {
            if (previewTxtStress == null)
                return;

            var superTip = new SuperToolTip();
            var title = new ToolTipTitleItem();
            var content = new ToolTipItem();

            title.Text = "Predicted Rock Stress at Set Distance";
            title.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);
            title.Appearance.BackColor = Color.LightYellow;
            title.Appearance.Options.UseFont = true;
            title.Appearance.Options.UseBackColor = true;

            content.Text = "Estimated dynamic stress in the surrounding rock at the set distance. It is calculated from bulk density, P-wave velocity, and predicted PPV, indicating the intensity of ground vibration-induced stress and the relative potential for rock damage or movement.";
            content.Appearance.BackColor = Color.LightYellow;
            content.Appearance.Options.UseBackColor = true;

            superTip.Items.Add(title);
            superTip.Items.Add(content);
            previewTxtStress.SuperTip = superTip;
        }

        private void ConfigurePredictedBoreholeStressTechTip()
        {
            if (previewTxtStressBoreholePressure == null)
                return;

            var superTip = new SuperToolTip();
            var title = new ToolTipTitleItem();
            var content = new ToolTipItem();

            title.Text = "Predicted Borehole Stress at Set Distance";
            title.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);
            title.Appearance.BackColor = Color.LightYellow;
            title.Appearance.Options.UseFont = true;
            title.Appearance.Options.UseBackColor = true;

            content.Text = "Estimated detonation stress at the set distance, attenuated from the borehole wall by the borehole-radius-to-set-distance ratio squared. It indicates the radial pressure acting on the surrounding rock and helps assess confinement and crushing or fracturing near the borehole.";
            content.Appearance.BackColor = Color.LightYellow;
            content.Appearance.Options.UseBackColor = true;

            superTip.Items.Add(title);
            superTip.Items.Add(content);
            previewTxtStressBoreholePressure.SuperTip = superTip;
        }

        private void ConfigureGasPressureSetDistanceTechTip()
        {
            if (previewTxtGasPressureSetDistance == null)
                return;

            var superTip = new SuperToolTip();
            var title = new ToolTipTitleItem();
            var content = new ToolTipItem();

            title.Text = "Predicted Gas Pressure at Set Distance";
            title.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);
            title.Appearance.BackColor = Color.LightYellow;
            title.Appearance.Options.UseFont = true;
            title.Appearance.Options.UseBackColor = true;

            content.Text = "Estimated explosive gas pressure available to drive heave and muck movement at the open face. It is derived from 30 percent of detonation pressure and the same borehole-radius attenuation used for borehole stress; it does not include losses from gas venting or rock confinement.";
            content.Appearance.BackColor = Color.LightYellow;
            content.Appearance.Options.UseBackColor = true;

            superTip.Items.Add(title);
            superTip.Items.Add(content);
            previewTxtGasPressureSetDistance.SuperTip = superTip;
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

        private void previewBtnWeibullCrackProbability_Click(object sender, EventArgs e)
        {
            double.TryParse(previewTxtDistance.Text, out double setDistance);
            double.TryParse(previewTxtStress.Text, out double rockStress);
            double.TryParse(previewTxtDynamicTensile.Text, out double dynamicTensile);

            string oreOrMineralType = Owner is Form1 ownerForm
                ? ownerForm.SelectedRockOrOreName
                : string.Empty;
            string explosiveTradeName = previewTxtExplosiveName?.Text?.Trim() ?? string.Empty;

            double rmr = 50d;
            double rqd = 50d;
            double jrc = 10d;
            double fractureIndex = 1d;
            if (Owner is Form1 ownerWithRockMass)
            {
                if (!double.TryParse(ownerWithRockMass.SelectedRmrText, out rmr))
                    rmr = 50d;
                if (!double.TryParse(ownerWithRockMass.SelectedRqdText, out rqd))
                    rqd = 50d;
                if (!double.TryParse(ownerWithRockMass.SelectedJrcText, out jrc))
                    jrc = 10d;
                if (!double.TryParse(ownerWithRockMass.SelectedFractureIndexText, out fractureIndex))
                    fractureIndex = 1d;
            }

            using (var probabilityForm = new FormWeibullCrackProbability(
                setDistance,
                rockStress,
                dynamicTensile,
                oreOrMineralType,
                explosiveTradeName,
                rmr,
                rqd,
                jrc,
                fractureIndex))
            {
                probabilityForm.ShowDialog(this);
            }
        }

        private void previewTxtStress_EditValueChanged(object sender, EventArgs e)
        {

        }
    }
}
