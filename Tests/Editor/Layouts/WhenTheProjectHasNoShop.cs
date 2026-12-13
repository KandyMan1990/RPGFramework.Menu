using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Menu.SharedTypes.Constants;

namespace RPGFramework.Menu.Tests.Layouts
{
    /// <summary>Neither the Shop menu's layout nor the shop slot given, in a project with no shop.</summary>
    internal sealed class WhenTheProjectHasNoShop
    {
        private MenusToCheck m_Menus;
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            m_Menus = new MenusToCheck();
            m_Menus.RemoveLayout(MenuIds.SHOP);
            m_Menus.RemoveShopSlot();

            m_Problems = m_Menus.CheckLayouts();
        }

        [TearDown]
        public void TearDown()
        {
            m_Menus.Destroy();
        }

        [Test]
        public void ThenNoShopLayoutIsNeeded()
        {
            Assert.That(m_Problems, Is.Empty);
        }
    }
}
