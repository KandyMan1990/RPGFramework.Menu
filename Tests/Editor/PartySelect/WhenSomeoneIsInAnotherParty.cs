using NUnit.Framework;
using RPGFramework.Menu.Tests.Members;

namespace RPGFramework.Menu.Tests.PartySelect
{
    /// <summary>
    /// The party holding record 0 with everyone joined but record 5, and records 1 and 2 in a party waiting: the menus
    /// reach the party being played and whoever is in none.
    /// </summary>
    internal sealed class WhenSomeoneIsInAnotherParty
    {
        private static readonly bool[] m_Joined = { true, true, true, true, true, false };

        private FakeParty m_Party;

        [SetUp]
        public void SetUp()
        {
            m_Party = new FakeParty(new[] { 0, -1, -1 }, m_Joined, new bool[6], new[] { 1, 2, -1 });
        }

        [Test]
        public void ThenPartySelectLeavesThemOut()
        {
            PartySelection selection = Selections.Make(m_Party);

            Assert.AreEqual(3,  selection.RecordAt(Selections.FIRST_RESERVE_PLACE));
            Assert.AreEqual(4,  selection.RecordAt(Selections.FIRST_RESERVE_PLACE + 1));
            Assert.AreEqual(-1, selection.RecordAt(Selections.FIRST_RESERVE_PLACE + 2));
        }

        [Test]
        public void ThenAMenusMembersLeaveThemOut()
        {
            MemberOrder order = new MemberOrder(m_Party, true);

            Assert.AreEqual(3, order.Count);
            Assert.AreEqual(3, order.RecordAt(1));
            Assert.AreEqual(4, order.RecordAt(2));
        }

        [Test]
        public void ThenPartySelectIsNotOfferedForThemAlone()
        {
            FakeParty party = new FakeParty(new[] { 0, -1, -1 }, new[] { true, true, true, false, false, false }, new bool[6], new[] { 1, 2, -1 });

            Assert.IsFalse(PartySelection.IsOffered(party, new FakePartySelectPolicy(true)));
        }
    }
}
