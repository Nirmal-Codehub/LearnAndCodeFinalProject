using PRM.ConsoleClient.Infrastructure;
using PRM.ConsoleClient.Models;

namespace PRM.ConsoleClient.Screens.Admin.Employees;

public class ManageEmployeeSkillsScreen : BaseScreen
{
    public async Task ShowAsync()
    {
        ConsoleHelper.Clear();
        ConsoleHelper.DrawHeader("MANAGE EMPLOYEE SKILLS");

        await ShowEmployeeListAsync();

        Console.Write("Enter Employee ID : ");
        var input = Console.ReadLine()?.Trim();

        if (!int.TryParse(input, out var employeeId))
        {
            ConsoleHelper.WriteError("Invalid Employee ID. Please enter a number.");
            Wait();
            return;
        }

        // Verify employee exists
        var empResult = await ApiClient.GetAsync<EmployeeDetailModel>($"/api/employees/{employeeId}");

        if (!empResult.IsSuccess)
        {
            ConsoleHelper.WriteError(empResult.Error ?? "Employee not found.");
            Wait();
            return;
        }

        var emp = empResult.Data!;

        while (true)
        {
            ConsoleHelper.Clear();
            ConsoleHelper.DrawHeader("MANAGE EMPLOYEE SKILLS");
            Console.WriteLine($"  Employee: {emp.FullName}  |  ID: {employeeId}");
            Console.WriteLine();

            // Load fresh skills each loop
            var skillsResult = await ApiClient.GetAsync<List<EmployeeSkillSummaryModel>>($"/api/employees/{employeeId}/skills");

            if (!skillsResult.IsSuccess)
            {
                ConsoleHelper.WriteError(skillsResult.Error ?? "Failed to load skills.");
                Wait();
                return;
            }

            var skills = skillsResult.Data!;

            if (skills.Count == 0)
            {
                Console.WriteLine("  No skills on record.");
            }
            else
            {
                Console.WriteLine($"  {"ID",-5} {"Skill Name",-22} {"Category",-12} {"Proficiency"}");
                ConsoleHelper.DrawDivider();
                foreach (var s in skills)
                    Console.WriteLine($"  {s.SkillId,-5} {s.SkillName,-22} {s.Category,-12} {s.ProficiencyLevel}");
            }

            Console.WriteLine();
            Console.WriteLine("[ A ] Add Skill   [ U ] Update Proficiency   [ R ] Remove Skill   [ B ] Back");
            Console.Write("Choice: ");

            var choice = Console.ReadLine()?.Trim().ToUpper();

            switch (choice)
            {
                case "A":
                    await AddSkillAsync(employeeId);
                    break;
                case "U":
                    await UpdateProficiencyAsync(employeeId, skills);
                    break;
                case "R":
                    await RemoveSkillAsync(employeeId, skills);
                    break;
                case "B":
                    return;
                default:
                    ConsoleHelper.WriteError("Invalid choice.");
                    Wait();
                    break;
            }
        }
    }

    private async Task AddSkillAsync(int employeeId)
    {
        Console.WriteLine();
        Console.Write("  Skill Name     : ");
        var skillName = Console.ReadLine()?.Trim() ?? string.Empty;

        Console.WriteLine("  Category: (1) Backend  (2) Frontend  (3) DevOps  (4) QA  (5) Other");
        Console.Write("  Select         : ");
        var catInput = Console.ReadLine()?.Trim();

        var category = catInput switch
        {
            "1" => "Backend",
            "2" => "Frontend",
            "3" => "DevOps",
            "4" => "QA",
            "5" => "Other",
            _   => string.Empty
        };

        if (string.IsNullOrWhiteSpace(category))
        {
            ConsoleHelper.WriteError("Invalid category.");
            Wait();
            return;
        }

        Console.WriteLine("  Proficiency: (1) Beginner  (2) Intermediate  (3) Advanced");
        Console.Write("  Select         : ");
        var profInput = Console.ReadLine()?.Trim();

        var proficiency = profInput switch
        {
            "1" => "Beginner",
            "2" => "Intermediate",
            "3" => "Advanced",
            _   => string.Empty
        };

        if (string.IsNullOrWhiteSpace(proficiency))
        {
            ConsoleHelper.WriteError("Invalid proficiency level.");
            Wait();
            return;
        }

        var body = new { skillName, category, proficiencyLevel = proficiency };
        var result = await ApiClient.PostAsync<object>($"/api/employees/{employeeId}/skills", body);

        Console.WriteLine();
        if (result.IsSuccess)
            ConsoleHelper.WriteSuccess($"  Skill '{skillName}' added successfully.");
        else
            ConsoleHelper.WriteError(result.Error ?? "Failed to add skill.");

        Wait();
    }

    private async Task UpdateProficiencyAsync(int employeeId, List<EmployeeSkillSummaryModel> skills)
    {
        if (skills.Count == 0)
        {
            ConsoleHelper.WriteWarning("No skills to update.");
            Wait();
            return;
        }

        Console.Write("\n  Enter Skill ID to update: ");
        var input = Console.ReadLine()?.Trim();

        if (!int.TryParse(input, out var skillId))
        {
            ConsoleHelper.WriteError("Invalid Skill ID.");
            Wait();
            return;
        }

        Console.WriteLine("  New Proficiency: (1) Beginner  (2) Intermediate  (3) Advanced");
        Console.Write("  Select: ");
        var profInput = Console.ReadLine()?.Trim();

        var proficiency = profInput switch
        {
            "1" => "Beginner",
            "2" => "Intermediate",
            "3" => "Advanced",
            _   => string.Empty
        };

        if (string.IsNullOrWhiteSpace(proficiency))
        {
            ConsoleHelper.WriteError("Invalid proficiency level.");
            Wait();
            return;
        }

        var body = new { proficiencyLevel = proficiency };
        var result = await ApiClient.PutAsync<object>($"/api/employees/{employeeId}/skills/{skillId}", body);

        Console.WriteLine();
        if (result.IsSuccess)
            ConsoleHelper.WriteSuccess("  Proficiency updated successfully.");
        else
            ConsoleHelper.WriteError(result.Error ?? "Failed to update proficiency.");

        Wait();
    }

    private async Task ShowEmployeeListAsync()
    {
        var result = await ApiClient.GetAsync<List<EmployeeSummaryModel>>("/api/employees");
        if (!result.IsSuccess || result.Data!.Count == 0) return;

        Console.WriteLine($"  {"ID",-6} {"Name",-24} {"Department",-16} {"Status"}");
        ConsoleHelper.DrawDivider();
        foreach (var e in result.Data!)
            Console.WriteLine($"  {e.Id,-6} {e.FullName,-24} {e.Department,-16} {e.Status}");
        ConsoleHelper.DrawDivider();
        Console.WriteLine();
    }

    private async Task RemoveSkillAsync(int employeeId, List<EmployeeSkillSummaryModel> skills)
    {
        if (skills.Count == 0)
        {
            ConsoleHelper.WriteWarning("No skills to remove.");
            Wait();
            return;
        }

        Console.Write("\n  Enter Skill ID to remove: ");
        var input = Console.ReadLine()?.Trim();

        if (!int.TryParse(input, out var skillId))
        {
            ConsoleHelper.WriteError("Invalid Skill ID.");
            Wait();
            return;
        }

        var skill = skills.FirstOrDefault(s => s.SkillId == skillId);
        if (skill != null)
        {
            Console.Write($"  Remove '{skill.SkillName}'?   [ Y ] Yes    [ B ] Cancel     Choice: ");
            var confirm = Console.ReadLine()?.Trim().ToUpper();
            if (confirm != "Y")
            {
                ConsoleHelper.WriteWarning("Cancelled.");
                Wait();
                return;
            }
        }

        var result = await ApiClient.DeleteAsync<object>($"/api/employees/{employeeId}/skills/{skillId}");

        Console.WriteLine();
        if (result.IsSuccess)
            ConsoleHelper.WriteSuccess("  Skill removed successfully.");
        else
            ConsoleHelper.WriteError(result.Error ?? "Failed to remove skill.");

        Wait();
    }
}
