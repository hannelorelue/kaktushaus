namespace Kaktushaus.Domain.Models;

public class WinterCare
{
    public bool CanOverwinterOutdoors { get; set; }
    public int? MinTemperatureCelsius { get; set; }
    public string? Notes { get; set; }
}
