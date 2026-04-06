using MauiApp1.Database;
using MauiApp1.Views;

namespace MauiApp1;

public partial class App : Application
{
    public App(HomePage home)
    {
        InitializeComponent();

        bool darkMode = true;

#if ANDROID || IOS
        // Real implementation (mobile)
        darkMode = Preferences.Get("DarkMode", true);
#else
        // Windows fallback (no crash)
        darkMode = true;
#endif

        Application.Current.UserAppTheme =
            darkMode ? AppTheme.Dark : AppTheme.Light;

        MainPage = new NavigationPage(home);
    }
}
