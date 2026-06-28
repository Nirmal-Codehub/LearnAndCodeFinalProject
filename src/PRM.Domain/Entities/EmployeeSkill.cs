using PRM.Domain.Enums;

namespace PRM.Domain.Entities;

public class EmployeeSkill : BaseEntity
{
    public int EmployeeId { get; set; }
    public int SkillId { get; set; }
    public ProficiencyLevel ProficiencyLevel { get; set; }
    public DateTime CreatedAt { get; set; }

    public Employee Employee { get; set; } = null!;
    public Skill Skill { get; set; } = null!;
}
