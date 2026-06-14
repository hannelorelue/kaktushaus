namespace Kaktushaus.Domain.Models;

public class CareSchedule
{
    public int WateringIntervalDays { get; set; }
    public int FertilisingIntervalDays { get; set; }
    public int RepottingIntervalMonths { get; set; }
    public string? Notes { get; set; }
}
