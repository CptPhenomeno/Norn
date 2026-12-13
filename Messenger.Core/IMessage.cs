namespace Messenger;

public interface IMessage;

public interface ICommand : IMessage;

public interface IQuery<out TResponse> : IMessage;
