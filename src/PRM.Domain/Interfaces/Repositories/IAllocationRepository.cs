using PRM.Domain.Entities;

namespace PRM.Domain.Interfaces.Repositories;

public interface IAllocationRepository : IGenericRepository<Allocation>
{
    Task<IEnumerable<Allocation>> GetActiveByEmployeeIdAsync(int employeeId);
    Task<IEnumerable<Allocation>> GetActiveByProjectIdAsync(int projectId);
    Task<int> GetTotalUtilisationInRangeAsync(int employeeId, DateOnly fromDate, DateOnly toDate, int? excludeAllocationId = null);
    Task<IEnumerable<Allocation>> GetAllActiveAsync();
    Task<bool> HasActiveAllocationsAsync(int employeeId);
}
