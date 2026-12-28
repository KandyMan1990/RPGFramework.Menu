using System;
using System.Collections.Generic;
using RPGFramework.Menu.Editor;
using RPGFramework.Menu.SharedTypes;
using RPGFramework.Menu.SharedTypes.Constants;
using Unity.Scripting.LifecycleManagement;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace RPGFramework.Menu.Tests
{
    /// <summary>
    /// A Menu UI Provider as the Menu Sample's is: a layout for each of the framework's menus, under the names they are
    /// declared by and opened on what they declare, a save slot, an item slot, a magic slot, the Equip menu's two and a shop slot, authored through the
    /// inspector's serialized properties.
    /// </summary>
    [NoAutoStaticsCleanup]
    internal sealed class MenusToCheck
    {
        internal const string BESTIARY = "Bestiary";

        // A layout holding an entry that opens the Bestiary.
        private const string OPENS_BESTIARY = "Packages/com.rpgframework.menu/Tests/Editor/Layouts/OpensBestiary.uxml";

        internal static readonly DeclaredMenu[] Framework =
        {
            new DeclaredMenu(MenuIds.BEGIN, typeof(IBeginMenu)),
            new DeclaredMenu(MenuIds.CODEX, typeof(ICodexMenu), MenuArgumentType.CodexEntry),
            new DeclaredMenu(MenuIds.CONFIG, typeof(IConfigMenu)),
            new DeclaredMenu(MenuIds.CONTROLS, typeof(IControlsMenu)),
            new DeclaredMenu(MenuIds.EQUIP, typeof(IEquipMenu)),
            new DeclaredMenu(MenuIds.ITEM, typeof(IItemMenu)),
            new DeclaredMenu(MenuIds.LANGUAGE, typeof(ILanguageMenu)),
            new DeclaredMenu(MenuIds.LOAD, typeof(ILoadMenu)),
            new DeclaredMenu(MenuIds.MAGIC, typeof(IMagicMenu)),
            new DeclaredMenu(MenuIds.NAME_ENTRY, typeof(INameEntryMenu), MenuArgumentType.Character),
            new DeclaredMenu(MenuIds.PARTY, typeof(IPartyMenu)),
            new DeclaredMenu(MenuIds.PARTY_SELECT, typeof(IPartySelectMenu)),
            new DeclaredMenu(MenuIds.SAVE, typeof(ISaveMenu)),
            new DeclaredMenu(MenuIds.SHOP, typeof(IShopMenu), MenuArgumentType.Shop),
            new DeclaredMenu(MenuIds.SPOILS, typeof(ISpoilsMenu)),
            new DeclaredMenu(MenuIds.STATUS, typeof(IStatusMenu))
        };

        private readonly MenuUIProvider  m_Provider;
        private readonly VisualTreeAsset m_Layout;

        internal MenusToCheck()
        {
            m_Provider = ScriptableObject.CreateInstance<MenuUIProvider>();
            m_Layout   = ScriptableObject.CreateInstance<VisualTreeAsset>();

            m_Provider.name = "Menu UI Provider";

            SerializedObject serialized = new SerializedObject(m_Provider);

            serialized.FindProperty("m_SaveSlot").objectReferenceValue      = m_Layout;
            serialized.FindProperty("m_ItemSlot").objectReferenceValue      = m_Layout;
            serialized.FindProperty("m_MagicSlot").objectReferenceValue     = m_Layout;
            serialized.FindProperty("m_EquipSlot").objectReferenceValue     = m_Layout;
            serialized.FindProperty("m_EquipmentSlot").objectReferenceValue = m_Layout;
            serialized.FindProperty("m_ShopSlot").objectReferenceValue      = m_Layout;
            serialized.FindProperty("m_CodexSlot").objectReferenceValue     = m_Layout;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            for (int i = 0; i < Framework.Length; i++)
            {
                AddLayout(Framework[i].Name);
            }
        }

        internal MenuUIProvider Provider => m_Provider;

        /// <summary>The layout every menu, and each slot, is given.</summary>
        internal VisualTreeAsset Layout => m_Layout;

        /// <summary>A layout whose one entry opens the Bestiary.</summary>
        internal static VisualTreeAsset OpensBestiary => AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(OPENS_BESTIARY);

        internal void AddLayout(string menu)
        {
            SerializedObject   serialized = new SerializedObject(m_Provider);
            SerializedProperty layouts    = serialized.FindProperty("m_Layouts");
            int                index      = layouts.arraySize;

            layouts.arraySize++;
            layouts.GetArrayElementAtIndex(index).FindPropertyRelative("m_Menu").stringValue           = menu;
            layouts.GetArrayElementAtIndex(index).FindPropertyRelative("m_Layout").objectReferenceValue = m_Layout;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        internal void SetLayout(string menu, VisualTreeAsset layout)
        {
            SerializedObject   serialized = new SerializedObject(m_Provider);
            SerializedProperty layouts    = serialized.FindProperty("m_Layouts");

            layouts.GetArrayElementAtIndex(MenuLayoutsCheck.IndexOf(layouts, menu)).FindPropertyRelative("m_Layout").objectReferenceValue = layout;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        internal void RemoveLayout(string menu)
        {
            SerializedObject   serialized = new SerializedObject(m_Provider);
            SerializedProperty layouts    = serialized.FindProperty("m_Layouts");

            layouts.DeleteArrayElementAtIndex(MenuLayoutsCheck.IndexOf(layouts, menu));
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        internal void SetSaveSlot(VisualTreeAsset slot)
        {
            SerializedObject serialized = new SerializedObject(m_Provider);

            serialized.FindProperty("m_SaveSlot").objectReferenceValue = slot;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        internal void RemoveSaveSlot()
        {
            RemoveSlot("m_SaveSlot");
        }

        internal void RemoveItemSlot()
        {
            RemoveSlot("m_ItemSlot");
        }

        internal void RemoveMagicSlot()
        {
            RemoveSlot("m_MagicSlot");
        }

        internal void RemoveEquipSlot()
        {
            RemoveSlot("m_EquipSlot");
        }

        internal void RemoveShopSlot()
        {
            RemoveSlot("m_ShopSlot");
        }

        internal void RemoveCodexSlot()
        {
            RemoveSlot("m_CodexSlot");
        }

        /// <summary>
        /// The provider's problems, against the framework's menus and any more declared, in a project with no shop and
        /// nothing else opening a menu.
        /// </summary>
        internal List<string> CheckLayouts(params DeclaredMenu[] more)
        {
            List<string> problems = new List<string>();

            MenuLayoutsCheck.Check(m_Provider, With(more), Array.Empty<string>(), Array.Empty<string>(), problems);

            return problems;
        }

        /// <summary>The provider's problems, against the framework's menus, in a project with these shops.</summary>
        internal List<string> CheckLayoutsWithShops(params string[] shops)
        {
            List<string> problems = new List<string>();

            MenuLayoutsCheck.Check(m_Provider, Framework, shops, Array.Empty<string>(), problems);

            return problems;
        }

        /// <summary>
        /// The provider's problems, against the framework's menus and any more declared, in a project where another
        /// module opens <paramref name="opened" />, as its editor's <c>IOpenedMenuNames</c> would list it.
        /// </summary>
        internal List<string> CheckLayoutsOpenedElsewhere(string opened, params DeclaredMenu[] more)
        {
            List<string> problems = new List<string>();

            MenuLayoutsCheck.Check(m_Provider, With(more), Array.Empty<string>(), new[] { opened }, problems);

            return problems;
        }

        /// <summary>The database's problems, against the framework's menus and any more declared.</summary>
        internal static List<string> CheckDatabase(IMenuDatabase database, IMenuUIProvider provider, params DeclaredMenu[] more)
        {
            List<string> problems = new List<string>();

            MenuDatabaseCheck.Check(database, provider, With(more), problems);

            return problems;
        }

        internal void Destroy()
        {
            Object.DestroyImmediate(m_Provider);
            Object.DestroyImmediate(m_Layout);
        }

        private void RemoveSlot(string property)
        {
            SerializedObject serialized = new SerializedObject(m_Provider);

            serialized.FindProperty(property).objectReferenceValue = null;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static DeclaredMenu[] With(DeclaredMenu[] more)
        {
            DeclaredMenu[] declared = new DeclaredMenu[Framework.Length + more.Length];

            Framework.CopyTo(declared, 0);
            more.CopyTo(declared, Framework.Length);

            return declared;
        }
    }
}
