using NUnit.Framework;

namespace RPGFramework.Menu.Tests.PartySelect
{
    /// <summary>The leader moved to an empty place of the reserve, a short party allowed.</summary>
    internal sealed class WhenTheLeadersSlotIsEmpty
    {
        private PartySelection m_Selection;

        [SetUp]
        public void SetUp()
        {
            m_Selection = Selections.Make(Selections.Party(new[] { 0, 1, 2 }, new[] { true, true, true, false, false, false }));

            m_Selection.Choose(0);
            m_Selection.Choose(Selections.FIRST_RESERVE_PLACE);
        }

        [Test]
        public void ThenLeavingIsRefused()
        {
            Assert.IsFalse(m_Selection.CanLeave(true));
        }

    }
}
