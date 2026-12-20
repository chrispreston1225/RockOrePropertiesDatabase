using System;

namespace RockOrePropertiesDatabase
{
    public class RockData
    {
        public int Id { get; set; }
        
        // Rock/Ore Information
        public string RockName { get; set; }
        public string Alias { get; set; }
        public string RockType { get; set; }
        public string RelativeStrength { get; set; }
        public string Region
        {
            get => InfoSource;
            set => InfoSource = value;
        }
        public string InfoSource { get; set; }
        public string Country { get; set; }
        
        // Geology and Structure
        public double? GeologyDensity { get; set; }
        public double? RMR { get; set; }
        public double? RQD { get; set; }
        public double? SpecificDensity { get; set; }
        public double? JRC { get; set; }
        public double? WeightStrength { get; set; }
        public double? BulkStrength { get; set; }
        public double? Distance { get; set; }
        public string ExplosiveName { get; set; }
        public double? ExplosiveWeight { get; set; }
        public double? Diameter { get; set; }
        public double? Length { get; set; }
        public double? LDRatio { get; set; }
        public double? TotalQ { get; set; }
        public double? TotalMass { get; set; }
        public double? DetonationVelocity { get; set; }
        public double? DetonationPressure { get; set; }
        public double? GasPressure { get; set; }
        public double? ExplosiveImpedance { get; set; }
        public double? KIntercept { get; set; }
        public double? MSlope { get; set; }
        
        // Dynamic Characteristics
        public double? DynamicYoungsModulus { get; set; }
        public double? DynamicBulkModulus { get; set; }
        public double? DynamicShearModulus { get; set; }
        public double? DynamicPoissonsRatio { get; set; }
        public double? DynamicPWaveVelocity { get; set; }
        public double? DynamicSWaveVelocity { get; set; }
        public double? PredictedPPV { get; set; }
        public double? FractureIndex { get; set; }

        // Local Strengths
        public double? StaticTensile { get; set; }
        public double? StaticCompressive { get; set; }
        public double? DynamicTensile { get; set; }
        public double? DynamicCompressive { get; set; }
        public double? InSituTensile { get; set; }
        public double? InSituCompressive { get; set; }
        
        public DateTime DateCreated { get; set; }
        public DateTime DateModified { get; set; }
    }
}
