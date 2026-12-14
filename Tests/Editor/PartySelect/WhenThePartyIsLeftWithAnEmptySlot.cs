using NUnit.Framework;
using RPGFramework.Menu.Tests.Members;

namespace RPGFramework.Menu.Tests.PartySelect
{
    /// <summary>The third slot empty: with records 3 to 5 in the reserve, with nobody, and with only a locked member there.</summary>
    internal sealed class WhenThePartyIsLeftWithAnEmptySlot
    {
        private PartySelection m_WithReserve;
        private PartySelection m_WithNobody;
        private PartySelection m_WithOnlyTheLocked;

        [SetUp]
        public void SetUp()
        {
            bool[] reserveJoined = { true, true, false, true, true, true };
            bool[] fewJoined     = { true, true, false, false, false, false };
            bool[] oneMore       = { true, true, false, true, false, false };
            bool[] locked        = { false, false, false, true, false, false };

            m_WithReserve       = Selections.Make(Selections.Party(new[] { 0, 1, -1 }, reserveJoined));
            m_WithNobody        = Selections.Make(Selections.Party(new[] { 0, 1, -1 }, fewJoined));
            m_WithOnlyTheLocked = Selections.Make(new FakeParty(new[] { 0, 1, -1 }, oneMore, locked));
        }

        [Test]
        public void ThenLeavingIsRefusedWhileTheReserveCouldFillIt()
        {
            Assert.IsFalse(m_WithReserve.CanLeave(false));
        }

        [Test]
        public void ThenLeavingIsAllowedWithNobodyToFillIt()
        {
            Assert.IsTrue(m_WithNobody.CanLeave(false));
        }

        [Test]
        public void ThenLeavingIsAllowedWhenOnlyALockedMemberCouldFillIt()
        {
            Assert.IsTrue(m_WithOnlyTheLocked.CanLeave(false));
        }

        [Test]
        public void ThenLeavingIsAllowedWhenAShortPartyIs()
        {
            Assert.IsTrue(m_WithReserve.CanLeave(true));
        }

    }
}
