using System.Collections.Generic;
using NUnit.Framework;

namespace RPGFramework.Menu.Tests.Layouts
{
    /// <summary>A game's Bestiary menu declared, no layout given, and opened by another module, as a field's script would.</summary>
    internal sealed class WhenAMenuIsOpenedElsewhere
    {
        private MenusToCheck m_Menus;
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            m_Menus    = new MenusToCheck();
            m_Problems = m_Menus.CheckLayoutsOpenedElsewhere(MenusToCheck.BESTIARY, new DeclaredMenu(MenusToCheck.BESTIARY, typeof(IBestiaryMenu)));
        }

        [TearDown]
        public void TearDown()
        {
            m_Menus.Destroy();
        }

        [Test]
        public void ThenItNeedsALayout()
        {
            Assert.AreEqual(1, m_Problems.Count);
            StringAssert.Contains("no layout for Bestiary (IBestiaryMenu)", m_Problems[0]);
        }
    }
}
