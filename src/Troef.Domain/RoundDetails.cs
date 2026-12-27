namespace Troef.Domain;

public sealed record RoundDetails(Card TroefCard, Hand MainPlayerHand, int CallCount, int CallTotal)
{
    public static RoundDetails Create(GameDetails gameDetails, int roundNumber, Card troefCard, Hand mainPlayerHand, int callCount, int callTotal)
    {
        if (mainPlayerHand.Size != GameDetails.GetHandSize(roundNumber)) throw new ArgumentException("The number of cards doesn't line up with the round number.");

        if (callCount < 0 || callCount >= gameDetails.PlayerCount) throw new ArgumentException($"Player call count must be above or equal to 0 and below the total player count ({callCount}).");

        if (callTotal < 0) throw new ArgumentException("Player call total must be above or equal to 0.");

        return new RoundDetails(troefCard, mainPlayerHand, callCount, callTotal);
    }
}
