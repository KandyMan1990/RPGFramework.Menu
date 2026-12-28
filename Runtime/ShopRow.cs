using RPGFramework.Core.Databases;
using RPGFramework.Core.Shops;

namespace RPGFramework.Menu
{
    /// <summary>
    /// One row of the Shop menu's list, goods the shop sells or that the party carries, or of the victory screens', goods won.
    /// </summary>
    public readonly struct ShopRow
    {
        /// <summary>The <see cref="Count" /> as goods are bought for a member, as each member's are their own.</summary>
        internal const int NO_COUNT = -1;

        /// <summary>The kind of goods it is one of, which has its icon.</summary>
        public IGoodsProvider Provider { get; }

        /// <summary>What the goods are.</summary>
        public IGoodsDefinition Goods { get; }

        /// <summary>What one costs here, or what the shop gives for one; 0 for goods it does not take.</summary>
        public uint Price { get; }

        /// <summary>How many the party has, or were won; -1 as goods are bought for a member, as each member's are their own.</summary>
        public int Count { get; }

        /// <summary>Whether the party can trade at least one now; greyed otherwise, and refused as it is chosen.</summary>
        public bool Offered { get; }

        internal ShopRow(IGoodsProvider provider, IGoodsDefinition goods, uint price, int count, bool offered)
        {
            Provider = provider;
            Goods    = goods;
            Price    = price;
            Count    = count;
            Offered  = offered;
        }
    }
}
