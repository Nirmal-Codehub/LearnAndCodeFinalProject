namespace PRM.Application.Common.Interfaces.Services;

public interface IAuthService
{
    Task<AuthLoginResult> LoginAsync(string username, string password);
    Task ChangePasswordAsync(int userId, string newPassword);
}

public record AuthLoginResult(
    string Token,
    int UserId,
    string FullName,
    string Role,
    bool ForcePasswordChange
);
