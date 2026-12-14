using NUnit.Framework;

namespace RPGFramework.Menu.Tests.PartySelect
{
    /// <summary>Records 0 to 2 in the party at 0 HP, the reserve standing.</summary>
    internal sealed class WhenEveryoneInThePartyIsKnockedOut
    {
        private PartySelection m_Selection;

        [SetUp]
        public void SetUp()
        {
            m_Selection = Selections.Make(Selections.Party(new[] { 0, 1, 2 }, Selections.AllJoined()), new[] { 0, 0, 0, 10, 10, 10 });
        }

        [Test]
        public void ThenLeavingIsRefused()
        {
            Assert.IsFalse(m_Selection.CanLeave(true));
        }

    }
}
