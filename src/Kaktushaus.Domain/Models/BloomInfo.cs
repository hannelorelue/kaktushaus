namespace Kaktushaus.Domain.Models;

public class BloomInfo
{
    public string? PrimaryColor { get; set; }
    public int? DurationDays { get; set; }
    public BloomTime? TimeOfDay { get; set; }
    public double? FlowerSizeCm { get; set; }
    public BloomFrequency? Frequency { get; set; }
    public bool SelfFertile { get; set; }
    public string? Fruit { get; set; }
    public string? Notes { get; set; }
}
