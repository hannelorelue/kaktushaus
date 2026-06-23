using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kaktushaus.Application.Helpers;
using Kaktushaus.Application.Interfaces;
using Kaktushaus.Application.UseCases;
using Kaktushaus.Domain.Models;
using Kaktushaus.Resources.Strings;
using System.Collections.ObjectModel;

namespace Kaktushaus.ViewModels;

public record LocationOption(Guid? Id, string Name);
public record BloomTimeOption(BloomTime? Value, string Label);
public record BloomFrequencyOption(BloomFrequency? Value, string Label);

[QueryProperty(nameof(Plant), "Plant")]
public partial class EditPlantViewModel(
    AddPlantUseCase addUseCase,
    UpdatePlantUseCase updateUseCase,
    ILocationRepository locationRepo,
    IPlantRepository plantRepo) : ObservableObject
{
    private Plant? _originalPlant;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Title))]
    private Plant? _plant;

    public string Title => _originalPlant is null ? AppResources.TitleAddPlant : AppResources.TitleEditPlant;

    // Form fields
    [ObservableProperty] private string _shortId = string.Empty;
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasShortIdError))]
    private string? _shortIdError;
    public bool HasShortIdError => !string.IsNullOrEmpty(ShortIdError);

    [ObservableProperty] private string _commonName = string.Empty;
    [ObservableProperty] private string _latinName = string.Empty;
    [ObservableProperty] private int _wateringIntervalDays;
    [ObservableProperty] private int _fertilisIntervalDays;
    [ObservableProperty] private int _repottingIntervalMonths;
    [ObservableProperty] private string? _careNotes;
    [ObservableProperty] private bool _canOverwinterOutdoors;
    [ObservableProperty] private string? _winterMinTemperature;
    [ObservableProperty] private string? _winterCareNotes;
    [ObservableProperty] private DateTime _acquiredOn = DateTime.Today;
    [ObservableProperty] private string? _acquisitionSource;
    [ObservableProperty] private string? _price;
    [ObservableProperty] private string? _currency;
    [ObservableProperty] private LocationOption? _selectedLocationOption;

    // Bloom fields
    [ObservableProperty] private string? _bloomPrimaryColor;
    [ObservableProperty] private string? _bloomDurationDays;
    [ObservableProperty] private BloomTimeOption? _selectedBloomTime;
    [ObservableProperty] private string? _bloomFlowerSizeCm;
    [ObservableProperty] private BloomFrequencyOption? _selectedBloomFrequency;
    [ObservableProperty] private bool _bloomSelfFertile;
    [ObservableProperty] private string? _bloomFruit;
    [ObservableProperty] private string? _bloomNotes;

    public List<BloomTimeOption> BloomTimeOptions { get; } =
    [
        new(null, AppResources.PickerNotSet),
        new(BloomTime.Day, AppResources.BloomTimeDay),
        new(BloomTime.Night, AppResources.BloomTimeNight),
        new(BloomTime.Both, AppResources.BloomTimeBoth),
    ];

    public List<BloomFrequencyOption> BloomFrequencyOptions { get; } =
    [
        new(null, AppResources.PickerNotSet),
        new(BloomFrequency.Annual, AppResources.BloomFrequencyAnnual),
        new(BloomFrequency.Biennial, AppResources.BloomFrequencyBiennial),
        new(BloomFrequency.Irregular, AppResources.BloomFrequencyIrregular),
        new(BloomFrequency.Once, AppResources.BloomFrequencyOnce),
    ];

    public ObservableCollection<PlantPhoto> Photos { get; } = [];
    public ObservableCollection<LocationOption> LocationOptions { get; } = [];

    [RelayCommand]
    public async Task LoadLocationsAsync()
    {
        var locations = await locationRepo.GetAllAsync();
        LocationOptions.Clear();
        LocationOptions.Add(new LocationOption(null, AppResources.NoLocation));
        foreach (var loc in locations)
            LocationOptions.Add(new LocationOption(loc.Id, loc.Name));

        // Restore selection
        var currentId = _originalPlant?.LocationId ?? Plant?.LocationId;
        SelectedLocationOption = LocationOptions.FirstOrDefault(o => o.Id == currentId)
                                 ?? LocationOptions[0];
    }

    partial void OnShortIdChanged(string value)
    {
        var lower = value.ToLower();
        if (lower != value) ShortId = lower;
        ShortIdError = null;
    }

    [RelayCommand]
    private async Task RegenerateShortIdAsync()
    {
        var existingIds = await plantRepo.GetAllShortIdsAsync();
        var filtered = existingIds.Where(id => id != (_originalPlant?.ShortId ?? string.Empty));
        ShortId = ShortIdGenerator.Generate(LatinName, filtered);
    }

    partial void OnPlantChanged(Plant? value)
    {
        if (value is null) return;
        _originalPlant = value;

        ShortId = value.ShortId;
        CommonName = value.CommonName;
        LatinName = value.LatinName;
        WateringIntervalDays = value.CareSchedule.WateringIntervalDays;
        FertilisIntervalDays = value.CareSchedule.FertilisingIntervalDays;
        RepottingIntervalMonths = value.CareSchedule.RepottingIntervalMonths;
        CareNotes = value.CareSchedule.Notes;
        CanOverwinterOutdoors = value.WinterCare.CanOverwinterOutdoors;
        WinterMinTemperature = value.WinterCare.MinTemperatureCelsius?.ToString();
        WinterCareNotes = value.WinterCare.Notes;
        AcquiredOn = value.AcquisitionInfo.AcquiredOn ?? DateTime.Today;
        AcquisitionSource = value.AcquisitionInfo.Source;
        Price = value.AcquisitionInfo.Price?.ToString();
        Currency = value.AcquisitionInfo.Currency;

        BloomPrimaryColor = value.BloomInfo.PrimaryColor;
        BloomDurationDays = value.BloomInfo.DurationDays?.ToString();
        SelectedBloomTime = BloomTimeOptions.FirstOrDefault(o => o.Value == value.BloomInfo.TimeOfDay);
        BloomFlowerSizeCm = value.BloomInfo.FlowerSizeCm?.ToString();
        SelectedBloomFrequency = BloomFrequencyOptions.FirstOrDefault(o => o.Value == value.BloomInfo.Frequency);
        BloomSelfFertile = value.BloomInfo.SelfFertile;
        BloomFruit = value.BloomInfo.Fruit;
        BloomNotes = value.BloomInfo.Notes;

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

        // Validate ShortId if the user provided one; otherwise let the use case auto-generate
        var trimmedId = ShortId.Trim();
        if (!string.IsNullOrEmpty(trimmedId))
        {
            if (!ShortIdGenerator.IsValid(trimmedId))
            {
                ShortIdError = AppResources.ShortIdFormatError;
                return;
            }
            var existingIds = await plantRepo.GetAllShortIdsAsync();
            var ownId = _originalPlant?.ShortId ?? string.Empty;
            if (existingIds.Any(id => id == trimmedId && id != ownId))
            {
                ShortIdError = AppResources.ShortIdDuplicateError;
                return;
            }
        }
        ShortIdError = null;

        var plant = _originalPlant ?? new Plant();
        plant.ShortId = trimmedId;

        plant.CommonName = CommonName.Trim();
        plant.LatinName = LatinName.Trim();
        plant.LocationId = SelectedLocationOption?.Id;
        plant.CareSchedule = new CareSchedule
        {
            WateringIntervalDays = WateringIntervalDays,
            FertilisingIntervalDays = FertilisIntervalDays,
            RepottingIntervalMonths = RepottingIntervalMonths,
            Notes = CareNotes,
        };
        plant.WinterCare = new WinterCare
        {
            CanOverwinterOutdoors = CanOverwinterOutdoors,
            MinTemperatureCelsius = int.TryParse(WinterMinTemperature, out var t) ? t : null,
            Notes = WinterCareNotes,
        };
        plant.AcquisitionInfo = new AcquisitionInfo
        {
            AcquiredOn = AcquiredOn,
            Source = AcquisitionSource,
            Price = decimal.TryParse(Price, out var p) ? p : null,
            Currency = Currency,
        };
        plant.BloomInfo = new BloomInfo
        {
            PrimaryColor = BloomPrimaryColor,
            DurationDays = int.TryParse(BloomDurationDays, out var bd) ? bd : null,
            TimeOfDay = SelectedBloomTime?.Value,
            FlowerSizeCm = double.TryParse(BloomFlowerSizeCm, out var bfs) ? bfs : null,
            Frequency = SelectedBloomFrequency?.Value,
            SelfFertile = BloomSelfFertile,
            Fruit = BloomFruit,
            Notes = BloomNotes,
        };
        plant.Photos = [..Photos];

        if (_originalPlant is null)
            await addUseCase.ExecuteAsync(plant);
        else
            await updateUseCase.ExecuteAsync(plant);

        await Shell.Current.GoToAsync("..");
    }
}
