using Messenger.Abstractions;

namespace Messenger;

internal class CommandHandlerAdapter<TCommand>(ICommandHandler<TCommand> handler)
    : ICommandHandler<ICommand> where TCommand : ICommand
{
    public Task Handle(ICommand command) => handler.Handle((TCommand)command);
}

internal class QueryHandlerAdapter<TQuery, TResponse>(IQueryHandler<TQuery, TResponse> handler)
    : IQueryHandler<IQuery<TResponse>, TResponse>
    where TQuery : IQuery<TResponse>
{
    public Task<TResponse> Handle(IQuery<TResponse> query) => handler.Handle((TQuery)query);
}
