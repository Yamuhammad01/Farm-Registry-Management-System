using FarmRegistry.Core.Repository;
using FarmRegistry.Core.Services;
using FarmRegistry.Maui.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using FarmRegistry.Maui.Pages;
using FarmRegistry.Maui.Services;

namespace FarmRegistry.Maui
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
                });
           builder.Services.AddDbContext<FarmRegistryDbContext>(options =>
    options.UseSqlServer("Server=DESKTOP-2PC1NCD;Database=Farm-Registry-Db; Trusted_Connection=True;TrustServerCertificate=True"));



            builder.Services.AddScoped<FarmerService>();
            builder.Services.AddScoped<AlertService>();

            builder.Services.AddTransient<RegisterViewModel>();
            builder.Services.AddTransient<RegisterPage>();

            builder.Services.AddScoped<FarmersViewModel>();
            builder.Services.AddScoped<FarmersPage>();

            builder.Services.AddTransient<EditFarmerPage>();
            builder.Services.AddTransient<EditFarmerViewModel>();

            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<LoginViewModel>();

            Routing.RegisterRoute(nameof(EditFarmerPage), typeof(EditFarmerPage));

            // Global exception handler
            AppDomain.CurrentDomain.UnhandledException += (sender, e) =>
            {
                var ex = e.ExceptionObject as Exception;
                System.Diagnostics.Debug.WriteLine($"Unhandled Exception: {ex}");
            };

            TaskScheduler.UnobservedTaskException += (sender, e) =>
            {
                System.Diagnostics.Debug.WriteLine($"Unobserved Task Exception: {e.Exception}");
                e.SetObserved();
            };



#if DEBUG       


            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
