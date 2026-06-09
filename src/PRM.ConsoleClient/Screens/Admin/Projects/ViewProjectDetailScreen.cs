using PRM.ConsoleClient.Infrastructure;
using PRM.ConsoleClient.Models;

namespace PRM.ConsoleClient.Screens.Admin.Projects;

public class ViewProjectDetailScreen : BaseScreen
{
    public async Task ShowAsync()
    {
        ConsoleHelper.Clear();
        ConsoleHelper.DrawHeader("PROJECT DETAILS");

        await ShowProjectListAsync();

        Console.Write("Enter Project ID : ");
        var input = Console.ReadLine()?.Trim();

        if (!int.TryParse(input, out var projectId))
        {
            ConsoleHelper.WriteError("Invalid Project ID. Please enter a number.");
            Wait();
            return;
        }

        var result = await ApiClient.GetAsync<ProjectDetailModel>($"/api/projects/{projectId}");

        if (!result.IsSuccess)
        {
            ConsoleHelper.WriteError(result.Error ?? "Project not found.");
            Wait();
            return;
        }

        var p = result.Data!;

        ConsoleHelper.Clear();
        ConsoleHelper.DrawHeader("PROJECT DETAILS");

        Console.WriteLine($"  ID          : {p.Id}");
        Console.WriteLine($"  Name        : {p.Name}");
        Console.WriteLine($"  Description : {(string.IsNullOrWhiteSpace(p.Description) ? "—" : p.Description)}");
        Console.WriteLine($"  Manager     : {p.ManagerName}");
        Console.WriteLine($"  Start Date  : {FormatDate(p.StartDate)}");
        Console.WriteLine($"  End Date    : {FormatDate(p.EndDate)}");
        Console.Write("  Status      : ");
        Console.WriteLine(p.Status);
        Console.Write("  Health      : ");
        WriteHealthColored(p.Health);
        Console.WriteLine();
        Console.WriteLine($"  Story Pts   : {p.CompletedStoryPoints}/{p.TotalStoryPoints} completed");
        Console.WriteLine();

        // Risk flags
        if (p.RiskFlags.Count > 0)
        {
            Console.WriteLine("  RISK FLAGS:");
            ConsoleHelper.DrawDivider();

            foreach (var flag in p.RiskFlags)
            {
                Console.ForegroundColor = flag.IsCritical ? ConsoleColor.Red : ConsoleColor.Yellow;
                Console.WriteLine($"  {(flag.IsCritical ? "[!]" : "[~]")} {flag.Message}");
                Console.ResetColor();
            }

            Console.WriteLine();
        }

        // Milestones
        Console.WriteLine("  MILESTONES:");
        ConsoleHelper.DrawDivider();

        if (p.Milestones.Count == 0)
        {
            Console.WriteLine("  No milestones added yet.");
        }
        else
        {
            Console.WriteLine($"  {"ID",-6} {"Title",-24} {"Due",-12} {"SP",-5} {"Status",-12} {"Overdue?"}");
            foreach (var m in p.Milestones)
            {
                var overdue = m.IsOverdue ? " [OVERDUE]" : string.Empty;
                Console.ForegroundColor = m.IsOverdue ? ConsoleColor.Red
                    : m.Status == "Done" ? ConsoleColor.Green
                    : ConsoleColor.Gray;
                Console.WriteLine($"  {m.Id,-6} {Truncate(m.Title, 24),-24} {FormatDate(m.DueDate),-12} {m.StoryPoints,-5} {m.Status,-12}{overdue}");
                Console.ResetColor();
            }
        }

        Console.WriteLine();

        // Team allocations
        Console.WriteLine("  TEAM ALLOCATIONS:");
        ConsoleHelper.DrawDivider();

        if (p.Allocations.Count == 0)
        {
            Console.WriteLine("  No team members allocated yet.");
        }
        else
        {
            Console.WriteLine($"  {"Employee",-24} {"Util%",-7} {"From",-12} {"To"}");
            foreach (var a in p.Allocations)
                Console.WriteLine($"  {a.EmployeeName,-24} {a.Percent + "%",-7} {FormatDate(a.FromDate),-12} {FormatDate(a.ToDate)}");
        }

        Console.WriteLine();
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

    private static void WriteHealthColored(string health)
    {
        Console.ForegroundColor = health switch
        {
            "OnTrack"   => ConsoleColor.Green,
            "Attention" => ConsoleColor.Yellow,
            "AtRisk"    => ConsoleColor.Red,
            _           => ConsoleColor.Gray
        };
        Console.Write(health);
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
