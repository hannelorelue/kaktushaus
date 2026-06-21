using Kaktushaus.Application.Interfaces;
using Kaktushaus.Domain.Models;

namespace Kaktushaus.Application.UseCases;

public class BulkRecordCareEventUseCase(ICareEventRepository repository)
{
    public async Task ExecuteAsync(IEnumerable<Guid> plantIds, CareEventType type)
    {
        foreach (var id in plantIds)
            await repository.AddAsync(new CareEvent { PlantId = id, Type = type });
    }
}
