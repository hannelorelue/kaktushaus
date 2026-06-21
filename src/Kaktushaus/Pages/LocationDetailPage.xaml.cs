using Kaktushaus.ViewModels;

namespace Kaktushaus.Pages;

public partial class LocationDetailPage : ContentPage
{
    private readonly LocationDetailViewModel _vm;

    public LocationDetailPage(LocationDetailViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _ = _vm.LoadCommand.ExecuteAsync(null);
    }
}
