using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Menu.Editor;
using RPGFramework.Menu.UI;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>A menu's layout holding a ware's price of its own, outside the shop slot's layout.</summary>
    internal sealed class WhenAShopSlotElementIsOutsideTheSlot
    {
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            VisualElement layout = new VisualElement();

            layout.Add(new ShopWarePrice());

            m_Problems = new List<string>();

            MenuLayoutContentsCheck.CheckShopSlotElements("Shop", layout, m_Problems);
        }

        [Test]
        public void ThenItIsReported()
        {
            Assert.AreEqual(1, m_Problems.Count);
            StringAssert.Contains("Shop: a shop slot element, ShopWarePrice, is outside the shop slot's layout", m_Problems[0]);
        }

        [Test]
        public void ThenOneInARowOfTheVictoryScreensIsNot()
        {
            VisualElement  layout   = new VisualElement();
            SpoilsGoodsRow row      = new SpoilsGoodsRow();
            List<string>   problems = new List<string>();

            row.Add(new ShopWareName());
            layout.Add(row);

            MenuLayoutContentsCheck.CheckShopSlotElements("Spoils", layout, problems);

            Assert.IsEmpty(problems);
        }
    }
}
