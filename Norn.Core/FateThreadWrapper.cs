namespace Norn.Core;

public class FateThreadWrapper<TFate, T>(IFateThread<TFate, T> fateThread)
    : IFateThread<IFate<T>, T> where TFate : IFate<T>
{
    public Task<T> Weave(IFate<T> fate)
    {
        return fateThread.Weave((TFate)fate);
    }
}