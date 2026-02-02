using Bifrost.Core;

namespace Bifrost.Test.testClasses;

public class TestPassageHandler : IPassageHandler<TestPassage>
{
    public Task Cross(TestPassage passage)
    {
        return Task.CompletedTask;
    }
}

public class TestPassageIntHandler : IPassageHandler<TestIntPassage, int>
{
    public Task<int> Cross(TestIntPassage passage)
    {
        return Task.FromResult(1);
    }
}