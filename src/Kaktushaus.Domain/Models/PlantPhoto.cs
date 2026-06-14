namespace Kaktushaus.Domain.Models;

public class PlantPhoto
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid PlantId { get; set; }
    public string FilePath { get; set; } = string.Empty;
    public DateTime TakenAt { get; set; } = DateTime.UtcNow;
    public string? Note { get; set; }
}
