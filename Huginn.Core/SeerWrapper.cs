namespace Huginn.Core;

public class SeerWrapper<TRune, T>(ISeer<TRune, T> seer) : ISeer<IRune<T>, T> where TRune : IRune<T>
{
    public Task<T> Interpret(IRune<T> rune)
    {
        return seer.Interpret((TRune)rune);
    }
}