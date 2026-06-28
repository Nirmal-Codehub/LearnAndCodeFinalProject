using PRM.Domain.Enums;

namespace PRM.Domain.Entities;

public class Employee : BaseEntity
{
    public int UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public EmployeeStatus Status { get; set; } = EmployeeStatus.Bench;
    public int? ManagerId { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public User User { get; set; } = null!;
    public User? Manager { get; set; }
    public ICollection<EmployeeSkill> Skills { get; set; } = [];
    public ICollection<Allocation> Allocations { get; set; } = [];
    public ICollection<Timesheet> Timesheets { get; set; } = [];
}
