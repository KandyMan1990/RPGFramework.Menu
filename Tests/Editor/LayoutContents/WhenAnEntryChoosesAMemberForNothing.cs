using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Menu.SharedTypes.Constants;
using RPGFramework.Menu.UI;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>A party menu entry choosing a member and opening no menu, beside the leader's slot.</summary>
    internal sealed class WhenAnEntryChoosesAMemberForNothing
    {
        private NamesToCheck m_Names;
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            m_Names    = new NamesToCheck();
            m_Problems = m_Names.CheckEntries(MenuIds.PARTY,
                                              new PartyMember { PartySlot = 0 },
                                              new MenuEntry { name = "StatusBtn", ChoosesMember = true });
        }

        [TearDown]
        public void TearDown()
        {
            m_Names.Destroy();
        }

        [Test]
        public void ThenTheEntryIsReported()
        {
            Assert.AreEqual(1, m_Problems.Count);
            StringAssert.Contains("the entry 'StatusBtn' chooses a party member but opens no menu", m_Problems[0]);
        }
    }
}
