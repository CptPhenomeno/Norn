using Bifrost.Core;

namespace Bifrost.Test.testClasses;

public class TestPassageWarden : IPassageWarden<TestRequest>
{
    public Task Attend(TestRequest request)
    {
        Console.WriteLine("TestPassageHandler");
        return Task.CompletedTask;
    }
}

public class TestPassageIntWarden : IPassageWarden<TestIntRequest, int>
{
    public Task<int> Attend(TestIntRequest request)
    {
        Console.WriteLine("TestPassageIntHandler");
        return Task.FromResult(1);
    }
}