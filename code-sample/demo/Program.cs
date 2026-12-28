using System;
using System.Collections.Generic;
using System.Linq;
using StoryFlow.Exercises;
using StoryFlow.Playing;
using StoryFlow.Stories;

Story story = SampleStory.Lighthouse;

Console.WriteLine("1. A player on the way through the story");
var playthrough = new Playthrough(story);

foreach (int choice in new[] { 1, 1, 0, 0 })
{
    Console.WriteLine($"   {playthrough.Scene.Text}");
    Console.WriteLine($"      > {playthrough.Scene.Choices[choice].Text}");
    playthrough.Choose(choice);
}

Console.WriteLine($"   {playthrough.Scene.Text}");

Console.WriteLine();
Console.WriteLine("2. The saved game, and the same game after an update without the cellar");
IReadOnlyList<string> saved = playthrough.Save();
Console.WriteLine($"   Saved: {string.Join(" > ", saved)}");
var update = new Story(
    new Scene("storm", "Storm", ("Call the harbour", "radio")),
    new Scene("radio", "Radio", ("Climb up to the lamp", "lamp")),
    new Scene("lamp", "Lamp", ("Give signals with the hand lamp", "signals")),
    new Scene("signals", "The captain sees the signals."));
Playthrough restored = Playthrough.Restore(update, saved);
Console.WriteLine($"   Restored in the scene \"{restored.Scene.Id}\" with {restored.Decisions.Count} decisions");

Console.WriteLine();
Console.WriteLine("3. The check of a story with three mistakes");
var draft = new Story(
    new Scene("start", "A door and a gate.", ("Open the door", "hall"), ("Open the gate", "garden")),
    new Scene("hall", "A dark hall.", ("Look around", "hall")),
    new Scene("garden", "A quiet garden.", ("Sit down", "bench"), ("Leave", "street")),
    new Scene("street", "The end."),
    new Scene("roof", "A wide view.", ("Climb down", "street")));

foreach (string problem in StoryCheck.FindProblems(draft))
{
    Console.WriteLine($"   {problem}");
}

Console.WriteLine();
Console.WriteLine("4. An exercise that is repeated: two attempts of four questions from the same deck");
var book = new ScoreBook(mostStars: 3);
string[] colours = { "red", "green", "blue", "yellow", "white", "black" };
var deck = new Deck<string>(colours, new Random(3));

foreach (int right in new[] { 2, 4 })
{
    string[] questions = Enumerable.Range(0, 4).Select(_ => deck.Draw()).ToArray();
    book.Record("signal colours", book.StarsFor(right, questions.Length));
    Console.WriteLine($"   {string.Join(", ", questions),-27} {right} of 4 right, total {book.Total} of 3 stars");
}
