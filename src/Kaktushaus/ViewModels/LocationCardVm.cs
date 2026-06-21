using CommunityToolkit.Mvvm.ComponentModel;
using Location = Kaktushaus.Domain.Models.Location;
using CommunityToolkit.Mvvm.Input;
using Kaktushaus.Domain.Models;
using Kaktushaus.Resources.Strings;

namespace Kaktushaus.ViewModels;

public partial class LocationCardVm(Location location, int plantCount, LocationsViewModel parent)
    : ObservableObject
{
    public Location Location { get; } = location;
    public string Name => Location.Name;
    public int PlantCount { get; } = plantCount;
    public string PlantCountText => string.Format(AppResources.PlantsCount, PlantCount);

    [RelayCommand]
    private Task WaterAllAsync() => parent.BulkCareAsync(Location, CareEventType.Watering);

    [RelayCommand]
    private Task FertiliseAllAsync() => parent.BulkCareAsync(Location, CareEventType.Fertilising);

    [RelayCommand]
    private Task OpenAsync() => parent.OpenLocationAsync(Location);

    [RelayCommand]
    private Task RenameAsync() => parent.RenameLocationAsync(Location);

    [RelayCommand]
    private Task DeleteAsync() => parent.DeleteLocationAsync(Location);
}
