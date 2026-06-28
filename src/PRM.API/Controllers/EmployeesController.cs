using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using PRM.Application.Common.Interfaces.Services;
using PRM.Application.Features.Employees.Validators;
using PRM.Domain.Enums;

namespace PRM.API.Controllers;

[ApiController]
[Route("api/employees")]
[Authorize]
public class EmployeesController : ControllerBase
{
    private readonly IEmployeeService _employeeService;
    private readonly ISkillService _skillService;

    public EmployeesController(IEmployeeService employeeService, ISkillService skillService)
    {
        _employeeService = employeeService;
        _skillService = skillService;
    }

    // --- Employee endpoints ---

    [HttpGet("me")]
    public async Task<IActionResult> GetMe()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var employee = await _employeeService.GetByUserIdAsync(userId);
        if (employee == null)
            return NotFound(new { error = "No employee profile found for your account." });
        return Ok(employee);
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> GetAll([FromQuery] string? status, [FromQuery] string? department)
    {
        if (User.IsInRole("Admin"))
        {
            EmployeeStatus? statusFilter = null;
            if (!string.IsNullOrEmpty(status) && Enum.TryParse<EmployeeStatus>(status, ignoreCase: true, out var s))
                statusFilter = s;

            var all = await _employeeService.GetAllEmployeesAsync(statusFilter, department);
            return Ok(all);
        }
        else
        {
            // Manager sees their own team
            var managerUserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var team = await _employeeService.GetTeamByManagerIdAsync(managerUserId);
            return Ok(team);
        }
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> GetDetail(int id)
    {
        var detail = await _employeeService.GetEmployeeDetailAsync(id);
        return Ok(detail);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] CreateEmployeeRequest request)
    {
        var validator = new CreateEmployeeRequestValidator();
        var validation = validator.Validate(request);
        if (!validation.IsValid)
            return BadRequest(new { error = validation.Errors.First().ErrorMessage });

        var employee = await _employeeService.CreateEmployeeAsync(request);
        return CreatedAtAction(nameof(GetDetail), new { id = employee.Id }, employee);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateEmployeeRequest request)
    {
        var validator = new UpdateEmployeeRequestValidator();
        var validation = validator.Validate(request);
        if (!validation.IsValid)
            return BadRequest(new { error = validation.Errors.First().ErrorMessage });

        await _employeeService.UpdateEmployeeAsync(id, request);
        return Ok(new { message = "Employee updated successfully." });
    }

    [HttpPut("{id:int}/deactivate")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Deactivate(int id)
    {
        await _employeeService.DeactivateEmployeeAsync(id);
        return Ok(new { message = "Employee deactivated successfully." });
    }

    [HttpPut("{id:int}/assign-manager")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AssignManager(int id, [FromBody] AssignManagerRequest request)
    {
        await _employeeService.AssignManagerAsync(id, request.ManagerUserId);
        return Ok(new { message = "Manager assigned successfully." });
    }

    // --- Skills endpoints ---

    [HttpGet("{id:int}/skills")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> GetSkills(int id)
    {
        var skills = await _skillService.GetEmployeeSkillsAsync(id);
        return Ok(skills);
    }

    [HttpPost("{id:int}/skills")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> AddSkill(int id, [FromBody] AddSkillRequest request)
    {
        var validator = new AddSkillRequestValidator();
        var validation = validator.Validate(request);
        if (!validation.IsValid)
            return BadRequest(new { error = validation.Errors.First().ErrorMessage });

        await _skillService.AddSkillAsync(id, request);
        return Ok(new { message = "Skill added successfully." });
    }

    [HttpPut("{id:int}/skills/{skillId:int}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> UpdateSkillProficiency(int id, int skillId, [FromBody] UpdateProficiencyRequest request)
    {
        await _skillService.UpdateProficiencyAsync(id, skillId, request.ProficiencyLevel);
        return Ok(new { message = "Proficiency updated successfully." });
    }

    [HttpDelete("{id:int}/skills/{skillId:int}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> RemoveSkill(int id, int skillId)
    {
        await _skillService.RemoveSkillAsync(id, skillId);
        return Ok(new { message = "Skill removed successfully." });
    }
}
