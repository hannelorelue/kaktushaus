using Kaktushaus.Application.Interfaces;
using Kaktushaus.Domain.Models;

namespace Kaktushaus.Infrastructure.Persistence;

public class PlantRepository(DatabaseContext db) : IPlantRepository
{
    public async Task<IEnumerable<Plant>> GetAllAsync()
    {
        var conn = await db.GetConnectionAsync();
        var entities = await conn.Table<PlantEntity>().ToListAsync();
        var photos = await conn.Table<PlantPhotoEntity>().ToListAsync();

        return entities.Select(e => MapToDomain(e, photos.Where(p => p.PlantId == e.Id)));
    }

    public async Task<Plant?> GetByIdAsync(Guid id)
    {
        var conn = await db.GetConnectionAsync();
        var entity = await conn.FindAsync<PlantEntity>(id.ToString());
        if (entity is null) return null;

        var photos = await conn.Table<PlantPhotoEntity>()
            .Where(p => p.PlantId == id.ToString())
            .ToListAsync();

        return MapToDomain(entity, photos);
    }

    public async Task AddAsync(Plant plant)
    {
        var conn = await db.GetConnectionAsync();
        await conn.InsertAsync(MapToEntity(plant));
        await conn.InsertAllAsync(plant.Photos.Select(p => MapPhotoToEntity(p, plant.Id)));
    }

    public async Task UpdateAsync(Plant plant)
    {
        var conn = await db.GetConnectionAsync();
        await conn.UpdateAsync(MapToEntity(plant));

        await conn.Table<PlantPhotoEntity>()
            .DeleteAsync(p => p.PlantId == plant.Id.ToString());
        await conn.InsertAllAsync(plant.Photos.Select(p => MapPhotoToEntity(p, plant.Id)));
    }

    public async Task DeleteAsync(Guid id)
    {
        var conn = await db.GetConnectionAsync();
        await conn.Table<PlantPhotoEntity>().DeleteAsync(p => p.PlantId == id.ToString());
        await conn.DeleteAsync<PlantEntity>(id.ToString());
    }

    private static Plant MapToDomain(PlantEntity e, IEnumerable<PlantPhotoEntity> photos) => new()
    {
        Id = Guid.Parse(e.Id),
        CommonName = e.CommonName,
        LatinName = e.LatinName,
        CreatedAt = e.CreatedAt,
        CareSchedule = new CareSchedule
        {
            WateringIntervalDays = e.WateringIntervalDays,
            FertilisingIntervalDays = e.FertilisingIntervalDays,
            RepottingIntervalMonths = e.RepottingIntervalMonths,
            Notes = e.CareNotes,
        },
        AcquisitionInfo = new AcquisitionInfo
        {
            AcquiredOn = e.AcquiredOn,
            Source = e.AcquisitionSource,
            Price = e.Price,
            Currency = e.Currency,
        },
        Photos = [..photos.Select(p => new PlantPhoto
        {
            Id = Guid.Parse(p.Id),
            PlantId = Guid.Parse(p.PlantId),
            FilePath = p.FilePath,
            TakenAt = p.TakenAt,
            Note = p.Note,
        })],
    };

    private static PlantEntity MapToEntity(Plant p) => new()
    {
        Id = p.Id.ToString(),
        CommonName = p.CommonName,
        LatinName = p.LatinName,
        CreatedAt = p.CreatedAt,
        WateringIntervalDays = p.CareSchedule.WateringIntervalDays,
        FertilisingIntervalDays = p.CareSchedule.FertilisingIntervalDays,
        RepottingIntervalMonths = p.CareSchedule.RepottingIntervalMonths,
        CareNotes = p.CareSchedule.Notes,
        AcquiredOn = p.AcquisitionInfo.AcquiredOn,
        AcquisitionSource = p.AcquisitionInfo.Source,
        Price = p.AcquisitionInfo.Price,
        Currency = p.AcquisitionInfo.Currency,
    };

    private static PlantPhotoEntity MapPhotoToEntity(PlantPhoto p, Guid plantId) => new()
    {
        Id = p.Id.ToString(),
        PlantId = plantId.ToString(),
        FilePath = p.FilePath,
        TakenAt = p.TakenAt,
        Note = p.Note,
    };
}
