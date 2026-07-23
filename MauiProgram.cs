using QuoteOfTheDay.Services;
using QuoteOfTheDay.ViewModels;
using QuoteOfTheDay.Views;

namespace QuoteOfTheDay;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // Services
        builder.Services.AddSingleton<DatabaseService>();
        builder.Services.AddSingleton<PreferencesService>();
        builder.Services.AddSingleton<QuoteService>();

        // ViewModels
        builder.Services.AddSingleton<HomeViewModel>();
        builder.Services.AddTransient<FavoritesViewModel>();

        // Views
        builder.Services.AddSingleton<HomePage>();
        builder.Services.AddTransient<FavoritesPage>();

        return builder.Build();
    }
}