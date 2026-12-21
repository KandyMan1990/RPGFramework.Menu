using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Menu.SharedTypes.Constants;

namespace RPGFramework.Menu.Tests.Layouts
{
    /// <summary>
    /// No layout given for the title, its Language menu, the party menu or name entry, and nothing else opening a menu.
    /// </summary>
    internal sealed class WhenTheFrameworkOpensMenusItself
    {
        private MenusToCheck m_Menus;
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            m_Menus = new MenusToCheck();
            m_Menus.RemoveLayout(MenuIds.BEGIN);
            m_Menus.RemoveLayout(MenuIds.LANGUAGE);
            m_Menus.RemoveLayout(MenuIds.PARTY);
            m_Menus.RemoveLayout(MenuIds.NAME_ENTRY);

            m_Problems = m_Menus.CheckLayouts();
        }

        [TearDown]
        public void TearDown()
        {
            m_Menus.Destroy();
        }

        [Test]
        public void ThenTheTitleItsLanguageAndThePartyMenuNeedLayouts()
        {
            Assert.AreEqual(3, m_Problems.Count);
            StringAssert.Contains("no layout for Begin", m_Problems[0]);
            StringAssert.Contains("no layout for Language", m_Problems[1]);
            StringAssert.Contains("no layout for Party", m_Problems[2]);
        }

        [Test]
        public void ThenNameEntryNeedsNoneWhileNothingOpensIt()
        {
            for (int i = 0; i < m_Problems.Count; i++)
            {
                StringAssert.DoesNotContain(MenuIds.NAME_ENTRY, m_Problems[i]);
            }
        }
    }
}
