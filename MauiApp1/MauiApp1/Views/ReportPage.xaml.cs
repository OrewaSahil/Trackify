using MauiApp1.Database;
using MauiApp1.Helpers;
using MauiApp1.Models;
using PdfSharpCore.Drawing;
using PdfSharpCore.Pdf;
using System.Text;
namespace MauiApp1.Views;

public partial class ReportPage : ContentPage
{
    private readonly ExpenseDatabase _db;
    private List<Expense> allExpenses = new();

    public ReportPage(ExpenseDatabase db)
    {
        InitializeComponent();
        _db = db;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        allExpenses = await _db.GetExpenses() ?? new List<Expense>();

        // Month picker fill karo
        var months = allExpenses
            .Select(x => x.Date.ToString("MMMM yyyy"))
            .Distinct()
            .OrderByDescending(x => DateTime.Parse("1 " + x))
            .ToList();

        months.Insert(0, "All Months");
        MonthPicker.ItemsSource = months;
        MonthPicker.SelectedIndex = 0;
    }

    private void MonthPicker_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (MonthPicker.SelectedItem == null) return;

        string selected = MonthPicker.SelectedItem.ToString()!;
        var filtered = selected == "All Months"
            ? allExpenses
            : allExpenses
                .Where(x => x.Date.ToString("MMMM yyyy") == selected)
                .ToList();

        UpdateReport(filtered);
    }

    private void UpdateReport(List<Expense> expenses)
    {
        double income = expenses
            .Where(x => x.Type == "Income")
            .Sum(x => x.Amount);

        double expense = expenses
            .Where(x => x.Type == "Expense")
            .Sum(x => x.Amount);

        double savings = income - expense;

        // Summary cards
        IncomeLabel.Text = CurrencyHelper.Format(income);
        ExpenseLabel.Text = CurrencyHelper.Format(expense);
        SavingsLabel.Text = CurrencyHelper.Format(savings);
        ResultAmountLabel.Text = CurrencyHelper.Format(savings);

        if (savings > 0)
        {
            ResultLabel.Text = "You saved money this month 🎉";
            ResultAmountLabel.TextColor = Colors.LimeGreen;
        }
        else
        {
            ResultLabel.Text = "You spent more than you earned ⚠";
            ResultAmountLabel.TextColor = Colors.IndianRed;
        }

        // Highest category
        var highestCategory = expenses
            .Where(x => x.Type == "Expense")
            .GroupBy(x => x.Category)
            .OrderByDescending(g => g.Sum(x => x.Amount))
            .FirstOrDefault();

        if (highestCategory != null)
        {
            HighestCategoryLabel.Text =
    $"{highestCategory.Key} - {CurrencyHelper.Format(highestCategory.Sum(x => x.Amount))}";
            InsightLabel.Text =
                $"You spent the most on {highestCategory.Key} this month. " +
                $"Try reducing spending in this category.";
        }
        else
        {
            HighestCategoryLabel.Text = "No expenses yet";
            InsightLabel.Text = "Add some expenses to see insights!";
        }

        // Monthly summary
        SummaryLabel.Text =
      $"Total Income: {CurrencyHelper.Format(income)}\n" +
      $"Total Expense: {CurrencyHelper.Format(expense)}\n" +
      $"Savings: {CurrencyHelper.Format(savings)}"; ;

        // Top 3 categories
        var top3 = expenses
            .Where(x => x.Type == "Expense")
            .GroupBy(x => x.Category)
            .OrderByDescending(g => g.Sum(x => x.Amount))
            .Take(3)
            .ToList();

        Top1CategoryLabel.Text = top3.Count > 0 ? top3[0].Key : "—";
        Top1AmountLabel.Text = top3.Count > 0 ? CurrencyHelper.Format(top3[0].Sum(x => x.Amount)) : "";

        Top2CategoryLabel.Text = top3.Count > 1 ? top3[1].Key : "—";
        Top2AmountLabel.Text = top3.Count > 1 ? CurrencyHelper.Format(top3[1].Sum(x => x.Amount)) : "";

        Top3CategoryLabel.Text = top3.Count > 2 ? top3[2].Key : "—";
        Top3AmountLabel.Text = top3.Count > 2 ? CurrencyHelper.Format(top3[2].Sum(x => x.Amount)) : "";
    }

    // EXPORT CSV
    private async void ExportCsv_Clicked(object sender, EventArgs e)
    {
        try
        {
            var expenses = await _db.GetExpenses() ?? new List<Expense>();
            var filePath = Path.Combine(FileSystem.AppDataDirectory, "ExpenseReport.csv");

            var csv = new StringBuilder();
            csv.AppendLine("Title,Category,Type,Amount,Date");

            foreach (var item in expenses)
                csv.AppendLine($"{item.Title},{item.Category},{item.Type},{item.Amount},{item.Date:yyyy-MM-dd}");

            File.WriteAllText(filePath, csv.ToString());

            await DisplayAlert("CSV Exported", "Report saved successfully!", "OK");

            await Launcher.OpenAsync(new OpenFileRequest
            {
                File = new ReadOnlyFile(filePath)
            });
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    // EXPORT PDF
    private async void ExportPdf_Clicked(object sender, EventArgs e)
    {
        try
        {
            var expenses = await _db.GetExpenses() ?? new List<Expense>();
            var filePath = Path.Combine(FileSystem.AppDataDirectory, "ExpenseReport.pdf");

            // PDF document banao
            var document = new PdfSharpCore.Pdf.PdfDocument();
            document.Info.Title = "Expense Report";

            var page = document.AddPage();
            var gfx = PdfSharpCore.Drawing.XGraphics.FromPdfPage(page);

            // Fonts
            // "Arial" ki jagah "OpenSans" use karo
            var titleFont = new PdfSharpCore.Drawing.XFont("OpenSans", 20, PdfSharpCore.Drawing.XFontStyle.Bold);
            var headingFont = new PdfSharpCore.Drawing.XFont("OpenSans", 13, PdfSharpCore.Drawing.XFontStyle.Bold);
            var normalFont = new PdfSharpCore.Drawing.XFont("OpenSans", 11, PdfSharpCore.Drawing.XFontStyle.Regular);
            var smallFont = new PdfSharpCore.Drawing.XFont("OpenSans", 10, PdfSharpCore.Drawing.XFontStyle.Regular);

            // Colors
            var primaryColor = PdfSharpCore.Drawing.XColor.FromArgb(99, 102, 241);
            var greenColor = PdfSharpCore.Drawing.XColor.FromArgb(34, 197, 94);
            var redColor = PdfSharpCore.Drawing.XColor.FromArgb(239, 68, 68);
            var grayColor = PdfSharpCore.Drawing.XColor.FromArgb(100, 116, 139);
            var bgColor = PdfSharpCore.Drawing.XColor.FromArgb(30, 41, 59);

            double y = 40;
            double margin = 40;
            double width = page.Width - margin * 2;

            // Header background
            gfx.DrawRectangle(
                new PdfSharpCore.Drawing.XSolidBrush(primaryColor),
                margin, y, width, 50);

            // Title
            gfx.DrawString("Expense Report",
                titleFont,
                PdfSharpCore.Drawing.XBrushes.White,
                new PdfSharpCore.Drawing.XRect(margin, y, width, 50),
                PdfSharpCore.Drawing.XStringFormats.Center);

            y += 60;

            // Date
            gfx.DrawString($"Generated: {DateTime.Now:dd MMM yyyy}",
                smallFont,
                new PdfSharpCore.Drawing.XSolidBrush(grayColor),
                margin, y);

            y += 30;

            // Summary section
            double income = expenses.Where(x => x.Type == "Income").Sum(x => x.Amount);
            double expense = expenses.Where(x => x.Type == "Expense").Sum(x => x.Amount);
            double savings = income - expense;

            // Summary boxes
            double boxWidth = (width - 20) / 3;

            // Income box
            gfx.DrawRectangle(
                new PdfSharpCore.Drawing.XSolidBrush(PdfSharpCore.Drawing.XColor.FromArgb(6, 78, 59)),
                margin, y, boxWidth, 50);
            gfx.DrawString("Income", smallFont, PdfSharpCore.Drawing.XBrushes.White,
                new PdfSharpCore.Drawing.XRect(margin, y, boxWidth, 25), PdfSharpCore.Drawing.XStringFormats.Center);
            gfx.DrawString($"Rs.{income}", headingFont,
                new PdfSharpCore.Drawing.XSolidBrush(PdfSharpCore.Drawing.XColor.FromArgb(167, 243, 208)),
                new PdfSharpCore.Drawing.XRect(margin, y + 25, boxWidth, 25), PdfSharpCore.Drawing.XStringFormats.Center);

            // Expense box
            gfx.DrawRectangle(
                new PdfSharpCore.Drawing.XSolidBrush(PdfSharpCore.Drawing.XColor.FromArgb(127, 29, 29)),
                margin + boxWidth + 10, y, boxWidth, 50);
            gfx.DrawString("Expense", smallFont, PdfSharpCore.Drawing.XBrushes.White,
                new PdfSharpCore.Drawing.XRect(margin + boxWidth + 10, y, boxWidth, 25), PdfSharpCore.Drawing.XStringFormats.Center);
            gfx.DrawString($"Rs.{expense}", headingFont,
                new PdfSharpCore.Drawing.XSolidBrush(PdfSharpCore.Drawing.XColor.FromArgb(254, 202, 202)),
                new PdfSharpCore.Drawing.XRect(margin + boxWidth + 10, y + 25, boxWidth, 25), PdfSharpCore.Drawing.XStringFormats.Center);

            // Savings box
            gfx.DrawRectangle(
                new PdfSharpCore.Drawing.XSolidBrush(PdfSharpCore.Drawing.XColor.FromArgb(30, 27, 75)),
                margin + (boxWidth + 10) * 2, y, boxWidth, 50);
            gfx.DrawString("Savings", smallFont, PdfSharpCore.Drawing.XBrushes.White,
                new PdfSharpCore.Drawing.XRect(margin + (boxWidth + 10) * 2, y, boxWidth, 25), PdfSharpCore.Drawing.XStringFormats.Center);
            gfx.DrawString($"Rs.{savings}", headingFont,
                new PdfSharpCore.Drawing.XSolidBrush(PdfSharpCore.Drawing.XColor.FromArgb(199, 210, 254)),
                new PdfSharpCore.Drawing.XRect(margin + (boxWidth + 10) * 2, y + 25, boxWidth, 25), PdfSharpCore.Drawing.XStringFormats.Center);

            y += 70;

            // Table header
            gfx.DrawRectangle(
                new PdfSharpCore.Drawing.XSolidBrush(bgColor),
                margin, y, width, 25);

            gfx.DrawString("Title", headingFont, PdfSharpCore.Drawing.XBrushes.White,
                margin + 5, y + 17);
            gfx.DrawString("Category", headingFont, PdfSharpCore.Drawing.XBrushes.White,
                margin + 150, y + 17);
            gfx.DrawString("Type", headingFont, PdfSharpCore.Drawing.XBrushes.White,
                margin + 280, y + 17);
            gfx.DrawString("Amount", headingFont, PdfSharpCore.Drawing.XBrushes.White,
                margin + 360, y + 17);
            gfx.DrawString("Date", headingFont, PdfSharpCore.Drawing.XBrushes.White,
                margin + 450, y + 17);

            y += 30;

            // Table rows
            bool alternate = false;
            foreach (var item in expenses.OrderByDescending(x => x.Date))
            {
                // New page agar space kam ho
                if (y > page.Height - 60)
                {
                    page = document.AddPage();
                    gfx = PdfSharpCore.Drawing.XGraphics.FromPdfPage(page);
                    y = 40;
                }

                if (alternate)
                {
                    gfx.DrawRectangle(
                        new PdfSharpCore.Drawing.XSolidBrush(
                            PdfSharpCore.Drawing.XColor.FromArgb(241, 245, 249)),
                        margin, y - 5, width, 20);
                }

                gfx.DrawString(item.Title ?? "", normalFont,
                    PdfSharpCore.Drawing.XBrushes.Black, margin + 5, y + 10);
                gfx.DrawString(item.Category ?? "", normalFont,
                    PdfSharpCore.Drawing.XBrushes.Black, margin + 150, y + 10);

                var typeColor = item.Type == "Income" ? greenColor : redColor;
                gfx.DrawString(item.Type ?? "", normalFont,
                    new PdfSharpCore.Drawing.XSolidBrush(typeColor), margin + 280, y + 10);

                gfx.DrawString($"Rs.{item.Amount}", normalFont,
                    PdfSharpCore.Drawing.XBrushes.Black, margin + 360, y + 10);
                gfx.DrawString(item.Date.ToString("dd MMM yyyy"), normalFont,
                    PdfSharpCore.Drawing.XBrushes.Black, margin + 450, y + 10);

                y += 22;
                alternate = !alternate;
            }

            // Save
            document.Save(filePath);

            await DisplayAlert("PDF Exported", "Report saved successfully!", "OK");

            await Launcher.OpenAsync(new OpenFileRequest
            {
                File = new ReadOnlyFile(filePath)
            });
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    // BOTTOM NAVIGATION
    async void GoHome(object sender, EventArgs e) =>
        await Navigation.PushAsync(new HomePage(_db));

    async void GoAdd(object sender, EventArgs e) =>
        await Navigation.PushAsync(new AddExpensePage(_db));

    async void GoAnalytics(object sender, EventArgs e) =>
        await Navigation.PushAsync(new AnalyticsPage(_db));

    async void GoReport(object sender, EventArgs e) =>
        await Navigation.PushAsync(new ReportPage(_db));

    async void GoSettings(object sender, EventArgs e) =>
        await Navigation.PushAsync(new SettingsPage());

    private async void AddBtn_Clicked(object sender, EventArgs e) =>
        await Navigation.PushAsync(new AddExpensePage(_db));
}