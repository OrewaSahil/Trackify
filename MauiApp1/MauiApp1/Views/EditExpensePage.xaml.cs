using MauiApp1.Database;
using MauiApp1.Models;

namespace MauiApp1.Views;

public partial class EditExpensePage : ContentPage
{
    private readonly ExpenseDatabase _db;
    private readonly Expense _expense;

    public EditExpensePage(ExpenseDatabase db, Expense expense)
    {
        InitializeComponent();
        _db = db;
        _expense = expense;

        // Existing data load karo
        TitleEntry.Text = expense.Title;
        AmountEntry.Text = expense.Amount.ToString();
        DatePicker.Date = expense.Date;
        TypePicker.SelectedItem = expense.Type;

        if (expense.Type == "Expense")
            CategoryPicker.SelectedItem = expense.Category;
        else
            CategoryPicker.IsVisible = false;
    }

    private void TypeChanged(object sender, EventArgs e)
    {
        var isIncome = TypePicker.SelectedItem?.ToString() == "Income";
        CategoryPicker.IsVisible = !isIncome;
    }

    private async void Update_Clicked(object sender, EventArgs e)
    {
        // Validation
        if (string.IsNullOrWhiteSpace(TitleEntry.Text))
        {
            await DisplayAlert("Error", "Please enter a title!", "OK");
            return;
        }

        if (!double.TryParse(AmountEntry.Text, out double amount) || amount <= 0)
        {
            await DisplayAlert("Error", "Please enter a valid amount greater than 0!", "OK");
            return;
        }

        if (TypePicker.SelectedItem?.ToString() == "Expense" &&
            CategoryPicker.SelectedItem == null)
        {
            await DisplayAlert("Error", "Please select a category!", "OK");
            return;
        }

        // Update karo
        _expense.Title = TitleEntry.Text;
        _expense.Amount = amount;
        _expense.Date = DatePicker.Date;
        _expense.Type = TypePicker.SelectedItem?.ToString() ?? "Expense";
        _expense.Category = TypePicker.SelectedItem?.ToString() == "Income"
            ? "Income"
            : CategoryPicker.SelectedItem?.ToString();

        await _db.UpdateExpense(_expense);
        await DisplayAlert("Updated ✅", "Expense updated successfully!", "OK");
        await Navigation.PopAsync();
    }

    private async void Delete_Clicked(object sender, EventArgs e)
    {
        bool confirm = await DisplayAlert(
            "Delete",
            $"Delete \"{_expense.Title}\"?",
            "Delete", "Cancel");

        if (!confirm) return;

        await _db.DeleteExpense(_expense);
        await Navigation.PopAsync();
    }
}