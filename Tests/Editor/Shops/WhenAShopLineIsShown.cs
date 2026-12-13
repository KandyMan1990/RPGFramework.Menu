using NUnit.Framework;
using RPGFramework.Menu.UI;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Tests.Shops
{
    /// <summary>The shopkeeper's line for a ware the party cannot afford.</summary>
    internal sealed class WhenAShopLineIsShown
    {
        private ShopLine m_Line;

        [SetUp]
        public void SetUp()
        {
            m_Line = new ShopLine { Moment = ShopMoment.NotEnoughMoney };
        }

        [Test]
        public void ThenItsMomentShowsIt()
        {
            m_Line.Show(ShopMoment.NotEnoughMoney);

            Assert.That(m_Line.style.display.value, Is.EqualTo(DisplayStyle.Flex));
        }

        [Test]
        public void ThenAnotherMomentHidesIt()
        {
            m_Line.Show(ShopMoment.NoRoom);

            Assert.That(m_Line.style.display.value, Is.EqualTo(DisplayStyle.None));
        }
    }
}
