using FinApp.Models;
using FinApp.Services;
using Microsoft.Extensions.Logging;

namespace FinApp;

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

        builder.Services.AddTransient<UserService>();
        builder.Services.AddSingleton<User>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}