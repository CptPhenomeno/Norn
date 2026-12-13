using Messenger.Abstractions;

namespace Messenger.Test.testClasses;

public record TestCommand : ICommand;

public record TestIntQuery : IQuery<int>;

public record TestUnhandledCommand : ICommand;
