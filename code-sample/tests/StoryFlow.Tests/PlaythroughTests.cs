using System;
using System.Linq;
using NUnit.Framework;
using StoryFlow.Playing;
using StoryFlow.Stories;

namespace StoryFlow.Tests
{
    public class PlaythroughTests
    {
        private static readonly Story Story = SampleStory.Lighthouse;

        [Test]
        public void The_choices_of_the_player_lead_to_an_ending_and_form_the_report()
        {
            Playthrough playthrough = Play(0, 0, 0);

            Assert.That(playthrough.Scene.Id, Is.EqualTo("light"));
            Assert.That(playthrough.Scene.IsEnding, Is.True);
            Assert.That(
                playthrough.Decisions.Select(decision => decision.Choice.Text),
                Is.EqualTo(new[] { "Climb up to the lamp", "Fetch the spare bulb", "Change the bulb" }));
        }

        [Test]
        public void Going_back_takes_the_decision_out_of_the_report()
        {
            Playthrough playthrough = Play(0, 1);

            Assert.That(playthrough.GoBack(), Is.True);
            Assert.That(playthrough.Scene.Id, Is.EqualTo("lamp"));
            Assert.That(playthrough.Decisions, Has.Count.EqualTo(1));

            Assert.That(playthrough.GoBack(), Is.True);
            Assert.That(playthrough.GoBack(), Is.False);
        }

        [Test]
        public void A_saved_game_continues_in_the_same_scene_with_the_same_decisions()
        {
            Playthrough before = Play(1, 1, 0);

            Playthrough after = Playthrough.Restore(Story, before.Save());

            Assert.That(after.Scene, Is.SameAs(before.Scene));
            Assert.That(after.Decisions, Is.EqualTo(before.Decisions));
        }

        [Test]
        public void After_an_update_of_the_story_the_player_keeps_what_still_exists()
        {
            // The new version has no cellar any more, and the order of the choices has changed.
            var update = new Story(
                new Scene("storm", "New text", ("Radio", "radio"), ("Lamp", "lamp")),
                new Scene("radio", "The end."),
                new Scene("lamp", "New text", ("Signals", "signals")),
                new Scene("signals", "The end."));

            Playthrough after = Playthrough.Restore(update, Play(0, 0, 0).Save());

            Assert.That(after.Scene.Id, Is.EqualTo("lamp"));
            Assert.That(after.Decisions, Has.Count.EqualTo(1));
        }

        [Test]
        public void A_choice_that_does_not_exist_is_refused()
        {
            Assert.That(() => Play(2), Throws.InstanceOf<ArgumentOutOfRangeException>());
            Assert.That(() => Play(0, 1, 0), Throws.InstanceOf<ArgumentOutOfRangeException>(), "The story is over");
        }

        private static Playthrough Play(params int[] choices)
        {
            var playthrough = new Playthrough(Story);

            foreach (int choice in choices)
            {
                playthrough.Choose(choice);
            }

            return playthrough;
        }
    }
}
