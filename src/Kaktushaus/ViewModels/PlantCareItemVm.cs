using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kaktushaus.Application.UseCases;
using Kaktushaus.Domain.Models;

namespace Kaktushaus.ViewModels;

public partial class PlantCareItemVm : ObservableObject
{
    private readonly RecordCareEventUseCase _recordCare;

    public Plant Plant { get; }

    [ObservableProperty] private string _lastWateredText = string.Empty;
    [ObservableProperty] private string _nextWateringRange = string.Empty;
    [ObservableProperty] private Color _wateringColor = Colors.Gray;
    [ObservableProperty] private string _lastFertilisedText = string.Empty;
    [ObservableProperty] private string _nextFertilisingRange = string.Empty;
    [ObservableProperty] private Color _fertilisingColor = Colors.Gray;

    public PlantCareItemVm(Plant plant, CareEvent? lastWatered, CareEvent? lastFertilised,
        RecordCareEventUseCase recordCare)
    {
        Plant = plant;
        _recordCare = recordCare;
        UpdateStatus(lastWatered, lastFertilised);
    }

    private void UpdateStatus(CareEvent? lastWatered, CareEvent? lastFertilised)
    {
        LastWateredText = CareStatusHelper.FormatLast(lastWatered?.OccurredAt);
        (NextWateringRange, WateringColor) = CareStatusHelper.ComputeNextDue(
            lastWatered?.OccurredAt, Plant.CareSchedule.WateringIntervalDays);

        LastFertilisedText = CareStatusHelper.FormatLast(lastFertilised?.OccurredAt);
        (NextFertilisingRange, FertilisingColor) = CareStatusHelper.ComputeNextDue(
            lastFertilised?.OccurredAt, Plant.CareSchedule.FertilisingIntervalDays);
    }

    [RelayCommand]
    private async Task LogWateringAsync()
    {
        await _recordCare.ExecuteAsync(Plant.Id, CareEventType.Watering);
        var now = DateTime.UtcNow;
        LastWateredText = CareStatusHelper.FormatLast(now);
        (NextWateringRange, WateringColor) = CareStatusHelper.ComputeNextDue(
            now, Plant.CareSchedule.WateringIntervalDays);
    }

    [RelayCommand]
    private async Task LogFertilisingAsync()
    {
        await _recordCare.ExecuteAsync(Plant.Id, CareEventType.Fertilising);
        var now = DateTime.UtcNow;
        LastFertilisedText = CareStatusHelper.FormatLast(now);
        (NextFertilisingRange, FertilisingColor) = CareStatusHelper.ComputeNextDue(
            now, Plant.CareSchedule.FertilisingIntervalDays);
    }
}
