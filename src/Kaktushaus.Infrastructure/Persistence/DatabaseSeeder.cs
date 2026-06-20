using Kaktushaus.Application.Interfaces;
using Kaktushaus.Domain.Models;

namespace Kaktushaus.Infrastructure.Persistence;

public class DatabaseSeeder(IPlantRepository repository)
{
    public async Task SeedAsync()
    {
        var existing = await repository.GetAllAsync();
        if (existing.Any()) return;

        var plant = new Plant
        {
            CommonName = "Ball cactus",
            LatinName = "Notocactus ottonis",
            AcquisitionInfo = new AcquisitionInfo
            {
                AcquiredOn = new DateTime(2026, 6, 6),
                Source = "Nursery",
            },
            CareSchedule = new CareSchedule
            {
                WateringIntervalDays = 14,
                FertilisingIntervalDays = 30,
                RepottingIntervalMonths = 24,
            },
        };

        await repository.AddAsync(plant);
    }
}
