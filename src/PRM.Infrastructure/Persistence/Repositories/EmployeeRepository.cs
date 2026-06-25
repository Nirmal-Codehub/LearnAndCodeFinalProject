using Microsoft.EntityFrameworkCore;
using PRM.Domain.Entities;
using PRM.Domain.Enums;
using PRM.Domain.Interfaces.Repositories;
using PRM.Infrastructure.Persistence;

namespace PRM.Infrastructure.Persistence.Repositories;

public class EmployeeRepository : GenericRepository<Employee>, IEmployeeRepository
{
    public EmployeeRepository(AppDbContext context) : base(context) { }

    public async Task<Employee?> GetByUserIdAsync(int userId) =>
        await _dbSet.Include(e => e.User).FirstOrDefaultAsync(e => e.UserId == userId);

    public async Task<Employee?> GetWithDetailsAsync(int id) =>
        await _dbSet
            .Include(e => e.User)
            .Include(e => e.Manager)
            .Include(e => e.Skills).ThenInclude(s => s.Skill)
            .Include(e => e.Allocations).ThenInclude(a => a.Project)
            .FirstOrDefaultAsync(e => e.Id == id);

    public async Task<IEnumerable<Employee>> GetByManagerIdAsync(int managerId) =>
        await _dbSet
            .Include(e => e.User)
            .Include(e => e.Manager)
            .Include(e => e.Skills).ThenInclude(s => s.Skill)
            .Where(e => e.ManagerId == managerId && e.IsActive)
            .ToListAsync();

    public async Task<IEnumerable<Employee>> GetAllWithSkillsAsync() =>
        await _dbSet
            .Include(e => e.User)
            .Include(e => e.Skills).ThenInclude(s => s.Skill)
            .Where(e => e.IsActive)
            .ToListAsync();

    public async Task<IEnumerable<Employee>> GetByStatusAsync(EmployeeStatus status) =>
        await _dbSet
            .Include(e => e.User)
            .Where(e => e.Status == status && e.IsActive)
            .ToListAsync();

    public async Task<IEnumerable<Employee>> GetFilteredAsync(EmployeeStatus? status, string? department, int? managerId)
    {
        var query = _dbSet.Include(e => e.User).Include(e => e.Manager).Where(e => e.IsActive);

        if (status.HasValue)
            query = query.Where(e => e.Status == status.Value);

        if (!string.IsNullOrWhiteSpace(department))
            query = query.Where(e => e.Department == department);

        if (managerId.HasValue)
            query = query.Where(e => e.ManagerId == managerId.Value);

        return await query.ToListAsync();
    }
}
