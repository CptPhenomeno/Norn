using Microsoft.Extensions.DependencyInjection;

namespace Huginn.Core;

public interface IOracle
{
    Task Consult<TRune>(TRune rune) where TRune : IRune;
    Task<TBoon> Consult<TBoon>(IRune<TBoon> rune);
}

internal class Oracle(IServiceProvider serviceProvider) : IOracle
{
    public Task Consult<TRune>(TRune rune) where TRune : IRune
    {
        var runeHandlers = serviceProvider.GetServices<ISeer<TRune>>()
            .ToArray();
        return runeHandlers.Length switch
        {
            0 => throw new ArgumentException($"No Seer found to interpret the rune {rune}"),
            > 1 => throw new ArgumentException($"Ambiguous fate; too many seers for {rune}"),
            _ => runeHandlers[0].Interpret(rune)
        };
    }

    public Task<TBoon> Consult<TBoon>(IRune<TBoon> rune)
    {
        var runeType = rune.GetType();
        var resultType = typeof(TBoon);

        var runeHandlerType = typeof(ISeer<,>).MakeGenericType(runeType, resultType);
        var runeHandlers = serviceProvider.GetServices(runeHandlerType).ToArray();

        switch (runeHandlers.Length)
        {
            case 0:
                throw new ArgumentException($"No Seer found to interpret the rune {rune}");
            case > 1:
                throw new ArgumentException($"Ambiguous fate; too many seers for {rune}");
        }

        var runeHandler = runeHandlers[0];
        var handlerWrapperType = typeof(SeerWrapper<,>).MakeGenericType(runeType, resultType);
        var handlerWrapper =
            (ISeer<IRune<TBoon>, TBoon>)Activator.CreateInstance(handlerWrapperType, runeHandlers);

        return handlerWrapper == null
            ? throw new ArgumentException($"No Seer found to interpret the rune {rune}")
            : handlerWrapper.Interpret(rune);
    }
}