using Microsoft.Extensions.Logging;
using Demo.ApiClient.IoC;
using ZXing.Net.Maui.Controls;

namespace Demo.MauiapiConsumer
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseBarcodeReader()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // 1. Registro de tu API Service (Asegúrate de que el puerto 5039 sea el correcto)
            builder.Services.AddDemoApiClientService(options =>
            {
                //options.ApiBaseAddress = "http://localhost:5039/";
                options.ApiBaseAddress = "http://kelwuin-001-site1.qtempurl.com/" +
                ""; // Cambia esto por la IP de tu máquina si estás usando un emulador   
            });

            // 2. Registro de las Páginas (Necesario para que la Inyección de Dependencias funcione)
            builder.Services.AddSingleton<MainPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            // 3. SOLO UN RETURN al final de todo
            return builder.Build();
        }
    }
}

