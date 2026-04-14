using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace MauiApp1.Services
{
    public class AIReportService
    {
        private const string ApiKey = "AIzaSyDllys5JUYaF0gU73a-L6LrLPQQWD0PG4c";
        // CHANGE KARO
        private const string ApiUrl =
     "https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent";

        public async Task<string> GenerateReport(string prompt)
        {
            try
            {
                var client = new HttpClient();
                client.Timeout = TimeSpan.FromSeconds(30);

                var payload = new
                {
                    contents = new[]
                    {
                        new
                        {
                            parts = new[]
                            {
                                new { text = prompt }
                            }
                        }
                    },
                    generationConfig = new
                    {
                        temperature = 0.7,
                        maxOutputTokens = 1024
                    }
                };

                var json = JsonSerializer.Serialize(payload);
                var content = new StringContent(
                    json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync(
                    $"{ApiUrl}?key={ApiKey}", content);

                var responseBody = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    return $"❌ Error: {response.ReasonPhrase}\n{responseBody}";

                var data = JsonDocument.Parse(responseBody);
                return data.RootElement
                    .GetProperty("candidates")[0]
                    .GetProperty("content")
                    .GetProperty("parts")[0]
                    .GetProperty("text")
                    .GetString() ?? "No response";
            }
            catch (TaskCanceledException)
            {
                return "❌ Timeout. Please try again!";
            }
            catch (Exception ex)
            {
                return $"❌ Error: {ex.Message}";
            }
        }
    }
}