using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Menu.Editor;
using RPGFramework.Menu.SubMenus.UI;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>The Equip menu's slots alone, with no command and no question.</summary>
    internal sealed class WhenAnEquipLayoutOffersNoRemoveAll
    {
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            m_Problems = new List<string>();

            MenuLayoutContentsCheck.CheckElements("Equip", typeof(EquipMenuUI), EquipLayout.SlotsAlone(), m_Problems);
        }

        [Test]
        public void ThenNoQuestionIsNeeded()
        {
            Assert.IsEmpty(m_Problems);
        }
    }
}
