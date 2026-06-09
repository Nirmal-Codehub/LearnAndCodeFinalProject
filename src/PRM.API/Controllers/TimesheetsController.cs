using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using PRM.Application.Common.Interfaces.Services;

namespace PRM.API.Controllers;

[ApiController]
[Route("api/timesheets")]
[Authorize]
public class TimesheetsController : ControllerBase
{
    private readonly ITimesheetService _timesheetService;
    private readonly IEmployeeService _employeeService;

    public TimesheetsController(ITimesheetService timesheetService, IEmployeeService employeeService)
    {
        _timesheetService = timesheetService;
        _employeeService = employeeService;
    }

    [HttpPost]
    [Authorize(Roles = "Employee")]
    public async Task<IActionResult> Submit([FromBody] SubmitTimesheetRequest request)
    {
        var employeeId = await GetCurrentEmployeeIdAsync();
        if (employeeId == null)
            return NotFound(new { error = "No employee profile found for your account." });

        await _timesheetService.SubmitTimesheetAsync(employeeId.Value, request);
        return Ok(new { message = "Timesheet submitted successfully." });
    }

    [HttpGet]
    [Authorize(Roles = "Employee")]
    public async Task<IActionResult> GetMyHistory()
    {
        var employeeId = await GetCurrentEmployeeIdAsync();
        if (employeeId == null)
            return NotFound(new { error = "No employee profile found for your account." });

        var history = await _timesheetService.GetEmployeeTimesheetHistoryAsync(employeeId.Value);
        return Ok(history);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetDetail(int id)
    {
        // Employees can only view their own; Managers/Admins can view any
        int requestingEmployeeId = 0;
        if (User.IsInRole("Employee"))
        {
            var empId = await GetCurrentEmployeeIdAsync();
            requestingEmployeeId = empId ?? 0;
        }

        var detail = await _timesheetService.GetTimesheetDetailAsync(id, requestingEmployeeId);
        return Ok(detail);
    }

    [HttpGet("team")]
    [Authorize(Roles = "Manager")]
    public async Task<IActionResult> GetTeamTimesheets([FromQuery] string weekStart)
    {
        if (!DateOnly.TryParse(weekStart, out var weekStartDate))
            return BadRequest(new { error = "Invalid weekStart date. Use YYYY-MM-DD format." });

        if (weekStartDate.DayOfWeek != DayOfWeek.Monday)
            return BadRequest(new { error = "weekStart must be a Monday." });

        var managerUserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var entries = await _timesheetService.GetTeamTimesheetsByWeekAsync(managerUserId, weekStartDate);
        return Ok(entries);
    }

    private async Task<int?> GetCurrentEmployeeIdAsync()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var employee = await _employeeService.GetByUserIdAsync(userId);
        return employee?.Id;
    }
}
