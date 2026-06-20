using Kaktushaus.Infrastructure.Persistence;

namespace Kaktushaus;

public partial class App : Microsoft.Maui.Controls.Application
{
    public App(
#if DEBUG
        DatabaseSeeder seeder
#endif
    )
    {
        InitializeComponent();
#if DEBUG
        _ = seeder.SeedAsync();
#endif
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell());
    }
}
