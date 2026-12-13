using Messenger.Abstractions;

namespace Messenger.Test.testClasses;

public record TestScopedCommand : ICommand;

/// <summary>
/// Finta dipendenza "scoped" registrata nei test con AddScoped:
/// un'istanza per scope, smaltita alla chiusura dello scope.
/// </summary>
public sealed class TestScopedDependency : IDisposable
{
    public Guid Id { get; } = Guid.NewGuid();

    public bool Disposed { get; private set; }

    public void Dispose() => Disposed = true;
}

public class TestScopedCommandHandler : ICommandHandler<TestScopedCommand>
{
    public static List<TestScopedDependency> ReceivedDependencies { get; } = [];
    public static int Instances;

    public TestScopedCommandHandler(TestScopedDependency dependency)
    {
        Instances++;
        ReceivedDependencies.Add(dependency);
    }

    public Task Handle(TestScopedCommand command) => Task.CompletedTask;
}
