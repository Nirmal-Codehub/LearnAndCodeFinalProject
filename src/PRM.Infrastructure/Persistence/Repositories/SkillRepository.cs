using Microsoft.EntityFrameworkCore;
using PRM.Domain.Entities;
using PRM.Domain.Interfaces.Repositories;
using PRM.Infrastructure.Persistence;

namespace PRM.Infrastructure.Persistence.Repositories;

public class SkillRepository : GenericRepository<Skill>, ISkillRepository
{
    public SkillRepository(AppDbContext context) : base(context) { }

    public async Task<Skill?> GetByNameAndCategoryAsync(string name, string category) =>
        await _dbSet.FirstOrDefaultAsync(s => s.Name == name && s.Category.ToString() == category);

    public async Task<IEnumerable<EmployeeSkill>> GetEmployeeSkillsAsync(int employeeId) =>
        await _context.EmployeeSkills
            .Include(es => es.Skill)
            .Where(es => es.EmployeeId == employeeId)
            .ToListAsync();

    public async Task<EmployeeSkill?> GetEmployeeSkillAsync(int employeeId, int skillId) =>
        await _context.EmployeeSkills
            .FirstOrDefaultAsync(es => es.EmployeeId == employeeId && es.SkillId == skillId);

    public async Task AddEmployeeSkillAsync(EmployeeSkill employeeSkill)
    {
        await _context.EmployeeSkills.AddAsync(employeeSkill);
    }

    public Task UpdateEmployeeSkillAsync(EmployeeSkill employeeSkill)
    {
        _context.EmployeeSkills.Update(employeeSkill);
        return Task.CompletedTask;
    }

    public Task RemoveEmployeeSkillAsync(EmployeeSkill employeeSkill)
    {
        _context.EmployeeSkills.Remove(employeeSkill);
        return Task.CompletedTask;
    }
}
