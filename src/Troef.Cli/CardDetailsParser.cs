using Troef.Domain;

namespace Troef.Cli;

public static class CardDetailsParser
{
    public static Hand ParseHand(string cardCodes) =>
        new([.. cardCodes.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(ParseCard)]);

    // The last character is the suit, everything before it is the value.
    public static Card ParseCard(string cardCode)
    {
        var code = cardCode.Trim();

        if (code.Length < 2 || ToCardNumber(code[..^1]) is not { } number || ToCardSuit(code[^1]) is not { } suit)
        {
            throw new ArgumentException($"'{code}' is not a card. Use a value (A, 2-10, J, Q, K) and a suit (S, H, D, C), e.g. 10h.");
        }

        return new Card(number, suit);
    }

    private static CardNumber? ToCardNumber(string value) => value.ToUpperInvariant() switch
    {
        "A" => CardNumber.Ace,
        "2" => CardNumber.Two,
        "3" => CardNumber.Three,
        "4" => CardNumber.Four,
        "5" => CardNumber.Five,
        "6" => CardNumber.Six,
        "7" => CardNumber.Seven,
        "8" => CardNumber.Eight,
        "9" => CardNumber.Nine,
        "10" => CardNumber.Ten,
        "J" => CardNumber.Jack,
        "Q" => CardNumber.Queen,
        "K" => CardNumber.King,
        _ => null
    };

    private static CardSuit? ToCardSuit(char suit) => char.ToUpperInvariant(suit) switch
    {
        'S' => CardSuit.Spades,
        'H' => CardSuit.Hearts,
        'D' => CardSuit.Diamonds,
        'C' => CardSuit.Clubs,
        _ => null
    };
}
