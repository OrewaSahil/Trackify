using MauiApp1.Database;
using MauiApp1.Helpers;
using MauiApp1.Models;
using System.Collections.ObjectModel;

namespace MauiApp1.Views;

public class ExpenseGroup : ObservableCollection<Expense>
{
    public string Month { get; }

    public ExpenseGroup(string month, IEnumerable<Expense> expenses) : base(expenses)
    {
        Month = month;
    }
}

public partial class HomePage : ContentPage
{
    private readonly ExpenseDatabase _db;
    private List<Expense> expenses = new();

    public HomePage(ExpenseDatabase db)
    {
        InitializeComponent();
        _db = db;
      
    }

    // ✅ Floating Add button
    private async void AddBtn_Clicked(object sender, EventArgs e)
    {
        await AddBtn.ScaleTo(0.9, 80);
        await AddBtn.ScaleTo(1, 80);

        await Navigation.PushAsync(new AddExpensePage(_db));
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (_db == null || ExpenseList == null)
            return;

        expenses = await _db.GetExpenses() ?? new List<Expense>();

        RefreshUI(expenses);
        var balanceCard = (VisualElement)((VerticalStackLayout)
        ((ScrollView)((Grid)Content).Children[0]).Content).Children[1];



        AddBtn.Scale = 0.8;
        await AddBtn.ScaleTo(1, 250, Easing.CubicOut);
    }
    

    private async void RefreshUI(List<Expense> source)
    {
        var grouped = source
            .OrderByDescending(x => x.Date)
            .GroupBy(x => x.Date.ToString("MMMM yyyy"))
            .Select(g => new ExpenseGroup(g.Key, g.ToList()))
            .ToList();

        ExpenseList.ItemsSource = grouped;

        var income = source.Where(x => x.Type == "Income").Sum(x => x.Amount);
        var expense = source.Where(x => x.Type == "Expense").Sum(x => x.Amount);

        double total = income - expense;

        BalanceLabel.Text = CurrencyHelper.Format(total);
        TotalIncomeLabel.Text = CurrencyHelper.Format(income);
        TotalExpenseLabel.Text = CurrencyHelper.Format(expense);
        if (total > 0)
            BalanceLabel.TextColor = Colors.LimeGreen;
        else if (total < 0)
            BalanceLabel.TextColor = Colors.IndianRed;
        else
            BalanceLabel.TextColor = Colors.White;
        await BalanceLabel.ScaleTo(1.1, 120);
        await BalanceLabel.ScaleTo(1, 120);


        if (source.Count == 0)
        {
            EmptyStateLayout.IsVisible = true;
            ExpenseList.IsVisible = false;
        }
        else
        {
            EmptyStateLayout.IsVisible = false;
            ExpenseList.IsVisible = true;
        }
        ExpenseList.Opacity = 0;
        await ExpenseList.FadeTo(1, 300, Easing.CubicOut);

    }


    private async void DeleteExpense(object sender, EventArgs e)
    {
        Expense expense = null;

        if (sender is Button btn)
            expense = btn.BindingContext as Expense;

        if (sender is SwipeItem swipe)
            expense = swipe.BindingContext as Expense;

        if (expense == null)
            return;

        bool confirm = await DisplayAlert(
            "Delete Expense",
            $"Delete \"{expense.Title}\" ?",
            "Delete",
            "Cancel");

        if (!confirm)
            return;

        await _db.DeleteExpense(expense);

        expenses.Remove(expense);

        RefreshUI(expenses);
    }

    private void Search_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (expenses == null)
            return;

        var keyword = e.NewTextValue?.ToLower() ?? "";

        if (string.IsNullOrWhiteSpace(keyword))
        {
            RefreshUI(expenses);
            return;
        }

        var filtered = expenses.Where(x =>
            (x.Title ?? "").ToLower().Contains(keyword) ||
            (x.Category ?? "").ToLower().Contains(keyword)
        ).ToList();

        RefreshUI(filtered);
    }

    // ✅ Dashboard navigation (FIXED)
    async void GoAdd(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new AddExpensePage(_db));
    }

    async void GoAnalytics(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new AnalyticsPage(_db));
    }

    async void GoSettings(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new SettingsPage());
    }
    async void GoReport(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ReportPage(_db));
    }
    // SetBudget button handler 
    private async void SetBudget_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new BudgetPage());
    }
    private async void EditExpense_Tapped(object sender, EventArgs e)
    {
        if (sender is Frame frame && frame.BindingContext is Expense expense)
        {
            await Navigation.PushAsync(new EditExpensePage(_db, expense));
        }
    }
}