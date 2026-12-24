using Troef.Application;
using Troef.Domain;

namespace Troef.Infrastructure;

public class HandFactory : IHandFactory
{
    private readonly ICardFactory _cardFactory;

    public HandFactory(ICardFactory cardFactory)
    {
        _cardFactory = cardFactory;
    }

    public Hand CreateHand((int, string)[] cardValues)
    {
        List<Card> cards = [];

        foreach (var (number, suit) in cardValues)
        {
            cards.Add(_cardFactory.CreateCard(number, suit));
        }

        return new Hand([.. cards]);
    }
}