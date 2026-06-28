namespace PRM.Application.Common.Interfaces.Services;

public interface ITimesheetService
{
    Task SubmitTimesheetAsync(int employeeId, SubmitTimesheetRequest request);
    Task<IEnumerable<TimesheetSummary>> GetEmployeeTimesheetHistoryAsync(int employeeId);
    Task<TimesheetDetail> GetTimesheetDetailAsync(int timesheetId, int requestingEmployeeId);
    Task<IEnumerable<TeamTimesheetEntry>> GetTeamTimesheetsByWeekAsync(int managerId, DateOnly weekStart);
    Task<bool> HasMissingTimesheetAsync(int employeeId);
    Task MarkMissedTimesheetsAsync();
}

public record SubmitTimesheetRequest(
    DateOnly WeekStartDate,
    IEnumerable<TimesheetEntryRequest> Entries
);

public record TimesheetEntryRequest(
    int ProjectId,
    decimal HoursWorked,
    IEnumerable<string> ActivityTags
);

public record TimesheetSummary(
    int Id,
    DateOnly WeekStartDate,
    decimal TotalHours,
    string Status
);

public record TimesheetDetail(
    int Id,
    DateOnly WeekStartDate,
    string Status,
    IEnumerable<TimesheetEntryDetail> Entries
);

public record TimesheetEntryDetail(
    string ProjectName,
    decimal HoursWorked,
    IEnumerable<string> ActivityTags
);

public record TeamTimesheetEntry(
    string EmployeeName,
    string ProjectName,
    decimal Hours,
    string Status
);
