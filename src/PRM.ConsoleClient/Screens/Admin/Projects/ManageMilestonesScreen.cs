using System.Globalization;
using PRM.ConsoleClient.Infrastructure;
using PRM.ConsoleClient.Models;

namespace PRM.ConsoleClient.Screens.Admin.Projects;

public class ManageMilestonesScreen : BaseScreen
{
    public async Task ShowAsync()
    {
        ConsoleHelper.Clear();
        ConsoleHelper.DrawHeader("MANAGE MILESTONES");

        await ShowProjectListAsync();

        Console.Write("Enter Project ID : ");
        var input = Console.ReadLine()?.Trim();

        if (!int.TryParse(input, out var projectId))
        {
            ConsoleHelper.WriteError("Invalid Project ID. Please enter a number.");
            Wait();
            return;
        }

        await ShowProjectMilestonesMenuAsync(projectId);
    }

    private async Task ShowProjectMilestonesMenuAsync(int projectId)
    {
        while (true)
        {
            ConsoleHelper.Clear();
            ConsoleHelper.DrawHeader("MANAGE MILESTONES");

            // Load current milestones
            var result = await ApiClient.GetAsync<List<MilestoneSummaryModel>>($"/api/projects/{projectId}/milestones");

            if (!result.IsSuccess)
            {
                ConsoleHelper.WriteError(result.Error ?? "Failed to load milestones.");
                Wait();
                return;
            }

            var milestones = result.Data!;

            Console.WriteLine($"  Project ID: {projectId}");
            Console.WriteLine();

            if (milestones.Count == 0)
            {
                Console.WriteLine("  No milestones added yet.");
            }
            else
            {
                Console.WriteLine($"  {"ID",-6} {"Title",-26} {"Due Date",-12} {"SP",-5} {"Status",-12} {"Overdue?"}");
                ConsoleHelper.DrawDivider();

                foreach (var m in milestones)
                {
                    Console.ForegroundColor = m.IsOverdue ? ConsoleColor.Red
                        : m.Status == "Done" ? ConsoleColor.Green
                        : ConsoleColor.Gray;

                    var overdueTag = m.IsOverdue ? " [OVERDUE]" : string.Empty;
                    Console.WriteLine($"  {m.Id,-6} {Truncate(m.Title, 26),-26} {FormatDate(m.DueDate),-12} {m.StoryPoints,-5} {m.Status,-12}{overdueTag}");
                    Console.ResetColor();
                }
            }

            Console.WriteLine();
            Console.WriteLine("[ A ] Add Milestone    [ U ] Update Status    [ B ] Back");
            Console.Write("Choice: ");
            var choice = Console.ReadLine()?.Trim().ToUpper();

            switch (choice)
            {
                case "A":
                    await AddMilestoneAsync(projectId);
                    break;
                case "U":
                    await UpdateMilestoneStatusAsync(projectId, milestones);
                    break;
                case "B":
                    return;
                default:
                    ConsoleHelper.WriteError("Invalid option.");
                    Wait();
                    break;
            }
        }
    }

    private async Task AddMilestoneAsync(int projectId)
    {
        Console.WriteLine();
        Console.WriteLine("  --- Add Milestone ---");

        Console.Write("  Title          : ");
        var title = Console.ReadLine()?.Trim() ?? string.Empty;

        Console.Write("  Due Date (DD-MM-YYYY) : ");
        var dueDateInput = Console.ReadLine()?.Trim() ?? string.Empty;

        Console.Write("  Story Points   : ");
        var spInput = Console.ReadLine()?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(title))
        {
            ConsoleHelper.WriteError("Milestone title is required.");
            Wait();
            return;
        }

        if (!DateOnly.TryParseExact(dueDateInput, "dd-MM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var dueDate))
        {
            ConsoleHelper.WriteError("Invalid date format. Use DD-MM-YYYY (e.g. 30-06-2025).");
            Wait();
            return;
        }

        if (!int.TryParse(spInput, out var storyPoints) || storyPoints < 0)
        {
            ConsoleHelper.WriteError("Story points must be a non-negative number.");
            Wait();
            return;
        }

        var body = new { title, dueDate, storyPoints };
        var result = await ApiClient.PostAsync<MilestoneSummaryModel>($"/api/projects/{projectId}/milestones", body);

        Console.WriteLine();
        if (result.IsSuccess)
            ConsoleHelper.WriteSuccess($"  Milestone '{result.Data!.Title}' added successfully!");
        else
            ConsoleHelper.WriteError(result.Error ?? "Failed to add milestone.");

        Wait();
    }

    private async Task UpdateMilestoneStatusAsync(int projectId, List<MilestoneSummaryModel> milestones)
    {
        if (milestones.Count == 0)
        {
            ConsoleHelper.WriteWarning("No milestones to update.");
            Wait();
            return;
        }

        Console.WriteLine();
        Console.Write("  Enter Milestone ID : ");
        var idInput = Console.ReadLine()?.Trim();

        if (!int.TryParse(idInput, out var milestoneId))
        {
            ConsoleHelper.WriteError("Invalid Milestone ID.");
            Wait();
            return;
        }

        var milestone = milestones.FirstOrDefault(m => m.Id == milestoneId);
        if (milestone == null)
        {
            ConsoleHelper.WriteError($"Milestone ID {milestoneId} not found in this project.");
            Wait();
            return;
        }

        Console.WriteLine();
        Console.WriteLine($"  Milestone : {milestone.Title}");
        Console.WriteLine($"  Current   : {milestone.Status}");
        Console.WriteLine();
        Console.WriteLine("  New Status: (1) Not Started  (2) In Progress  (3) Done");
        Console.Write("  Select     : ");
        var statusInput = Console.ReadLine()?.Trim();

        var newStatus = statusInput switch
        {
            "1" => "NotStarted",
            "2" => "InProgress",
            "3" => "Done",
            _   => string.Empty
        };

        if (string.IsNullOrWhiteSpace(newStatus))
        {
            ConsoleHelper.WriteError("Invalid status. Please choose 1, 2, or 3.");
            Wait();
            return;
        }

        var body = new { status = newStatus };
        var result = await ApiClient.PutAsync<object>($"/api/projects/{projectId}/milestones/{milestoneId}", body);

        Console.WriteLine();
        if (result.IsSuccess)
            ConsoleHelper.WriteSuccess("  Milestone status updated successfully.");
        else
            ConsoleHelper.WriteError(result.Error ?? "Failed to update milestone status.");

        Wait();
    }

    private static async Task ShowProjectListAsync()
    {
        var listResult = await ApiClient.GetAsync<List<ProjectSummaryModel>>("/api/projects");
        if (!listResult.IsSuccess || listResult.Data!.Count == 0) return;

        Console.WriteLine($"  {"ID",-5} {"Name",-28} {"Status",-11} {"Health"}");
        ConsoleHelper.DrawDivider();
        foreach (var p in listResult.Data)
            Console.WriteLine($"  {p.Id,-5} {Truncate(p.Name, 28),-28} {p.Status,-11} {p.Health}");
        ConsoleHelper.DrawDivider();
        Console.WriteLine();
    }

    private static string FormatDate(string isoDate)
    {
        if (DateOnly.TryParse(isoDate, out var d))
            return d.ToString("dd-MM-yyyy");
        return isoDate;
    }

    private static string Truncate(string value, int maxLength) =>
        value.Length <= maxLength ? value : value[..(maxLength - 1)] + "…";
}
