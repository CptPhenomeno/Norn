using System.Reflection;
using AwesomeAssertions;
using Microsoft.Extensions.DependencyInjection;
using Messenger.Abstractions;
using Messenger.DependencyInjection;
using Messenger.Test.testClasses;
using Xunit;

namespace Messenger.Test;

/// <summary>
/// Lifetime degli handler scelta dal task MSG-12: transient risolti dallo
/// scope corrente — un'istanza nuova a ogni Send, dipendenze scoped
/// condivise entro lo scope. La classe sta nella stessa collection di
/// ScopedDispatchTests perché condividono gli statici della fixture handler,
/// che xUnit deve eseguire in sequenza.
/// </summary>
[Collection("HandlerStatics")]
public class HandlerLifetimeTests
{
    private static ServiceProvider CreateProvider()
    {
        var services = new ServiceCollection();
        services.AddScoped<TestScopedDependency>();
        services.AddMessenger([Assembly.GetExecutingAssembly()]);
        return services.BuildServiceProvider();
    }

    private static void ResetHandlerStatics()
    {
        TestScopedCommandHandler.ReceivedDependencies.Clear();
        TestScopedCommandHandler.Instances = 0;
    }

    [Fact]
    public void AddMessenger_RegistersHandlersWithTransientLifetime()
    {
        var services = new ServiceCollection();
        services.AddMessenger([Assembly.GetExecutingAssembly()]);

        var commandDescriptor = services.Single(d => d.ServiceType == typeof(ICommandHandler<TestCommand>));
        commandDescriptor.Lifetime.Should().Be(ServiceLifetime.Transient);

        var queryDescriptor = services.Single(d => d.ServiceType == typeof(IQueryHandler<TestIntQuery, int>));
        queryDescriptor.Lifetime.Should().Be(ServiceLifetime.Transient);
    }

    [Fact]
    public async Task Send_TwiceInSameScope_CreatesNewHandlerInstanceEachTime()
    {
        ResetHandlerStatics();
        var provider = CreateProvider();

        using var scope = provider.CreateScope();
        var sender = scope.ServiceProvider.GetRequiredService<ISender>();

        await sender.Send(new TestScopedCommand());
        await sender.Send(new TestScopedCommand());

        TestScopedCommandHandler.Instances.Should().Be(2, "gli handler sono transient: uno nuovo a ogni Send");
        TestScopedCommandHandler.ReceivedDependencies[0]
            .Should().BeSameAs(TestScopedCommandHandler.ReceivedDependencies[1],
                "la dipendenza scoped è condivisa entro lo scope (MSG-11)");
    }

    [Fact]
    public async Task Send_FromDifferentScopes_CreatesNewHandlerInstancePerScope()
    {
        ResetHandlerStatics();
        var provider = CreateProvider();

        using (var scopeA = provider.CreateScope())
        {
            var senderA = scopeA.ServiceProvider.GetRequiredService<ISender>();
            await senderA.Send(new TestScopedCommand());
        }

        using (var scopeB = provider.CreateScope())
        {
            var senderB = scopeB.ServiceProvider.GetRequiredService<ISender>();
            await senderB.Send(new TestScopedCommand());
        }

        TestScopedCommandHandler.Instances.Should().Be(2);
        TestScopedCommandHandler.ReceivedDependencies[0]
            .Should().NotBeSameAs(TestScopedCommandHandler.ReceivedDependencies[1]);
    }
}
