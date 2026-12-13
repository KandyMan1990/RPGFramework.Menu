using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Menu.SharedTypes.Constants;

namespace RPGFramework.Menu.Tests.Layouts
{
    /// <summary>The Shop menu's layout not given, in a project with a shop to open it on.</summary>
    internal sealed class WhenTheProjectHasAShop
    {
        private MenusToCheck m_Menus;
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            m_Menus = new MenusToCheck();
            m_Menus.RemoveLayout(MenuIds.SHOP);
            m_Menus.RemoveShopSlot();

            m_Problems = m_Menus.CheckLayoutsWithShops("GeneralStore");
        }

        [TearDown]
        public void TearDown()
        {
            m_Menus.Destroy();
        }

        [Test]
        public void ThenItsLayoutIsNeeded()
        {
            Assert.AreEqual(1, m_Problems.Count);
            StringAssert.Contains("no layout for Shop (IShopMenu)", m_Problems[0]);
        }
    }
}
