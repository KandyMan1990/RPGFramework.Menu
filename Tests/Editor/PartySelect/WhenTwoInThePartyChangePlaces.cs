using NUnit.Framework;
using RPGFramework.Menu.Tests.Members;

namespace RPGFramework.Menu.Tests.PartySelect
{
    /// <summary>The leader and the third slot chosen in turn, and the party written.</summary>
    internal sealed class WhenTwoInThePartyChangePlaces
    {
        private FakeParty      m_Party;
        private PartySelection m_Selection;

        [SetUp]
        public void SetUp()
        {
            m_Party     = Selections.Party(new[] { 0, 1, 2 }, Selections.AllJoined());
            m_Selection = Selections.Make(m_Party);

            m_Selection.Choose(0);
            m_Selection.Choose(2);
            m_Selection.Write();
        }

        [Test]
        public void ThenThePartyIsReordered()
        {
            Assert.AreEqual(new[] { 2, 1, 0 }, m_Party.Slots);
        }

        [Test]
        public void ThenNothingIsPicked()
        {
            Assert.AreEqual(-1, m_Selection.Picked);
        }

    }
}
