using Microsoft.Extensions.DependencyInjection;
using PRM.Application.Common.Interfaces.Services;
using PRM.Application.Features.AI;
using PRM.Application.Features.Allocations;
using PRM.Application.Features.Auth;
using PRM.Application.Features.Employees;
using PRM.Application.Features.Projects;
using PRM.Application.Features.SystemConfig;
using PRM.Application.Features.Timesheets;
using PRM.Application.Features.Users;

namespace PRM.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IEmployeeService, EmployeeService>();
        services.AddScoped<ISkillService, SkillService>();
        services.AddScoped<IProjectService, ProjectService>();
        services.AddScoped<IMilestoneService, MilestoneService>();
        services.AddScoped<IAllocationService, AllocationService>();
        services.AddScoped<ITimesheetService, TimesheetService>();
        services.AddScoped<IProjectHealthService, ProjectHealthService>();
        services.AddScoped<ISystemConfigService, SystemConfigService>();
        services.AddScoped<IAIAssistantService, AIAssistantService>();
        return services;
    }
}
