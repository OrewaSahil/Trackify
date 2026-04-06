using MauiApp1.Models;

public static class AIHelper
{
    public static string FormatExpenses(List<Expense> expenses)
    {
        if (expenses == null || expenses.Count == 0)
            return "No expense data available.";

        var grouped = expenses
            .GroupBy(e => e.Category)
            .Select(g => $"{g.Key}: {g.Sum(x => x.Amount)}");

        return $@"
Analyze this monthly expense data (in INR):

{string.Join("\n", grouped)}

---

Generate a clean financial report in this format:

Monthly Expense Summary:
Total Spending:
Key Observation:

Category Breakdown:
(List categories with amounts)
Highest Spending Category:

Spending Insights:
(2-3 short insights)

Smart Suggestions:
(3-4 practical tips)

Final Advice:
(1 short line)

---

Rules:
- No markdown
- No symbols like *, #, or emojis
- Keep it clean and readable
- Keep response under 120 words
";
    }
}