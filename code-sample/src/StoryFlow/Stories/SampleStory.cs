namespace StoryFlow.Stories
{
    /// <summary>A short story with three endings, for the tests and the demo.</summary>
    public static class SampleStory
    {
        public static Story Lighthouse { get; } = new Story(
            new Scene(
                "storm",
                "The lamp of the lighthouse has gone out, and a ship is on its way.",
                ("Climb up to the lamp", "lamp"),
                ("Call the harbour", "radio")),
            new Scene(
                "lamp",
                "The bulb is broken. A spare one is in the cellar, and a hand lamp hangs beside the stairs.",
                ("Fetch the spare bulb", "cellar"),
                ("Give signals with the hand lamp", "signals")),
            new Scene(
                "radio",
                "The harbour can hear you and asks how it can help.",
                ("Ask for the pilot boat", "pilot"),
                ("Climb up to the lamp", "lamp")),
            new Scene(
                "cellar",
                "The cellar is dark, but the bulb lies on the first shelf.",
                ("Change the bulb", "light"),
                ("Go back up", "lamp")),
            new Scene("light", "The lamp shines again, and the ship finds the harbour."),
            new Scene("signals", "The captain sees the signals and waits for the morning."),
            new Scene("pilot", "The pilot boat leads the ship safely into the harbour."));
    }
}
