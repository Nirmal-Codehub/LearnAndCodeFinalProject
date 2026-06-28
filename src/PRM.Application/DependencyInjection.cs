using Microsoft.Extensions.DependencyInjection;
using PRM.Application.Common.Interfaces.Services;
using PRM.Application.Features.Auth;
using PRM.Application.Features.Users;

namespace PRM.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserService, UserService>();
        return services;
    }
}
