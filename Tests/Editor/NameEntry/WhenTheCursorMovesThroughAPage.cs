using NUnit.Framework;

namespace RPGFramework.Menu.Tests.NameEntry
{
    /// <summary>A page of three rows with a gap in the middle of the first and the second.</summary>
    internal sealed class WhenTheCursorMovesThroughAPage
    {
        private LetterGrid m_Grid;

        [SetUp]
        public void SetUp()
        {
            m_Grid = new LetterGrid("AB CD\nE   F\nGHIJK");
        }

        [Test]
        public void ThenAGapInTheRowIsPassedOver()
        {
            Assert.AreEqual(3, m_Grid.Step(1, 0, 1));
            Assert.AreEqual(1, m_Grid.Step(3, 0, -1));
        }

        [Test]
        public void ThenAGapInTheColumnIsPassedOver()
        {
            Assert.AreEqual(11, m_Grid.Step(1, 1, 0));
            Assert.AreEqual(1, m_Grid.Step(11, -1, 0));
        }

        [Test]
        public void ThenItStopsAtTheEdges()
        {
            Assert.AreEqual(-1, m_Grid.Step(0, 0, -1));
            Assert.AreEqual(-1, m_Grid.Step(4, 0, 1));
            Assert.AreEqual(-1, m_Grid.Step(0, -1, 0));
            Assert.AreEqual(-1, m_Grid.Step(10, 1, 0));
        }
    }
}
