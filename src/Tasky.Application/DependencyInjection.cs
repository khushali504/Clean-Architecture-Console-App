using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace Tasky.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // MediatR v11 registration
        services.AddMediatR(typeof(DependencyInjection).Assembly);
        return services;
    }
}
