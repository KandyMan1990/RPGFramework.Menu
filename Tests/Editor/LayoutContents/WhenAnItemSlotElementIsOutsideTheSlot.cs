using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Menu.Editor;
using RPGFramework.Menu.UI;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>A menu's layout holding an item's count of its own, outside the item slot's layout.</summary>
    internal sealed class WhenAnItemSlotElementIsOutsideTheSlot
    {
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            VisualElement layout = new VisualElement();

            layout.Add(new ItemCount());

            m_Problems = new List<string>();

            MenuLayoutContentsCheck.CheckItemSlotElements("Item", layout, m_Problems);
        }

        [Test]
        public void ThenItIsReported()
        {
            Assert.AreEqual(1, m_Problems.Count);
            StringAssert.Contains("Item: an item slot element, ItemCount, is outside the item slot's layout", m_Problems[0]);
        }
    }
}
