namespace Bifrost.Core;

public interface IPassageHandler<in TPassage> where TPassage : IPassage
{
    Task Cross(TPassage passage);
}

public interface IPassageHandler<in TPassage, TResult> where TPassage : IPassage<TResult>
{
    Task<TResult> Cross(TPassage passage);
}