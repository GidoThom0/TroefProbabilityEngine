namespace Troef.Cli;

public static class NumbersParser
{
    public static int ParseInt(string numOfPlayersString)
    {
        if (!int.TryParse(numOfPlayersString, out var numOfPlayers))
            throw new ArgumentException("Expected a whole number.");

        return numOfPlayers;
    }
}