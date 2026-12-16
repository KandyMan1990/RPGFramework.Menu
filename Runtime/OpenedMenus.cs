#if UNITY_EDITOR
using System.Collections.Generic;
using RPGFramework.Hashing;
using RPGFramework.Menu.SharedTypes.Constants;
using RPGFramework.Menu.UI;
using UnityEngine.UIElements;

namespace RPGFramework.Menu
{
    /// <summary>
    /// Authoring only. The menus something opens, which alone need a layout: those the framework opens itself — the
    /// title, its Language menu, the party menu, and the field's Save menu, party select and name entry — those an entry
    /// of the layouts added opens, and any added by id. A game without a Magic menu, or a Status or Item menu, gives it no
    /// layout and no entry.
    /// </summary>
    internal sealed class OpenedMenus
    {
        private readonly HashSet<ulong> m_Opened;

        internal OpenedMenus()
        {
            m_Opened = new HashSet<ulong> { MenuIds.Begin, MenuIds.Language, MenuIds.Party, MenuIds.Save, MenuIds.PartySelect, MenuIds.NameEntry };
        }

        internal void Add(ulong menuId)
        {
            m_Opened.Add(menuId);
        }

        internal void AddEntriesOf(VisualTreeAsset layout)
        {
            List<MenuEntry> entries = layout.Instantiate().Query<MenuEntry>().ToList();

            for (int i = 0; i < entries.Count; i++)
            {
                ulong opens = entries[i].ToChoice().Opens;

                if (opens != 0)
                {
                    m_Opened.Add(opens);
                }
            }
        }

        internal bool Contains(ulong menuId) => m_Opened.Contains(menuId);

        internal bool Contains(string menu) => m_Opened.Contains(Fnv1a64.Hash(menu));
    }
}
#endif
