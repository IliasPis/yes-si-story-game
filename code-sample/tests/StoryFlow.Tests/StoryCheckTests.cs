using NUnit.Framework;
using StoryFlow.Stories;

namespace StoryFlow.Tests
{
    public class StoryCheckTests
    {
        [Test]
        public void The_story_of_the_lighthouse_has_no_problems()
        {
            Assert.That(StoryCheck.FindProblems(SampleStory.Lighthouse), Is.Empty);
        }

        [Test]
        public void A_choice_that_leads_nowhere_is_found()
        {
            var story = new Story(
                new Scene("start", "A path divides.", ("Left", "lake"), ("Right", "forest")),
                new Scene("lake", "The end."));

            Assert.That(StoryCheck.FindProblems(story), Is.EqualTo(new[]
            {
                "start: \"Right\" leads to the unknown scene forest",
            }));
        }

        [Test]
        public void A_scene_that_no_player_can_reach_is_found()
        {
            var story = new Story(
                new Scene("start", "A path leads to a lake.", ("Walk on", "lake")),
                new Scene("lake", "The end."),
                new Scene("island", "Nobody will ever read this.", ("Swim back", "lake")));

            Assert.That(StoryCheck.FindProblems(story), Is.EqualTo(new[] { "island: no choice leads to this scene" }));
        }

        [Test]
        public void A_circle_without_an_exit_is_found_and_one_with_an_exit_is_allowed()
        {
            var story = new Story(
                new Scene("start", "A door and a gate.", ("Door", "hall"), ("Gate", "garden")),
                new Scene("hall", "Two doors.", ("First", "stairs")),
                new Scene("stairs", "Up or down.", ("Down", "hall")),
                new Scene("garden", "A bench.", ("Wait", "garden"), ("Leave", "street")),
                new Scene("street", "The end."));

            Assert.That(StoryCheck.FindProblems(story), Is.EqualTo(new[]
            {
                "hall: there is no way from here to an ending",
                "stairs: there is no way from here to an ending",
            }));
        }
    }
}
