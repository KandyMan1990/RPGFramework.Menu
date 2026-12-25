using System.Globalization;
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.UI
{
    /// <summary>
    /// The Config menu's entry for the size the game is drawn at, where the machine lets the game choose; taken out
    /// elsewhere. In a window it offers <see cref="Sizes" />, those that fit the display; in full screen, the sizes the
    /// display lists.
    /// </summary>
    [UxmlElement]
    public sealed partial class ResolutionEntry : ValueEntry
    {
        private const char BY = 'x';

        /// <summary>
        /// The windows it offers, each its width and height — comma-separated in the layout, <c>1280x720, 1920x1080</c>. The
        /// smallest is offered on any display, and full screen offers nothing smaller.
        /// </summary>
        [UxmlAttribute]
        public string[] Sizes { get; set; }

        public ResolutionEntry()
        {
            Sizes = new[] { "1280x720", "1600x900", "1920x1080", "2560x1440", "3840x2160" };
        }

        internal Vector2Int[] ToWindowSizes()
        {
            Vector2Int[] sizes = new Vector2Int[Sizes.Length];

            for (int i = 0; i < sizes.Length; i++)
            {
                TryRead(Sizes[i], out sizes[i]);
            }

            return sizes;
        }

        /// <summary>The size <paramref name="text" /> writes, <c>1280x720</c>, unless it writes none above zero.</summary>
        internal static bool TryRead(string text, out Vector2Int size)
        {
            string[] sides  = (text ?? string.Empty).Split(BY);
            int      width  = 0;
            int      height = 0;
            bool     isSize = sides.Length == 2 && TryReadSide(sides[0], out width) && TryReadSide(sides[1], out height);

            size = new Vector2Int(width, height);

            return isSize;
        }

        private static bool TryReadSide(string text, out int side)
        {
            return int.TryParse(text, NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite, CultureInfo.InvariantCulture, out side) && side > 0;
        }
    }
}
