using System;
using NUnit.Framework;
using RPGFramework.Core.Databases;

namespace RPGFramework.Menu.Tests.Shops
{
    /// <summary>A spell both members know already.</summary>
    internal sealed class WhenNoMemberHasRoomForAWare
    {
        private ShopToList m_Shop;

        [SetUp]
        public void SetUp()
        {
            m_Shop = new ShopToList(0, 0);

            m_Shop.List.AddWare(GoodsSources.Spells, ShopToList.MEND, Array.Empty<string>());
        }

        [TearDown]
        public void TearDown()
        {
            m_Shop.Destroy();
        }

        [Test]
        public void ThenItIsNotOffered()
        {
            Assert.That(m_Shop.Rows[0].Offered, Is.False);
        }
    }
}
