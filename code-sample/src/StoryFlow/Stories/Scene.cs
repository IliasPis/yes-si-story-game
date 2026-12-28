using System.Collections.Generic;
using System.Linq;

namespace StoryFlow.Stories
{
    /// <summary>A scene of the story. A scene without choices is an ending.</summary>
    public sealed class Scene
    {
        public Scene(string id, string text, params (string Text, string Target)[] choices)
        {
            Id = id;
            Text = text;
            Choices = choices.Select(choice => new Choice(choice.Text, choice.Target)).ToArray();
        }

        public string Id { get; }

        public string Text { get; }

        public IReadOnlyList<Choice> Choices { get; }

        public bool IsEnding => Choices.Count == 0;
    }
}
