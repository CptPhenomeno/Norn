using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace Norn.Core;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddOracle(this IServiceCollection services, Assembly[] assemblies)
    {
        services.Scan(scan =>
            scan.FromAssemblies(assemblies)
                .AddClasses(c => c.AssignableTo(typeof(IFateThread<>)))
                .AsImplementedInterfaces()
                .WithTransientLifetime()
                .AddClasses(c => c.AssignableTo(typeof(IFateThread<,>)))
                .AsImplementedInterfaces()
                .WithTransientLifetime()
        );

        services.AddTransient<INorn, Norn>();
        return services;
    }
}