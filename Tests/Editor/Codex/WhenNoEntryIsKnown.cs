using NUnit.Framework;

namespace RPGFramework.Menu.Tests.Codex
{
    /// <summary>
    /// A category of two entries, neither known, listing only those known, after a longer category was listed: choosing
    /// it is refused.
    /// </summary>
    internal sealed class WhenNoEntryIsKnown
    {
        private CodexList m_List;

        [SetUp]
        public void SetUp()
        {
            m_List = new CodexList(3);
            m_List.List(new[] { true, true, true }, 3, false);
            m_List.List(new[] { false, false, true }, 2, false);
        }

        [Test]
        public void ThenNoRowIsListed()
        {
            Assert.AreEqual(0, m_List.Count);
        }

        [Test]
        public void ThenNoneIsFoundOfTheCategorysOwn()
        {
            Assert.AreEqual(0, m_List.Found);
            Assert.AreEqual(2, m_List.Total);
        }
    }
}
