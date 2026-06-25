using Microsoft.Extensions.Configuration;
using PRM.Application.Common.Interfaces.Services;

namespace PRM.Infrastructure.AI;

public class AIServiceRouter : IAIService
{
    private readonly ISystemConfigService _configService;
    private readonly IConfiguration _appConfig;
    private readonly IHttpClientFactory _httpClientFactory;

    public AIServiceRouter(
        ISystemConfigService configService,
        IConfiguration appConfig,
        IHttpClientFactory httpClientFactory)
    {
        _configService = configService;
        _appConfig = appConfig;
        _httpClientFactory = httpClientFactory;
    }

    public async Task<IEnumerable<SkillMatchResult>> MatchResourcesAsync(
        string requirement, IEnumerable<CandidateContext> candidates)
    {
        var service = await ResolveAsync();
        return await service.MatchResourcesAsync(requirement, candidates);
    }

    public async Task<string> GenerateRiskSummaryAsync(ProjectRiskContext context)
    {
        var service = await ResolveAsync();
        return await service.GenerateRiskSummaryAsync(context);
    }

    public async Task<TeamStaffingResult> StaffTeamAsync(
        IEnumerable<RoleRequirement> roles, IEnumerable<CandidateContext> candidates)
    {
        var service = await ResolveAsync();
        return await service.StaffTeamAsync(roles, candidates);
    }

    private async Task<IAIService> ResolveAsync()
    {
        var provider = await _configService.GetLlmProviderAsync();
        var apiKey = await _configService.GetLlmApiKeyAsync();

        // Fall back to appsettings if DB key is empty
        if (string.IsNullOrWhiteSpace(apiKey))
            apiKey = _appConfig["AI:ApiKey"] ?? "";
        if (string.IsNullOrWhiteSpace(provider))
            provider = _appConfig["AI:Provider"] ?? "Gemini";

        return provider.ToLowerInvariant() switch
        {
            "groq"  => (IAIService)new GroqAIService(_httpClientFactory, apiKey),
            "gemma" => new GemmaAIService(_httpClientFactory, apiKey),
            _       => new GeminiAIService(_httpClientFactory, apiKey)
        };
    }
}
