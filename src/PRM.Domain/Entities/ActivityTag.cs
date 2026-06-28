namespace PRM.Domain.Entities;

public class ActivityTag : BaseEntity
{
    public int TimesheetEntryId { get; set; }
    public string TagName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    public TimesheetEntry TimesheetEntry { get; set; } = null!;
}
