using MauiApp1.Services;

namespace MauiApp1.Views;

public partial class BudgetPage : ContentPage
{
    public BudgetPage()
    {
        InitializeComponent();
        LoadExistingBudgets();
    }

    private void LoadExistingBudgets()
    {
        // Existing budgets load karo
        var food = BudgetService.GetBudget("Food");
        var travel = BudgetService.GetBudget("Travel");
        var shopping = BudgetService.GetBudget("Shopping");
        var bills = BudgetService.GetBudget("Bills");
        var entertainment = BudgetService.GetBudget("Entertainment");

        if (food > 0) FoodEntry.Text = food.ToString();
        if (travel > 0) TravelEntry.Text = travel.ToString();
        if (shopping > 0) ShoppingEntry.Text = shopping.ToString();
        if (bills > 0) BillsEntry.Text = bills.ToString();
        if (entertainment > 0) EntertainmentEntry.Text = entertainment.ToString();
    }

    private async void SaveBudget_Clicked(object sender, EventArgs e)
    {
        // Save karo
        if (double.TryParse(FoodEntry.Text, out double food))
            BudgetService.SetBudget("Food", food);
        else
            BudgetService.SetBudget("Food", 0);

        if (double.TryParse(TravelEntry.Text, out double travel))
            BudgetService.SetBudget("Travel", travel);
        else
            BudgetService.SetBudget("Travel", 0);

        if (double.TryParse(ShoppingEntry.Text, out double shopping))
            BudgetService.SetBudget("Shopping", shopping);
        else
            BudgetService.SetBudget("Shopping", 0);

        if (double.TryParse(BillsEntry.Text, out double bills))
            BudgetService.SetBudget("Bills", bills);
        else
            BudgetService.SetBudget("Bills", 0);

        if (double.TryParse(EntertainmentEntry.Text, out double entertainment))
            BudgetService.SetBudget("Entertainment", entertainment);
        else
            BudgetService.SetBudget("Entertainment", 0);

        await DisplayAlert("Saved ✅", "Budget limits saved successfully!", "OK");
        await Navigation.PopAsync();
    }

    private async void Back_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}