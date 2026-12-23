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
                    RockName = "ANDESITE",
                    Alias = "INTERMEDIATE VOLCANIC ROCK",
                    RockType = "IGNEOUS",
                    Category = "MEDIUM",
                    PWaveVelocity = new Range { Min = 4200, Max = 5800, Typical = 5000 },
                    SWaveVelocity = new Range { Min = 2400, Max = 3400, Typical = 2900 },
                    Density = new Range { Min = 2400, Max = 2800, Typical = 2600 },
                    StaticTensile = new Range { Min = 5, Max = 14, Typical = 9 },
                    StaticCompressive = new Range { Min = 60, Max = 140, Typical = 100 },
                    DynamicTensile = new Range { Min = 8, Max = 23, Typical = 15 },
                    DynamicCompressive = new Range { Min = 110, Max = 240, Typical = 175 },
                    RMR = new Range { Min = 55, Max = 75, Typical = 65 },
                    RQD = new Range { Min = 60, Max = 85, Typical = 72 },
                    JRC = new Range { Min = 7, Max = 13, Typical = 10 },
                    KIntercept = new Range { Min = 270, Max = 330, Typical = 300 },
                    MSlope = new Range { Min = 1.40, Max = 1.60, Typical = 1.50 }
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
                    DynamicCompressive = new Range { Min = 150, Max = 300, Typical = 225 },
                    RMR = new Range { Min = 65, Max = 85, Typical = 75 },
                    RQD = new Range { Min = 75, Max = 95, Typical = 85 },
                    JRC = new Range { Min = 8, Max = 14, Typical = 11 },
                    KIntercept = new Range { Min = 270, Max = 330, Typical = 300 },
                    MSlope = new Range { Min = 1.40, Max = 1.60, Typical = 1.50 }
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
                    DynamicCompressive = new Range { Min = 150, Max = 300, Typical = 225 },
                    RMR = new Range { Min = 65, Max = 85, Typical = 75 },
                    RQD = new Range { Min = 75, Max = 95, Typical = 85 },
                    JRC = new Range { Min = 8, Max = 14, Typical = 11 },
                    KIntercept = new Range { Min = 270, Max = 330, Typical = 300 },
                    MSlope = new Range { Min = 1.40, Max = 1.60, Typical = 1.50 }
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
                    DynamicCompressive = new Range { Min = 40, Max = 160, Typical = 100 },
                    RMR = new Range { Min = 45, Max = 65, Typical = 55 },
                    RQD = new Range { Min = 50, Max = 75, Typical = 62 },
                    JRC = new Range { Min = 6, Max = 12, Typical = 9 },
                    KIntercept = new Range { Min = 405, Max = 495, Typical = 450 },
                    MSlope = new Range { Min = 1.70, Max = 1.90, Typical = 1.80 }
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
                    DynamicCompressive = new Range { Min = 36, Max = 148, Typical = 92 },
                    RMR = new Range { Min = 25, Max = 45, Typical = 35 },
                    RQD = new Range { Min = 25, Max = 50, Typical = 38 },
                    JRC = new Range { Min = 4, Max = 10, Typical = 7 },
                    KIntercept = new Range { Min = 405, Max = 495, Typical = 450 },
                    MSlope = new Range { Min = 1.70, Max = 1.90, Typical = 1.80 }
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
                    DynamicCompressive = new Range { Min = 91, Max = 231, Typical = 161 },
                    RMR = new Range { Min = 45, Max = 65, Typical = 55 },
                    RQD = new Range { Min = 50, Max = 75, Typical = 62 },
                    JRC = new Range { Min = 6, Max = 12, Typical = 9 },
                    KIntercept = new Range { Min = 405, Max = 495, Typical = 450 },
                    MSlope = new Range { Min = 1.70, Max = 1.90, Typical = 1.80 }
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
                    DynamicCompressive = new Range { Min = 10, Max = 50, Typical = 30 },
                    RMR = new Range { Min = 20, Max = 40, Typical = 30 },
                    RQD = new Range { Min = 20, Max = 45, Typical = 32 },
                    JRC = new Range { Min = 3, Max = 8, Typical = 5 },
                    KIntercept = new Range { Min = 270, Max = 330, Typical = 300 },
                    MSlope = new Range { Min = 1.40, Max = 1.60, Typical = 1.50 }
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
                    DynamicCompressive = new Range { Min = 165, Max = 330, Typical = 247 },
                    KIntercept = new Range { Min = 405, Max = 495, Typical = 450 },
                    MSlope = new Range { Min = 1.70, Max = 1.90, Typical = 1.80 }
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
                    DynamicCompressive = new Range { Min = 157, Max = 314, Typical = 235 },
                    KIntercept = new Range { Min = 405, Max = 495, Typical = 450 },
                    MSlope = new Range { Min = 1.70, Max = 1.90, Typical = 1.80 }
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
                    DynamicCompressive = new Range { Min = 120, Max = 280, Typical = 200 },
                    KIntercept = new Range { Min = 405, Max = 495, Typical = 450 },
                    MSlope = new Range { Min = 1.70, Max = 1.90, Typical = 1.80 }
                },
                new RockPropertyData
                {
                    RockName = "DACITE",
                    Alias = "FELSIC VOLCANIC ROCK",
                    RockType = "IGNEOUS",
                    Category = "MEDIUM",
                    PWaveVelocity = new Range { Min = 4400, Max = 5900, Typical = 5150 },
                    SWaveVelocity = new Range { Min = 2500, Max = 3500, Typical = 3000 },
                    Density = new Range { Min = 2400, Max = 2700, Typical = 2550 },
                    StaticTensile = new Range { Min = 4, Max = 13, Typical = 8 },
                    StaticCompressive = new Range { Min = 55, Max = 135, Typical = 95 },
                    DynamicTensile = new Range { Min = 7, Max = 22, Typical = 14 },
                    DynamicCompressive = new Range { Min = 100, Max = 230, Typical = 165 },
                    RMR = new Range { Min = 50, Max = 70, Typical = 60 },
                    RQD = new Range { Min = 55, Max = 80, Typical = 68 },
                    JRC = new Range { Min = 6, Max = 12, Typical = 9 },
                    KIntercept = new Range { Min = 270, Max = 330, Typical = 300 },
                    MSlope = new Range { Min = 1.40, Max = 1.60, Typical = 1.50 }
                },
                new RockPropertyData
                {
                    RockName = "DIORITE",
                    Alias = "INTERMEDIATE INTRUSIVE ROCK",
                    RockType = "IGNEOUS",
                    Category = "MEDIUM",
                    PWaveVelocity = new Range { Min = 4800, Max = 6200, Typical = 5500 },
                    SWaveVelocity = new Range { Min = 2700, Max = 3600, Typical = 3150 },
                    Density = new Range { Min = 2700, Max = 2950, Typical = 2825 },
                    StaticTensile = new Range { Min = 6, Max = 15, Typical = 10 },
                    StaticCompressive = new Range { Min = 70, Max = 160, Typical = 115 },
                    DynamicTensile = new Range { Min = 10, Max = 25, Typical = 17 },
                    DynamicCompressive = new Range { Min = 125, Max = 270, Typical = 197 },
                    RMR = new Range { Min = 60, Max = 80, Typical = 70 },
                    RQD = new Range { Min = 65, Max = 88, Typical = 76 },
                    JRC = new Range { Min = 7, Max = 13, Typical = 10 },
                    KIntercept = new Range { Min = 270, Max = 330, Typical = 300 },
                    MSlope = new Range { Min = 1.40, Max = 1.60, Typical = 1.50 }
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
                    DynamicCompressive = new Range { Min = 180, Max = 320, Typical = 250 },
                    KIntercept = new Range { Min = 270, Max = 330, Typical = 300 },
                    MSlope = new Range { Min = 1.40, Max = 1.60, Typical = 1.50 }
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
                    DynamicCompressive = new Range { Min = 80, Max = 220, Typical = 150 },
                    KIntercept = new Range { Min = 270, Max = 330, Typical = 300 },
                    MSlope = new Range { Min = 1.40, Max = 1.60, Typical = 1.50 }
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
                    DynamicCompressive = new Range { Min = 150, Max = 300, Typical = 225 },
                    KIntercept = new Range { Min = 405, Max = 495, Typical = 450 },
                    MSlope = new Range { Min = 1.70, Max = 1.90, Typical = 1.80 }
                },
                new RockPropertyData
                {
                    RockName = "FLUORITE ORE",
                    Alias = "FLUORSPAR - CAF2 ORE",
                    RockType = "ORE",
                    Category = "MEDIUM",
                    PWaveVelocity = new Range { Min = 3500, Max = 5200, Typical = 4350 },
                    SWaveVelocity = new Range { Min = 2000, Max = 3000, Typical = 2500 },
                    Density = new Range { Min = 3000, Max = 3300, Typical = 3150 },
                    StaticTensile = new Range { Min = 3, Max = 11, Typical = 7 },
                    StaticCompressive = new Range { Min = 40, Max = 120, Typical = 80 },
                    DynamicTensile = new Range { Min = 5, Max = 18, Typical = 12 },
                    DynamicCompressive = new Range { Min = 70, Max = 200, Typical = 135 },
                    RMR = new Range { Min = 48, Max = 68, Typical = 58 },
                    RQD = new Range { Min = 52, Max = 78, Typical = 65 },
                    JRC = new Range { Min = 6, Max = 12, Typical = 9 },
                    KIntercept = new Range { Min = 270, Max = 330, Typical = 300 },
                    MSlope = new Range { Min = 1.40, Max = 1.60, Typical = 1.50 }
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
                    DynamicCompressive = new Range { Min = 200, Max = 350, Typical = 275 },
                    KIntercept = new Range { Min = 270, Max = 330, Typical = 300 },
                    MSlope = new Range { Min = 1.40, Max = 1.60, Typical = 1.50 }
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
                    DynamicCompressive = new Range { Min = 120, Max = 250, Typical = 185 },
                    KIntercept = new Range { Min = 270, Max = 330, Typical = 300 },
                    MSlope = new Range { Min = 1.40, Max = 1.60, Typical = 1.50 }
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
                    DynamicCompressive = new Range { Min = 110, Max = 260, Typical = 185 },
                    KIntercept = new Range { Min = 405, Max = 495, Typical = 450 },
                    MSlope = new Range { Min = 1.70, Max = 1.90, Typical = 1.80 }
                },
                new RockPropertyData
                {
                    RockName = "GRAPHITE ORE",
                    Alias = "CRYSTALLINE CARBON ORE",
                    RockType = "ORE",
                    Category = "MEDIUM",
                    PWaveVelocity = new Range { Min = 2800, Max = 4800, Typical = 3800 },
                    SWaveVelocity = new Range { Min = 1600, Max = 2800, Typical = 2200 },
                    Density = new Range { Min = 2200, Max = 2600, Typical = 2400 },
                    StaticTensile = new Range { Min = 2, Max = 9, Typical = 5 },
                    StaticCompressive = new Range { Min = 30, Max = 95, Typical = 62 },
                    DynamicTensile = new Range { Min = 3, Max = 15, Typical = 9 },
                    DynamicCompressive = new Range { Min = 50, Max = 160, Typical = 105 },
                    RMR = new Range { Min = 42, Max = 62, Typical = 52 },
                    RQD = new Range { Min = 45, Max = 70, Typical = 58 },
                    JRC = new Range { Min = 5, Max = 11, Typical = 8 },
                    KIntercept = new Range { Min = 405, Max = 495, Typical = 450 },
                    MSlope = new Range { Min = 1.70, Max = 1.90, Typical = 1.80 }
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
                    DynamicCompressive = new Range { Min = 100, Max = 250, Typical = 170 },
                    KIntercept = new Range { Min = 270, Max = 330, Typical = 300 },
                    MSlope = new Range { Min = 1.40, Max = 1.60, Typical = 1.50 }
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
                    DynamicCompressive = new Range { Min = 17, Max = 58, Typical = 37 },
                    KIntercept = new Range { Min = 405, Max = 495, Typical = 450 },
                    MSlope = new Range { Min = 1.70, Max = 1.90, Typical = 1.80 }
                },
                new RockPropertyData
                {
                    RockName = "IRON ORE (HEMATITE)",
                    Alias = "FE2O3 ORE",
                    RockType = "ORE",
                    Category = "HARD",
                    PWaveVelocity = new Range { Min = 4500, Max = 6500, Typical = 5500 },
                    SWaveVelocity = new Range { Min = 2500, Max = 3800, Typical = 3150 },
                    Density = new Range { Min = 3000, Max = 5000, Typical = 4000 },
                    StaticTensile = new Range { Min = 5, Max = 15, Typical = 10 },
                    StaticCompressive = new Range { Min = 60, Max = 150, Typical = 105 },
                    DynamicTensile = new Range { Min = 8, Max = 25, Typical = 16 },
                    DynamicCompressive = new Range { Min = 100, Max = 250, Typical = 175 },
                    KIntercept = new Range { Min = 270, Max = 330, Typical = 300 },
                    MSlope = new Range { Min = 1.40, Max = 1.60, Typical = 1.50 }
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
                    DynamicCompressive = new Range { Min = 115, Max = 250, Typical = 182 },
                    KIntercept = new Range { Min = 270, Max = 330, Typical = 300 },
                    MSlope = new Range { Min = 1.40, Max = 1.60, Typical = 1.50 }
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
                    DynamicCompressive = new Range { Min = 60, Max = 200, Typical = 130 },
                    KIntercept = new Range { Min = 270, Max = 330, Typical = 300 },
                    MSlope = new Range { Min = 1.40, Max = 1.60, Typical = 1.50 }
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
                    DynamicCompressive = new Range { Min = 125, Max = 280, Typical = 202 },
                    KIntercept = new Range { Min = 405, Max = 495, Typical = 450 },
                    MSlope = new Range { Min = 1.70, Max = 1.90, Typical = 1.80 }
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
                    DynamicCompressive = new Range { Min = 83, Max = 215, Typical = 149 },
                    KIntercept = new Range { Min = 405, Max = 495, Typical = 450 },
                    MSlope = new Range { Min = 1.70, Max = 1.90, Typical = 1.80 }
                },
                new RockPropertyData
                {
                    RockName = "MAGNESITE ORE",
                    Alias = "MGCO3 ORE - MAGNESIUM CARBONATE",
                    RockType = "ORE",
                    Category = "MEDIUM",
                    PWaveVelocity = new Range { Min = 3200, Max = 5000, Typical = 4100 },
                    SWaveVelocity = new Range { Min = 1800, Max = 2900, Typical = 2350 },
                    Density = new Range { Min = 2800, Max = 3200, Typical = 3000 },
                    StaticTensile = new Range { Min = 3, Max = 10, Typical = 6 },
                    StaticCompressive = new Range { Min = 35, Max = 110, Typical = 72 },
                    DynamicTensile = new Range { Min = 5, Max = 17, Typical = 11 },
                    DynamicCompressive = new Range { Min = 60, Max = 185, Typical = 122 },
                    RMR = new Range { Min = 46, Max = 66, Typical = 56 },
                    RQD = new Range { Min = 50, Max = 76, Typical = 63 },
                    JRC = new Range { Min = 6, Max = 12, Typical = 9 },
                    KIntercept = new Range { Min = 405, Max = 495, Typical = 450 },
                    MSlope = new Range { Min = 1.70, Max = 1.90, Typical = 1.80 }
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
                    DynamicCompressive = new Range { Min = 33, Max = 132, Typical = 82 },
                    KIntercept = new Range { Min = 405, Max = 495, Typical = 450 },
                    MSlope = new Range { Min = 1.70, Max = 1.90, Typical = 1.80 }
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
                    DynamicCompressive = new Range { Min = 149, Max = 314, Typical = 231 },
                    KIntercept = new Range { Min = 405, Max = 495, Typical = 450 },
                    MSlope = new Range { Min = 1.70, Max = 1.90, Typical = 1.80 }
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
                    DynamicCompressive = new Range { Min = 15, Max = 70, Typical = 42 },
                    KIntercept = new Range { Min = 270, Max = 330, Typical = 300 },
                    MSlope = new Range { Min = 1.40, Max = 1.60, Typical = 1.50 }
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
                    DynamicCompressive = new Range { Min = 150, Max = 300, Typical = 225 },
                    KIntercept = new Range { Min = 405, Max = 495, Typical = 450 },
                    MSlope = new Range { Min = 1.70, Max = 1.90, Typical = 1.80 }
                },
                new RockPropertyData
                {
                    RockName = "OBSIDIAN",
                    Alias = "VOLCANIC GLASS",
                    RockType = "IGNEOUS",
                    Category = "MEDIUM",
                    PWaveVelocity = new Range { Min = 3800, Max = 5400, Typical = 4600 },
                    SWaveVelocity = new Range { Min = 2100, Max = 3100, Typical = 2600 },
                    Density = new Range { Min = 2300, Max = 2600, Typical = 2450 },
                    StaticTensile = new Range { Min = 3, Max = 10, Typical = 6 },
                    StaticCompressive = new Range { Min = 40, Max = 110, Typical = 75 },
                    DynamicTensile = new Range { Min = 5, Max = 17, Typical = 11 },
                    DynamicCompressive = new Range { Min = 70, Max = 185, Typical = 127 },
                    RMR = new Range { Min = 45, Max = 65, Typical = 55 },
                    RQD = new Range { Min = 50, Max = 75, Typical = 62 },
                    JRC = new Range { Min = 5, Max = 11, Typical = 8 },
                    KIntercept = new Range { Min = 405, Max = 495, Typical = 450 },
                    MSlope = new Range { Min = 1.70, Max = 1.90, Typical = 1.80 }
                },
                new RockPropertyData
                {
                    RockName = "NORITE",
                    Alias = "ORTHOPYROXENE GABBRO",
                    RockType = "IGNEOUS",
                    Category = "HARD",
                    PWaveVelocity = new Range { Min = 5500, Max = 7000, Typical = 6250 },
                    SWaveVelocity = new Range { Min = 3000, Max = 4000, Typical = 3500 },
                    Density = new Range { Min = 2900, Max = 3100, Typical = 3000 },
                    StaticTensile = new Range { Min = 8, Max = 20, Typical = 14 },
                    StaticCompressive = new Range { Min = 100, Max = 220, Typical = 160 },
                    DynamicTensile = new Range { Min = 14, Max = 35, Typical = 24 },
                    DynamicCompressive = new Range { Min = 170, Max = 370, Typical = 270 },
                    KIntercept = new Range { Min = 315, Max = 385, Typical = 350 },
                    MSlope = new Range { Min = 1.40, Max = 1.60, Typical = 1.50 }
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
                    DynamicCompressive = new Range { Min = 65, Max = 200, Typical = 132 },
                    KIntercept = new Range { Min = 270, Max = 330, Typical = 300 },
                    MSlope = new Range { Min = 1.40, Max = 1.60, Typical = 1.50 }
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
                    DynamicCompressive = new Range { Min = 182, Max = 364, Typical = 273 },
                    KIntercept = new Range { Min = 405, Max = 495, Typical = 450 },
                    MSlope = new Range { Min = 1.70, Max = 1.90, Typical = 1.80 }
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
                    DynamicCompressive = new Range { Min = 25, Max = 100, Typical = 62 },
                    KIntercept = new Range { Min = 270, Max = 330, Typical = 300 },
                    MSlope = new Range { Min = 1.40, Max = 1.60, Typical = 1.50 }
                },
                new RockPropertyData
                {
                    RockName = "PUMICE",
                    Alias = "VESICULAR VOLCANIC ROCK",
                    RockType = "IGNEOUS",
                    Category = "SOFT",
                    PWaveVelocity = new Range { Min = 1200, Max = 2800, Typical = 2000 },
                    SWaveVelocity = new Range { Min = 600, Max = 1600, Typical = 1100 },
                    Density = new Range { Min = 600, Max = 1200, Typical = 900 },
                    StaticTensile = new Range { Min = 0.5, Max = 4, Typical = 2 },
                    StaticCompressive = new Range { Min = 5, Max = 35, Typical = 20 },
                    DynamicTensile = new Range { Min = 1, Max = 7, Typical = 4 },
                    DynamicCompressive = new Range { Min = 9, Max = 60, Typical = 34 },
                    RMR = new Range { Min = 20, Max = 40, Typical = 30 },
                    RQD = new Range { Min = 20, Max = 45, Typical = 32 },
                    JRC = new Range { Min = 3, Max = 8, Typical = 5 },
                    KIntercept = new Range { Min = 270, Max = 330, Typical = 300 },
                    MSlope = new Range { Min = 1.40, Max = 1.60, Typical = 1.50 }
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
                    DynamicCompressive = new Range { Min = 150, Max = 300, Typical = 225 },
                    KIntercept = new Range { Min = 270, Max = 330, Typical = 300 },
                    MSlope = new Range { Min = 1.40, Max = 1.60, Typical = 1.50 }
                },
                new RockPropertyData
                {
                    RockName = "RHYOLITE",
                    Alias = "FELSIC VOLCANIC ROCK",
                    RockType = "IGNEOUS",
                    Category = "MEDIUM",
                    PWaveVelocity = new Range { Min = 4000, Max = 5600, Typical = 4800 },
                    SWaveVelocity = new Range { Min = 2300, Max = 3300, Typical = 2800 },
                    Density = new Range { Min = 2300, Max = 2600, Typical = 2450 },
                    StaticTensile = new Range { Min = 4, Max = 12, Typical = 8 },
                    StaticCompressive = new Range { Min = 50, Max = 130, Typical = 90 },
                    DynamicTensile = new Range { Min = 7, Max = 20, Typical = 13 },
                    DynamicCompressive = new Range { Min = 90, Max = 220, Typical = 155 },
                    RMR = new Range { Min = 50, Max = 70, Typical = 60 },
                    RQD = new Range { Min = 55, Max = 80, Typical = 68 },
                    JRC = new Range { Min = 6, Max = 12, Typical = 9 },
                    KIntercept = new Range { Min = 270, Max = 330, Typical = 300 },
                    MSlope = new Range { Min = 1.40, Max = 1.60, Typical = 1.50 }
                },
                new RockPropertyData
                {
                    RockName = "RARE EARTH ORE",
                    Alias = "REE ORE - BASTNÄSITE/MONAZITE",
                    RockType = "ORE",
                    Category = "MEDIUM",
                    PWaveVelocity = new Range { Min = 3800, Max = 5600, Typical = 4700 },
                    SWaveVelocity = new Range { Min = 2100, Max = 3200, Typical = 2650 },
                    Density = new Range { Min = 4000, Max = 5200, Typical = 4600 },
                    StaticTensile = new Range { Min = 4, Max = 12, Typical = 8 },
                    StaticCompressive = new Range { Min = 50, Max = 125, Typical = 87 },
                    DynamicTensile = new Range { Min = 7, Max = 20, Typical = 13 },
                    DynamicCompressive = new Range { Min = 85, Max = 210, Typical = 147 },
                    RMR = new Range { Min = 50, Max = 70, Typical = 60 },
                    RQD = new Range { Min = 55, Max = 80, Typical = 68 },
                    JRC = new Range { Min = 6, Max = 12, Typical = 9 },
                    KIntercept = new Range { Min = 270, Max = 330, Typical = 300 },
                    MSlope = new Range { Min = 1.40, Max = 1.60, Typical = 1.50 }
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
                    DynamicCompressive = new Range { Min = 20, Max = 65, Typical = 42 },
                    KIntercept = new Range { Min = 270, Max = 330, Typical = 300 },
                    MSlope = new Range { Min = 1.40, Max = 1.60, Typical = 1.50 }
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
                    DynamicCompressive = new Range { Min = 30, Max = 150, Typical = 90 },
                    KIntercept = new Range { Min = 270, Max = 330, Typical = 300 },
                    MSlope = new Range { Min = 1.40, Max = 1.60, Typical = 1.50 }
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
                    DynamicCompressive = new Range { Min = 50, Max = 180, Typical = 115 },
                    KIntercept = new Range { Min = 315, Max = 385, Typical = 350 },
                    MSlope = new Range { Min = 1.70, Max = 1.90, Typical = 1.80 }
                },
                new RockPropertyData
                {
                    RockName = "SHALE (SOFT)",
                    Alias = "CLAY ROCK",
                    RockType = "SEDIMENTARY",
                    Category = "SOFT",
                    PWaveVelocity = new Range { Min = 1500, Max = 3500, Typical = 2500 },
                    SWaveVelocity = new Range { Min = 800, Max = 2000, Typical = 1400 },
                    Density = new Range { Min = 2000, Max = 2700, Typical = 2350 },
                    StaticTensile = new Range { Min = 0.5, Max = 5, Typical = 2 },
                    StaticCompressive = new Range { Min = 6, Max = 48, Typical = 27 },
                    DynamicTensile = new Range { Min = 1, Max = 8, Typical = 4 },
                    DynamicCompressive = new Range { Min = 10, Max = 80, Typical = 45 },
                    KIntercept = new Range { Min = 270, Max = 330, Typical = 300 },
                    MSlope = new Range { Min = 1.40, Max = 1.60, Typical = 1.50 }
                },
                new RockPropertyData
                {
                    RockName = "SHALE (MEDIUM)",
                    Alias = "CLAY ROCK",
                    RockType = "SEDIMENTARY",
                    Category = "MEDIUM",
                    PWaveVelocity = new Range { Min = 2500, Max = 4500, Typical = 3500 },
                    SWaveVelocity = new Range { Min = 1400, Max = 2600, Typical = 2000 },
                    Density = new Range { Min = 2300, Max = 2700, Typical = 2500 },
                    StaticTensile = new Range { Min = 2, Max = 8, Typical = 5 },
                    StaticCompressive = new Range { Min = 30, Max = 90, Typical = 60 },
                    DynamicTensile = new Range { Min = 4, Max = 14, Typical = 9 },
                    DynamicCompressive = new Range { Min = 50, Max = 150, Typical = 100 },
                    KIntercept = new Range { Min = 270, Max = 330, Typical = 300 },
                    MSlope = new Range { Min = 1.40, Max = 1.60, Typical = 1.50 }
                },
                new RockPropertyData
                {
                    RockName = "SHALE (HARD)",
                    Alias = "CLAY ROCK",
                    RockType = "SEDIMENTARY",
                    Category = "HARD",
                    PWaveVelocity = new Range { Min = 3500, Max = 5500, Typical = 4500 },
                    SWaveVelocity = new Range { Min = 2000, Max = 3200, Typical = 2600 },
                    Density = new Range { Min = 2500, Max = 2800, Typical = 2650 },
                    StaticTensile = new Range { Min = 4, Max = 12, Typical = 8 },
                    StaticCompressive = new Range { Min = 60, Max = 140, Typical = 100 },
                    DynamicTensile = new Range { Min = 7, Max = 20, Typical = 13 },
                    DynamicCompressive = new Range { Min = 100, Max = 230, Typical = 165 },
                    KIntercept = new Range { Min = 405, Max = 495, Typical = 450 },
                    MSlope = new Range { Min = 1.70, Max = 1.90, Typical = 1.80 }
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
                    DynamicCompressive = new Range { Min = 25, Max = 120, Typical = 72 },
                    KIntercept = new Range { Min = 270, Max = 330, Typical = 300 },
                    MSlope = new Range { Min = 1.40, Max = 1.60, Typical = 1.50 }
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
                    DynamicCompressive = new Range { Min = 125, Max = 280, Typical = 202 },
                    KIntercept = new Range { Min = 405, Max = 495, Typical = 450 },
                    MSlope = new Range { Min = 1.70, Max = 1.90, Typical = 1.80 }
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
                    DynamicCompressive = new Range { Min = 70, Max = 200, Typical = 135 },
                    KIntercept = new Range { Min = 405, Max = 495, Typical = 450 },
                    MSlope = new Range { Min = 1.70, Max = 1.90, Typical = 1.80 }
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
                    DynamicCompressive = new Range { Min = 165, Max = 330, Typical = 247 },
                    KIntercept = new Range { Min = 405, Max = 495, Typical = 450 },
                    MSlope = new Range { Min = 1.70, Max = 1.90, Typical = 1.80 }
                },
                new RockPropertyData
                {
                    RockName = "TALC ORE",
                    Alias = "HYDRATED MAGNESIUM SILICATE",
                    RockType = "ORE",
                    Category = "SOFT",
                    PWaveVelocity = new Range { Min = 1800, Max = 3400, Typical = 2600 },
                    SWaveVelocity = new Range { Min = 1000, Max = 2000, Typical = 1500 },
                    Density = new Range { Min = 2600, Max = 2900, Typical = 2750 },
                    StaticTensile = new Range { Min = 1, Max = 6, Typical = 3 },
                    StaticCompressive = new Range { Min = 15, Max = 60, Typical = 37 },
                    DynamicTensile = new Range { Min = 2, Max = 10, Typical = 6 },
                    DynamicCompressive = new Range { Min = 25, Max = 100, Typical = 62 },
                    RMR = new Range { Min = 30, Max = 50, Typical = 40 },
                    RQD = new Range { Min = 30, Max = 55, Typical = 42 },
                    JRC = new Range { Min = 4, Max = 9, Typical = 6 },
                    KIntercept = new Range { Min = 270, Max = 330, Typical = 300 },
                    MSlope = new Range { Min = 1.40, Max = 1.60, Typical = 1.50 }
                },
                new RockPropertyData
                {
                    RockName = "TRACHYTE",
                    Alias = "ALKALI VOLCANIC ROCK",
                    RockType = "IGNEOUS",
                    Category = "MEDIUM",
                    PWaveVelocity = new Range { Min = 4100, Max = 5700, Typical = 4900 },
                    SWaveVelocity = new Range { Min = 2300, Max = 3300, Typical = 2800 },
                    Density = new Range { Min = 2500, Max = 2800, Typical = 2650 },
                    StaticTensile = new Range { Min = 5, Max = 13, Typical = 9 },
                    StaticCompressive = new Range { Min = 60, Max = 140, Typical = 100 },
                    DynamicTensile = new Range { Min = 8, Max = 22, Typical = 15 },
                    DynamicCompressive = new Range { Min = 110, Max = 240, Typical = 175 },
                    RMR = new Range { Min = 55, Max = 75, Typical = 65 },
                    RQD = new Range { Min = 60, Max = 85, Typical = 72 },
                    JRC = new Range { Min = 7, Max = 13, Typical = 10 },
                    KIntercept = new Range { Min = 405, Max = 495, Typical = 450 },
                    MSlope = new Range { Min = 1.70, Max = 1.90, Typical = 1.80 }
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
                    DynamicCompressive = new Range { Min = 173, Max = 346, Typical = 259 },
                    KIntercept = new Range { Min = 405, Max = 495, Typical = 450 },
                    MSlope = new Range { Min = 1.70, Max = 1.90, Typical = 1.80 }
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
                    DynamicCompressive = new Range { Min = 182, Max = 364, Typical = 273 },
                    KIntercept = new Range { Min = 405, Max = 495, Typical = 450 },
                    MSlope = new Range { Min = 1.70, Max = 1.90, Typical = 1.80 }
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
                    DynamicCompressive = new Range { Min = 140, Max = 330, Typical = 235 },
                    KIntercept = new Range { Min = 405, Max = 495, Typical = 450 },
                    MSlope = new Range { Min = 1.70, Max = 1.90, Typical = 1.80 }
                },
                new RockPropertyData
                {
                    RockName = "VANADIUM ORE",
                    Alias = "VANADINITE/CARNOTITE - V ORE",
                    RockType = "ORE",
                    Category = "MEDIUM",
                    PWaveVelocity = new Range { Min = 3400, Max = 5200, Typical = 4300 },
                    SWaveVelocity = new Range { Min = 1900, Max = 3000, Typical = 2450 },
                    Density = new Range { Min = 3200, Max = 4000, Typical = 3600 },
                    StaticTensile = new Range { Min = 3, Max = 11, Typical = 7 },
                    StaticCompressive = new Range { Min = 40, Max = 115, Typical = 77 },
                    DynamicTensile = new Range { Min = 5, Max = 18, Typical = 11 },
                    DynamicCompressive = new Range { Min = 70, Max = 195, Typical = 132 },
                    RMR = new Range { Min = 47, Max = 67, Typical = 57 },
                    RQD = new Range { Min = 51, Max = 77, Typical = 64 },
                    JRC = new Range { Min = 6, Max = 12, Typical = 9 },
                    KIntercept = new Range { Min = 405, Max = 495, Typical = 450 },
                    MSlope = new Range { Min = 1.70, Max = 1.90, Typical = 1.80 }
                },
                new RockPropertyData
                {
                    RockName = "WOLLASTONITE (INDUSTRIAL MINERAL)",
                    Alias = "CASIO3 INDUSTRIAL MINERAL",
                    RockType = "INDUSTRIAL MINERAL",
                    Category = "MEDIUM",
                    PWaveVelocity = new Range { Min = 4200, Max = 5900, Typical = 5050 },
                    SWaveVelocity = new Range { Min = 2400, Max = 3400, Typical = 2900 },
                    Density = new Range { Min = 2700, Max = 3100, Typical = 2900 },
                    StaticTensile = new Range { Min = 4, Max = 13, Typical = 8 },
                    StaticCompressive = new Range { Min = 55, Max = 145, Typical = 100 },
                    DynamicTensile = new Range { Min = 7, Max = 21, Typical = 14 },
                    DynamicCompressive = new Range { Min = 90, Max = 240, Typical = 165 },
                    KIntercept = new Range { Min = 270, Max = 330, Typical = 300 },
                    MSlope = new Range { Min = 1.40, Max = 1.60, Typical = 1.50 }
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
                    DynamicCompressive = new Range { Min = 130, Max = 300, Typical = 215 },
                    KIntercept = new Range { Min = 405, Max = 495, Typical = 450 },
                    MSlope = new Range { Min = 1.40, Max = 1.60, Typical = 1.50 }
                },
                new RockPropertyData
                {
                    RockName = "BARITE (INDUSTRIAL MINERAL)",
                    Alias = "BASO4 INDUSTRIAL MINERAL",
                    RockType = "INDUSTRIAL MINERAL",
                    Category = "MEDIUM",
                    PWaveVelocity = new Range { Min = 3600, Max = 5300, Typical = 4450 },
                    SWaveVelocity = new Range { Min = 2000, Max = 3100, Typical = 2550 },
                    Density = new Range { Min = 4000, Max = 4600, Typical = 4300 },
                    StaticTensile = new Range { Min = 3, Max = 11, Typical = 7 },
                    StaticCompressive = new Range { Min = 45, Max = 125, Typical = 85 },
                    DynamicTensile = new Range { Min = 5, Max = 18, Typical = 11 },
                    DynamicCompressive = new Range { Min = 75, Max = 205, Typical = 140 },
                    KIntercept = new Range { Min = 270, Max = 330, Typical = 300 },
                    MSlope = new Range { Min = 1.40, Max = 1.60, Typical = 1.50 }
                },
                new RockPropertyData
                {
                    RockName = "BENTONITE CLAY (INDUSTRIAL MINERAL)",
                    Alias = "SMECTITE CLAY INDUSTRIAL MINERAL",
                    RockType = "INDUSTRIAL MINERAL",
                    Category = "SOFT",
                    PWaveVelocity = new Range { Min = 1200, Max = 2600, Typical = 1900 },
                    SWaveVelocity = new Range { Min = 450, Max = 1400, Typical = 925 },
                    Density = new Range { Min = 1600, Max = 2300, Typical = 1950 },
                    StaticTensile = new Range { Min = 0.4, Max = 2.5, Typical = 1.4 },
                    StaticCompressive = new Range { Min = 5, Max = 35, Typical = 20 },
                    DynamicTensile = new Range { Min = 0.8, Max = 4.0, Typical = 2.4 },
                    DynamicCompressive = new Range { Min = 8, Max = 58, Typical = 33 },
                    KIntercept = new Range { Min = 270, Max = 330, Typical = 300 },
                    MSlope = new Range { Min = 1.40, Max = 1.60, Typical = 1.50 }
                },
                new RockPropertyData
                {
                    RockName = "CORUNDUM (INDUSTRIAL MINERAL)",
                    Alias = "AL2O3 INDUSTRIAL MINERAL",
                    RockType = "INDUSTRIAL MINERAL",
                    Category = "HARD",
                    PWaveVelocity = new Range { Min = 6200, Max = 8200, Typical = 7200 },
                    SWaveVelocity = new Range { Min = 3600, Max = 4800, Typical = 4200 },
                    Density = new Range { Min = 3900, Max = 4100, Typical = 4000 },
                    StaticTensile = new Range { Min = 10, Max = 26, Typical = 18 },
                    StaticCompressive = new Range { Min = 120, Max = 260, Typical = 190 },
                    DynamicTensile = new Range { Min = 16, Max = 42, Typical = 29 },
                    DynamicCompressive = new Range { Min = 198, Max = 429, Typical = 313 },
                    KIntercept = new Range { Min = 405, Max = 495, Typical = 450 },
                    MSlope = new Range { Min = 1.70, Max = 1.90, Typical = 1.80 }
                },
                new RockPropertyData
                {
                    RockName = "DIATOMITE (INDUSTRIAL MINERAL)",
                    Alias = "DIATOMACEOUS EARTH",
                    RockType = "INDUSTRIAL MINERAL",
                    Category = "SOFT",
                    PWaveVelocity = new Range { Min = 900, Max = 2200, Typical = 1550 },
                    SWaveVelocity = new Range { Min = 350, Max = 1100, Typical = 725 },
                    Density = new Range { Min = 900, Max = 1600, Typical = 1250 },
                    StaticTensile = new Range { Min = 0.2, Max = 1.8, Typical = 1.0 },
                    StaticCompressive = new Range { Min = 2, Max = 25, Typical = 13 },
                    DynamicTensile = new Range { Min = 0.5, Max = 3.0, Typical = 1.7 },
                    DynamicCompressive = new Range { Min = 3, Max = 41, Typical = 22 },
                    KIntercept = new Range { Min = 405, Max = 495, Typical = 450 },
                    MSlope = new Range { Min = 1.70, Max = 1.90, Typical = 1.80 }
                },
                new RockPropertyData
                {
                    RockName = "FELDSPAR (INDUSTRIAL MINERAL)",
                    Alias = "K/NA/CA ALUMINOSILICATE",
                    RockType = "INDUSTRIAL MINERAL",
                    Category = "MEDIUM",
                    PWaveVelocity = new Range { Min = 4400, Max = 6100, Typical = 5250 },
                    SWaveVelocity = new Range { Min = 2500, Max = 3500, Typical = 3000 },
                    Density = new Range { Min = 2500, Max = 2800, Typical = 2650 },
                    StaticTensile = new Range { Min = 4, Max = 14, Typical = 9 },
                    StaticCompressive = new Range { Min = 55, Max = 150, Typical = 102 },
                    DynamicTensile = new Range { Min = 7, Max = 23, Typical = 15 },
                    DynamicCompressive = new Range { Min = 90, Max = 248, Typical = 169 },
                    KIntercept = new Range { Min = 270, Max = 330, Typical = 300 },
                    MSlope = new Range { Min = 1.40, Max = 1.60, Typical = 1.50 }
                },
                new RockPropertyData
                {
                    RockName = "KAOLIN CLAY (INDUSTRIAL MINERAL)",
                    Alias = "KAOLINITE INDUSTRIAL MINERAL",
                    RockType = "INDUSTRIAL MINERAL",
                    Category = "SOFT",
                    PWaveVelocity = new Range { Min = 1100, Max = 2400, Typical = 1750 },
                    SWaveVelocity = new Range { Min = 400, Max = 1250, Typical = 825 },
                    Density = new Range { Min = 1500, Max = 2200, Typical = 1850 },
                    StaticTensile = new Range { Min = 0.3, Max = 2.0, Typical = 1.1 },
                    StaticCompressive = new Range { Min = 4, Max = 30, Typical = 17 },
                    DynamicTensile = new Range { Min = 0.6, Max = 3.2, Typical = 1.9 },
                    DynamicCompressive = new Range { Min = 6, Max = 49, Typical = 27 },
                    KIntercept = new Range { Min = 405, Max = 495, Typical = 450 },
                    MSlope = new Range { Min = 1.70, Max = 1.90, Typical = 1.80 }
                },
                new RockPropertyData
                {
                    RockName = "NICKEL LATERITE ORE",
                    Alias = "LIMONITE/GOETHITE NICKEL ORE",
                    RockType = "ORE",
                    Category = "MEDIUM",
                    PWaveVelocity = new Range { Min = 3000, Max = 5000, Typical = 4000 },
                    SWaveVelocity = new Range { Min = 1700, Max = 2900, Typical = 2300 },
                    Density = new Range { Min = 2400, Max = 3200, Typical = 2800 },
                    StaticTensile = new Range { Min = 2, Max = 9, Typical = 5 },
                    StaticCompressive = new Range { Min = 30, Max = 95, Typical = 62 },
                    DynamicTensile = new Range { Min = 4, Max = 15, Typical = 9 },
                    DynamicCompressive = new Range { Min = 52, Max = 157, Typical = 104 },
                    RMR = new Range { Min = 42, Max = 64, Typical = 53 },
                    RQD = new Range { Min = 45, Max = 72, Typical = 58 },
                    JRC = new Range { Min = 5, Max = 11, Typical = 8 },
                    KIntercept = new Range { Min = 405, Max = 495, Typical = 450 },
                    MSlope = new Range { Min = 1.70, Max = 1.90, Typical = 1.80 }
                },
                new RockPropertyData
                {
                    RockName = "NIOBIUM ORE (COLUMBITE)",
                    Alias = "(FE,MN)NB2O6 ORE",
                    RockType = "ORE",
                    Category = "HARD",
                    PWaveVelocity = new Range { Min = 5300, Max = 7000, Typical = 6150 },
                    SWaveVelocity = new Range { Min = 3000, Max = 4100, Typical = 3550 },
                    Density = new Range { Min = 5200, Max = 6400, Typical = 5800 },
                    StaticTensile = new Range { Min = 7, Max = 20, Typical = 13 },
                    StaticCompressive = new Range { Min = 95, Max = 205, Typical = 150 },
                    DynamicTensile = new Range { Min = 12, Max = 33, Typical = 22 },
                    DynamicCompressive = new Range { Min = 157, Max = 338, Typical = 247 },
                    KIntercept = new Range { Min = 405, Max = 495, Typical = 450 },
                    MSlope = new Range { Min = 1.40, Max = 1.60, Typical = 1.50 }
                },
                new RockPropertyData
                {
                    RockName = "PALLADIUM ORE",
                    Alias = "PD-BEARING SULFIDE ORE",
                    RockType = "ORE",
                    Category = "HARD",
                    PWaveVelocity = new Range { Min = 5000, Max = 6800, Typical = 5900 },
                    SWaveVelocity = new Range { Min = 2800, Max = 3900, Typical = 3350 },
                    Density = new Range { Min = 4300, Max = 5600, Typical = 4950 },
                    StaticTensile = new Range { Min = 6, Max = 18, Typical = 12 },
                    StaticCompressive = new Range { Min = 85, Max = 190, Typical = 137 },
                    DynamicTensile = new Range { Min = 10, Max = 30, Typical = 20 },
                    DynamicCompressive = new Range { Min = 140, Max = 313, Typical = 226 },
                    KIntercept = new Range { Min = 405, Max = 495, Typical = 450 },
                    MSlope = new Range { Min = 1.70, Max = 1.90, Typical = 1.80 }
                }
            };

            // Fill in missing geological properties with AI-generated defaults
            FillMissingGeologicalProperties();

            // Normalize attenuation constants for every entry to validated low/medium/high ranges.
            NormalizeSeismicAttenuationRanges();
        }

        /// <summary>
        /// Fills in missing RMR, RQD, JRC, K, and m values based on rock category
        /// </summary>
        private void FillMissingGeologicalProperties()
        {
            foreach (var rock in RockProperties)
            {
                // Fill RMR if missing
                if (rock.RMR == null)
                {
                    rock.RMR = GetDefaultRMRRange(rock.Category);
                }

                // Fill RQD if missing
                if (rock.RQD == null)
                {
                    rock.RQD = GetDefaultRQDRange(rock.Category);
                }

                // Fill JRC if missing
                if (rock.JRC == null)
                {
                    rock.JRC = GetDefaultJRCRange(rock.Category);
                }

                // Fill K intercept if missing
                if (rock.KIntercept == null)
                {
                    rock.KIntercept = GetDefaultKInterceptRange(rock.Category, rock.RockType);
                }

                // Fill m slope if missing
                if (rock.MSlope == null)
                {
                    rock.MSlope = GetDefaultMSlopeRange(rock.Category, rock.RockType);
                }
            }
        }

        private void NormalizeSeismicAttenuationRanges()
        {
            foreach (var rock in RockProperties)
            {
                Range defaultKRange = GetDefaultKInterceptRange(rock?.Category, rock?.RockType);
                Range defaultMRange = GetDefaultMSlopeRange(rock?.Category, rock?.RockType);

                rock.KIntercept = NormalizeRange(rock.KIntercept, defaultKRange, 100d, 1000d);
                rock.MSlope = NormalizeRange(rock.MSlope, defaultMRange, 1.0d, 2.5d);
            }
        }

        private static Range NormalizeRange(Range candidate, Range fallback, double minBound, double maxBound)
        {
            Range baseRange = fallback ?? new Range { Min = minBound, Max = maxBound, Typical = (minBound + maxBound) / 2d };
            if (candidate == null)
                return new Range { Min = baseRange.Min, Max = baseRange.Max, Typical = baseRange.Typical };

            double min = candidate.Min;
            double max = candidate.Max;
            double typical = candidate.Typical;

            bool valid = double.IsFinite(min) && double.IsFinite(max) && double.IsFinite(typical)
                && min >= minBound && max <= maxBound && typical >= minBound && typical <= maxBound
                && min <= typical && typical <= max;

            if (!valid)
                return new Range { Min = baseRange.Min, Max = baseRange.Max, Typical = baseRange.Typical };

            if (!AreClose(min, baseRange.Min) || !AreClose(max, baseRange.Max) || !AreClose(typical, baseRange.Typical))
                return new Range { Min = baseRange.Min, Max = baseRange.Max, Typical = baseRange.Typical };

            return candidate;
        }

        private static bool AreClose(double left, double right)
        {
            return Math.Abs(left - right) <= 0.0001d;
        }

        /// <summary>
        /// Get default RMR range based on rock category
        /// </summary>
        private Range GetDefaultRMRRange(string category)
        {
            switch (category?.ToUpper())
            {
                case "HARD":
                    return new Range { Min = 65, Max = 85, Typical = 75 }; // Good rock quality
                case "MEDIUM":
                    return new Range { Min = 45, Max = 65, Typical = 55 }; // Fair rock quality
                case "SOFT":
                    return new Range { Min = 25, Max = 45, Typical = 35 }; // Poor rock quality
                default:
                    return new Range { Min = 40, Max = 60, Typical = 50 }; // Average
            }
        }

        /// <summary>
        /// Get default RQD range based on rock category
        /// </summary>
        private Range GetDefaultRQDRange(string category)
        {
            switch (category?.ToUpper())
            {
                case "HARD":
                    return new Range { Min = 75, Max = 95, Typical = 85 }; // Excellent quality
                case "MEDIUM":
                    return new Range { Min = 50, Max = 75, Typical = 62 }; // Good quality
                case "SOFT":
                    return new Range { Min = 25, Max = 50, Typical = 38 }; // Fair quality
                default:
                    return new Range { Min = 50, Max = 75, Typical = 60 }; // Average
            }
        }

        /// <summary>
        /// Get default JRC range based on rock category
        /// </summary>
        private Range GetDefaultJRCRange(string category)
        {
            switch (category?.ToUpper())
            {
                case "HARD":
                    return new Range { Min = 8, Max = 14, Typical = 11 }; // Rough, undulating joints
                case "MEDIUM":
                    return new Range { Min = 6, Max = 12, Typical = 9 }; // Smooth, undulating joints
                case "SOFT":
                    return new Range { Min = 4, Max = 10, Typical = 7 }; // Smooth, nearly planar joints
                default:
                    return new Range { Min = 6, Max = 12, Typical = 9 }; // Average
            }
        }

        /// <summary>
        /// Get default K intercept range based on rock category and type
        /// K represents the site constant for seismic attenuation (PPV = K * SD^-m)
        /// Values based on blasting engineering literature
        /// </summary>
        private Range GetDefaultKInterceptRange(string category, string rockType)
        {
            // Base values depend on rock competency
            switch (category?.ToUpper())
            {
                case "HARD":
                    // Hard, competent rock - higher K values (better wave transmission)
                    if (rockType?.ToUpper() == "IGNEOUS")
                        return new Range { Min = 300, Max = 500, Typical = 400 }; // Crystalline igneous
                    else if (rockType?.ToUpper() == "METAMORPHIC")
                        return new Range { Min = 280, Max = 480, Typical = 380 }; // Metamorphic
                    else if (rockType?.ToUpper() == "ORE")
                        return new Range { Min = 320, Max = 550, Typical = 435 }; // Dense ores
                    else
                        return new Range { Min = 250, Max = 450, Typical = 350 }; // Hard sedimentary

                case "MEDIUM":
                    // Medium rock - moderate K values
                    if (rockType?.ToUpper() == "IGNEOUS")
                        return new Range { Min = 200, Max = 350, Typical = 275 };
                    else if (rockType?.ToUpper() == "METAMORPHIC")
                        return new Range { Min = 180, Max = 330, Typical = 255 };
                    else if (rockType?.ToUpper() == "ORE")
                        return new Range { Min = 210, Max = 380, Typical = 295 };
                    else
                        return new Range { Min = 150, Max = 300, Typical = 225 }; // Medium sedimentary

                case "SOFT":
                    // Soft, weathered rock - lower K values (poor wave transmission)
                    if (rockType?.ToUpper() == "IGNEOUS")
                        return new Range { Min = 100, Max = 200, Typical = 150 };
                    else if (rockType?.ToUpper() == "METAMORPHIC")
                        return new Range { Min = 90, Max = 180, Typical = 135 };
                    else if (rockType?.ToUpper() == "ORE")
                        return new Range { Min = 80, Max = 150, Typical = 115 };
                    else
                        return new Range { Min = 70, Max = 150, Typical = 110 }; // Soft sedimentary

                default:
                    return new Range { Min = 150, Max = 350, Typical = 250 }; // Average
            }
        }

        /// <summary>
        /// Get default m slope range based on rock category and type
        /// m represents the attenuation exponent (PPV = K * SD^-m)
        /// Higher m = faster attenuation, typically 1.0-2.0
        /// Values based on blasting engineering literature
        /// </summary>
        private Range GetDefaultMSlopeRange(string category, string rockType)
        {
            // Attenuation exponent depends on rock properties
            switch (category?.ToUpper())
            {
                case "HARD":
                    // Hard rock - lower m (slower attenuation, waves travel farther)
                    if (rockType?.ToUpper() == "IGNEOUS")
                        return new Range { Min = 1.3, Max = 1.7, Typical = 1.5 }; // Crystalline, low attenuation
                    else if (rockType?.ToUpper() == "METAMORPHIC")
                        return new Range { Min = 1.35, Max = 1.75, Typical = 1.55 }; // Slightly more attenuation
                    else if (rockType?.ToUpper() == "ORE")
                        return new Range { Min = 1.3, Max = 1.65, Typical = 1.48 }; // Dense, low attenuation
                    else
                        return new Range { Min = 1.4, Max = 1.8, Typical = 1.6 }; // Hard sedimentary

                case "MEDIUM":
                    // Medium rock - moderate m (moderate attenuation)
                    if (rockType?.ToUpper() == "IGNEOUS")
                        return new Range { Min = 1.5, Max = 1.9, Typical = 1.7 };
                    else if (rockType?.ToUpper() == "METAMORPHIC")
                        return new Range { Min = 1.55, Max = 1.95, Typical = 1.75 };
                    else if (rockType?.ToUpper() == "ORE")
                        return new Range { Min = 1.5, Max = 1.85, Typical = 1.68 };
                    else
                        return new Range { Min = 1.6, Max = 2.0, Typical = 1.8 }; // Medium sedimentary

                case "SOFT":
                    // Soft rock - higher m (faster attenuation, waves die quickly)
                    if (rockType?.ToUpper() == "IGNEOUS")
                        return new Range { Min = 1.7, Max = 2.1, Typical = 1.9 };
                    else if (rockType?.ToUpper() == "METAMORPHIC")
                        return new Range { Min = 1.75, Max = 2.15, Typical = 1.95 };
                    else if (rockType?.ToUpper() == "ORE")
                        return new Range { Min = 1.8, Max = 2.2, Typical = 2.0 };
                    else
                        return new Range { Min = 1.8, Max = 2.3, Typical = 2.05 }; // Soft sedimentary

                default:
                    return new Range { Min = 1.5, Max = 1.9, Typical = 1.7 }; // Average
            }
        }

        public List<string> GetRockTypes()
        {
            return RockProperties
                .Select(r => RockNameSanitizer.SanitizeRockOrMineralText(r.RockType))
                .Where(type => !string.IsNullOrWhiteSpace(type))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(type => type, StringComparer.OrdinalIgnoreCase)
                .ToList();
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
            if (string.IsNullOrWhiteSpace(rockName))
                return null;

            string lookupName = rockName.Trim();
            RockPropertyData exactMatch = RockProperties.FirstOrDefault(r =>
                string.Equals(r.RockName?.Trim(), lookupName, StringComparison.OrdinalIgnoreCase));
            if (exactMatch != null)
                return exactMatch;

            string baseLookupName = GetBaseRockName(lookupName);
            return RockProperties.FirstOrDefault(r =>
                string.Equals(GetBaseRockName(r.RockName), baseLookupName, StringComparison.OrdinalIgnoreCase));
        }

        public void UpsertRockProperty(RockPropertyData rock)
        {
            if (rock == null || string.IsNullOrWhiteSpace(rock.RockName))
                return;

            string normalizedName = RockNameSanitizer.SanitizeRockOrMineralText(rock.RockName);
            if (string.IsNullOrWhiteSpace(normalizedName))
                return;

            rock.RockName = normalizedName.Trim();

            string normalizedType = RockNameSanitizer.SanitizeRockOrMineralText(rock.RockType);
            rock.RockType = string.IsNullOrWhiteSpace(normalizedType)
                ? rock.RockType
                : normalizedType.Trim();

            int existingIndex = RockProperties.FindIndex(existing =>
                string.Equals(existing?.RockName?.Trim(), rock.RockName, StringComparison.OrdinalIgnoreCase));

            if (existingIndex >= 0)
            {
                RockProperties[existingIndex] = rock;
            }
            else
            {
                RockProperties.Add(rock);
            }
        }

        private static string GetBaseRockName(string rockName)
        {
            if (string.IsNullOrWhiteSpace(rockName))
                return string.Empty;

            string trimmed = rockName.Trim();
            int qualifierStart = trimmed.IndexOf(" (", StringComparison.Ordinal);
            if (qualifierStart > 0 && trimmed.EndsWith(")", StringComparison.Ordinal))
                return trimmed.Substring(0, qualifierStart).Trim();

            return trimmed;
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

        // Geological and structural properties
        public Range RMR { get; set; }  // Rock Mass Rating (0-100)
        public Range RQD { get; set; }  // Rock Quality Designation (0-100%)
        public Range JRC { get; set; }  // Joint Roughness Coefficient (0-20)

        // Seismic attenuation constants
        public Range KIntercept { get; set; }  // K - Site constant/intercept for attenuation
        public Range MSlope { get; set; }      // m - Attenuation exponent/slope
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
