namespace Troef.Domain;

public sealed class Game
{
    private readonly GameDetails _gameDetails;
    private readonly ProbabilityEngine _probabilityEngine;

    public Game(GameDetails gameDetails)
    {
        _gameDetails = gameDetails;
        _probabilityEngine = new ProbabilityEngine(gameDetails.PlayerCount);
    }

    public int CurrentRound { get; private set; } = 1;
    public bool IsFinished => CurrentRound > GameDetails.MaxRounds;

    // Doesn't advance the round, so it can be called again with corrected input.
    public Prediction[] CalculateProbabilities(Card troefCard, Hand mainPlayerHand, int callCount, int callTotal)
    {
        ThrowIfFinished();

        var roundDetails = RoundDetails.Create(_gameDetails, CurrentRound, troefCard, mainPlayerHand, callCount, callTotal);

        return _probabilityEngine.CalculateProbabilities(roundDetails);
    }

    public void StartNextRound()
    {
        ThrowIfFinished();

        CurrentRound++;
    }

    private void ThrowIfFinished()
    {
        if (IsFinished) throw new InvalidOperationException("The game has already finished.");
    }
}
