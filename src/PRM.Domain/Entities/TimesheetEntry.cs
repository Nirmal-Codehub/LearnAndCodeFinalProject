namespace PRM.Domain.Entities;

public class TimesheetEntry : BaseEntity
{
    public int TimesheetId { get; set; }
    public int ProjectId { get; set; }
    public decimal HoursWorked { get; set; }
    public DateTime CreatedAt { get; set; }

    public Timesheet Timesheet { get; set; } = null!;
    public Project Project { get; set; } = null!;
    public ICollection<ActivityTag> ActivityTags { get; set; } = [];
}
