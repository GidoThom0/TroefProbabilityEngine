# Probability engine

`ProbabilityEngine` estimates how likely you are to make each call you could choose in a round. There are too many possible deals to check them all, so it plays 10,000 random ones per call and counts how often the call is made (a Monte Carlo simulation).

`Call 2: 37.5%` means that when you played for 2 tricks, you won exactly 2 in 3,750 of the 10,000 deals.

## Input

- The number of players
- The troef card
- Your hand
- How many players called before you, which also gives your seat
- The total of those calls

## Steps

1. **Find the unseen cards:** the full deck minus your hand and the troef card.
2. **List the allowed calls:** 0 up to your hand size. If you call last, the call that would make the total equal the number of tricks is left out.
3. **Simulate each call 10,000 times:**
   1. Shuffle the unseen cards and deal the other players' hands.
   2. Play every trick by the [rules](RULES.md).
   3. Count a success if you won exactly the number you called.
4. **Return the probability:** successes ÷ 10,000.

## How players choose cards

You try to win tricks until you reach your call, then try to lose the rest. Opponents always try to win.

| Situation            | Trying to win                                  | Trying to lose                                            |
|----------------------|------------------------------------------------|-----------------------------------------------------------|
| Leading              | Highest number, in any suit                    | Weakest card                                              |
| Following            | Weakest card that wins, otherwise weakest card | Strongest card that loses, otherwise weakest card         |

Any troef counts as stronger than any other card. Players always follow suit if they can.

## Reading the results

- The probabilities don't add up to 100%, because you play differently for each call.
- Results vary slightly between runs, usually by less than 1 percentage point.

## Limitations

- Opponents don't try to match their own calls yet.
- Earlier calls aren't used to guess what the other players hold.
- Players only look at the current trick. They don't plan ahead or remember played cards.
