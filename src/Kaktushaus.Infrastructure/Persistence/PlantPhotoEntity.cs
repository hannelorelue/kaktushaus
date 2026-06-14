using SQLite;

namespace Kaktushaus.Infrastructure.Persistence;

[Table("PlantPhotos")]
public class PlantPhotoEntity
{
    [PrimaryKey]
    public string Id { get; set; } = string.Empty;
    [Indexed]
    public string PlantId { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public DateTime TakenAt { get; set; }
    public string? Note { get; set; }
}
