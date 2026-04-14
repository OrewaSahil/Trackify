using MauiApp1.Database;

namespace MauiApp1.Views;

public partial class SplashPage : ContentPage
{
    public SplashPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await PlaySplashAnimation();
    }

    private async Task PlaySplashAnimation()
    {
        // Image fade in
        await SplashImage.FadeTo(1, 600, Easing.CubicOut);

        // App name slide up + fade in
        AppNameLabel.TranslationY = 30;
        await Task.WhenAll(
            AppNameLabel.FadeTo(1, 500, Easing.CubicOut),
            AppNameLabel.TranslateTo(0, 0, 500, Easing.CubicOut)
        );

        // Tagline fade in
        await TaglineLabel.FadeTo(1, 400, Easing.CubicOut);

        // 1.5 second ruko
        await Task.Delay(1500);

        // HomePage pe navigate karo
        var db = new ExpenseDatabase();
        Application.Current!.MainPage = new NavigationPage(new HomePage(db));
    }
}