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
            Console.WriteLine("2. Staff a Team  (Multi-Role Single Pass)");
            Console.WriteLine("3. Generate Project Risk Summary");
            Console.WriteLine("4. Back");
            Console.WriteLine();
            Console.Write("Enter option: ");

            var option = Console.ReadLine()?.Trim();

            switch (option)
            {
                case "1":
                    await FindBestResourceAsync();
                    break;
                case "2":
                    await StaffTeamAsync();
                    break;
                case "3":
                    await GenerateRiskSummaryAsync();
                    break;
                case "4":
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
        var result = await RunWithSpinnerAsync(
            "  Contacting AI",
            () => ApiClient.PostAsync<List<SkillMatchResultModel>>(
                "/api/ai/match-resources",
                new { requirement }));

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

    private async Task StaffTeamAsync()
    {
        ConsoleHelper.Clear();
        ConsoleHelper.DrawHeader("STAFF A TEAM — MULTI-ROLE");

        Console.WriteLine("  The AI fills all roles in one pass across the whole organisation.");
        Console.WriteLine("  No person will be assigned to two roles.");
        Console.WriteLine();

        Console.Write("  How many roles? ");
        if (!int.TryParse(Console.ReadLine()?.Trim(), out var roleCount) || roleCount < 1 || roleCount > 10)
        {
            ConsoleHelper.WriteError("Enter a number between 1 and 10.");
            Wait();
            return;
        }

        var request = new StaffTeamRequestModel();

        for (var i = 1; i <= roleCount; i++)
        {
            Console.WriteLine();
            Console.Write($"  Role {i} title  : ");
            var roleName = Console.ReadLine()?.Trim();
            if (string.IsNullOrWhiteSpace(roleName))
            {
                ConsoleHelper.WriteError("Role name cannot be empty.");
                Wait();
                return;
            }

            Console.Write($"  Required skill : ");
            var skillName = Console.ReadLine()?.Trim();

            Console.Write($"  Min proficiency (Beginner / Intermediate / Advanced): ");
            var proficiency = Console.ReadLine()?.Trim();

            if (string.IsNullOrWhiteSpace(skillName) || string.IsNullOrWhiteSpace(proficiency))
            {
                ConsoleHelper.WriteError("Skill and proficiency cannot be empty.");
                Wait();
                return;
            }

            request.Roles.Add(new RoleRequirementModel
            {
                RoleName = roleName,
                RequiredSkills = [new SkillRequirementModel { SkillName = skillName, MinProficiency = proficiency }]
            });
        }

        Console.WriteLine();
        var result = await RunWithSpinnerAsync(
            "  Staffing team",
            () => ApiClient.PostAsync<TeamStaffingResultModel>("/api/ai/staff-team", request));

        if (!result.IsSuccess)
        {
            ConsoleHelper.WriteError(result.Error ?? "AI request failed.");
            Wait();
            return;
        }

        var data = result.Data!;

        ConsoleHelper.Clear();
        ConsoleHelper.DrawHeader("AI — TEAM STAFFING RESULT");

        if (data.Assignments.Count > 0)
        {
            Console.WriteLine("  FILLED ROLES:");
            ConsoleHelper.DrawDivider();
            Console.WriteLine($"  {"Role",-28} {"Assigned To",-22} {"Alloc%",-8} {"Reason"}");
            ConsoleHelper.DrawDivider();
            foreach (var a in data.Assignments)
                Console.WriteLine($"  {a.RoleName,-28} {a.EmployeeName,-22} {a.SuggestedAllocationPercent + "%",-8} {a.Reason}");
            ConsoleHelper.DrawDivider();
        }

        if (data.Gaps.Count > 0)
        {
            Console.WriteLine();
            Console.WriteLine("  UNFILLED ROLES (GAPS):");
            ConsoleHelper.DrawDivider();
            foreach (var g in data.Gaps)
            {
                var gapLabel = g.GapType == "Allocated"
                    ? "[FULLY ALLOCATED]"
                    : "[SKILL NOT FOUND]";
                Console.WriteLine($"  {g.RoleName}  {gapLabel}");
                Console.WriteLine($"    Why: {g.Reason}");
                if (!string.IsNullOrWhiteSpace(g.AvailableFrom))
                    Console.WriteLine($"    Available from: {g.AvailableFrom}");
            }
            ConsoleHelper.DrawDivider();
        }

        Console.WriteLine();
        Console.WriteLine($"  Filled: {data.Assignments.Count}  |  Gaps: {data.Gaps.Count}");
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
        var result = await RunWithSpinnerAsync(
            "  Analysing project data",
            () => ApiClient.PostAsync<RiskSummaryModel>(
                $"/api/ai/risk-summary/{projectId}",
                new { }));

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

    private static async Task<T> RunWithSpinnerAsync<T>(string label, Func<Task<T>> task)
    {
        var frames = new[] { '|', '/', '-', '\\' };
        var frame = 0;
        var cts = new CancellationTokenSource();

        var spinner = Task.Run(async () =>
        {
            while (!cts.Token.IsCancellationRequested)
            {
                Console.Write($"\r  {label} {frames[frame++ % frames.Length]}  ");
                await Task.Delay(120, cts.Token).ContinueWith(_ => { });
            }
        });

        try
        {
            return await task();
        }
        finally
        {
            cts.Cancel();
            await spinner;
            Console.Write($"\r  {label} — done.           \n");
        }
    }
}
