using System;
using RPGFramework.Core.Display;
using RPGFramework.Menu.UI;
using Unity.Mathematics;
using UnityEngine;

namespace RPGFramework.Menu
{
    /// <summary>
    /// What the Config menu's display entries offer on the display and platform the game is on, of what their layout names,
    /// and which comes before or after another. Sizes and rates are in order, the smallest first, whatever the layout's; a
    /// value that is none of them, as one kept from another machine, steps to the nearest that way.
    /// </summary>
    internal static class DisplayChoices
    {
        /// <summary>
        /// The sizes to choose from now: in full screen the display's, none smaller than the layout's smallest window; in a
        /// window those of <paramref name="windows" /> that fit, the smallest always.
        /// </summary>
        internal static Vector2Int[] SizesOn(IDisplayService display, Vector2Int[] windows)
        {
            if (!display.IsFullScreen)
            {
                return FittingWindows(display, windows);
            }

            Vector2Int smallest = Sorted(windows)[0];

            return Array.FindAll(display.GetFullScreenSizes(), size => size.x >= smallest.x && size.y >= smallest.y);
        }

        /// <summary>The largest of <paramref name="windows" /> that fits the display, or the smallest where none does.</summary>
        internal static Vector2Int LargestWindow(IDisplayService display, Vector2Int[] windows)
        {
            Vector2Int[] fitting = FittingWindows(display, windows);

            return fitting[fitting.Length - 1];
        }

        /// <summary>The size after or before <paramref name="current" />; itself at the end of <paramref name="sizes" />.</summary>
        internal static Vector2Int StepSize(Vector2Int[] sizes, Vector2Int current, int direction)
        {
            for (int i = 0; i < sizes.Length; i++)
            {
                int place = direction > 0 ? i : sizes.Length - 1 - i;

                if (Compare(sizes[place], current) * direction > 0)
                {
                    return sizes[place];
                }
            }

            return current;
        }

        /// <summary>The rates to choose from on the display, of those the layout names, each once.</summary>
        internal static ushort[] RatesOn(IDisplayService display, string[] rates)
        {
            ushort   displayRate = display.DisplayRate;
            ushort[] offered     = new ushort[rates.Length];
            int      count       = 0;

            for (int i = 0; i < rates.Length; i++)
            {
                if (FrameRateEntry.TryRead(rates[i], displayRate, out ushort rate) && Array.IndexOf(offered, rate, 0, count) < 0)
                {
                    offered[count++] = rate;
                }
            }

            Array.Resize(ref offered, count);
            Array.Sort(offered);

            return offered;
        }

        /// <summary>The rate after or before <paramref name="current" />; itself at the end of <paramref name="rates" />.</summary>
        internal static ushort StepRate(ushort[] rates, ushort current, int direction)
        {
            for (int i = 0; i < rates.Length; i++)
            {
                int place = direction > 0 ? i : rates.Length - 1 - i;

                if (rates[place].CompareTo(current) * direction > 0)
                {
                    return rates[place];
                }
            }

            return current;
        }

        /// <summary>The quality levels to choose from: those of the layout's the platform has, in the layout's order.</summary>
        internal static string[] LevelsOn(IDisplayService display, string[] levels)
        {
            string[] platform = display.GetLevels();

            return Array.FindAll(levels, level => Array.IndexOf(platform, level) >= 0);
        }

        /// <summary>The level after or before <paramref name="current" />; the first for one not among <paramref name="levels" />.</summary>
        internal static string StepLevel(string[] levels, string current, int direction)
        {
            int place = Array.IndexOf(levels, current) + direction;

            return levels[math.clamp(place, 0, levels.Length - 1)];
        }

        private static Vector2Int[] FittingWindows(IDisplayService display, Vector2Int[] windows)
        {
            Vector2Int[] sorted   = Sorted(windows);
            Vector2Int   smallest = sorted[0];

            return Array.FindAll(sorted, size => size == smallest || display.Fits(size));
        }

        private static Vector2Int[] Sorted(Vector2Int[] windows)
        {
            Vector2Int[] sorted = (Vector2Int[])windows.Clone();

            Array.Sort(sorted, Compare);

            return sorted;
        }

        private static int Compare(Vector2Int first, Vector2Int second)
        {
            return first.x != second.x ? first.x.CompareTo(second.x) : first.y.CompareTo(second.y);
        }
    }
}
