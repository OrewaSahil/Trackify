using LiveChartsCore.SkiaSharpView.Maui;
using MauiApp1.Database;
using MauiApp1.Services;
using MauiApp1.Views;
using Microsoft.Extensions.Logging;
using PdfSharpCore.Fonts;
using SkiaSharp.Views.Maui.Controls.Hosting;

namespace MauiApp1
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()

        {
            GlobalFontSettings.FontResolver = new MauiFontResolver();

            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseSkiaSharp()
                .UseLiveCharts()
                
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });
            builder.Services.AddSingleton<ExpenseDatabase>();
            builder.Services.AddTransient<App>();
#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}