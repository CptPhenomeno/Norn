namespace Bifrost.Core;

public class PassageWardenWrapper<TPassage, T>(IPassageWarden<TPassage, T> passageWarden)
    : IPassageWarden<IPassage<T>, T> where TPassage : IPassage<T>
{
    public Task<T> Attend(IPassage<T> passage)
    {
        return passageWarden.Attend((TPassage)passage);
    }
}