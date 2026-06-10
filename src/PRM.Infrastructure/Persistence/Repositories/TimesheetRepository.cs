using Microsoft.EntityFrameworkCore;
using PRM.Domain.Entities;
using PRM.Domain.Interfaces.Repositories;
using PRM.Infrastructure.Persistence;

namespace PRM.Infrastructure.Persistence.Repositories;

public class TimesheetRepository : GenericRepository<Timesheet>, ITimesheetRepository
{
    public TimesheetRepository(AppDbContext context) : base(context) { }

    public async Task<Timesheet?> GetByEmployeeAndWeekAsync(int employeeId, DateOnly weekStart) =>
        await _dbSet.FirstOrDefaultAsync(t =>
            t.EmployeeId == employeeId && t.WeekStartDate == weekStart);

    public async Task<IEnumerable<Timesheet>> GetByEmployeeIdAsync(int employeeId) =>
        await _dbSet
            .Where(t => t.EmployeeId == employeeId)
            .OrderByDescending(t => t.WeekStartDate)
            .ToListAsync();

    public async Task<IEnumerable<Timesheet>> GetTeamTimesheetsByWeekAsync(
        IEnumerable<int> employeeIds, DateOnly weekStart) =>
        await _dbSet
            .Include(t => t.Employee)
            .Include(t => t.Entries).ThenInclude(e => e.Project)
            .Where(t => employeeIds.Contains(t.EmployeeId) && t.WeekStartDate == weekStart)
            .ToListAsync();

    public async Task<Timesheet?> GetWithEntriesAsync(int id) =>
        await _dbSet
            .Include(t => t.Entries).ThenInclude(e => e.Project)
            .Include(t => t.Entries).ThenInclude(e => e.ActivityTags)
            .FirstOrDefaultAsync(t => t.Id == id);

    public async Task<IEnumerable<Timesheet>> GetRecentWithTagsAsync(
        IEnumerable<int> employeeIds, DateOnly since) =>
        await _dbSet
            .Include(t => t.Entries).ThenInclude(e => e.ActivityTags)
            .Where(t => employeeIds.Contains(t.EmployeeId) && t.WeekStartDate >= since)
            .ToListAsync();
}
