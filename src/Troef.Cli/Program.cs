using System.Text;
using Troef.Cli;
using Troef.Domain;

Console.OutputEncoding = Encoding.UTF8; // Needed for the suit symbols.

Console.WriteLine("Welcome to the Troef probability engine!");
Console.WriteLine("Enter cards as a value and a suit letter, separated by spaces, e.g. ah 10s qd 5c");

var mainPlayerName = Ask("What is your name? ", input => input);

var gameDetails = Ask(
    $"How many players are there? (min: {GameDetails.MinPlayers}, max: {GameDetails.MaxPlayers}) ",
    input => GameDetails.Create(mainPlayerName, NumbersParser.ParseInt(input)));

var game = new Game(gameDetails);

while (!game.IsFinished)
{
    var troefCard = Ask($"For Round {game.CurrentRound}, what is the Troef card? ", CardDetailsParser.ParseCard);
    var hand = Ask($"For Round {game.CurrentRound}, what cards are in your hand? ", CardDetailsParser.ParseHand);
    Console.WriteLine($"You entered: {CardFormatter.FormatHand(hand)} (Troef card: {CardFormatter.FormatCard(troefCard)})");

    var prevCallCount = Ask($"For Round {game.CurrentRound}, how many players made a call before you? ", NumbersParser.ParseInt);
    var prevCallTotal = Ask($"For Round {game.CurrentRound}, what is the total call amount so far? ", NumbersParser.ParseInt);

    Prediction[] predictions;

    try
    {
        predictions = game.CalculateProbabilities(troefCard, hand, prevCallCount, prevCallTotal);
    }
    catch (ArgumentException exception)
    {
        Console.WriteLine($"{exception.Message} Please enter this round again.");
        continue;
    }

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

// Repeats the question until the input is valid.
T Ask<T>(string question, Func<string, T> parse)
{
    while (true)
    {
        Console.Write(question);
        var input = Console.ReadLine() ?? throw new EndOfStreamException("The input was closed.");

        if (string.IsNullOrWhiteSpace(input)) continue;

        try
        {
            return parse(input);
        }
        catch (ArgumentException exception)
        {
            Console.WriteLine(exception.Message);
        }
    }
}

#endregion
