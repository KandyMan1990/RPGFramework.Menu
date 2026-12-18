using NUnit.Framework;

namespace RPGFramework.Menu.Tests.Codex
{
    /// <summary>A category of three entries listing every one in its place, only the second known.</summary>
    internal sealed class WhenOnlyOneEntryIsKnown
    {
        private CodexList m_List;

        [SetUp]
        public void SetUp()
        {
            m_List = new CodexList(3);
            m_List.List(new[] { false, true, false }, 3, true);
        }

        [Test]
        public void ThenTurningStaysOnIt()
        {
            Assert.AreEqual(1, m_List.Turn(1, 1));
            Assert.AreEqual(1, m_List.Turn(1, -1));
        }
    }
}
