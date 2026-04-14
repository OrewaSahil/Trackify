using MauiApp1.Database;
using MauiApp1.Views;

namespace MauiApp1;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        bool darkMode = true;
#if ANDROID || IOS
        darkMode = Preferences.Get("DarkMode", true);
#else
        darkMode = true;
#endif
        Application.Current!.UserAppTheme =
            darkMode ? AppTheme.Dark : AppTheme.Light;

        MainPage = new NavigationPage(new SplashPage());
    }
}