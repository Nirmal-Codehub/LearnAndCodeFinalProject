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
}

public record MatchResourcesRequest(string Requirement);
