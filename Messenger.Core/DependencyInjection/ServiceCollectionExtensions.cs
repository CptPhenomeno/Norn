using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using Messenger.Abstractions;

namespace Messenger.DependencyInjection;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registra gli handler presenti nelle assembly fornite e il servizio <see cref="ISender"/>.
    /// </summary>
    /// <remarks>
    /// Lifetime (task MSG-12): <see cref="ISender"/> è <b>scoped</b> e va risolto dallo scope
    /// corrente (per-request nell'Api, per-batch nel Curator), mai dal provider root.
    /// Gli handler sono <b>transient</b>: a ogni invio ne viene creata una nuova istanza,
    /// risolta dallo scope corrente, così le loro dipendenze scoped (es. il DbContext)
    /// sono condivise e smaltite entro lo scope. Gli handler devono quindi restare stateless.
    /// </remarks>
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

        services.AddScoped<ISender, Sender>();
        return services;
    }
}
