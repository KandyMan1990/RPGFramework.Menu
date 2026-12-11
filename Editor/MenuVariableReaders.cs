using System;
using System.Collections.Generic;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Memory;
using RPGFramework.Menu.UI;
using UnityEditor;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Editor
{
    /// <summary>
    /// What in the Menu UI Providers' layouts reads a variable, for the Variable Map's Delete to list: an entry greyed
    /// by it, and a value the save slot shows, a record's field or an element naming the whole variable.
    /// </summary>
    internal sealed class MenuVariableReaders : IVariableReaders
    {
        private const string LAYOUTS   = "m_Layouts";
        private const string SAVE_SLOT = "m_SaveSlot";
        private const string ENTRY     = "the layout {0}'s entry {1}";
        private const string SLOT      = "the save slot {0}'s {1}";
        private const string NAMED     = "{0} '{1}'";

        private readonly MenuUIProvider[] m_Providers;

        /// <summary>The project's Menu UI Providers, read as Delete asks.</summary>
        public MenuVariableReaders()
        {
            m_Providers = null;
        }

        internal MenuVariableReaders(MenuUIProvider[] providers)
        {
            m_Providers = providers;
        }

        string[] IVariableReaders.ReadersOf(VariableMapAsset map, string variableName, uint variableId)
        {
            MenuUIProvider[] providers = m_Providers ?? ProjectProviders();
            List<string>     readers   = new List<string>();

            for (int i = 0; i < providers.Length; i++)
            {
                SerializedObject   serialized = new SerializedObject(providers[i]);
                SerializedProperty layouts    = serialized.FindProperty(LAYOUTS);

                for (int j = 0; j < layouts.arraySize; j++)
                {
                    VisualTreeAsset layout = MenuLayoutsCheck.Layout(layouts, j) as VisualTreeAsset;

                    if (layout != null)
                    {
                        AddEntries(layout, variableName, readers);
                    }
                }

                VisualTreeAsset slot = serialized.FindProperty(SAVE_SLOT).objectReferenceValue as VisualTreeAsset;

                if (slot != null)
                {
                    AddSaveSlot(slot, variableName, readers);
                }
            }

            return readers.ToArray();
        }

        private static MenuUIProvider[] ProjectProviders()
        {
            string[]         guids     = AssetDatabase.FindAssets("t:" + nameof(MenuUIProvider));
            MenuUIProvider[] providers = new MenuUIProvider[guids.Length];
            int              count     = 0;

            for (int i = 0; i < guids.Length; i++)
            {
                string         path     = AssetDatabase.GUIDToAssetPath(guids[i]);
                MenuUIProvider provider = AssetDatabase.LoadAssetAtPath<MenuUIProvider>(path);

                if (provider != null)
                {
                    providers[count++] = provider;
                }
            }

            Array.Resize(ref providers, count);

            return providers;
        }

        private static void AddEntries(VisualTreeAsset layout, string variableName, List<string> readers)
        {
            VisualElement   instance = layout.Instantiate();
            List<MenuEntry> entries  = instance.Query<MenuEntry>().ToList();

            for (int i = 0; i < entries.Count; i++)
            {
                string[] when = entries[i].When;

                if (when == null || Array.IndexOf(when, variableName) < 0)
                {
                    continue;
                }

                string entry  = MenuLayoutContentsCheck.Describe(entries[i], i);
                string reader = string.Format(ENTRY, layout.name, entry);

                Add(reader, readers);
            }
        }

        private static void AddSaveSlot(VisualTreeAsset slot, string variableName, List<string> readers)
        {
            VisualElement       instance = slot.Instantiate();
            List<VisualElement> elements = instance.Query<VisualElement>().ToList();

            for (int i = 0; i < elements.Count; i++)
            {
                string path = ValuePath(elements[i]);

                if (path == null || VariableOf(path) != variableName)
                {
                    continue;
                }

                string type    = elements[i].GetType().Name;
                string element = string.IsNullOrEmpty(elements[i].name) ? type : string.Format(NAMED, type, elements[i].name);
                string reader  = string.Format(SLOT, slot.name, element);

                Add(reader, readers);
            }
        }

        // The path a save slot's element shows, as the map lists it; null for an element showing none.
        private static string ValuePath(VisualElement element)
        {
            SaveSlotText     text     = element as SaveSlotText;
            SaveSlotNumber   number   = element as SaveSlotNumber;
            SaveSlotPlayTime playTime = element as SaveSlotPlayTime;

            if (text != null)
            {
                return text.Variable;
            }

            if (number != null)
            {
                return number.Variable;
            }

            return playTime != null ? playTime.Variable : null;
        }

        // Money, Items[3], Roster[0].Level and Hero.Level are read from Money, Items, Roster and Hero.
        private static string VariableOf(string path)
        {
            int element = path.IndexOf('[');
            int field   = path.IndexOf('.');
            int end     = element < 0 ? field : field < 0 ? element : Math.Min(element, field);

            return end < 0 ? path : path.Substring(0, end);
        }

        private static void Add(string reader, List<string> readers)
        {
            if (!readers.Contains(reader))
            {
                readers.Add(reader);
            }
        }
    }
}
