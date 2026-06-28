using PRM.Domain.Entities;

namespace PRM.Domain.Interfaces.Repositories;

public interface IMilestoneRepository : IGenericRepository<Milestone>
{
    Task<IEnumerable<Milestone>> GetByProjectIdAsync(int projectId);
    Task<IEnumerable<Milestone>> GetOverdueMilestonesAsync();
}
