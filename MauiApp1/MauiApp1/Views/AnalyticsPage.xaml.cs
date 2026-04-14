using LiveChartsCore;
using LiveChartsCore.Measure;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using MauiApp1.Database;
using MauiApp1.Helpers;
using MauiApp1.Models;
using MauiApp1.Services;
using SkiaSharp;

namespace MauiApp1.Views;

public partial class AnalyticsPage : ContentPage
{
    private readonly ExpenseDatabase _db;
    private List<Expense> allExpenses = new();

    public AnalyticsPage(ExpenseDatabase db)
    {
        InitializeComponent();
        _db = db;
    }
    private async void OnGenerateReport(object sender, EventArgs e)
    {
        try
        {
            // LOADER SHOW
            LoadingOverlay.IsVisible = true;

            ReportLabel.Text = "";

            var expenses = await _db.GetExpenses();
            var prompt = AIHelper.FormatExpenses(expenses);

            var ai = new AIReportService();
            var report = await ai.GenerateReport(prompt);

            ReportLabel.Text = report;

            // LOADER HIDE
            LoadingOverlay.IsVisible = false;

            // BOTTOM SHEET SHOW — yeh add karo
            ReportBottomSheet.IsVisible = true;
            ReportSheetFrame.TranslationY = 500;
            await ReportSheetFrame.TranslateTo(0, 0, 300, Easing.CubicOut);
        }
        catch (Exception ex)
        {
            LoadingOverlay.IsVisible = false;
            ReportLabel.Text = "Error: " + ex.Message;

            // Error pe bhi bottom sheet dikhao
            ReportBottomSheet.IsVisible = true;
            ReportSheetFrame.TranslationY = 500;
            await ReportSheetFrame.TranslateTo(0, 0, 300, Easing.CubicOut);
        }
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        allExpenses = await _db.GetExpenses() ?? new List<Expense>();

        // Fill Month Picker
        var months = allExpenses
            .Select(x => x.Date.ToString("MMMM yyyy"))
            .Distinct()
            .OrderByDescending(x => DateTime.Parse("1 " + x))
            .ToList();

        MonthPicker.ItemsSource = months;

        // Add "All Months" at top
        months.Insert(0, "All Months");

        MonthPicker.ItemsSource = months;
        MonthPicker.SelectedIndex = 0; // Default = All Months
    }

    private void MonthPicker_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (MonthPicker.SelectedItem == null)
            return;

        string selectedMonth = MonthPicker.SelectedItem.ToString();

        List<Expense> filtered;

        if (selectedMonth == "All Months")
        {
            filtered = allExpenses;
        }
        else
        {
            filtered = allExpenses
                .Where(x => x.Date.ToString("MMMM yyyy") == selectedMonth)
                .ToList();
        }

        UpdateAnalytics(filtered);
    }
    private async void CloseReport(object sender, EventArgs e)
    {
        await ReportSheetFrame.TranslateTo(0, 500, 250, Easing.CubicIn);
        ReportBottomSheet.IsVisible = false;
    }
    private void UpdateAnalytics(List<Expense> expenses)
    {
        double income = expenses
            .Where(x => x.Type == "Income")
            .Sum(x => x.Amount);

        double expense = expenses
            .Where(x => x.Type == "Expense")
            .Sum(x => x.Amount);

        double net = income - expense;

        // Summary Cards
        IncomeLabel.Text = CurrencyHelper.Format(income);
        ExpenseLabel.Text = CurrencyHelper.Format(expense);
        NetLabel.Text = CurrencyHelper.Format(net);
        NetLabel.TextColor =
            net > 0 ? Colors.LimeGreen :
            net < 0 ? Colors.IndianRed :
            Colors.White;

        // Pie Chart
        IncomeExpenseChart.Series = new ISeries[]
{
    new PieSeries<double>
    {
        Name = "Income",
        Values = new double[] { income },
        DataLabelsPosition = PolarLabelsPosition.Middle,
        DataLabelsSize = 14
    },
    new PieSeries<double>
    {
        Name = "Expense",
        Values = new double[] { expense },
        DataLabelsPosition = PolarLabelsPosition.Middle,
        DataLabelsSize = 14
    }
};
        // Category Chart
        var grouped = expenses
            .Where(x => x.Type == "Expense")
            .GroupBy(x => x.Category)
            .Select(g => new { Category = g.Key, Total = g.Sum(x => x.Amount) })
            .ToList();

        CategoryChart.Series = grouped
            .Select(g => new ColumnSeries<double>
            {
                Values = new[] { g.Total },
                Name = g.Category,
                Fill = new SolidColorPaint(SKColors.SteelBlue)
            })
            .ToArray();

        // Smooth Animation
        IncomeExpenseChart.AnimationsSpeed = TimeSpan.FromMilliseconds(600);
        CategoryChart.AnimationsSpeed = TimeSpan.FromMilliseconds(600);

        // Insight
        string insight = "";

        if (expense > income)
            insight = "⚠ You spent more than you earned this month.";
        else if (income > expense)
            insight = "🎉 Great! You saved money this month.";
        else
            insight = "😐 Your income and expenses are balanced.";

        var highestCategory = expenses
            .Where(x => x.Type == "Expense")
            .GroupBy(x => x.Category)
            .OrderByDescending(g => g.Sum(x => x.Amount))
            .FirstOrDefault();

        if (highestCategory != null)
            insight += $"\n\n💸 Highest spending: {highestCategory.Key}.";

        InsightLabel.Text = insight;

        // Dark Background
        IncomeExpenseChart.Background = null;
        CategoryChart.Background = null;
    }
    async void GoHome(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new HomePage(_db));
    }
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
    private async void AddBtn_Clicked(object sender, EventArgs e)
    {
        await AddBtn.ScaleTo(0.9, 80);
        await AddBtn.ScaleTo(1, 80);

        await Navigation.PushAsync(new AddExpensePage(_db));
    }

}