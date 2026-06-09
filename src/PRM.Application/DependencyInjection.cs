using Microsoft.Extensions.DependencyInjection;

namespace PRM.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Service implementations are registered here as each feature is implemented.
        // e.g. services.AddScoped<IAuthService, AuthService>();
        return services;
    }
}
