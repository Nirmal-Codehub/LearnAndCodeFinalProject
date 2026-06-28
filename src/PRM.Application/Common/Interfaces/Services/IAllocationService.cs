namespace PRM.Application.Common.Interfaces.Services;

public interface IAllocationService
{
    Task<AllocationResult> CreateAllocationAsync(CreateAllocationRequest request, int requestingManagerId);
    Task EndAllocationAsync(int allocationId, int requestingManagerId);
    Task<IEnumerable<AllocationInfo>> GetAllAllocationsAsync();
    Task<IEnumerable<AllocationInfo>> GetProjectAllocationsAsync(int projectId);
    Task<IEnumerable<AllocationInfo>> GetEmployeeAllocationsAsync(int employeeId);
}

public record CreateAllocationRequest(
    int EmployeeId,
    int ProjectId,
    int UtilisationPercent,
    DateOnly FromDate,
    DateOnly ToDate
);

public record AllocationResult(
    int AllocationId,
    string EmployeeName,
    string ProjectName,
    int UtilisationPercent,
    DateOnly FromDate,
    DateOnly ToDate
);
