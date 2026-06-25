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
        Routing.RegisterRoute(nameof(LabelPreviewPage), typeof(LabelPreviewPage));

        Navigating += OnShellNavigating;
        Navigated += OnFirstNavigated;
    }

    private void OnFirstNavigated(object? sender, ShellNavigatedEventArgs e)
    {
        Navigated -= OnFirstNavigated;
        DeepLinkHandler.ProcessPending();
    }

    private async void OnShellNavigating(object? sender, ShellNavigatingEventArgs e)
    {
        if (e.Source == ShellNavigationSource.ShellSectionChanged)
        {
            var deferral = e.GetDeferral();
            await CurrentPage.Navigation.PopToRootAsync(animated: false);
            deferral.Complete();
        }
    }
}
