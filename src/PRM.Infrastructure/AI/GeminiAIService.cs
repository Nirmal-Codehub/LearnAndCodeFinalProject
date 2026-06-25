using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using PRM.Application.Common.Interfaces.Services;
using PRM.Domain.Exceptions;

namespace PRM.Infrastructure.AI;

public class GeminiAIService : IAIService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly string _apiKey;
    private const string BaseUrl = "https://generativelanguage.googleapis.com/v1beta/models/gemini-1.5-flash:generateContent";

    public GeminiAIService(IHttpClientFactory httpClientFactory, string apiKey)
    {
        _httpClientFactory = httpClientFactory;
        _apiKey = apiKey;
    }

    public async Task<IEnumerable<SkillMatchResult>> MatchResourcesAsync(
        string requirement, IEnumerable<CandidateContext> candidates)
    {
        var candidateList = candidates.ToList();
        var prompt = BuildMatchPrompt(requirement, candidateList);
        var responseText = await CallGeminiAsync(prompt);
        return ParseMatchResults(responseText);
    }

    public async Task<string> GenerateRiskSummaryAsync(ProjectRiskContext context)
    {
        var prompt = BuildRiskPrompt(context);
        return await CallGeminiAsync(prompt);
    }

    public Task<TeamStaffingResult> StaffTeamAsync(
        IEnumerable<RoleRequirement> roles, IEnumerable<CandidateContext> candidates) =>
        throw new PRM.Domain.Exceptions.BusinessRuleException("Team staffing is only supported with the Gemma provider. Switch provider in System Configuration.");

    private async Task<string> CallGeminiAsync(string prompt)
    {
        if (string.IsNullOrWhiteSpace(_apiKey) || _apiKey == "YOUR_GEMINI_API_KEY_HERE")
            throw new BusinessRuleException("Gemini API key is not configured. Please update 'AI:ApiKey' in appsettings.json.");

        var client = _httpClientFactory.CreateClient();
        var url = $"{BaseUrl}?key={_apiKey}";

        var body = new
        {
            contents = new[]
            {
                new { parts = new[] { new { text = prompt } } }
            },
            generationConfig = new { temperature = 0.7, maxOutputTokens = 1024 }
        };

        var response = await client.PostAsJsonAsync(url, body);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new BusinessRuleException($"Gemini API error ({response.StatusCode}): {error[..Math.Min(200, error.Length)]}");
        }

        var result = await response.Content.ReadFromJsonAsync<GeminiResponse>();
        return result?.Candidates?.FirstOrDefault()?.Content?.Parts?.FirstOrDefault()?.Text
               ?? throw new BusinessRuleException("Gemini returned an empty response.");
    }

    private static string BuildMatchPrompt(string requirement, List<CandidateContext> candidates)
    {
        var sb = new StringBuilder();
        sb.AppendLine("You are a resource allocation assistant for a software project management tool.");
        sb.AppendLine("Your ONLY purpose is to match employees to project staffing requirements.");
        sb.AppendLine("If the input is not a legitimate project staffing requirement (e.g. general knowledge questions, weather, jokes, or anything unrelated to finding team members), return [].");
        sb.AppendLine($"Find the best available employees for this requirement: \"{requirement}\"");
        sb.AppendLine();
        sb.AppendLine("Available employees:");
        foreach (var c in candidates)
        {
            var skills = c.Skills.Any() ? string.Join(", ", c.Skills) : "No skills listed";
            var tags = c.RecentActivityTags.Any() ? string.Join(", ", c.RecentActivityTags) : "None";
            sb.AppendLine($"- ID:{c.EmployeeId} | {c.FullName} | Skills: {skills} | Free: {c.FreeCapacityPercent}% (~{c.FreeHoursPerWeek} hrs/week) | Recent Work: {tags}");
        }
        sb.AppendLine();
        sb.AppendLine("Return ONLY a valid JSON array with no extra text or markdown code blocks.");
        sb.AppendLine("Format: [{\"employeeId\":<int>,\"fullName\":\"<string>\",\"reason\":\"<one sentence>\",\"suggestedAllocationPercent\":<int>}]");
        sb.AppendLine("Rules: suggestedAllocationPercent must not exceed the employee's free capacity. Include at most 5 best matches. If nobody matches return [].");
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
        var cleaned = StripMarkdown(json).Trim();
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

    private static string StripMarkdown(string text)
    {
        var t = text.Trim();
        if (t.StartsWith("```json")) t = t[7..];
        else if (t.StartsWith("```")) t = t[3..];
        if (t.EndsWith("```")) t = t[..^3];
        return t.Trim();
    }

    private record GeminiResponse(
        [property: JsonPropertyName("candidates")] List<GeminiCandidate>? Candidates);

    private record GeminiCandidate(
        [property: JsonPropertyName("content")] GeminiContent? Content);

    private record GeminiContent(
        [property: JsonPropertyName("parts")] List<GeminiPart>? Parts);

    private record GeminiPart(
        [property: JsonPropertyName("text")] string? Text);

    private record MatchResultDto(
        int EmployeeId, string FullName, string Reason, int SuggestedAllocationPercent);
}
