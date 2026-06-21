using CommunityToolkit.Mvvm.ComponentModel;
using Location = Kaktushaus.Domain.Models.Location;
using CommunityToolkit.Mvvm.Input;
using Kaktushaus.Application.Interfaces;
using Kaktushaus.Application.UseCases;
using Kaktushaus.Domain.Models;
using Kaktushaus.Resources.Strings;
using System.Collections.ObjectModel;

namespace Kaktushaus.ViewModels;

public partial class LocationsViewModel(
    ILocationRepository locationRepo,
    IPlantRepository plantRepo,
    BulkRecordCareEventUseCase bulkCareUseCase) : ObservableObject
{
    [ObservableProperty]
    private bool _isLoading;

    public ObservableCollection<LocationCardVm> LocationCards { get; } = [];

    [RelayCommand]
    public async Task LoadAsync()
    {
        IsLoading = true;
        try
        {
            var locations = (await locationRepo.GetAllAsync()).ToList();
            var allPlants = (await plantRepo.GetAllAsync()).ToList();

            LocationCards.Clear();
            foreach (var loc in locations)
            {
                var count = allPlants.Count(p => p.LocationId == loc.Id);
                LocationCards.Add(new LocationCardVm(loc, count, this));
            }
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task AddLocationAsync()
    {
        var name = await Shell.Current.DisplayPromptAsync(
            AppResources.AddLocation,
            null,
            AppResources.Save,
            AppResources.Cancel,
            AppResources.AddLocationPrompt);

        if (string.IsNullOrWhiteSpace(name)) return;

        await locationRepo.AddAsync(new Location { Name = name.Trim() });
        await LoadAsync();
    }

    public async Task BulkCareAsync(Location location, CareEventType type)
    {
        var plants = (await plantRepo.GetByLocationAsync(location.Id)).ToList();
        await bulkCareUseCase.ExecuteAsync(plants.Select(p => p.Id), type);
    }

    public async Task OpenLocationAsync(Location location)
    {
        await Shell.Current.GoToAsync(nameof(Pages.LocationDetailPage), new Dictionary<string, object>
        {
            { "Location", location }
        });
    }

    public async Task RenameLocationAsync(Location location)
    {
        var name = await Shell.Current.DisplayPromptAsync(
            AppResources.RenameLocation,
            null,
            AppResources.Save,
            AppResources.Cancel,
            initialValue: location.Name);

        if (string.IsNullOrWhiteSpace(name)) return;

        location.Name = name.Trim();
        await locationRepo.UpdateAsync(location);
        await LoadAsync();
    }

    public async Task DeleteLocationAsync(Location location)
    {
        var confirm = await Shell.Current.DisplayAlertAsync(
            AppResources.DeleteLocationTitle,
            string.Format(AppResources.DeleteLocationConfirmation, location.Name),
            AppResources.Delete,
            AppResources.Cancel);

        if (!confirm) return;

        await locationRepo.DeleteAsync(location.Id);
        await LoadAsync();
    }
}
