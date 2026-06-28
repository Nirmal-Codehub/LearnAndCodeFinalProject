using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using PRM.Application.Common.Interfaces.Services;
using PRM.Application.Features.Allocations.Validators;

namespace PRM.API.Controllers;

[ApiController]
[Route("api/allocations")]
[Authorize]
public class AllocationsController : ControllerBase
{
    private readonly IAllocationService _allocationService;
    private readonly IEmployeeService _employeeService;

    public AllocationsController(IAllocationService allocationService, IEmployeeService employeeService)
    {
        _allocationService = allocationService;
        _employeeService = employeeService;
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAll()
    {
        var allocations = await _allocationService.GetAllAllocationsAsync();
        return Ok(allocations);
    }

    [HttpGet("project/{projectId:int}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> GetByProject(int projectId)
    {
        var allocations = await _allocationService.GetProjectAllocationsAsync(projectId);
        return Ok(allocations);
    }

    [HttpGet("employee/{employeeId:int}")]
    [Authorize(Roles = "Admin,Manager,Employee")]
    public async Task<IActionResult> GetByEmployee(int employeeId)
    {
        // Employee can only view their own allocations
        if (User.IsInRole("Employee"))
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var emp = await _employeeService.GetByUserIdAsync(userId);
            if (emp?.Id != employeeId)
                return Forbid();
        }

        var allocations = await _allocationService.GetEmployeeAllocationsAsync(employeeId);
        return Ok(allocations);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Create([FromBody] CreateAllocationRequest request)
    {
        var validator = new CreateAllocationRequestValidator();
        var validation = validator.Validate(request);
        if (!validation.IsValid)
            return BadRequest(new { error = validation.Errors.First().ErrorMessage });

        // Managers can only allocate to their own projects
        var requestingManagerId = 0;
        if (User.IsInRole("Manager"))
            requestingManagerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var result = await _allocationService.CreateAllocationAsync(request, requestingManagerId);
        return Ok(result);
    }

    [HttpPut("{id:int}/end")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> EndAllocation(int id)
    {
        var requestingManagerId = 0;
        if (User.IsInRole("Manager"))
            requestingManagerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        await _allocationService.EndAllocationAsync(id, requestingManagerId);
        return Ok(new { message = "Allocation ended successfully." });
    }
}
