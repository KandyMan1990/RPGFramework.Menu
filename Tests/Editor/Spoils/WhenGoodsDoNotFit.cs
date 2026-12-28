using NUnit.Framework;
using RPGFramework.Battle.SharedTypes;
using RPGFramework.Core.Shops;
using RPGFramework.Menu.Spoils;
using RPGFramework.Menu.Tests.Shops;

namespace RPGFramework.Menu.Tests.Spoils
{
    /// <summary>Three of one kind won, and one of another, by a party with room for two of anything.</summary>
    internal sealed class WhenGoodsDoNotFit
    {
        private const ulong ITEMS  = 1;
        private const ulong POTION = 10;
        private const ulong SALTS  = 11;

        private FakeGoodsProvider m_Items;
        private SpoilsRow[]       m_Rows;

        [SetUp]
        public void SetUp()
        {
            m_Items = new FakeGoodsProvider(ITEMS, GoodsPurchase.HowMany, 2);

            m_Items.Hold(POTION, 0, 0);
            m_Items.Hold(SALTS, 0, 0);

            SpoilsGoods[]    won       = { new SpoilsGoods(ITEMS, POTION, 3), new SpoilsGoods(ITEMS, SALTS, 1) };
            IGoodsProvider[] providers = { m_Items };

            m_Rows = new GoodsWon(won, providers).Give();
        }

        [Test]
        public void ThenAsManyAsFitAreGiven()
        {
            Assert.AreEqual(3, m_Items.Given);
        }

        [Test]
        public void ThenTheirRowSaysHowManyWereWonAndThatSomeAreLost()
        {
            Assert.AreEqual(POTION, m_Rows[0].Goods.Goods.Name);
            Assert.AreEqual(3, m_Rows[0].Goods.Count);
            Assert.IsFalse(m_Rows[0].AllFit);
        }

        [Test]
        public void ThenAnothersIsNotMarked()
        {
            Assert.AreEqual(SALTS, m_Rows[1].Goods.Goods.Name);
            Assert.IsTrue(m_Rows[1].AllFit);
        }
    }
}
