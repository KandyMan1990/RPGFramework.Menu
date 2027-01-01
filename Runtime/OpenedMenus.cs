#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using RPGFramework.Hashing;
using RPGFramework.Menu.SharedTypes;
using RPGFramework.Menu.SharedTypes.Constants;
using RPGFramework.Menu.UI;
using Unity.Mathematics;
using UnityEditor;
using UnityEngine.UIElements;

namespace RPGFramework.Menu
{
    /// <summary>
    /// Authoring only. The menus something opens, which alone need a layout: those the framework opens itself — the
    /// title, its Language menu and the party menu, which the field's menu button opens — those an entry of the layouts
    /// added opens, those another module's editor finds it opens (<see cref="FindOpenedElsewhere" />), as Field's lists
    /// what its scripts open, and any added by id. A game without a Magic menu, or name entry, gives it no layout and no
    /// entry.
    /// </summary>
    internal sealed class OpenedMenus
    {
        private readonly HashSet<ulong> m_Opened;

        internal OpenedMenus()
        {
            m_Opened = new HashSet<ulong> { MenuIds.Begin, MenuIds.Language, MenuIds.Party };
        }

        /// <summary>
        /// The name of every menu another module opens, as each <see cref="IOpenedMenuNames" /> in the project lists them.
        /// </summary>
        internal static List<string> FindOpenedElsewhere()
        {
            List<string>           names  = new List<string>();
            List<IOpenedMenuNames> opened = FindAll();

            for (int i = 0; i < opened.Count; i++)
            {
                IReadOnlyList<string> found = opened[i].Names;

                for (int j = 0; j < found.Count; j++)
                {
                    if (!names.Contains(found[j]))
                    {
                        names.Add(found[j]);
                    }
                }
            }

            return names;
        }

        /// <summary>The most parties party select is opened for; 0 where it is only ever opened for the one being played.</summary>
        internal static int FindMostParties()
        {
            List<IOpenedMenuNames> opened = FindAll();
            int                    most   = 0;

            for (int i = 0; i < opened.Count; i++)
            {
                most = math.max(most, opened[i].MostParties);
            }

            return most;
        }

        private static List<IOpenedMenuNames> FindAll()
        {
            TypeCache.TypeCollection types = TypeCache.GetTypesDerivedFrom<IOpenedMenuNames>();
            List<IOpenedMenuNames>   found = new List<IOpenedMenuNames>();

            for (int i = 0; i < types.Count; i++)
            {
                if (!types[i].IsAbstract)
                {
                    found.Add((IOpenedMenuNames)Activator.CreateInstance(types[i]));
                }
            }

            return found;
        }

        internal void Add(ulong menuId)
        {
            m_Opened.Add(menuId);
        }

        internal void AddAll(IReadOnlyList<string> menus)
        {
            for (int i = 0; i < menus.Count; i++)
            {
                m_Opened.Add(Fnv1a64.Hash(menus[i]));
            }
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
