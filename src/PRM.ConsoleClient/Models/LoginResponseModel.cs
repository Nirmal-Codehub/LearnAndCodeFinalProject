namespace PRM.ConsoleClient.Models;

public class LoginResponseModel
{
    public string Token { get; set; } = string.Empty;
    public int UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public bool ForcePasswordChange { get; set; }
}
