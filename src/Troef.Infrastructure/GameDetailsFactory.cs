using Troef.Domain;

namespace Troef.Infrastructure;

public static class GameDetailsFactory
{
    public static GameDetails Create(string mainPlayerName, int playerCount)
    {
        if (playerCount is > 7 or < 2) throw new ArgumentException("Total number of players is not between 2 and 7.");

        return new GameDetails(mainPlayerName, playerCount);
    }
}