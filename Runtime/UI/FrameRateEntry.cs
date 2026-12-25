using System.Globalization;
using RPGFramework.Core.Display;
using RPGFramework.Localisation;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.UI
{
    /// <summary>
    /// The Config menu's entry for the most frames a second the game is drawn at, where the machine lets the game choose;
    /// taken out elsewhere.
    /// </summary>
    [UxmlElement]
    public sealed partial class FrameRateEntry : ValueEntry
    {
        internal const string VSYNC     = "vsync";
        internal const string DISPLAY   = "display";
        internal const string UNLIMITED = "unlimited";

        /// <summary>
        /// The rates it offers, comma-separated in the layout: a number of frames a second, left out on a display that shows
        /// fewer; <c>vsync</c>, to follow the display; <c>display</c>, the display's own rate; and <c>unlimited</c>.
        /// </summary>
        [UxmlAttribute]
        public string[] Rates { get; set; }

        /// <summary>The key, <c>Sheet/Key</c>, of what it shows while the game follows the display.</summary>
        [UxmlAttribute("vsync"), LocalisationKey]
        public string VSync { get; set; }

        /// <summary>The key, <c>Sheet/Key</c>, of what it shows while nothing limits the game.</summary>
        [UxmlAttribute, LocalisationKey]
        public string Unlimited { get; set; }

        internal override string[] ValueKeys => new[] { VSync, Unlimited };

        public FrameRateEntry()
        {
            Rates = new[] { VSYNC, "30", "60", "120", DISPLAY, UNLIMITED };
        }

        /// <summary>
        /// The rate <paramref name="text" /> names on a display showing <paramref name="displayRate" /> frames a second, zero
        /// where that cannot be told; false for a rate that display has no use for, or for no rate.
        /// </summary>
        internal static bool TryRead(string text, ushort displayRate, out ushort rate)
        {
            switch (text)
            {
                case VSYNC:
                    rate = FrameRates.VSYNC;
                    return true;

                case UNLIMITED:
                    rate = FrameRates.UNLIMITED;
                    return true;

                case DISPLAY:
                    rate = displayRate;
                    return displayRate > 0;

                default:
                    return TryReadNumber(text, out rate) && (displayRate == 0 || rate <= displayRate);
            }
        }

        private static bool TryReadNumber(string text, out ushort rate)
        {
            return ushort.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out rate) && rate > FrameRates.VSYNC && rate < FrameRates.UNLIMITED;
        }
    }
}
