namespace RPGFramework.Menu.UI
{
    /// <summary>What is happening in the Shop menu, for a <see cref="ShopLine" /> to be what the shopkeeper says of it.</summary>
    public enum ShopMoment
    {
        /// <summary>The cursor is on the menu's commands.</summary>
        Welcome,

        /// <summary>The cursor is on what the shop sells.</summary>
        Buying,

        /// <summary>The cursor is on what the party carries.</summary>
        Selling,

        /// <summary>How many to buy is asked.</summary>
        BuyingHowMany,

        /// <summary>How many to sell is asked.</summary>
        SellingHowMany,

        /// <summary>Who the goods are for is asked.</summary>
        ChoosingMember,

        /// <summary>Refused: the party cannot pay for one.</summary>
        NotEnoughMoney,

        /// <summary>Refused: the party cannot carry one more.</summary>
        NoRoom,

        /// <summary>Refused, of goods bought for a member: the member, or everyone, has no room for one.</summary>
        NoUse,

        /// <summary>Refused: the shop does not take it.</summary>
        NotTaken,

        /// <summary>Refused: the party carries nothing.</summary>
        NothingToSell,

        /// <summary>Something has been bought or sold.</summary>
        Traded
    }
}
