namespace Messenger.Abstractions;

public interface ISender
{
    Task Send(ICommand command);
    Task<TResponse> Send<TResponse>(IQuery<TResponse> query);
}
