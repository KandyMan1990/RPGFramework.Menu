namespace RPGFramework.Menu
{
    /// <summary>
    /// A page of the codex left by one of its links: its entry, by its name's hash, where it was read, and whether it was
    /// shown on its own.
    /// </summary>
    internal readonly struct CodexStep
    {
        internal ulong      Entry { get; }
        internal CodexPlace Place { get; }
        internal bool       Alone { get; }

        internal CodexStep(ulong entry, CodexPlace place, bool alone)
        {
            Entry = entry;
            Place = place;
            Alone = alone;
        }
    }
}
