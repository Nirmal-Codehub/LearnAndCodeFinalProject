using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using PRM.Application.Common.Interfaces.Services;
using PRM.Domain.Exceptions;

namespace PRM.Infrastructure.AI;

public class GemmaAIService : IAIService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly string _apiKey;
    private const string BaseUrl = "http://164.52.211.238/api/generate";
    private const string ModelName = "gemma3:12b-it-q8_0";

    public GemmaAIService(IHttpClientFactory httpClientFactory, string apiKey)
    {
        _httpClientFactory = httpClientFactory;
        _apiKey = apiKey;
    }

    public async Task<IEnumerable<SkillMatchResult>> MatchResourcesAsync(
        string requirement, IEnumerable<CandidateContext> candidates)
    {
        var candidateList = candidates.ToList();
        var prompt = BuildMatchPrompt(requirement, candidateList);
        var responseText = await CallGemmaAsync(prompt);
        return ParseMatchResults(responseText);
    }

    public async Task<string> GenerateRiskSummaryAsync(ProjectRiskContext context)
    {
        var prompt = BuildRiskPrompt(context);
        return await CallGemmaAsync(prompt);
    }

    public async Task<TeamStaffingResult> StaffTeamAsync(
        IEnumerable<RoleRequirement> roles, IEnumerable<CandidateContext> candidates)
    {
        var prompt = BuildTeamStaffingPrompt(roles.ToList(), candidates.ToList());
        var responseText = await CallGemmaAsync(prompt);
        return ParseTeamStaffingResult(responseText);
    }

    private async Task<string> CallGemmaAsync(string prompt)
    {
        var client = _httpClientFactory.CreateClient();
        client.Timeout = TimeSpan.FromSeconds(120);
        if (!string.IsNullOrWhiteSpace(_apiKey))
            client.DefaultRequestHeaders.Add("apikey", _apiKey);

        var body = new { model = ModelName, prompt, stream = false };

        HttpResponseMessage response;
        try
        {
            response = await client.PostAsJsonAsync(BaseUrl, body);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            throw new BusinessRuleException(
                "Could not reach the Gemma AI server. Please check the network or try again later.");
        }

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new BusinessRuleException($"Gemma API error ({response.StatusCode}): {error[..Math.Min(200, error.Length)]}");
        }

        var result = await response.Content.ReadFromJsonAsync<OllamaResponse>();
        return result?.Response?.Trim()
               ?? throw new BusinessRuleException("Gemma returned an empty response.");
    }

    private static string BuildMatchPrompt(string requirement, List<CandidateContext> candidates)
    {
       var sb = new StringBuilder();

        sb.AppendLine("You are an AI Resource Allocation Assistant for a Project & Resource Management (PRM) system.");

        sb.AppendLine("Your sole responsibility is to identify the most suitable employees for project staffing requirements.");

        sb.AppendLine("IMPORTANT RULES:");
        sb.AppendLine("- Only respond to project staffing, resource allocation, skill matching, team composition, or workforce planning requests.");
        sb.AppendLine("- If the request is unrelated (e.g., weather, jokes, coding help, general knowledge, personal advice, mathematics, etc.), return exactly: \"This is not related.\"");
        sb.AppendLine("- Do not recommend employees who clearly lack the required skills.");
        sb.AppendLine("- Prioritize skill relevance first, then availability, then recent experience.");
        sb.AppendLine("- Prefer employees with higher free capacity when skill levels are similar.");
        sb.AppendLine("- Use recent work/activity tags as supporting evidence only.");
        sb.AppendLine("- Do not invent skills, availability, experience, or employees.");
        sb.AppendLine();

        sb.AppendLine($"Project Requirement:");
        sb.AppendLine($"\"{requirement}\"");
        sb.AppendLine();

        sb.AppendLine("Available Employees:");

        foreach (var c in candidates)
        {
            var skills = c.Skills.Any()
                ? string.Join(", ", c.Skills)
                : "No skills listed";

            var tags = c.RecentActivityTags.Any()
                ? string.Join(", ", c.RecentActivityTags)
                : "None";

            sb.AppendLine(
                $"- EmployeeId: {c.EmployeeId} | " +
                $"Name: {c.FullName} | " +
                $"Skills: {skills} | " +
                $"Free Capacity: {c.FreeCapacityPercent}% ({c.FreeHoursPerWeek} hrs/week) | " +
                $"Recent Work: {tags}");

        }

        sb.AppendLine();

        sb.AppendLine("Return ONLY a valid JSON array.");
        sb.AppendLine("Do NOT include explanations, markdown, code blocks, comments, headings, or additional text.");

        sb.AppendLine(@"Required JSON format:
        [
        {
        ""employeeId"": 123,
        ""fullName"": ""John Smith"",
        ""reason"": ""Strong .NET and SQL skills with relevant recent project experience."",
        ""availability"": ""60% (24 hrs/week)"",
        ""suggestedAllocationPercent"": 50
        }
        ]");

        sb.AppendLine("Selection Rules:");
        sb.AppendLine("- Return a maximum of 5 employees.");
        sb.AppendLine("- Rank results from best match to weakest match.");
        sb.AppendLine("- suggestedAllocationPercent must never exceed Free Capacity.");
        sb.AppendLine("- availability must reflect the employee's actual free capacity.");
        sb.AppendLine("- reason must be concise and based only on provided data.");
        sb.AppendLine("- If no suitable employees exist, return [] exactly.");
        sb.AppendLine("- Output must be valid JSON that can be deserialized without modification.");

        return sb.ToString();

    }

    private static string BuildRiskPrompt(ProjectRiskContext context)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"You are a project risk analyst. Write a concise risk assessment for project \"{context.ProjectName}\".");
        sb.AppendLine();
        sb.AppendLine("Milestones:");
        foreach (var m in context.Milestones)
            sb.AppendLine($"- {m.Title}: Due {m.DueDate:dd-MM-yyyy}, Status: {m.Status}{(m.IsOverdue ? " [OVERDUE]" : "")}");
        sb.AppendLine();
        sb.AppendLine("Resource Effort (this project):");
        foreach (var r in context.ResourceEfforts)
            sb.AppendLine($"- {r.EmployeeName}: Expected {r.ExpectedHours:F0}h/week, Logged {r.LoggedHours:F0}h total (last 4 weeks)");
        sb.AppendLine();
        sb.AppendLine("Write 3-4 sentences covering: overall risk level (Low/Medium/High), top risk factors, and actionable recommendations. Be direct and professional.");
        return sb.ToString();
    }

    private static IEnumerable<SkillMatchResult> ParseMatchResults(string json)
    {
        var cleaned = ExtractJson(json).Trim();
        try
        {
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var results = JsonSerializer.Deserialize<List<MatchResultDto>>(cleaned, options);
            return results?.Select(r => new SkillMatchResult(
                r.EmployeeId, r.FullName, r.Reason, r.SuggestedAllocationPercent)) ?? [];
        }
        catch
        {
            throw new BusinessRuleException("AI returned an unexpected response format. Please try again.");
        }
    }

    // Extracts the first complete JSON object or array from text,
    // handles markdown fences and any surrounding prose Gemma may add.
    private static string ExtractJson(string text)
    {
        var t = text.Trim();

        // Strip markdown fences first
        if (t.StartsWith("```json", StringComparison.OrdinalIgnoreCase)) t = t[7..];
        else if (t.StartsWith("```")) t = t[3..];
        if (t.EndsWith("```")) t = t[..^3];
        t = t.Trim();

        // Find the outermost JSON object or array
        var objStart = t.IndexOf('{');
        var arrStart = t.IndexOf('[');

        if (objStart == -1 && arrStart == -1) return t;

        if (objStart >= 0 && (arrStart == -1 || objStart < arrStart))
        {
            var end = t.LastIndexOf('}');
            if (end > objStart) return t[objStart..(end + 1)];
        }
        else
        {
            var end = t.LastIndexOf(']');
            if (end > arrStart) return t[arrStart..(end + 1)];
        }

        return t;
    }

    // Keep for backwards compatibility — delegates to ExtractJson
    private static string StripMarkdown(string text) => ExtractJson(text);

    private static string BuildTeamStaffingPrompt(List<RoleRequirement> roles, List<CandidateContext> candidates)
    {
        var sb = new StringBuilder();
        sb.AppendLine("You are an AI Resource Allocation Assistant for a Project & Resource Management system.");
        sb.AppendLine("Your task is to staff a full team by filling every listed role with the best available employee.");
        sb.AppendLine();
        sb.AppendLine("STRICT RULES:");
        sb.AppendLine("- Each employee may be assigned to AT MOST ONE role. Never assign the same person twice.");
        sb.AppendLine("- Only assign an employee if they have the required skill at the required proficiency or higher.");
        sb.AppendLine("  Proficiency order (lowest to highest): Beginner < Intermediate < Advanced.");
        sb.AppendLine("- If no suitable employee exists for a role, record it as a gap.");
        sb.AppendLine("- Gap type must be exactly 'NoSkill' (no one in the org has the skill at required level)");
        sb.AppendLine("  or 'Allocated' (someone has the skill but has no free capacity).");
        sb.AppendLine("- suggestedAllocationPercent must not exceed the employee's free capacity.");
        sb.AppendLine("- availableFrom is null unless you know a specific future date when the person becomes free.");
        sb.AppendLine();

        sb.AppendLine("ROLES TO FILL:");
        for (var i = 0; i < roles.Count; i++)
        {
            var role = roles[i];
            sb.AppendLine($"{i + 1}. {role.RoleName}");
            foreach (var req in role.RequiredSkills)
                sb.AppendLine($"   Required: {req.SkillName} ({req.MinProficiency} or higher)");
        }
        sb.AppendLine();

        sb.AppendLine("AVAILABLE EMPLOYEES (with free capacity):");
        foreach (var c in candidates)
        {
            var skills = c.Skills.Any() ? string.Join(", ", c.Skills) : "No skills listed";
            var tags = c.RecentActivityTags.Any() ? string.Join(", ", c.RecentActivityTags) : "None";
            sb.AppendLine($"- EmployeeId: {c.EmployeeId} | Name: {c.FullName} | Skills: {skills} | " +
                          $"Free: {c.FreeCapacityPercent}% ({c.FreeHoursPerWeek} hrs/week) | Recent: {tags}");
        }
        sb.AppendLine();

        sb.AppendLine("Return ONLY a valid JSON object with this exact structure (no markdown, no comments):");
        sb.AppendLine(@"{
  ""assignments"": [
    {
      ""roleName"": ""Senior Java Developer"",
      ""employeeId"": 5,
      ""fullName"": ""Karan Sinha"",
      ""reason"": ""Advanced Java skills with backend experience."",
      ""suggestedAllocationPercent"": 50
    }
  ],
  ""gaps"": [
    {
      ""roleName"": ""DevOps Engineer"",
      ""gapType"": ""NoSkill"",
      ""reason"": ""No employee has Docker at Intermediate level or above."",
      ""availableFrom"": null
    }
  ]
}");
        sb.AppendLine("If all roles are filled, return an empty gaps array. If no roles can be filled, return an empty assignments array.");
        return sb.ToString();
    }

    private static TeamStaffingResult ParseTeamStaffingResult(string json)
    {
        var cleaned = StripMarkdown(json).Trim();
        try
        {
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var dto = JsonSerializer.Deserialize<TeamStaffingDto>(cleaned, options)
                      ?? new TeamStaffingDto([], []);

            var assignments = (dto.Assignments ?? []).Select(a =>
                new RoleAssignment(a.RoleName, a.EmployeeId, a.FullName, a.Reason, a.SuggestedAllocationPercent));

            var gaps = (dto.Gaps ?? []).Select(g =>
                new RoleGap(g.RoleName, g.GapType, g.Reason, g.AvailableFrom));

            return new TeamStaffingResult(assignments, gaps);
        }
        catch
        {
            throw new PRM.Domain.Exceptions.BusinessRuleException("AI returned an unexpected response format for team staffing. Please try again.");
        }
    }

    private record TeamStaffingDto(
        [property: JsonPropertyName("assignments")] List<AssignmentDto> Assignments,
        [property: JsonPropertyName("gaps")]        List<GapDto> Gaps);

    private record AssignmentDto(
        [property: JsonPropertyName("roleName")]                  string RoleName,
        [property: JsonPropertyName("employeeId")]                int EmployeeId,
        [property: JsonPropertyName("fullName")]                  string FullName,
        [property: JsonPropertyName("reason")]                    string Reason,
        [property: JsonPropertyName("suggestedAllocationPercent")] int SuggestedAllocationPercent);

    private record GapDto(
        [property: JsonPropertyName("roleName")]      string RoleName,
        [property: JsonPropertyName("gapType")]       string GapType,
        [property: JsonPropertyName("reason")]        string Reason,
        [property: JsonPropertyName("availableFrom")] string? AvailableFrom);

    private record OllamaResponse(
        [property: JsonPropertyName("response")] string? Response);

    private record MatchResultDto(
        int EmployeeId, string FullName, string Reason, int SuggestedAllocationPercent);
}
