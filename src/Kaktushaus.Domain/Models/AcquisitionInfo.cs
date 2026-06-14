namespace Kaktushaus.Domain.Models;

public class AcquisitionInfo
{
    public DateTime? AcquiredOn { get; set; }
    public string? Source { get; set; }
    public decimal? Price { get; set; }
    public string? Currency { get; set; }
}
