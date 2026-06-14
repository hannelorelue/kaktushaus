namespace Kaktushaus.Application.Interfaces;

public interface ISyncService
{
    Task SyncAsync(CancellationToken cancellationToken = default);
}
