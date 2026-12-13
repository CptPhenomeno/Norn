using Messenger.Abstractions;

namespace Messenger.Test.testClasses;

public class TestCommandHandler : ICommandHandler<TestCommand>
{
    public static int Calls;

    public Task Handle(TestCommand command)
    {
        Calls++;
        Console.WriteLine("TestCommandHandler");
        return Task.CompletedTask;
    }
}

public class TestIntQueryHandler : IQueryHandler<TestIntQuery, int>
{
    public Task<int> Handle(TestIntQuery query)
    {
        Console.WriteLine("TestIntQueryHandler");
        return Task.FromResult(1);
    }
}
