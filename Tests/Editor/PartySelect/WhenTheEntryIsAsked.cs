using NUnit.Framework;
using RPGFramework.Menu.Tests.Members;

namespace RPGFramework.Menu.Tests.PartySelect
{
    /// <summary>The party menu asking whether to offer party select.</summary>
    internal sealed class WhenTheEntryIsAsked
    {
        private FakeParty m_TwoJoined;
        private FakeParty m_OneJoined;

        [SetUp]
        public void SetUp()
        {
            m_TwoJoined = Selections.Party(new[] { 0, -1, -1 }, new[] { true, false, false, true, false, false });
            m_OneJoined = Selections.Party(new[] { 0, -1, -1 }, new[] { true, false, false, false, false, false });
        }

        [Test]
        public void ThenItIsOfferedWithTwoJoined()
        {
            Assert.IsTrue(PartySelection.IsOffered(m_TwoJoined, new FakePartySelectPolicy(true)));
        }

        [Test]
        public void ThenItIsGreyedWithOneJoined()
        {
            Assert.IsFalse(PartySelection.IsOffered(m_OneJoined, new FakePartySelectPolicy(true)));
        }

        [Test]
        public void ThenItIsGreyedWhenNotAllowed()
        {
            Assert.IsFalse(PartySelection.IsOffered(m_TwoJoined, new FakePartySelectPolicy(false)));
        }

    }
}
