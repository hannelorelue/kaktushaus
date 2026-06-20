using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kaktushaus.Application.UseCases;
using Kaktushaus.Domain.Models;
using Kaktushaus.Resources.Strings;
using System.Collections.ObjectModel;

namespace Kaktushaus.ViewModels;

[QueryProperty(nameof(Plant), "Plant")]
public partial class EditPlantViewModel(AddPlantUseCase addUseCase, UpdatePlantUseCase updateUseCase) : ObservableObject
{
    private Plant? _originalPlant;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Title))]
    private Plant? _plant;

    public string Title => _originalPlant is null ? AppResources.TitleAddPlant : AppResources.TitleEditPlant;

    // Form fields
    [ObservableProperty] private string _commonName = string.Empty;
    [ObservableProperty] private string _latinName = string.Empty;
    [ObservableProperty] private int _wateringIntervalDays;
    [ObservableProperty] private int _fertilisIntervalDays;
    [ObservableProperty] private int _repottingIntervalMonths;
    [ObservableProperty] private string? _careNotes;
    [ObservableProperty] private DateTime _acquiredOn = DateTime.Today;
    [ObservableProperty] private string? _acquisitionSource;
    [ObservableProperty] private string? _price;
    [ObservableProperty] private string? _currency;

    public ObservableCollection<PlantPhoto> Photos { get; } = [];

    partial void OnPlantChanged(Plant? value)
    {
        if (value is null) return;
        _originalPlant = value;

        CommonName = value.CommonName;
        LatinName = value.LatinName;
        WateringIntervalDays = value.CareSchedule.WateringIntervalDays;
        FertilisIntervalDays = value.CareSchedule.FertilisingIntervalDays;
        RepottingIntervalMonths = value.CareSchedule.RepottingIntervalMonths;
        CareNotes = value.CareSchedule.Notes;
        AcquiredOn = value.AcquisitionInfo.AcquiredOn ?? DateTime.Today;
        AcquisitionSource = value.AcquisitionInfo.Source;
        Price = value.AcquisitionInfo.Price?.ToString();
        Currency = value.AcquisitionInfo.Currency;

        Photos.Clear();
        foreach (var p in value.Photos)
            Photos.Add(p);
    }

    [RelayCommand]
    private async Task AddPhotoAsync()
    {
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

        Photos.Add(new PlantPhoto { FilePath = destPath, TakenAt = DateTime.UtcNow });
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(CommonName))
        {
            await Shell.Current.DisplayAlertAsync(AppResources.RequiredTitle, AppResources.PleaseEnterPlantName, AppResources.OK);
            return;
        }

        var plant = _originalPlant ?? new Plant();

        plant.CommonName = CommonName.Trim();
        plant.LatinName = LatinName.Trim();
        plant.CareSchedule = new CareSchedule
        {
            WateringIntervalDays = WateringIntervalDays,
            FertilisingIntervalDays = FertilisIntervalDays,
            RepottingIntervalMonths = RepottingIntervalMonths,
            Notes = CareNotes,
        };
        plant.AcquisitionInfo = new AcquisitionInfo
        {
            AcquiredOn = AcquiredOn,
            Source = AcquisitionSource,
            Price = decimal.TryParse(Price, out var p) ? p : null,
            Currency = Currency,
        };
        plant.Photos = [..Photos];

        if (_originalPlant is null)
            await addUseCase.ExecuteAsync(plant);
        else
            await updateUseCase.ExecuteAsync(plant);

        await Shell.Current.GoToAsync("..");
    }
}
