using Kaktushaus.Application.Interfaces;
using Kaktushaus.Domain.Models;

namespace Kaktushaus.Infrastructure.Persistence;

public class LocationRepository(DatabaseContext db) : ILocationRepository
{
    public async Task<IEnumerable<Location>> GetAllAsync()
    {
        var conn = await db.GetConnectionAsync();
        var entities = await conn.Table<LocationEntity>().ToListAsync();
        return entities.Select(MapToDomain);
    }

    public async Task<Location?> GetByIdAsync(Guid id)
    {
        var conn = await db.GetConnectionAsync();
        var entity = await conn.FindAsync<LocationEntity>(id.ToString());
        return entity is null ? null : MapToDomain(entity);
    }

    public async Task AddAsync(Location location)
    {
        var conn = await db.GetConnectionAsync();
        await conn.InsertAsync(new LocationEntity { Id = location.Id.ToString(), Name = location.Name });
    }

    public async Task UpdateAsync(Location location)
    {
        var conn = await db.GetConnectionAsync();
        await conn.UpdateAsync(new LocationEntity { Id = location.Id.ToString(), Name = location.Name });
    }

    public async Task DeleteAsync(Guid id)
    {
        var conn = await db.GetConnectionAsync();
        await conn.DeleteAsync<LocationEntity>(id.ToString());
    }

    private static Location MapToDomain(LocationEntity e) =>
        new() { Id = Guid.Parse(e.Id), Name = e.Name };
}
