using System.Reflection;
using AwesomeAssertions;
using Microsoft.Extensions.DependencyInjection;
using Messenger.Abstractions;
using Messenger.DependencyInjection;
using Messenger.Test.testClasses;
using Xunit;

namespace Messenger.Test;

public class MessengerTests
{
    private static ServiceProvider CreateProvider()
    {
        var services = new ServiceCollection();
        services.AddMessenger([Assembly.GetExecutingAssembly()]);
        return services.BuildServiceProvider();
    }

    [Fact]
    public void AddMessenger_RegistersSenderAndHandlers()
    {
        var provider = CreateProvider();

        provider.GetService<ISender>().Should().NotBeNull();
        provider.GetService<ICommandHandler<TestCommand>>().Should().NotBeNull();
        provider.GetService<IQueryHandler<TestIntQuery, int>>().Should().NotBeNull();
    }

    [Fact]
    public async Task Send_Command_RunsHandlerToCompletion()
    {
        var sender = CreateProvider().GetRequiredService<ISender>();
        TestCommandHandler.Calls = 0;

        await sender.Send(new TestCommand());

        TestCommandHandler.Calls.Should().Be(1);
    }

    [Fact]
    public async Task Send_Query_ReturnsHandlerResult()
    {
        var sender = CreateProvider().GetRequiredService<ISender>();

        var result = await sender.Send(new TestIntQuery());

        result.Should().Be(1);
    }

    [Fact]
    public async Task Send_WithoutRegisteredHandler_ThrowsArgumentException()
    {
        var sender = CreateProvider().GetRequiredService<ISender>();
        Func<Task> act = async () => await sender.Send(new TestUnhandledCommand());

        await act.Should().ThrowAsync<ArgumentException>();
    }
}
