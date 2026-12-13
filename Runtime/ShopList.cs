using System.Collections.Generic;
using RPGFramework.Core;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Memory;
using RPGFramework.Core.Shops;

namespace RPGFramework.Menu
{
    /// <summary>
    /// What one of a shop's lists holds, made a ware at a time or of all the party carries: goods the game has no provider
    /// for, or their provider does not hold, are left out. Every provider with a ware here, or with anything carried, must
    /// be loaded.
    /// </summary>
    internal sealed class ShopList
    {
        private const int NO_MEMBER = -1;

        private readonly IShopService   m_Shops;
        private readonly IVariableMap   m_VariableMap;
        private readonly IMemoryService m_MemoryService;
        private readonly ulong          m_Shop;
        private readonly int[]          m_Members;
        private readonly List<ShopRow>  m_Rows;

        /// <param name="shops">The rules of a trade.</param>
        /// <param name="variableMap">The variables a ware may be on sale for.</param>
        /// <param name="memoryService">Their values.</param>
        /// <param name="shop">The shop's name's hash.</param>
        /// <param name="members">The roster records of the members goods can be bought for.</param>
        internal ShopList(IShopService   shops,
                          IVariableMap   variableMap,
                          IMemoryService memoryService,
                          ulong          shop,
                          int[]          members)
        {
            m_Shops         = shops;
            m_VariableMap   = variableMap;
            m_MemoryService = memoryService;
            m_Shop          = shop;
            m_Members       = members;
            m_Rows          = new List<ShopRow>();
        }

        internal IReadOnlyList<ShopRow> Rows => m_Rows;

        /// <summary>Lists one of the shop's wares, while every variable it is on sale for holds.</summary>
        internal void AddWare(ulong source, ulong goods, string[] shownWhen)
        {
            if (!MenuEntryConditions.Holds(shownWhen, m_VariableMap, m_MemoryService) ||
                !m_Shops.TryGetProvider(source, out IGoodsProvider provider)          ||
                !provider.TryGetDefinition(goods, out IGoodsDefinition definition))
            {
                return;
            }

            bool forMember = provider.Purchase != GoodsPurchase.HowMany;
            uint price     = m_Shops.GetPrice(m_Shop, definition);
            int  count     = forMember ? ShopRow.NO_COUNT : provider.GetCount(goods);
            bool offered   = forMember ? AnyMemberCanBuy(definition) : m_Shops.GetMostToBuy(m_Shop, definition, NO_MEMBER) > 0;

            m_Rows.Add(new ShopRow(provider, definition, price, count, offered));
        }

        /// <summary>Lists everything the party carries, a kind of goods after another, whether or not the shop takes it.</summary>
        internal void AddCarried()
        {
            IReadOnlyList<IGoodsProvider> providers = m_Shops.Providers;

            for (int i = 0; i < providers.Count; i++)
            {
                IGoodsProvider provider = providers[i];
                ulong[]        carried  = provider.GetCarried();

                for (int j = 0; j < carried.Length; j++)
                {
                    if (!provider.TryGetDefinition(carried[j], out IGoodsDefinition definition))
                    {
                        continue;
                    }

                    uint price   = m_Shops.GetSellPrice(m_Shop, definition);
                    int  count   = provider.GetCount(carried[j]);
                    bool offered = m_Shops.GetMostToSell(m_Shop, definition) > 0;

                    m_Rows.Add(new ShopRow(provider, definition, price, count, offered));
                }
            }
        }

        private bool AnyMemberCanBuy(IGoodsDefinition goods)
        {
            for (int i = 0; i < m_Members.Length; i++)
            {
                if (m_Shops.GetMostToBuy(m_Shop, goods, m_Members[i]) > 0)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
