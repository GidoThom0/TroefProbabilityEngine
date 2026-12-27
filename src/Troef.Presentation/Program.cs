using Troef.Domain;
using Troef.Infrastructure;
using TroefHand;

Console.WriteLine("Welcome to the Troef probability engine!");

// Get the main player name
var mainPlayerName = GetInfoFromUser("What is your name? ", "Main player name was not given.");

// Get the player names in order.
var playerCountString = GetInfoFromUser($"How many players are there? (min: {GameDetails.MinPlayers}, max: {GameDetails.MaxPlayers}) ", "Number of players were not given.");
var playerCount = NumbersParser.ParseInt(playerCountString);

// Collect game details.
var gameDetails = GameDetails.Create(mainPlayerName, playerCount);

var cardFactory = new CardFactory();
var handFactory = new HandFactory(cardFactory);

var probabilityEngine = new ProbabilityEngine(gameDetails.PlayerCount);

for (int currentRound = 1; currentRound <= GameDetails.MaxRounds; currentRound++) // TODO: Should this run logic not sit in a Domain file?
{
    // Troef card
    var troefCardDetailsString = GetInfoFromUser($"For Round {currentRound}, what is the Troef card? ", "Troef card was not given");
    var (number, suit) = CardDetailsParser.ParseOneCard(troefCardDetailsString);

    // Main player's hand
    var cardsDetailsString = GetInfoFromUser($"For Round {currentRound}, what are the values of the cards in your hand? ", "Card values were not given.");
    var cardsDetails = CardDetailsParser.ParseMultipleCards(cardsDetailsString);
    
    // Number of calls before main player
    var prevCallCountString = GetInfoFromUser($"For Round {currentRound}, how many players made a call before you? ", "Number of calls were not given.");
    var prevCallCount = NumbersParser.ParseInt(prevCallCountString);
    
    // Total of previous calls
    var prevCallTotalString = GetInfoFromUser($"For Round {currentRound}, what is the total call amount so far? ", "Total call amount were not given.");
    var prevCallTotal = NumbersParser.ParseInt(prevCallTotalString);

    var troefCard = cardFactory.CreateCard(number, suit);
    var hand = handFactory.CreateHand(cardsDetails);
    var roundDetails = RoundDetails.Create(gameDetails, currentRound, troefCard, hand, prevCallCount, prevCallTotal);

    // Calculate probabilities
    Console.WriteLine("Here are the probabilities for every call:");
    foreach (var prediction in probabilityEngine.CalculateProbabilities(roundDetails))
    {
        Console.WriteLine($"Call {prediction.Call}: {prediction.Probability:P1}");
    }
}

Console.WriteLine("Game has finished.");
return 0;

# region Helpers

string GetInfoFromUser(string userMessage, string errorMessage)
{
    Console.Write(userMessage);
    var input = Console.ReadLine();

    if (input is null || string.IsNullOrWhiteSpace(input))
    {
        throw new ArgumentException(errorMessage);
    }

    return input;
}
    
#endregion