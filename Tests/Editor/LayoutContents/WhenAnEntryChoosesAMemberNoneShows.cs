using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Menu.SharedTypes.Constants;
using RPGFramework.Menu.UI;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>A party menu entry choosing a member for Status, in a layout that shows no party.</summary>
    internal sealed class WhenAnEntryChoosesAMemberNoneShows
    {
        private NamesToCheck m_Names;
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            m_Names    = new NamesToCheck();
            m_Problems = m_Names.CheckEntries(MenuIds.PARTY, new MenuEntry { name = "StatusBtn", Opens = MenuIds.STATUS, ChoosesMember = true });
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
            StringAssert.Contains("the entry 'StatusBtn' chooses a party member, but the layout has no PartyMember to choose", m_Problems[0]);
        }
    }
}
