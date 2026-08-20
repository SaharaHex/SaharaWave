using Microsoft.Extensions.Logging;
using SaharaWave.Services;

namespace SaharaWave
{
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
                    fonts.AddFont("MaterialIcons-Regular.ttf", "MaterialIcons");
                });

#if DEBUG
            builder.Logging.AddDebug();
#endif

            // Register global audio engine
            builder.Services.AddSingleton<AudioService>();

            // Build the app FIRST
            var mauiApp = builder.Build();

            // Inject DI services into App
            App.Services = mauiApp.Services;

            return mauiApp;
        }
    }
}
