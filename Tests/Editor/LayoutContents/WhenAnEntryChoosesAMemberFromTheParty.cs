using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Menu.SharedTypes.Constants;
using RPGFramework.Menu.UI;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>The party menu's Status entry choosing a member, beside the leader's slot.</summary>
    internal sealed class WhenAnEntryChoosesAMemberFromTheParty
    {
        private NamesToCheck m_Names;
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            m_Names    = new NamesToCheck();
            m_Problems = m_Names.CheckEntries(MenuIds.PARTY,
                                              new PartyMember { PartySlot = 0 },
                                              new MenuEntry { Opens = MenuIds.STATUS, ChoosesMember = true });
        }

        [TearDown]
        public void TearDown()
        {
            m_Names.Destroy();
        }

        [Test]
        public void ThenNothingIsReported()
        {
            Assert.IsEmpty(m_Problems, string.Join("; ", m_Problems));
        }
    }
}
