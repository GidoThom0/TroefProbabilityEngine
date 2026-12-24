namespace TroefHand;

public static class CardDetailsParser
{
    // TODO: Improve errors
    private const string ErrorMessage = "Card details must be in the following format: E.g. Round 4 - '1: Spades; 3: hearts; 12: dIaMoNdS; 5: CLUBS'";

    public static (int, string)[] ParseMultipleCards(string cardDetailsString)
    {
        return 
        [
            .. cardDetailsString.Split(';').Select(ParseOneCard)
        ];
    }

    public static (int, string) ParseOneCard(string cardDetailString)
    {
        var splitDetails = cardDetailString.Split(":");
        if (splitDetails.Length != 2) throw new ArgumentException(ErrorMessage);

        return int.TryParse(splitDetails[0], out var number) ? (number, splitDetails[1].Trim()) : throw new ArgumentException(ErrorMessage);
    }
}