using NUnit.Framework;

namespace RPGFramework.Menu.Tests.Codex
{
    /// <summary>A category of three entries, the first and the last known, listing only those known.</summary>
    internal sealed class WhenACategoryIsListed
    {
        private CodexList m_List;

        [SetUp]
        public void SetUp()
        {
            m_List = new CodexList(3);
            m_List.List(new[] { true, false, true }, 3, false);
        }

        [Test]
        public void ThenOnlyKnownEntriesAreShown()
        {
            Assert.AreEqual(2, m_List.Count);
            Assert.IsFalse(m_List.IsLocked(0));
            Assert.IsFalse(m_List.IsLocked(1));
        }

        [Test]
        public void ThenTheyKeepTheDatabasesOrder()
        {
            Assert.AreEqual(0, m_List.PlaceAt(0));
            Assert.AreEqual(2, m_List.PlaceAt(1));
        }

        [Test]
        public void ThenEachNumberIsItsPlaceInTheCategory()
        {
            Assert.AreEqual(1, m_List.NumberAt(0));
            Assert.AreEqual(3, m_List.NumberAt(1));
        }

        [Test]
        public void ThenFoundCountsThem()
        {
            Assert.AreEqual(2, m_List.Found);
            Assert.AreEqual(3, m_List.Total);
        }
    }
}
