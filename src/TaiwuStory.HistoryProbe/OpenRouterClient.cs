using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace TaiwuStory.HistoryProbe
{
    internal sealed class OpenRouterClient
    {
        private const string Endpoint = "https://openrouter.ai/api/v1/chat/completions";
        private static readonly HttpClient Http = new HttpClient { Timeout = TimeSpan.FromMinutes(10) };

        public async Task<string> GenerateStory(OpenRouterSettings settings, CharacterContext context)
        {
            if (string.IsNullOrWhiteSpace(settings.ApiKey)) throw new InvalidOperationException("OpenRouter API key is missing.");
            if (string.IsNullOrWhiteSpace(settings.ModelId)) throw new InvalidOperationException("OpenRouter model ID is missing.");

            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            string requestJson = OpenRouterRequestBuilder.Build(
                settings.ModelId.Trim(), StoryPromptBuilder.SystemInstruction, StoryPromptBuilder.BuildContext(context));

            using (var request = new HttpRequestMessage(HttpMethod.Post, Endpoint))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", settings.ApiKey.Trim());
                request.Content = new StringContent(requestJson, Encoding.UTF8, "application/json");
                using (HttpResponseMessage response = await Http.SendAsync(request).ConfigureAwait(false))
                {
                    string body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    if (!response.IsSuccessStatusCode)
                    {
                        string providerMessage = SafeProviderMessage(body).Replace(settings.ApiKey.Trim(), "[redacted]");
                        throw new InvalidOperationException("OpenRouter returned HTTP " + (int)response.StatusCode + ": " + providerMessage);
                    }

                    JObject json = JObject.Parse(body);
                    string story = (string)json.SelectToken("choices[0].message.content");
                    if (string.IsNullOrWhiteSpace(story)) throw new InvalidOperationException("OpenRouter returned an empty story.");
                    return story.Trim();
                }
            }
        }

        private static string SafeProviderMessage(string body)
        {
            if (string.IsNullOrWhiteSpace(body)) return "empty response";
            try
            {
                JObject json = JObject.Parse(body);
                return (string)json.SelectToken("error.message") ?? (string)json.SelectToken("message") ?? "request failed";
            }
            catch
            {
                return body.Length > 1000 ? body.Substring(0, 1000) : body;
            }
        }
    }
}
