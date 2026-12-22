using System;
using System.Text.RegularExpressions;

namespace RockOrePropertiesDatabase
{
    internal static class RockNameSanitizer
    {
        private static readonly Regex UrlPattern = new Regex(@"(?:https?://|www\.)\S+", RegexOptions.Compiled | RegexOptions.IgnoreCase);
        private static readonly Regex WhitespacePattern = new Regex(@"\s+", RegexOptions.Compiled);

        public static string SanitizeRockOrMineralText(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return value;

            string sanitized = UrlPattern.Replace(value, " ");
            sanitized = sanitized.Replace("!", string.Empty);
            sanitized = WhitespacePattern.Replace(sanitized, " ").Trim();
            sanitized = sanitized.Trim('-', '_', ',', ';', ':', '.', '/', '\\');
            sanitized = WhitespacePattern.Replace(sanitized, " ").Trim();

            return sanitized;
        }
    }
}
