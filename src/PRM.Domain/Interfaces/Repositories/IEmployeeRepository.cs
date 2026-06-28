using PRM.Domain.Entities;
using PRM.Domain.Enums;

namespace PRM.Domain.Interfaces.Repositories;

public interface IEmployeeRepository : IGenericRepository<Employee>
{
    Task<Employee?> GetByUserIdAsync(int userId);
    Task<Employee?> GetWithDetailsAsync(int id);
    Task<IEnumerable<Employee>> GetByManagerIdAsync(int managerId);
    Task<IEnumerable<Employee>> GetAllWithSkillsAsync();
    Task<IEnumerable<Employee>> GetByStatusAsync(EmployeeStatus status);
    Task<IEnumerable<Employee>> GetFilteredAsync(EmployeeStatus? status, string? department, int? managerId);
}
