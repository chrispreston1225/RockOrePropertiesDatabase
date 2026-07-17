using System;
using System.Collections.Generic;
using System.Linq;

namespace RockOrePropertiesDatabase
{
    /// <summary>
    /// Rock/Ore properties database containing typical values for various rock types
    /// </summary>
    public class RockPropertiesDatabase
    {
        public List<RockPropertyData> RockProperties { get; private set; }

        public RockPropertiesDatabase()
        {
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            RockProperties = new List<RockPropertyData>
            {
                // IGNEOUS ROCKS
                new RockPropertyData
                {
                    RockName = "GRANITE",
                    RockType = "IGNEOUS",
                    Category = "HARD",
                    PWaveVelocity = new Range { Min = 4500, Max = 6000, Typical = 5250 },
                    SWaveVelocity = new Range { Min = 2500, Max = 3500, Typical = 3000 },
                    Density = new Range { Min = 2600, Max = 2700, Typical = 2650 },
                    DynamicTensile = new Range { Min = 7, Max = 25, Typical = 15 },
                    DynamicCompressive = new Range { Min = 100, Max = 250, Typical = 170 }
                },
                new RockPropertyData
                {
                    RockName = "BASALT",
                    RockType = "IGNEOUS",
                    Category = "HARD",
                    PWaveVelocity = new Range { Min = 5000, Max = 6500, Typical = 5750 },
                    SWaveVelocity = new Range { Min = 2800, Max = 3800, Typical = 3300 },
                    Density = new Range { Min = 2700, Max = 3000, Typical = 2850 },
                    DynamicTensile = new Range { Min = 10, Max = 30, Typical = 20 },
                    DynamicCompressive = new Range { Min = 150, Max = 300, Typical = 225 }
                },
                new RockPropertyData
                {
                    RockName = "GABBRO",
                    RockType = "IGNEOUS",
                    Category = "HARD",
                    PWaveVelocity = new Range { Min = 6500, Max = 7000, Typical = 6750 },
                    SWaveVelocity = new Range { Min = 3500, Max = 4000, Typical = 3750 },
                    Density = new Range { Min = 2850, Max = 3050, Typical = 2950 },
                    DynamicTensile = new Range { Min = 15, Max = 35, Typical = 25 },
                    DynamicCompressive = new Range { Min = 200, Max = 350, Typical = 275 }
                },
                new RockPropertyData
                {
                    RockName = "DOLERITE",
                    RockType = "IGNEOUS",
                    Category = "HARD",
                    PWaveVelocity = new Range { Min = 5500, Max = 6800, Typical = 6150 },
                    SWaveVelocity = new Range { Min = 3000, Max = 3800, Typical = 3400 },
                    Density = new Range { Min = 2800, Max = 3000, Typical = 2900 },
                    DynamicTensile = new Range { Min = 12, Max = 28, Typical = 20 },
                    DynamicCompressive = new Range { Min = 180, Max = 320, Typical = 250 }
                },

                // SEDIMENTARY ROCKS - HARD
                new RockPropertyData
                {
                    RockName = "LIMESTONE",
                    RockType = "SEDIMENTARY",
                    Category = "HARD",
                    PWaveVelocity = new Range { Min = 3500, Max = 6000, Typical = 4750 },
                    SWaveVelocity = new Range { Min = 2000, Max = 3500, Typical = 2750 },
                    Density = new Range { Min = 2200, Max = 2600, Typical = 2400 },
                    DynamicTensile = new Range { Min = 5, Max = 20, Typical = 12 },
                    DynamicCompressive = new Range { Min = 60, Max = 200, Typical = 130 }
                },
                new RockPropertyData
                {
                    RockName = "DOLOMITE",
                    RockType = "SEDIMENTARY",
                    Category = "HARD",
                    PWaveVelocity = new Range { Min = 3500, Max = 6500, Typical = 5000 },
                    SWaveVelocity = new Range { Min = 2000, Max = 3800, Typical = 2900 },
                    Density = new Range { Min = 2500, Max = 2900, Typical = 2700 },
                    DynamicTensile = new Range { Min = 6, Max = 22, Typical = 14 },
                    DynamicCompressive = new Range { Min = 80, Max = 220, Typical = 150 }
                },

                // SEDIMENTARY ROCKS - MEDIUM
                new RockPropertyData
                {
                    RockName = "SANDSTONE",
                    RockType = "SEDIMENTARY",
                    Category = "MEDIUM",
                    PWaveVelocity = new Range { Min = 2000, Max = 4500, Typical = 3250 },
                    SWaveVelocity = new Range { Min = 1000, Max = 2500, Typical = 1750 },
                    Density = new Range { Min = 2000, Max = 2600, Typical = 2300 },
                    DynamicTensile = new Range { Min = 3, Max = 15, Typical = 9 },
                    DynamicCompressive = new Range { Min = 30, Max = 150, Typical = 90 }
                },
                new RockPropertyData
                {
                    RockName = "SILTSTONE",
                    RockType = "SEDIMENTARY",
                    Category = "MEDIUM",
                    PWaveVelocity = new Range { Min = 2000, Max = 4000, Typical = 3000 },
                    SWaveVelocity = new Range { Min = 1000, Max = 2300, Typical = 1650 },
                    Density = new Range { Min = 2200, Max = 2600, Typical = 2400 },
                    DynamicTensile = new Range { Min = 2, Max = 12, Typical = 7 },
                    DynamicCompressive = new Range { Min = 25, Max = 120, Typical = 72 }
                },

                // SEDIMENTARY ROCKS - SOFT
                new RockPropertyData
                {
                    RockName = "SHALE",
                    RockType = "SEDIMENTARY",
                    Category = "SOFT",
                    PWaveVelocity = new Range { Min = 1500, Max = 3500, Typical = 2500 },
                    SWaveVelocity = new Range { Min = 800, Max = 2000, Typical = 1400 },
                    Density = new Range { Min = 2000, Max = 2700, Typical = 2350 },
                    DynamicTensile = new Range { Min = 1, Max = 8, Typical = 4 },
                    DynamicCompressive = new Range { Min = 10, Max = 80, Typical = 45 }
                },
                new RockPropertyData
                {
                    RockName = "MUDSTONE",
                    RockType = "SEDIMENTARY",
                    Category = "SOFT",
                    PWaveVelocity = new Range { Min = 1800, Max = 3000, Typical = 2400 },
                    SWaveVelocity = new Range { Min = 900, Max = 1800, Typical = 1350 },
                    Density = new Range { Min = 2100, Max = 2500, Typical = 2300 },
                    DynamicTensile = new Range { Min = 1, Max = 6, Typical = 3 },
                    DynamicCompressive = new Range { Min = 15, Max = 70, Typical = 42 }
                },

                // METAMORPHIC ROCKS - HARD
                new RockPropertyData
                {
                    RockName = "QUARTZITE",
                    RockType = "METAMORPHIC",
                    Category = "HARD",
                    PWaveVelocity = new Range { Min = 5500, Max = 6500, Typical = 6000 },
                    SWaveVelocity = new Range { Min = 3000, Max = 3800, Typical = 3400 },
                    Density = new Range { Min = 2600, Max = 2700, Typical = 2650 },
                    DynamicTensile = new Range { Min = 10, Max = 30, Typical = 20 },
                    DynamicCompressive = new Range { Min = 150, Max = 300, Typical = 225 }
                },
                new RockPropertyData
                {
                    RockName = "GNEISS",
                    RockType = "METAMORPHIC",
                    Category = "HARD",
                    PWaveVelocity = new Range { Min = 4000, Max = 6000, Typical = 5000 },
                    SWaveVelocity = new Range { Min = 2200, Max = 3500, Typical = 2850 },
                    Density = new Range { Min = 2600, Max = 2900, Typical = 2750 },
                    DynamicTensile = new Range { Min = 8, Max = 25, Typical = 16 },
                    DynamicCompressive = new Range { Min = 120, Max = 250, Typical = 185 }
                },

                // METAMORPHIC ROCKS - MEDIUM
                new RockPropertyData
                {
                    RockName = "SCHIST",
                    RockType = "METAMORPHIC",
                    Category = "MEDIUM",
                    PWaveVelocity = new Range { Min = 3000, Max = 5500, Typical = 4250 },
                    SWaveVelocity = new Range { Min = 1600, Max = 3000, Typical = 2300 },
                    Density = new Range { Min = 2500, Max = 2900, Typical = 2700 },
                    DynamicTensile = new Range { Min = 4, Max = 18, Typical = 11 },
                    DynamicCompressive = new Range { Min = 50, Max = 180, Typical = 115 }
                },
                new RockPropertyData
                {
                    RockName = "SLATE",
                    RockType = "METAMORPHIC",
                    Category = "MEDIUM",
                    PWaveVelocity = new Range { Min = 3500, Max = 5500, Typical = 4500 },
                    SWaveVelocity = new Range { Min = 2000, Max = 3200, Typical = 2600 },
                    Density = new Range { Min = 2700, Max = 2900, Typical = 2800 },
                    DynamicTensile = new Range { Min = 5, Max = 15, Typical = 10 },
                    DynamicCompressive = new Range { Min = 70, Max = 200, Typical = 135 }
                },

                // ORE BODIES - HARD
                new RockPropertyData
                {
                    RockName = "IRON ORE (HEMATITE)",
                    RockType = "ORE",
                    Category = "HARD",
                    PWaveVelocity = new Range { Min = 4500, Max = 6500, Typical = 5500 },
                    SWaveVelocity = new Range { Min = 2500, Max = 3800, Typical = 3150 },
                    Density = new Range { Min = 3500, Max = 5300, Typical = 4400 },
                    DynamicTensile = new Range { Min = 8, Max = 25, Typical = 16 },
                    DynamicCompressive = new Range { Min = 100, Max = 250, Typical = 175 }
                },
                new RockPropertyData
                {
                    RockName = "COPPER ORE (CHALCOPYRITE)",
                    RockType = "ORE",
                    Category = "HARD",
                    PWaveVelocity = new Range { Min = 5000, Max = 6800, Typical = 5900 },
                    SWaveVelocity = new Range { Min = 2800, Max = 3900, Typical = 3350 },
                    Density = new Range { Min = 3200, Max = 4500, Typical = 3850 },
                    DynamicTensile = new Range { Min = 10, Max = 28, Typical = 19 },
                    DynamicCompressive = new Range { Min = 120, Max = 280, Typical = 200 }
                },
                new RockPropertyData
                {
                    RockName = "GOLD ORE (QUARTZ HOSTED)",
                    RockType = "ORE",
                    Category = "HARD",
                    PWaveVelocity = new Range { Min = 5000, Max = 6200, Typical = 5600 },
                    SWaveVelocity = new Range { Min = 2800, Max = 3600, Typical = 3200 },
                    Density = new Range { Min = 2600, Max = 3000, Typical = 2800 },
                    DynamicTensile = new Range { Min = 9, Max = 26, Typical = 17 },
                    DynamicCompressive = new Range { Min = 110, Max = 260, Typical = 185 }
                },
                new RockPropertyData
                {
                    RockName = "NICKEL ORE (PENTLANDITE)",
                    RockType = "ORE",
                    Category = "HARD",
                    PWaveVelocity = new Range { Min = 5500, Max = 7000, Typical = 6250 },
                    SWaveVelocity = new Range { Min = 3000, Max = 4000, Typical = 3500 },
                    Density = new Range { Min = 3000, Max = 4200, Typical = 3600 },
                    DynamicTensile = new Range { Min = 12, Max = 30, Typical = 21 },
                    DynamicCompressive = new Range { Min = 150, Max = 300, Typical = 225 }
                },
                new RockPropertyData
                {
                    RockName = "COAL",
                    RockType = "ORE",
                    Category = "SOFT",
                    PWaveVelocity = new Range { Min = 1500, Max = 2500, Typical = 2000 },
                    SWaveVelocity = new Range { Min = 800, Max = 1500, Typical = 1150 },
                    Density = new Range { Min = 1200, Max = 1500, Typical = 1350 },
                    DynamicTensile = new Range { Min = 1, Max = 5, Typical = 3 },
                    DynamicCompressive = new Range { Min = 10, Max = 50, Typical = 30 }
                }
            };
        }

        public List<string> GetRockTypes()
        {
            return RockProperties.Select(r => r.RockType).Distinct().OrderBy(t => t).ToList();
        }

        public List<string> GetCategories()
        {
            return RockProperties.Select(r => r.Category).Distinct().OrderBy(c => c).ToList();
        }

        public List<RockPropertyData> FilterByType(string rockType)
        {
            if (string.IsNullOrEmpty(rockType) || rockType == "ALL")
                return RockProperties;

            return RockProperties.Where(r => r.RockType == rockType).ToList();
        }

        public List<RockPropertyData> FilterByCategory(string category)
        {
            if (string.IsNullOrEmpty(category) || category == "ALL")
                return RockProperties;

            return RockProperties.Where(r => r.Category == category).ToList();
        }

        public RockPropertyData GetByName(string rockName)
        {
            return RockProperties.FirstOrDefault(r => r.RockName.Equals(rockName, StringComparison.OrdinalIgnoreCase));
        }
    }

    /// <summary>
    /// Rock property data structure
    /// </summary>
    public class RockPropertyData
    {
        public string RockName { get; set; }
        public string RockType { get; set; }
        public string Category { get; set; }
        public Range PWaveVelocity { get; set; }
        public Range SWaveVelocity { get; set; }
        public Range Density { get; set; }
        public Range DynamicTensile { get; set; }
        public Range DynamicCompressive { get; set; }
    }

    /// <summary>
    /// Range structure for min, max, and typical values
    /// </summary>
    public class Range
    {
        public double Min { get; set; }
        public double Max { get; set; }
        public double Typical { get; set; }
    }
}
