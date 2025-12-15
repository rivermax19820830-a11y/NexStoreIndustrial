using Microsoft.Extensions.Configuration;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace NexStoreIndustrial.Services
{
    public class GeminiService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public GeminiService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _apiKey = configuration["Gemini:ApiKey"] ?? string.Empty;
        }

        public async Task<string[]> SearchAppsWithGemini(string query, Models.Application[] applications)
        {
            if (string.IsNullOrEmpty(_apiKey))
            {
                Console.WriteLine("No API Key found for Gemini");
                return Array.Empty<string>();
            }

            var model = "gemini-2.5-flash";
            var appListString = string.Join("\n", applications.Select(app => $"{app.Name} (Tags: {string.Join(", ", app.Tags)}): {app.FullDescription}"));

            var prompt = "You are an intelligent search assistant for an industrial software store called \"NexStore\".\n" +
                        "Here is the catalog of available applications:\n" +
                        appListString + "\n\n" +
                        "The user is searching for: \"" + query + "\"\n\n" +
                        "Return a JSON array of strings containing ONLY the exact names of the applications that match the user's intent. \n" +
                        "If nothing is relevant, return an empty array.\n" +
                        "Example output: [\"EdgeLink Gateway\", \"VisionInspect AI\"]\n" +
                        "Do not include markdown formatting like ```json. Just the raw JSON string.";

            try
            {
                var requestBody = new
                {
                    contents = new[]
                    {
                        new {
                            parts = new[]
                            {
                                new { text = prompt }
                            }
                        }
                    }
                };

                var requestContent = new StringContent(
                    JsonSerializer.Serialize(requestBody),
                    Encoding.UTF8,
                    "application/json"
                );

                var response = await _httpClient.PostAsync(
                    $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent?key={_apiKey}",
                    requestContent
                );

                response.EnsureSuccessStatusCode();

                var responseContent = await response.Content.ReadAsStringAsync();
                var responseData = JsonSerializer.Deserialize<GeminiResponse>(responseContent);

                var text = responseData?.Candidates?.FirstOrDefault()?.Content?.Parts?.FirstOrDefault()?.Text ?? "[]";
                var cleanedText = text.Replace("```json", "").Replace("```", "").Trim();

                return JsonSerializer.Deserialize<string[]>(cleanedText) ?? Array.Empty<string>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Gemini search error: {ex.Message}");
                return Array.Empty<string>();
            }
        }

        private class GeminiResponse
        {
            public List<GeminiCandidate>? Candidates { get; set; }
        }

        private class GeminiCandidate
        {
            public GeminiContent? Content { get; set; }
        }

        private class GeminiContent
        {
            public List<GeminiPart>? Parts { get; set; }
        }

        private class GeminiPart
        {
            public string? Text { get; set; }
        }
    }
}