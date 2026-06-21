using SQLite;

namespace Kaktushaus.Infrastructure.Persistence;

[Table("CareEvents")]
public class CareEventEntity
{
    [PrimaryKey]
    public string Id { get; set; } = string.Empty;

    [Indexed]
    public string PlantId { get; set; } = string.Empty;

    public int Type { get; set; }
    public DateTime OccurredAt { get; set; }
}
