namespace Messenger;

public interface IFateThread<in TFate> where TFate : IFate
{
    Task Weave(TFate fate);
}

public interface IFateThread<in TFate, TOutcome> where TFate : IFate<TOutcome>
{
    Task<TOutcome> Weave(TFate fate);
}