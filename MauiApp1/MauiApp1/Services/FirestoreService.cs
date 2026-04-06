using System.Text.Json;
using MauiApp1.Models;

namespace MauiApp1.Services
{
    public class FirestoreService
    {
        private const string ProjectId = "trackify-5bfeb";
        private string BaseUrl =>
            $"https://firestore.googleapis.com/v1/projects/{ProjectId}/databases/(default)/documents";

        private HttpClient GetClient(string idToken)
        {
            var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", idToken);
            return client;
        }

        public async Task<bool> BackupExpenses(string userId, string idToken, List<Expense> expenses)
        {
            try
            {
                await DeleteCollection(userId, idToken);

                foreach (var expense in expenses)
                {
                    var doc = new
                    {
                        fields = new
                        {
                            title = new { stringValue = expense.Title ?? "" },
                            amount = new { doubleValue = expense.Amount },
                            category = new { stringValue = expense.Category ?? "" },
                            type = new { stringValue = expense.Type ?? "" },
                            date = new { stringValue = expense.Date.ToString("o") }
                        }
                    };

                    var url = $"{BaseUrl}/users/{userId}/expenses/{expense.Id}";
                    var json = JsonSerializer.Serialize(doc);
                    var content = new StringContent(json,
                        System.Text.Encoding.UTF8, "application/json");

                    var client = GetClient(idToken);
                    var response = await client.PatchAsync(url, content);
                    var responseBody = await response.Content.ReadAsStringAsync();

                    // Debug — exact error dekho
                    Console.WriteLine($"Backup response [{response.StatusCode}]: {responseBody}");

                    if (!response.IsSuccessStatusCode)
                    {
                        Console.WriteLine($"FAILED: {responseBody}");
                        return false;
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Backup error: {ex.Message}");
                return false;
            }
        }

        public async Task<List<Expense>?> RestoreExpenses(string userId, string idToken)
        {
            try
            {
                var client = GetClient(idToken);
                var url = $"{BaseUrl}/users/{userId}/expenses";
                var response = await client.GetStringAsync(url);

                Console.WriteLine($"Restore response: {response}");

                var json = JsonDocument.Parse(response);
                var expenses = new List<Expense>();

                if (!json.RootElement.TryGetProperty("documents", out var docs))
                {
                    Console.WriteLine("No documents found!");
                    return expenses;
                }

                foreach (var doc in docs.EnumerateArray())
                {
                    var fields = doc.GetProperty("fields");
                    expenses.Add(new Expense
                    {
                        Title = fields.GetProperty("title").GetProperty("stringValue").GetString(),
                        Amount = fields.GetProperty("amount").GetProperty("doubleValue").GetDouble(),
                        Category = fields.GetProperty("category").GetProperty("stringValue").GetString(),
                        Type = fields.GetProperty("type").GetProperty("stringValue").GetString(),
                        Date = DateTime.Parse(fields.GetProperty("date").GetProperty("stringValue").GetString()!)
                    });
                }

                return expenses;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Restore error: {ex.Message}");
                return null;
            }
        }

        private async Task DeleteCollection(string userId, string idToken)
        {
            try
            {
                var client = GetClient(idToken);
                var url = $"{BaseUrl}/users/{userId}/expenses";
                var response = await client.GetAsync(url);
                var body = await response.Content.ReadAsStringAsync();

                Console.WriteLine($"Delete check: {body}");

                var json = JsonDocument.Parse(body);
                if (!json.RootElement.TryGetProperty("documents", out var docs))
                    return;

                foreach (var doc in docs.EnumerateArray())
                {
                    var name = doc.GetProperty("name").GetString();
                    var deleteClient = GetClient(idToken);
                    await deleteClient.DeleteAsync(
                        $"https://firestore.googleapis.com/v1/{name}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Delete error: {ex.Message}");
            }
        }
    }
}