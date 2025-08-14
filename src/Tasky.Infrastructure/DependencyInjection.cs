using Microsoft.Extensions.DependencyInjection;
using Tasky.Domain.Repositories;
using Tasky.Infrastructure.Repositories;

namespace Tasky.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        // Singleton so in-memory data persists for app lifetime
        services.AddSingleton<ITaskRepository, InMemoryTaskRepository>();
        return services;
    }
}