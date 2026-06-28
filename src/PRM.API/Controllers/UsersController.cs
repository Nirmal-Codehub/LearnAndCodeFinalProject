using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PRM.Application.Common.Interfaces.Services;
using PRM.Application.Features.Users.Validators;

namespace PRM.API.Controllers;

[ApiController]
[Route("api/users")]
[Authorize(Roles = "Admin")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var users = await _userService.GetAllUsersAsync();
        return Ok(users);
    }

    [HttpGet("{idOrUsername}")]
    public async Task<IActionResult> Find(string idOrUsername)
    {
        var user = await _userService.FindByUsernameOrIdAsync(idOrUsername);

        if (user == null)
            return NotFound(new { error = $"User '{idOrUsername}' not found." });

        return Ok(user);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateUserRequest request)
    {
        var validator = new CreateUserRequestValidator();
        var validation = validator.Validate(request);
        if (!validation.IsValid)
            return BadRequest(new { error = validation.Errors.First().ErrorMessage });

        var user = await _userService.CreateUserAsync(request);
        return CreatedAtAction(nameof(Find), new { idOrUsername = user.Id.ToString() }, user);
    }

    [HttpPut("{id:int}/reset-password")]
    public async Task<IActionResult> ResetPassword(int id, [FromBody] ResetPasswordRequest request)
    {
        var validator = new ResetPasswordRequestValidator();
        var validation = validator.Validate(request);
        if (!validation.IsValid)
            return BadRequest(new { error = validation.Errors.First().ErrorMessage });

        await _userService.ResetPasswordAsync(id, request.NewTemporaryPassword);
        return Ok(new { message = "Password has been reset. The user will be prompted to change it on next login." });
    }

    [HttpPut("{id:int}/deactivate")]
    public async Task<IActionResult> Deactivate(int id)
    {
        await _userService.DeactivateUserAsync(id);
        return Ok(new { message = "User has been deactivated." });
    }

    [HttpPut("{id:int}/reactivate")]
    public async Task<IActionResult> Reactivate(int id)
    {
        await _userService.ReactivateUserAsync(id);
        return Ok(new { message = "User has been reactivated." });
    }
}
