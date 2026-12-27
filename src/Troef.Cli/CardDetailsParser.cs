using Troef.Domain;

namespace Troef.Cli;

public static class CardDetailsParser
{
    // TODO: Improve errors
    private const string ErrorMessage = "Card details must be in the following format: E.g. Round 4 - '1: Spades; 3: hearts; 12: dIaMoNdS; 5: CLUBS'";

    public static Hand ParseHand(string cardDetailsString) =>
        new([.. cardDetailsString.Split(';').Select(ParseCard)]);

    public static Card ParseCard(string cardDetailString)
    {
        var splitDetails = cardDetailString.Split(":");
        if (splitDetails.Length != 2 || !int.TryParse(splitDetails[0], out var number)) throw new ArgumentException(ErrorMessage);

        return new Card(ToCardNumber(number), ToCardSuit(splitDetails[1].Trim()));
    }

    private static CardNumber ToCardNumber(int number) => number switch
    {
        1 => CardNumber.Ace,
        2 => CardNumber.Two,
        3 => CardNumber.Three,
        4 => CardNumber.Four,
        5 => CardNumber.Five,
        6 => CardNumber.Six,
        7 => CardNumber.Seven,
        8 => CardNumber.Eight,
        9 => CardNumber.Nine,
        10 => CardNumber.Ten,
        11 => CardNumber.Jack,
        12 => CardNumber.Queen,
        13 => CardNumber.King,
        _ => throw new ArgumentException("All card values must be between 1 and 13.")
    };

    private static CardSuit ToCardSuit(string suit) => suit.ToLowerInvariant() switch
    {
        "spades" => CardSuit.Spades,
        "hearts" => CardSuit.Hearts,
        "diamonds" => CardSuit.Diamonds,
        "clubs" => CardSuit.Clubs,
        _ => throw new ArgumentException("All card suits must be either Spades, Hearts, Diamonds or Clubs.")
    };
}
