using Microsoft.Extensions.DependencyInjection;
using PRM.Application.Common.Interfaces.Services;
using PRM.Application.Features.Auth;

namespace PRM.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        return services;
    }
}
