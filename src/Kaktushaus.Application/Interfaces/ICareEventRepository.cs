using Kaktushaus.Domain.Models;

namespace Kaktushaus.Application.Interfaces;

public interface ICareEventRepository
{
    Task AddAsync(CareEvent careEvent);
    Task<IEnumerable<CareEvent>> GetByPlantIdAsync(Guid plantId);
    Task<CareEvent?> GetLastByTypeAsync(Guid plantId, CareEventType type);
}
