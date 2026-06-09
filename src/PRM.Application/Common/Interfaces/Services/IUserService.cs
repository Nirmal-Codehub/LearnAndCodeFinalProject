namespace PRM.Application.Common.Interfaces.Services;

public interface IUserService
{
    Task<UserSummary> CreateUserAsync(CreateUserRequest request);
    Task<IEnumerable<UserSummary>> GetAllUsersAsync();
    Task<UserSummary?> FindByUsernameOrIdAsync(string query);
    Task ResetPasswordAsync(int userId, string newTemporaryPassword);
    Task DeactivateUserAsync(int userId);
    Task ReactivateUserAsync(int userId);
}

public record CreateUserRequest(
    string FullName,
    string Email,
    string Username,
    string TemporaryPassword,
    string Role
);

public record UserSummary(
    int Id,
    string Username,
    string FullName,
    string Role,
    bool IsActive
);

public record ResetPasswordRequest(string NewTemporaryPassword);
