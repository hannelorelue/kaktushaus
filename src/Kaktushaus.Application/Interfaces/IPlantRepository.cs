using Kaktushaus.Domain.Models;

namespace Kaktushaus.Application.Interfaces;

public interface IPlantRepository
{
    Task<IEnumerable<Plant>> GetAllAsync();
    Task<Plant?> GetByIdAsync(Guid id);
    Task AddAsync(Plant plant);
    Task UpdateAsync(Plant plant);
    Task DeleteAsync(Guid id);
    Task<IEnumerable<Plant>> GetByLocationAsync(Guid? locationId);
    Task<Plant?> GetByShortIdAsync(string shortId);
    Task<IEnumerable<string>> GetAllShortIdsAsync();
}
