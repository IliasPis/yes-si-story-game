using System;
using System.Collections.Generic;
using System.Linq;

namespace StoryFlow.Exercises
{
    /// <summary>
    /// Draws cards at random without repeating one, and starts again with all of them after the last. The first card
    /// of a new round is never the last one of the round before.
    /// </summary>
    public sealed class Deck<T>
    {
        private readonly T[] _cards;
        private readonly Random _random;
        private int _left;

        public Deck(IEnumerable<T> cards, Random random)
        {
            // The copy protects the list of the caller, because the deck changes the order.
            _cards = cards.ToArray();
            _random = random;
            _left = _cards.Length;

            if (_cards.Length == 0)
            {
                throw new ArgumentException("A deck needs at least one card.", nameof(cards));
            }
        }

        public int Left => _left;

        public T Draw()
        {
            int first = 0;

            if (_left == 0)
            {
                _left = _cards.Length;

                // The last card of a round always ends up at the beginning of the array.
                first = _cards.Length > 1 ? 1 : 0;
            }

            // One step of the shuffle of Fisher and Yates: the drawn card changes places with the last remaining one.
            int drawn = _random.Next(first, _left);
            _left--;
            (_cards[drawn], _cards[_left]) = (_cards[_left], _cards[drawn]);
            return _cards[_left];
        }
    }
}
