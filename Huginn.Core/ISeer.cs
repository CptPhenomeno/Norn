namespace Huginn.Core;

public interface ISeer<in TRune> where TRune : IRune
{
    Task Interpret(TRune rune);
}

public interface ISeer<in TRune, TBoon> where TRune : IRune<TBoon>
{
    Task<TBoon> Interpret(TRune rune);
}