using Unity.Mathematics;

namespace RPGFramework.Menu
{
    /// <summary>
    /// Which of a page's links the cursor can be on, from where each is, in order down the page, and the part of the page
    /// in view. A link is in view while half of it shows, or half the view is filled by one taller than that.
    /// </summary>
    internal static class CodexLinks
    {
        internal const int NONE = -1;

        /// <summary>The chosen link while it is in view; none once it is scrolled out.</summary>
        internal static int Keep(CodexLinkSpan[] links, int chosen, CodexLinkSpan view)
        {
            bool kept = chosen >= 0 && chosen < links.Length && IsInView(links[chosen], view);

            return kept ? chosen : NONE;
        }

        /// <summary>
        /// The nearest link in view past the chosen one, down the page for a <paramref name="by" /> above 0 and up it for
        /// one below; with none chosen, the first in view going down and the last going up; none where there is no other.
        /// </summary>
        internal static int Next(CodexLinkSpan[] links, int chosen, int by, CodexLinkSpan view)
        {
            int step  = by < 0 ? -1 : 1;
            int start = chosen != NONE ? chosen + step : step > 0 ? 0 : links.Length - 1;

            for (int i = start; i >= 0 && i < links.Length; i += step)
            {
                if (IsInView(links[i], view))
                {
                    return i;
                }
            }

            return NONE;
        }

        private static bool IsInView(CodexLinkSpan link, CodexLinkSpan view)
        {
            float shown  = math.min(link.Bottom, view.Bottom) - math.max(link.Top, view.Top);
            float wanted = math.min(link.Bottom - link.Top, view.Bottom - view.Top) * 0.5f;

            return shown > 0f && shown >= wanted;
        }
    }
}
