namespace Troef.Domain;

public sealed record Hand(Card[] Cards)
{
    public int Size => Cards.Length;
}