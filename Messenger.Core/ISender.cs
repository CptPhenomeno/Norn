using Microsoft.Extensions.DependencyInjection;

namespace Messenger;

public interface ISender
{
    Task Send(ICommand command);
    Task<TResponse> Send<TResponse>(IQuery<TResponse> query);
}

internal class Sender(IServiceProvider serviceProvider) : ISender
{
    public Task Send(ICommand command)
    {
        var commandType = command.GetType();
        var handlerType = typeof(ICommandHandler<>).MakeGenericType(commandType);
        var handlers = serviceProvider.GetServices(handlerType).ToArray();

        var handler = handlers.Length switch
        {
            0 => throw new ArgumentException($"No handler found for the message {commandType}"),
            > 1 => throw new ArgumentException($"Ambiguous message; too many handlers for {commandType}"),
            _ => handlers[0]
        };

        var adapterType = typeof(CommandHandlerAdapter<>).MakeGenericType(commandType);
        var adapter = (ICommandHandler<ICommand>)Activator.CreateInstance(adapterType, handler)!;
        return adapter.Handle(command);
    }

    public Task<TResponse> Send<TResponse>(IQuery<TResponse> query)
    {
        var queryType = query.GetType();
        var handlerType = typeof(IQueryHandler<,>).MakeGenericType(queryType, typeof(TResponse));
        var handlers = serviceProvider.GetServices(handlerType).ToArray();

        var handler = handlers.Length switch
        {
            0 => throw new ArgumentException($"No handler found for the message {queryType}"),
            > 1 => throw new ArgumentException($"Ambiguous message; too many handlers for {queryType}"),
            _ => handlers[0]
        };

        var adapterType = typeof(QueryHandlerAdapter<,>).MakeGenericType(queryType, typeof(TResponse));
        var adapter = (IQueryHandler<IQuery<TResponse>, TResponse>)Activator.CreateInstance(adapterType, handler)!;
        return adapter.Handle(query);
    }
}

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
