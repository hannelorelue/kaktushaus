using Kaktushaus.ViewModels;

namespace Kaktushaus.Pages;

public partial class EditPlantPage : ContentPage
{
    public EditPlantPage(EditPlantViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
