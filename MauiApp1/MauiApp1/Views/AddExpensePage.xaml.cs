using MauiApp1.Database;
using MauiApp1.Models;

namespace MauiApp1.Views;

public partial class AddExpensePage : ContentPage
{
    private readonly ExpenseDatabase _db;


public AddExpensePage(ExpenseDatabase db)
    {
        InitializeComponent();
        _db = db;

        TypePicker.SelectedIndexChanged += TypeChanged;
        TypePicker.SelectedIndex = 0;
    }

    private async void Save_Clicked(object sender, EventArgs e)
    {
        // Title check
        if (string.IsNullOrWhiteSpace(TitleEntry.Text))
        {
            await DisplayAlert("Error", "Please enter a title!", "OK");
            return;
        }

        // Amount check
        if (string.IsNullOrWhiteSpace(AmountEntry.Text))
        {
            await DisplayAlert("Error", "Please enter an amount!", "OK");
            return;
        }

        // Amount is a valid number ?
        if (!double.TryParse(AmountEntry.Text, out double amount))
        {
            await DisplayAlert("Error", "Please enter a valid amount!", "OK");
            return;
        }

        // if amount is negative or zero
        if (amount <= 0)
        {
            await DisplayAlert("Error", "Amount must be greater than 0!", "OK");
            return;
        }

        // Category check — only for Expense type, Income will be categorized as "Income" by default
        if (TypePicker.SelectedItem?.ToString() == "Expense" &&
            CategoryPicker.SelectedItem == null)
        {
            await DisplayAlert("Error", "Please select a category!", "OK");
            return;
        }

        var expense = new Expense
        {
            Title = TitleEntry.Text,
            Category = TypePicker.SelectedItem?.ToString() == "Income"
                ? "Income"
                : CategoryPicker.SelectedItem?.ToString(),
            Amount = amount,
            Date = DatePicker.Date,
            Type = TypePicker.SelectedItem?.ToString() ?? "Expense"
        };

        await _db.AddExpense(expense);

      
        // ← BUDGET CHECK END

        await DisplayAlert("Saved", "Expense added!", "OK");
        TitleEntry.Text = "";
        AmountEntry.Text = "";
        CategoryPicker.SelectedItem = null;
        TypePicker.SelectedIndex = 0;
        DatePicker.Date = DateTime.Now;
        await Navigation.PopAsync();
    }

    private void TypeChanged(object sender, EventArgs e)
    {
        var isIncome = TypePicker.SelectedItem?.ToString() == "Income";

        CategoryPicker.IsVisible = !isIncome;

        if (!isIncome)
        {
            CategoryPicker.ItemsSource = new List<string>
        {
            "Food", "Travel", "Shopping", "Bills", "Entertainment"
        };
        }
    }

    // ---------------------------
    // Bottom Navigation Handlers
    // ---------------------------

    async void GoHome(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new HomePage(_db));
    }

    async void GoAnalytics(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new AnalyticsPage(_db));
    }

    async void GoReport(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ReportPage(_db));
    }

    async void GoSettings(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new SettingsPage());
    }

    private async void AddBtn_Clicked(object sender, EventArgs e)
    {
        await AddBtn.ScaleTo(0.9, 80);
        await AddBtn.ScaleTo(1, 80);
    }


}
