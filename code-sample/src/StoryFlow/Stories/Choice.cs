namespace StoryFlow.Stories
{
    /// <summary>One of the answers in a scene, and the id of the scene that follows.</summary>
    public sealed class Choice
    {
        public Choice(string text, string target)
        {
            Text = text;
            Target = target;
        }

        public string Text { get; }

        public string Target { get; }
    }
}
