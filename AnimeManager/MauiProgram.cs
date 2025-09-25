using AnimeManager.Services;          // 🔹 Servicios propios (AnimeService, AuthService, etc.)
using Microsoft.Extensions.Logging;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Hosting;
using Microsoft.Maui.Hosting;

namespace AnimeManager
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();

            builder
                .UseMauiApp<App>() // App principal
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // 🔹 Necesario para BlazorWebView
            builder.Services.AddMauiBlazorWebView();

#if DEBUG
            // 🔹 Herramientas extra en modo debug
            builder.Services.AddBlazorWebViewDeveloperTools();
            builder.Logging.AddDebug();
#endif

            // ---------------------------------
            // Configuración de HttpClient
            // ---------------------------------

            // HttpClient principal para la API
            builder.Services.AddHttpClient("AnimeApi", client =>
            {
                // ⚠️ Importante: BaseAddress debe terminar en "/"
                client.BaseAddress = new Uri("https://localhost:7201/api/");
            });

            // ---------------------------------
            // Registro de servicios (Scoped)
            // ---------------------------------
            builder.Services.AddScoped<AnimeService>();
            builder.Services.AddScoped<AuthService>();
            builder.Services.AddScoped<UsuarioService>();
            builder.Services.AddScoped<TodoService>();

            return builder.Build();
        }
    }
}