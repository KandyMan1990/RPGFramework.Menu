using NUnit.Framework;

namespace RPGFramework.Menu.Tests.PartySelect
{
    /// <summary>Records 1 and 2 in the party at 0 HP, the leader standing.</summary>
    internal sealed class WhenSomeInThePartyAreKnockedOut
    {
        private PartySelection m_Selection;

        [SetUp]
        public void SetUp()
        {
            m_Selection = Selections.Make(Selections.Party(new[] { 0, 1, 2 }, Selections.AllJoined()), new[] { 10, 0, 0, 10, 10, 10 });
        }

        [Test]
        public void ThenLeavingIsAllowed()
        {
            Assert.IsTrue(m_Selection.CanLeave(false));
        }

    }
}
