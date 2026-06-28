using System.Globalization;
using PRM.ConsoleClient.Infrastructure;
using PRM.ConsoleClient.Models;

namespace PRM.ConsoleClient.Screens.Admin.Projects;

public class UpdateProjectScreen : BaseScreen
{
    public async Task ShowAsync()
    {
        ConsoleHelper.Clear();
        ConsoleHelper.DrawHeader("UPDATE PROJECT INFO");

        await ShowProjectListAsync();

        Console.Write("Enter Project ID : ");
        var input = Console.ReadLine()?.Trim();

        if (!int.TryParse(input, out var projectId))
        {
            ConsoleHelper.WriteError("Invalid Project ID. Please enter a number.");
            Wait();
            return;
        }

        var findResult = await ApiClient.GetAsync<ProjectDetailModel>($"/api/projects/{projectId}");

        if (!findResult.IsSuccess)
        {
            ConsoleHelper.WriteError(findResult.Error ?? "Project not found.");
            Wait();
            return;
        }

        var p = findResult.Data!;

        Console.WriteLine();
        Console.WriteLine($"  Project: {p.Name}");
        Console.WriteLine();
        Console.WriteLine("  Press Enter to keep the current value.");
        Console.WriteLine();

        Console.Write($"Name [{p.Name}]: ");
        var newName = Console.ReadLine()?.Trim();

        Console.Write($"Description [{TruncateDisplay(p.Description, 30)}]: ");
        var newDesc = Console.ReadLine()?.Trim();

        var currentStart = FormatDate(p.StartDate);
        Console.Write($"Start Date [{currentStart}] (DD-MM-YYYY): ");
        var newStartInput = Console.ReadLine()?.Trim();

        var currentEnd = FormatDate(p.EndDate);
        Console.Write($"End Date   [{currentEnd}] (DD-MM-YYYY): ");
        var newEndInput = Console.ReadLine()?.Trim();

        Console.WriteLine();
        Console.WriteLine("Status: (1) Planned  (2) Active  (3) On Hold  (4) Completed");
        Console.Write($"Status [{p.Status}] (press Enter to keep): ");
        var newStatusInput = Console.ReadLine()?.Trim();

        Console.WriteLine();
        Console.WriteLine("Health: (1) On Track  (2) Attention  (3) At Risk");
        Console.Write($"Health [{p.Health}] (press Enter to keep): ");
        var newHealthInput = Console.ReadLine()?.Trim();

        Console.Write($"Manager User ID/Username [{p.ManagerName} (ID:{p.ManagerId})]: ");
        var newManagerQuery = Console.ReadLine()?.Trim();

        Console.Write($"Total Story Points [{p.TotalStoryPoints}]: ");
        var newSpInput = Console.ReadLine()?.Trim();

        Console.WriteLine();
        Console.Write("[ S ] Save    [ B ] Back     Choice: ");
        var choice = Console.ReadLine()?.Trim().ToUpper();

        if (choice != "S")
        {
            ConsoleHelper.WriteWarning("Cancelled. No changes were saved.");
            Wait();
            return;
        }

        // Resolve name
        var finalName = string.IsNullOrWhiteSpace(newName) ? p.Name : newName;

        // Resolve description
        var finalDesc = string.IsNullOrWhiteSpace(newDesc) ? p.Description : newDesc;

        // Resolve start date
        DateOnly finalStart;
        if (string.IsNullOrWhiteSpace(newStartInput))
        {
            DateOnly.TryParse(p.StartDate, out finalStart);
        }
        else if (!DateOnly.TryParseExact(newStartInput, "dd-MM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out finalStart))
        {
            ConsoleHelper.WriteError("Invalid start date format. Use DD-MM-YYYY.");
            Wait();
            return;
        }

        // Resolve end date
        DateOnly finalEnd;
        if (string.IsNullOrWhiteSpace(newEndInput))
        {
            DateOnly.TryParse(p.EndDate, out finalEnd);
        }
        else if (!DateOnly.TryParseExact(newEndInput, "dd-MM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out finalEnd))
        {
            ConsoleHelper.WriteError("Invalid end date format. Use DD-MM-YYYY.");
            Wait();
            return;
        }

        if (finalEnd <= finalStart)
        {
            ConsoleHelper.WriteError("End date must be after start date.");
            Wait();
            return;
        }

        // Resolve status
        var finalStatus = string.IsNullOrWhiteSpace(newStatusInput) ? p.Status : newStatusInput switch
        {
            "1" => "Planned",
            "2" => "Active",
            "3" => "OnHold",
            "4" => "Completed",
            _   => p.Status
        };

        // Resolve health
        var finalHealth = string.IsNullOrWhiteSpace(newHealthInput) ? p.Health : newHealthInput switch
        {
            "1" => "OnTrack",
            "2" => "Attention",
            "3" => "AtRisk",
            _   => p.Health
        };

        // Resolve manager
        int finalManagerId = p.ManagerId;
        if (!string.IsNullOrWhiteSpace(newManagerQuery))
        {
            var managerResult = await ApiClient.GetAsync<UserSummaryModel>($"/api/users/{newManagerQuery}");
            if (!managerResult.IsSuccess)
            {
                ConsoleHelper.WriteError(managerResult.Error ?? "Manager user not found.");
                Wait();
                return;
            }
            finalManagerId = managerResult.Data!.Id;
        }

        // Resolve story points
        var finalSP = p.TotalStoryPoints;
        if (!string.IsNullOrWhiteSpace(newSpInput))
        {
            if (!int.TryParse(newSpInput, out finalSP) || finalSP < 0)
            {
                ConsoleHelper.WriteError("Total story points must be a non-negative number.");
                Wait();
                return;
            }
        }

        var body = new
        {
            name = finalName,
            description = finalDesc,
            startDate = finalStart,
            endDate = finalEnd,
            status = finalStatus,
            health = finalHealth,
            managerId = finalManagerId,
            totalStoryPoints = finalSP
        };

        var result = await ApiClient.PutAsync<object>($"/api/projects/{projectId}", body);

        Console.WriteLine();
        if (result.IsSuccess)
            ConsoleHelper.WriteSuccess("  Project updated successfully.");
        else
            ConsoleHelper.WriteError(result.Error ?? "Failed to update project.");

        Wait();
    }

    private static async Task ShowProjectListAsync()
    {
        var listResult = await ApiClient.GetAsync<List<ProjectSummaryModel>>("/api/projects");
        if (!listResult.IsSuccess || listResult.Data!.Count == 0) return;

        Console.WriteLine($"  {"ID",-5} {"Name",-28} {"Status",-11} {"Health"}");
        ConsoleHelper.DrawDivider();
        foreach (var p in listResult.Data)
            Console.WriteLine($"  {p.Id,-5} {TruncateDisplay(p.Name, 28),-28} {p.Status,-11} {p.Health}");
        ConsoleHelper.DrawDivider();
        Console.WriteLine();
    }

    private static string FormatDate(string isoDate)
    {
        if (DateOnly.TryParse(isoDate, out var d))
            return d.ToString("dd-MM-yyyy");
        return isoDate;
    }

    private static string TruncateDisplay(string value, int max) =>
        value.Length <= max ? value : value[..max] + "…";
}
