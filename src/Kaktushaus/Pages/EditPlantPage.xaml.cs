using Kaktushaus.ViewModels;

namespace Kaktushaus.Pages;

public partial class EditPlantPage : ContentPage
{
    private readonly EditPlantViewModel _vm;

    public EditPlantPage(EditPlantViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _ = _vm.LoadLocationsCommand.ExecuteAsync(null);
    }
}
