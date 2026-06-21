using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kaktushaus.Application.Interfaces;
using Kaktushaus.Application.UseCases;
using Kaktushaus.Domain.Models;
using Kaktushaus.Resources.Strings;

namespace Kaktushaus.ViewModels;

[QueryProperty(nameof(Plant), "Plant")]
public partial class PlantDetailViewModel(
    IPlantRepository repository,
    ICareEventRepository careRepo,
    RecordCareEventUseCase recordCare) : ObservableObject
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(WinterLocationText))]
    private Plant? _plant;

    public string WinterLocationText =>
        Plant?.WinterCare.CanOverwinterOutdoors == true
            ? AppResources.WinterOutdoorBadge
            : AppResources.WinterIndoorBadge;

    // Care status
    [ObservableProperty] private string _lastWateredText = string.Empty;
    [ObservableProperty] private string _nextWateringRange = string.Empty;
    [ObservableProperty] private Color _wateringColor = Colors.Gray;
    [ObservableProperty] private string _lastFertilisedText = string.Empty;
    [ObservableProperty] private string _nextFertilisingRange = string.Empty;
    [ObservableProperty] private Color _fertilisingColor = Colors.Gray;
    [ObservableProperty] private string _lastRepottedText = string.Empty;
    [ObservableProperty] private string _nextRepottingRange = string.Empty;
    [ObservableProperty] private Color _repottingColor = Colors.Gray;

    [RelayCommand]
    public async Task RefreshAsync()
    {
        if (Plant is null) return;
        Plant = await repository.GetByIdAsync(Plant.Id);
        await RefreshCareStatusAsync();
    }

    private async Task RefreshCareStatusAsync()
    {
        if (Plant is null) return;

        var lastWatered = await careRepo.GetLastByTypeAsync(Plant.Id, CareEventType.Watering);
        var lastFertilised = await careRepo.GetLastByTypeAsync(Plant.Id, CareEventType.Fertilising);
        var lastRepotted = await careRepo.GetLastByTypeAsync(Plant.Id, CareEventType.Repotting);

        LastWateredText = CareStatusHelper.FormatLast(lastWatered?.OccurredAt);
        (NextWateringRange, WateringColor) = CareStatusHelper.ComputeNextDue(
            lastWatered?.OccurredAt, Plant.CareSchedule.WateringIntervalDays);

        LastFertilisedText = CareStatusHelper.FormatLast(lastFertilised?.OccurredAt);
        (NextFertilisingRange, FertilisingColor) = CareStatusHelper.ComputeNextDue(
            lastFertilised?.OccurredAt, Plant.CareSchedule.FertilisingIntervalDays);

        LastRepottedText = CareStatusHelper.FormatLast(lastRepotted?.OccurredAt);
        (NextRepottingRange, RepottingColor) = CareStatusHelper.ComputeNextDue(
            lastRepotted?.OccurredAt, Plant.CareSchedule.RepottingIntervalMonths * 30);
    }

    [RelayCommand]
    private async Task LogWateringAsync()
    {
        if (Plant is null) return;
        await recordCare.ExecuteAsync(Plant.Id, CareEventType.Watering);
        var now = DateTime.UtcNow;
        LastWateredText = CareStatusHelper.FormatLast(now);
        (NextWateringRange, WateringColor) = CareStatusHelper.ComputeNextDue(
            now, Plant.CareSchedule.WateringIntervalDays);
    }

    [RelayCommand]
    private async Task LogFertilisingAsync()
    {
        if (Plant is null) return;
        await recordCare.ExecuteAsync(Plant.Id, CareEventType.Fertilising);
        var now = DateTime.UtcNow;
        LastFertilisedText = CareStatusHelper.FormatLast(now);
        (NextFertilisingRange, FertilisingColor) = CareStatusHelper.ComputeNextDue(
            now, Plant.CareSchedule.FertilisingIntervalDays);
    }

    [RelayCommand]
    private async Task LogRepottingAsync()
    {
        if (Plant is null) return;
        await recordCare.ExecuteAsync(Plant.Id, CareEventType.Repotting);
        var now = DateTime.UtcNow;
        LastRepottedText = CareStatusHelper.FormatLast(now);
        (NextRepottingRange, RepottingColor) = CareStatusHelper.ComputeNextDue(
            now, Plant.CareSchedule.RepottingIntervalMonths * 30);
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
