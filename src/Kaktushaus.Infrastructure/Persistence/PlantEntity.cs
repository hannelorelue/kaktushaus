using SQLite;

namespace Kaktushaus.Infrastructure.Persistence;

[Table("Plants")]
public class PlantEntity
{
    [PrimaryKey]
    public string Id { get; set; } = string.Empty;
    [Indexed]
    public string? ShortId { get; set; }
    public string? LocationId { get; set; }
    public string CommonName { get; set; } = string.Empty;
    public string LatinName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    // CareSchedule (inlined)
    public int WateringIntervalDays { get; set; }
    public int FertilisingIntervalDays { get; set; }
    public int RepottingIntervalMonths { get; set; }
    public string? CareNotes { get; set; }

    // WinterCare (inlined)
    public bool CanOverwinterOutdoors { get; set; }
    public int? MinTemperatureCelsius { get; set; }
    public string? WinterCareNotes { get; set; }

    // AcquisitionInfo (inlined)
    public DateTime? AcquiredOn { get; set; }
    public string? AcquisitionSource { get; set; }
    public decimal? Price { get; set; }
    public string? Currency { get; set; }

    // BloomInfo (inlined)
    public string? BloomPrimaryColor { get; set; }
    public int? BloomDurationDays { get; set; }
    public int? BloomTimeOfDay { get; set; }
    public double? BloomFlowerSizeCm { get; set; }
    public int? BloomFrequency { get; set; }
    public bool BloomSelfFertile { get; set; }
    public string? BloomFruit { get; set; }
    public string? BloomNotes { get; set; }
}
