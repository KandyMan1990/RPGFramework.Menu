using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Menu.Editor;
using RPGFramework.Menu.SubMenus.UI;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>An Item layout whose list a game named otherwise.</summary>
    internal sealed class WhenAnItemLayoutLacksItsList
    {
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            VisualElement layout = new VisualElement();

            layout.Add(new ScrollView { name = "Inventory" });
            layout.Add(new Label { name = "Page" });
            layout.Add(new Label { name = "Pages" });

            m_Problems = new List<string>();

            MenuLayoutContentsCheck.CheckElements("Item", typeof(ItemMenuUI), layout, m_Problems);
        }

        [Test]
        public void ThenTheListIsReported()
        {
            Assert.AreEqual(1, m_Problems.Count);
            StringAssert.Contains("Item: there is no ScrollView named Items, which ItemMenuUI finds by name", m_Problems[0]);
        }
    }
}
