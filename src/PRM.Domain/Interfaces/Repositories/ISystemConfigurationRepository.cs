using PRM.Domain.Entities;

namespace PRM.Domain.Interfaces.Repositories;

public interface ISystemConfigurationRepository : IGenericRepository<SystemConfiguration>
{
    Task<SystemConfiguration?> GetByKeyAsync(string key);
    Task<string?> GetValueAsync(string key);
}
