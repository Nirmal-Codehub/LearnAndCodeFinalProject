using System.Globalization;
using PRM.ConsoleClient.Infrastructure;
using PRM.ConsoleClient.Models;

namespace PRM.ConsoleClient.Screens.Admin.Projects;

public class CreateProjectScreen : BaseScreen
{
    public async Task ShowAsync()
    {
        while (true)
        {
            ConsoleHelper.Clear();
            ConsoleHelper.DrawHeader("CREATE PROJECT");

            Console.Write("Project Name       : ");
            var name = Console.ReadLine()?.Trim() ?? string.Empty;

            Console.Write("Description        : ");
            var description = Console.ReadLine()?.Trim() ?? string.Empty;

            Console.Write("Start Date (DD-MM-YYYY) : ");
            var startInput = Console.ReadLine()?.Trim() ?? string.Empty;

            Console.Write("End Date   (DD-MM-YYYY) : ");
            var endInput = Console.ReadLine()?.Trim() ?? string.Empty;

            Console.WriteLine();
            Console.WriteLine("Status: (1) Planned  (2) Active  (3) On Hold  (4) Completed");
            Console.Write("Select status      : ");
            var statusInput = Console.ReadLine()?.Trim();

            var status = statusInput switch
            {
                "1" => "Planned",
                "2" => "Active",
                "3" => "OnHold",
                "4" => "Completed",
                _   => string.Empty
            };

            Console.Write("Total Story Points : ");
            var spInput = Console.ReadLine()?.Trim() ?? string.Empty;

            Console.WriteLine();
            Console.Write("Manager (User ID or Username) : ");
            var managerQuery = Console.ReadLine()?.Trim() ?? string.Empty;

            Console.WriteLine();
            Console.Write("[ S ] Save    [ B ] Back     Choice: ");
            var choice = Console.ReadLine()?.Trim().ToUpper();

            if (choice != "S")
            {
                ConsoleHelper.WriteWarning("Cancelled. No project was created.");
                Wait();
                return;
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                ConsoleHelper.WriteError("Project name is required.");
                Wait();
                continue;
            }

            if (!DateOnly.TryParseExact(startInput, "dd-MM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var startDate))
            {
                ConsoleHelper.WriteError("Invalid start date. Use DD-MM-YYYY format (e.g. 01-06-2025).");
                Wait();
                continue;
            }

            if (!DateOnly.TryParseExact(endInput, "dd-MM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var endDate))
            {
                ConsoleHelper.WriteError("Invalid end date. Use DD-MM-YYYY format (e.g. 31-12-2025).");
                Wait();
                continue;
            }

            if (endDate <= startDate)
            {
                ConsoleHelper.WriteError("End date must be after start date.");
                Wait();
                continue;
            }

            if (string.IsNullOrWhiteSpace(status))
            {
                ConsoleHelper.WriteError("Invalid status. Please choose 1, 2, 3, or 4.");
                Wait();
                continue;
            }

            if (!int.TryParse(spInput, out var totalSP) || totalSP < 0)
            {
                ConsoleHelper.WriteError("Total story points must be a non-negative number.");
                Wait();
                continue;
            }

            if (string.IsNullOrWhiteSpace(managerQuery))
            {
                ConsoleHelper.WriteError("Manager is required.");
                Wait();
                continue;
            }

            // Look up the manager user
            var managerResult = await ApiClient.GetAsync<UserSummaryModel>($"/api/users/{managerQuery}");

            if (!managerResult.IsSuccess)
            {
                ConsoleHelper.WriteError(managerResult.Error ?? "Manager user not found.");
                ConsoleHelper.WriteWarning("  Press any key to try again with updated details.");
                Wait();
                continue;
            }

            var manager = managerResult.Data!;

            var body = new
            {
                name,
                description,
                startDate,
                endDate,
                status,
                managerId = manager.Id,
                totalStoryPoints = totalSP
            };

            var result = await ApiClient.PostAsync<ProjectSummaryModel>("/api/projects", body);

            if (!result.IsSuccess)
            {
                ConsoleHelper.WriteError(result.Error ?? "Failed to create project.");
                ConsoleHelper.WriteWarning("  Press any key to try again with updated details.");
                Wait();
                continue;
            }

            Console.WriteLine();
            ConsoleHelper.WriteSuccess($"  Project '{result.Data!.Name}' created successfully! (ID: {result.Data.Id})");
            ConsoleHelper.WriteInfo($"  Manager : {manager.FullName}");
            ConsoleHelper.WriteInfo($"  Status  : {result.Data.Status}");
            Wait();
            return;
        }
    }
}
