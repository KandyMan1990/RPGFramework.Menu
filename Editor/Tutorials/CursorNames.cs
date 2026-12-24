using System;
using System.Collections.Generic;
using RPGFramework.Core.Editor;
using RPGFramework.Localisation.Editor;
using RPGFramework.Menu.Tutorials;
using RPGFramework.Menu.UI;
using UnityEditor;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Editor
{
    /// <summary>
    /// Everything a tutorial can send a menu's cursor to by name: the entries of the project's layouts, as
    /// <see cref="MenuEntry.CursorName" /> has them, name entry's letters in every language, the party's characters, the
    /// goods, the equipment slots and the codex's entries.
    /// </summary>
    internal sealed class CursorNames
    {
        private const string MEMBERS = "Members";
        private const string SLOTS   = "Slots";
        private const string CODEX   = "Codex";
        private const string LETTERS = "Letters";

        private readonly List<string>    m_Labels;
        private readonly List<string>    m_Names;
        private readonly HashSet<string> m_Held;
        private readonly HashSet<string> m_Shared;
        private readonly HashSet<string> m_Refused;

        internal CursorNames()
        {
            m_Labels  = new List<string>();
            m_Names   = new List<string>();
            m_Held    = new HashSet<string>(StringComparer.Ordinal);
            m_Shared  = new HashSet<string>(StringComparer.Ordinal);
            m_Refused = new HashSet<string>(StringComparer.Ordinal);
        }

        internal static CursorNames FindInProject()
        {
            CursorNames        names = new CursorNames();
            ILocalisationFiles texts = new LocalisationFiles();
            string[]           guids = AssetDatabase.FindAssets("t:" + nameof(MenuUIProvider));

            for (int i = 0; i < guids.Length; i++)
            {
                MenuUIProvider     provider = AssetDatabase.LoadAssetAtPath<MenuUIProvider>(AssetDatabase.GUIDToAssetPath(guids[i]));
                SerializedProperty layouts  = new SerializedObject(provider).FindProperty("m_Layouts");

                for (int j = 0; j < layouts.arraySize; j++)
                {
                    VisualTreeAsset layout = MenuLayoutsCheck.Layout(layouts, j) as VisualTreeAsset;

                    if (layout != null)
                    {
                        names.AddLayout(MenuLayoutsCheck.Name(layouts, j), layout, texts);
                    }
                }
            }

            IEquipmentNames          equipment = new EquipmentNames();
            TypeCache.TypeCollection goods     = TypeCache.GetTypesDerivedFrom<IGoodsNames>();

            names.AddAll(MEMBERS, ((ICharacterNames)new CharacterNames()).Names);

            for (int i = 0; i < goods.Count; i++)
            {
                // A test's fake, made with arguments, is no project's goods.
                if (goods[i].IsAbstract || goods[i].GetConstructor(Type.EmptyTypes) == null)
                {
                    continue;
                }

                IGoodsNames source = (IGoodsNames)Activator.CreateInstance(goods[i]);

                names.AddAll(source.Source, source.Names);
            }

            names.AddAll(SLOTS, equipment.Slots);
            names.AddAll(CODEX, ((ICodexNames)new CodexNames()).Entries);

            return names;
        }

        /// <summary>What a picker offers, grouped: <c>Item/Use</c>, <c>Members/Knight</c>.</summary>
        internal List<string> Labels => m_Labels;

        /// <summary>What each of <see cref="Labels" /> stands for, in the same order; one name may have several labels.</summary>
        internal IReadOnlyList<string> Names => m_Names;

        /// <summary>The name a label stands for.</summary>
        internal string NameOf(string label) => m_Names[m_Labels.IndexOf(label)];

        internal bool Holds(string name) => m_Held.Contains(name);

        /// <summary>Whether two entries of one layout go by the name, so only the first would be found.</summary>
        internal bool IsShared(string name) => m_Shared.Contains(name);

        /// <summary>Whether an entry of that name opens a menu a tutorial cannot.</summary>
        internal bool IsRefused(string name) => m_Refused.Contains(name);

        internal void AddAll(string group, IReadOnlyList<string> names)
        {
            for (int i = 0; i < names.Count; i++)
            {
                Add(group, names[i]);
            }
        }

        /// <param name="menu">The menu it is the layout of.</param>
        /// <param name="layout">The layout, its entries added, and the letters of any page of them.</param>
        /// <param name="texts">The project's text, which the letters are.</param>
        internal void AddLayout(string menu, VisualTreeAsset layout, ILocalisationFiles texts)
        {
            List<MenuEntry> entries = layout.Instantiate().Query<MenuEntry>().ToList();
            HashSet<string> found   = new HashSet<string>(StringComparer.Ordinal);

            for (int i = 0; i < entries.Count; i++)
            {
                AddEntry(menu, entries[i], found);
                AddLetters(entries[i] as LetterPage, texts);
            }
        }

        private void AddEntry(string menu, MenuEntry entry, HashSet<string> found)
        {
            string name = entry.CursorName;

            if (string.IsNullOrEmpty(name))
            {
                return;
            }

            if (!found.Add(name))
            {
                m_Shared.Add(name);
            }

            if (TutorialMenus.IsRefused(entry.Opens))
            {
                m_Refused.Add(name);
            }

            Add(menu, name);
        }

        private void AddLetters(LetterPage page, ILocalisationFiles texts)
        {
            if (string.IsNullOrEmpty(page?.Letters))
            {
                return;
            }

            for (int i = 0; i < texts.Languages.Length; i++)
            {
                if (!texts.TryGetText(page.Letters, texts.Languages[i], out string text))
                {
                    continue;
                }

                LetterGrid letters = new LetterGrid(text);

                for (int place = 0; place < letters.Places; place++)
                {
                    Add(LETTERS, letters.LetterAt(place));
                }
            }
        }

        // A slash would open a submenu of its own.
        private void Add(string group, string name)
        {
            string label = $"{group}/{(name == "/" ? "Slash" : name)}";

            if (!string.IsNullOrEmpty(name) && !m_Labels.Contains(label))
            {
                m_Labels.Add(label);
                m_Names.Add(name);
                m_Held.Add(name);
            }
        }
    }
}
