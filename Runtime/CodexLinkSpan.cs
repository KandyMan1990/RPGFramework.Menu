namespace RPGFramework.Menu
{
    /// <summary>Where a link is on a page of the codex, its top and bottom measured down from the page's.</summary>
    internal readonly struct CodexLinkSpan
    {
        internal float Top    { get; }
        internal float Bottom { get; }

        internal CodexLinkSpan(float top, float bottom)
        {
            Top    = top;
            Bottom = bottom;
        }
    }
}
