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
    [NotifyPropertyChangedFor(nameof(BloomTimeText))]
    [NotifyPropertyChangedFor(nameof(BloomFrequencyText))]
    [NotifyPropertyChangedFor(nameof(HasBloomInfo))]
    [NotifyPropertyChangedFor(nameof(HasBloomFruit))]
    [NotifyPropertyChangedFor(nameof(HasBloomNotes))]
    private Plant? _plant;

    public string WinterLocationText =>
        Plant?.WinterCare.CanOverwinterOutdoors == true
            ? AppResources.WinterOutdoorBadge
            : AppResources.WinterIndoorBadge;

    public string BloomTimeText => Plant?.BloomInfo.TimeOfDay switch
    {
        BloomTime.Day => AppResources.BloomTimeDay,
        BloomTime.Night => AppResources.BloomTimeNight,
        BloomTime.Both => AppResources.BloomTimeBoth,
        _ => string.Empty
    };

    public string BloomFrequencyText => Plant?.BloomInfo.Frequency switch
    {
        BloomFrequency.Annual => AppResources.BloomFrequencyAnnual,
        BloomFrequency.Biennial => AppResources.BloomFrequencyBiennial,
        BloomFrequency.Irregular => AppResources.BloomFrequencyIrregular,
        BloomFrequency.Once => AppResources.BloomFrequencyOnce,
        _ => string.Empty
    };

    public bool HasBloomInfo =>
        !string.IsNullOrWhiteSpace(Plant?.BloomInfo.PrimaryColor) ||
        Plant?.BloomInfo.DurationDays.HasValue == true ||
        Plant?.BloomInfo.TimeOfDay.HasValue == true ||
        Plant?.BloomInfo.FlowerSizeCm.HasValue == true ||
        Plant?.BloomInfo.Frequency.HasValue == true ||
        Plant?.BloomInfo.SelfFertile == true ||
        !string.IsNullOrWhiteSpace(Plant?.BloomInfo.Fruit) ||
        !string.IsNullOrWhiteSpace(Plant?.BloomInfo.Notes);

    public bool HasBloomFruit => !string.IsNullOrWhiteSpace(Plant?.BloomInfo.Fruit);
    public bool HasBloomNotes => !string.IsNullOrWhiteSpace(Plant?.BloomInfo.Notes);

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
    private async Task AddPhotoAsync()
    {
        if (Plant is null) return;

        var takePhoto = AppResources.TakePhotoAction;
        var pickFromLibrary = AppResources.PickFromLibraryAction;
        var action = await Shell.Current.DisplayActionSheetAsync(
            AppResources.AddPhotoTitle, AppResources.Cancel, null, takePhoto, pickFromLibrary);

        FileResult? file = null;
        if (action == takePhoto)
            file = await MediaPicker.Default.CapturePhotoAsync();
        else if (action == pickFromLibrary)
            file = (await MediaPicker.Default.PickPhotosAsync()).FirstOrDefault();

        if (file is null) return;

        var photosDir = Path.Combine(FileSystem.AppDataDirectory, "photos");
        Directory.CreateDirectory(photosDir);
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        var destPath = Path.Combine(photosDir, $"{Guid.NewGuid()}{ext}");

        await using var src = await file.OpenReadAsync();
        await using var dest = File.Create(destPath);
        await src.CopyToAsync(dest);

        var updatedPhotos = Plant.Photos.ToList();
        updatedPhotos.Add(new PlantPhoto { FilePath = destPath, TakenAt = DateTime.UtcNow });
        Plant.Photos = updatedPhotos;
        await repository.UpdateAsync(Plant);
        Plant = await repository.GetByIdAsync(Plant.Id);
        await RefreshCareStatusAsync();
    }

    [RelayCommand]
    private async Task GenerateLabelAsync()
    {
        if (Plant is null) return;
        await Shell.Current.GoToAsync(nameof(Pages.LabelPreviewPage), new Dictionary<string, object>
        {
            { "Plant", Plant }
        });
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
