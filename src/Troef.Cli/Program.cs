using Troef.Cli;
using Troef.Domain;

Console.WriteLine("Welcome to the Troef probability engine!");

// Get the main player name
var mainPlayerName = GetInfoFromUser("What is your name? ", "Main player name was not given.");

// Get the player names in order.
var playerCountString = GetInfoFromUser($"How many players are there? (min: {GameDetails.MinPlayers}, max: {GameDetails.MaxPlayers}) ", "Number of players were not given.");
var playerCount = NumbersParser.ParseInt(playerCountString);

// Collect game details.
var gameDetails = GameDetails.Create(mainPlayerName, playerCount);

var game = new Game(gameDetails);

while (!game.IsFinished)
{
    // Troef card
    var troefCardDetailsString = GetInfoFromUser($"For Round {game.CurrentRound}, what is the Troef card? ", "Troef card was not given");
    var troefCard = CardDetailsParser.ParseCard(troefCardDetailsString);

    // Main player's hand
    var cardsDetailsString = GetInfoFromUser($"For Round {game.CurrentRound}, what are the values of the cards in your hand? ", "Card values were not given.");
    var hand = CardDetailsParser.ParseHand(cardsDetailsString);
    
    // Number of calls before main player
    var prevCallCountString = GetInfoFromUser($"For Round {game.CurrentRound}, how many players made a call before you? ", "Number of calls were not given.");
    var prevCallCount = NumbersParser.ParseInt(prevCallCountString);
    
    // Total of previous calls
    var prevCallTotalString = GetInfoFromUser($"For Round {game.CurrentRound}, what is the total call amount so far? ", "Total call amount were not given.");
    var prevCallTotal = NumbersParser.ParseInt(prevCallTotalString);

    // Calculate probabilities
    var predictions = game.CalculateProbabilities(troefCard, hand, prevCallCount, prevCallTotal);

    Console.WriteLine("Here are the probabilities for every call:");
    foreach (var prediction in predictions)
    {
        Console.WriteLine($"Call {prediction.Call}: {prediction.Probability:P1}");
    }

    game.StartNextRound();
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