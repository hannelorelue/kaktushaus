using System.Globalization;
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
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CurrentCulture;
        CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.CurrentUICulture;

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
        services.AddHttpClient("plantnet");
        services.AddSingleton<IIdentificationService>(sp =>
            new PlantNetService(
                sp.GetRequiredService<IHttpClientFactory>().CreateClient("plantnet"),
                Secrets.PlantNetApiKey));
        services.AddSingleton(_ => new DatabaseContext(
            Path.Combine(FileSystem.AppDataDirectory, "kaktushaus.db")));
        services.AddSingleton<IPlantRepository, PlantRepository>();
        services.AddSingleton<ICareEventRepository, CareEventRepository>();
        services.AddSingleton<ILocationRepository, LocationRepository>();
#if DEBUG
        services.AddTransient<DatabaseSeeder>();
#endif

        // Use cases
        services.AddTransient<IdentifyPlantUseCase>();
        services.AddTransient<AddPlantUseCase>();
        services.AddTransient<UpdatePlantUseCase>();
        services.AddTransient<RecordCareEventUseCase>();
        services.AddTransient<BulkRecordCareEventUseCase>();

        // ViewModels
        services.AddTransient<CollectionViewModel>();
        services.AddTransient<IdentifyViewModel>();
        services.AddTransient<PlantDetailViewModel>();
        services.AddTransient<EditPlantViewModel>();
        services.AddTransient<LocationsViewModel>();
        services.AddTransient<LocationDetailViewModel>();
        services.AddTransient<LabelPreviewViewModel>();

        // Pages
        services.AddTransient<CollectionPage>();
        services.AddTransient<IdentifyPage>();
        services.AddTransient<PlantDetailPage>();
        services.AddTransient<EditPlantPage>();
        services.AddTransient<LocationsPage>();
        services.AddTransient<LocationDetailPage>();
        services.AddTransient<LabelPreviewPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
