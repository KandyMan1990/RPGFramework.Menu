using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Menu.SharedTypes.Constants;

namespace RPGFramework.Menu.Tests.Layouts
{
    /// <summary>The Save menu's layout not given, though no layout's entry opens it: the field opens it itself.</summary>
    internal sealed class WhenTheSaveMenuHasNoLayout
    {
        private MenusToCheck m_Menus;
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            m_Menus = new MenusToCheck();
            m_Menus.RemoveLayout(MenuIds.SAVE);

            m_Problems = m_Menus.CheckLayouts();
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
            StringAssert.Contains("has no layout for Save", m_Problems[0]);
        }
    }
}
