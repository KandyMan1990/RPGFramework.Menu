using NUnit.Framework;
using RPGFramework.Menu.Tests.Members;

namespace RPGFramework.Menu.Tests.PartySelect
{
    /// <summary>
    /// Party select for two parties of three: records 0 and 1 in the first, 2 in the second, 3 and 4 in the reserve and 5 in a
    /// third party, which is not shown.
    /// </summary>
    internal sealed class WhenSeveralPartiesAreShown
    {
        private const int SECOND_PARTY = 3;
        private const int RESERVE      = 6;

        private FakeParty      m_Party;
        private int[]          m_Second;
        private PartySelection m_Selection;

        [SetUp]
        public void SetUp()
        {
            m_Second    = new[] { 2, -1, -1 };
            m_Party     = new FakeParty(new[] { 0, 1, -1 }, Selections.AllJoined(), new[] { true, false, false, false, false, false }, m_Second, new[] { 5, -1, -1 });
            m_Selection = Selections.Make(m_Party, Selections.Standing, 2);
        }

        [Test]
        public void ThenEachPartysSlotsComeInTurnAndTheReserveLast()
        {
            Assert.AreEqual(0, m_Selection.RecordAt(0));
            Assert.AreEqual(1, m_Selection.RecordAt(1));
            Assert.AreEqual(2, m_Selection.RecordAt(SECOND_PARTY));
            Assert.AreEqual(3, m_Selection.RecordAt(RESERVE));
            Assert.AreEqual(4, m_Selection.RecordAt(RESERVE + 1));
        }

        [Test]
        public void ThenSomeoneInAPartyNotShownIsNowhere()
        {
            Assert.AreEqual(-1, m_Selection.RecordAt(RESERVE + 2));
        }

        [Test]
        public void ThenTwoOfDifferentPartiesChangePlaces()
        {
            m_Selection.Choose(1);
            m_Selection.Choose(SECOND_PARTY);
            m_Selection.Write();

            Assert.AreEqual(2, m_Party.Slots[1]);
            Assert.AreEqual(1, m_Second[0]);
        }

        [Test]
        public void ThenALockedMemberStaysInTheirParty()
        {
            m_Selection.Choose(SECOND_PARTY);

            Assert.IsFalse(m_Selection.Choose(0));
        }

        [Test]
        public void ThenALockedMemberChangesPlacesInTheirParty()
        {
            m_Selection.Choose(0);

            Assert.IsTrue(m_Selection.Choose(1));
        }

        [Test]
        public void ThenLeavingIsRefusedWhileOneHasNoLeader()
        {
            m_Selection.Choose(SECOND_PARTY);
            m_Selection.Choose(2);

            Assert.IsFalse(m_Selection.CanLeave(true));
        }

        [Test]
        public void ThenLeavingIsRefusedWhileNobodyInOneStands()
        {
            PartySelection selection = Selections.Make(m_Party, new[] { 10, 10, 0, 10, 10, 10 }, 2);

            Assert.IsFalse(selection.CanLeave(true));

            selection.Choose(SECOND_PARTY + 1);
            selection.Choose(RESERVE);

            Assert.IsTrue(selection.CanLeave(true));
        }

        [Test]
        public void ThenLeavingIsRefusedWhileTheReserveCouldFillEither()
        {
            Assert.IsFalse(m_Selection.CanLeave(false));
            Assert.IsTrue(m_Selection.CanLeave(true));

            m_Selection.Choose(2);
            m_Selection.Choose(RESERVE);

            Assert.IsFalse(m_Selection.CanLeave(false));

            m_Selection.Choose(SECOND_PARTY + 1);
            m_Selection.Choose(RESERVE + 1);

            Assert.IsTrue(m_Selection.CanLeave(false));
        }
    }
}
