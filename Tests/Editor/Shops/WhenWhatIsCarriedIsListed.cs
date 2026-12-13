using System;
using NUnit.Framework;

namespace RPGFramework.Menu.Tests.Shops
{
    /// <summary>The party carrying a spell to sell, a sword, a key no shop takes, a potion, and an item its database no longer holds.</summary>
    internal sealed class WhenWhatIsCarriedIsListed
    {
        private ShopToList m_Shop;

        [SetUp]
        public void SetUp()
        {
            m_Shop = new ShopToList(1, 1);

            m_Shop.Spells.Carry(ShopToList.MEND);
            m_Shop.Equipment.Carry(ShopToList.SWORD);
            m_Shop.Items.Carry(ShopToList.KEY);
            m_Shop.Items.Carry(ShopToList.NOTHING);
            m_Shop.Items.Carry(ShopToList.POTION);

            m_Shop.List.AddCarried();
        }

        [TearDown]
        public void TearDown()
        {
            m_Shop.Destroy();
        }

        [Test]
        public void ThenItemsComeBeforePieces()
        {
            Assert.That(Array.IndexOf(m_Shop.Listed, ShopToList.POTION), Is.LessThan(Array.IndexOf(m_Shop.Listed, ShopToList.SWORD)));
        }

        [Test]
        public void ThenAGamesOwnGoodsComeLast()
        {
            Assert.That(m_Shop.Listed[^1], Is.EqualTo(ShopToList.MEND));
        }

        [Test]
        public void ThenWhatNoShopTakesIsListed()
        {
            Assert.That(m_Shop.Listed, Has.Member(ShopToList.KEY));
        }

        [Test]
        public void ThenWhatNoShopTakesIsNotOffered()
        {
            Assert.That(m_Shop.Rows[Array.IndexOf(m_Shop.Listed, ShopToList.KEY)].Offered, Is.False);
        }

        [Test]
        public void ThenAnItemNoDatabaseHoldsIsLeftOut()
        {
            Assert.That(m_Shop.Listed, Has.None.EqualTo(ShopToList.NOTHING));
        }

        [Test]
        public void ThenEachHasItsSellPrice()
        {
            Assert.That(m_Shop.Rows[Array.IndexOf(m_Shop.Listed, ShopToList.POTION)].Price, Is.EqualTo(50));
        }
    }
}
