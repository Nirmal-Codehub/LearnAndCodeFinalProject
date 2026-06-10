using PRM.Domain.Entities;

namespace PRM.Domain.Interfaces.Repositories;

public interface ITimesheetRepository : IGenericRepository<Timesheet>
{
    Task<Timesheet?> GetByEmployeeAndWeekAsync(int employeeId, DateOnly weekStart);
    Task<IEnumerable<Timesheet>> GetByEmployeeIdAsync(int employeeId);
    Task<IEnumerable<Timesheet>> GetTeamTimesheetsByWeekAsync(IEnumerable<int> employeeIds, DateOnly weekStart);
    Task<Timesheet?> GetWithEntriesAsync(int id);
    Task<IEnumerable<Timesheet>> GetRecentWithTagsAsync(IEnumerable<int> employeeIds, DateOnly since);
}
