using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Menu.Editor;
using RPGFramework.Menu.UI;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>A menu's layout holding a slot's name and a piece's name of its own, outside the Equip menu's slots.</summary>
    internal sealed class WhenAnEquipSlotElementIsOutsideItsSlot
    {
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            VisualElement layout = new VisualElement();

            layout.Add(new EquipSlotName());
            layout.Add(new EquipmentName());

            m_Problems = new List<string>();

            MenuLayoutContentsCheck.CheckEquipSlotElements("Equip", layout, m_Problems);
            MenuLayoutContentsCheck.CheckEquipmentElements("Equip", layout, m_Problems);
        }

        [Test]
        public void ThenTheSlotsNameIsReported()
        {
            Assert.AreEqual(2, m_Problems.Count);
            StringAssert.Contains("Equip: an equip slot element, EquipSlotName, is outside the equip slot's layout", m_Problems[0]);
        }

        [Test]
        public void ThenThePiecesNameIsReported()
        {
            Assert.AreEqual(2, m_Problems.Count);
            StringAssert.Contains("Equip: an equipment element, EquipmentName, is outside the equip slot's and the equipment slot's layouts", m_Problems[1]);
        }
    }
}
