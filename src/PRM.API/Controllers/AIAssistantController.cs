using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using PRM.Application.Common.Interfaces.Services;

namespace PRM.API.Controllers;

[ApiController]
[Route("api/ai")]
[Authorize(Roles = "Admin,Manager")]
public class AIAssistantController : ControllerBase
{
    private readonly IAIAssistantService _aiAssistantService;

    public AIAssistantController(IAIAssistantService aiAssistantService)
    {
        _aiAssistantService = aiAssistantService;
    }

    [HttpPost("match-resources")]
    public async Task<IActionResult> MatchResources([FromBody] MatchResourcesRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Requirement))
            return BadRequest(new { error = "Requirement cannot be empty." });

        var managerUserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var results = await _aiAssistantService.FindBestResourcesAsync(request.Requirement, managerUserId);
        return Ok(results);
    }

    [HttpPost("risk-summary/{projectId:int}")]
    public async Task<IActionResult> RiskSummary(int projectId)
    {
        var summary = await _aiAssistantService.GetProjectRiskSummaryAsync(projectId);
        return Ok(new { summary });
    }

    [HttpPost("staff-team")]
    public async Task<IActionResult> StaffTeam([FromBody] StaffTeamRequest request)
    {
        if (request.Roles == null || !request.Roles.Any())
            return BadRequest(new { error = "At least one role is required." });

        var roles = request.Roles.Select(r =>
            new RoleRequirement(r.RoleName, r.RequiredSkills.Select(s =>
                new SkillRequirement(s.SkillName, s.MinProficiency))));

        var result = await _aiAssistantService.StaffTeamAsync(roles);
        return Ok(result);
    }
}

public record MatchResourcesRequest(string Requirement);
public record StaffTeamRequest(List<StaffTeamRoleRequest> Roles);
public record StaffTeamRoleRequest(string RoleName, List<StaffTeamSkillRequest> RequiredSkills);
public record StaffTeamSkillRequest(string SkillName, string MinProficiency);
