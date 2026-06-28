using PRM.Application.Common.Interfaces.Infrastructure;
using PRM.Application.Common.Interfaces.Services;
using PRM.Domain.Exceptions;
using PRM.Domain.Interfaces.Repositories;

namespace PRM.Application.Features.Auth;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;
    private readonly IDateTimeProvider _dateTimeProvider;

    public AuthService(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        ITokenService tokenService,
        IDateTimeProvider dateTimeProvider)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<AuthLoginResult> LoginAsync(string username, string password)
    {
        var user = await _userRepository.GetByUsernameAsync(username);

        if (user == null || !_passwordHasher.Verify(password, user.PasswordHash))
            throw new UnauthorizedAccessException("Invalid username or password.");

        if (!user.IsActive)
            throw new UnauthorizedAccessException("Your account has been deactivated. Please contact the Admin.");

        var token = _tokenService.GenerateToken(user);

        return new AuthLoginResult(
            Token: token,
            UserId: user.Id,
            FullName: user.FullName,
            Role: user.Role.ToString(),
            ForcePasswordChange: user.ForcePasswordChange
        );
    }

    public async Task ChangePasswordAsync(int userId, string newPassword)
    {
        var user = await _userRepository.GetByIdAsync(userId);

        if (user == null)
            throw new NotFoundException("User", userId);

        user.PasswordHash = _passwordHasher.Hash(newPassword);
        user.ForcePasswordChange = false;
        user.UpdatedAt = _dateTimeProvider.UtcNow;

        await _userRepository.UpdateAsync(user);
        await _userRepository.SaveChangesAsync();
    }
}
