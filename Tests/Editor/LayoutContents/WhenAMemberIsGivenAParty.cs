using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Menu.SharedTypes.Constants;
using RPGFramework.Menu.UI;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>A member given the second party: in the party menu, and in party select, as a slot and as a place of the reserve.</summary>
    internal sealed class WhenAMemberIsGivenAParty
    {
        private NamesToCheck m_Names;

        [SetUp]
        public void SetUp()
        {
            m_Names = new NamesToCheck();
        }

        [TearDown]
        public void TearDown()
        {
            m_Names.Destroy();
        }

        [Test]
        public void ThenItIsReportedInTheOtherMenus()
        {
            List<string> problems = m_Names.CheckMembersIn(MenuIds.PARTY, new PartyMember { Party = 1 });

            Assert.That(problems, Has.Some.Contains("is given party 1"), string.Join("; ", problems));
        }

        [Test]
        public void ThenASlotOfPartySelectsIsNot()
        {
            List<string> problems = m_Names.CheckMembersIn(MenuIds.PARTY_SELECT, new PartyMember { Party = 1 });

            Assert.IsEmpty(problems, string.Join("; ", problems));
        }

        [Test]
        public void ThenAPlaceOfTheReserveIsReported()
        {
            List<string> problems = m_Names.CheckMembersIn(MenuIds.PARTY_SELECT, new PartyMember { Party = 1, Reserve = true });

            Assert.That(problems, Has.Some.Contains("is given party 1"), string.Join("; ", problems));
        }
    }
}
