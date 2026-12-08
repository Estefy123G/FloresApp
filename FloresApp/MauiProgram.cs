using FloresApp.Services;
using Microsoft.Extensions.Logging;

namespace FloresApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>();

        // Una sola instancia del servicio (una sola conexión SQLite) para toda la app
        builder.Services.AddSingleton<FincaService>();

#if DEBUG
        builder.Logging.AddDebug();
#endif
        return builder.Build();
    }
}
