using Kaktushaus.ViewModels;

namespace Kaktushaus.Pages;

public partial class PlantDetailPage : ContentPage
{
    public PlantDetailPage(PlantDetailViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
