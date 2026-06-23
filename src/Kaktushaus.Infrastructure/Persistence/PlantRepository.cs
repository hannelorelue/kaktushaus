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

        var idStr = id.ToString();
        var photos = await conn.Table<PlantPhotoEntity>()
            .Where(p => p.PlantId == idStr)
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

        var plantIdStr = plant.Id.ToString();
        await conn.Table<PlantPhotoEntity>()
            .DeleteAsync(p => p.PlantId == plantIdStr);
        await conn.InsertAllAsync(plant.Photos.Select(p => MapPhotoToEntity(p, plant.Id)));
    }

    public async Task DeleteAsync(Guid id)
    {
        var conn = await db.GetConnectionAsync();
        var idStr = id.ToString();
        await conn.Table<PlantPhotoEntity>().DeleteAsync(p => p.PlantId == idStr);
        await conn.DeleteAsync<PlantEntity>(idStr);
    }

    public async Task<IEnumerable<Plant>> GetByLocationAsync(Guid? locationId)
    {
        var conn = await db.GetConnectionAsync();
        var locationIdStr = locationId?.ToString();
        var entities = locationIdStr is null
            ? await conn.Table<PlantEntity>().Where(p => p.LocationId == null).ToListAsync()
            : await conn.Table<PlantEntity>().Where(p => p.LocationId == locationIdStr).ToListAsync();
        var allPhotos = await conn.Table<PlantPhotoEntity>().ToListAsync();
        return entities.Select(e => MapToDomain(e, allPhotos.Where(p => p.PlantId == e.Id)));
    }

    public async Task<Plant?> GetByShortIdAsync(string shortId)
    {
        var conn = await db.GetConnectionAsync();
        var entity = await conn.Table<PlantEntity>()
            .Where(e => e.ShortId == shortId)
            .FirstOrDefaultAsync();
        if (entity is null) return null;
        var idStr = entity.Id;
        var photos = await conn.Table<PlantPhotoEntity>()
            .Where(p => p.PlantId == idStr)
            .ToListAsync();
        return MapToDomain(entity, photos);
    }

    public async Task<IEnumerable<string>> GetAllShortIdsAsync()
    {
        var conn = await db.GetConnectionAsync();
        var entities = await conn.Table<PlantEntity>().ToListAsync();
        return entities
            .Where(e => !string.IsNullOrWhiteSpace(e.ShortId))
            .Select(e => e.ShortId!);
    }

    private static Plant MapToDomain(PlantEntity e, IEnumerable<PlantPhotoEntity> photos) => new()
    {
        Id = Guid.Parse(e.Id),
        ShortId = e.ShortId ?? string.Empty,
        LocationId = e.LocationId is null ? null : Guid.Parse(e.LocationId),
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
        WinterCare = new WinterCare
        {
            CanOverwinterOutdoors = e.CanOverwinterOutdoors,
            MinTemperatureCelsius = e.MinTemperatureCelsius,
            Notes = e.WinterCareNotes,
        },
        AcquisitionInfo = new AcquisitionInfo
        {
            AcquiredOn = e.AcquiredOn,
            Source = e.AcquisitionSource,
            Price = e.Price,
            Currency = e.Currency,
        },
        BloomInfo = new BloomInfo
        {
            PrimaryColor = e.BloomPrimaryColor,
            DurationDays = e.BloomDurationDays,
            TimeOfDay = e.BloomTimeOfDay.HasValue ? (BloomTime)e.BloomTimeOfDay.Value : null,
            FlowerSizeCm = e.BloomFlowerSizeCm,
            Frequency = e.BloomFrequency.HasValue ? (BloomFrequency)e.BloomFrequency.Value : null,
            SelfFertile = e.BloomSelfFertile,
            Fruit = e.BloomFruit,
            Notes = e.BloomNotes,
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
        ShortId = string.IsNullOrWhiteSpace(p.ShortId) ? null : p.ShortId,
        LocationId = p.LocationId?.ToString(),
        CommonName = p.CommonName,
        LatinName = p.LatinName,
        CreatedAt = p.CreatedAt,
        WateringIntervalDays = p.CareSchedule.WateringIntervalDays,
        FertilisingIntervalDays = p.CareSchedule.FertilisingIntervalDays,
        RepottingIntervalMonths = p.CareSchedule.RepottingIntervalMonths,
        CareNotes = p.CareSchedule.Notes,
        CanOverwinterOutdoors = p.WinterCare.CanOverwinterOutdoors,
        MinTemperatureCelsius = p.WinterCare.MinTemperatureCelsius,
        WinterCareNotes = p.WinterCare.Notes,
        AcquiredOn = p.AcquisitionInfo.AcquiredOn,
        AcquisitionSource = p.AcquisitionInfo.Source,
        Price = p.AcquisitionInfo.Price,
        Currency = p.AcquisitionInfo.Currency,
        BloomPrimaryColor = p.BloomInfo.PrimaryColor,
        BloomDurationDays = p.BloomInfo.DurationDays,
        BloomTimeOfDay = p.BloomInfo.TimeOfDay.HasValue ? (int)p.BloomInfo.TimeOfDay.Value : null,
        BloomFlowerSizeCm = p.BloomInfo.FlowerSizeCm,
        BloomFrequency = p.BloomInfo.Frequency.HasValue ? (int)p.BloomInfo.Frequency.Value : null,
        BloomSelfFertile = p.BloomInfo.SelfFertile,
        BloomFruit = p.BloomInfo.Fruit,
        BloomNotes = p.BloomInfo.Notes,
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
