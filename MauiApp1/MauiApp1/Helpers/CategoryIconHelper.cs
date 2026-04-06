namespace MauiApp1.Helpers;

public static class CategoryIconHelper
{
    public static string GetIcon(string category)
    {
        return category switch
        {
            "Food" => "🍔",
            "Travel" => "🚗",
            "Shopping" => "🛍",
            "Bills" => "🧾",
            "Entertainment" => "🎮",
            _ => "💸"
        };
    }
}