using Kaktushaus.Application.Interfaces;
using Kaktushaus.Domain.Models;

namespace Kaktushaus.Application.UseCases;

public class AddPlantUseCase(IPlantRepository repository)
{
    public Task ExecuteAsync(Plant plant) => repository.AddAsync(plant);
}
