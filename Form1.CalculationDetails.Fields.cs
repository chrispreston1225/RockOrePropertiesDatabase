using DevExpress.XtraEditors;

namespace RockOrePropertiesDatabase
{
    public partial class Form1
    {
        private TextEdit txtDistance;
        private LabelControl lblDistance;

        private LabelControl lblWeightStrength;
        private TextEdit txtWeightStrength;
        private LabelControl lblBulkStrength;
        private TextEdit txtBulkStrength;

        private GroupControl grpLocalStrengths;
        private TextEdit txtStaticTensile;
        private TextEdit txtStaticCompressive;
        private TextEdit txtDynamicTensile;
        private TextEdit txtDynamicCompressive;
        private TextEdit txtInSituTensile;
        private TextEdit txtInSituCompressive;
        private LabelControl lblStaticTensile;
        private LabelControl lblStaticCompressive;
        private LabelControl lblDynamicTensile;
        private LabelControl lblDynamicCompressive;
        private LabelControl lblInSituTensile;
        private LabelControl lblInSituCompressive;

        private GroupControl grpDynamicChar;
        private TextEdit txtDynamicYoungsModulus;
        private TextEdit txtDynamicBulkModulus;
        private TextEdit txtDynamicShearModulus;
        private TextEdit txtDynamicPoissonsRatio;
        private TextEdit txtFractureIndex;
        private TextEdit txtDynamicPWaveVelocity;
        private TextEdit txtDynamicSWaveVelocity;
        private TextEdit txtImpedanceValue;
        private TextEdit txtPredictedPPV;
        private TextEdit txtStressMPa;
        private TextEdit txtStressBoreholePressure;
        private TextEdit txtGasPressureSetDistance;
        private LabelControl lblDynamicYoungsModulus;
        private LabelControl lblDynamicBulkModulus;
        private LabelControl lblDynamicShearModulus;
        private LabelControl lblDynamicPoissonsRatio;
        private LabelControl lblFractureIndex;
        private LabelControl lblDynamicPWaveVelocity;
        private LabelControl lblDynamicSWaveVelocity;
        private LabelControl lblImpedanceValue;
        private LabelControl lblPredictedPPV;
        private LabelControl lblStressMPa;
        private LabelControl lblGasPressureSetDistance;

        private GroupControl grpEnergyDissipation;
        private ComboBoxEdit txtExplosiveName;
        private TextEdit txtDiameter;
        private TextEdit txtBlastholeCollar;
        private TextEdit txtBlastholeDepth;
        private TextEdit txtLength;
        private TextEdit txtLDRatio;
        private TextEdit txtExplosiveDensity;
        private TextEdit txtTotalQ;
        private TextEdit txtTotalMass;
        private TextEdit txtChargePerDelay;
        private TextEdit txtScaledDistance;
        private TextEdit txtScaledTime;
        private TextEdit txtChargeEnergyPerDelay;
        private LabelControl lblDiameter;
        private LabelControl lblLength;
        private LabelControl lblLDRatio;
        private TextEdit txtDetonationVelocity;
        private TextEdit txtDetonationPressure;
        private TextEdit txtGasPressure;
        private TextEdit txtImpedanceValueEnergy;
        private LabelControl lblExplosiveName;
        private LabelControl lblExplosiveDensity;
        private LabelControl lblTotalQ;
        private LabelControl lblTotalMass;
        private LabelControl lblChargePerDelay;
        private LabelControl lblDetonationVelocity;
        private LabelControl lblDetonationPressure;
        private LabelControl lblGasPressure;
        private LabelControl lblImpedanceValueEnergy;

        private SimpleButton btnAIExplosiveType;
        private CheckEdit chkExplosive;

        private GroupControl[] GetDetachedCalculationGroups()
        {
            return new GroupControl[]
            {
                grpEnergyDissipation,
                grpDynamicChar,
                grpLocalStrengths,
                grpSavedRecords
            };
        }
    }
}
