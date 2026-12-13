using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Menu.Editor;
using RPGFramework.Menu.SharedTypes.Constants;
using RPGFramework.Menu.UI;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>The Item menu's layout holding one of the shopkeeper's lines.</summary>
    internal sealed class WhenAShopLineIsInAnotherMenu
    {
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            VisualElement layout = new VisualElement();

            layout.Add(new ShopLine());

            m_Problems = new List<string>();

            MenuLayoutContentsCheck.CheckShopLines("Item", MenuIds.ITEM, layout, m_Problems);
        }

        [Test]
        public void ThenItIsReported()
        {
            Assert.AreEqual(1, m_Problems.Count);
            StringAssert.Contains("Item: a ShopLine is in a layout other than the Shop menu's", m_Problems[0]);
        }
    }
}
