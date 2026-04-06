using System.Text;
using Newtonsoft.Json;

public class AIReportService
{
    private const string ApiKey = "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";

    private static readonly HttpClient client = new HttpClient();

    public async Task<string> GenerateReport(string prompt)
    {
        try
        {
            client.DefaultRequestHeaders.Clear();

            client.DefaultRequestHeaders.Add("Authorization", $"Bearer {ApiKey}");
            client.DefaultRequestHeaders.Add("HTTP-Referer", "http://localhost");
            client.DefaultRequestHeaders.Add("X-Title", "ExpenseTracker");

            var body = new
            {
                model = "openrouter/free", // ⚡ faster
                messages = new[]
                {
                    new { role = "system", content = "You are a financial assistant." },
                    new { role = "user", content = prompt }
                }
            };

            var json = JsonConvert.SerializeObject(body);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync(
                "https://openrouter.ai/api/v1/chat/completions",
                content);

            var result = await response.Content.ReadAsStringAsync();

            Console.WriteLine(result);

            if (!response.IsSuccessStatusCode)
            {
                return $"❌ API Error: {response.StatusCode}\n{result}";
            }

            dynamic data = JsonConvert.DeserializeObject(result);

            if (data == null || data.choices == null)
            {
                return "❌ Invalid AI response:\n" + result;
            }

            return data.choices[0].message.content;
        }
        catch (Exception ex)
        {
            return "❌ Exception: " + ex.Message;
        }
    }
}