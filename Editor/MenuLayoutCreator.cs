using System;
using System.IO;
using RPGFramework.Menu.SharedTypes.Constants;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using PackageInfo = UnityEditor.PackageManager.PackageInfo;

namespace RPGFramework.Menu.Editor
{
    /// <summary>
    /// Makes the menus' layouts in the project from the Menu Sample's, as the game's own files, with the menu
    /// stylesheet they share: found by its first line wherever it is, or made beside them when the project has none.
    /// </summary>
    internal static class MenuLayoutCreator
    {
        private const string MENU_PATH       = "Assets/Create/RPG Framework/Menu/Layouts/";
        private const string TEMPLATES       = "Samples~/Menu Sample/Layouts";
        private const string STYLESHEET      = "Menus.uss";
        private const string STYLESHEET_LINE = "/* RPG Framework menus */";
        private const string TEMPLATE_STYLE  = "<Style src=\"" + STYLESHEET + "\"/>";

        private const string BEGIN      = "BeginMenu";
        private const string CONFIG     = "ConfigMenu";
        private const string LANGUAGE   = "LanguageMenu";
        private const string CONTROLS   = "ControlsMenu";
        private const string PARTY      = "PartyMenu";
        private const string SAVE       = "SaveMenu";
        private const string SLOT       = "SaveSlot";
        private const string STATUS     = "StatusMenu";
        private const string ITEM       = "ItemMenu";
        private const string ITEM_SLOT  = "ItemSlot";
        private const string MAGIC      = "MagicMenu";
        private const string MAGIC_SLOT = "MagicSlot";
        private const string EQUIP      = "EquipMenu";
        private const string EQUIP_SLOT = "EquipSlot";
        private const string PIECE_SLOT = "EquipmentSlot";
        private const string SHOP       = "ShopMenu";
        private const string SHOP_SLOT  = "ShopSlot";
        private const string SELECT     = "PartySelectMenu";
        private const string NAME_ENTRY = "NameEntryMenu";
        private const string CODEX      = "CodexMenu";
        private const string CODEX_SLOT = "CodexSlot";
        private const string SPOILS     = "SpoilsMenu";

        [MenuItem(MENU_PATH + "Title Menu")]
        private static void CreateBeginMenu() => CreateOne(BEGIN);

        [MenuItem(MENU_PATH + "Settings Menu")]
        private static void CreateConfigMenu() => CreateOne(CONFIG);

        [MenuItem(MENU_PATH + "Language Menu")]
        private static void CreateLanguageMenu() => CreateOne(LANGUAGE);

        [MenuItem(MENU_PATH + "Controls Menu")]
        private static void CreateControlsMenu() => CreateOne(CONTROLS);

        [MenuItem(MENU_PATH + "Party Menu")]
        private static void CreatePartyMenu() => CreateOne(PARTY);

        [MenuItem(MENU_PATH + "Save Menu")]
        private static void CreateSaveMenu() => CreateOne(SAVE);

        [MenuItem(MENU_PATH + "Save Slot")]
        private static void CreateSaveSlot() => CreateOne(SLOT);

        [MenuItem(MENU_PATH + "Status Menu")]
        private static void CreateStatusMenu() => CreateOne(STATUS);

        [MenuItem(MENU_PATH + "Item Menu")]
        private static void CreateItemMenu() => CreateOne(ITEM);

        [MenuItem(MENU_PATH + "Item Slot")]
        private static void CreateItemSlot() => CreateOne(ITEM_SLOT);

        [MenuItem(MENU_PATH + "Magic Menu")]
        private static void CreateMagicMenu() => CreateOne(MAGIC);

        [MenuItem(MENU_PATH + "Magic Slot")]
        private static void CreateMagicSlot() => CreateOne(MAGIC_SLOT);

        [MenuItem(MENU_PATH + "Equip Menu")]
        private static void CreateEquipMenu() => CreateOne(EQUIP);

        [MenuItem(MENU_PATH + "Equip Slot")]
        private static void CreateEquipSlot() => CreateOne(EQUIP_SLOT);

        [MenuItem(MENU_PATH + "Equipment Slot")]
        private static void CreateEquipmentSlot() => CreateOne(PIECE_SLOT);

        [MenuItem(MENU_PATH + "Shop Menu")]
        private static void CreateShopMenu() => CreateOne(SHOP);

        [MenuItem(MENU_PATH + "Shop Slot")]
        private static void CreateShopSlot() => CreateOne(SHOP_SLOT);

        [MenuItem(MENU_PATH + "Party Select")]
        private static void CreatePartySelectMenu() => CreateOne(SELECT);

        [MenuItem(MENU_PATH + "Name Entry")]
        private static void CreateNameEntryMenu() => CreateOne(NAME_ENTRY);

        [MenuItem(MENU_PATH + "Codex Menu")]
        private static void CreateCodexMenu() => CreateOne(CODEX);

        [MenuItem(MENU_PATH + "Codex Slot")]
        private static void CreateCodexSlot() => CreateOne(CODEX_SLOT);

        [MenuItem(MENU_PATH + "Victory Screens")]
        private static void CreateSpoilsMenu() => CreateOne(SPOILS);

        /// <summary>Every layout, and a Menu UI Provider holding them.</summary>
        [MenuItem(MENU_PATH + "All Menus")]
        private static void CreateAll()
        {
            string         folder     = SelectedFolder();
            string         stylesheet = FindOrCreateStylesheet(folder);
            MenuUIProvider provider   = ScriptableObject.CreateInstance<MenuUIProvider>();
            string         path       = AssetDatabase.GenerateUniqueAssetPath($"{folder}/Menu UI Provider.asset");

            AssetDatabase.CreateAsset(provider, path);

            SerializedObject   serialized = new SerializedObject(provider);
            SerializedProperty layouts    = serialized.FindProperty("m_Layouts");
            VisualTreeAsset    saveSlots  = Create(SAVE, folder, stylesheet);

            layouts.arraySize = 16;

            SetLayout(layouts, 0, MenuIds.BEGIN, Create(BEGIN, folder, stylesheet));
            SetLayout(layouts, 1, MenuIds.CONFIG, Create(CONFIG, folder, stylesheet));
            SetLayout(layouts, 2, MenuIds.LANGUAGE, Create(LANGUAGE, folder, stylesheet));
            SetLayout(layouts, 3, MenuIds.CONTROLS, Create(CONTROLS, folder, stylesheet));
            SetLayout(layouts, 4, MenuIds.PARTY, Create(PARTY, folder, stylesheet));
            SetLayout(layouts, 5, MenuIds.SAVE, saveSlots);
            SetLayout(layouts, 6, MenuIds.LOAD, saveSlots);
            SetLayout(layouts, 7, MenuIds.STATUS, Create(STATUS, folder, stylesheet));
            SetLayout(layouts, 8, MenuIds.ITEM, Create(ITEM, folder, stylesheet));
            SetLayout(layouts, 9, MenuIds.MAGIC, Create(MAGIC, folder, stylesheet));
            SetLayout(layouts, 10, MenuIds.EQUIP, Create(EQUIP, folder, stylesheet));
            SetLayout(layouts, 11, MenuIds.SHOP, Create(SHOP, folder, stylesheet));
            SetLayout(layouts, 12, MenuIds.PARTY_SELECT, Create(SELECT, folder, stylesheet));
            SetLayout(layouts, 13, MenuIds.NAME_ENTRY, Create(NAME_ENTRY, folder, stylesheet));
            SetLayout(layouts, 14, MenuIds.CODEX, Create(CODEX, folder, stylesheet));
            SetLayout(layouts, 15, MenuIds.SPOILS, Create(SPOILS, folder, stylesheet));

            serialized.FindProperty("m_SaveSlot").objectReferenceValue      = Create(SLOT, folder, stylesheet);
            serialized.FindProperty("m_ItemSlot").objectReferenceValue      = Create(ITEM_SLOT, folder, stylesheet);
            serialized.FindProperty("m_MagicSlot").objectReferenceValue     = Create(MAGIC_SLOT, folder, stylesheet);
            serialized.FindProperty("m_EquipSlot").objectReferenceValue     = Create(EQUIP_SLOT, folder, stylesheet);
            serialized.FindProperty("m_EquipmentSlot").objectReferenceValue = Create(PIECE_SLOT, folder, stylesheet);
            serialized.FindProperty("m_ShopSlot").objectReferenceValue      = Create(SHOP_SLOT, folder, stylesheet);
            serialized.FindProperty("m_CodexSlot").objectReferenceValue     = Create(CODEX_SLOT, folder, stylesheet);
            serialized.ApplyModifiedPropertiesWithoutUndo();

            AssetDatabase.SaveAssets();
            Show(provider);
        }

        private static void SetLayout(SerializedProperty layouts, int index, string menu, VisualTreeAsset layout)
        {
            SerializedProperty entry = layouts.GetArrayElementAtIndex(index);

            entry.FindPropertyRelative("m_Menu").stringValue           = menu;
            entry.FindPropertyRelative("m_Layout").objectReferenceValue = layout;
        }

        private static void CreateOne(string template)
        {
            string folder = SelectedFolder();

            Show(Create(template, folder, FindOrCreateStylesheet(folder)));
        }

        private static VisualTreeAsset Create(string template, string folder, string stylesheet)
        {
            string path   = AssetDatabase.GenerateUniqueAssetPath($"{folder}/{template}.uxml");
            string layout = File.ReadAllText(TemplatePath(template + ".uxml"));

            layout = layout.Replace(TEMPLATE_STYLE, $"<Style src=\"{RelativePath(folder, stylesheet)}\"/>");

            File.WriteAllText(path, layout);
            AssetDatabase.ImportAsset(path);

            return AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(path);
        }

        private static string FindOrCreateStylesheet(string folder)
        {
            string[] guids = AssetDatabase.FindAssets("t:" + nameof(StyleSheet), new[] { "Assets" });

            for (int i = 0; i < guids.Length; i++)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[i]);

                using StreamReader reader = new StreamReader(path);

                if (reader.ReadLine() == STYLESHEET_LINE)
                {
                    return path;
                }
            }

            string created = AssetDatabase.GenerateUniqueAssetPath($"{folder}/{STYLESHEET}");

            File.Copy(TemplatePath(STYLESHEET), created);
            AssetDatabase.ImportAsset(created);

            return created;
        }

        private static string TemplatePath(string file)
        {
            PackageInfo package = PackageInfo.FindForAssembly(typeof(MenuUIProvider).Assembly);

            return Path.Combine(package.resolvedPath, TEMPLATES, file);
        }

        private static string SelectedFolder()
        {
            string path = AssetDatabase.GetAssetPath(Selection.activeObject);

            if (string.IsNullOrEmpty(path) || !path.StartsWith("Assets", StringComparison.Ordinal))
            {
                return "Assets";
            }

            return AssetDatabase.IsValidFolder(path) ? path : Path.GetDirectoryName(path).Replace('\\', '/');
        }

        // A UXML style sheet's src may be relative to the layout, which keeps working as the two move together.
        private static string RelativePath(string fromFolder, string toFile)
        {
            Uri from = new Uri(Path.GetFullPath(fromFolder) + Path.DirectorySeparatorChar);
            Uri to   = new Uri(Path.GetFullPath(toFile));

            return Uri.UnescapeDataString(from.MakeRelativeUri(to).ToString());
        }

        private static void Show(UnityEngine.Object asset)
        {
            Selection.activeObject = asset;
            EditorGUIUtility.PingObject(asset);
        }
    }
}
