using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Shops;
using UnityEngine;

namespace RPGFramework.Menu.Tests.Shops
{
    /// <summary>
    /// One kind of goods, holding those it is given and carrying what it is told to, with room for as many more as each
    /// member is given, by roster record, or the first for goods bought for no one.
    /// </summary>
    internal sealed class FakeGoodsProvider : IGoodsProvider
    {
        private const int NO_MEMBER = -1;

        private readonly ulong                               m_Source;
        private readonly GoodsPurchase                       m_Purchase;
        private readonly int[]                               m_Room;
        private readonly Dictionary<ulong, IGoodsDefinition> m_Goods;
        private readonly List<ulong>                         m_Carried;

        internal FakeGoodsProvider(ulong source, GoodsPurchase purchase, params int[] room)
        {
            m_Source   = source;
            m_Purchase = purchase;
            m_Room     = room;
            m_Goods    = new Dictionary<ulong, IGoodsDefinition>();
            m_Carried  = new List<ulong>();
            Given      = 0;
        }

        /// <summary>How many of its goods the party has been given.</summary>
        internal int Given { get; private set; }

        /// <summary>Holds goods of this name, at these prices.</summary>
        internal void Hold(ulong goods, uint price, uint sellPrice)
        {
            m_Goods.Add(goods, new FakeGoods(m_Source, goods, price, sellPrice));
        }

        /// <summary>Carries one of the goods of this name, held or not.</summary>
        internal void Carry(ulong goods)
        {
            m_Carried.Add(goods);
        }

        ulong IGoodsProvider.Source => m_Source;

        GoodsPurchase IGoodsProvider.Purchase => m_Purchase;

        string[] IGoodsProvider.SheetNames => Array.Empty<string>();

        Task IGoodsProvider.LoadAsync() => Task.CompletedTask;

        void IGoodsProvider.Unload()
        {
        }

        bool IGoodsProvider.TryGetDefinition(ulong goods, out IGoodsDefinition definition) => m_Goods.TryGetValue(goods, out definition);

        Sprite IGoodsProvider.GetKindIcon(ulong kind) => null;

        int IGoodsProvider.GetCount(ulong goods) => m_Carried.Contains(goods) ? 1 : 0;

        int IGoodsProvider.GetRoom(ulong goods, int record) => m_Room[record == NO_MEMBER ? 0 : record];

        void IGoodsProvider.Add(ulong goods, int record, int count) => Given += count;

        ulong[] IGoodsProvider.GetCarried() => m_Carried.ToArray();
    }
}
