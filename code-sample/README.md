# Code sample: a story that depends on its player

A small C# library for a story with choices, with its tests and a demo. It checks a story for dead ends before a player finds them, keeps the decisions of the player, saves and restores a game and counts the stars of repeated exercises correctly.

> [!NOTE]
> This code was written for this repository in December 2026. It is not part of YES-SI and contains no code and no texts from the game. It is a general solution for problems that the game also has: decisions that lead to a report, exercises that can be repeated and questions in a random order.

## What it shows

| Topic | Code | Tests |
|---|---|---|
| A check for dead ends, unreachable scenes and circles without an exit | [`StoryCheck`](src/StoryFlow/Stories/StoryCheck.cs) | [`StoryCheckTests`](tests/StoryFlow.Tests/StoryCheckTests.cs) |
| Decisions, the way back, saving and restoring | [`Playthrough`](src/StoryFlow/Playing/Playthrough.cs) | [`PlaythroughTests`](tests/StoryFlow.Tests/PlaythroughTests.cs) |
| Stars that stay correct after every repetition | [`ScoreBook`](src/StoryFlow/Exercises/ScoreBook.cs) | [`ScoreBookTests`](tests/StoryFlow.Tests/ScoreBookTests.cs) |
| A random order without repetitions, checked statistically | [`Deck`](src/StoryFlow/Exercises/Deck.cs) | [`DeckTests`](tests/StoryFlow.Tests/DeckTests.cs) |

## How it works

The story of the demo has seven scenes and three endings:

```mermaid
flowchart LR
    storm(["storm"]) --> lamp
    storm --> radio
    radio --> pilot[["pilot"]]
    radio --> lamp
    lamp --> cellar
    lamp --> signals[["signals"]]
    cellar --> light[["light"]]
    cellar --> lamp
```

1. **The check searches in two directions.** From the beginning, it finds every scene that a player can reach. From the endings, it searches backwards and finds every scene that can still lead to one. A scene that is missing in one of the two results is a mistake of the author.
2. **Only the decisions are stored.** The current scene, the report and the saved game all follow from the list of decisions. They cannot contradict each other, and the way back only removes the last entry.
3. **The total is never stored.** `ScoreBook` keeps one result for each exercise. A new attempt replaces the old one, and the total is worked out when it is needed.
4. **The deck is shuffled while it is drawn.** Each draw is one step of the shuffle of Fisher and Yates. After the last card a new round begins, and it never starts with the card that was drawn just before.

## Decisions

- **A saved game survives an update.** It contains the names of the chosen scenes and not their positions in a list. If a new version no longer has one of them, the player continues from the last decision that still exists.
- **Randomness comes from outside.** The deck receives its random numbers through the constructor. A test can therefore repeat the same order, and a second test draws 24,000 decks to confirm that every order has the same chance.
- **Limits.** The check assumes that every choice is always available. A story with conditions, such as an object that the player must have found, would need a search that includes them.

## Run it

```bash
cd code-sample
dotnet test
dotnet run --project demo
```

You need the .NET SDK, version 10 or newer. The library has no dependencies and no reference to an engine. It targets .NET Standard 2.1 and C# 9, which are the versions that Unity 2022.3 supports.

<details>
<summary>Output of the demo</summary>

```text
1. A player on the way through the story
   The lamp of the lighthouse has gone out, and a ship is on its way.
      > Call the harbour
   The harbour can hear you and asks how it can help.
      > Climb up to the lamp
   The bulb is broken. A spare one is in the cellar, and a hand lamp hangs beside the stairs.
      > Fetch the spare bulb
   The cellar is dark, but the bulb lies on the first shelf.
      > Change the bulb
   The lamp shines again, and the ship finds the harbour.

2. The saved game, and the same game after an update without the cellar
   Saved: radio > lamp > cellar > light
   Restored in the scene "lamp" with 2 decisions

3. The check of a story with three mistakes
   garden: "Sit down" leads to the unknown scene bench
   roof: no choice leads to this scene
   hall: there is no way from here to an ending

4. An exercise that is repeated: two attempts of four questions from the same deck
   green, yellow, white, red   2 of 4 right, total 1 of 3 stars
   black, blue, red, yellow    4 of 4 right, total 3 of 3 stars
```

</details>
