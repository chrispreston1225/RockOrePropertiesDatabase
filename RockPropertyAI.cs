using System;
using System.Collections.Generic;
using System.Linq;

namespace RockOrePropertiesDatabase
{
    /// <summary>
    /// AI-powered recommendation engine for rock and ore geomechanical properties
    /// Based on extensive rock mechanics literature and empirical correlations
    /// </summary>
    public static class RockPropertyAI
    {
        #region RMR (Rock Mass Rating) Recommendations

        /// <summary>
        /// Recommends RMR value based on rock/ore type with detailed reasoning
        /// </summary>
        public static (double value, string reasoning) RecommendRMR(string rockName, string rockType, string alias)
        {
            // Normalize inputs
            string normalizedName = (rockName ?? "").ToLower().Trim();
            string normalizedType = (rockType ?? "").ToLower().Trim();
            string normalizedAlias = (alias ?? "").ToLower().Trim();
            string combined = $"{normalizedName} {normalizedType} {normalizedAlias}";

            // Igneous rocks - typically high RMR
            if (IsIgneousRock(combined))
            {
                if (combined.Contains("granite") || combined.Contains("gabbro") || combined.Contains("diorite"))
                    return (75, "Massive igneous intrusive rock: typically excellent quality (RMR 65-85). Granite/gabbro/diorite are hard, crystalline, with good interlocking structure.");

                if (combined.Contains("basalt") || combined.Contains("andesite"))
                    return (70, "Volcanic extrusive rock: generally good to excellent quality (RMR 60-80). Basalt/andesite are dense and strong but may have cooling joints.");

                if (combined.Contains("rhyolite") || combined.Contains("dacite"))
                    return (65, "Felsic volcanic rock: good quality (RMR 55-75). May contain flow banding or vesicles reducing mass quality.");

                if (combined.Contains("tuff") || combined.Contains("volcanic breccia"))
                    return (45, "Pyroclastic rock: fair quality (RMR 35-55). Variable cementation and porosity reduce mass strength.");

                return (70, "Igneous rock: typically good to excellent quality (RMR 60-80). Hard, crystalline structure with moderate jointing.");
            }

            // Metamorphic rocks - variable RMR based on foliation
            if (IsMetamorphicRock(combined))
            {
                if (combined.Contains("quartzite"))
                    return (80, "High-grade metamorphic quartzite: excellent quality (RMR 70-90). Highly indurated, strong interlocking quartz grains.");

                if (combined.Contains("gneiss"))
                    return (70, "Foliated metamorphic gneiss: good quality (RMR 60-80). Strong but foliation planes may create weakness.");

                if (combined.Contains("marble"))
                    return (65, "Metamorphosed carbonate: good quality (RMR 55-75). Crystalline structure but may have dissolution features.");

                if (combined.Contains("schist") || combined.Contains("slate"))
                    return (50, "Strongly foliated rock: fair quality (RMR 40-60). Pronounced foliation creates planes of weakness.");

                if (combined.Contains("phyllite"))
                    return (45, "Fine-grained foliated rock: fair quality (RMR 35-55). Weak foliation and cleavage planes.");

                return (65, "Metamorphic rock: good quality (RMR 55-75). Foliation and schistosity may create directional weakness.");
            }

            // Sedimentary rocks - typically lower RMR
            if (IsSedimentaryRock(combined))
            {
                if (combined.Contains("limestone") || combined.Contains("dolomite"))
                    return (60, "Carbonate sedimentary rock: fair to good quality (RMR 50-70). May have bedding, joints, and dissolution features.");

                if (combined.Contains("sandstone"))
                {
                    if (combined.Contains("quartzite") || combined.Contains("siliceous"))
                        return (70, "Well-cemented sandstone: good quality (RMR 60-80). Strong quartz cementation provides high strength.");
                    return (55, "Sandstone: fair to good quality (RMR 45-65). Bedding planes and variable cementation affect mass quality.");
                }

                if (combined.Contains("shale") || combined.Contains("mudstone") || combined.Contains("claystone"))
                    return (35, "Fine-grained sedimentary rock: poor to fair quality (RMR 25-45). Weak, fissile, susceptible to weathering.");

                if (combined.Contains("conglomerate") || combined.Contains("breccia"))
                    return (50, "Clastic rock: fair quality (RMR 40-60). Matrix strength controls mass behavior.");

                return (55, "Sedimentary rock: fair to good quality (RMR 45-65). Bedding, joints, and variable cementation reduce mass strength.");
            }

            // Ore bodies and mineralized zones
            if (IsOreBody(combined))
            {
                if (combined.Contains("iron ore") || combined.Contains("hematite") || combined.Contains("magnetite"))
                    return (70, "Iron ore deposit: good quality (RMR 60-80). Dense, hard mineralization with good mass integrity.");

                if (combined.Contains("copper") || combined.Contains("chalcopyrite") || combined.Contains("bornite"))
                    return (60, "Copper ore deposit: fair to good quality (RMR 50-70). Variable alteration and fracturing in mineralized zones.");

                if (combined.Contains("gold") || combined.Contains("silver"))
                    return (55, "Precious metal deposit: fair quality (RMR 45-65). Often associated with fracturing, alteration, and hydrothermal zones.");

                if (combined.Contains("zinc") || combined.Contains("lead") || combined.Contains("sphalerite") || combined.Contains("galena"))
                    return (50, "Base metal sulphide deposit: fair quality (RMR 40-60). Replacement and vein-hosted deposits often heavily fractured.");

                if (combined.Contains("coal"))
                    return (30, "Coal seam: poor quality (RMR 20-40). Weak, cleated, and susceptible to stress-induced failure.");

                if (combined.Contains("bauxite") || combined.Contains("laterite"))
                    return (40, "Weathered ore deposit: poor to fair quality (RMR 30-50). Highly weathered and porous material.");

                return (55, "Mineralized rock: fair to good quality (RMR 45-65). Alteration and fracturing typical in ore zones.");
            }

            // Default for unknown rock types
            return (60, "Generic rock mass: assumed fair to good quality (RMR 50-70). Detailed site investigation recommended for accurate rating.");
        }

        #endregion

        #region RQD (Rock Quality Designation) Recommendations

        /// <summary>
        /// Recommends RQD value based on rock/ore type with detailed reasoning
        /// </summary>
        public static (double value, string reasoning) RecommendRQD(string rockName, string rockType, string alias)
        {
            // Normalize inputs
            string normalizedName = (rockName ?? "").ToLower().Trim();
            string normalizedType = (rockType ?? "").ToLower().Trim();
            string normalizedAlias = (alias ?? "").ToLower().Trim();
            string combined = $"{normalizedName} {normalizedType} {normalizedAlias}";

            // Igneous rocks - typically high RQD
            if (IsIgneousRock(combined))
            {
                if (combined.Contains("granite") || combined.Contains("gabbro") || combined.Contains("diorite"))
                    return (85, "Massive intrusive igneous: excellent RQD (75-95%). Widely-spaced joints, intact core lengths >10cm in 90% of core run.");

                if (combined.Contains("basalt") || combined.Contains("andesite"))
                    return (80, "Volcanic extrusive: very good RQD (70-90%). Cooling joints present but core generally intact.");

                if (combined.Contains("rhyolite") || combined.Contains("dacite"))
                    return (75, "Felsic volcanic: good to very good RQD (65-85%). Flow banding may reduce intact core lengths.");

                if (combined.Contains("tuff") || combined.Contains("volcanic breccia"))
                    return (50, "Pyroclastic: fair RQD (40-60%). Variable cementation, frequent fractures, limited intact core.");

                return (80, "Igneous rock: very good RQD (70-90%). Typically massive with widely-spaced discontinuities.");
            }

            // Metamorphic rocks - variable based on foliation
            if (IsMetamorphicRock(combined))
            {
                if (combined.Contains("quartzite"))
                    return (90, "Quartzite: excellent RQD (80-100%). Highly indurated, minimal fracturing, long intact core pieces.");

                if (combined.Contains("gneiss"))
                    return (75, "Gneiss: good to very good RQD (65-85%). Foliation may break core along planes but generally competent.");

                if (combined.Contains("marble"))
                    return (70, "Marble: good RQD (60-80%). Crystalline but may fracture along grain boundaries or dissolution planes.");

                if (combined.Contains("schist") || combined.Contains("slate"))
                    return (55, "Foliated metamorphic: fair RQD (45-65%). Core breaks along foliation, limited intact lengths.");

                if (combined.Contains("phyllite"))
                    return (50, "Phyllite: fair RQD (40-60%). Weak foliation causes frequent core breaks.");

                return (70, "Metamorphic rock: good RQD (60-80%). Foliation and schistosity reduce intact core recovery.");
            }

            // Sedimentary rocks - typically lower RQD
            if (IsSedimentaryRock(combined))
            {
                if (combined.Contains("limestone") || combined.Contains("dolomite"))
                    return (65, "Carbonate sedimentary: fair to good RQD (55-75%). Bedding and joints reduce intact core, dissolution features possible.");

                if (combined.Contains("sandstone"))
                {
                    if (combined.Contains("quartzite") || combined.Contains("siliceous"))
                        return (75, "Well-cemented sandstone: good to very good RQD (65-85%). Strong cementation provides intact core.");
                    return (60, "Sandstone: fair to good RQD (50-70%). Bedding planes and cementation control core quality.");
                }

                if (combined.Contains("shale") || combined.Contains("mudstone") || combined.Contains("claystone"))
                    return (40, "Fine-grained sedimentary: poor RQD (30-50%). Fissile, core breaks along bedding and laminations.");

                if (combined.Contains("conglomerate") || combined.Contains("breccia"))
                    return (55, "Clastic rock: fair RQD (45-65%). Clast boundaries and matrix control core integrity.");

                return (60, "Sedimentary rock: fair to good RQD (50-70%). Bedding, joints, and layering reduce intact core recovery.");
            }

            // Ore bodies and mineralized zones
            if (IsOreBody(combined))
            {
                if (combined.Contains("iron ore") || combined.Contains("hematite") || combined.Contains("magnetite"))
                    return (75, "Iron ore: good to very good RQD (65-85%). Dense mineralization generally provides good core recovery.");

                if (combined.Contains("copper") || combined.Contains("chalcopyrite") || combined.Contains("bornite"))
                    return (65, "Copper ore: fair to good RQD (55-75%). Alteration and stockwork fracturing reduce core quality.");

                if (combined.Contains("gold") || combined.Contains("silver"))
                    return (60, "Precious metal deposit: fair to good RQD (50-70%). Fracturing and hydrothermal alteration zones affect core integrity.");

                if (combined.Contains("zinc") || combined.Contains("lead") || combined.Contains("sphalerite") || combined.Contains("galena"))
                    return (55, "Base metal sulphide: fair RQD (45-65%). Fracture-controlled mineralization, frequent core breaks.");

                if (combined.Contains("coal"))
                    return (35, "Coal seam: poor RQD (25-45%). Cleats and weak bedding cause extensive core loss and breakage.");

                if (combined.Contains("bauxite") || combined.Contains("laterite"))
                    return (45, "Weathered ore: poor to fair RQD (35-55%). Weathering severely reduces core integrity.");

                return (60, "Mineralized rock: fair to good RQD (50-70%). Fracturing and alteration typical in ore zones reduce core quality.");
            }

            // Default for unknown rock types
            return (65, "Generic rock mass: assumed fair to good RQD (55-75%). Core logging recommended for site-specific values.");
        }

        #endregion

        #region JRC (Joint Roughness Coefficient) Recommendations

        /// <summary>
        /// Recommends JRC value based on rock/ore type with detailed reasoning
        /// </summary>
        public static (double value, string reasoning) RecommendJRC(string rockName, string rockType, string alias)
        {
            // Normalize inputs
            string normalizedName = (rockName ?? "").ToLower().Trim();
            string normalizedType = (rockType ?? "").ToLower().Trim();
            string normalizedAlias = (alias ?? "").ToLower().Trim();
            string combined = $"{normalizedName} {normalizedType} {normalizedAlias}";

            // Igneous rocks - variable JRC based on joint formation
            if (IsIgneousRock(combined))
            {
                if (combined.Contains("granite") || combined.Contains("gabbro") || combined.Contains("diorite"))
                    return (12, "Intrusive igneous joints: moderately rough (JRC 10-14). Cooling joints with stepped profiles, slightly weathered surfaces.");

                if (combined.Contains("basalt") || combined.Contains("andesite"))
                    return (10, "Volcanic extrusive joints: smooth to moderately rough (JRC 8-12). Columnar cooling joints, planar to slightly undulating.");

                if (combined.Contains("rhyolite") || combined.Contains("dacite"))
                    return (8, "Felsic volcanic joints: smooth to slightly rough (JRC 6-10). Flow banding creates smooth surfaces.");

                if (combined.Contains("tuff") || combined.Contains("volcanic breccia"))
                    return (6, "Pyroclastic joints: smooth (JRC 4-8). Weak material, joints often clay-filled and smooth.");

                return (10, "Igneous joints: smooth to moderately rough (JRC 8-12). Cooling and tectonic joints with moderate roughness.");
            }

            // Metamorphic rocks - JRC controlled by foliation
            if (IsMetamorphicRock(combined))
            {
                if (combined.Contains("quartzite"))
                    return (14, "Quartzite joints: rough to very rough (JRC 12-16). Irregular tensile fractures, high roughness coefficient.");

                if (combined.Contains("gneiss"))
                    return (8, "Gneiss joints: smooth to moderately rough (JRC 6-10). Foliation planes smooth, cross-joints moderately rough.");

                if (combined.Contains("marble"))
                    return (6, "Marble joints: smooth (JRC 4-8). Dissolution and recrystallization create smooth surfaces.");

                if (combined.Contains("schist") || combined.Contains("slate"))
                    return (4, "Foliated metamorphic joints: very smooth (JRC 2-6). Foliation planes are planar and smooth.");

                if (combined.Contains("phyllite"))
                    return (3, "Phyllite joints: very smooth (JRC 1-5). Micaceous surfaces create extremely smooth, low-friction planes.");

                return (8, "Metamorphic joints: smooth to moderately rough (JRC 6-10). Foliation controls joint roughness.");
            }

            // Sedimentary rocks - typically smooth bedding planes
            if (IsSedimentaryRock(combined))
            {
                if (combined.Contains("limestone") || combined.Contains("dolomite"))
                    return (7, "Carbonate bedding/joints: smooth to slightly rough (JRC 5-9). Bedding smooth, joints may be rough or dissolved.");

                if (combined.Contains("sandstone"))
                {
                    if (combined.Contains("quartzite") || combined.Contains("siliceous"))
                        return (12, "Well-cemented sandstone joints: moderately rough to rough (JRC 10-14). Tensile fractures through grains.");
                    return (8, "Sandstone bedding/joints: smooth to moderately rough (JRC 6-10). Bedding smooth, joints moderately rough.");
                }

                if (combined.Contains("shale") || combined.Contains("mudstone") || combined.Contains("claystone"))
                    return (2, "Fine-grained sedimentary bedding: very smooth (JRC 0-4). Bedding planes are planar and slickensided.");

                if (combined.Contains("conglomerate") || combined.Contains("breccia"))
                    return (10, "Clastic rock joints: smooth to moderately rough (JRC 8-12). Roughness depends on matrix vs. clast fracture.");

                return (7, "Sedimentary bedding/joints: smooth to slightly rough (JRC 5-9). Bedding planes smooth, joints variable.");
            }

            // Ore bodies and mineralized zones
            if (IsOreBody(combined))
            {
                if (combined.Contains("iron ore") || combined.Contains("hematite") || combined.Contains("magnetite"))
                    return (10, "Iron ore joints: smooth to moderately rough (JRC 8-12). Fractures through dense ore, moderate roughness.");

                if (combined.Contains("copper") || combined.Contains("chalcopyrite") || combined.Contains("bornite"))
                    return (8, "Copper ore joints: smooth to moderately rough (JRC 6-10). Alteration may smooth surfaces, vein-controlled fractures.");

                if (combined.Contains("gold") || combined.Contains("silver"))
                    return (12, "Precious metal deposit joints: moderately rough to rough (JRC 10-14). Hydrothermal veins create irregular surfaces.");

                if (combined.Contains("zinc") || combined.Contains("lead") || combined.Contains("sphalerite") || combined.Contains("galena"))
                    return (9, "Base metal sulphide joints: smooth to moderately rough (JRC 7-11). Replacement textures, moderate roughness.");

                if (combined.Contains("coal"))
                    return (3, "Coal cleat surfaces: very smooth (JRC 1-5). Cleats are smooth, planar, often polished.");

                if (combined.Contains("bauxite") || combined.Contains("laterite"))
                    return (6, "Weathered ore joints: smooth (JRC 4-8). Weathering smooths surfaces, clay infilling reduces roughness.");

                return (8, "Mineralized joints: smooth to moderately rough (JRC 6-10). Alteration and fracturing control roughness.");
            }

            // Default for unknown rock types
            return (8, "Generic joints: smooth to moderately rough (JRC 6-10). Site-specific joint profiling recommended.");
        }

        #endregion

        #region Rock Type Classification Helpers

        private static bool IsIgneousRock(string combined)
        {
            string[] igneousKeywords = {
                "granite", "basalt", "andesite", "rhyolite", "gabbro", "diorite", "dacite",
                "tuff", "volcanic", "intrusive", "extrusive", "igneous", "magmatic",
                "plutonic", "porphyry", "diabase", "dolerite", "syenite", "monzonite",
                "peridotite", "dunite", "pyroxenite", "obsidian", "pumice", "scoria"
            };
            return igneousKeywords.Any(k => combined.Contains(k));
        }

        private static bool IsMetamorphicRock(string combined)
        {
            string[] metamorphicKeywords = {
                "gneiss", "schist", "slate", "phyllite", "quartzite", "marble",
                "metamorphic", "amphibolite", "hornfels", "migmatite", "serpentinite",
                "eclogite", "blueschist", "greenschist", "granulite"
            };
            return metamorphicKeywords.Any(k => combined.Contains(k));
        }

        private static bool IsSedimentaryRock(string combined)
        {
            string[] sedimentaryKeywords = {
                "sandstone", "limestone", "shale", "mudstone", "siltstone", "conglomerate",
                "breccia", "dolomite", "chalk", "sedimentary", "claystone", "greywacke",
                "arkose", "marl", "evaporite", "gypsum", "halite", "coal"
            };
            return sedimentaryKeywords.Any(k => combined.Contains(k));
        }

        private static bool IsOreBody(string combined)
        {
            string[] oreKeywords = {
                "ore", "iron", "copper", "gold", "silver", "zinc", "lead", "nickel",
                "hematite", "magnetite", "chalcopyrite", "bornite", "sphalerite", "galena",
                "pyrite", "mineral", "bauxite", "laterite", "coal", "uranium", "molybdenum",
                "tin", "tungsten", "chromite", "platinum", "palladium"
            };
            return oreKeywords.Any(k => combined.Contains(k));
        }

        #endregion
    }
}
