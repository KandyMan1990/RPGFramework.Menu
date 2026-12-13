using System;
using System.Collections.Generic;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Shops;

namespace RPGFramework.Menu.Tests.Shops
{
    /// <summary>The rules of a trade for a party that can pay for anything, every price the goods' own.</summary>
    internal sealed class FakeShopService : IShopService
    {
        private readonly IGoodsProvider[] m_Providers;

        internal FakeShopService(params IGoodsProvider[] providers)
        {
            m_Providers = providers;
        }

        IReadOnlyList<IGoodsProvider> IShopService.Providers => m_Providers;

        bool IShopService.TryGetProvider(ulong source, out IGoodsProvider provider)
        {
            provider = ProviderOf(source);

            return provider != null;
        }

        uint IShopService.GetPrice(ulong shop, IGoodsDefinition goods) => goods.Price;

        uint IShopService.GetSellPrice(ulong shop, IGoodsDefinition goods) => goods.SellPrice;

        int IShopService.GetMostToBuy(ulong shop, IGoodsDefinition goods, int record) => ProviderOf(goods.Source).GetRoom(goods.Name, record);

        int IShopService.GetMostToSell(ulong shop, IGoodsDefinition goods) => goods.SellPrice == 0 ? 0 : ProviderOf(goods.Source).GetCount(goods.Name);

        bool IShopService.Buy(ulong shop, IGoodsDefinition goods, int record, int count) => throw new NotSupportedException();

        bool IShopService.Sell(ulong shop, IGoodsDefinition goods, int count) => throw new NotSupportedException();

        private IGoodsProvider ProviderOf(ulong source)
        {
            for (int i = 0; i < m_Providers.Length; i++)
            {
                if (m_Providers[i].Source == source)
                {
                    return m_Providers[i];
                }
            }

            return null;
        }
    }
}
