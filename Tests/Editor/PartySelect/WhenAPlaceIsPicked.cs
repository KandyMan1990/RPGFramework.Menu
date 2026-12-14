using NUnit.Framework;

namespace RPGFramework.Menu.Tests.PartySelect
{
    /// <summary>The second slot picked.</summary>
    internal sealed class WhenAPlaceIsPicked
    {
        private PartySelection m_Selection;
        private bool           m_Picked;

        [SetUp]
        public void SetUp()
        {
            m_Selection = Selections.Make(Selections.Party(new[] { 0, 1, 2 }, Selections.AllJoined()));
            m_Picked    = m_Selection.Choose(1);
        }

        [Test]
        public void ThenItIsMarked()
        {
            Assert.IsTrue(m_Picked);
            Assert.AreEqual(1, m_Selection.Picked);
        }

        [Test]
        public void ThenNobodyMoves()
        {
            Assert.AreEqual(1, m_Selection.RecordAt(1));
        }
    }
}
