using Kaktushaus.ViewModels;

namespace Kaktushaus.Pages;

public partial class PlantDetailPage : ContentPage
{
    private readonly PlantDetailViewModel _vm;

    public PlantDetailPage(PlantDetailViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.RefreshCommand.ExecuteAsync(null);
    }
}
