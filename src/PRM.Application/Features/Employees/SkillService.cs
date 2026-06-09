using PRM.Application.Common.Interfaces.Infrastructure;
using PRM.Application.Common.Interfaces.Services;
using PRM.Domain.Entities;
using PRM.Domain.Enums;
using PRM.Domain.Exceptions;
using PRM.Domain.Interfaces.Repositories;

namespace PRM.Application.Features.Employees;

public class SkillService : ISkillService
{
    private readonly ISkillRepository _skillRepository;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IDateTimeProvider _dateTimeProvider;

    public SkillService(
        ISkillRepository skillRepository,
        IEmployeeRepository employeeRepository,
        IDateTimeProvider dateTimeProvider)
    {
        _skillRepository = skillRepository;
        _employeeRepository = employeeRepository;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<IEnumerable<EmployeeSkillSummary>> GetEmployeeSkillsAsync(int employeeId)
    {
        var skills = await _skillRepository.GetEmployeeSkillsAsync(employeeId);

        return skills.Select(es => new EmployeeSkillSummary(
            es.SkillId,
            es.Skill.Name,
            es.Skill.Category.ToString(),
            es.ProficiencyLevel.ToString()
        ));
    }

    public async Task AddSkillAsync(int employeeId, AddSkillRequest request)
    {
        var employee = await _employeeRepository.GetByIdAsync(employeeId);

        if (employee == null)
            throw new NotFoundException("Employee", employeeId);

        if (!Enum.TryParse<SkillCategory>(request.Category, ignoreCase: true, out var category))
            throw new BusinessRuleException(
                $"Category '{request.Category}' is not valid. Use: Backend, Frontend, DevOps, QA, or Other.");

        if (!Enum.TryParse<ProficiencyLevel>(request.ProficiencyLevel, ignoreCase: true, out var proficiency))
            throw new BusinessRuleException(
                $"Proficiency '{request.ProficiencyLevel}' is not valid. Use: Beginner, Intermediate, or Advanced.");

        // Use existing skill or create a new one
        var skill = await _skillRepository.GetByNameAndCategoryAsync(request.SkillName, category.ToString());
        if (skill == null)
        {
            skill = new Skill { Name = request.SkillName, Category = category };
            await _skillRepository.AddAsync(skill);
            await _skillRepository.SaveChangesAsync();
        }

        var existing = await _skillRepository.GetEmployeeSkillAsync(employeeId, skill.Id);
        if (existing != null)
            throw new BusinessRuleException($"Employee already has skill '{request.SkillName}' in their profile.");

        var employeeSkill = new EmployeeSkill
        {
            EmployeeId = employeeId,
            SkillId = skill.Id,
            ProficiencyLevel = proficiency,
            CreatedAt = _dateTimeProvider.UtcNow
        };

        await _skillRepository.AddEmployeeSkillAsync(employeeSkill);
        await _skillRepository.SaveChangesAsync();
    }

    public async Task UpdateProficiencyAsync(int employeeId, int skillId, string proficiencyLevel)
    {
        if (!Enum.TryParse<ProficiencyLevel>(proficiencyLevel, ignoreCase: true, out var proficiency))
            throw new BusinessRuleException(
                $"Proficiency '{proficiencyLevel}' is not valid. Use: Beginner, Intermediate, or Advanced.");

        var employeeSkill = await _skillRepository.GetEmployeeSkillAsync(employeeId, skillId);

        if (employeeSkill == null)
            throw new NotFoundException("EmployeeSkill", $"{employeeId}/{skillId}");

        employeeSkill.ProficiencyLevel = proficiency;

        await _skillRepository.UpdateEmployeeSkillAsync(employeeSkill);
        await _skillRepository.SaveChangesAsync();
    }

    public async Task RemoveSkillAsync(int employeeId, int skillId)
    {
        var employeeSkill = await _skillRepository.GetEmployeeSkillAsync(employeeId, skillId);

        if (employeeSkill == null)
            throw new NotFoundException("EmployeeSkill", $"{employeeId}/{skillId}");

        await _skillRepository.RemoveEmployeeSkillAsync(employeeSkill);
        await _skillRepository.SaveChangesAsync();
    }
}
