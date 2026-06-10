using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using PRM.Application.Common.Interfaces.Services;
using PRM.Application.Features.Projects.Validators;

namespace PRM.API.Controllers;

[ApiController]
[Route("api/projects")]
[Authorize(Roles = "Admin,Manager")]
public class ProjectsController : ControllerBase
{
    private readonly IProjectService _projectService;
    private readonly IMilestoneService _milestoneService;
    private readonly IProjectHealthService _projectHealthService;

    public ProjectsController(IProjectService projectService, IMilestoneService milestoneService, IProjectHealthService projectHealthService)
    {
        _projectService = projectService;
        _milestoneService = milestoneService;
        _projectHealthService = projectHealthService;
    }

    // --- Project endpoints ---

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        if (User.IsInRole("Admin"))
        {
            var all = await _projectService.GetAllProjectsAsync();
            return Ok(all);
        }
        else
        {
            var managerUserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var mine = await _projectService.GetManagerProjectsAsync(managerUserId);
            return Ok(mine);
        }
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetDetail(int id)
    {
        var detail = await _projectService.GetProjectDetailAsync(id);
        return Ok(detail);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] CreateProjectRequest request)
    {
        var validator = new CreateProjectRequestValidator();
        var validation = validator.Validate(request);
        if (!validation.IsValid)
            return BadRequest(new { error = validation.Errors.First().ErrorMessage });

        var project = await _projectService.CreateProjectAsync(request);
        return CreatedAtAction(nameof(GetDetail), new { id = project.Id }, project);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProjectRequest request)
    {
        var validator = new UpdateProjectRequestValidator();
        var validation = validator.Validate(request);
        if (!validation.IsValid)
            return BadRequest(new { error = validation.Errors.First().ErrorMessage });

        await _projectService.UpdateProjectAsync(id, request);
        return Ok(new { message = "Project updated successfully." });
    }

    [HttpPut("{id:int}/health")]
    public async Task<IActionResult> UpdateHealth(int id, [FromBody] UpdateHealthRequest request)
    {
        await _projectService.UpdateProjectHealthAsync(id, request.Health);
        return Ok(new { message = "Project health updated." });
    }

    [HttpPost("health/recalculate")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> RecalculateHealth()
    {
        await _projectHealthService.RecalculateAllAsync();
        return Ok(new { message = "Project health recalculated for all active projects." });
    }

    // --- Milestone endpoints ---

    [HttpGet("{id:int}/milestones")]
    public async Task<IActionResult> GetMilestones(int id)
    {
        var milestones = await _milestoneService.GetProjectMilestonesAsync(id);
        return Ok(milestones);
    }

    [HttpPost("{id:int}/milestones")]
    public async Task<IActionResult> AddMilestone(int id, [FromBody] AddMilestoneRequest request)
    {
        var validator = new AddMilestoneRequestValidator();
        var validation = validator.Validate(request);
        if (!validation.IsValid)
            return BadRequest(new { error = validation.Errors.First().ErrorMessage });

        var milestone = await _milestoneService.AddMilestoneAsync(id, request);
        return Ok(milestone);
    }

    [HttpPut("{id:int}/milestones/{milestoneId:int}")]
    public async Task<IActionResult> UpdateMilestoneStatus(int id, int milestoneId, [FromBody] UpdateMilestoneStatusRequest request)
    {
        await _milestoneService.UpdateMilestoneStatusAsync(milestoneId, request.Status);
        return Ok(new { message = "Milestone status updated." });
    }
}

public record UpdateMilestoneStatusRequest(string Status);
