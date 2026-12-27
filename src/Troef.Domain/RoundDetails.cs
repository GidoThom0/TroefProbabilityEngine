namespace Troef.Domain;

public sealed record RoundDetails
{

    private RoundDetails(Card troefCard, Hand mainPlayerHand, int callCount, int callTotal)
    {
        TroefCard = troefCard;
        MainPlayerHand = mainPlayerHand;
        CallCount = callCount;
        CallTotal = callTotal;
    }
    
    public Card TroefCard { get; }
    public Hand MainPlayerHand { get; }
    /// <summary>
    /// The number of calls made before the main player's turn.
    /// </summary>
    public int CallCount { get; }
    /// <summary>
    /// The total of the calls made before the main player's turn.
    /// </summary>
    public int CallTotal { get; }
    
    public static RoundDetails Create(GameDetails gameDetails, int roundNumber, Card troefCard, Hand mainPlayerHand, int callCount, int callTotal)
    {
        if (mainPlayerHand.Size != GameDetails.GetHandSize(roundNumber)) throw new ArgumentException("The number of cards doesn't line up with the round number.");

        if (mainPlayerHand.Cards.Distinct().Count() != mainPlayerHand.Size) throw new ArgumentException("The same card can't be in your hand more than once.");

        if (mainPlayerHand.Cards.Contains(troefCard)) throw new ArgumentException("The troef card can't be in your hand.");

        if (callCount < 0 || callCount >= gameDetails.PlayerCount) throw new ArgumentException($"Player call count must be above or equal to 0 and below the total player count ({callCount}).");

        if (callTotal < 0) throw new ArgumentException("Player call total must be above or equal to 0.");

        return new RoundDetails(troefCard, mainPlayerHand, callCount, callTotal);
    }
}
