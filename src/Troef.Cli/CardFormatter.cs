using Troef.Domain;

namespace Troef.Cli;

public static class CardFormatter
{
    public static string FormatHand(Hand hand) => string.Join(' ', hand.Cards.Select(FormatCard));

    public static string FormatCard(Card card) => $"{FormatNumber(card.Number)}{FormatSuit(card.Suit)}";

    private static string FormatNumber(CardNumber number) => number switch
    {
        CardNumber.Ace => "A",
        CardNumber.Jack => "J",
        CardNumber.Queen => "Q",
        CardNumber.King => "K",
        _ => $"{(int)number + 2}" // The enum starts at Two = 0.
    };

    private static char FormatSuit(CardSuit suit) => suit switch
    {
        CardSuit.Spades => '♠',
        CardSuit.Hearts => '♥',
        CardSuit.Diamonds => '♦',
        CardSuit.Clubs => '♣',
        _ => throw new ArgumentOutOfRangeException(nameof(suit))
    };
}
