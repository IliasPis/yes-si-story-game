using System;
using System.Collections.Generic;
using System.Linq;

namespace StoryFlow.Stories
{
    /// <summary>The scenes of a story, found by their id. The first one is the beginning.</summary>
    public sealed class Story
    {
        private readonly Dictionary<string, Scene> _scenes;

        public Story(params Scene[] scenes)
        {
            if (scenes.Length == 0)
            {
                throw new ArgumentException("A story needs at least one scene.", nameof(scenes));
            }

            Start = scenes[0];
            _scenes = scenes.ToDictionary(scene => scene.Id);
        }

        public Scene Start { get; }

        public IReadOnlyCollection<Scene> Scenes => _scenes.Values;

        public Scene this[string id] => _scenes[id];

        public bool Contains(string id)
        {
            return _scenes.ContainsKey(id);
        }
    }
}
