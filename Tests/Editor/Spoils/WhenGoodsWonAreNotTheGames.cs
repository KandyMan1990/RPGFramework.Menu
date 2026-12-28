using System.Text.RegularExpressions;
using NUnit.Framework;
using RPGFramework.Battle.SharedTypes;
using RPGFramework.Core.Shops;
using RPGFramework.Menu.Spoils;
using RPGFramework.Menu.Tests.Shops;
using UnityEngine;
using UnityEngine.TestTools;

namespace RPGFramework.Menu.Tests.Spoils
{
    /// <summary>A battle giving goods the game cannot: of a kind it has not, by a name it has not, or bought for a member.</summary>
    internal sealed class WhenGoodsWonAreNotTheGames
    {
        private const ulong ITEMS  = 1;
        private const ulong SPELLS = 2;
        private const ulong NOBODY = 3;
        private const ulong EMBER  = 20;
        private const ulong GONE   = 21;

        [Test]
        public void ThenAKindNobodyProvidesIsLeftOut()
        {
            LogAssert.Expect(LogType.Error, new Regex("no goods provider of the game's has that kind"));

            Assert.IsEmpty(Give(new SpoilsGoods(NOBODY, GONE, 1)));
        }

        [Test]
        public void ThenANameItsProviderLacksIsLeftOut()
        {
            LogAssert.Expect(LogType.Error, new Regex("their provider has none by that name"));

            Assert.IsEmpty(Give(new SpoilsGoods(ITEMS, GONE, 1)));
        }

        [Test]
        public void ThenOneBoughtForAMemberIsLeftOut()
        {
            LogAssert.Expect(LogType.Error, new Regex("there is nobody to ask who they are for"));

            Assert.IsEmpty(Give(new SpoilsGoods(SPELLS, EMBER, 1)));
        }

        private static SpoilsRow[] Give(SpoilsGoods won)
        {
            FakeGoodsProvider items  = new FakeGoodsProvider(ITEMS, GoodsPurchase.HowMany, 9);
            FakeGoodsProvider spells = new FakeGoodsProvider(SPELLS, GoodsPurchase.Member, 9);

            spells.Hold(EMBER, 0, 0);

            IGoodsProvider[] providers = { items, spells };

            return new GoodsWon(new[] { won }, providers).Give();
        }
    }
}
