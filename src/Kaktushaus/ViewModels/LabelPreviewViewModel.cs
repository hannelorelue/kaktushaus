using CommunityToolkit.Mvvm.ComponentModel;
using Kaktushaus.Domain.Models;
using Kaktushaus.Models;

namespace Kaktushaus.ViewModels;

[QueryProperty(nameof(Plant), "Plant")]
public partial class LabelPreviewViewModel : ObservableObject
{
    private const double LabelDisplayWidthDp = 320.0;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(QrContent))]
    [NotifyPropertyChangedFor(nameof(HasShortId))]
    [NotifyPropertyChangedFor(nameof(HasBloomColor))]
    [NotifyPropertyChangedFor(nameof(ShowWinterOutdoor))]
    [NotifyPropertyChangedFor(nameof(ShowWinterIndoor))]
    [NotifyPropertyChangedFor(nameof(ShowBloomColorValue))]
    [NotifyPropertyChangedFor(nameof(WinterTempText))]
    [NotifyPropertyChangedFor(nameof(ShowWinterTemp))]
    private Plant? _plant;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(LabelDisplayHeight))]
    [NotifyPropertyChangedFor(nameof(QrSizeDp))]
    [NotifyPropertyChangedFor(nameof(NameFontSize))]
    [NotifyPropertyChangedFor(nameof(IdFontSize))]
    [NotifyPropertyChangedFor(nameof(DetailFontSize))]
    private LabelPreset _selectedPreset = LabelPresets.Default;

    [ObservableProperty]
    private bool _showLatinName = true;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowBloomColorValue))]
    private bool _showBloomColor = true;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowWinterOutdoor))]
    [NotifyPropertyChangedFor(nameof(ShowWinterIndoor))]
    [NotifyPropertyChangedFor(nameof(ShowWinterTemp))]
    private bool _showWinterCare = true;

    public List<LabelPreset> Presets { get; } = LabelPresets.All;

    public double LabelDisplayWidth => LabelDisplayWidthDp;
    public double LabelDisplayHeight => LabelDisplayWidthDp * SelectedPreset.HeightMm / SelectedPreset.WidthMm;

    public double QrSizeDp => Math.Max(28, LabelDisplayHeight * 0.80);
    public double NameFontSize => Math.Clamp(LabelDisplayHeight * 0.13, 7, 16);
    public double IdFontSize => Math.Clamp(LabelDisplayHeight * 0.10, 6, 13);
    public double DetailFontSize => Math.Clamp(LabelDisplayHeight * 0.085, 5, 11);

    public string QrContent => string.IsNullOrEmpty(Plant?.ShortId)
        ? $"kaktushaus://plant/{Plant?.Id}"
        : $"kaktushaus://plant/{Plant.ShortId}";

    public bool HasShortId => !string.IsNullOrEmpty(Plant?.ShortId);
    public bool HasBloomColor => !string.IsNullOrWhiteSpace(Plant?.BloomInfo.PrimaryColor);

    public bool ShowWinterOutdoor => ShowWinterCare && Plant?.WinterCare.CanOverwinterOutdoors == true;
    public bool ShowWinterIndoor  => ShowWinterCare && Plant?.WinterCare.CanOverwinterOutdoors == false;
    public bool ShowBloomColorValue => ShowBloomColor && HasBloomColor;

    public string WinterTempText => Plant?.WinterCare.MinTemperatureCelsius is { } temp
        ? $"{temp}°C"
        : string.Empty;

    public bool ShowWinterTemp =>
        ShowWinterCare && Plant?.WinterCare.MinTemperatureCelsius.HasValue == true;
}
