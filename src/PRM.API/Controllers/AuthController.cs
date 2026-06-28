using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using PRM.Application.Common.Interfaces.Services;
using PRM.Application.Features.Auth.DTOs;
using PRM.Application.Features.Auth.Validators;

namespace PRM.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var validator = new LoginRequestValidator();
        var validation = validator.Validate(request);
        if (!validation.IsValid)
            return BadRequest(new { error = validation.Errors.First().ErrorMessage });

        var result = await _authService.LoginAsync(request.Username, request.Password);

        return Ok(new LoginResponse
        {
            Token = result.Token,
            UserId = result.UserId,
            FullName = result.FullName,
            Role = result.Role,
            ForcePasswordChange = result.ForcePasswordChange
        });
    }

    [HttpPost("change-password")]
    [Authorize]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
    {
        var validator = new ChangePasswordRequestValidator();
        var validation = validator.Validate(request);
        if (!validation.IsValid)
            return BadRequest(new { error = validation.Errors.First().ErrorMessage });

        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        await _authService.ChangePasswordAsync(userId, request.NewPassword);

        return Ok(new { message = "Password changed successfully." });
    }
}
