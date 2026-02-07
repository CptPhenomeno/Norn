using Huginn.Core;

namespace Huginn.Test.testClasses;

public class TestRequestHandler : ISeer<TestRune>
{
    public Task Interpret(TestRune rune)
    {
        Console.WriteLine("TestPassageHandler");
        return Task.CompletedTask;
    }
}

public class TestPassageIntWarden : ISeer<TestIntRequest, int>
{
    public Task<int> Interpret(TestIntRequest request)
    {
        Console.WriteLine("TestPassageIntHandler");
        return Task.FromResult(1);
    }
}