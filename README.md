# YES-SI

**A story game about crowdfunding for a social business, built with Unity and C#.** The player develops an idea at home, learns about crowdfunding, plans the campaign at a marketing agency and finishes with a personal report. I designed and developed the game in five languages for Innovation Hive, as part of a European project for young people who want to start an initiative of their own.

<p align="center">
  <img src="docs/images/agency.webp" width="100%" alt="The player’s character and a consultant in a bright office, with the greeting “Hello! Welcome to DraftDreams Agency”">
</p>

**[Play the game on yessi-project.eu](https://yessi-project.eu/Yes-Si%20Game/index.html)**

[My contribution](#my-programming-contribution) · [Architecture](#architecture-from-decisions-to-a-report) · [Code sample in C#](#code-sample)

<table>
  <tr><th align="left" scope="row">Role</th><td>Game Developer, for Innovation Hive</td></tr>
  <tr><th align="left" scope="row">Period</th><td>October 2023 to May 2024</td></tr>
  <tr><th align="left" scope="row">Built with</th><td>Unity 2022.3, C#, WebGL</td></tr>
  <tr><th align="left" scope="row">Languages</th><td>Five</td></tr>
  <tr><th align="left" scope="row">Status</th><td>Completed, available in the browser</td></tr>
</table>

> [!NOTE]
> This repository is a case study with a separate [code sample in C#](code-sample). The source code of the game is not included, because the game was developed for Innovation Hive and the Unity project contains commercial packs that may not be passed on. The code in `code-sample` was written for this repository, is not part of the game and contains no code from it.

## The game

The player chooses a character and decides at home between a social business and a project for the community. The idea receives a name, a goal and a sector. Lessons, videos and exercises about crowdfunding and marketing follow, first at a tech event and then at a marketing agency.

The decisions about funding, platform and marketing concern the player’s own idea rather than a ready-made example. The last screen collects all of them in a report, which the player can save as a picture and use as a first draft of a real plan.

<p align="center">
  <img src="docs/images/vision.webp" width="49%" alt="The question “What is your vision?” with two answers: a social business or a project for the community">
  <img src="docs/images/report.webp" width="49%" alt="An open book with the player’s choices: project name, vision, sector, goal, platform, type of crowdfunding and marketing strategy, with a total of eight stars">
</p>

## My programming contribution

| Part of the game | What I developed | Technical implementation |
|---|---|---|
| Stages | The three stages: Home, Tech Event and Marketing Agency | The stages open in order and add their decisions and stars to the same store |
| Exercises | Matching, drag and drop, quizzes and the form in which the player describes the idea | The drag events of the Unity interface system, questions drawn at random from a copy of the list, and drop-down lists with a text field for “Other” |
| Dialogue | The dialogue that connects the stages into one story | The lines of each conversation are data in an asset, separate from the component that shows them, with one asset for each language |
| Report | The personal report, which the player can save as a picture | The decisions are stored on the device and collected at the end. The screen is converted to a picture and passed to the web page |
| Languages and browser | The game in five languages and the version for the browser | Advice selected by result and language, with English as the fallback, and a WebGL build |

The educational content belongs to the partners of YES-SI. Most of the interface graphics come from commercial packs.

## Architecture: from decisions to a report

```mermaid
flowchart LR
    home["Home<br>the idea"] --> tech["Tech Event<br>crowdfunding"] --> agency["Marketing Agency<br>the campaign"] --> report["Personal report"] --> picture["Picture"]
    home -.-> store[("Decisions<br>and stars")]
    tech -.-> store
    agency -.-> store
    store -.-> report
```

The stages open in order. Each one adds the decisions of the player and the stars of its exercises, and the report reads them at the end. Drop-down lists offer the usual goals and sectors, and the entry “Other” opens a text field, so the player is not limited to the ideas that the lists contain.

A result has a level, and each level has its own advice in every language. If the player changes the language, the game selects the text again. If a text is missing in a language, the English one appears.

## Exercises that can be repeated

<p align="center">
  <picture>
    <source media="(prefers-reduced-motion: reduce)" srcset="docs/images/matching.webp">
    <img src="docs/images/recording.webp" width="100%" alt="A matching exercise: seven terms are dragged one after the other to seven scenarios. Every right pair turns green, and the result is seven out of seven">
  </picture>
</p>
<p align="center"><sub>The matching exercise of the second stage</sub></p>

Every exercise gives up to three stars and can be repeated. Two rules keep the total correct:

1. **A new attempt replaces the previous one.** Before the exercise starts again, its old stars are subtracted from the total, so no exercise counts twice.
2. **No question appears twice in an attempt.** The quiz draws its questions at random from a copy of the list and removes each one that has been asked. A new attempt begins with a complete copy.

<p align="center">
  <img src="docs/images/scenario.webp" width="49%" alt="A marketing scenario with the correct answer in green and an explanation below">
  <img src="docs/images/stages.webp" width="49%" alt="Stage selection: Home is open, Tech event and Marketing agency are still locked">
</p>

## A report without an account

The report is created in the browser of the player. The game waits until the frame is complete, reads its own screen, converts it to a picture and passes it to the web page, which downloads it like any other file. No account and no server are involved.

## Code sample

[![Code sample](https://github.com/IliasPis/yes-si-story-game/actions/workflows/code-sample.yml/badge.svg)](https://github.com/IliasPis/yes-si-story-game/actions/workflows/code-sample.yml)

The folder [`code-sample`](code-sample) contains a small C# library for **a story that depends on the choices of the player**. It finds dead ends before a player does, saves a game so that it survives an update of the story, and counts the stars of repeated exercises correctly. It has 23 tests.

| Topic | Code | Tests |
|---|---|---|
| A check for dead ends, unreachable scenes and circles | [`StoryCheck`](code-sample/src/StoryFlow/Stories/StoryCheck.cs) | [`StoryCheckTests`](code-sample/tests/StoryFlow.Tests/StoryCheckTests.cs) |
| Decisions, the way back, saving and restoring | [`Playthrough`](code-sample/src/StoryFlow/Playing/Playthrough.cs) | [`PlaythroughTests`](code-sample/tests/StoryFlow.Tests/PlaythroughTests.cs) |
| Stars that stay correct after every repetition | [`ScoreBook`](code-sample/src/StoryFlow/Exercises/ScoreBook.cs) | [`ScoreBookTests`](code-sample/tests/StoryFlow.Tests/ScoreBookTests.cs) |
| A random order without repetitions | [`Deck`](code-sample/src/StoryFlow/Exercises/Deck.cs) | [`DeckTests`](code-sample/tests/StoryFlow.Tests/DeckTests.cs) |

```bash
cd code-sample
dotnet test
dotnet run --project demo
```

The [documentation of the sample](code-sample/README.md) explains the structure, the decisions and the limits.

## Credits and funding

- **Partner of the project:** [Innovation Hive](https://innovationhive.eu/)
- **Educational content:** the partners of [YES-SI](https://cesie.org/en/project/yessi/), which are Verein zur sozialen und beruflichen Integration (Germany), Innovation Hive and Stimmuli for Social Change (Greece), Asociación para el Estudio y Promoción del Bienestar Social (Spain), Social Enterprise International Tuatha (Ireland) and CESIE (Italy)
- **Interface graphics:** GUI Pro by Layer Lab
- **Localisation tool:** I2 Localization by Inter Illusion

YES-SI: Youth Empowerment for Social Inclusion, co-funded by the European Union (Erasmus+ 2021-1-DE04-KA220-YOU-000029144), CC BY-SA.

Funded by the European Union. Views and opinions expressed are however those of the author(s) only and do not necessarily reflect those of the European Union or the European Education and Culture Executive Agency (EACEA). Neither the European Union nor EACEA can be held responsible for them.

Text © 2026 Ilias Pisanos. The game, its content, its graphics and the logos belong to their respective owners. The code sample has [its own licence](code-sample/LICENSE).
