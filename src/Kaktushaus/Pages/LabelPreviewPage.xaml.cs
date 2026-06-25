using Kaktushaus.Resources.Strings;
using Kaktushaus.ViewModels;

namespace Kaktushaus.Pages;

public partial class LabelPreviewPage : ContentPage
{
    private readonly LabelPreviewViewModel _vm;

    public LabelPreviewPage(LabelPreviewViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = vm;
    }

    private async void OnShareClicked(object sender, EventArgs e)
    {
        var result = await LabelBorder.CaptureAsync();
        if (result is null) return;

        var fileName = $"label_{_vm.Plant?.ShortId ?? _vm.Plant?.CommonName ?? "plant"}.png";
        var path = Path.Combine(FileSystem.CacheDirectory, fileName);

        await using (var fs = File.Create(path))
            await result.CopyToAsync(fs);

        await Share.RequestAsync(new ShareFileRequest
        {
            Title = AppResources.ShareLabel,
            File = new ShareFile(path, "image/png")
        });
    }
}
