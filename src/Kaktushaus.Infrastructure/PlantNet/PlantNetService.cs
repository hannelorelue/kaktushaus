using Kaktushaus.Application.Interfaces;
using Kaktushaus.Domain.Models;

namespace Kaktushaus.Infrastructure.PlantNet;

public class PlantNetService(HttpClient httpClient) : IIdentificationService
{
    public async Task<IEnumerable<IdentificationResult>> IdentifyAsync(Stream imageStream, string mimeType)
    {
        // TODO: implement PlantNet API call
        // POST https://my-api.plantnet.org/v2/identify/all?api-key={key}
        // multipart/form-data with image and "organs" field (e.g. "flower", "leaf", "habit")
        throw new NotImplementedException();
    }
}
