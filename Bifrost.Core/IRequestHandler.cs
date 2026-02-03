namespace Bifrost.Core;

public interface IPassageWarden<in TPassage> where TPassage : IRequest
{
    Task Attend(TPassage passage);
}

public interface IPassageWarden<in TPassage, TResult> where TPassage : IRequest<TResult>
{
    Task<TResult> Attend(TPassage passage);
}