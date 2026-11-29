using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Menu.SharedTypes.Constants;

namespace RPGFramework.Menu.Tests.Layouts
{
    /// <summary>Neither the Item menu's layout nor the item slot given, every other menu's layout given.</summary>
    internal sealed class WhenTheItemMenuHasNoLayout
    {
        private MenusToCheck m_Menus;
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            m_Menus = new MenusToCheck();
            m_Menus.RemoveLayout(MenuIds.ITEM);
            m_Menus.RemoveItemSlot();

            m_Problems = m_Menus.CheckLayouts();
        }

        [TearDown]
        public void TearDown()
        {
            m_Menus.Destroy();
        }

        [Test]
        public void ThenOnlyTheLayoutIsReported()
        {
            Assert.AreEqual(1, m_Problems.Count);
            StringAssert.Contains("has no layout for Item", m_Problems[0]);
        }
    }
}
