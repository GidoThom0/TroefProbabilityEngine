using Troef.Domain;

namespace Troef.Application;

public interface IHandFactory
{
    public Hand CreateHand((int, string)[] cardValues);
}