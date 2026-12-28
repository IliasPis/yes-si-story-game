using System;
using System.Collections.Generic;
using System.Linq;

namespace StoryFlow.Exercises
{
    /// <summary>
    /// The stars of each exercise. A new attempt replaces the previous one. There is no running total that would have
    /// to be corrected after a repetition, because the total is always worked out from the entries.
    /// </summary>
    public sealed class ScoreBook
    {
        private readonly Dictionary<string, int> _stars = new Dictionary<string, int>();
        private readonly int _mostStars;

        public ScoreBook(int mostStars)
        {
            _mostStars = mostStars;
        }

        public int Total => _stars.Values.Sum();

        public void Record(string exercise, int stars)
        {
            if (stars < 0 || stars > _mostStars)
            {
                throw new ArgumentOutOfRangeException(nameof(stars));
            }

            _stars[exercise] = stars;
        }

        /// <returns>Null for an exercise that has not been finished yet, which is different from no stars.</returns>
        public int? StarsOf(string exercise)
        {
            return _stars.TryGetValue(exercise, out int stars) ? stars : null;
        }

        /// <summary>Turns a share of right answers into stars, for example 5 of 7 into two of three.</summary>
        public int StarsFor(int right, int asked)
        {
            if (asked < 1 || right < 0 || right > asked)
            {
                throw new ArgumentOutOfRangeException(nameof(right));
            }

            return right * _mostStars / asked;
        }
    }
}
