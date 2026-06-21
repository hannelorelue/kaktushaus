using CommunityToolkit.Mvvm.ComponentModel;
using Location = Kaktushaus.Domain.Models.Location;
using CommunityToolkit.Mvvm.Input;
using Kaktushaus.Application.Interfaces;
using Kaktushaus.Application.UseCases;
using Kaktushaus.Domain.Models;
using System.Collections.ObjectModel;

namespace Kaktushaus.ViewModels;

[QueryProperty(nameof(Location), "Location")]
public partial class LocationDetailViewModel(
    IPlantRepository plantRepo,
    ICareEventRepository careRepo,
    RecordCareEventUseCase recordCare) : ObservableObject
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PageTitle))]
    private Location? _location;

    [ObservableProperty]
    private bool _isLoading;

    public string PageTitle => Location?.Name ?? string.Empty;
    public ObservableCollection<PlantCareItemVm> Items { get; } = [];

    [RelayCommand]
    public async Task LoadAsync()
    {
        if (Location is null) return;

        IsLoading = true;
        try
        {
            var plants = (await plantRepo.GetByLocationAsync(Location.Id)).ToList();
            Items.Clear();

            foreach (var plant in plants)
            {
                var lastWatered = await careRepo.GetLastByTypeAsync(plant.Id, CareEventType.Watering);
                var lastFertilised = await careRepo.GetLastByTypeAsync(plant.Id, CareEventType.Fertilising);
                Items.Add(new PlantCareItemVm(plant, lastWatered, lastFertilised, recordCare));
            }
        }
        finally
        {
            IsLoading = false;
        }
    }
}
