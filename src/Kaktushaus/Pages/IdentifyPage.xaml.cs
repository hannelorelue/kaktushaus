using Kaktushaus.ViewModels;

namespace Kaktushaus.Pages;

public partial class IdentifyPage : ContentPage
{
    public IdentifyPage(IdentifyViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
