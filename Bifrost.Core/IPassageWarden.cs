namespace Bifrost.Core;

public interface IPassageWarden<in TPassage> where TPassage : IPassage
{
    Task Attend(TPassage passage);
}

public interface IPassageWarden<in TPassage, TResult> where TPassage : IPassage<TResult>
{
    Task<TResult> Attend(TPassage passage);
}