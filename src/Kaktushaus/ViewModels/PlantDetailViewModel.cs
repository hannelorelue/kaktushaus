using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kaktushaus.Application.Interfaces;
using Kaktushaus.Domain.Models;

namespace Kaktushaus.ViewModels;

[QueryProperty(nameof(Plant), "Plant")]
public partial class PlantDetailViewModel(IPlantRepository repository) : ObservableObject
{
    [ObservableProperty]
    private Plant? _plant;

    [RelayCommand]
    private async Task DeleteAsync()
    {
        if (Plant is null) return;
        var confirm = await Shell.Current.DisplayAlertAsync(
            "Delete plant",
            $"Remove {Plant.CommonName} from your collection?",
            "Delete", "Cancel");

        if (!confirm) return;

        await repository.DeleteAsync(Plant.Id);
        await Shell.Current.GoToAsync("..");
    }
}
