using System.Reflection;
using AwesomeAssertions;
using Microsoft.Extensions.DependencyInjection;
using Messenger.Abstractions;
using Messenger.DependencyInjection;
using Messenger.Test.testClasses;
using Xunit;

namespace Messenger.Test;

// Stessa collection di HandlerLifetimeTests: condividono gli statici della
// fixture handler e devono essere eseguiti in sequenza da xUnit.
[Collection("HandlerStatics")]
public class ScopedDispatchTests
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

    private static TestScopedDependency LastReceivedDependency()
        => TestScopedCommandHandler.ReceivedDependencies[^1];

    [Fact]
    public async Task Send_FromDifferentScopes_UsesDifferentScopedDependencies()
    {
        ResetHandlerStatics();
        var provider = CreateProvider();

        TestScopedDependency dependencyA;
        using (var scopeA = provider.CreateScope())
        {
            var senderA = scopeA.ServiceProvider.GetRequiredService<ISender>();
            scopeA.ServiceProvider.GetRequiredService<ISender>()
                .Should().BeSameAs(senderA, "ISender è scoped: una sola istanza per scope");
            await senderA.Send(new TestScopedCommand());
            dependencyA = LastReceivedDependency();
        }

        TestScopedDependency dependencyB;
        using (var scopeB = provider.CreateScope())
        {
            var senderB = scopeB.ServiceProvider.GetRequiredService<ISender>();
            await senderB.Send(new TestScopedCommand());
            dependencyB = LastReceivedDependency();
            dependencyB.Disposed.Should().BeFalse("lo scope B è ancora aperto");
        }

        dependencyA.Should().NotBeSameAs(dependencyB);
        dependencyA.Id.Should().NotBe(dependencyB.Id);
        dependencyA.Disposed.Should().BeTrue("lo scope A è stato smaltito prima dell'invio B");
    }

    [Fact]
    public async Task Send_TwiceInSameScope_ReusesScopedDependency()
    {
        ResetHandlerStatics();
        var provider = CreateProvider();

        using var scope = provider.CreateScope();
        var sender = scope.ServiceProvider.GetRequiredService<ISender>();
        scope.ServiceProvider.GetRequiredService<ISender>()
            .Should().BeSameAs(sender, "ISender è scoped: una sola istanza per scope");

        await sender.Send(new TestScopedCommand());
        var firstDependency = LastReceivedDependency();

        await sender.Send(new TestScopedCommand());
        var secondDependency = LastReceivedDependency();

        secondDependency.Should().BeSameAs(firstDependency);
    }

    [Fact]
    public void ISender_SameScope_ReturnsSameInstance_DifferentScopes_ReturnDifferentInstances()
    {
        var provider = CreateProvider();

        using var scopeA = provider.CreateScope();
        var senderA1 = scopeA.ServiceProvider.GetRequiredService<ISender>();
        var senderA2 = scopeA.ServiceProvider.GetRequiredService<ISender>();

        using var scopeB = provider.CreateScope();
        var senderB = scopeB.ServiceProvider.GetRequiredService<ISender>();

        senderA2.Should().BeSameAs(senderA1);
        senderB.Should().NotBeSameAs(senderA1);
        senderB.Should().NotBeSameAs(senderA2);
    }
}
