using Kaktushaus.Application.Interfaces;
using Kaktushaus.Domain.Models;

namespace Kaktushaus.Infrastructure.Persistence;

public class PlantRepository : IPlantRepository
{
    // TODO: inject SQLite connection (sqlite-net-pcl)
    public Task<IEnumerable<Plant>> GetAllAsync() => throw new NotImplementedException();
    public Task<Plant?> GetByIdAsync(Guid id) => throw new NotImplementedException();
    public Task AddAsync(Plant plant) => throw new NotImplementedException();
    public Task UpdateAsync(Plant plant) => throw new NotImplementedException();
    public Task DeleteAsync(Guid id) => throw new NotImplementedException();
}
