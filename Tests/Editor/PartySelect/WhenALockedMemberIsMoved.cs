using NUnit.Framework;
using RPGFramework.Menu.Tests.Members;

namespace RPGFramework.Menu.Tests.PartySelect
{
    /// <summary>The leader, record 0, and record 3, first in the reserve, locked.</summary>
    internal sealed class WhenALockedMemberIsMoved
    {
        private PartySelection m_Selection;

        [SetUp]
        public void SetUp()
        {
            bool[] locked = { true, false, false, true, false, false };

            m_Selection = Selections.Make(new FakeParty(new[] { 0, 1, 2 }, Selections.AllJoined(), locked));
        }

        [Test]
        public void ThenItIsRefusedInTheParty()
        {
            Assert.IsFalse(m_Selection.Choose(0));
            Assert.AreEqual(-1, m_Selection.Picked);
        }

        [Test]
        public void ThenItIsRefusedInTheReserve()
        {
            Assert.IsFalse(m_Selection.Choose(Selections.FIRST_RESERVE_PLACE));
        }

        [Test]
        public void ThenNobodyTakesTheirPlace()
        {
            m_Selection.Choose(1);

            Assert.IsFalse(m_Selection.Choose(0));
            Assert.AreEqual(0, m_Selection.RecordAt(0));
            Assert.AreEqual(1, m_Selection.Picked);
        }

    }
}
