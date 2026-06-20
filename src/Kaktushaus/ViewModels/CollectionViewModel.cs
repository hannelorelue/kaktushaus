using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kaktushaus.Application.Interfaces;
using Kaktushaus.Domain.Models;
using System.Collections.ObjectModel;

namespace Kaktushaus.ViewModels;

public partial class CollectionViewModel(IPlantRepository repository) : ObservableObject
{
    [ObservableProperty]
    private bool _isLoading;

    public ObservableCollection<Plant> Plants { get; } = [];

    [RelayCommand]
    public async Task LoadAsync()
    {
        IsLoading = true;
        try
        {
            var plants = await repository.GetAllAsync();
            Plants.Clear();
            foreach (var plant in plants)
                Plants.Add(plant);
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task OpenPlantAsync(Plant plant)
    {
        await Shell.Current.GoToAsync(nameof(Pages.PlantDetailPage), new Dictionary<string, object>
        {
            { "Plant", plant }
        });
    }

    [RelayCommand]
    private async Task AddPlantAsync()
    {
        await Shell.Current.GoToAsync(nameof(Pages.EditPlantPage));
    }
}
