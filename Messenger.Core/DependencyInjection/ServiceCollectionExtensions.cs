using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using Messenger.Abstractions;

namespace Messenger.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddMessenger(this IServiceCollection services, Assembly[] assemblies)
    {
        services.Scan(scan =>
            scan.FromAssemblies(assemblies)
                .AddClasses(c => c.AssignableTo(typeof(ICommandHandler<>)))
                .AsImplementedInterfaces()
                .WithTransientLifetime()
                .AddClasses(c => c.AssignableTo(typeof(IQueryHandler<,>)))
                .AsImplementedInterfaces()
                .WithTransientLifetime()
        );

        services.AddTransient<ISender, Sender>();
        return services;
    }
}
