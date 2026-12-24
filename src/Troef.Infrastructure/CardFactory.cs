using Troef.Application;
using Troef.Domain;

namespace Troef.Infrastructure;

public class CardFactory : ICardFactory
{
    private readonly IReadOnlyDictionary<string, CardSuit> _cardSuitsDict;

    public CardFactory()
    {
        Dictionary<string, CardSuit> cardSuitsDict = new(StringComparer.OrdinalIgnoreCase)
        {
            { "Spades", CardSuit.Spades },
            { "Hearts", CardSuit.Hearts },
            { "Diamonds", CardSuit.Diamonds },
            { "Clubs", CardSuit.Clubs }
        };

        _cardSuitsDict = cardSuitsDict;
    }

    public Card CreateCard(int cardValue, string cardSuit)
    {
        if (!_cardSuitsDict.TryGetValue(cardSuit, out var suit))
        {
            throw new ArgumentException("All card suits must be either Spades, Hearts, Diamonds or Clubs."); // TODO
        }

        CardNumber number;
        
        switch (cardValue)
        {
            case 1:
                number = CardNumber.Ace;
                break;
            case 2:
                number = CardNumber.Two;
                break;
            case 3:
                number = CardNumber.Three;
                break;
            case 4:
                number = CardNumber.Four;
                break;
            case 5:
                number = CardNumber.Five;
                break;
            case 6:
                number = CardNumber.Six;
                break;
            case 7:
                number = CardNumber.Seven;
                break;
            case 8:
                number = CardNumber.Eight;
                break;
            case 9:
                number = CardNumber.Nine;
                break;
            case 10:
                number = CardNumber.Ten;
                break;
            case 11:
                number = CardNumber.Jack;
                break;
            case 12:
                number = CardNumber.Queen;
                break;
            case 13:
                number = CardNumber.King;
                break;

            default:
                throw new ArgumentException("All card values must be between 1 and 13."); // TODO
        }

        return new Card(number, suit);
    }
}