using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kaktushaus.Application.Interfaces;
using Kaktushaus.Domain.Models;
using Kaktushaus.Resources.Strings;

namespace Kaktushaus.ViewModels;

[QueryProperty(nameof(Plant), "Plant")]
public partial class PlantDetailViewModel(IPlantRepository repository) : ObservableObject
{
    [ObservableProperty]
    private Plant? _plant;

    [RelayCommand]
    public async Task RefreshAsync()
    {
        if (Plant is null) return;
        Plant = await repository.GetByIdAsync(Plant.Id);
    }

    [RelayCommand]
    private async Task EditAsync()
    {
        if (Plant is null) return;
        await Shell.Current.GoToAsync(nameof(Pages.EditPlantPage), new Dictionary<string, object>
        {
            { "Plant", Plant }
        });
    }

    [RelayCommand]
    private async Task DeleteAsync()
    {
        if (Plant is null) return;
        var confirm = await Shell.Current.DisplayAlertAsync(
            AppResources.DeletePlantTitle,
            string.Format(AppResources.DeleteConfirmation, Plant.CommonName),
            AppResources.Delete,
            AppResources.Cancel);

        if (!confirm) return;

        await repository.DeleteAsync(Plant.Id);
        await Shell.Current.GoToAsync("..");
    }
}
