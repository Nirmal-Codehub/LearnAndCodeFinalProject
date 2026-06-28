using PRM.Domain.Entities;

namespace PRM.Domain.Interfaces.Repositories;

public interface IProjectRepository : IGenericRepository<Project>
{
    Task<IEnumerable<Project>> GetAllWithMilestonesAsync();
    Task<IEnumerable<Project>> GetByManagerIdAsync(int managerId);
    Task<Project?> GetWithMilestonesAsync(int id);
    Task<Project?> GetWithAllocationsAsync(int id);
    Task<IEnumerable<Project>> GetActiveAndPlannedAsync();
}
