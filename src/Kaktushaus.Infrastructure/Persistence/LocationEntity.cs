using SQLite;

namespace Kaktushaus.Infrastructure.Persistence;

[Table("Locations")]
public class LocationEntity
{
    [PrimaryKey]
    public string Id { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;
}
