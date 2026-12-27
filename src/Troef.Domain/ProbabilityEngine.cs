namespace Troef.Domain;

public class ProbabilityEngine
{
    private readonly int _playerCount;
    private readonly Random _random;
    private const int SimulationCount = 10_000;

    public ProbabilityEngine(int playerCount)
    {
        _playerCount = playerCount;
        _random = new Random();
    }

    // Each probability is the chance of making that call when playing for it, so they don't add up to 1.
    public Prediction[] CalculateProbabilities(RoundDetails roundDetails) // TODO: Improve so that opponents always try to match their calls
    {
        var unseenCards = GetUnseenCards(roundDetails);

        return
        [
            .. GetAllowedCalls(roundDetails)
                .Select(call => new Prediction(call, EstimateProbability(roundDetails, unseenCards, call)))
        ];
    }

    #region Helpers

    private static Card[] GetUnseenCards(RoundDetails roundDetails)
    {
        var unseenCards =
            from suit in Enum.GetValues<CardSuit>()
            from number in Enum.GetValues<CardNumber>()
            let card = new Card(number, suit)
            where card != roundDetails.TroefCard && !roundDetails.MainPlayerHand.Cards.Contains(card)
            select card;

        return [.. unseenCards];
    }

    private IEnumerable<int> GetAllowedCalls(RoundDetails roundDetails)
    {
        var trickCount = roundDetails.MainPlayerHand.Size;
        var calls = Enumerable.Range(0, trickCount + 1);
        var isLastCaller = roundDetails.CallCount == _playerCount - 1;

        // The last caller may not make the calls add up to the number of tricks.
        return isLastCaller
            ? calls.Where(call => roundDetails.CallTotal + call != trickCount)
            : calls;
    }

    private double EstimateProbability(RoundDetails roundDetails, Card[] unseenCards, int call)
    {
        var successCount = 0;

        for (var i = 0; i < SimulationCount; i++)
        {
            _random.Shuffle(unseenCards);
            var hands = Deal(roundDetails, unseenCards);

            if (PlayRound(roundDetails, hands, call) == call) successCount++;
        }

        return (double)successCount / SimulationCount;
    }

    // Hands are in calling order, so the main player sits at index CallCount.
    private List<Card>[] Deal(RoundDetails roundDetails, Card[] shuffledCards)
    {
        var handSize = roundDetails.MainPlayerHand.Size;
        var hands = new List<Card>[_playerCount];
        var dealtCount = 0;

        for (var player = 0; player < hands.Length; player++)
        {
            if (player == roundDetails.CallCount)
            {
                hands[player] = [.. roundDetails.MainPlayerHand.Cards];
                continue;
            }

            hands[player] = [.. shuffledCards.AsSpan(dealtCount, handSize)];
            dealtCount += handSize;
        }

        return hands;
    }

    // Returns the number of tricks the main player wins.
    private static int PlayRound(RoundDetails roundDetails, List<Card>[] hands, int call)
    {
        var mainPlayer = roundDetails.CallCount;
        var troef = roundDetails.TroefCard.Suit;
        var leader = 1; // The player after the first caller.
        var tricksWon = 0;

        for (var trick = 0; trick < roundDetails.MainPlayerHand.Size; trick++)
        {
            var winner = leader;
            var winningCard = ChooseLead(hands[leader], troef, WantsTrick(leader));
            var ledSuit = winningCard.Suit;
            hands[leader].Remove(winningCard);

            for (var offset = 1; offset < hands.Length; offset++)
            {
                var player = (leader + offset) % hands.Length;
                var card = ChooseFollow(hands[player], ledSuit, winningCard, troef, WantsTrick(player));
                hands[player].Remove(card);

                if (!Beats(card, winningCard, troef)) continue;

                winningCard = card;
                winner = player;
            }

            if (winner == mainPlayer) tricksWon++;
            leader = winner;
        }

        return tricksWon;

        // Opponents always try to win; the main player stops once the call is reached.
        bool WantsTrick(int player) => player != mainPlayer || tricksWon < call;
    }

    private static Card ChooseLead(List<Card> hand, CardSuit troef, bool wantsTrick) =>
        wantsTrick
            ? hand.MaxBy(card => card.Number)! // TODO: Improve this? It depends highly on how the players play.
            : hand.MinBy(card => GetStrength(card, troef))!;

    private static Card ChooseFollow(List<Card> hand, CardSuit ledSuit, Card winningCard, CardSuit troef, bool wantsTrick)
    {
        var sameSuit = hand.Where(card => card.Suit == ledSuit).ToList();
        var playable = sameSuit.Count > 0 ? sameSuit : hand;

        var winners = playable.Where(card => Beats(card, winningCard, troef));
        var losers = playable.Where(card => !Beats(card, winningCard, troef));

        // Win as cheaply as possible, or lose with the strongest card possible.
        return wantsTrick
            ? winners.MinBy(card => GetStrength(card, troef)) ?? losers.MinBy(card => GetStrength(card, troef))!
            : losers.MaxBy(card => GetStrength(card, troef)) ?? winners.MinBy(card => GetStrength(card, troef))!;
    }

    // The winning card is always the led suit or troef, so any other suit loses.
    private static bool Beats(Card card, Card winningCard, CardSuit troef) =>
        card.Suit == winningCard.Suit
            ? card.Number > winningCard.Number
            : card.Suit == troef;

    // Every troef outranks every other card.
    private static (bool IsTroef, CardNumber Number) GetStrength(Card card, CardSuit troef) =>
        (card.Suit == troef, card.Number);

    #endregion
}
