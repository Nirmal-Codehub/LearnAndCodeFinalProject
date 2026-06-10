using PRM.ConsoleClient.Infrastructure;
using PRM.ConsoleClient.Models;

namespace PRM.ConsoleClient.Screens.Manager;

public class AIAssistantScreen : BaseScreen
{
    public async Task ShowAsync()
    {
        while (true)
        {
            ConsoleHelper.Clear();
            ConsoleHelper.DrawHeader("AI ASSISTANT");

            Console.WriteLine("1. Find Best Resource for a Requirement");
            Console.WriteLine("2. Generate Project Risk Summary");
            Console.WriteLine("3. Back");
            Console.WriteLine();
            Console.Write("Enter option: ");

            var option = Console.ReadLine()?.Trim();

            switch (option)
            {
                case "1":
                    await FindBestResourceAsync();
                    break;
                case "2":
                    await GenerateRiskSummaryAsync();
                    break;
                case "3":
                    return;
                default:
                    ConsoleHelper.WriteError("Invalid option.");
                    Wait();
                    break;
            }
        }
    }

    private async Task FindBestResourceAsync()
    {
        ConsoleHelper.Clear();
        ConsoleHelper.DrawHeader("FIND BEST RESOURCE");

        Console.WriteLine("  Describe your requirement in plain English:");
        Console.WriteLine();
        Console.Write("  > ");
        var requirement = Console.ReadLine()?.Trim();

        if (string.IsNullOrWhiteSpace(requirement) || requirement.Length < 10)
        {
            ConsoleHelper.WriteError("Please describe a project staffing requirement (at least 10 characters).");
            Wait();
            return;
        }

        Console.WriteLine();
        Console.WriteLine("  Searching DB and calling AI...");

        var result = await ApiClient.PostAsync<List<SkillMatchResultModel>>(
            "/api/ai/match-resources",
            new { requirement });

        if (!result.IsSuccess)
        {
            ConsoleHelper.WriteError(result.Error ?? "AI request failed.");
            Wait();
            return;
        }

        var matches = result.Data!;

        ConsoleHelper.Clear();
        ConsoleHelper.DrawHeader("AI — BEST RESOURCE MATCHES");
        Console.WriteLine($"  Requirement: {requirement}");
        Console.WriteLine();

        if (matches.Count == 0)
        {
            ConsoleHelper.WriteWarning("No matching resources found. Ensure your requirement describes a project staffing need (e.g. skills, role, duration).");
            Wait();
            return;
        }

        Console.WriteLine($"  {"#",-4} {"Name",-22} {"Sugg%",-7} {"Reason"}");
        ConsoleHelper.DrawDivider();

        for (var i = 0; i < matches.Count; i++)
        {
            var m = matches[i];
            Console.WriteLine($"  {i + 1,-4} {m.FullName,-22} {m.SuggestedAllocationPercent + "%",-7} {m.Reason}");
        }

        ConsoleHelper.DrawDivider();
        Console.WriteLine($"  {matches.Count} match(es) found.");
        Console.WriteLine();

        Wait();
    }

    private async Task GenerateRiskSummaryAsync()
    {
        ConsoleHelper.Clear();
        ConsoleHelper.DrawHeader("PROJECT RISK SUMMARY");

        var projectsResult = await ApiClient.GetAsync<List<ProjectSummaryModel>>("/api/projects");
        if (!projectsResult.IsSuccess)
        {
            ConsoleHelper.WriteError(projectsResult.Error ?? "Failed to load projects.");
            Wait();
            return;
        }

        var projects = projectsResult.Data!;
        if (projects.Count == 0)
        {
            ConsoleHelper.WriteWarning("No projects found.");
            Wait();
            return;
        }

        Console.WriteLine($"  {"ID",-5} {"Project Name",-28} {"Status",-12} {"Health"}");
        ConsoleHelper.DrawDivider();
        foreach (var p in projects)
            Console.WriteLine($"  {p.Id,-5} {p.Name,-28} {p.Status,-12} {p.Health}");
        ConsoleHelper.DrawDivider();
        Console.WriteLine();

        Console.Write("  Enter Project ID: ");
        if (!int.TryParse(Console.ReadLine()?.Trim(), out var projectId))
        {
            ConsoleHelper.WriteError("Invalid ID.");
            Wait();
            return;
        }

        Console.WriteLine();
        Console.WriteLine("  Analysing project data and calling AI...");

        var result = await ApiClient.PostAsync<RiskSummaryModel>(
            $"/api/ai/risk-summary/{projectId}",
            new { });

        if (!result.IsSuccess)
        {
            ConsoleHelper.WriteError(result.Error ?? "AI request failed.");
            Wait();
            return;
        }

        ConsoleHelper.Clear();
        ConsoleHelper.DrawHeader("AI — PROJECT RISK SUMMARY");

        var selectedProject = projects.FirstOrDefault(p => p.Id == projectId);
        if (selectedProject != null)
            Console.WriteLine($"  Project : {selectedProject.Name}");
        Console.WriteLine();

        var summary = result.Data!.Summary;
        var words = summary.Split(' ');
        var line = "  ";
        foreach (var word in words)
        {
            if (line.Length + word.Length + 1 > ConsoleHelper.Width - 2)
            {
                Console.WriteLine(line);
                line = "  " + word + " ";
            }
            else
            {
                line += word + " ";
            }
        }
        if (line.Trim().Length > 0)
            Console.WriteLine(line);

        Console.WriteLine();
        Wait();
    }
}
