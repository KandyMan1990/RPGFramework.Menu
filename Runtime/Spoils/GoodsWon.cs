using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RPGFramework.Battle.SharedTypes;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Shops;
using Unity.Mathematics;
using UnityEngine;

namespace RPGFramework.Menu.Spoils
{
    /// <summary>
    /// The goods a battle gave: read through the game's goods providers as the victory screens open, given to the party all at
    /// once, and let go of as the screens close.
    /// </summary>
    internal sealed class GoodsWon
    {
        private const int NO_MEMBER = -1;

        private readonly IReadOnlyList<SpoilsGoods> m_Won;
        private readonly IGoodsProvider[]           m_Providers;

        /// <param name="won">What the battle gave.</param>
        /// <param name="providers">Every kind of goods the game has; only those won are read.</param>
        internal GoodsWon(IReadOnlyList<SpoilsGoods> won, IReadOnlyList<IGoodsProvider> providers)
        {
            m_Won       = won;
            m_Providers = OfWon(providers);
        }

        internal async Task LoadAsync()
        {
            for (int i = 0; i < m_Providers.Length; i++)
            {
                await m_Providers[i].LoadAsync();
            }
        }

        internal void Unload()
        {
            for (int i = 0; i < m_Providers.Length; i++)
            {
                m_Providers[i].Unload();
            }
        }

        /// <summary>Adds the sheets the goods' text is in to <paramref name="names" />, each once.</summary>
        internal void AddSheetNames(List<string> names)
        {
            for (int i = 0; i < m_Providers.Length; i++)
            {
                AddNames(names, m_Providers[i].SheetNames);
            }
        }

        internal static void AddNames(List<string> names, string[] added)
        {
            for (int i = 0; i < added.Length; i++)
            {
                if (!names.Contains(added[i]))
                {
                    names.Add(added[i]);
                }
            }
        }

        /// <summary>
        /// Gives the party as many of each as there is room for, the rest lost, and returns a row for each to show. Goods the
        /// game does not have, or that are bought for a member, are given to nobody and shown on no row.
        /// </summary>
        internal SpoilsRow[] Give()
        {
            SpoilsRow[] rows  = new SpoilsRow[m_Won.Count];
            int         count = 0;

            for (int i = 0; i < rows.Length; i++)
            {
                SpoilsGoods      won        = m_Won[i];
                IGoodsProvider   provider   = Find(won.Source);
                IGoodsDefinition definition = null;

                if (provider == null || provider.Purchase != GoodsPurchase.HowMany || !provider.TryGetDefinition(won.Goods, out definition))
                {
                    LogNotGiven(won, provider);
                    continue;
                }

                int taken = math.clamp(provider.GetRoom(won.Goods, NO_MEMBER), 0, won.Count);

                if (taken > 0)
                {
                    provider.Add(won.Goods, NO_MEMBER, taken);
                }

                rows[count++] = new SpoilsRow(new ShopRow(provider, definition, 0, won.Count, true), taken == won.Count);
            }

            Array.Resize(ref rows, count);

            return rows;
        }

        [System.Diagnostics.Conditional("UNITY_EDITOR")]
        private static void LogNotGiven(SpoilsGoods won, IGoodsProvider provider)
        {
            string why = "their provider has none by that name";

            if (provider == null)
            {
                why = "no goods provider of the game's has that kind";
            }
            else if (provider.Purchase != GoodsPurchase.HowMany)
            {
                why = "goods bought for a member cannot be won, as there is nobody to ask who they are for";
            }

            Debug.LogError($"A battle gave {won.Count} of the goods {won.Goods:X16}, of the kind {won.Source:X16}, but {why}: they are left out");
        }

        private IGoodsProvider[] OfWon(IReadOnlyList<IGoodsProvider> providers)
        {
            IGoodsProvider[] ofWon = new IGoodsProvider[providers.Count];
            int              count = 0;

            for (int i = 0; i < providers.Count; i++)
            {
                if (HasWon(providers[i].Source))
                {
                    ofWon[count++] = providers[i];
                }
            }

            Array.Resize(ref ofWon, count);

            return ofWon;
        }

        private bool HasWon(ulong source)
        {
            for (int i = 0; i < m_Won.Count; i++)
            {
                if (m_Won[i].Source == source)
                {
                    return true;
                }
            }

            return false;
        }

        private IGoodsProvider Find(ulong source)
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
