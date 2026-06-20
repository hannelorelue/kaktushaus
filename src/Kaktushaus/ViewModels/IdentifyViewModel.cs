using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kaktushaus.Application.UseCases;
using Kaktushaus.Domain.Models;
using Kaktushaus.Resources.Strings;
using System.Collections.ObjectModel;

namespace Kaktushaus.ViewModels;

public partial class IdentifyViewModel(IdentifyPlantUseCase identifyUseCase, AddPlantUseCase addPlantUseCase) : ObservableObject
{
    private FileResult? _currentPhoto;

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

        _currentPhoto = photo;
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

        _currentPhoto = photo;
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
            ErrorMessage = string.Format(AppResources.IdentificationFailed, ex.Message);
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

        if (_currentPhoto is not null)
        {
            var photoPath = await SavePhotoAsync(plant.Id, _currentPhoto);
            plant.Photos.Add(new PlantPhoto
            {
                PlantId = plant.Id,
                FilePath = photoPath,
                TakenAt = DateTime.UtcNow,
            });
        }

        await addPlantUseCase.ExecuteAsync(plant);
        await Shell.Current.GoToAsync("//collection");
    }

    private static async Task<string> SavePhotoAsync(Guid plantId, FileResult photo)
    {
        var photosDir = Path.Combine(FileSystem.AppDataDirectory, "photos");
        Directory.CreateDirectory(photosDir);

        var ext = Path.GetExtension(photo.FileName).ToLowerInvariant();
        var destPath = Path.Combine(photosDir, $"{plantId}{ext}");

        await using var src = await photo.OpenReadAsync();
        await using var dest = File.Create(destPath);
        await src.CopyToAsync(dest);

        return destPath;
    }
}
