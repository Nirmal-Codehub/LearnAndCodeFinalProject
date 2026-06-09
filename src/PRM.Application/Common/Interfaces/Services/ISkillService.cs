namespace PRM.Application.Common.Interfaces.Services;

public interface ISkillService
{
    Task<IEnumerable<EmployeeSkillSummary>> GetEmployeeSkillsAsync(int employeeId);
    Task AddSkillAsync(int employeeId, AddSkillRequest request);
    Task UpdateProficiencyAsync(int employeeId, int skillId, string proficiencyLevel);
    Task RemoveSkillAsync(int employeeId, int skillId);
}

public record AddSkillRequest(string SkillName, string Category, string ProficiencyLevel);

public record UpdateProficiencyRequest(string ProficiencyLevel);

public record EmployeeSkillSummary(int SkillId, string SkillName, string Category, string ProficiencyLevel);
