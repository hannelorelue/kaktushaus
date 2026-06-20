using Kaktushaus.Application.Interfaces;
using Kaktushaus.Domain.Models;

namespace Kaktushaus.Application.UseCases;

public class UpdatePlantUseCase(IPlantRepository repository)
{
    public Task ExecuteAsync(Plant plant) => repository.UpdateAsync(plant);
}
