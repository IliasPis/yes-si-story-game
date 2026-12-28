using StoryFlow.Stories;

namespace StoryFlow.Playing
{
    /// <summary>What the player chose, and where. The report at the end of a story is a list of these.</summary>
    public readonly struct Decision
    {
        public Decision(Scene scene, Choice choice)
        {
            Scene = scene;
            Choice = choice;
        }

        public Scene Scene { get; }

        public Choice Choice { get; }
    }
}
