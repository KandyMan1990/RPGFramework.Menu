using NUnit.Framework;
using RPGFramework.Menu.Tests.Members;

namespace RPGFramework.Menu.Tests.PartySelect
{
    /// <summary>The party of records 0 to 2 with no place for the reserve, as Order has it, the first in it locked.</summary>
    internal sealed class WhenOnlyThePartyIsShown
    {
        private FakeParty      m_Party;
        private PartySelection m_Selection;

        [SetUp]
        public void SetUp()
        {
            bool[] locked = { true, false, false, false, false, false };

            m_Party     = new FakeParty(new[] { 0, 1, 2 }, Selections.AllJoined(), locked);
            m_Selection = new PartySelection(m_Party, new FakeHitPoints(Selections.Standing), 0, 0);
        }

        [Test]
        public void ThenThePartysSlotsAreTheOnlyPlaces()
        {
            Assert.AreEqual(3, m_Selection.PlaceCount);
        }

        [Test]
        public void ThenEachChangeIsWrittenAsItIsMade()
        {
            m_Selection.Choose(0);
            m_Selection.Choose(2);
            m_Selection.Write();

            Assert.AreEqual(new[] { 2, 1, 0 }, m_Party.Slots);

            m_Selection.Choose(2);
            m_Selection.Choose(1);
            m_Selection.Write();

            Assert.AreEqual(new[] { 2, 0, 1 }, m_Party.Slots);
        }

        [Test]
        public void ThenAPickPutBackChangesNothing()
        {
            m_Selection.Choose(1);
            m_Selection.PutBack();
            m_Selection.Write();

            Assert.AreEqual(new[] { 0, 1, 2 }, m_Party.Slots);
        }
    }
}
