using NUnit.Framework;

namespace RPGFramework.Menu.Tests.Codex
{
    /// <summary>A category of three entries, the first and the last known, listing every entry in its place.</summary>
    internal sealed class WhenACategoryShowsLocked
    {
        private CodexList m_List;

        [SetUp]
        public void SetUp()
        {
            m_List = new CodexList(3);
            m_List.List(new[] { true, false, true }, 3, true);
        }

        [Test]
        public void ThenEveryEntryHasARow()
        {
            Assert.AreEqual(3, m_List.Count);
        }

        [Test]
        public void ThenAnUnknownOneIsLocked()
        {
            Assert.IsFalse(m_List.IsLocked(0));
            Assert.IsTrue(m_List.IsLocked(1));
            Assert.IsFalse(m_List.IsLocked(2));
        }

        [Test]
        public void ThenItsNumberIsItsPlace()
        {
            Assert.AreEqual(2, m_List.NumberAt(1));
        }

        [Test]
        public void ThenFoundCountsOnlyTheKnown()
        {
            Assert.AreEqual(2, m_List.Found);
            Assert.AreEqual(3, m_List.Total);
        }
    }
}
