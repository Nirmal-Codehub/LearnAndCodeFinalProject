using Microsoft.EntityFrameworkCore;
using PRM.Domain.Entities;
using PRM.Domain.Interfaces.Repositories;
using PRM.Infrastructure.Persistence;

namespace PRM.Infrastructure.Persistence.Repositories;

public class SystemConfigurationRepository : GenericRepository<SystemConfiguration>, ISystemConfigurationRepository
{
    public SystemConfigurationRepository(AppDbContext context) : base(context) { }

    public async Task<SystemConfiguration?> GetByKeyAsync(string key) =>
        await _dbSet.FirstOrDefaultAsync(sc => sc.Key == key);

    public async Task<string?> GetValueAsync(string key) =>
        await _dbSet
            .Where(sc => sc.Key == key)
            .Select(sc => sc.Value)
            .FirstOrDefaultAsync();
}
