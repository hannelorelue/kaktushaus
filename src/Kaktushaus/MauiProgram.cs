using Kaktushaus.Application.Interfaces;
using Kaktushaus.Application.UseCases;
using Kaktushaus.Infrastructure.Persistence;
using Kaktushaus.Infrastructure.PlantNet;
using Kaktushaus.Pages;
using Kaktushaus.ViewModels;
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
        services.AddSingleton(_ => new DatabaseContext(
            Path.Combine(FileSystem.AppDataDirectory, "kaktushaus.db")));
        services.AddSingleton<IPlantRepository, PlantRepository>();

        // Use cases
        services.AddTransient<IdentifyPlantUseCase>();
        services.AddTransient<AddPlantUseCase>();

        // ViewModels
        services.AddTransient<CollectionViewModel>();
        services.AddTransient<IdentifyViewModel>();
        services.AddTransient<PlantDetailViewModel>();

        // Pages
        services.AddTransient<CollectionPage>();
        services.AddTransient<IdentifyPage>();
        services.AddTransient<PlantDetailPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
