using System;
using NUnit.Framework;
using RPGFramework.Core.Databases;

namespace RPGFramework.Menu.Tests.Shops
{
    /// <summary>Wares of goods the game has no provider for, and of an item its provider does not hold.</summary>
    internal sealed class WhenAWareIsNotTheGames
    {
        private ShopToList m_Shop;

        [SetUp]
        public void SetUp()
        {
            m_Shop = new ShopToList(1, 1);

            m_Shop.List.AddWare(ShopToList.NOTHING, ShopToList.POTION, Array.Empty<string>());
            m_Shop.List.AddWare(GoodsSources.Items, ShopToList.NOTHING, Array.Empty<string>());
        }

        [TearDown]
        public void TearDown()
        {
            m_Shop.Destroy();
        }

        [Test]
        public void ThenItIsLeftOut()
        {
            Assert.That(m_Shop.Listed, Is.Empty);
        }
    }
}
