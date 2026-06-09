using PRM.Domain.Entities;

namespace PRM.Domain.Interfaces.Repositories;

public interface ISkillRepository : IGenericRepository<Skill>
{
    Task<Skill?> GetByNameAndCategoryAsync(string name, string category);
    Task<IEnumerable<EmployeeSkill>> GetEmployeeSkillsAsync(int employeeId);
    Task<EmployeeSkill?> GetEmployeeSkillAsync(int employeeId, int skillId);
    Task AddEmployeeSkillAsync(EmployeeSkill employeeSkill);
    Task UpdateEmployeeSkillAsync(EmployeeSkill employeeSkill);
    Task RemoveEmployeeSkillAsync(EmployeeSkill employeeSkill);
}
