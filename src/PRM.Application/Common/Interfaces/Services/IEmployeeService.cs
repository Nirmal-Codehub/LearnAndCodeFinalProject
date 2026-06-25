using PRM.Domain.Enums;

namespace PRM.Application.Common.Interfaces.Services;

public interface IEmployeeService
{
    Task<EmployeeSummary> CreateEmployeeAsync(CreateEmployeeRequest request);
    Task<IEnumerable<EmployeeSummary>> GetAllEmployeesAsync(EmployeeStatus? status = null, string? department = null);
    Task<IEnumerable<EmployeeSummary>> GetTeamByManagerIdAsync(int managerId);
    Task<EmployeeDetail> GetEmployeeDetailAsync(int id);
    Task UpdateEmployeeAsync(int id, UpdateEmployeeRequest request);
    Task DeactivateEmployeeAsync(int id);
    Task AssignManagerAsync(int employeeId, int managerUserId);
    Task<EmployeeSummary?> GetByUserIdAsync(int userId);
}

public record CreateEmployeeRequest(int UserId, string Department);

public record AssignManagerRequest(int ManagerUserId);

public record UpdateEmployeeRequest(string FullName, string Department);

public record EmployeeSummary(
    int Id,
    string FullName,
    string Department,
    string Status,
    string Role,
    int? ManagerId,
    string? ManagerName,
    decimal UtilisationPercent
);

public record EmployeeDetail(
    int Id,
    string FullName,
    string Department,
    string Status,
    string Role,
    int? ManagerId,
    string? ManagerName,
    IEnumerable<SkillInfo> Skills,
    IEnumerable<AllocationInfo> ActiveAllocations,
    IEnumerable<string> RecentActivityTags
);

public record SkillInfo(string Name, string Category, string Proficiency);
public record AllocationInfo(int Id, string ProjectName, int Percent, DateOnly FromDate, DateOnly ToDate);
