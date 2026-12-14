using NUnit.Framework;
using RPGFramework.Menu.Tests.Members;

namespace RPGFramework.Menu.Tests.PartySelect
{
    /// <summary>The second slot, record 1, chosen, then the reserve's second place, record 4.</summary>
    internal sealed class WhenAPartyMemberChangesPlacesWithTheReserve
    {
        private FakeParty      m_Party;
        private PartySelection m_Selection;

        [SetUp]
        public void SetUp()
        {
            m_Party     = Selections.Party(new[] { 0, 1, 2 }, Selections.AllJoined());
            m_Selection = Selections.Make(m_Party);

            m_Selection.Choose(1);
            m_Selection.Choose(Selections.FIRST_RESERVE_PLACE + 1);
            m_Selection.Write();
        }

        [Test]
        public void ThenTheReserveMemberIsInTheParty()
        {
            Assert.AreEqual(new[] { 0, 4, 2 }, m_Party.Slots);
        }

        [Test]
        public void ThenThePartyMemberIsInTheReserve()
        {
            Assert.AreEqual(1, m_Selection.RecordAt(Selections.FIRST_RESERVE_PLACE + 1));
        }

    }
}
