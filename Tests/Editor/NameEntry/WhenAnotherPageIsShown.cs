using NUnit.Framework;

namespace RPGFramework.Menu.Tests.NameEntry
{
    /// <summary>A row and column kept from another page.</summary>
    internal sealed class WhenAnotherPageIsShown
    {
        private LetterGrid m_Grid;

        [SetUp]
        public void SetUp()
        {
            m_Grid = new LetterGrid("ABCD\nE");
        }

        [Test]
        public void ThenTheSamePlaceIsKept()
        {
            Assert.AreEqual(3, m_Grid.Nearest(0, 3));
        }

        [Test]
        public void ThenAGapIsTheNearestLetterOfItsRow()
        {
            Assert.AreEqual(4, m_Grid.Nearest(1, 3));
        }

        [Test]
        public void ThenARowItLacksIsItsLast()
        {
            Assert.AreEqual(4, m_Grid.Nearest(5, 0));
        }
    }
}
