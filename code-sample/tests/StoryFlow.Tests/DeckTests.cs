using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using StoryFlow.Exercises;

namespace StoryFlow.Tests
{
    public class DeckTests
    {
        [Test]
        public void No_card_appears_twice_in_a_round()
        {
            var deck = new Deck<int>(Enumerable.Range(1, 10), new Random(1));

            for (int round = 0; round < 100; round++)
            {
                Assert.That(Draw(deck, 10), Is.EquivalentTo(Enumerable.Range(1, 10)));
            }
        }

        [Test]
        public void A_new_round_never_begins_with_the_last_card_of_the_one_before()
        {
            var deck = new Deck<int>(new[] { 1, 2, 3 }, new Random(1));
            int previous = 0;

            for (int draw = 0; draw < 3000; draw++)
            {
                int card = deck.Draw();
                Assert.That(card, Is.Not.EqualTo(previous));
                previous = card;
            }
        }

        [Test]
        public void Every_order_has_the_same_chance()
        {
            const int Decks = 24_000;
            var random = new Random(7);
            var count = new Dictionary<string, int>();

            for (int number = 0; number < Decks; number++)
            {
                string order = string.Concat(Draw(new Deck<char>("ABCD", random), 4));
                count[order] = count.GetValueOrDefault(order) + 1;
            }

            // Four cards have 24 orders. A fair shuffle exceeds 49.7 only once in a thousand tests.
            double chiSquare = count.Values.Sum(value => Math.Pow(value - 1000, 2) / 1000);
            Assert.That(count, Has.Count.EqualTo(24));
            Assert.That(chiSquare, Is.LessThan(49.7));
        }

        [Test]
        public void The_list_of_the_caller_keeps_its_order()
        {
            int[] questions = { 1, 2, 3, 4, 5 };

            Draw(new Deck<int>(questions, new Random(1)), 5);

            Assert.That(questions, Is.EqualTo(new[] { 1, 2, 3, 4, 5 }));
        }

        [Test]
        public void One_card_can_be_drawn_again_and_no_card_is_refused()
        {
            Assert.That(Draw(new Deck<string>(new[] { "only" }, new Random(1)), 3), Is.All.EqualTo("only"));
            Assert.That(() => new Deck<string>(Array.Empty<string>(), new Random(1)), Throws.ArgumentException);
        }

        private static T[] Draw<T>(Deck<T> deck, int cards)
        {
            return Enumerable.Range(0, cards).Select(_ => deck.Draw()).ToArray();
        }
    }
}
