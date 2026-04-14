using Microsoft.Maui.Authentication;
using System.Text.Json;

namespace MauiApp1.Services
{
    public class GoogleLoginService
    {
        private const string ClientId = "505184251427-7336432a3ouhdk1icc5gkl0aur3v591q.apps.googleusercontent.com";
        private const string ApiKey = "AIzaSyDv066862HfKTROVfs0bv_-faQ-mHiKuyw";

        public async Task<GoogleUser?> SignInAsync()
        {
            try
            {
                var authUrl = new Uri(
                    "https://accounts.google.com/o/oauth2/v2/auth" +
                    $"?client_id={ClientId}" +
                    "&redirect_uri=http://localhost" +
                    "&response_type=token" +
                    "&scope=openid%20profile%20email" +
                    "&prompt=select_account");

                var result = await WebAuthenticator.Default.AuthenticateAsync(
                    new WebAuthenticatorOptions
                    {
                        Url = authUrl,
                        CallbackUrl = new Uri("http://localhost"),
                        PrefersEphemeralWebBrowserSession = false
                    });

                // Step 1 — Get google access token
                result.Properties.TryGetValue("access_token", out var accessToken);
                Preferences.Set("IdToken", accessToken ?? "");

                // Step 2 — Get Firebse id token 
                var firebaseToken = await GetFirebaseToken(accessToken ?? "");
                Preferences.Set("FirebaseToken", firebaseToken ?? "");

                // Step 3 — Get user info 
                var httpClient = new HttpClient();
                httpClient.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

                var response = await httpClient.GetStringAsync(
                    "https://www.googleapis.com/oauth2/v3/userinfo");

                var user = JsonSerializer.Deserialize<GoogleUser>(response);

                // Step 4 — Save the USer id 
                Preferences.Set("UserId", user?.sub ?? "");

                return user;
            }
            catch (TaskCanceledException)
            {
                Console.WriteLine("Cancelled");
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.GetType().Name}: {ex.Message}");
                return null;
            }
        }

        // conerting Google access token to Firebase ID token 
        private async Task<string?> GetFirebaseToken(string googleAccessToken)
        {
            try
            {
                var httpClient = new HttpClient();

                var payload = new
                {
                    postBody = $"access_token={googleAccessToken}&providerId=google.com",
                    requestUri = "http://localhost",
                    returnSecureToken = true
                };

                var json = JsonSerializer.Serialize(payload);
                var content = new StringContent(json,
                    System.Text.Encoding.UTF8, "application/json");

                var response = await httpClient.PostAsync(
                    $"https://identitytoolkit.googleapis.com/v1/accounts:signInWithIdp?key={ApiKey}",
                    content);

                var responseBody = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Firebase token response: {responseBody}");

                var data = JsonDocument.Parse(responseBody);
                return data.RootElement.GetProperty("idToken").GetString();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Firebase token error: {ex.Message}");
                return null;
            }
        }
    }

    public class GoogleUser
    {
        public string? name { get; set; }
        public string? email { get; set; }
        public string? picture { get; set; }
        public string? sub { get; set; }
    }
}