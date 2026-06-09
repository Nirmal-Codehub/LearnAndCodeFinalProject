namespace PRM.Application.Common.Interfaces.Services;

public interface IAllocationService
{
    Task<AllocationResult> CreateAllocationAsync(CreateAllocationRequest request, int requestingManagerId);
    Task EndAllocationAsync(int allocationId, int requestingManagerId);
    Task<IEnumerable<AllocationSummary>> GetAllAllocationsAsync();
    Task<IEnumerable<AllocationSummary>> GetProjectAllocationsAsync(int projectId);
    Task<IEnumerable<AllocationSummary>> GetEmployeeAllocationsAsync(int employeeId);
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

public record AllocationSummary(
    int AllocationId,
    int ProjectId,
    string EmployeeName,
    string ProjectName,
    int Percent,
    DateOnly FromDate,
    DateOnly ToDate
);
