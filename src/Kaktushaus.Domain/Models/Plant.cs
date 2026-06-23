namespace Kaktushaus.Domain.Models;

public class Plant
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string ShortId { get; set; } = string.Empty;
    public string CommonName { get; set; } = string.Empty;
    public string LatinName { get; set; } = string.Empty;
    public Guid? LocationId { get; set; }
    public CareSchedule CareSchedule { get; set; } = new();
    public WinterCare WinterCare { get; set; } = new();
    public BloomInfo BloomInfo { get; set; } = new();
    public AcquisitionInfo AcquisitionInfo { get; set; } = new();
    public List<PlantPhoto> Photos { get; set; } = [];
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public string? FirstPhotoPath => Photos.FirstOrDefault()?.FilePath;
}
