using System;
using System.IO;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;

namespace TaiwuStory.HistoryProbe
{
    internal sealed class OpenRouterSettings
    {
        public string ApiKey { get; set; } = string.Empty;
        public string ModelId { get; set; } = string.Empty;
    }

    internal sealed class ModSettingsStore
    {
        private static readonly Regex Setting = new Regex(
            @"(?<key>OpenRouterApiKey|OpenRouterModelId)\s*=\s*""(?<value>(?:\\.|[^""])*)""",
            RegexOptions.Compiled);

        public ModSettingsStore(string modRoot)
        {
            ModRoot = modRoot;
            SettingsPath = Path.Combine(modRoot, "Settings.lua");
        }

        public string ModRoot { get; }
        public string SettingsPath { get; }

        public static ModSettingsStore FromPluginAssembly(string modDirectory)
        {
            return new ModSettingsStore(ResolveModRoot(Assembly.GetExecutingAssembly().Location, modDirectory));
        }

        internal static string ResolveModRoot(string assemblyLocation, string modDirectory)
        {
            if (!string.IsNullOrWhiteSpace(modDirectory))
            {
                return Path.GetFullPath(modDirectory);
            }

            if (!string.IsNullOrWhiteSpace(assemblyLocation))
            {
                string plugins = Path.GetDirectoryName(assemblyLocation);
                if (!string.IsNullOrWhiteSpace(plugins))
                {
                    return Path.GetFullPath(Path.Combine(plugins, ".."));
                }
            }

            throw new InvalidOperationException("The game mod loader did not provide the Taiwu Story directory.");
        }

        public OpenRouterSettings Load()
        {
            var result = new OpenRouterSettings();
            if (!File.Exists(SettingsPath))
            {
                return result;
            }

            foreach (Match match in Setting.Matches(File.ReadAllText(SettingsPath, Encoding.UTF8)))
            {
                string value = Unescape(match.Groups["value"].Value);
                if (match.Groups["key"].Value == "OpenRouterApiKey") result.ApiKey = value;
                if (match.Groups["key"].Value == "OpenRouterModelId") result.ModelId = value;
            }
            return result;
        }

        public void Save(OpenRouterSettings settings)
        {
            string lua = "return {\r\n"
                + "\tOpenRouterApiKey = \"" + Escape(settings.ApiKey) + "\",\r\n"
                + "\tOpenRouterModelId = \"" + Escape(settings.ModelId) + "\",\r\n"
                + "}\r\n";
            File.WriteAllText(SettingsPath, lua, new UTF8Encoding(false));
        }

        private static string Escape(string value) => (value ?? string.Empty)
            .Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\r", "\\r").Replace("\n", "\\n");

        private static string Unescape(string value)
        {
            var result = new StringBuilder();
            bool escaped = false;
            foreach (char character in value)
            {
                if (!escaped && character == '\\') { escaped = true; continue; }
                if (escaped)
                {
                    if (character == 'n') result.Append('\n');
                    else if (character == 'r') result.Append('\r');
                    else result.Append(character);
                    escaped = false;
                }
                else result.Append(character);
            }
            if (escaped) result.Append('\\');
            return result.ToString();
        }
    }
}
