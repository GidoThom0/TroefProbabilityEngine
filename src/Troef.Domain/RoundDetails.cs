namespace Troef.Domain;

public sealed record RoundDetails(Card TroefCard, Hand MainPlayerHand, int CallCount, int CallTotal);