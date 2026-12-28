using System;
using System.Collections.Generic;
using System.Linq;

namespace StoryFlow.Stories
{
    /// <summary>
    /// Finds mistakes that a writer does not see in a long story: choices that lead nowhere, scenes that no player can
    /// reach and scenes from which no player can reach an ending. It runs in a test, for every version of the story.
    /// </summary>
    public static class StoryCheck
    {
        public static IReadOnlyList<string> FindProblems(Story story)
        {
            var problems = new List<string>();

            foreach (Scene scene in story.Scenes)
            {
                problems.AddRange(scene.Choices
                    .Where(choice => !story.Contains(choice.Target))
                    .Select(choice => $"{scene.Id}: \"{choice.Text}\" leads to the unknown scene {choice.Target}"));
            }

            HashSet<string> reachable = Spread(new[] { story.Start }, scene => NextScenes(story, scene));
            problems.AddRange(story.Scenes
                .Where(scene => !reachable.Contains(scene.Id))
                .Select(scene => $"{scene.Id}: no choice leads to this scene"));

            // The same search backwards, from all the endings at once.
            ILookup<string, Scene> previous = story.Scenes
                .SelectMany(scene => scene.Choices, (scene, choice) => (scene, choice.Target))
                .ToLookup(step => step.Target, step => step.scene);
            HashSet<string> canEnd = Spread(story.Scenes.Where(scene => scene.IsEnding), scene => previous[scene.Id]);
            problems.AddRange(story.Scenes
                .Where(scene => reachable.Contains(scene.Id) && !canEnd.Contains(scene.Id))
                .Select(scene => $"{scene.Id}: there is no way from here to an ending"));

            return problems;
        }

        private static IEnumerable<Scene> NextScenes(Story story, Scene scene)
        {
            return scene.Choices.Where(choice => story.Contains(choice.Target)).Select(choice => story[choice.Target]);
        }

        private static HashSet<string> Spread(IEnumerable<Scene> from, Func<Scene, IEnumerable<Scene>> neighbours)
        {
            var found = new HashSet<string>();
            var waiting = new Queue<Scene>(from);

            while (waiting.Count > 0)
            {
                Scene scene = waiting.Dequeue();

                if (!found.Add(scene.Id))
                {
                    continue;
                }

                foreach (Scene neighbour in neighbours(scene))
                {
                    waiting.Enqueue(neighbour);
                }
            }

            return found;
        }
    }
}
