using System.Text;

namespace TaiwuStory.HistoryProbe
{
    internal static class OpenRouterRequestBuilder
    {
        public const int MaximumOutputTokens = 8000;

        public static string Build(string modelId, string systemMessage, string userMessage)
        {
            return "{\"model\":\"" + Escape(modelId) + "\","
                + "\"messages\":[{\"role\":\"system\",\"content\":\"" + Escape(systemMessage) + "\"},"
                + "{\"role\":\"user\",\"content\":\"" + Escape(userMessage) + "\"}],"
                + "\"max_tokens\":" + MaximumOutputTokens + "}";
        }

        internal static string Escape(string value)
        {
            if (value == null)
            {
                return string.Empty;
            }

            var result = new StringBuilder(value.Length + 16);
            foreach (char character in value)
            {
                switch (character)
                {
                    case '\\': result.Append("\\\\"); break;
                    case '"': result.Append("\\\""); break;
                    case '\r': result.Append("\\r"); break;
                    case '\n': result.Append("\\n"); break;
                    case '\t': result.Append("\\t"); break;
                    default:
                        if (character < 32)
                        {
                            result.Append("\\u").Append(((int)character).ToString("x4"));
                        }
                        else
                        {
                            result.Append(character);
                        }
                        break;
                }
            }
            return result.ToString();
        }
    }
}
