using System.Collections.Generic;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Memory;
using RPGFramework.Core.Shops;
using RPGFramework.Menu.Tests.Entries;
using UnityEngine;

namespace RPGFramework.Menu.Tests.Shops
{
    /// <summary>
    /// A shop's list over the items, the equipment and a game's own spells: the spells each bought for a member, of two in
    /// the party, and everything else for no one. Core's own <c>SaveEnabled</c> is false until a test sets it.
    /// </summary>
    internal sealed class ShopToList
    {
        internal const ulong POTION = 1;
        internal const ulong KEY    = 2;
        internal const ulong SWORD  = 3;
        internal const ulong MEND   = 4;

        /// <summary>A name no goods here have.</summary>
        internal const ulong NOTHING = 99;

        private const ulong SHOP = 100;

        private static int[] Party => new[] { 0, 1 };

        private readonly VariableMapAsset  m_Map;
        private readonly FakeGoodsProvider m_Items;
        private readonly FakeGoodsProvider m_Equipment;
        private readonly FakeGoodsProvider m_Spells;
        private readonly ShopList          m_List;

        /// <param name="spellRoom">How many of a spell each of the two members has room for.</param>
        internal ShopToList(params int[] spellRoom)
        {
            m_Map       = ScriptableObject.CreateInstance<VariableMapAsset>();
            m_Items     = new FakeGoodsProvider(GoodsSources.Items, GoodsPurchase.HowMany, 1);
            m_Equipment = new FakeGoodsProvider(GoodsSources.Equipment, GoodsPurchase.HowMany, 1);
            m_Spells    = new FakeGoodsProvider(GoodsSources.Spells, GoodsPurchase.Member, spellRoom);

            m_Items.Hold(POTION, 100, 50);
            m_Items.Hold(KEY, 0, 0);
            m_Equipment.Hold(SWORD, 400, 200);
            m_Spells.Hold(MEND, 1000, 0);

            m_List = new ShopList(new FakeShopService(m_Items, m_Equipment, m_Spells), m_Map, new FakeMemory(), SHOP, Party);
        }

        internal FakeGoodsProvider Items => m_Items;

        internal FakeGoodsProvider Equipment => m_Equipment;

        internal FakeGoodsProvider Spells => m_Spells;

        internal ShopList List => m_List;

        internal IReadOnlyList<ShopRow> Rows => m_List.Rows;

        /// <summary>The names of the goods listed, in order.</summary>
        internal ulong[] Listed
        {
            get
            {
                ulong[] listed = new ulong[m_List.Rows.Count];

                for (int i = 0; i < listed.Length; i++)
                {
                    listed[i] = m_List.Rows[i].Goods.Name;
                }

                return listed;
            }
        }

        internal void Destroy()
        {
            Object.DestroyImmediate(m_Map);
        }
    }
}
