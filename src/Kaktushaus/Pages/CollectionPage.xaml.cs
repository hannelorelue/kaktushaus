using Kaktushaus.ViewModels;

namespace Kaktushaus.Pages;

public partial class CollectionPage : ContentPage
{
    private readonly CollectionViewModel _vm;

    public CollectionPage(CollectionViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadCommand.ExecuteAsync(null);
    }
}
