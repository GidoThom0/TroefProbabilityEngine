namespace Troef.Domain;

public sealed record GameDetails(string MainPlayerName, int PlayerCount)
{
    public const int MinPlayers = 2;
    public const int MaxPlayers = 7;
    public const int MaxRounds = 7;

    public static GameDetails Create(string mainPlayerName, int playerCount)
    {
        if (playerCount is < MinPlayers or > MaxPlayers) throw new ArgumentException($"Total number of players is not between {MinPlayers} and {MaxPlayers}.");

        return new GameDetails(mainPlayerName, playerCount);
    }

    // The first round deals the most cards, the last round deals one.
    public static int GetHandSize(int roundNumber) => MaxRounds + 1 - roundNumber;
}
