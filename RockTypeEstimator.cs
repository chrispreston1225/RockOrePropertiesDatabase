using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace RockOrePropertiesDatabase
{
    /// <summary>
    /// Provides intelligent estimation of RMR, RQD, and JRC values based on rock/ore name and condition
    /// </summary>
    public class RockTypeEstimator
    {
        // Rock type definitions with typical RMR ranges
        private static readonly Dictionary<string, RockTypeInfo> RockTypes = new Dictionary<string, RockTypeInfo>(StringComparer.OrdinalIgnoreCase)
        {
            // Igneous Rocks
            { "granite", new RockTypeInfo("Granite", 80, 100, "Hard, crystalline igneous rock") },
            { "basalt", new RockTypeInfo("Basalt", 75, 95, "Fine-grained volcanic rock") },
            { "diorite", new RockTypeInfo("Diorite", 75, 90, "Intrusive igneous rock") },
            { "gabbro", new RockTypeInfo("Gabbro", 75, 90, "Coarse-grained igneous rock") },
            { "rhyolite", new RockTypeInfo("Rhyolite", 70, 85, "Fine-grained volcanic rock") },
            { "andesite", new RockTypeInfo("Andesite", 70, 85, "Intermediate volcanic rock") },

            // Metamorphic Rocks
            { "gneiss", new RockTypeInfo("Gneiss", 70, 90, "Banded metamorphic rock") },
            { "schist", new RockTypeInfo("Schist", 50, 70, "Foliated metamorphic rock") },
            { "slate", new RockTypeInfo("Slate", 60, 80, "Fine-grained metamorphic rock") },
            { "marble", new RockTypeInfo("Marble", 60, 85, "Metamorphosed limestone") },
            { "quartzite", new RockTypeInfo("Quartzite", 75, 95, "Metamorphosed sandstone") },

            // Sedimentary Rocks
            { "limestone", new RockTypeInfo("Limestone", 60, 85, "Carbonate sedimentary rock") },
            { "sandstone", new RockTypeInfo("Sandstone", 50, 75, "Clastic sedimentary rock") },
            { "shale", new RockTypeInfo("Shale", 30, 50, "Fine-grained sedimentary rock") },
            { "mudstone", new RockTypeInfo("Mudstone", 25, 45, "Fine-grained sedimentary rock") },
            { "conglomerate", new RockTypeInfo("Conglomerate", 55, 75, "Coarse-grained sedimentary rock") },
            { "dolomite", new RockTypeInfo("Dolomite", 65, 85, "Carbonate sedimentary rock") },

            // Ore Types
            { "iron ore", new RockTypeInfo("Iron Ore", 60, 80, "Iron-bearing rock") },
            { "hematite", new RockTypeInfo("Hematite", 65, 85, "Iron oxide ore") },
            { "magnetite", new RockTypeInfo("Magnetite", 70, 85, "Magnetic iron ore") },
            { "coal", new RockTypeInfo("Coal", 20, 40, "Organic sedimentary rock") },
            { "bauxite", new RockTypeInfo("Bauxite", 40, 60, "Aluminum ore") },
        };

        // Weathering condition modifiers
        private static readonly Dictionary<string, WeatheringCondition> WeatheringConditions = new Dictionary<string, WeatheringCondition>(StringComparer.OrdinalIgnoreCase)
        {
            { "fresh", new WeatheringCondition("Fresh", 0, 1.0) },
            { "unweathered", new WeatheringCondition("Unweathered", 0, 1.0) },
            { "slightly weathered", new WeatheringCondition("Slightly Weathered", -15, 0.85) },
            { "slightly", new WeatheringCondition("Slightly Weathered", -15, 0.85) },
            { "moderately weathered", new WeatheringCondition("Moderately Weathered", -30, 0.65) },
            { "moderately", new WeatheringCondition("Moderately Weathered", -30, 0.65) },
            { "weathered", new WeatheringCondition("Weathered", -40, 0.50) },
            { "highly weathered", new WeatheringCondition("Highly Weathered", -50, 0.35) },
            { "highly", new WeatheringCondition("Highly Weathered", -50, 0.35) },
            { "completely weathered", new WeatheringCondition("Completely Weathered", -65, 0.20) },
            { "completely", new WeatheringCondition("Completely Weathered", -65, 0.20) },
            { "decomposed", new WeatheringCondition("Decomposed", -70, 0.15) },
        };

        // Structural condition modifiers
        private static readonly Dictionary<string, StructuralCondition> StructuralConditions = new Dictionary<string, StructuralCondition>(StringComparer.OrdinalIgnoreCase)
        {
            { "massive", new StructuralCondition("Massive", 10, 1.1) },
            { "blocky", new StructuralCondition("Blocky", 0, 1.0) },
            { "jointed", new StructuralCondition("Jointed", -10, 0.85) },
            { "fractured", new StructuralCondition("Fractured", -20, 0.70) },
            { "sheared", new StructuralCondition("Sheared", -25, 0.65) },
            { "crushed", new StructuralCondition("Crushed", -35, 0.50) },
            { "brecciated", new StructuralCondition("Brecciated", -30, 0.60) },
        };

        public RMREstimate EstimateFromRockName(string rockName)
        {
            if (string.IsNullOrWhiteSpace(rockName))
            {
                throw new ArgumentException("Rock name cannot be empty.", nameof(rockName));
            }

            rockName = rockName.Trim();

            // Parse rock name for type, weathering, and structural conditions
            RockTypeInfo rockTypeInfo = null;
            WeatheringCondition weathering = null;
            StructuralCondition structure = null;

            // Find rock type
            foreach (var kvp in RockTypes)
            {
                if (rockName.IndexOf(kvp.Key, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    rockTypeInfo = kvp.Value;
                    break;
                }
            }

            if (rockTypeInfo == null)
            {
                // Try fuzzy matching / AI-based similarity search
                var aiMatch = FindBestRockTypeMatch(rockName);
                if (aiMatch != null)
                {
                    rockTypeInfo = aiMatch;
                }
                else
                {
                    // Unknown rock type - use conservative default
                    rockTypeInfo = new RockTypeInfo("Unknown", 40, 60, "Unknown rock type - using conservative estimates");
                }
            }

            // Find weathering condition
            foreach (var kvp in WeatheringConditions.OrderByDescending(x => x.Key.Length))
            {
                if (rockName.IndexOf(kvp.Key, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    weathering = kvp.Value;
                    break;
                }
            }

            if (weathering == null)
            {
                // No weathering specified - assume fresh/unweathered
                weathering = new WeatheringCondition("Fresh (assumed)", 0, 1.0);
            }

            // Find structural condition
            foreach (var kvp in StructuralConditions.OrderByDescending(x => x.Key.Length))
            {
                if (rockName.IndexOf(kvp.Key, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    structure = kvp.Value;
                    break;
                }
            }

            // Calculate RMR
            int baseRMRMin = rockTypeInfo.RMRMin;
            int baseRMRMax = rockTypeInfo.RMRMax;

            // Apply weathering modifier
            int adjustedRMRMin = Math.Max(0, baseRMRMin + weathering.RMRAdjustment);
            int adjustedRMRMax = Math.Max(0, baseRMRMax + weathering.RMRAdjustment);

            // Apply structural condition if present
            if (structure != null)
            {
                adjustedRMRMin = Math.Max(0, adjustedRMRMin + structure.RMRAdjustment);
                adjustedRMRMax = Math.Max(0, adjustedRMRMax + structure.RMRAdjustment);
            }

            // Ensure min doesn't exceed max
            if (adjustedRMRMin > adjustedRMRMax)
            {
                adjustedRMRMin = adjustedRMRMax;
            }

            // Calculate most likely RMR (average)
            int mostLikelyRMR = (adjustedRMRMin + adjustedRMRMax) / 2;

            // Estimate RQD based on RMR using correlation
            var rqdEstimate = EstimateRQDFromRMR(mostLikelyRMR);

            // Estimate JRC based on RMR using correlation
            var jrcEstimate = EstimateJRCFromRMR(mostLikelyRMR);

            return new RMREstimate
            {
                RockType = rockTypeInfo.Name,
                RockDescription = rockTypeInfo.Description,
                WeatheringCondition = weathering.Name,
                StructuralCondition = structure?.Name ?? "Not specified",
                RMRMin = adjustedRMRMin,
                RMRMax = adjustedRMRMax,
                MostLikelyRMR = mostLikelyRMR,
                RQDMin = rqdEstimate.Item1,
                RQDMax = rqdEstimate.Item2,
                MostLikelyRQD = rqdEstimate.Item3,
                JRCMin = jrcEstimate.Item1,
                JRCMax = jrcEstimate.Item2,
                MostLikelyJRC = jrcEstimate.Item3,
                RockQualityDescription = GetRockQualityDescription(mostLikelyRMR),
                ConfidenceLevel = CalculateConfidenceLevel(rockTypeInfo, weathering, structure)
            };
        }

        private Tuple<double, double, double> EstimateRQDFromRMR(int rmr)
        {
            double minRQD, maxRQD, mostLikelyRQD;

            if (rmr <= 20)
            {
                minRQD = 0;
                maxRQD = 25;
                mostLikelyRQD = rmr * 1.0;
            }
            else if (rmr <= 40)
            {
                minRQD = 20;
                maxRQD = 50;
                mostLikelyRQD = (rmr - 20) * 1.5 + 20;
            }
            else if (rmr <= 60)
            {
                minRQD = 45;
                maxRQD = 75;
                mostLikelyRQD = (rmr - 40) * 1.25 + 45;
            }
            else if (rmr <= 80)
            {
                minRQD = 70;
                maxRQD = 90;
                mostLikelyRQD = (rmr - 60) * 1.0 + 70;
            }
            else
            {
                minRQD = 85;
                maxRQD = 100;
                mostLikelyRQD = 85 + (rmr - 81) * 0.75;
            }

            mostLikelyRQD = Math.Max(0, Math.Min(100, mostLikelyRQD));
            minRQD = Math.Max(0, Math.Min(100, minRQD));
            maxRQD = Math.Max(0, Math.Min(100, maxRQD));

            return new Tuple<double, double, double>(minRQD, maxRQD, mostLikelyRQD);
        }

        private Tuple<double, double, double> EstimateJRCFromRMR(int rmr)
        {
            double minJRC, maxJRC, mostLikelyJRC;

            if (rmr <= 20)
            {
                minJRC = 0.5;
                maxJRC = 4.5;
                mostLikelyJRC = 1.0 + (rmr / 20.0) * 2.5;
            }
            else if (rmr <= 40)
            {
                minJRC = 3.0;
                maxJRC = 8.0;
                mostLikelyJRC = 3.5 + ((rmr - 20) / 20.0) * 3.0;
            }
            else if (rmr <= 60)
            {
                minJRC = 6.0;
                maxJRC = 12.0;
                mostLikelyJRC = 7.0 + ((rmr - 40) / 20.0) * 4.0;
            }
            else if (rmr <= 80)
            {
                minJRC = 10.0;
                maxJRC = 16.0;
                mostLikelyJRC = 11.0 + ((rmr - 60) / 20.0) * 4.0;
            }
            else
            {
                minJRC = 14.0;
                maxJRC = 20.0;
                mostLikelyJRC = 15.0 + ((rmr - 80) / 20.0) * 4.0;
            }

            mostLikelyJRC = Math.Max(0, Math.Min(20, mostLikelyJRC));
            minJRC = Math.Max(0, Math.Min(20, minJRC));
            maxJRC = Math.Max(0, Math.Min(20, maxJRC));

            return new Tuple<double, double, double>(minJRC, maxJRC, mostLikelyJRC);
        }

        private string GetRockQualityDescription(int rmr)
        {
            if (rmr <= 20) return "Very Poor Rock";
            if (rmr <= 40) return "Poor Rock";
            if (rmr <= 60) return "Fair Rock";
            if (rmr <= 80) return "Good Rock";
            return "Very Good Rock";
        }

        private string CalculateConfidenceLevel(RockTypeInfo rockType, WeatheringCondition weathering, StructuralCondition structure)
        {
            if (rockType.Name == "Unknown")
                return "Low - Unknown rock type";

            if (rockType.Name.Contains("(AI Match)"))
                return "Medium - AI-matched similar rock type";

            if (weathering.Name.Contains("assumed"))
                return "Medium - Weathering condition assumed";

            if (structure != null)
                return "High - Detailed conditions specified";

            return "Medium-High - Good information provided";
        }

        /// <summary>
        /// AI-based fuzzy matching to find the best rock type match
        /// Uses Levenshtein distance and phonetic similarity
        /// </summary>
        private RockTypeInfo FindBestRockTypeMatch(string inputName)
        {
            string cleanInput = CleanRockName(inputName);

            double bestScore = 0;
            string bestMatch = null;
            RockTypeInfo bestRockType = null;

            // Calculate similarity scores for all rock types
            foreach (var kvp in RockTypes)
            {
                double score = CalculateSimilarityScore(cleanInput, kvp.Key);

                if (score > bestScore)
                {
                    bestScore = score;
                    bestMatch = kvp.Key;
                    bestRockType = kvp.Value;
                }
            }

            // Only return a match if similarity is above threshold (60%)
            if (bestScore >= 0.60)
            {
                // Create a new RockTypeInfo with AI match indicator
                return new RockTypeInfo(
                    $"{bestRockType.Name} (AI Match: {(bestScore * 100):F0}%)",
                    bestRockType.RMRMin,
                    bestRockType.RMRMax,
                    $"AI-matched from '{inputName}' - {bestRockType.Description}");
            }

            return null; // No good match found
        }

        /// <summary>
        /// Clean rock name by removing common descriptors for better matching
        /// </summary>
        private string CleanRockName(string rockName)
        {
            string cleaned = rockName.ToLower().Trim();

            // Remove common weathering/structural terms
            string[] termsToRemove = { "weathered", "fresh", "fractured", "jointed", "massive", 
                                      "crushed", "sheared", "blocky", "slightly", "moderately", 
                                      "highly", "completely", "very", "rock", "ore" };

            foreach (string term in termsToRemove)
            {
                cleaned = cleaned.Replace(term, " ");
            }

            // Remove extra spaces
            cleaned = System.Text.RegularExpressions.Regex.Replace(cleaned, @"\s+", " ").Trim();

            return cleaned;
        }

        /// <summary>
        /// Calculate similarity score using multiple algorithms
        /// Combines Levenshtein distance, substring matching, and phonetic similarity
        /// </summary>
        private double CalculateSimilarityScore(string input, string candidate)
        {
            if (string.IsNullOrWhiteSpace(input) || string.IsNullOrWhiteSpace(candidate))
                return 0;

            input = input.ToLower();
            candidate = candidate.ToLower();

            // 1. Exact substring match (highest weight)
            if (input.Contains(candidate) || candidate.Contains(input))
                return 1.0;

            // 2. Levenshtein distance similarity
            double levScore = 1.0 - (LevenshteinDistance(input, candidate) / (double)Math.Max(input.Length, candidate.Length));

            // 3. Common prefix similarity
            double prefixScore = GetCommonPrefixLength(input, candidate) / (double)Math.Min(input.Length, candidate.Length);

            // 4. Word overlap similarity
            double wordScore = CalculateWordOverlap(input, candidate);

            // 5. Phonetic similarity (simplified soundex-like)
            double phoneticScore = PhoneticSimilarity(input, candidate);

            // Weighted combination
            double finalScore = (levScore * 0.3) + (prefixScore * 0.2) + (wordScore * 0.3) + (phoneticScore * 0.2);

            return finalScore;
        }

        /// <summary>
        /// Levenshtein distance algorithm for string similarity
        /// </summary>
        private int LevenshteinDistance(string s, string t)
        {
            int n = s.Length;
            int m = t.Length;
            int[,] d = new int[n + 1, m + 1];

            if (n == 0) return m;
            if (m == 0) return n;

            for (int i = 0; i <= n; i++) d[i, 0] = i;
            for (int j = 0; j <= m; j++) d[0, j] = j;

            for (int i = 1; i <= n; i++)
            {
                for (int j = 1; j <= m; j++)
                {
                    int cost = (t[j - 1] == s[i - 1]) ? 0 : 1;
                    d[i, j] = Math.Min(Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1), d[i - 1, j - 1] + cost);
                }
            }

            return d[n, m];
        }

        /// <summary>
        /// Get length of common prefix
        /// </summary>
        private int GetCommonPrefixLength(string s1, string s2)
        {
            int minLen = Math.Min(s1.Length, s2.Length);
            int count = 0;

            for (int i = 0; i < minLen; i++)
            {
                if (s1[i] == s2[i])
                    count++;
                else
                    break;
            }

            return count;
        }

        /// <summary>
        /// Calculate word overlap between two strings
        /// </summary>
        private double CalculateWordOverlap(string s1, string s2)
        {
            var words1 = new HashSet<string>(s1.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries));
            var words2 = new HashSet<string>(s2.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries));

            if (words1.Count == 0 || words2.Count == 0)
                return 0;

            int commonWords = words1.Intersect(words2).Count();
            return (2.0 * commonWords) / (words1.Count + words2.Count);
        }

        /// <summary>
        /// Simplified phonetic similarity using consonant patterns
        /// </summary>
        private double PhoneticSimilarity(string s1, string s2)
        {
            string phonetic1 = GetPhoneticKey(s1);
            string phonetic2 = GetPhoneticKey(s2);

            if (phonetic1 == phonetic2)
                return 1.0;

            return 1.0 - (LevenshteinDistance(phonetic1, phonetic2) / (double)Math.Max(phonetic1.Length, phonetic2.Length));
        }

        /// <summary>
        /// Generate a phonetic key (simplified Soundex-like algorithm)
        /// </summary>
        private string GetPhoneticKey(string word)
        {
            if (string.IsNullOrEmpty(word))
                return "";

            word = word.ToLower();
            System.Text.StringBuilder key = new System.Text.StringBuilder();

            // Keep first letter
            key.Append(word[0]);

            // Remove vowels except at start
            string vowels = "aeiou";
            for (int i = 1; i < word.Length; i++)
            {
                if (!vowels.Contains(word[i]))
                    key.Append(word[i]);
            }

            return key.ToString();
        }
    }

    public class RockTypeInfo
    {
        public string Name { get; set; }
        public int RMRMin { get; set; }
        public int RMRMax { get; set; }
        public string Description { get; set; }

        public RockTypeInfo(string name, int rmrMin, int rmrMax, string description)
        {
            Name = name;
            RMRMin = rmrMin;
            RMRMax = rmrMax;
            Description = description;
        }
    }

    public class WeatheringCondition
    {
        public string Name { get; set; }
        public int RMRAdjustment { get; set; }
        public double QualityFactor { get; set; }

        public WeatheringCondition(string name, int rmrAdjustment, double qualityFactor)
        {
            Name = name;
            RMRAdjustment = rmrAdjustment;
            QualityFactor = qualityFactor;
        }
    }

    public class StructuralCondition
    {
        public string Name { get; set; }
        public int RMRAdjustment { get; set; }
        public double QualityFactor { get; set; }

        public StructuralCondition(string name, int rmrAdjustment, double qualityFactor)
        {
            Name = name;
            RMRAdjustment = rmrAdjustment;
            QualityFactor = qualityFactor;
        }
    }

    public class RMREstimate
    {
        public string RockType { get; set; }
        public string RockDescription { get; set; }
        public string WeatheringCondition { get; set; }
        public string StructuralCondition { get; set; }
        public int RMRMin { get; set; }
        public int RMRMax { get; set; }
        public int MostLikelyRMR { get; set; }
        public double RQDMin { get; set; }
        public double RQDMax { get; set; }
        public double MostLikelyRQD { get; set; }
        public double JRCMin { get; set; }
        public double JRCMax { get; set; }
        public double MostLikelyJRC { get; set; }
        public string RockQualityDescription { get; set; }
        public string ConfidenceLevel { get; set; }
    }
}
