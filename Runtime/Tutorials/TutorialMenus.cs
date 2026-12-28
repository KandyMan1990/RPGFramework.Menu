#if UNITY_EDITOR
using System;
using RPGFramework.Hashing;
using RPGFramework.Menu.SharedTypes.Constants;

namespace RPGFramework.Menu.Tutorials
{
    /// <summary>
    /// Authoring only. The menus a tutorial cannot open: they write the game's files, or leave the menus, neither of which putting the
    /// player's playthrough back would undo.
    /// </summary>
    internal static class TutorialMenus
    {
        private static readonly string[] m_Refused =
        {
            MenuIds.BEGIN,
            MenuIds.LOAD,
            MenuIds.SAVE,
            MenuIds.CONFIG,
            MenuIds.CONTROLS,
            MenuIds.LANGUAGE,
            MenuIds.SPOILS
        };

        internal static bool IsRefused(string menu) => Array.IndexOf(m_Refused, menu) >= 0;

        /// <summary>As the other, by the hash of the menu's name, which it gives where there is one.</summary>
        internal static bool IsRefused(ulong menu, out string name)
        {
            for (int i = 0; i < m_Refused.Length; i++)
            {
                if (Fnv1a64.Hash(m_Refused[i]) == menu)
                {
                    name = m_Refused[i];

                    return true;
                }
            }

            name = null;

            return false;
        }
    }
}
#endif
