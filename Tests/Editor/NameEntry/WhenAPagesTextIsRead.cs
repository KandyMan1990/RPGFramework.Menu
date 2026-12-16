using NUnit.Framework;

namespace RPGFramework.Menu.Tests.NameEntry
{
    /// <summary>A page of two rows, the second shorter, with a gap in each.</summary>
    internal sealed class WhenAPagesTextIsRead
    {
        private LetterGrid m_Grid;

        [SetUp]
        public void SetUp()
        {
            m_Grid = new LetterGrid("AB ab\nC  c");
        }

        [Test]
        public void ThenEachLineIsARow()
        {
            Assert.AreEqual(2, m_Grid.Rows);
            Assert.AreEqual(5, m_Grid.Columns);
            Assert.AreEqual("C", m_Grid.LetterAt(5));
        }

        [Test]
        public void ThenASpaceIsAGap()
        {
            Assert.IsNull(m_Grid.LetterAt(2));
        }

        [Test]
        public void ThenAShortRowEndsInGaps()
        {
            Assert.AreEqual("c", m_Grid.LetterAt(8));
            Assert.IsNull(m_Grid.LetterAt(9));
        }
    }
}
