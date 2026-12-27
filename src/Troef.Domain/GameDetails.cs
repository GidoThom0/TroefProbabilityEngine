namespace Troef.Domain;

public sealed record GameDetails
{
    public const int MinPlayers = 2;
    public const int MaxPlayers = 7;
    public const int MaxRounds = 7;

    private GameDetails(string mainPlayerName, int playerCount)
    {
        MainPlayerName = mainPlayerName;
        PlayerCount = playerCount;
    }
    
    public string MainPlayerName { get; }
    public int PlayerCount { get; }

    public static GameDetails Create(string mainPlayerName, int playerCount)
    {
        if (playerCount is < MinPlayers or > MaxPlayers) throw new ArgumentException($"Total number of players is not between {MinPlayers} and {MaxPlayers}.");

        return new GameDetails(mainPlayerName, playerCount);
    }

    // The first round deals the most cards, the last round deals one.
    public static int GetHandSize(int roundNumber) => MaxRounds + 1 - roundNumber;
}
