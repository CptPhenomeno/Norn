namespace Bifrost.Core;

public class RequestHandlerWrapper<TPassage, T>(IRequestHandler<TPassage, T> requestHandler)
    : IRequestHandler<IRequest<T>, T> where TPassage : IRequest<T>
{
    public Task<T> Attend(IRequest<T> request)
    {
        return requestHandler.Attend((TPassage)request);
    }
}