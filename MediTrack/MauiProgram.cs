using MediTrack.Services;
using Plugin.LocalNotification;
namespace MediTrack
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();

            builder
                    .UseMauiApp<App>()
                    #if ANDROID
                        .UseLocalNotification()
                    #endif
                    .ConfigureFonts(fonts =>
                    {
                        fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                        fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                    });
            builder.Services.AddSingleton<MedicineDatabaseService>();
            return builder.Build();
        }
    }
}