using Kaktushaus.Application.Interfaces;
using Kaktushaus.Application.UseCases;
using Kaktushaus.Infrastructure.Persistence;
using Kaktushaus.Infrastructure.PlantNet;
using Microsoft.Extensions.Logging;

namespace Kaktushaus;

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

        var services = builder.Services;

        // Infrastructure
        services.AddHttpClient<IIdentificationService, PlantNetService>();
        services.AddSingleton<IPlantRepository, PlantRepository>();

        // Use cases
        services.AddTransient<IdentifyPlantUseCase>();
        services.AddTransient<AddPlantUseCase>();

        // Pages
        services.AddTransient<MainPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
