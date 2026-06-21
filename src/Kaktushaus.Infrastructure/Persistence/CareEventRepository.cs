using Kaktushaus.Application.Interfaces;
using Kaktushaus.Domain.Models;

namespace Kaktushaus.Infrastructure.Persistence;

public class CareEventRepository(DatabaseContext db) : ICareEventRepository
{
    public async Task AddAsync(CareEvent careEvent)
    {
        var conn = await db.GetConnectionAsync();
        await conn.InsertAsync(new CareEventEntity
        {
            Id = careEvent.Id.ToString(),
            PlantId = careEvent.PlantId.ToString(),
            Type = (int)careEvent.Type,
            OccurredAt = careEvent.OccurredAt,
        });
    }

    public async Task<IEnumerable<CareEvent>> GetByPlantIdAsync(Guid plantId)
    {
        var conn = await db.GetConnectionAsync();
        var idStr = plantId.ToString();
        var entities = await conn.Table<CareEventEntity>()
            .Where(e => e.PlantId == idStr)
            .OrderByDescending(e => e.OccurredAt)
            .ToListAsync();

        return entities.Select(MapToDomain);
    }

    public async Task<CareEvent?> GetLastByTypeAsync(Guid plantId, CareEventType type)
    {
        var conn = await db.GetConnectionAsync();
        var idStr = plantId.ToString();
        var typeInt = (int)type;
        var entity = await conn.Table<CareEventEntity>()
            .Where(e => e.PlantId == idStr && e.Type == typeInt)
            .OrderByDescending(e => e.OccurredAt)
            .FirstOrDefaultAsync();

        return entity is null ? null : MapToDomain(entity);
    }

    private static CareEvent MapToDomain(CareEventEntity e) => new()
    {
        Id = Guid.Parse(e.Id),
        PlantId = Guid.Parse(e.PlantId),
        Type = (CareEventType)e.Type,
        OccurredAt = e.OccurredAt,
    };
}
