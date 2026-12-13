using Messenger;

namespace Messenger.Test.testClasses;

public record TestCommand : ICommand;

public record TestIntQuery : IQuery<int>;

public record TestUnhandledCommand : ICommand;
