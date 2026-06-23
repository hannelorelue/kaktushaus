using Kaktushaus.Application.Interfaces;
using Kaktushaus.Pages;

namespace Kaktushaus;

public static class DeepLinkHandler
{
    private static string? _pendingUri;

    // Called from platform code (MainActivity / AppDelegate)
    public static void Handle(string? uri)
    {
        if (string.IsNullOrEmpty(uri)) return;
        _pendingUri = uri;
        ProcessPending();
    }

    // Called from AppShell once the Shell is ready
    public static void ProcessPending()
    {
        if (_pendingUri is null || Shell.Current is null) return;
        var uri = _pendingUri;
        _pendingUri = null;
        _ = NavigateAsync(uri);
    }

    // kaktushaus://plant/{shortId}
    private static async Task NavigateAsync(string uri)
    {
        if (!Uri.TryCreate(uri, UriKind.Absolute, out var parsed)) return;
        if (parsed.Scheme != "kaktushaus" || parsed.Host != "plant") return;

        var shortId = parsed.AbsolutePath.TrimStart('/');
        if (string.IsNullOrEmpty(shortId)) return;

        var repo = IPlatformApplication.Current?.Services.GetService<IPlantRepository>();
        if (repo is null) return;

        var plant = await repo.GetByShortIdAsync(shortId);
        if (plant is null) return;

        await Shell.Current.GoToAsync(nameof(PlantDetailPage), new Dictionary<string, object>
        {
            { "Plant", plant }
        });
    }
}
