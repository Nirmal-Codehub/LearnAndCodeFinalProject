using PRM.ConsoleClient.Infrastructure;
using PRM.ConsoleClient.Models;

namespace PRM.ConsoleClient.Screens.Admin.Projects;

public class ViewAllProjectsScreen : BaseScreen
{
    public async Task ShowAsync()
    {
        ConsoleHelper.Clear();
        ConsoleHelper.DrawHeader("ALL PROJECTS");

        var result = await ApiClient.GetAsync<List<ProjectSummaryModel>>("/api/projects");

        if (!result.IsSuccess)
        {
            ConsoleHelper.WriteError(result.Error ?? "Failed to load projects.");
            Wait();
            return;
        }

        var projects = result.Data!;

        if (projects.Count == 0)
        {
            ConsoleHelper.WriteWarning("No projects found.");
            Wait();
            return;
        }

        Console.WriteLine($"{"ID",-5} {"Name",-22} {"Manager",-16} {"End Date",-12} {"Status",-11} {"Health",-10} {"SP"}");
        ConsoleHelper.DrawDivider();

        foreach (var p in projects)
        {
            var endDisplay = FormatDate(p.EndDate);
            var spDisplay = $"{p.CompletedStoryPoints}/{p.TotalStoryPoints}";

            Console.Write($"{p.Id,-5} {Truncate(p.Name, 22),-22} {Truncate(p.ManagerName, 16),-16} {endDisplay,-12} {p.Status,-11} ");

            WriteHealthColored(p.Health);

            Console.Write("   ");
            Console.WriteLine(spDisplay);
        }

        ConsoleHelper.DrawDivider();
        Console.WriteLine($"Total: {projects.Count}");
        Console.WriteLine();

        Wait();
    }

    private static void WriteHealthColored(string health)
    {
        Console.ForegroundColor = health switch
        {
            "OnTrack"   => ConsoleColor.Green,
            "Attention" => ConsoleColor.Yellow,
            "AtRisk"    => ConsoleColor.Red,
            _           => ConsoleColor.Gray
        };
        Console.Write($"{health,-10}");
        Console.ResetColor();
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
