using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using PRM.Application.Common.Interfaces.Services;

namespace PRM.API.Controllers;

[ApiController]
[Route("api/config")]
[Authorize(Roles = "Admin")]
public class SystemConfigController : ControllerBase
{
    private readonly ISystemConfigService _configService;

    public SystemConfigController(ISystemConfigService configService)
    {
        _configService = configService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await _configService.GetAllAsync());

    [HttpPut("llm-provider")]
    public async Task<IActionResult> UpdateProvider([FromBody] UpdateProviderRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Provider) ||
            (!request.Provider.Equals("Gemini", StringComparison.OrdinalIgnoreCase) &&
             !request.Provider.Equals("Groq",   StringComparison.OrdinalIgnoreCase) &&
             !request.Provider.Equals("Gemma",  StringComparison.OrdinalIgnoreCase)))
            return BadRequest(new { error = "Provider must be 'Gemini', 'Groq', or 'Gemma'." });

        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        await _configService.UpdateLlmProviderAsync(request.Provider, userId);
        return Ok(new { message = $"LLM provider updated to {request.Provider}." });
    }

    [HttpPut("llm-api-key")]
    public async Task<IActionResult> UpdateApiKey([FromBody] UpdateApiKeyRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.ApiKey))
            return BadRequest(new { error = "API key cannot be empty." });

        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        await _configService.UpdateLlmApiKeyAsync(request.ApiKey, userId);
        return Ok(new { message = "LLM API key updated." });
    }

    [HttpPut("scheduler-interval")]
    public async Task<IActionResult> UpdateSchedulerInterval([FromBody] UpdateIntRequest request)
    {
        if (request.Value < 1 || request.Value > 168)
            return BadRequest(new { error = "Scheduler interval must be between 1 and 168 hours." });

        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        await _configService.UpdateSchedulerIntervalAsync(request.Value, userId);
        return Ok(new { message = $"Scheduler interval updated to {request.Value} hour(s)." });
    }

    [HttpPut("max-weekly-hours")]
    public async Task<IActionResult> UpdateMaxWeeklyHours([FromBody] UpdateIntRequest request)
    {
        if (request.Value < 1 || request.Value > 80)
            return BadRequest(new { error = "Max weekly hours must be between 1 and 80." });

        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        await _configService.UpdateMaxWeeklyHoursAsync(request.Value, userId);
        return Ok(new { message = $"Max weekly hours updated to {request.Value}." });
    }
}

public record UpdateProviderRequest(string Provider);
public record UpdateApiKeyRequest(string ApiKey);
public record UpdateIntRequest(int Value);
