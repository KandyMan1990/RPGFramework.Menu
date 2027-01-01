using NUnit.Framework;
using RPGFramework.Menu.Tests.Members;

namespace RPGFramework.Menu.Tests.PartySelect
{
    /// <summary>The first in the party, record 0, and record 3, first in the reserve, locked.</summary>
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
        public void ThenTheyChangePlacesWithinTheirParty()
        {
            m_Selection.Choose(0);

            Assert.IsTrue(m_Selection.Choose(2));
            Assert.AreEqual(2, m_Selection.RecordAt(0));
            Assert.AreEqual(0, m_Selection.RecordAt(2));
        }

        [Test]
        public void ThenTheyAreKeptInTheParty()
        {
            m_Selection.Choose(0);

            Assert.IsFalse(m_Selection.Choose(Selections.FIRST_RESERVE_PLACE + 1));
            Assert.AreEqual(0, m_Selection.RecordAt(0));
        }

        [Test]
        public void ThenTheyAreKeptOutOfIt()
        {
            m_Selection.Choose(Selections.FIRST_RESERVE_PLACE);

            Assert.IsFalse(m_Selection.Choose(1));
            Assert.AreEqual(1, m_Selection.RecordAt(1));
        }

        [Test]
        public void ThenNobodyTakesTheirPlace()
        {
            m_Selection.Choose(1);

            Assert.IsFalse(m_Selection.Choose(Selections.FIRST_RESERVE_PLACE));
            Assert.AreEqual(1, m_Selection.Picked);
        }
    }
}
