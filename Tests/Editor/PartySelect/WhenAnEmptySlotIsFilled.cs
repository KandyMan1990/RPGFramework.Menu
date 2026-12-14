using NUnit.Framework;
using RPGFramework.Menu.Tests.Members;

namespace RPGFramework.Menu.Tests.PartySelect
{
    /// <summary>The empty third slot chosen, then the reserve's first place, record 2.</summary>
    internal sealed class WhenAnEmptySlotIsFilled
    {
        private FakeParty      m_Party;
        private PartySelection m_Selection;

        [SetUp]
        public void SetUp()
        {
            m_Party     = Selections.Party(new[] { 0, 1, -1 }, Selections.AllJoined());
            m_Selection = Selections.Make(m_Party);

            m_Selection.Choose(2);
            m_Selection.Choose(Selections.FIRST_RESERVE_PLACE);
            m_Selection.Write();
        }

        [Test]
        public void ThenTheReserveMemberJoinsTheParty()
        {
            Assert.AreEqual(new[] { 0, 1, 2 }, m_Party.Slots);
        }

        [Test]
        public void ThenTheirPlaceInTheReserveIsEmpty()
        {
            Assert.AreEqual(-1, m_Selection.RecordAt(Selections.FIRST_RESERVE_PLACE));
        }

    }
}
