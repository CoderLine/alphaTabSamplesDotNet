using AlphaTab.Maui;
using AlphaTab.Samples.Maui.ViewModels;
using AlphaTab.Samples.Maui.Views;

namespace AlphaTab.Samples.Maui;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>().UseAlphaTab();

        // One view model for the whole app: it owns the engine, so pushing and popping pages keeps the song playing.
        builder.Services.AddSingleton<PlayerViewModel>();
        builder.Services.AddTransient<ScorePage>();
        builder.Services.AddTransient<DetailsPage>();
        return builder.Build();
    }
}
