using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Menu.SharedTypes.Constants;

namespace RPGFramework.Menu.Tests.Layouts
{
    /// <summary>A game's Bestiary menu declared and opened by an entry of the party menu's layout, its own never given.</summary>
    internal sealed class WhenADeclaredMenuHasNoLayout
    {
        private MenusToCheck m_Menus;
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            m_Menus = new MenusToCheck();
            m_Menus.SetLayout(MenuIds.PARTY, MenusToCheck.OpensBestiary);

            m_Problems = m_Menus.CheckLayouts(new DeclaredMenu(MenusToCheck.BESTIARY, typeof(IBestiaryMenu)));
        }

        [TearDown]
        public void TearDown()
        {
            m_Menus.Destroy();
        }

        [Test]
        public void ThenItIsReported()
        {
            Assert.AreEqual(1, m_Problems.Count);
            StringAssert.Contains("no layout for Bestiary (IBestiaryMenu)", m_Problems[0]);
        }
    }
}
