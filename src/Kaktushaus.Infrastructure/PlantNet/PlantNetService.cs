using Kaktushaus.Application.Interfaces;
using Kaktushaus.Domain.Models;
using System.Net.Http.Json;

namespace Kaktushaus.Infrastructure.PlantNet;

public class PlantNetService(HttpClient httpClient, string apiKey) : IIdentificationService
{
    private const string BaseUrl = "https://my-api.plantnet.org/v2/identify/all";

    public async Task<IEnumerable<IdentificationResult>> IdentifyAsync(Stream imageStream, string mimeType)
    {
        using var content = new MultipartFormDataContent();

        var imageContent = new StreamContent(imageStream);
        imageContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(mimeType);
        content.Add(imageContent, "images", "photo");

        // "habit" covers the whole plant — best default for cacti/succulents
        content.Add(new StringContent("habit"), "organs");

        var url = $"{BaseUrl}?api-key={apiKey}&lang=en&nb-results=5";
        var response = await httpClient.PostAsync(url, content);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<PlantNetResponse>();
        if (result is null) return [];

        return result.Results.Select(r => new IdentificationResult
        {
            LatinName = r.Species.ScientificName,
            CommonName = r.Species.CommonNames.FirstOrDefault() ?? r.Species.ScientificName,
            Score = r.Score,
        });
    }
}
