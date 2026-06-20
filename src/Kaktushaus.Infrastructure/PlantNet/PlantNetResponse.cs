using System.Text.Json.Serialization;

namespace Kaktushaus.Infrastructure.PlantNet;

internal sealed class PlantNetResponse
{
    [JsonPropertyName("results")]
    public List<PlantNetResult> Results { get; set; } = [];
}

internal sealed class PlantNetResult
{
    [JsonPropertyName("score")]
    public double Score { get; set; }

    [JsonPropertyName("species")]
    public PlantNetSpecies Species { get; set; } = new();
}

internal sealed class PlantNetSpecies
{
    [JsonPropertyName("scientificNameWithoutAuthor")]
    public string ScientificName { get; set; } = string.Empty;

    [JsonPropertyName("commonNames")]
    public List<string> CommonNames { get; set; } = [];
}
