# Troef

Console app that estimates the probability of each possible call in a round of Troef, based on your hand, the troef card and earlier calls.

It simulates 10,000 random deals per call, following the [rules](RULES.md). Opponents are assumed to always try to win tricks.

## Usage

```powershell
dotnet run --project src/Troef.Cli
```

Requires .NET 11. A game has 2–7 players and 7 rounds; round 1 deals 7 cards, one fewer each round.

Enter each card as its value (A, 2–10, J, Q, K) and suit letter (S, H, D, C), separated by spaces. Upper or lower case both work:

```
as 3h qd 5c
```

## Structure

- `Troef.Domain` – model, game rules and probability engine
- `Troef.Cli` – console app and input parsing
