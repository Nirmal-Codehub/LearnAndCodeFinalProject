using Microsoft.EntityFrameworkCore;
using PRM.Domain.Entities;
using PRM.Domain.Enums;
using PRM.Domain.Interfaces.Repositories;
using PRM.Infrastructure.Persistence;

namespace PRM.Infrastructure.Persistence.Repositories;

public class ProjectRepository : GenericRepository<Project>, IProjectRepository
{
    public ProjectRepository(AppDbContext context) : base(context) { }

    public async Task<IEnumerable<Project>> GetAllWithMilestonesAsync() =>
        await _dbSet
            .Include(p => p.Manager)
            .Include(p => p.Milestones)
            .OrderBy(p => p.Name)
            .ToListAsync();

    public async Task<IEnumerable<Project>> GetByManagerIdAsync(int managerId) =>
        await _dbSet
            .Include(p => p.Manager)
            .Include(p => p.Milestones)
            .Where(p => p.ManagerId == managerId)
            .ToListAsync();

    public async Task<Project?> GetWithMilestonesAsync(int id) =>
        await _dbSet
            .Include(p => p.Manager)
            .Include(p => p.Milestones)
            .FirstOrDefaultAsync(p => p.Id == id);

    public async Task<Project?> GetWithAllocationsAsync(int id) =>
        await _dbSet
            .Include(p => p.Manager)
            .Include(p => p.Milestones)
            .Include(p => p.Allocations).ThenInclude(a => a.Employee)
            .FirstOrDefaultAsync(p => p.Id == id);

    public async Task<IEnumerable<Project>> GetActiveAndPlannedAsync() =>
        await _dbSet
            .Where(p => p.Status == ProjectStatus.Active || p.Status == ProjectStatus.Planned)
            .ToListAsync();
}
