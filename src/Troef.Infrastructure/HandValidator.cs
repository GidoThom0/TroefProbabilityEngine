using Troef.Domain;

namespace Troef.Infrastructure;

public static class HandValidator
{
    public static bool IsValid(int roundNumber, Hand hand)
    {
        return roundNumber + hand.Size == 8;
    }
}