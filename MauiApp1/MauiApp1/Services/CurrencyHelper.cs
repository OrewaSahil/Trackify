namespace MauiApp1.Helpers
{
    public static class CurrencyHelper
    {
        public static string GetSymbol()
        {
            var currency = Preferences.Get("Currency", "INR");
            return currency switch
            {
                "INR" => "₹",
                "USD" => "$",
                "EUR" => "€",
                "GBP" => "£",
                _ => "₹"
            };
        }

        public static string Format(double amount)
        {
            return $"{GetSymbol()}{amount:0.##}";
        }
    }
}