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
                // ALL ROCKS, ORES, AND MINERALS IN ALPHABETICAL ORDER
                new RockPropertyData
                {
                    RockName = "BASALT",
                    Alias = "VOLCANIC ROCK",
                    RockType = "IGNEOUS",
                    Category = "HARD",
                    PWaveVelocity = new Range { Min = 5000, Max = 6500, Typical = 5750 },
                    SWaveVelocity = new Range { Min = 2800, Max = 3800, Typical = 3300 },
                    Density = new Range { Min = 2700, Max = 3000, Typical = 2850 },
                    StaticTensile = new Range { Min = 6, Max = 18, Typical = 12 },
                    StaticCompressive = new Range { Min = 80, Max = 180, Typical = 130 },
                    DynamicTensile = new Range { Min = 10, Max = 30, Typical = 20 },
                    DynamicCompressive = new Range { Min = 150, Max = 300, Typical = 225 }
                },
                new RockPropertyData
                {
                    RockName = "BASALT",
                    Alias = "VOLCANIC ROCK",
                    RockType = "IGNEOUS",
                    Category = "HARD",
                    PWaveVelocity = new Range { Min = 5000, Max = 6500, Typical = 5750 },
                    SWaveVelocity = new Range { Min = 2800, Max = 3800, Typical = 3300 },
                    Density = new Range { Min = 2700, Max = 3000, Typical = 2850 },
                    StaticTensile = new Range { Min = 6, Max = 18, Typical = 12 },
                    StaticCompressive = new Range { Min = 80, Max = 180, Typical = 130 },
                    DynamicTensile = new Range { Min = 10, Max = 30, Typical = 20 },
                    DynamicCompressive = new Range { Min = 150, Max = 300, Typical = 225 }
                },
                new RockPropertyData
                {
                    RockName = "BAUXITE",
                    Alias = "ALUMINUM ORE",
                    RockType = "ORE",
                    Category = "MEDIUM",
                    PWaveVelocity = new Range { Min = 2500, Max = 4500, Typical = 3500 },
                    SWaveVelocity = new Range { Min = 1400, Max = 2600, Typical = 2000 },
                    Density = new Range { Min = 2300, Max = 2700, Typical = 2500 },
                    StaticTensile = new Range { Min = 2, Max = 10, Typical = 6 },
                    StaticCompressive = new Range { Min = 25, Max = 100, Typical = 62 },
                    DynamicTensile = new Range { Min = 4, Max = 16, Typical = 10 },
                    DynamicCompressive = new Range { Min = 40, Max = 160, Typical = 100 }
                },
                new RockPropertyData
                {
                    RockName = "ANTIMONY ORE (STIBNITE)",
                    Alias = "SB2S3 ORE",
                    RockType = "ORE",
                    Category = "SOFT",
                    PWaveVelocity = new Range { Min = 2800, Max = 4500, Typical = 3650 },
                    SWaveVelocity = new Range { Min = 1500, Max = 2600, Typical = 2050 },
                    Density = new Range { Min = 4500, Max = 4700, Typical = 4600 },
                    StaticTensile = new Range { Min = 2, Max = 9, Typical = 5 },
                    StaticCompressive = new Range { Min = 22, Max = 90, Typical = 56 },
                    DynamicTensile = new Range { Min = 3, Max = 15, Typical = 9 },
                    DynamicCompressive = new Range { Min = 36, Max = 148, Typical = 92 }
                },
                new RockPropertyData
                {
                    RockName = "BISMUTH ORE (BISMUTHINITE)",
                    Alias = "BI2S3 ORE",
                    RockType = "ORE",
                    Category = "MEDIUM",
                    PWaveVelocity = new Range { Min = 3800, Max = 5500, Typical = 4650 },
                    SWaveVelocity = new Range { Min = 2100, Max = 3200, Typical = 2650 },
                    Density = new Range { Min = 6400, Max = 6800, Typical = 6600 },
                    StaticTensile = new Range { Min = 4, Max = 14, Typical = 9 },
                    StaticCompressive = new Range { Min = 55, Max = 140, Typical = 97 },
                    DynamicTensile = new Range { Min = 7, Max = 23, Typical = 15 },
                    DynamicCompressive = new Range { Min = 91, Max = 231, Typical = 161 }
                },
                new RockPropertyData
                {
                    RockName = "COAL",
                    Alias = "BITUMINOUS COAL",
                    RockType = "ORE",
                    Category = "SOFT",
                    PWaveVelocity = new Range { Min = 1500, Max = 2500, Typical = 2000 },
                    SWaveVelocity = new Range { Min = 800, Max = 1500, Typical = 1150 },
                    Density = new Range { Min = 1200, Max = 1500, Typical = 1350 },
                    StaticTensile = new Range { Min = 0.5, Max = 3, Typical = 2 },
                    StaticCompressive = new Range { Min = 6, Max = 30, Typical = 18 },
                    DynamicTensile = new Range { Min = 1, Max = 5, Typical = 3 },
                    DynamicCompressive = new Range { Min = 10, Max = 50, Typical = 30 }
                },
                new RockPropertyData
                {
                    RockName = "CHROMITE ORE",
                    Alias = "CHROMIUM ORE",
                    RockType = "ORE",
                    Category = "HARD",
                    PWaveVelocity = new Range { Min = 5500, Max = 7200, Typical = 6350 },
                    SWaveVelocity = new Range { Min = 3100, Max = 4200, Typical = 3650 },
                    Density = new Range { Min = 4000, Max = 4800, Typical = 4400 },
                    StaticTensile = new Range { Min = 8, Max = 20, Typical = 14 },
                    StaticCompressive = new Range { Min = 100, Max = 200, Typical = 150 },
                    DynamicTensile = new Range { Min = 13, Max = 33, Typical = 23 },
                    DynamicCompressive = new Range { Min = 165, Max = 330, Typical = 247 }
                },
                new RockPropertyData
                {
                    RockName = "COBALT ORE (COBALTITE)",
                    Alias = "COAS ORE",
                    RockType = "ORE",
                    Category = "HARD",
                    PWaveVelocity = new Range { Min = 5300, Max = 6900, Typical = 6100 },
                    SWaveVelocity = new Range { Min = 3000, Max = 4000, Typical = 3500 },
                    Density = new Range { Min = 6000, Max = 6300, Typical = 6150 },
                    StaticTensile = new Range { Min = 7, Max = 19, Typical = 13 },
                    StaticCompressive = new Range { Min = 95, Max = 190, Typical = 142 },
                    DynamicTensile = new Range { Min = 12, Max = 31, Typical = 21 },
                    DynamicCompressive = new Range { Min = 157, Max = 314, Typical = 235 }
                },
                new RockPropertyData
                {
                    RockName = "COPPER ORE (CHALCOPYRITE)",
                    Alias = "CUFES2 ORE",
                    RockType = "ORE",
                    Category = "HARD",
                    PWaveVelocity = new Range { Min = 5000, Max = 6800, Typical = 5900 },
                    SWaveVelocity = new Range { Min = 2800, Max = 3900, Typical = 3350 },
                    Density = new Range { Min = 3200, Max = 4500, Typical = 3850 },
                    StaticTensile = new Range { Min = 6, Max = 17, Typical = 11 },
                    StaticCompressive = new Range { Min = 72, Max = 168, Typical = 120 },
                    DynamicTensile = new Range { Min = 10, Max = 28, Typical = 19 },
                    DynamicCompressive = new Range { Min = 120, Max = 280, Typical = 200 }
                },
                new RockPropertyData
                {
                    RockName = "DOLERITE",
                    Alias = "DIABASE",
                    RockType = "IGNEOUS",
                    Category = "HARD",
                    PWaveVelocity = new Range { Min = 5500, Max = 6800, Typical = 6150 },
                    SWaveVelocity = new Range { Min = 3000, Max = 3800, Typical = 3400 },
                    Density = new Range { Min = 2800, Max = 3000, Typical = 2900 },
                    StaticTensile = new Range { Min = 7, Max = 17, Typical = 12 },
                    StaticCompressive = new Range { Min = 100, Max = 190, Typical = 145 },
                    DynamicTensile = new Range { Min = 12, Max = 28, Typical = 20 },
                    DynamicCompressive = new Range { Min = 180, Max = 320, Typical = 250 }
                },
                new RockPropertyData
                {
                    RockName = "DOLOMITE",
                    Alias = "DOLOSTONE",
                    RockType = "SEDIMENTARY",
                    Category = "HARD",
                    PWaveVelocity = new Range { Min = 3500, Max = 6500, Typical = 5000 },
                    SWaveVelocity = new Range { Min = 2000, Max = 3800, Typical = 2900 },
                    Density = new Range { Min = 2500, Max = 2900, Typical = 2700 },
                    StaticTensile = new Range { Min = 4, Max = 13, Typical = 8 },
                    StaticCompressive = new Range { Min = 45, Max = 130, Typical = 88 },
                    DynamicTensile = new Range { Min = 6, Max = 22, Typical = 14 },
                    DynamicCompressive = new Range { Min = 80, Max = 220, Typical = 150 }
                },
                new RockPropertyData
                {
                    RockName = "DIAMOND ORE (KIMBERLITE)",
                    Alias = "DIAMOND BEARING ROCK",
                    RockType = "ORE",
                    Category = "HARD",
                    PWaveVelocity = new Range { Min = 5000, Max = 6500, Typical = 5750 },
                    SWaveVelocity = new Range { Min = 2800, Max = 3800, Typical = 3300 },
                    Density = new Range { Min = 2700, Max = 3300, Typical = 3000 },
                    StaticTensile = new Range { Min = 7, Max = 18, Typical = 12 },
                    StaticCompressive = new Range { Min = 90, Max = 180, Typical = 135 },
                    DynamicTensile = new Range { Min = 12, Max = 30, Typical = 21 },
                    DynamicCompressive = new Range { Min = 150, Max = 300, Typical = 225 }
                },
                new RockPropertyData
                {
                    RockName = "GABBRO",
                    Alias = "INTRUSIVE BASALT",
                    RockType = "IGNEOUS",
                    Category = "HARD",
                    PWaveVelocity = new Range { Min = 6500, Max = 7000, Typical = 6750 },
                    SWaveVelocity = new Range { Min = 3500, Max = 4000, Typical = 3750 },
                    Density = new Range { Min = 2850, Max = 3050, Typical = 2950 },
                    StaticTensile = new Range { Min = 9, Max = 21, Typical = 15 },
                    StaticCompressive = new Range { Min = 120, Max = 210, Typical = 165 },
                    DynamicTensile = new Range { Min = 15, Max = 35, Typical = 25 },
                    DynamicCompressive = new Range { Min = 200, Max = 350, Typical = 275 }
                },
                new RockPropertyData
                {
                    RockName = "GNEISS",
                    Alias = "BANDED METAMORPHIC",
                    RockType = "METAMORPHIC",
                    Category = "HARD",
                    PWaveVelocity = new Range { Min = 4000, Max = 6000, Typical = 5000 },
                    SWaveVelocity = new Range { Min = 2200, Max = 3500, Typical = 2850 },
                    Density = new Range { Min = 2600, Max = 2900, Typical = 2750 },
                    StaticTensile = new Range { Min = 5, Max = 15, Typical = 10 },
                    StaticCompressive = new Range { Min = 70, Max = 150, Typical = 110 },
                    DynamicTensile = new Range { Min = 8, Max = 25, Typical = 16 },
                    DynamicCompressive = new Range { Min = 120, Max = 250, Typical = 185 }
                },
                new RockPropertyData
                {
                    RockName = "GOLD ORE (QUARTZ HOSTED)",
                    Alias = "AU QUARTZ VEIN",
                    RockType = "ORE",
                    Category = "HARD",
                    PWaveVelocity = new Range { Min = 5000, Max = 6200, Typical = 5600 },
                    SWaveVelocity = new Range { Min = 2800, Max = 3600, Typical = 3200 },
                    Density = new Range { Min = 2600, Max = 3000, Typical = 2800 },
                    StaticTensile = new Range { Min = 5, Max = 16, Typical = 10 },
                    StaticCompressive = new Range { Min = 66, Max = 156, Typical = 111 },
                    DynamicTensile = new Range { Min = 9, Max = 26, Typical = 17 },
                    DynamicCompressive = new Range { Min = 110, Max = 260, Typical = 185 }
                },
                new RockPropertyData
                {
                    RockName = "GRANITE",
                    Alias = "GRANITIC ROCK",
                    RockType = "IGNEOUS",
                    Category = "HARD",
                    PWaveVelocity = new Range { Min = 4500, Max = 6000, Typical = 5250 },
                    SWaveVelocity = new Range { Min = 2500, Max = 3500, Typical = 3000 },
                    Density = new Range { Min = 2600, Max = 2700, Typical = 2650 },
                    StaticTensile = new Range { Min = 4, Max = 15, Typical = 9 },
                    StaticCompressive = new Range { Min = 50, Max = 150, Typical = 100 },
                    DynamicTensile = new Range { Min = 7, Max = 25, Typical = 15 },
                    DynamicCompressive = new Range { Min = 100, Max = 250, Typical = 170 }
                },
                new RockPropertyData
                {
                    RockName = "GYPSUM",
                    Alias = "HYDRATED CALCIUM SULFATE",
                    RockType = "ORE",
                    Category = "SOFT",
                    PWaveVelocity = new Range { Min = 2000, Max = 3500, Typical = 2750 },
                    SWaveVelocity = new Range { Min = 1100, Max = 2000, Typical = 1550 },
                    Density = new Range { Min = 2200, Max = 2400, Typical = 2300 },
                    StaticTensile = new Range { Min = 1, Max = 4, Typical = 2 },
                    StaticCompressive = new Range { Min = 10, Max = 35, Typical = 22 },
                    DynamicTensile = new Range { Min = 2, Max = 7, Typical = 4 },
                    DynamicCompressive = new Range { Min = 17, Max = 58, Typical = 37 }
                },
                new RockPropertyData
                {
                    RockName = "IRON ORE (HEMATITE)",
                    Alias = "FE2O3 ORE",
                    RockType = "ORE",
                    Category = "HARD",
                    PWaveVelocity = new Range { Min = 4500, Max = 6500, Typical = 5500 },
                    SWaveVelocity = new Range { Min = 2500, Max = 3800, Typical = 3150 },
                    Density = new Range { Min = 3500, Max = 5300, Typical = 4400 },
                    StaticTensile = new Range { Min = 5, Max = 15, Typical = 10 },
                    StaticCompressive = new Range { Min = 60, Max = 150, Typical = 105 },
                    DynamicTensile = new Range { Min = 8, Max = 25, Typical = 16 },
                    DynamicCompressive = new Range { Min = 100, Max = 250, Typical = 175 }
                },
                new RockPropertyData
                {
                    RockName = "LEAD ORE (GALENA)",
                    Alias = "PBS ORE",
                    RockType = "ORE",
                    Category = "HARD",
                    PWaveVelocity = new Range { Min = 4500, Max = 6200, Typical = 5350 },
                    SWaveVelocity = new Range { Min = 2500, Max = 3500, Typical = 3000 },
                    Density = new Range { Min = 7400, Max = 7600, Typical = 7500 },
                    StaticTensile = new Range { Min = 5, Max = 15, Typical = 10 },
                    StaticCompressive = new Range { Min = 70, Max = 150, Typical = 110 },
                    DynamicTensile = new Range { Min = 8, Max = 25, Typical = 16 },
                    DynamicCompressive = new Range { Min = 115, Max = 250, Typical = 182 }
                },
                new RockPropertyData
                {
                    RockName = "LIMESTONE",
                    Alias = "CALCAREOUS ROCK",
                    RockType = "SEDIMENTARY",
                    Category = "HARD",
                    PWaveVelocity = new Range { Min = 3500, Max = 6000, Typical = 4750 },
                    SWaveVelocity = new Range { Min = 2000, Max = 3500, Typical = 2750 },
                    Density = new Range { Min = 2200, Max = 2600, Typical = 2400 },
                    StaticTensile = new Range { Min = 3, Max = 12, Typical = 7 },
                    StaticCompressive = new Range { Min = 35, Max = 120, Typical = 75 },
                    DynamicTensile = new Range { Min = 5, Max = 20, Typical = 12 },
                    DynamicCompressive = new Range { Min = 60, Max = 200, Typical = 130 }
                },
                new RockPropertyData
                {
                    RockName = "LITHIUM ORE (SPODUMENE)",
                    Alias = "LIALSI2O6 ORE",
                    RockType = "ORE",
                    Category = "HARD",
                    PWaveVelocity = new Range { Min = 4800, Max = 6400, Typical = 5600 },
                    SWaveVelocity = new Range { Min = 2700, Max = 3700, Typical = 3200 },
                    Density = new Range { Min = 3000, Max = 3300, Typical = 3150 },
                    StaticTensile = new Range { Min = 6, Max = 17, Typical = 11 },
                    StaticCompressive = new Range { Min = 75, Max = 170, Typical = 122 },
                    DynamicTensile = new Range { Min = 10, Max = 28, Typical = 19 },
                    DynamicCompressive = new Range { Min = 125, Max = 280, Typical = 202 }
                },
                new RockPropertyData
                {
                    RockName = "MANGANESE ORE (PYROLUSITE)",
                    Alias = "MNO2 ORE",
                    RockType = "ORE",
                    Category = "MEDIUM",
                    PWaveVelocity = new Range { Min = 3500, Max = 5500, Typical = 4500 },
                    SWaveVelocity = new Range { Min = 2000, Max = 3200, Typical = 2600 },
                    Density = new Range { Min = 3500, Max = 5000, Typical = 4250 },
                    StaticTensile = new Range { Min = 4, Max = 13, Typical = 8 },
                    StaticCompressive = new Range { Min = 50, Max = 130, Typical = 90 },
                    DynamicTensile = new Range { Min = 7, Max = 22, Typical = 14 },
                    DynamicCompressive = new Range { Min = 83, Max = 215, Typical = 149 }
                },
                new RockPropertyData
                {
                    RockName = "MERCURY ORE (CINNABAR)",
                    Alias = "HGS ORE",
                    RockType = "ORE",
                    Category = "SOFT",
                    PWaveVelocity = new Range { Min = 2500, Max = 4200, Typical = 3350 },
                    SWaveVelocity = new Range { Min = 1400, Max = 2400, Typical = 1900 },
                    Density = new Range { Min = 8000, Max = 8200, Typical = 8100 },
                    StaticTensile = new Range { Min = 2, Max = 8, Typical = 5 },
                    StaticCompressive = new Range { Min = 20, Max = 80, Typical = 50 },
                    DynamicTensile = new Range { Min = 3, Max = 13, Typical = 8 },
                    DynamicCompressive = new Range { Min = 33, Max = 132, Typical = 82 }
                },
                new RockPropertyData
                {
                    RockName = "MOLYBDENUM ORE (MOLYBDENITE)",
                    Alias = "MOS2 ORE",
                    RockType = "ORE",
                    Category = "HARD",
                    PWaveVelocity = new Range { Min = 5200, Max = 6700, Typical = 5950 },
                    SWaveVelocity = new Range { Min = 2900, Max = 3900, Typical = 3400 },
                    Density = new Range { Min = 4500, Max = 4800, Typical = 4650 },
                    StaticTensile = new Range { Min = 7, Max = 19, Typical = 13 },
                    StaticCompressive = new Range { Min = 90, Max = 190, Typical = 140 },
                    DynamicTensile = new Range { Min = 12, Max = 31, Typical = 21 },
                    DynamicCompressive = new Range { Min = 149, Max = 314, Typical = 231 }
                },
                new RockPropertyData
                {
                    RockName = "MUDSTONE",
                    Alias = "CLAYSTONE",
                    RockType = "SEDIMENTARY",
                    Category = "SOFT",
                    PWaveVelocity = new Range { Min = 1800, Max = 3000, Typical = 2400 },
                    SWaveVelocity = new Range { Min = 900, Max = 1800, Typical = 1350 },
                    Density = new Range { Min = 2100, Max = 2500, Typical = 2300 },
                    StaticTensile = new Range { Min = 0.5, Max = 4, Typical = 2 },
                    StaticCompressive = new Range { Min = 9, Max = 42, Typical = 25 },
                    DynamicTensile = new Range { Min = 1, Max = 6, Typical = 3 },
                    DynamicCompressive = new Range { Min = 15, Max = 70, Typical = 42 }
                },
                new RockPropertyData
                {
                    RockName = "NICKEL ORE (PENTLANDITE)",
                    Alias = "(FE,NI)9S8 ORE",
                    RockType = "ORE",
                    Category = "HARD",
                    PWaveVelocity = new Range { Min = 5500, Max = 7000, Typical = 6250 },
                    SWaveVelocity = new Range { Min = 3000, Max = 4000, Typical = 3500 },
                    Density = new Range { Min = 3000, Max = 4200, Typical = 3600 },
                    StaticTensile = new Range { Min = 7, Max = 18, Typical = 12 },
                    StaticCompressive = new Range { Min = 90, Max = 180, Typical = 135 },
                    DynamicTensile = new Range { Min = 12, Max = 30, Typical = 21 },
                    DynamicCompressive = new Range { Min = 150, Max = 300, Typical = 225 }
                },
                new RockPropertyData
                {
                    RockName = "PHOSPHATE ROCK",
                    Alias = "APATITE ORE",
                    RockType = "ORE",
                    Category = "MEDIUM",
                    PWaveVelocity = new Range { Min = 3000, Max = 5000, Typical = 4000 },
                    SWaveVelocity = new Range { Min = 1700, Max = 2900, Typical = 2300 },
                    Density = new Range { Min = 2600, Max = 3200, Typical = 2900 },
                    StaticTensile = new Range { Min = 3, Max = 12, Typical = 7 },
                    StaticCompressive = new Range { Min = 40, Max = 120, Typical = 80 },
                    DynamicTensile = new Range { Min = 5, Max = 20, Typical = 12 },
                    DynamicCompressive = new Range { Min = 65, Max = 200, Typical = 132 }
                },
                new RockPropertyData
                {
                    RockName = "PLATINUM ORE (SPERRYLITE)",
                    Alias = "PTAS2 ORE",
                    RockType = "ORE",
                    Category = "HARD",
                    PWaveVelocity = new Range { Min = 5800, Max = 7200, Typical = 6500 },
                    SWaveVelocity = new Range { Min = 3300, Max = 4200, Typical = 3750 },
                    Density = new Range { Min = 8000, Max = 10500, Typical = 9250 },
                    StaticTensile = new Range { Min = 9, Max = 22, Typical = 15 },
                    StaticCompressive = new Range { Min = 110, Max = 220, Typical = 165 },
                    DynamicTensile = new Range { Min = 15, Max = 36, Typical = 25 },
                    DynamicCompressive = new Range { Min = 182, Max = 364, Typical = 273 }
                },
                new RockPropertyData
                {
                    RockName = "POTASH",
                    Alias = "SYLVITE ORE",
                    RockType = "ORE",
                    Category = "SOFT",
                    PWaveVelocity = new Range { Min = 2500, Max = 4000, Typical = 3250 },
                    SWaveVelocity = new Range { Min = 1400, Max = 2300, Typical = 1850 },
                    Density = new Range { Min = 1900, Max = 2200, Typical = 2050 },
                    StaticTensile = new Range { Min = 1, Max = 6, Typical = 3 },
                    StaticCompressive = new Range { Min = 15, Max = 60, Typical = 37 },
                    DynamicTensile = new Range { Min = 2, Max = 10, Typical = 6 },
                    DynamicCompressive = new Range { Min = 25, Max = 100, Typical = 62 }
                },
                new RockPropertyData
                {
                    RockName = "QUARTZITE",
                    Alias = "METAMORPHOSED SANDSTONE",
                    RockType = "METAMORPHIC",
                    Category = "HARD",
                    PWaveVelocity = new Range { Min = 5500, Max = 6500, Typical = 6000 },
                    SWaveVelocity = new Range { Min = 3000, Max = 3800, Typical = 3400 },
                    Density = new Range { Min = 2600, Max = 2700, Typical = 2650 },
                    StaticTensile = new Range { Min = 6, Max = 18, Typical = 12 },
                    StaticCompressive = new Range { Min = 90, Max = 180, Typical = 135 },
                    DynamicTensile = new Range { Min = 10, Max = 30, Typical = 20 },
                    DynamicCompressive = new Range { Min = 150, Max = 300, Typical = 225 }
                },
                new RockPropertyData
                {
                    RockName = "SALT (HALITE)",
                    Alias = "ROCK SALT",
                    RockType = "ORE",
                    Category = "SOFT",
                    PWaveVelocity = new Range { Min = 4000, Max = 4700, Typical = 4350 },
                    SWaveVelocity = new Range { Min = 2300, Max = 2700, Typical = 2500 },
                    Density = new Range { Min = 2100, Max = 2200, Typical = 2150 },
                    StaticTensile = new Range { Min = 1, Max = 4, Typical = 2 },
                    StaticCompressive = new Range { Min = 12, Max = 40, Typical = 26 },
                    DynamicTensile = new Range { Min = 2, Max = 7, Typical = 4 },
                    DynamicCompressive = new Range { Min = 20, Max = 65, Typical = 42 }
                },
                new RockPropertyData
                {
                    RockName = "SANDSTONE",
                    Alias = "ARENITE",
                    RockType = "SEDIMENTARY",
                    Category = "MEDIUM",
                    PWaveVelocity = new Range { Min = 2000, Max = 4500, Typical = 3250 },
                    SWaveVelocity = new Range { Min = 1000, Max = 2500, Typical = 1750 },
                    Density = new Range { Min = 2000, Max = 2600, Typical = 2300 },
                    StaticTensile = new Range { Min = 2, Max = 9, Typical = 5 },
                    StaticCompressive = new Range { Min = 18, Max = 90, Typical = 54 },
                    DynamicTensile = new Range { Min = 3, Max = 15, Typical = 9 },
                    DynamicCompressive = new Range { Min = 30, Max = 150, Typical = 90 }
                },
                new RockPropertyData
                {
                    RockName = "SCHIST",
                    Alias = "FOLIATED METAMORPHIC",
                    RockType = "METAMORPHIC",
                    Category = "MEDIUM",
                    PWaveVelocity = new Range { Min = 3000, Max = 5500, Typical = 4250 },
                    SWaveVelocity = new Range { Min = 1600, Max = 3000, Typical = 2300 },
                    Density = new Range { Min = 2500, Max = 2900, Typical = 2700 },
                    StaticTensile = new Range { Min = 2, Max = 11, Typical = 6 },
                    StaticCompressive = new Range { Min = 30, Max = 108, Typical = 69 },
                    DynamicTensile = new Range { Min = 4, Max = 18, Typical = 11 },
                    DynamicCompressive = new Range { Min = 50, Max = 180, Typical = 115 }
                },
                new RockPropertyData
                {
                    RockName = "SHALE",
                    Alias = "CLAY ROCK",
                    RockType = "SEDIMENTARY",
                    Category = "SOFT",
                    PWaveVelocity = new Range { Min = 1500, Max = 3500, Typical = 2500 },
                    SWaveVelocity = new Range { Min = 800, Max = 2000, Typical = 1400 },
                    Density = new Range { Min = 2000, Max = 2700, Typical = 2350 },
                    StaticTensile = new Range { Min = 0.5, Max = 5, Typical = 2 },
                    StaticCompressive = new Range { Min = 6, Max = 48, Typical = 27 },
                    DynamicTensile = new Range { Min = 1, Max = 8, Typical = 4 },
                    DynamicCompressive = new Range { Min = 10, Max = 80, Typical = 45 }
                },
                new RockPropertyData
                {
                    RockName = "SILTSTONE",
                    Alias = "FINE SANDSTONE",
                    RockType = "SEDIMENTARY",
                    Category = "MEDIUM",
                    PWaveVelocity = new Range { Min = 2000, Max = 4000, Typical = 3000 },
                    SWaveVelocity = new Range { Min = 1000, Max = 2300, Typical = 1650 },
                    Density = new Range { Min = 2200, Max = 2600, Typical = 2400 },
                    StaticTensile = new Range { Min = 1, Max = 7, Typical = 4 },
                    StaticCompressive = new Range { Min = 15, Max = 70, Typical = 42 },
                    DynamicTensile = new Range { Min = 2, Max = 12, Typical = 7 },
                    DynamicCompressive = new Range { Min = 25, Max = 120, Typical = 72 }
                },
                new RockPropertyData
                {
                    RockName = "SILVER ORE (ARGENTITE)",
                    Alias = "AG2S ORE",
                    RockType = "ORE",
                    Category = "HARD",
                    PWaveVelocity = new Range { Min = 4800, Max = 6300, Typical = 5550 },
                    SWaveVelocity = new Range { Min = 2700, Max = 3600, Typical = 3150 },
                    Density = new Range { Min = 2800, Max = 7300, Typical = 5050 },
                    StaticTensile = new Range { Min = 5, Max = 17, Typical = 11 },
                    StaticCompressive = new Range { Min = 75, Max = 170, Typical = 122 },
                    DynamicTensile = new Range { Min = 9, Max = 28, Typical = 18 },
                    DynamicCompressive = new Range { Min = 125, Max = 280, Typical = 202 }
                },
                new RockPropertyData
                {
                    RockName = "SLATE",
                    Alias = "METAMORPHOSED SHALE",
                    RockType = "METAMORPHIC",
                    Category = "MEDIUM",
                    PWaveVelocity = new Range { Min = 3500, Max = 5500, Typical = 4500 },
                    SWaveVelocity = new Range { Min = 2000, Max = 3200, Typical = 2600 },
                    Density = new Range { Min = 2700, Max = 2900, Typical = 2800 },
                    StaticTensile = new Range { Min = 3, Max = 9, Typical = 6 },
                    StaticCompressive = new Range { Min = 42, Max = 120, Typical = 81 },
                    DynamicTensile = new Range { Min = 5, Max = 15, Typical = 10 },
                    DynamicCompressive = new Range { Min = 70, Max = 200, Typical = 135 }
                },
                new RockPropertyData
                {
                    RockName = "TIN ORE (CASSITERITE)",
                    Alias = "SNO2 ORE",
                    RockType = "ORE",
                    Category = "HARD",
                    PWaveVelocity = new Range { Min = 5400, Max = 7000, Typical = 6200 },
                    SWaveVelocity = new Range { Min = 3000, Max = 4100, Typical = 3550 },
                    Density = new Range { Min = 6800, Max = 7100, Typical = 6950 },
                    StaticTensile = new Range { Min = 8, Max = 20, Typical = 14 },
                    StaticCompressive = new Range { Min = 100, Max = 200, Typical = 150 },
                    DynamicTensile = new Range { Min = 13, Max = 33, Typical = 23 },
                    DynamicCompressive = new Range { Min = 165, Max = 330, Typical = 247 }
                },
                new RockPropertyData
                {
                    RockName = "TITANIUM ORE (ILMENITE)",
                    Alias = "FETIO3 ORE",
                    RockType = "ORE",
                    Category = "HARD",
                    PWaveVelocity = new Range { Min = 5600, Max = 7300, Typical = 6450 },
                    SWaveVelocity = new Range { Min = 3200, Max = 4300, Typical = 3750 },
                    Density = new Range { Min = 4500, Max = 5000, Typical = 4750 },
                    StaticTensile = new Range { Min = 8, Max = 21, Typical = 14 },
                    StaticCompressive = new Range { Min = 105, Max = 210, Typical = 157 },
                    DynamicTensile = new Range { Min = 13, Max = 35, Typical = 24 },
                    DynamicCompressive = new Range { Min = 173, Max = 346, Typical = 259 }
                },
                new RockPropertyData
                {
                    RockName = "TUNGSTEN ORE (WOLFRAMITE)",
                    Alias = "(FE,MN)WO4 ORE",
                    RockType = "ORE",
                    Category = "HARD",
                    PWaveVelocity = new Range { Min = 5700, Max = 7400, Typical = 6550 },
                    SWaveVelocity = new Range { Min = 3300, Max = 4400, Typical = 3850 },
                    Density = new Range { Min = 7000, Max = 7500, Typical = 7250 },
                    StaticTensile = new Range { Min = 9, Max = 22, Typical = 15 },
                    StaticCompressive = new Range { Min = 110, Max = 220, Typical = 165 },
                    DynamicTensile = new Range { Min = 15, Max = 36, Typical = 25 },
                    DynamicCompressive = new Range { Min = 182, Max = 364, Typical = 273 }
                },
                new RockPropertyData
                {
                    RockName = "URANIUM ORE (URANINITE)",
                    Alias = "UO2 ORE",
                    RockType = "ORE",
                    Category = "HARD",
                    PWaveVelocity = new Range { Min = 5200, Max = 6800, Typical = 6000 },
                    SWaveVelocity = new Range { Min = 2900, Max = 3900, Typical = 3400 },
                    Density = new Range { Min = 6500, Max = 10000, Typical = 8250 },
                    StaticTensile = new Range { Min = 6, Max = 20, Typical = 13 },
                    StaticCompressive = new Range { Min = 85, Max = 200, Typical = 142 },
                    DynamicTensile = new Range { Min = 10, Max = 33, Typical = 21 },
                    DynamicCompressive = new Range { Min = 140, Max = 330, Typical = 235 }
                },
                new RockPropertyData
                {
                    RockName = "ZINC ORE (SPHALERITE)",
                    Alias = "ZNS ORE",
                    RockType = "ORE",
                    Category = "HARD",
                    PWaveVelocity = new Range { Min = 4800, Max = 6500, Typical = 5650 },
                    SWaveVelocity = new Range { Min = 2700, Max = 3700, Typical = 3200 },
                    Density = new Range { Min = 3900, Max = 4200, Typical = 4050 },
                    StaticTensile = new Range { Min = 6, Max = 18, Typical = 12 },
                    StaticCompressive = new Range { Min = 80, Max = 180, Typical = 130 },
                    DynamicTensile = new Range { Min = 10, Max = 30, Typical = 20 },
                    DynamicCompressive = new Range { Min = 130, Max = 300, Typical = 215 }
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
        public string Alias { get; set; }
        public string RockType { get; set; }
        public string Category { get; set; }
        public Range PWaveVelocity { get; set; }
        public Range SWaveVelocity { get; set; }
        public Range Density { get; set; }
        public Range StaticTensile { get; set; }
        public Range StaticCompressive { get; set; }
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
