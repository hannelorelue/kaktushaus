using Kaktushaus.Application.Interfaces;
using Kaktushaus.Domain.Models;

namespace Kaktushaus.Application.UseCases;

public class RecordCareEventUseCase(ICareEventRepository repository)
{
    public Task ExecuteAsync(Guid plantId, CareEventType type) =>
        repository.AddAsync(new CareEvent { PlantId = plantId, Type = type });
}
