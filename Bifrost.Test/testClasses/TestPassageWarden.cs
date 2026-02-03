using Bifrost.Core;

namespace Bifrost.Test.testClasses;

public class TestPassageWarden : IPassageWarden<TestPassage>
{
    public Task Attend(TestPassage passage)
    {
        Console.WriteLine("TestPassageHandler");
        return Task.CompletedTask;
    }
}

public class TestPassageIntWarden : IPassageWarden<TestIntPassage, int>
{
    public Task<int> Attend(TestIntPassage passage)
    {
        Console.WriteLine("TestPassageIntHandler");
        return Task.FromResult(1);
    }
}