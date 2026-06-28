using PRM.ConsoleClient.Infrastructure;
using PRM.ConsoleClient.Models;

namespace PRM.ConsoleClient.Screens.Admin;

public class CreateUserScreen : BaseScreen
{
    public async Task ShowAsync()
    {
        while (true)
        {
            ConsoleHelper.Clear();
            ConsoleHelper.DrawHeader("CREATE USER ACCOUNT");

            Console.Write("Full Name          : ");
            var fullName = Console.ReadLine()?.Trim() ?? string.Empty;

            Console.Write("Email              : ");
            var email = Console.ReadLine()?.Trim() ?? string.Empty;

            Console.Write("Username           : ");
            var username = Console.ReadLine()?.Trim() ?? string.Empty;

            Console.Write("Temporary Password : ");
            var password = ConsoleHelper.ReadPassword();

            Console.WriteLine();
            Console.WriteLine("Role: (1) Admin   (2) Manager   (3) Employee");
            Console.Write("Select role        : ");
            var roleInput = Console.ReadLine()?.Trim();

            var role = roleInput switch
            {
                "1" => "Admin",
                "2" => "Manager",
                "3" => "Employee",
                _   => string.Empty
            };

            Console.WriteLine();
            Console.Write("[ S ] Save    [ B ] Back     Choice: ");
            var choice = Console.ReadLine()?.Trim().ToUpper();

            if (choice != "S")
            {
                ConsoleHelper.WriteWarning("Cancelled. No user was created.");
                Wait();
                return;
            }

            // Validate before hitting the API
            if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ConsoleHelper.WriteError("All fields are required. Please fill in every field.");
                Wait();
                continue;
            }

            if (string.IsNullOrWhiteSpace(role))
            {
                ConsoleHelper.WriteError("Invalid role selection. Please choose 1, 2, or 3.");
                Wait();
                continue;
            }

            var body = new
            {
                fullName,
                email,
                username,
                temporaryPassword = password,
                role
            };

            var result = await ApiClient.PostAsync<UserSummaryModel>("/api/users", body);

            if (!result.IsSuccess)
            {
                ConsoleHelper.WriteError(result.Error ?? "Failed to create user.");
                ConsoleHelper.WriteWarning("  Press any key to try again with updated details.");
                Wait();
                continue;
            }

            Console.WriteLine();
            ConsoleHelper.WriteSuccess($"  User '{result.Data!.Username}' created successfully!");
            ConsoleHelper.WriteInfo($"  User ID  : {result.Data.Id}");
            ConsoleHelper.WriteInfo($"  Role     : {result.Data.Role}");
            ConsoleHelper.WriteInfo("  They will be prompted to set a new password on first login.");
            Wait();
            return;
        }
    }
}
