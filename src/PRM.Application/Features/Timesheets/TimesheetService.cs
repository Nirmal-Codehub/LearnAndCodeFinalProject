using PRM.Application.Common.Interfaces.Infrastructure;
using PRM.Application.Common.Interfaces.Services;
using PRM.Domain.Entities;
using PRM.Domain.Enums;
using PRM.Domain.Exceptions;
using PRM.Domain.Interfaces.Repositories;

namespace PRM.Application.Features.Timesheets;

public class TimesheetService : ITimesheetService
{
    private readonly ITimesheetRepository _timesheetRepository;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IAllocationRepository _allocationRepository;
    private readonly IProjectRepository _projectRepository;
    private readonly IDateTimeProvider _dateTimeProvider;

    public TimesheetService(
        ITimesheetRepository timesheetRepository,
        IEmployeeRepository employeeRepository,
        IAllocationRepository allocationRepository,
        IProjectRepository projectRepository,
        IDateTimeProvider dateTimeProvider)
    {
        _timesheetRepository = timesheetRepository;
        _employeeRepository = employeeRepository;
        _allocationRepository = allocationRepository;
        _projectRepository = projectRepository;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task SubmitTimesheetAsync(int employeeId, SubmitTimesheetRequest request)
    {
        var employee = await _employeeRepository.GetByIdAsync(employeeId);
        if (employee == null)
            throw new NotFoundException("Employee", employeeId);

        if (request.WeekStartDate.DayOfWeek != DayOfWeek.Monday)
            throw new BusinessRuleException("Week start date must be a Monday.");

        var existing = await _timesheetRepository.GetByEmployeeAndWeekAsync(employeeId, request.WeekStartDate);
        if (existing != null)
            throw new BusinessRuleException($"A timesheet for the week of {request.WeekStartDate:dd-MM-yyyy} has already been submitted.");

        var entries = request.Entries.ToList();
        if (entries.Count == 0)
            throw new BusinessRuleException("At least one project entry is required.");

        if (entries.Any(e => e.HoursWorked <= 0))
            throw new BusinessRuleException("Hours worked must be greater than 0 for each entry.");

        var totalHours = entries.Sum(e => e.HoursWorked);
        if (totalHours > 80)
            throw new BusinessRuleException("Total hours cannot exceed 80 per week.");

        // Validate projects are in employee's active allocations for this week
        var activeAllocations = await _allocationRepository.GetActiveByEmployeeIdAsync(employeeId);
        var weekEnd = request.WeekStartDate.AddDays(6);
        var allocatedProjectIds = activeAllocations
            .Where(a => a.FromDate <= weekEnd && a.ToDate >= request.WeekStartDate)
            .Select(a => a.ProjectId)
            .ToHashSet();

        foreach (var entry in entries)
        {
            if (!allocatedProjectIds.Contains(entry.ProjectId))
                throw new BusinessRuleException($"You are not allocated to project ID {entry.ProjectId} during this week.");
        }

        var now = _dateTimeProvider.UtcNow;

        var timesheet = new Timesheet
        {
            EmployeeId = employeeId,
            WeekStartDate = request.WeekStartDate,
            TotalHours = totalHours,
            Status = TimesheetStatus.Submitted,
            SubmittedAt = now,
            CreatedAt = now
        };

        foreach (var entryReq in entries)
        {
            var entry = new TimesheetEntry
            {
                ProjectId = entryReq.ProjectId,
                HoursWorked = entryReq.HoursWorked,
                CreatedAt = now
            };

            foreach (var tag in entryReq.ActivityTags.Where(t => !string.IsNullOrWhiteSpace(t)))
                entry.ActivityTags.Add(new ActivityTag { TagName = tag.Trim(), CreatedAt = now });

            timesheet.Entries.Add(entry);
        }

        await _timesheetRepository.AddAsync(timesheet);
        await _timesheetRepository.SaveChangesAsync();
    }

    public async Task<IEnumerable<TimesheetSummary>> GetEmployeeTimesheetHistoryAsync(int employeeId)
    {
        var employee = await _employeeRepository.GetByIdAsync(employeeId);
        if (employee == null)
            throw new NotFoundException("Employee", employeeId);

        var timesheets = await _timesheetRepository.GetByEmployeeIdAsync(employeeId);

        return timesheets.Select(t => new TimesheetSummary(
            t.Id,
            t.WeekStartDate,
            t.TotalHours,
            t.Status.ToString()
        ));
    }

    public async Task<TimesheetDetail> GetTimesheetDetailAsync(int timesheetId, int requestingEmployeeId)
    {
        var timesheet = await _timesheetRepository.GetWithEntriesAsync(timesheetId);
        if (timesheet == null)
            throw new NotFoundException("Timesheet", timesheetId);

        // Employees can only see their own timesheets; requestingEmployeeId = 0 means Manager/Admin
        if (requestingEmployeeId > 0 && timesheet.EmployeeId != requestingEmployeeId)
            throw new UnauthorizedAccessException("You can only view your own timesheets.");

        var entries = timesheet.Entries.Select(e => new TimesheetEntryDetail(
            e.Project?.Name ?? "—",
            e.HoursWorked,
            e.ActivityTags.Select(t => t.TagName)
        ));

        return new TimesheetDetail(timesheet.Id, timesheet.WeekStartDate, timesheet.Status.ToString(), entries);
    }

    public async Task<IEnumerable<TeamTimesheetEntry>> GetTeamTimesheetsByWeekAsync(
        int managerId, DateOnly weekStart)
    {
        var employees = await _employeeRepository.GetByManagerIdAsync(managerId);
        var employeeList = employees.ToList();

        if (employeeList.Count == 0)
            return [];

        var employeeIds = employeeList.Select(e => e.Id).ToList();
        var timesheets = await _timesheetRepository.GetTeamTimesheetsByWeekAsync(employeeIds, weekStart);
        var timesheetMap = timesheets.ToDictionary(t => t.EmployeeId);

        var result = new List<TeamTimesheetEntry>();

        foreach (var emp in employeeList.OrderBy(e => e.FullName))
        {
            if (timesheetMap.TryGetValue(emp.Id, out var ts))
            {
                if (ts.Entries.Count > 0)
                {
                    foreach (var entry in ts.Entries)
                        result.Add(new TeamTimesheetEntry(
                            emp.FullName,
                            entry.Project?.Name ?? "—",
                            entry.HoursWorked,
                            ts.Status.ToString()
                        ));
                }
                else
                {
                    result.Add(new TeamTimesheetEntry(emp.FullName, "—", ts.TotalHours, ts.Status.ToString()));
                }
            }
            else
            {
                result.Add(new TeamTimesheetEntry(emp.FullName, "—", 0, "Not Submitted"));
            }
        }

        return result;
    }

    public async Task<bool> HasMissingTimesheetAsync(int employeeId)
    {
        var lastMonday = GetLastWeekMonday();
        var lastWeekSheet = await _timesheetRepository.GetByEmployeeAndWeekAsync(employeeId, lastMonday);
        return lastWeekSheet == null || lastWeekSheet.Status == TimesheetStatus.Missed;
    }

    public async Task MarkMissedTimesheetsAsync()
    {
        var lastMonday = GetLastWeekMonday();
        var activeAllocations = await _allocationRepository.GetAllActiveAsync();
        var employeeIds = activeAllocations.Select(a => a.EmployeeId).Distinct();
        var now = _dateTimeProvider.UtcNow;

        foreach (var empId in employeeIds)
        {
            var existing = await _timesheetRepository.GetByEmployeeAndWeekAsync(empId, lastMonday);
            if (existing == null)
            {
                await _timesheetRepository.AddAsync(new Timesheet
                {
                    EmployeeId = empId,
                    WeekStartDate = lastMonday,
                    TotalHours = 0,
                    Status = TimesheetStatus.Missed,
                    CreatedAt = now
                });
            }
        }

        await _timesheetRepository.SaveChangesAsync();
    }

    private static DateOnly GetLastWeekMonday()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var dayOfWeek = (int)today.DayOfWeek;
        var daysToThisMonday = dayOfWeek == 0 ? 6 : dayOfWeek - 1;
        return today.AddDays(-daysToThisMonday - 7);
    }
}
