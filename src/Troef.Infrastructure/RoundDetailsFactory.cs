using Troef.Application;
using Troef.Domain;

namespace Troef.Infrastructure;

public class RoundDetailsFactory
{
    private readonly ICardFactory _cardFactory;
    private readonly IHandFactory _handFactory;

    public RoundDetailsFactory(ICardFactory cardFactory, IHandFactory handFactory)
    {
        _cardFactory = cardFactory;
        _handFactory = handFactory;
    }

    public RoundDetails CreateRoundDetails(GameDetails gameDetails, int troefCardNumber, string troefCardSuit, (int, string)[] cardsDetails, int currentRound, int prevCallCount, int prevCallTotal)
    {
        var troefCard = _cardFactory.CreateCard(troefCardNumber, troefCardSuit);
        var hand = _handFactory.CreateHand(cardsDetails);

        if (!HandValidator.IsValid(currentRound, hand))
        {
            throw new ArgumentException("The number of cards doesn't line up with the round number.");
        }

        if (prevCallCount > gameDetails.PlayerCount - 1 || prevCallCount < 0) throw new ArgumentException($"Player call count must be above or equal to 0 and below the total player count ({prevCallCount}).");

        if (prevCallTotal < 0) throw new ArgumentException("Player call total must be above 0.");

        return new RoundDetails(troefCard, hand, prevCallCount, prevCallTotal);
    }
}