namespace MauiApp1.Models;

public class ExpenseGroup : List<Expense>
{
    public string Month { get; set; }
    public double BudgetLimit { get; set; }

    public ExpenseGroup(string month, IEnumerable<Expense> expenses) : base(expenses)
    {
        Month = month;
    }
}