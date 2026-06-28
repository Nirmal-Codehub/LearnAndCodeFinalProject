using Microsoft.EntityFrameworkCore;
using PRM.Domain.Entities;
using PRM.Domain.Interfaces.Repositories;
using PRM.Infrastructure.Persistence;

namespace PRM.Infrastructure.Persistence.Repositories;

public class AllocationRepository : GenericRepository<Allocation>, IAllocationRepository
{
    public AllocationRepository(AppDbContext context) : base(context) { }

    public async Task<IEnumerable<Allocation>> GetActiveByEmployeeIdAsync(int employeeId) =>
        await _dbSet
            .Include(a => a.Project)
            .Where(a => a.EmployeeId == employeeId && a.IsActive)
            .ToListAsync();

    public async Task<IEnumerable<Allocation>> GetActiveByProjectIdAsync(int projectId) =>
        await _dbSet
            .Include(a => a.Employee)
            .Where(a => a.ProjectId == projectId && a.IsActive)
            .ToListAsync();

    public async Task<int> GetTotalUtilisationInRangeAsync(
        int employeeId, DateOnly fromDate, DateOnly toDate, int? excludeAllocationId = null)
    {
        var query = _dbSet.Where(a =>
            a.EmployeeId == employeeId &&
            a.IsActive &&
            a.FromDate <= toDate &&
            a.ToDate >= fromDate);

        if (excludeAllocationId.HasValue)
            query = query.Where(a => a.Id != excludeAllocationId.Value);

        return await query.SumAsync(a => a.UtilisationPercent);
    }

    public async Task<IEnumerable<Allocation>> GetAllActiveAsync() =>
        await _dbSet
            .Include(a => a.Employee)
            .Include(a => a.Project)
            .Where(a => a.IsActive)
            .ToListAsync();

    public async Task<bool> HasActiveAllocationsAsync(int employeeId) =>
        await _dbSet.AnyAsync(a => a.EmployeeId == employeeId && a.IsActive);
}
