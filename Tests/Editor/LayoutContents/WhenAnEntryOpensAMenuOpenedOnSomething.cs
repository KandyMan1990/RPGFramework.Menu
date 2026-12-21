using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Menu.SharedTypes.Constants;
using RPGFramework.Menu.UI;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>
    /// An entry of the party menu opening the Shop menu, which is opened on a shop an entry cannot give it: a script or a
    /// menu of the game's own opens it, setting the menu's argument first.
    /// </summary>
    internal sealed class WhenAnEntryOpensAMenuOpenedOnSomething
    {
        private NamesToCheck m_Names;
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            m_Names    = new NamesToCheck();
            m_Problems = m_Names.CheckEntries(MenuIds.PARTY, new MenuEntry { name = "ShopBtn", Opens = MenuIds.SHOP });
        }

        [TearDown]
        public void TearDown()
        {
            m_Names.Destroy();
        }

        [Test]
        public void ThenItIsReported()
        {
            Assert.AreEqual(1, m_Problems.Count);
            StringAssert.Contains("Party: the entry 'ShopBtn' opens 'Shop', which is opened on a shop, but an entry cannot give one: open it from a field's script with OPEN_MENU, or from a menu of your own, which sets IMenuArgsStore before it pushes it", m_Problems[0]);
        }
    }
}
