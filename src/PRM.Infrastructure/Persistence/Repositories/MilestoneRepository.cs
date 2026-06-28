using Microsoft.EntityFrameworkCore;
using PRM.Domain.Entities;
using PRM.Domain.Enums;
using PRM.Domain.Interfaces.Repositories;
using PRM.Infrastructure.Persistence;

namespace PRM.Infrastructure.Persistence.Repositories;

public class MilestoneRepository : GenericRepository<Milestone>, IMilestoneRepository
{
    public MilestoneRepository(AppDbContext context) : base(context) { }

    public async Task<IEnumerable<Milestone>> GetByProjectIdAsync(int projectId) =>
        await _dbSet
            .Where(m => m.ProjectId == projectId)
            .OrderBy(m => m.DueDate)
            .ToListAsync();

    public async Task<IEnumerable<Milestone>> GetOverdueMilestonesAsync()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        return await _dbSet
            .Where(m => m.DueDate < today && m.Status != MilestoneStatus.Done)
            .Include(m => m.Project)
            .ToListAsync();
    }
}
