using System;

namespace RockOrePropertiesDatabase
{
    public class ExplosiveCatalogItem
    {
        public int Id { get; set; }
        public string TradeName { get; set; }
        public string Manufacturer { get; set; }
        public string ExplosiveType { get; set; }
        public string ProductForm { get; set; }
        public double? DensityOfExplosive { get; set; }
        public double? DetonationVelocity { get; set; }
        public double? WeightStrength { get; set; }
        public string Source { get; set; }
        public DateTime DateImported { get; set; }
    }
}
