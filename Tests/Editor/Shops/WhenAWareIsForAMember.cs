using System;
using NUnit.Framework;
using RPGFramework.Core.Databases;

namespace RPGFramework.Menu.Tests.Shops
{
    /// <summary>A spell bought for a member, which only the second of the two has room for.</summary>
    internal sealed class WhenAWareIsForAMember
    {
        private ShopToList m_Shop;

        [SetUp]
        public void SetUp()
        {
            m_Shop = new ShopToList(0, 1);

            m_Shop.List.AddWare(GoodsSources.Spells, ShopToList.MEND, Array.Empty<string>());
        }

        [TearDown]
        public void TearDown()
        {
            m_Shop.Destroy();
        }

        [Test]
        public void ThenItIsOffered()
        {
            Assert.That(m_Shop.Rows[0].Offered, Is.True);
        }

        [Test]
        public void ThenItHasNoCount()
        {
            Assert.That(m_Shop.Rows[0].Count, Is.EqualTo(-1));
        }
    }
}
