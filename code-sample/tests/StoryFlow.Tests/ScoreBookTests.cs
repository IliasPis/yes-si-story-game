using System;
using NUnit.Framework;
using StoryFlow.Exercises;

namespace StoryFlow.Tests
{
    public class ScoreBookTests
    {
        private ScoreBook _book = null!;

        [SetUp]
        public void Open_an_empty_book()
        {
            _book = new ScoreBook(mostStars: 3);
        }

        [Test]
        public void However_often_an_exercise_is_repeated_it_counts_once()
        {
            _book.Record("knots", 1);
            _book.Record("weather", 2);
            Assert.That(_book.Total, Is.EqualTo(3));

            _book.Record("knots", 3);
            _book.Record("knots", 2);
            Assert.That(_book.Total, Is.EqualTo(4));
        }

        [Test]
        public void An_exercise_without_stars_is_not_the_same_as_an_unfinished_one()
        {
            _book.Record("signals", 0);

            Assert.That(_book.StarsOf("signals"), Is.Zero);
            Assert.That(_book.StarsOf("compass"), Is.Null);
        }

        [TestCase(0, 7, 0)]
        [TestCase(2, 7, 0)]
        [TestCase(3, 7, 1)]
        [TestCase(5, 7, 2)]
        [TestCase(6, 7, 2)]
        [TestCase(7, 7, 3)]
        public void All_stars_need_all_answers(int right, int asked, int stars)
        {
            Assert.That(_book.StarsFor(right, asked), Is.EqualTo(stars));
        }

        [Test]
        public void Impossible_results_are_refused()
        {
            Assert.That(() => _book.Record("knots", 4), Throws.InstanceOf<ArgumentException>());
            Assert.That(() => _book.StarsFor(right: 8, asked: 7), Throws.InstanceOf<ArgumentException>());
            Assert.That(() => _book.StarsFor(right: 0, asked: 0), Throws.InstanceOf<ArgumentException>());
        }
    }
}
