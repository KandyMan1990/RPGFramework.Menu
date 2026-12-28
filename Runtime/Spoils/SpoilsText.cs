namespace RPGFramework.Menu.Spoils
{
    /// <summary>Something to tell the player of what points brought someone: a spell learnt.</summary>
    internal readonly struct SpoilsText
    {
        /// <summary>The hash of its text's key.</summary>
        internal ulong Key { get; }

        /// <summary>The roster record of the member it is about; -1 for the party.</summary>
        internal int Record { get; }

        internal SpoilsText(ulong key, int record)
        {
            Key    = key;
            Record = record;
        }
    }
}
