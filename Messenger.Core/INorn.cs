using Microsoft.Extensions.DependencyInjection;

namespace Messenger;

public interface IDispatcher
{
    Task WeaveFate<TFate>(TFate fate) where TFate : IFate;
    Task<TOutcome> WeaveFate<TOutcome>(IFate<TOutcome> fate);
}

internal class Dispatcher(IServiceProvider serviceProvider) : IDispatcher
{
    public Task WeaveFate<TFate>(TFate fate) where TFate : IFate
    {
        var fateThreads = serviceProvider.GetServices<IFateThread<TFate>>().ToArray();
        return fateThreads.Length switch
        {
            0 => throw new ArgumentException($"No thread found to interpret the fate {fate}"),
            > 1 => throw new ArgumentException($"Ambiguous fate; too many threads for {fate}"),
            _ => fateThreads[0].Weave(fate)
        };
    }

    public Task<TOutcome> WeaveFate<TOutcome>(IFate<TOutcome> fate)
    {
        var fateType = fate.GetType();
        var outcomeType = typeof(TOutcome);

        var fateThreadType = typeof(IFateThread<,>).MakeGenericType(fateType, outcomeType);
        var fateThreads = serviceProvider.GetServices(fateThreadType).ToArray();

        switch (fateThreads.Length)
        {
            case 0:
                throw new ArgumentException($"No thread found to interpret the fate {fate}");
            case > 1:
                throw new ArgumentException($"Ambiguous fate; too many threads for {fate}");
        }

        var fateThread = fateThreads[0];
        var fateThreadWrapperType = typeof(FateThreadWrapper<,>).MakeGenericType(fateType, outcomeType);
        var fateThreadWrapper =
            (IFateThread<IFate<TOutcome>, TOutcome>)Activator.CreateInstance(fateThreadWrapperType, fateThread);

        return fateThreadWrapper == null
            ? throw new ArgumentException($"No thread found to interpret the fate {fate}")
            : fateThreadWrapper.Weave(fate);
    }
}