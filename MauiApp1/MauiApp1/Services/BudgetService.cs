namespace MauiApp1.Services
{
    public static class BudgetService
    {
        private static readonly List<string> Categories = new()
        {
            "Food", "Travel", "Shopping", "Bills", "Entertainment"
        };

        // Budget save karo
        public static void SetBudget(string category, double amount)
        {
            Preferences.Set($"Budget_{category}", amount);
        }

        // Budget get karo
        public static double GetBudget(string category)
        {
            return Preferences.Get($"Budget_{category}", 0.0);
        }

        // Sari categories ki budgets
        public static Dictionary<string, double> GetAllBudgets()
        {
            var budgets = new Dictionary<string, double>();
            foreach (var cat in Categories)
                budgets[cat] = GetBudget(cat);
            return budgets;
        }

        // Check karo budget status
        public static (bool isWarning, bool isExceeded) CheckBudget(
            string category, double spent)
        {
            var budget = GetBudget(category);
            if (budget <= 0) return (false, false);

            var percentage = (spent / budget) * 100;
            return (percentage >= 80 && percentage < 100, percentage >= 100);
        }
    }
}