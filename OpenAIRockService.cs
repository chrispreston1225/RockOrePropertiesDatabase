using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Globalization;

namespace RockOrePropertiesDatabase
{
    /// <summary>
    /// Service that queries the OpenAI Chat Completions API to retrieve a list of
    /// rock and ore types. Used to populate the Rock/Ore Name combobox.
    /// </summary>
    public class OpenAIRockService
    {
        private const string ApiUrl = "https://api.openai.com/v1/chat/completions";
        private const string Model = "gpt-4o-mini";

        private readonly string _apiKey;

        // Reuse a single HttpClient instance for the lifetime of the service.
        private static readonly HttpClient httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(60)
        };



        public OpenAIRockService(string apiKey)
        {
            if (string.IsNullOrWhiteSpace(apiKey))
                throw new ArgumentException("OpenAI API key must be provided.", nameof(apiKey));

            _apiKey = apiKey;
        }

        /// <summary>
        /// Requests a comprehensive list of rock and ore types from OpenAI.
        /// Returns a distinct, alphabetically sorted list of upper-case names.
        /// </summary>
        public async Task<List<string>> GetRockAndOreTypesAsync()
        {
            const string prompt =
                "List the common rock and ore types used in mining, quarrying, and engineering geology. " +
                "Include igneous, sedimentary, and metamorphic rocks; metallic and non-metallic ores; and " +
                "mineable industrial minerals/engineering materials (for example LIMESTONE, GRANITE, DOLOMITE, GYPSUM, SALT, PHOSPHATE ROCK). " +
                "Respond ONLY with a JSON object in the exact form " +
                "{\"types\":[\"NAME1\",\"NAME2\"]} where each NAME is the upper-case name of a " +
                "single rock, ore, or mineable mineral material. Do not include any explanation or markdown.";

            var requestBody = new Dictionary<string, object>
            {
                ["model"] = Model,
                ["temperature"] = 0.2,
                ["messages"] = new object[]
                {
                    new Dictionary<string, string>
                    {
                        ["role"] = "system",
                        ["content"] = "You are a geology expert that returns concise, structured JSON data."
                    },
                    new Dictionary<string, string>
                    {
                        ["role"] = "user",
                        ["content"] = prompt
                    }
                }
            };

            string json = JsonSerializer.Serialize(requestBody);

            using (var request = new HttpRequestMessage(HttpMethod.Post, ApiUrl))
            {
                request.Headers.TryAddWithoutValidation("Authorization", "Bearer " + _apiKey);
                request.Content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await httpClient.SendAsync(request).ConfigureAwait(false);
                string responseText = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception(
                        $"OpenAI API request failed ({(int)response.StatusCode} {response.StatusCode}): {responseText}");
                }

                return ParseRockTypes(responseText);
            }
        }

        /// <summary>
        /// Requests a comprehensive catalog of rock/ore names with properties.
        /// Returns a list suitable for pre-loading the selection database.
        /// </summary>
        public async Task<List<RockPropertyData>> GetRockAndOreCatalogAsync(CancellationToken cancellationToken = default)
        {
            const string prompt =
                "Provide a comprehensive catalog of common mining and engineering-geology materials " +
                "including rocks, ores, and mineable minerals. " +
                "Respond ONLY with JSON in this exact format: " +
                "{\"items\":[{\"rockName\":\"NAME\",\"alias\":\"ALIAS\",\"rockType\":\"IGNEOUS|SEDIMENTARY|METAMORPHIC|ORE\",\"category\":\"HARD|MEDIUM|SOFT\",\"pWaveVelocity\":number,\"sWaveVelocity\":number,\"density\":number,\"staticTensile\":number,\"staticCompressive\":number,\"dynamicTensile\":number,\"dynamicCompressive\":number,\"rmr\":number,\"rqd\":number,\"jrc\":number,\"kIntercept\":number,\"mSlope\":number}]}. " +
                "Use upper-case rockName values and numeric SI values only. If unknown, use 0. " +
                "Do not include explanations, markdown, or extra keys.";

            var requestBody = new Dictionary<string, object>
            {
                ["model"] = Model,
                ["temperature"] = 0.2,
                ["messages"] = new object[]
                {
                    new Dictionary<string, string>
                    {
                        ["role"] = "system",
                        ["content"] = "You are a geology and rock mechanics expert that returns concise, structured JSON data."
                    },
                    new Dictionary<string, string>
                    {
                        ["role"] = "user",
                        ["content"] = prompt
                    }
                }
            };

            using (var request = new HttpRequestMessage(HttpMethod.Post, ApiUrl))
            {
                request.Headers.TryAddWithoutValidation("Authorization", "Bearer " + _apiKey);
                request.Content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");

                HttpResponseMessage response = await httpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);
                string responseText = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);

                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception(
                        $"OpenAI API request failed ({(int)response.StatusCode} {response.StatusCode}): {responseText}");
                }

                return ParseRockCatalog(responseText);
            }
        }

        /// <summary>
        /// Requests commercial explosive trade names (excluding primers and detonators)
        /// and returns a distinct, alphabetically sorted upper-case list.
        /// </summary>
        public async Task<List<string>> GetExplosiveTradeNamesAsync()
        {
            const string prompt =
                "List the common commercial explosive trade names used in mining and quarrying. " +
                "Include ANFO, emulsion, watergel/slurry, and packaged blasting explosives only. " +
                "Exclude detonators, primers, boosters, detonating cord, and initiation systems. " +
                "Respond ONLY with a JSON object in the exact form {\"types\":[\"NAME1\",\"NAME2\"]}. " +
                "Do not include explanations or markdown.";

            var requestBody = new Dictionary<string, object>
            {
                ["model"] = Model,
                ["temperature"] = 0.2,
                ["messages"] = new object[]
                {
                    new Dictionary<string, string>
                    {
                        ["role"] = "system",
                        ["content"] = "You are an explosives engineering expert that returns concise, structured JSON data."
                    },
                    new Dictionary<string, string>
                    {
                        ["role"] = "user",
                        ["content"] = prompt
                    }
                }
            };

            using (var request = new HttpRequestMessage(HttpMethod.Post, ApiUrl))
            {
                request.Headers.TryAddWithoutValidation("Authorization", "Bearer " + _apiKey);
                request.Content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");

                HttpResponseMessage response = await httpClient.SendAsync(request).ConfigureAwait(false);
                string responseText = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception(
                        $"OpenAI API request failed ({(int)response.StatusCode} {response.StatusCode}): {responseText}");
                }

                return ParseRockTypes(responseText);
            }
        }

        /// <summary>
        /// Requests typical explosive properties for a specific commercial explosive trade name.
        /// </summary>
        public async Task<ExplosivePropertyData> GetExplosivePropertiesAsync(string explosiveTradeName)
        {
            if (string.IsNullOrWhiteSpace(explosiveTradeName))
                return null;

            string prompt =
                $"Provide typical mining-blast properties for the commercial explosive trade name '{explosiveTradeName}'. " +
                "Respond ONLY with a JSON object using this exact schema (numeric values only):\n" +
                "{\n" +
                "  \"tradeName\": \"string\",\n" +
                "  \"densityOfExplosive\": number,      // g/cm^3\n" +
                "  \"detonationVelocity\": number,      // m/s\n" +
                "  \"weightStrength\": number           // relative weight strength, ANFO=100\n" +
                "}\n" +
                "If a value is unknown, use 0. Exclude detonators, primers, boosters, and initiation systems.";

            var requestBody = new Dictionary<string, object>
            {
                ["model"] = Model,
                ["temperature"] = 0.2,
                ["messages"] = new object[]
                {
                    new Dictionary<string, string>
                    {
                        ["role"] = "system",
                        ["content"] = "You are an explosives engineering expert that returns concise, structured JSON data."
                    },
                    new Dictionary<string, string>
                    {
                        ["role"] = "user",
                        ["content"] = prompt
                    }
                }
            };

            using (var request = new HttpRequestMessage(HttpMethod.Post, ApiUrl))
            {
                request.Headers.TryAddWithoutValidation("Authorization", "Bearer " + _apiKey);
                request.Content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");

                HttpResponseMessage response = await httpClient.SendAsync(request).ConfigureAwait(false);
                string responseText = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception(
                        $"OpenAI API request failed ({(int)response.StatusCode} {response.StatusCode}): {responseText}");
                }

                return ParseExplosiveProperties(explosiveTradeName, responseText);
            }
        }

        /// <summary>
        /// Requests the physical/geological properties of a specific rock or ore type
        /// from OpenAI. Returns a populated <see cref="RockPropertyData"/>, or null if
        /// the data could not be retrieved or parsed.
        /// </summary>
        public async Task<RockPropertyData> GetRockPropertiesAsync(string rockName)
        {
            if (string.IsNullOrWhiteSpace(rockName))
                return null;

            string prompt =
                $"Provide typical engineering and geological properties for the rock, ore, or mineable mineral/engineering material '{rockName}'. " +
                "This includes materials commonly used in civil/mining engineering such as limestone, granite, dolomite, gypsum, salt, and other mineable minerals. " +
                "Respond ONLY with a JSON object using this exact schema (all values numeric, SI units):\n" +
                "{\n" +
                "  \"rockType\": \"IGNEOUS|SEDIMENTARY|METAMORPHIC|ORE\",\n" +
                "  \"category\": \"HARD|MEDIUM|SOFT\",\n" +
                "  \"alias\": \"common alternative name\",\n" +
                "  \"pWaveVelocity\": number,   // m/s\n" +
                "  \"sWaveVelocity\": number,   // m/s\n" +
                "  \"density\": number,          // kg/m^3\n" +
                "  \"staticTensile\": number,    // MPa\n" +
                "  \"staticCompressive\": number,// MPa\n" +
                "  \"dynamicTensile\": number,   // MPa\n" +
                "  \"dynamicCompressive\": number,// MPa\n" +
                "  \"rmr\": number,              // 0-100\n" +
                "  \"rqd\": number,              // 0-100\n" +
                "  \"jrc\": number,              // 0-20\n" +
                "  \"kIntercept\": number,       // seismic attenuation intercept (100-1000)\n" +
                "  \"mSlope\": number            // seismic attenuation slope (1.0-2.5)\n" +
                "}\n" +
                "Use representative typical values. Do not include explanation or markdown.";

            var requestBody = new Dictionary<string, object>
            {
                ["model"] = Model,
                ["temperature"] = 0.2,
                ["messages"] = new object[]
                {
                    new Dictionary<string, string>
                    {
                        ["role"] = "system",
                        ["content"] = "You are a geology and rock mechanics expert that returns concise, structured JSON data."
                    },
                    new Dictionary<string, string>
                    {
                        ["role"] = "user",
                        ["content"] = prompt
                    }
                }
            };

            string json = JsonSerializer.Serialize(requestBody);

            using (var request = new HttpRequestMessage(HttpMethod.Post, ApiUrl))
            {
                request.Headers.TryAddWithoutValidation("Authorization", "Bearer " + _apiKey);
                request.Content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await httpClient.SendAsync(request).ConfigureAwait(false);
                string responseText = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception(
                        $"OpenAI API request failed ({(int)response.StatusCode} {response.StatusCode}): {responseText}");
                }

                return ParseRockProperties(rockName, responseText);
            }
        }

        private static List<RockPropertyData> ParseRockCatalog(string responseText)
        {
            string content = ExtractMessageContent(responseText);
            if (string.IsNullOrWhiteSpace(content))
                return new List<RockPropertyData>();

            content = StripCodeFences(content);
            var catalog = new List<RockPropertyData>();

            try
            {
                using (var doc = JsonDocument.Parse(content))
                {
                    if (doc.RootElement.ValueKind != JsonValueKind.Object ||
                        !doc.RootElement.TryGetProperty("items", out JsonElement items) ||
                        items.ValueKind != JsonValueKind.Array)
                    {
                        return catalog;
                    }

                    foreach (JsonElement item in items.EnumerateArray())
                    {
                        if (item.ValueKind != JsonValueKind.Object)
                            continue;

                        string rockName = RockNameSanitizer.SanitizeRockOrMineralText(GetString(item, "rockName"));
                        if (string.IsNullOrWhiteSpace(rockName))
                            continue;

                        string normalizedName = rockName.Trim().ToUpperInvariant();
                        string normalizedType = RockNameSanitizer.SanitizeRockOrMineralText(GetString(item, "rockType"));

                        var rock = new RockPropertyData
                        {
                            RockName = normalizedName,
                            Alias = GetString(item, "alias"),
                            RockType = normalizedType?.ToUpperInvariant(),
                            Category = GetString(item, "category")?.ToUpperInvariant(),
                            PWaveVelocity = MakeRange(GetDouble(item, "pWaveVelocity")),
                            SWaveVelocity = MakeRange(GetDouble(item, "sWaveVelocity")),
                            Density = MakeRange(GetDouble(item, "density")),
                            StaticTensile = MakeRange(GetDouble(item, "staticTensile")),
                            StaticCompressive = MakeRange(GetDouble(item, "staticCompressive")),
                            DynamicTensile = MakeRange(GetDouble(item, "dynamicTensile")),
                            DynamicCompressive = MakeRange(GetDouble(item, "dynamicCompressive")),
                            RMR = MakeRange(GetDouble(item, "rmr")),
                            RQD = MakeRange(GetDouble(item, "rqd")),
                            JRC = MakeRange(GetDouble(item, "jrc")),
                            KIntercept = MakeRange(GetDouble(item, "kIntercept")),
                            MSlope = MakeRange(GetDouble(item, "mSlope"))
                        };

                        if (string.IsNullOrWhiteSpace(rock.RockType))
                            rock.RockType = "ORE";

                        if (string.IsNullOrWhiteSpace(rock.Category))
                            rock.Category = "MEDIUM";

                        NormalizeSeismicAttenuationRanges(rock);
                        catalog.Add(rock);
                    }
                }
            }
            catch (JsonException)
            {
                return catalog;
            }

            return catalog
                .Where(rock => !string.IsNullOrWhiteSpace(rock.RockName))
                .GroupBy(rock => rock.RockName.Trim(), StringComparer.OrdinalIgnoreCase)
                .Select(group => group.First())
                .OrderBy(rock => rock.RockName, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        private static RockPropertyData ParseRockProperties(string rockName, string responseText)
        {
            string content = ExtractMessageContent(responseText);
            if (string.IsNullOrWhiteSpace(content))
                return null;

            content = StripCodeFences(content);

            try
            {
                using (var doc = JsonDocument.Parse(content))
                {
                    JsonElement data = doc.RootElement;
                    if (data.ValueKind != JsonValueKind.Object)
                        return null;

                    string normalizedRockName = RockNameSanitizer.SanitizeRockOrMineralText(rockName)?.Trim().ToUpperInvariant();
                    if (string.IsNullOrWhiteSpace(normalizedRockName))
                        return null;

                    string normalizedRockType = RockNameSanitizer.SanitizeRockOrMineralText(GetString(data, "rockType"));

                    var rock = new RockPropertyData
                    {
                        RockName = normalizedRockName,
                        Alias = GetString(data, "alias"),
                        RockType = normalizedRockType?.ToUpperInvariant(),
                        Category = GetString(data, "category")?.ToUpperInvariant(),
                        PWaveVelocity = MakeRange(GetDouble(data, "pWaveVelocity")),
                        SWaveVelocity = MakeRange(GetDouble(data, "sWaveVelocity")),
                        Density = MakeRange(GetDouble(data, "density")),
                        StaticTensile = MakeRange(GetDouble(data, "staticTensile")),
                        StaticCompressive = MakeRange(GetDouble(data, "staticCompressive")),
                        DynamicTensile = MakeRange(GetDouble(data, "dynamicTensile")),
                        DynamicCompressive = MakeRange(GetDouble(data, "dynamicCompressive")),
                        RMR = MakeRange(GetDouble(data, "rmr")),
                        RQD = MakeRange(GetDouble(data, "rqd")),
                        JRC = MakeRange(GetDouble(data, "jrc")),
                        KIntercept = MakeRange(GetDouble(data, "kIntercept")),
                        MSlope = MakeRange(GetDouble(data, "mSlope"))
                    };

                    NormalizeSeismicAttenuationRanges(rock);
                    return rock;
                }
            }
            catch (JsonException)
            {
                return null;
            }
        }

        private static ExplosivePropertyData ParseExplosiveProperties(string explosiveTradeName, string responseText)
        {
            string content = ExtractMessageContent(responseText);
            if (string.IsNullOrWhiteSpace(content))
                return null;

            content = StripCodeFences(content);

            try
            {
                using (var doc = JsonDocument.Parse(content))
                {
                    JsonElement data = doc.RootElement;
                    if (data.ValueKind != JsonValueKind.Object)
                        return null;

                    string tradeName = GetString(data, "tradeName");
                    if (string.IsNullOrWhiteSpace(tradeName))
                        tradeName = explosiveTradeName;

                    double? density = GetDouble(data, "densityOfExplosive");
                    double? detonationVelocity = GetDouble(data, "detonationVelocity");
                    double? weightStrength = GetDouble(data, "weightStrength");

                    return new ExplosivePropertyData
                    {
                        TradeName = tradeName.Trim().ToUpperInvariant(),
                        Source = "OPENAI PROPERTIES",
                        ProductForm = "UNKNOWN",
                        DensityOfExplosive = density.HasValue && density.Value > 0 ? density : null,
                        DetonationVelocity = detonationVelocity.HasValue && detonationVelocity.Value > 0 ? detonationVelocity : null,
                        WeightStrength = weightStrength.HasValue && weightStrength.Value > 0 ? weightStrength : null
                    };
                }
            }
            catch (JsonException)
            {
                return null;
            }
        }


        private static Range MakeRange(double? value)
        {
            if (value == null)
                return null;

            double v = value.Value;
            return new Range { Min = v, Max = v, Typical = v };
        }

        private static void NormalizeSeismicAttenuationRanges(RockPropertyData rock)
        {
            if (rock == null)
                return;

            rock.KIntercept = NormalizeRange(rock.KIntercept, 100d, 1000d);
            rock.MSlope = NormalizeRange(rock.MSlope, 1.0d, 2.5d);
        }

        private static Range NormalizeRange(Range range, double minAllowed, double maxAllowed)
        {
            if (range == null)
                return null;

            double typical = range.Typical;
            if (!double.IsFinite(typical))
                return null;

            double clampedTypical = Math.Max(minAllowed, Math.Min(maxAllowed, typical));
            double clampedMin = Math.Max(minAllowed, Math.Min(maxAllowed, range.Min));
            double clampedMax = Math.Max(minAllowed, Math.Min(maxAllowed, range.Max));

            if (clampedMin > clampedTypical)
                clampedMin = clampedTypical;
            if (clampedMax < clampedTypical)
                clampedMax = clampedTypical;

            return new Range
            {
                Min = clampedMin,
                Typical = clampedTypical,
                Max = clampedMax
            };
        }

        private static string GetString(JsonElement data, string key)
        {
            if (data.ValueKind == JsonValueKind.Object && data.TryGetProperty(key, out JsonElement val))
            {
                string s = (val.ValueKind == JsonValueKind.String ? val.GetString() : val.ToString())?.Trim();
                return string.IsNullOrWhiteSpace(s) ? null : s;
            }
            return null;
        }

        private static double? GetDouble(JsonElement data, string key)
        {
            if (data.ValueKind == JsonValueKind.Object && data.TryGetProperty(key, out JsonElement val))
            {
                if (val.ValueKind == JsonValueKind.Number && val.TryGetDouble(out double number))
                    return number;

                if (val.ValueKind == JsonValueKind.String &&
                    double.TryParse(val.GetString(), NumberStyles.Any, CultureInfo.InvariantCulture, out double result))
                    return result;
            }
            return null;
        }

        private static string ExtractMessageContent(string responseText)
        {
            try
            {
                using (var doc = JsonDocument.Parse(responseText))
                {
                    JsonElement root = doc.RootElement;
                    if (root.ValueKind == JsonValueKind.Object &&
                        root.TryGetProperty("choices", out JsonElement choices) &&
                        choices.ValueKind == JsonValueKind.Array && choices.GetArrayLength() > 0)
                    {
                        JsonElement first = choices[0];
                        if (first.TryGetProperty("message", out JsonElement message) &&
                            message.TryGetProperty("content", out JsonElement contentEl) &&
                            contentEl.ValueKind == JsonValueKind.String)
                        {
                            return contentEl.GetString();
                        }
                    }
                }
            }
            catch (JsonException)
            {
            }

            return null;
        }

        private static List<string> ParseRockTypes(string responseText)
        {
            // Extract the assistant message content from the chat completion response.
            string content = ExtractMessageContent(responseText);

            if (string.IsNullOrWhiteSpace(content))
                return new List<string>();

            content = StripCodeFences(content);

            // The content itself is a JSON object: { "types": [ ... ] }
            var names = new List<string>();
            try
            {
                using (var doc = JsonDocument.Parse(content))
                {
                    if (doc.RootElement.ValueKind == JsonValueKind.Object &&
                        doc.RootElement.TryGetProperty("types", out JsonElement typesEl) &&
                        typesEl.ValueKind == JsonValueKind.Array)
                    {
                        foreach (JsonElement item in typesEl.EnumerateArray())
                        {
                            string name = item.ValueKind == JsonValueKind.String ? item.GetString() : item.ToString();
                            string sanitizedName = RockNameSanitizer.SanitizeRockOrMineralText(name);
                            if (!string.IsNullOrWhiteSpace(sanitizedName))
                                names.Add(sanitizedName.Trim().ToUpperInvariant());
                        }
                    }
                }
            }
            catch (JsonException)
            {
                // Fall back to treating each non-empty line as a type name.
                foreach (var line in content.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    string name = line.Trim().Trim('"', ',', '-', '*', '•').Trim();
                    string sanitizedName = RockNameSanitizer.SanitizeRockOrMineralText(name);
                    if (!string.IsNullOrWhiteSpace(sanitizedName))
                        names.Add(sanitizedName.ToUpperInvariant());
                }
            }

            return names
                .Where(n => !string.IsNullOrWhiteSpace(n))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(n => n, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        private static string StripCodeFences(string text)
        {
            text = text.Trim();
            if (text.StartsWith("```"))
            {
                int firstNewLine = text.IndexOf('\n');
                if (firstNewLine >= 0)
                    text = text.Substring(firstNewLine + 1);

                if (text.EndsWith("```"))
                    text = text.Substring(0, text.Length - 3);
            }
            return text.Trim();
        }
    }
}
