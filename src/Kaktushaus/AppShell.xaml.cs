using Kaktushaus.Pages;

namespace Kaktushaus;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute(nameof(PlantDetailPage), typeof(PlantDetailPage));
        Routing.RegisterRoute(nameof(EditPlantPage), typeof(EditPlantPage));
        Routing.RegisterRoute(nameof(LocationDetailPage), typeof(LocationDetailPage));
    }
}
