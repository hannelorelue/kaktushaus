using Kaktushaus.Application.Helpers;
using Kaktushaus.Application.Interfaces;
using Kaktushaus.Domain.Models;

namespace Kaktushaus.Application.UseCases;

public class AddPlantUseCase(IPlantRepository repository)
{
    public async Task ExecuteAsync(Plant plant)
    {
        if (string.IsNullOrWhiteSpace(plant.ShortId))
        {
            var existingIds = await repository.GetAllShortIdsAsync();
            plant.ShortId = ShortIdGenerator.Generate(plant.LatinName, existingIds);
        }
        await repository.AddAsync(plant);
    }
}
