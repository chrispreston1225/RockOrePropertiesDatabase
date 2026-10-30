using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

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
                "List the common rock and ore types used in mining and geology. " +
                "Include igneous, sedimentary, and metamorphic rocks as well as metallic and " +
                "non-metallic ores. Respond ONLY with a JSON object in the exact form " +
                "{\"types\":[\"NAME1\",\"NAME2\"]} where each NAME is the upper-case name of a " +
                "single rock or ore type. Do not include any explanation or markdown.";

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

            var serializer = new JavaScriptSerializer();
            string json = serializer.Serialize(requestBody);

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

                return ParseRockTypes(responseText, serializer);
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
                $"Provide typical engineering and geological properties for the rock or ore type '{rockName}'. " +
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
                "  \"kIntercept\": number,       // seismic attenuation intercept\n" +
                "  \"mSlope\": number            // seismic attenuation slope\n" +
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

            var serializer = new JavaScriptSerializer();
            string json = serializer.Serialize(requestBody);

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

                return ParseRockProperties(rockName, responseText, serializer);
            }
        }

        private static RockPropertyData ParseRockProperties(string rockName, string responseText, JavaScriptSerializer serializer)
        {
            string content = ExtractMessageContent(responseText, serializer);
            if (string.IsNullOrWhiteSpace(content))
                return null;

            content = StripCodeFences(content);

            Dictionary<string, object> data;
            try
            {
                data = serializer.Deserialize<Dictionary<string, object>>(content);
            }
            catch
            {
                return null;
            }

            if (data == null)
                return null;

            var rock = new RockPropertyData
            {
                RockName = rockName.Trim().ToUpperInvariant(),
                Alias = GetString(data, "alias"),
                RockType = GetString(data, "rockType")?.ToUpperInvariant(),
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

            return rock;
        }

        private static Range MakeRange(double? value)
        {
            if (value == null)
                return null;

            double v = value.Value;
            return new Range { Min = v, Max = v, Typical = v };
        }

        private static string GetString(Dictionary<string, object> data, string key)
        {
            if (data != null && data.TryGetValue(key, out object val) && val != null)
            {
                string s = val.ToString().Trim();
                return string.IsNullOrWhiteSpace(s) ? null : s;
            }
            return null;
        }

        private static double? GetDouble(Dictionary<string, object> data, string key)
        {
            if (data != null && data.TryGetValue(key, out object val) && val != null)
            {
                if (double.TryParse(val.ToString(),
                    System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out double result))
                {
                    return result;
                }
            }
            return null;
        }

        private static string ExtractMessageContent(string responseText, JavaScriptSerializer serializer)
        {
            var root = serializer.Deserialize<Dictionary<string, object>>(responseText);

            if (root != null && root.TryGetValue("choices", out object choicesObj) &&
                choicesObj is System.Collections.ArrayList choices && choices.Count > 0)
            {
                if (choices[0] is Dictionary<string, object> firstChoice &&
                    firstChoice.TryGetValue("message", out object messageObj) &&
                    messageObj is Dictionary<string, object> message &&
                    message.TryGetValue("content", out object contentObj))
                {
                    return contentObj as string;
                }
            }

            return null;
        }

        private static List<string> ParseRockTypes(string responseText, JavaScriptSerializer serializer)
        {
            // Extract the assistant message content from the chat completion response.
            var root = serializer.Deserialize<Dictionary<string, object>>(responseText);

            string content = null;
            if (root != null && root.TryGetValue("choices", out object choicesObj) &&
                choicesObj is System.Collections.ArrayList choices && choices.Count > 0)
            {
                if (choices[0] is Dictionary<string, object> firstChoice &&
                    firstChoice.TryGetValue("message", out object messageObj) &&
                    messageObj is Dictionary<string, object> message &&
                    message.TryGetValue("content", out object contentObj))
                {
                    content = contentObj as string;
                }
            }

            if (string.IsNullOrWhiteSpace(content))
                return new List<string>();

            content = StripCodeFences(content);

            // The content itself is a JSON object: { "types": [ ... ] }
            var names = new List<string>();
            try
            {
                var parsed = serializer.Deserialize<Dictionary<string, object>>(content);
                if (parsed != null && parsed.TryGetValue("types", out object typesObj) &&
                    typesObj is System.Collections.ArrayList typesList)
                {
                    foreach (var item in typesList)
                    {
                        string name = item?.ToString();
                        if (!string.IsNullOrWhiteSpace(name))
                            names.Add(name.Trim().ToUpperInvariant());
                    }
                }
            }
            catch
            {
                // Fall back to treating each non-empty line as a type name.
                foreach (var line in content.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    string name = line.Trim().Trim('"', ',', '-', '*', '•').Trim();
                    if (!string.IsNullOrWhiteSpace(name))
                        names.Add(name.ToUpperInvariant());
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
