namespace RPGFramework.Menu
{
    /// <summary>
    /// Where a page of the codex is read: how far down it is scrolled, and which of the links it shows is chosen, counted
    /// from 0, while that link is in view. The default is the top of the page, its first link chosen.
    /// </summary>
    public readonly struct CodexPlace
    {
        /// <summary>How far down the page is scrolled, in the UI's units.</summary>
        public float Scroll { get; }

        /// <summary>The link chosen, by its place among those the page shows; -1 for none.</summary>
        public int Link { get; }

        public CodexPlace(float scroll, int link)
        {
            Scroll = scroll;
            Link   = link;
        }
    }
}
