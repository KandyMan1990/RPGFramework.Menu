namespace RPGFramework.Menu.Spoils
{
    /// <summary>One kind of goods a battle gave.</summary>
    public readonly struct SpoilsRow
    {
        /// <summary>What they are, with how many were won as their count.</summary>
        public ShopRow Goods { get; }

        /// <summary>Whether the party had room for all of them; the rest are lost.</summary>
        public bool AllFit { get; }

        internal SpoilsRow(ShopRow goods, bool allFit)
        {
            Goods  = goods;
            AllFit = allFit;
        }
    }
}
