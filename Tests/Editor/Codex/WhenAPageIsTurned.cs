using NUnit.Framework;

namespace RPGFramework.Menu.Tests.Codex
{
    /// <summary>A category of four entries listing every one in its place, the third not yet known.</summary>
    internal sealed class WhenAPageIsTurned
    {
        private CodexList m_List;

        [SetUp]
        public void SetUp()
        {
            m_List = new CodexList(4);
            m_List.List(new[] { true, true, false, true }, 4, true);
        }

        [Test]
        public void ThenTheNextListedEntryShows()
        {
            Assert.AreEqual(1, m_List.Turn(0, 1));
            Assert.AreEqual(0, m_List.Turn(1, -1));
        }

        [Test]
        public void ThenTheLastTurnsToTheFirst()
        {
            Assert.AreEqual(0, m_List.Turn(3, 1));
            Assert.AreEqual(3, m_List.Turn(0, -1));
        }

        [Test]
        public void ThenALockedEntryIsPassedOver()
        {
            Assert.AreEqual(3, m_List.Turn(1, 1));
            Assert.AreEqual(1, m_List.Turn(3, -1));
        }
    }
}
