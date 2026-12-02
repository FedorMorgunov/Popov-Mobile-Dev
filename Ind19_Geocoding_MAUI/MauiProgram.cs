using Microsoft.Extensions.Logging;

namespace Ind19_Geocoding_MAUI
{
    public static class MauiProgram
    {
        // Ключ службы карт нужен ТОЛЬКО на Windows (по документации — ключ Bing Maps).
        // На Android геокодирование работает без ключа. Если ключ есть — вставьте его сюда.
        const string MapServiceToken = "";

        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureEssentials(essentials =>
                {
                    if (!string.IsNullOrEmpty(MapServiceToken))
                    {
                        essentials.UseMapServiceToken(MapServiceToken);
                    }
                });

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
