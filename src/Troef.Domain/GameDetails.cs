namespace Troef.Domain;

public sealed record GameDetails(string MainPlayerName, int PlayerCount)
{
    public const int MaxRounds = 7;
}