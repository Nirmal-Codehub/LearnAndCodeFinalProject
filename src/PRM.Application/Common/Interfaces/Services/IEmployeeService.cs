using PRM.Domain.Enums;

namespace PRM.Application.Common.Interfaces.Services;

public interface IEmployeeService
{
    Task<IEnumerable<EmployeeSummary>> GetAllEmployeesAsync(EmployeeStatus? status = null, string? department = null);
    Task<IEnumerable<EmployeeSummary>> GetTeamByManagerIdAsync(int managerId);
    Task<EmployeeDetail> GetEmployeeDetailAsync(int id);
    Task UpdateEmployeeAsync(int id, UpdateEmployeeRequest request);
    Task DeactivateEmployeeAsync(int id);
    Task AssignManagerAsync(int employeeUserId, int managerUserId);
}

public record EmployeeSummary(
    int Id,
    string FullName,
    string Department,
    string Status,
    int? ManagerId,
    decimal UtilisationPercent
);

public record EmployeeDetail(
    int Id,
    string FullName,
    string Department,
    string Status,
    IEnumerable<SkillInfo> Skills,
    IEnumerable<AllocationInfo> ActiveAllocations,
    IEnumerable<string> RecentActivityTags
);

public record SkillInfo(string Name, string Category, string Proficiency);
public record AllocationInfo(int Id, string ProjectName, int Percent, DateOnly FromDate, DateOnly ToDate);

public record UpdateEmployeeRequest(string FullName, string Department);
