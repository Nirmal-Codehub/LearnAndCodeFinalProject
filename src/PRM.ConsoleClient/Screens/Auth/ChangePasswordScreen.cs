using PRM.ConsoleClient.Infrastructure;

namespace PRM.ConsoleClient.Screens.Auth;

public class ChangePasswordScreen : BaseScreen
{
    public async Task ShowAsync()
    {
        while (true)
        {
            ConsoleHelper.Clear();
            ConsoleHelper.DrawHeader(
                "CHANGE PASSWORD",
                "You must set a new password to continue.");

            Console.Write("New Password     : ");
            var newPassword = ConsoleHelper.ReadPassword();

            Console.Write("Confirm Password : ");
            var confirmPassword = ConsoleHelper.ReadPassword();

            Console.WriteLine();

            if (newPassword != confirmPassword)
            {
                ConsoleHelper.WriteError("Passwords do not match. Please try again.");
                Wait();
                continue;
            }

            if (newPassword.Length < 8)
            {
                ConsoleHelper.WriteError("Password must be at least 8 characters.");
                Wait();
                continue;
            }

            if (!newPassword.Any(char.IsUpper))
            {
                ConsoleHelper.WriteError("Password must contain at least one uppercase letter.");
                Wait();
                continue;
            }

            if (!newPassword.Any(char.IsDigit))
            {
                ConsoleHelper.WriteError("Password must contain at least one number.");
                Wait();
                continue;
            }

            Console.Write("Saving...");

            var response = await ApiClient.PostAsync<object>(
                "api/auth/change-password",
                new { newPassword, confirmPassword });

            if (!response.IsSuccess)
            {
                Console.WriteLine();
                ConsoleHelper.WriteError(response.Error!);
                Wait();
                continue;
            }

            Console.WriteLine();
            ConsoleHelper.WriteSuccess("Password updated. Welcome!");
            SessionManager.ClearForcePasswordChange();
            Wait("Press any key to continue to your menu...");
            return;
        }
    }
}
