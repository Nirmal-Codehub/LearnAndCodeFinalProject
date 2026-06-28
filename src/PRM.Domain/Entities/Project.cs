using PRM.Domain.Enums;

namespace PRM.Domain.Entities;

public class Project : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public ProjectStatus Status { get; set; } = ProjectStatus.Planned;
    public int ManagerId { get; set; }
    public int TotalStoryPoints { get; set; }
    public ProjectHealth Health { get; set; } = ProjectHealth.OnTrack;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public User Manager { get; set; } = null!;
    public ICollection<Milestone> Milestones { get; set; } = [];
    public ICollection<Allocation> Allocations { get; set; } = [];
    public ICollection<TimesheetEntry> TimesheetEntries { get; set; } = [];
}
