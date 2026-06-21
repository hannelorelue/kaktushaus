using Kaktushaus.ViewModels;

namespace Kaktushaus.Pages;

public partial class LocationsPage : ContentPage
{
    private readonly LocationsViewModel _vm;

    public LocationsPage(LocationsViewModel vm)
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
