using Microsoft.Extensions.Logging;

namespace Lab2_6_MAUI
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
                    // Шрифт Font Awesome (иконка-сердечко в шаблоне mauiTemplate)
                    fonts.AddFont("fa-solid-900.ttf", "fa-solid-900");
                });

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
