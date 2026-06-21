namespace Kaktushaus.Domain.Models;

public class CareEvent
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid PlantId { get; set; }
    public CareEventType Type { get; set; }
    public DateTime OccurredAt { get; set; } = DateTime.UtcNow;
}
