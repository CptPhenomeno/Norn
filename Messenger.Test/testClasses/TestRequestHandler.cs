using Messenger;

namespace Messenger.Test.testClasses;

public class TestRequestHandler : IFateThread<TestFate>
{
    public Task Weave(TestFate fate)
    {
        Console.WriteLine("TestPassageHandler");
        return Task.CompletedTask;
    }
}

public class TestPassageIntWarden : IFateThread<TestIntRequest, int>
{
    public Task<int> Weave(TestIntRequest request)
    {
        Console.WriteLine("TestPassageIntHandler");
        return Task.FromResult(1);
    }
}