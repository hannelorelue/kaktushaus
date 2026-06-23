using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kaktushaus.Application.Interfaces;
using Kaktushaus.Domain.Models;
using Kaktushaus.Resources.Strings;
using System.Collections.ObjectModel;

namespace Kaktushaus.ViewModels;

public partial class CollectionViewModel(IPlantRepository repository) : ObservableObject
{
    private List<Plant> _allPlants = [];

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(EmptyTitle))]
    [NotifyPropertyChangedFor(nameof(EmptyHint))]
    private string _searchText = string.Empty;

    public ObservableCollection<Plant> FilteredPlants { get; } = [];

    public string EmptyTitle => string.IsNullOrWhiteSpace(SearchText)
        ? AppResources.NoPlantsTitle
        : AppResources.NoResultsTitle;

    public string EmptyHint => string.IsNullOrWhiteSpace(SearchText)
        ? AppResources.NoPlantsHint
        : AppResources.NoResultsHint;

    partial void OnSearchTextChanged(string value) => ApplyFilter();

    [RelayCommand]
    public async Task LoadAsync()
    {
        IsLoading = true;
        try
        {
            _allPlants = (await repository.GetAllAsync()).ToList();
            ApplyFilter();
        }
        finally
        {
            IsLoading = false;
        }
    }

    private void ApplyFilter()
    {
        FilteredPlants.Clear();
        var query = SearchText.Trim();
        var results = string.IsNullOrEmpty(query)
            ? _allPlants
            : _allPlants.Where(p =>
                p.CommonName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                p.LatinName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                p.ShortId.StartsWith(query, StringComparison.OrdinalIgnoreCase));

        foreach (var plant in results)
            FilteredPlants.Add(plant);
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
