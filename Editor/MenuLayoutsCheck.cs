using System.Collections.Generic;
using RPGFramework.Core.Editor;
using RPGFramework.Menu.SharedTypes.Constants;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Editor
{
    /// <summary>
    /// Whether a Menu UI Provider holds a layout for every declared menu something opens, under the name it is declared
    /// by, and nothing else: a menu the framework opens itself, one an entry of its layouts opens
    /// (<see cref="OpenedMenus" />), one another module opens, or the Shop menu where the project has a shop. The names are strings in code and in the asset, so nothing else would notice one
    /// wrong: the menu would throw only as it opened. What the layouts name is <see cref="MenuLayoutContentsCheck" />'s, checked beside it.
    /// </summary>
    internal static class MenuLayoutsCheck
    {
        /// <summary>The problems with every Menu UI Provider a component of the menu scene references.</summary>
        internal static void CheckScene(Scene scene, List<string> problems)
        {
            List<MenuUIProvider> providers = ProvidersIn(scene);

            if (providers.Count == 0)
            {
                return;
            }

            DeclaredMenu[]        declared  = DeclaredMenus.FindAll();
            IReadOnlyList<string> shops     = FindShops();
            IReadOnlyList<string> elsewhere = OpenedMenus.FindOpenedElsewhere();
            LayoutNames           names     = LayoutNames.FindInProject(declared);

            for (int i = 0; i < providers.Count; i++)
            {
                Check(providers[i], declared, shops, elsewhere, problems);
                MenuLayoutContentsCheck.Check(providers[i], names, problems);
            }
        }

        internal static bool HoldsMenuModule(Scene scene)
        {
            GameObject[] roots = scene.GetRootGameObjects();

            for (int i = 0; i < roots.Length; i++)
            {
                if (roots[i].GetComponentInChildren<MenuModuleMonoBehaviour>(true) != null)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>The shops of the project's shop database, any of which opens the Shop menu.</summary>
        internal static IReadOnlyList<string> FindShops() => ((IShopNames)new ShopNames()).Names;

        /// <param name="provider">The provider checked.</param>
        /// <param name="declared">The declared menus.</param>
        /// <param name="shops">The shops of the project's shop database.</param>
        /// <param name="elsewhere">The menus another module opens by name.</param>
        /// <param name="problems">Where each problem is added.</param>
        internal static void Check(MenuUIProvider        provider,
                                   DeclaredMenu[]        declared,
                                   IReadOnlyList<string> shops,
                                   IReadOnlyList<string> elsewhere,
                                   List<string>          problems)
        {
            SerializedObject   serialized = new SerializedObject(provider);
            SerializedProperty layouts    = serialized.FindProperty("m_Layouts");
            string             where      = $"'{provider.name}'";
            OpenedMenus        opened     = OpenedBy(layouts);

            opened.AddAll(elsewhere);

            if (shops.Count > 0)
            {
                opened.Add(MenuIds.Shop);
            }

            for (int i = 0; i < declared.Length; i++)
            {
                for (int j = 0; j < i; j++)
                {
                    if (declared[j].Name == declared[i].Name)
                    {
                        problems.Add($"'{declared[i].Name}' is declared by both {declared[j].Menu.Name} and {declared[i].Menu.Name}: give each menu a name of its own");
                    }
                }

                int found = IndexOf(layouts, declared[i].Name);

                if ((found < 0 || Layout(layouts, found) == null) && opened.Contains(declared[i].Name))
                {
                    problems.Add($"{where} has no layout for {declared[i].Name} ({declared[i].Menu.Name}): give it one in its inspector");
                }
            }

            for (int i = 0; i < layouts.arraySize; i++)
            {
                string name = Name(layouts, i);

                if (IndexOf(layouts, name) < i)
                {
                    problems.Add($"{where} holds two layouts for '{name}'");
                }
                else if (!IsDeclared(name, declared))
                {
                    problems.Add($"{where} holds a layout for '{name}', which no menu declares: put [MenuName] on the menu's interface, or remove it in the inspector");
                }
            }

            if (serialized.FindProperty("m_SaveSlot").objectReferenceValue == null)
            {
                problems.Add($"{where} has no Save Slot layout, which each row of the Save and Load menus is made from");
            }

            if (IndexOf(layouts, MenuIds.ITEM) >= 0 && serialized.FindProperty("m_ItemSlot").objectReferenceValue == null)
            {
                problems.Add($"{where} has no Item Slot layout, which each row of the Item menu is made from");
            }

            if (IndexOf(layouts, MenuIds.MAGIC) >= 0 && serialized.FindProperty("m_MagicSlot").objectReferenceValue == null)
            {
                problems.Add($"{where} has no Magic Slot layout, which each row of the Magic menu is made from");
            }

            if (IndexOf(layouts, MenuIds.EQUIP) >= 0 && serialized.FindProperty("m_EquipSlot").objectReferenceValue == null)
            {
                problems.Add($"{where} has no Equip Slot layout, which each of a member's slots in the Equip menu is made from");
            }

            if (IndexOf(layouts, MenuIds.EQUIP) >= 0 && serialized.FindProperty("m_EquipmentSlot").objectReferenceValue == null)
            {
                problems.Add($"{where} has no Equipment Slot layout, which each row of the Equip menu's list is made from");
            }

            if (IndexOf(layouts, MenuIds.SHOP) >= 0 && serialized.FindProperty("m_ShopSlot").objectReferenceValue == null)
            {
                problems.Add($"{where} has no Shop Slot layout, which each row of the Shop menu's list is made from");
            }

            if (IndexOf(layouts, MenuIds.CODEX) >= 0 && serialized.FindProperty("m_CodexSlot").objectReferenceValue == null)
            {
                problems.Add($"{where} has no Codex Slot layout, which each row of the Codex menu's list is made from");
            }
        }

        internal static bool IsDeclared(string name, DeclaredMenu[] declared)
        {
            for (int i = 0; i < declared.Length; i++)
            {
                if (declared[i].Name == name)
                {
                    return true;
                }
            }

            return false;
        }

        internal static int IndexOf(SerializedProperty layouts, string name)
        {
            for (int i = 0; i < layouts.arraySize; i++)
            {
                if (Name(layouts, i) == name)
                {
                    return i;
                }
            }

            return -1;
        }

        internal static string Name(SerializedProperty layouts, int index)
        {
            return layouts.GetArrayElementAtIndex(index).FindPropertyRelative("m_Menu").stringValue;
        }

        internal static Object Layout(SerializedProperty layouts, int index)
        {
            return layouts.GetArrayElementAtIndex(index).FindPropertyRelative("m_Layout").objectReferenceValue;
        }

        private static OpenedMenus OpenedBy(SerializedProperty layouts)
        {
            OpenedMenus opened = new OpenedMenus();

            for (int i = 0; i < layouts.arraySize; i++)
            {
                VisualTreeAsset layout = Layout(layouts, i) as VisualTreeAsset;

                if (layout != null)
                {
                    opened.AddEntriesOf(layout);
                }
            }

            return opened;
        }

        // The provider is the game's installer's to bind, so it is found by what the scene's components reference.
        private static List<MenuUIProvider> ProvidersIn(Scene scene)
        {
            List<MenuUIProvider> providers = new List<MenuUIProvider>();
            GameObject[]         roots     = scene.GetRootGameObjects();

            for (int i = 0; i < roots.Length; i++)
            {
                MonoBehaviour[] components = roots[i].GetComponentsInChildren<MonoBehaviour>(true);

                for (int j = 0; j < components.Length; j++)
                {
                    if (components[j] == null)
                    {
                        continue;
                    }

                    SerializedProperty property = new SerializedObject(components[j]).GetIterator();

                    while (property.Next(true))
                    {
                        if (property.propertyType != SerializedPropertyType.ObjectReference)
                        {
                            continue;
                        }

                        MenuUIProvider provider = property.objectReferenceValue as MenuUIProvider;

                        if (provider != null && !providers.Contains(provider))
                        {
                            providers.Add(provider);
                        }
                    }
                }
            }

            return providers;
        }
    }
}
