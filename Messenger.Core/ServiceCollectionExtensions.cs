using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace Messenger;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddMessenger(this IServiceCollection services, Assembly[] assemblies)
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

        services.AddTransient<IDispatcher, Dispatcher>();
        return services;
    }
}