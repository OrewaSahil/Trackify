using MauiApp1.Database;
using MauiApp1.Services;
using Microsoft.Maui.Storage;

namespace MauiApp1.Views;

public partial class SettingsPage : ContentPage
{
    private readonly ExpenseDatabase _db;
   // private readonly GoogleLoginService _googleLogin = new GoogleLoginService();

    public SettingsPage()
    {
        InitializeComponent();
        _db = new ExpenseDatabase();
        LoadSettings();
    }

    void LoadSettings()
    {
        DarkModeSwitch.IsToggled = Preferences.Get("DarkMode", true);
        NotificationSwitch.IsToggled = Preferences.Get("Notifications", true);
        CurrencyPicker.SelectedItem = Preferences.Get("Currency", "INR");

        if (Preferences.Get("IsLoggedIn", false))
        {
            var name = Preferences.Get("UserName", "");
            ShowLoggedInUI(name);
        }
    }

    private void DarkModeSwitch_Toggled(object sender, ToggledEventArgs e)
    {
        Preferences.Set("DarkMode", e.Value);
        Application.Current.UserAppTheme = e.Value ? AppTheme.Dark : AppTheme.Light;
    }

    private void NotificationSwitch_Toggled(object sender, ToggledEventArgs e)
    {
        Preferences.Set("Notifications", e.Value);

        if (e.Value)
        {
            MauiApp1.Services.NotificationScheduler.Schedule();
            DisplayAlert("Notifications On",
                "You will get a daily reminder at 8 PM!", "OK");
        }
        else
        {
            MauiApp1.Services.NotificationScheduler.Cancel();
            DisplayAlert("Notifications Off",
                "Daily reminders turned off.", "OK");
        }
    }

    private void CurrencyPicker_SelectedIndexChanged(object sender, EventArgs e)
    {
        Preferences.Set("Currency", CurrencyPicker.SelectedItem.ToString());
    }

    private async void OnGoogleLoginClicked(object sender, EventArgs e)
{
    try
    {
        var googleLogin = new MauiApp1.Services.GoogleLoginService();
        var user = await googleLogin.SignInAsync();

        if (user != null)
        {
                // Login success ke baad save karo
                Preferences.Set("IsLoggedIn", true);
                Preferences.Set("UserName", user.name);
                Preferences.Set("UserEmail", user.email);
                // Button text change karo
                ShowLoggedInUI(user.name ?? "");
                await DisplayAlert("Success", $"Welcome {user.name}!", "OK");
                await DisplayAlert("Success", $"Welcome {user.name}\n{user.email}", "OK");
        }
        else
        {
            await DisplayAlert("Error", "Login failed or cancelled", "OK");
        }
    }
    catch (Exception ex)
    {
        await DisplayAlert("Exception", $"{ex.GetType().Name}: {ex.Message}", "OK");
    }
}
    private async void ResetData_Clicked(object sender, EventArgs e)
    {
        var db = new ExpenseDatabase();
        int count = await db.GetExpenseCount();

        if (count == 0)
        {
            await DisplayAlert("Nothing to delete", "There are no expenses stored.", "OK");
            return;
        }

        bool confirm = await DisplayAlert(
            "Delete Data",
            $"This will delete {count} expenses permanently.",
            "Delete", "Cancel");

        if (!confirm) return;

        await db.DeleteAllExpenses();
        await DisplayAlert("Done", "All expense data deleted.", "OK");
    }

    private async void About_Clicked(object sender, EventArgs e)
    {
        await DisplayAlert(
            "About Trackify",
            "📱 Trackify - Expense Tracker\n" +
            "Version 1.0.0\n\n" +

            "A simple and powerful app to track your\n" +
            "daily income and expenses.\n\n" +

            "✦ Features:\n" +
            "• Track income & expenses\n" +
            "• Analytics & charts\n" +
            "• AI-powered reports\n" +
            "• Cloud backup & restore\n" +
            "• Google Sign-In\n\n" +

            "─────────────────────\n" +
            "Project Credits and Acknowledgements:\n" +
            "─────────────────────\n" +
            "• Microsoft .NET MAUI — Cross platform UI\n" +
            "• SQLite — Local database\n" +
            "• Firebase Firestore — Cloud backup\n" +
            "• Google OAuth — Authentication\n" +
            "• LiveCharts2 — Charts & analytics\n" +
            "• Gemini 2.5 Flash - AI Report\n" +
            "• PdfSharpCore — PDF export\n" +

            "─────────────────────\n" +
            "👨‍💻 Developer:\n" +
            "─────────────────────\n" +
            "Davinder\n" +
            "📧 sahilkumar1674@gmail.com\n\n" +

            "© 2026 Trackify.\n" +
            "All rights reserved.",
            "OK");
    }

    private async void Contact_Clicked(object sender, EventArgs e)
    {
        try
        {
            // Email app will directly open with pre filled details
            var email = new EmailMessage
            {
                Subject = "Trackify App - Support Request",
                Body = "Hi Sahil,\n\nI need help with...\n\n",
                To = new List<string> { "sahilkumar1674@gmail.com" }
            };

            await Email.Default.ComposeAsync(email);
        }
        catch (Exception)
        {
            // if user did not have email app this msg will pop up 
            await DisplayAlert(
                "Contact Support",
                "📧 Email us at:\nsahilkumar1674@gmail.com\n\n" +
                "We typically respond within 24 hours.",
                "OK");
        }
    }

    private async void Share_Clicked(object sender, EventArgs e)
    {
        await Share.RequestAsync(new ShareTextRequest
        {
            Title = "Trackify - Expense Tracker",
            Text = "Hey! Check out Trackify — a simple and smart expense tracker app! 💰\n\n" +
                   "✦ Track income & expenses\n" +
                   "✦ AI-powered reports\n" +
                   "✦ Cloud backup\n\n" +
                   "Download now: https://play.google.com/store/apps/details?id=com.companyname.mauiapp1"
        });
    }
    async void GoHome(object sender, EventArgs e) =>
        await Navigation.PushAsync(new HomePage(_db));

    async void GoAnalytics(object sender, EventArgs e) =>
        await Navigation.PushAsync(new AnalyticsPage(_db));

    async void GoReport(object sender, EventArgs e) =>
        await Navigation.PushAsync(new ReportPage(_db));

    async void GoSettings(object sender, EventArgs e) { }

    private async void AddBtn_Clicked(object sender, EventArgs e) =>
        await Navigation.PushAsync(new AddExpensePage(_db));
    private async void BackupNow_Clicked(object sender, EventArgs e)
    {
        var userId = Preferences.Get("UserId", "");
        var idToken = Preferences.Get("FirebaseToken", "");

        if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(idToken))
        {
            await DisplayAlert("Error", "Log in first to use Restore!", "OK");
            return;
        }

        try
        {
            var expenses = await _db.GetAllExpenses();
            var firestore = new FirestoreService();
            var success = await firestore.BackupExpenses(userId, idToken, expenses);

            if (success)
                await DisplayAlert("Success",
                    $"{expenses.Count} expenses are Backed up on Cloud!", "OK");
            else
                await DisplayAlert("Error", "Backup failed!", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }
    void ShowLoggedInUI(string name)
    {
        GoogleLoginBtn.IsVisible = false;
        UserInfoLayout.IsVisible = true;
        LogoutBtn.IsVisible = true;
        CloudSyncFrame.IsVisible = true;
        UserNameLabel.Text = name;
        UserInitialLabel.Text = name.Length > 0 ? name[0].ToString().ToUpper() : "?";
    }
    private async void Logout_Clicked(object sender, EventArgs e)
    {
        bool confirm = await DisplayAlert("Logout", "Do You Really want to Log out ?", "Yes", "No");
        if (!confirm) return;

        Preferences.Set("IsLoggedIn", false);
        Preferences.Set("UserName", "");
        Preferences.Set("UserEmail", "");
        Preferences.Set("UserId", "");
        Preferences.Set("IdToken", "");
        Preferences.Set("FirebaseToken", "");
        GoogleLoginBtn.IsVisible = true;
        GoogleLoginBtn.Text = "Sign in with Google";
        GoogleLoginBtn.BackgroundColor = Color.FromArgb("#6366F1");
        UserInfoLayout.IsVisible = false;
        LogoutBtn.IsVisible = false;
        CloudSyncFrame.IsVisible = false;

        await DisplayAlert("Done", "Logout successful!", "OK");
    }
    private async void Restore_Clicked(object sender, EventArgs e)
    {
        var userId = Preferences.Get("UserId", "");
        var idToken = Preferences.Get("FirebaseToken", "");

        if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(idToken))
        {
            await DisplayAlert("Error", "Please log in first to use the Restore option!", "OK");
            return;
        }

        bool confirm = await DisplayAlert(
            "Restore",
            "This will overwrite the Local data. Continue?",
            "Yes", "No");

        if (!confirm) return;

        try
        {
            var firestore = new FirestoreService();
            var expenses = await firestore.RestoreExpenses(userId, idToken);

            if (expenses == null || expenses.Count == 0)
            {
                await DisplayAlert("Info", "No Backup found !", "OK");
                return;
            }

            await _db.DeleteAllExpenses();
            foreach (var expense in expenses)
                await _db.AddExpense(expense);

            await DisplayAlert("Success",
                $"{expenses.Count} expenses are Restored!", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }

    }

}