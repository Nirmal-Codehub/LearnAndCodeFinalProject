namespace PRM.ConsoleClient.Models;

public class TimesheetSummaryModel
{
    public int Id { get; set; }
    public string WeekStartDate { get; set; } = string.Empty;
    public decimal TotalHours { get; set; }
    public string Status { get; set; } = string.Empty;
}

public class TimesheetDetailModel
{
    public int Id { get; set; }
    public string WeekStartDate { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public List<TimesheetEntryDetailModel> Entries { get; set; } = [];
}

public class TimesheetEntryDetailModel
{
    public string ProjectName { get; set; } = string.Empty;
    public decimal HoursWorked { get; set; }
    public List<string> ActivityTags { get; set; } = [];
}

public class TeamTimesheetEntryModel
{
    public string EmployeeName { get; set; } = string.Empty;
    public string ProjectName { get; set; } = string.Empty;
    public decimal Hours { get; set; }
    public string Status { get; set; } = string.Empty;
}
