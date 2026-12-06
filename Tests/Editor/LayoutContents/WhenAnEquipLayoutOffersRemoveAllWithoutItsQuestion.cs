using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Menu.Editor;
using RPGFramework.Menu.SubMenus.UI;
using RPGFramework.Menu.UI;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>The Equip menu's slots with a Remove All entry, but no question to ask it with.</summary>
    internal sealed class WhenAnEquipLayoutOffersRemoveAllWithoutItsQuestion
    {
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            VisualElement layout = EquipLayout.SlotsAlone();

            layout.Add(new MenuEntry { Command = nameof(IEquipMenu.RemoveAll) });

            m_Problems = new List<string>();

            MenuLayoutContentsCheck.CheckElements("Equip", typeof(EquipMenuUI), layout, m_Problems);
        }

        [Test]
        public void ThenEachOfTheQuestionsElementsIsReported()
        {
            Assert.AreEqual(3, m_Problems.Count);
            StringAssert.Contains("QuestionPanel", m_Problems[0]);
            StringAssert.Contains("YesBtn", m_Problems[1]);
            StringAssert.Contains("NoBtn", m_Problems[2]);
        }
    }
}
