using System;
using System.Collections.Generic;
using System.Linq;
using StoryFlow.Stories;

namespace StoryFlow.Playing
{
    /// <summary>
    /// A player on the way through a story. The decisions are the only thing that is stored. The current scene, the
    /// report and the saved game all follow from them, so they can never contradict each other.
    /// </summary>
    public sealed class Playthrough
    {
        private readonly Story _story;
        private readonly List<Decision> _decisions = new List<Decision>();

        public Playthrough(Story story)
        {
            _story = story;
        }

        public IReadOnlyList<Decision> Decisions => _decisions;

        public Scene Scene => _decisions.Count == 0 ? _story.Start : _story[_decisions[^1].Choice.Target];

        /// <summary>
        /// Continues a saved game. If the story has changed since then, the player keeps every decision up to the
        /// first one that no longer exists, instead of losing the whole game.
        /// </summary>
        public static Playthrough Restore(Story story, IEnumerable<string> saved)
        {
            var playthrough = new Playthrough(story);

            foreach (string target in saved)
            {
                Choice? choice = playthrough.Scene.Choices.FirstOrDefault(candidate => candidate.Target == target);

                if (choice is null || !story.Contains(target))
                {
                    break;
                }

                playthrough._decisions.Add(new Decision(playthrough.Scene, choice));
            }

            return playthrough;
        }

        /// <summary>The scenes that the player has chosen, in order. This is all that a saved game needs.</summary>
        public IReadOnlyList<string> Save()
        {
            return _decisions.Select(decision => decision.Choice.Target).ToArray();
        }

        public void Choose(int number)
        {
            if (number < 0 || number >= Scene.Choices.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(number), $"The scene {Scene.Id} has no such choice.");
            }

            _decisions.Add(new Decision(Scene, Scene.Choices[number]));
        }

        /// <returns>False at the beginning of the story.</returns>
        public bool GoBack()
        {
            if (_decisions.Count == 0)
            {
                return false;
            }

            _decisions.RemoveAt(_decisions.Count - 1);
            return true;
        }
    }
}
