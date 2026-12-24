# Troef

Console app that estimates the probability of each possible call in a round of Troef, based on your hand, the troef card and earlier calls.

It simulates 10,000 random deals per call, following the [rules](RULES.md). Opponents are assumed to always try to win tricks.

## Usage

```powershell
dotnet run --project src/Troef.Presentation
```

Requires .NET 11. A game has 2–7 players and 7 rounds; round 1 deals 7 cards, one fewer each round.

Enter cards as `<value>: <suit>`, separated by `;` (Ace = 1, Jack = 11, Queen = 12, King = 13):

```
1: Spades; 3: hearts; 12: Diamonds; 5: Clubs
```

## Structure

- `Troef.Domain` – model and probability engine
- `Troef.Application` – interfaces
- `Troef.Infrastructure` – factories and validation
- `Troef.Presentation` – console entry point and parsers
- `Troef.Shared` – shared types
