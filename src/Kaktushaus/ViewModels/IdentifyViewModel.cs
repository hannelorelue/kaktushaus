using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kaktushaus.Application.UseCases;
using Kaktushaus.Domain.Models;
using System.Collections.ObjectModel;

namespace Kaktushaus.ViewModels;

public partial class IdentifyViewModel(IdentifyPlantUseCase identifyUseCase, AddPlantUseCase addPlantUseCase) : ObservableObject
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasPhoto))]
    [NotifyPropertyChangedFor(nameof(HasNoPhoto))]
    private ImageSource? _capturedImage;

    [ObservableProperty]
    private bool _isIdentifying;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasError))]
    private string? _errorMessage;

    public bool HasPhoto => CapturedImage is not null;
    public bool HasNoPhoto => CapturedImage is null;
    public bool HasError => ErrorMessage is not null;

    public ObservableCollection<IdentificationResult> Results { get; } = [];

    [RelayCommand]
    private async Task TakePhotoAsync()
    {
        ErrorMessage = null;
        var photo = await MediaPicker.Default.CapturePhotoAsync();
        if (photo is null) return;

        CapturedImage = ImageSource.FromFile(photo.FullPath);
        await IdentifyAsync(photo);
    }

    [RelayCommand]
    private async Task PickPhotoAsync()
    {
        ErrorMessage = null;
        var photos = await MediaPicker.Default.PickPhotosAsync();
        var photo = photos.FirstOrDefault();
        if (photo is null) return;

        CapturedImage = ImageSource.FromFile(photo.FullPath);
        await IdentifyAsync(photo);
    }

    private async Task IdentifyAsync(FileResult photo)
    {
        IsIdentifying = true;
        Results.Clear();
        try
        {
            await using var stream = await photo.OpenReadAsync();
            var results = await identifyUseCase.ExecuteAsync(stream, photo.ContentType);
            foreach (var result in results)
                Results.Add(result);
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Identification failed: {ex.Message}";
        }
        finally
        {
            IsIdentifying = false;
        }
    }

    [RelayCommand]
    private async Task SavePlantAsync(IdentificationResult result)
    {
        var plant = new Plant
        {
            CommonName = result.CommonName,
            LatinName = result.LatinName,
        };
        await addPlantUseCase.ExecuteAsync(plant);
        await Shell.Current.GoToAsync("//collection");
    }
}
