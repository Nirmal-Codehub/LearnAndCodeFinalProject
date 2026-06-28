using PRM.Application.Common.Interfaces.Infrastructure;
using PRM.Application.Common.Interfaces.Services;
using PRM.Domain.Entities;
using PRM.Domain.Enums;
using PRM.Domain.Exceptions;
using PRM.Domain.Interfaces.Repositories;

namespace PRM.Application.Features.Users;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IDateTimeProvider _dateTimeProvider;

    public UserService(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IDateTimeProvider dateTimeProvider)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<UserSummary> CreateUserAsync(CreateUserRequest request)
    {
        if (!await _userRepository.IsUsernameUniqueAsync(request.Username))
            throw new BusinessRuleException($"Username '{request.Username}' is already taken.");

        if (!await _userRepository.IsEmailUniqueAsync(request.Email))
            throw new BusinessRuleException($"Email '{request.Email}' is already registered.");

        if (!Enum.TryParse<UserRole>(request.Role, ignoreCase: true, out var role))
            throw new BusinessRuleException($"Role '{request.Role}' is not valid. Use Admin, Manager, or Employee.");

        var now = _dateTimeProvider.UtcNow;

        var user = new User
        {
            Username = request.Username,
            Email = request.Email,
            FullName = request.FullName,
            PasswordHash = _passwordHasher.Hash(request.TemporaryPassword),
            Role = role,
            IsActive = true,
            ForcePasswordChange = true,
            CreatedAt = now,
            UpdatedAt = now
        };

        await _userRepository.AddAsync(user);
        await _userRepository.SaveChangesAsync();

        return new UserSummary(user.Id, user.Username, user.FullName, user.Role.ToString(), user.IsActive);
    }

    public async Task<IEnumerable<UserSummary>> GetAllUsersAsync()
    {
        var users = await _userRepository.GetAllAsync();

        return users
            .OrderBy(u => u.Username)
            .Select(u => new UserSummary(u.Id, u.Username, u.FullName, u.Role.ToString(), u.IsActive));
    }

    public async Task<UserSummary?> FindByUsernameOrIdAsync(string query)
    {
        User? user;

        if (int.TryParse(query, out var id))
            user = await _userRepository.GetByIdAsync(id);
        else
            user = await _userRepository.GetByUsernameAsync(query);

        if (user == null)
            return null;

        return new UserSummary(user.Id, user.Username, user.FullName, user.Role.ToString(), user.IsActive);
    }

    public async Task ResetPasswordAsync(int userId, string newTemporaryPassword)
    {
        var user = await _userRepository.GetByIdAsync(userId);

        if (user == null)
            throw new NotFoundException("User", userId);

        user.PasswordHash = _passwordHasher.Hash(newTemporaryPassword);
        user.ForcePasswordChange = true;
        user.UpdatedAt = _dateTimeProvider.UtcNow;

        await _userRepository.UpdateAsync(user);
        await _userRepository.SaveChangesAsync();
    }

    public async Task DeactivateUserAsync(int userId)
    {
        var user = await _userRepository.GetByIdAsync(userId);

        if (user == null)
            throw new NotFoundException("User", userId);

        if (!user.IsActive)
            throw new BusinessRuleException("This user is already deactivated.");

        user.IsActive = false;
        user.UpdatedAt = _dateTimeProvider.UtcNow;

        await _userRepository.UpdateAsync(user);
        await _userRepository.SaveChangesAsync();
    }

    public async Task ReactivateUserAsync(int userId)
    {
        var user = await _userRepository.GetByIdAsync(userId);

        if (user == null)
            throw new NotFoundException("User", userId);

        if (user.IsActive)
            throw new BusinessRuleException("This user is already active.");

        user.IsActive = true;
        user.UpdatedAt = _dateTimeProvider.UtcNow;

        await _userRepository.UpdateAsync(user);
        await _userRepository.SaveChangesAsync();
    }
}
