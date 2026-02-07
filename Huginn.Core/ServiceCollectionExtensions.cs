using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace Huginn.Core;

public static class ServiceCollectionExtensions
{

    public static IServiceCollection AddOracle(this IServiceCollection services, Assembly[] assemblies)
    {
        services.Scan(scan =>
            scan.FromAssemblies(assemblies)
                .AddClasses(c => c.AssignableTo(typeof(ISeer<>)))
                .AsImplementedInterfaces()
                .WithTransientLifetime()

                .AddClasses(c => c.AssignableTo(typeof(ISeer<,>)))
                .AsImplementedInterfaces()
                .WithTransientLifetime()
        );

        services.AddTransient<IOracle, Oracle>();
        return services;
    }
}