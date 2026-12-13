using System;
using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Memory;

namespace RPGFramework.Menu.Tests.Shops
{
    /// <summary>A sword, a potion and a spell, and a key sold only while the game can be saved, which it cannot.</summary>
    internal sealed class WhenAShopsWaresAreListed
    {
        private ShopToList m_Shop;

        [SetUp]
        public void SetUp()
        {
            m_Shop = new ShopToList(1, 1);

            m_Shop.List.AddWare(GoodsSources.Equipment, ShopToList.SWORD, Array.Empty<string>());
            m_Shop.List.AddWare(GoodsSources.Items, ShopToList.KEY, new[] { CoreVariables.SAVE_ENABLED });
            m_Shop.List.AddWare(GoodsSources.Items, ShopToList.POTION, Array.Empty<string>());
            m_Shop.List.AddWare(GoodsSources.Spells, ShopToList.MEND, Array.Empty<string>());
        }

        [TearDown]
        public void TearDown()
        {
            m_Shop.Destroy();
        }

        [Test]
        public void ThenAWareWhoseBoolsDoNotHoldIsLeftOut()
        {
            Assert.That(m_Shop.Listed, Has.None.EqualTo(ShopToList.KEY));
        }

        [Test]
        public void ThenTheyKeepTheirOrder()
        {
            Assert.That(m_Shop.Listed, Is.EqualTo(new[] { ShopToList.SWORD, ShopToList.POTION, ShopToList.MEND }));
        }

        [Test]
        public void ThenEachHasItsPrice()
        {
            Assert.That(m_Shop.Rows[0].Price, Is.EqualTo(400));
        }

        [Test]
        public void ThenEachTheyHaveRoomForIsOffered()
        {
            Assert.That(m_Shop.Rows[0].Offered, Is.True);
        }
    }
}
