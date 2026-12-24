using Troef.Domain;

namespace Troef.Application;

public interface ICardFactory
{
    public Card CreateCard(int cardNumber, string cardSuit);
}