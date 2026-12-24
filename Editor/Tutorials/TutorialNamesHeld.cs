using System;
using System.Collections.Generic;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Editor.Dialogue;
using RPGFramework.Localisation.Editor;
using RPGFramework.Menu.SharedTypes;
using UnityEditor;

namespace RPGFramework.Menu.Editor
{
    /// <summary>
    /// What a tutorial may name, as the project holds it: the declared menus and what each can be opened on, everything the
    /// cursor can go to, the buttons, the scenarios, the sheets and the text.
    /// </summary>
    internal sealed class TutorialNamesHeld
    {
        internal IMenuNames Menus { get; }

        internal CursorNames Cursor { get; }

        internal IReadOnlyList<string> Buttons { get; }

        internal IReadOnlyList<string> CodexEntries { get; }

        internal IReadOnlyList<string> Scenarios { get; }

        internal IReadOnlyList<string> Sheets { get; }

        internal IMenuTextValidator Texts { get; }

        private readonly Func<MenuArgumentType, IReadOnlyList<string>> m_Arguments;

        /// <param name="menus">The declared menus.</param>
        /// <param name="arguments">The names a menu can be opened on, for each kind of argument that is one.</param>
        /// <param name="cursor">Everything the cursor can go to.</param>
        /// <param name="buttons">The buttons a tutorial can press.</param>
        /// <param name="codexEntries">The codex's entries, by name.</param>
        /// <param name="scenarios">The project's scenarios, by name.</param>
        /// <param name="sheets">The project's localisation sheets, by name.</param>
        /// <param name="texts">The project's text, by its keys.</param>
        internal TutorialNamesHeld(IMenuNames                                     menus,
                                   Func<MenuArgumentType, IReadOnlyList<string>> arguments,
                                   CursorNames                                    cursor,
                                   IReadOnlyList<string>                          buttons,
                                   IReadOnlyList<string>                          codexEntries,
                                   IReadOnlyList<string>                          scenarios,
                                   IReadOnlyList<string>                          sheets,
                                   IMenuTextValidator                             texts)
        {
            Menus        = menus;
            m_Arguments  = arguments;
            Cursor       = cursor;
            Buttons      = buttons;
            CodexEntries = codexEntries;
            Scenarios    = scenarios;
            Sheets       = sheets;
            Texts        = texts;
        }

        internal static TutorialNamesHeld FindInProject()
        {
            IScenarioLibrary scenarios = new ScenarioLibrary();

            return new TutorialNamesHeld(new DeclaredMenuNames(),
                                         ArgumentsInProject,
                                         CursorNames.FindInProject(),
                                         TutorialButtonNames.FindInProject(),
                                         ((ICodexNames)new CodexNames()).Entries,
                                         scenarios.FindNames(),
                                         SheetsInProject(),
                                         new MenuTextValidator());
        }

        internal bool CanBeOpenedOn(MenuArgumentType opensOn, string name)
        {
            IReadOnlyList<string> names = m_Arguments(opensOn);

            return Holds(names, name);
        }

        internal static bool Holds(IReadOnlyList<string> names, string name)
        {
            for (int i = 0; i < names.Count; i++)
            {
                if (names[i] == name)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>The names a menu can be opened on; none for one opened on nothing or on a number.</summary>
        internal static IReadOnlyList<string> ArgumentsInProject(MenuArgumentType opensOn)
        {
            switch (opensOn)
            {
                case MenuArgumentType.Character:
                    return ((ICharacterNames)new CharacterNames()).Names;
                case MenuArgumentType.Shop:
                    return ((IShopNames)new ShopNames()).Names;
                case MenuArgumentType.CodexEntry:
                    return CodexPages(new CodexNames());
                default:
                    return Array.Empty<string>();
            }
        }

        private static string[] CodexPages(ICodexNames codex)
        {
            string[] pages = new string[codex.Categories.Count + codex.Entries.Count];

            for (int i = 0; i < pages.Length; i++)
            {
                pages[i] = i < codex.Categories.Count ? codex.Categories[i] : codex.Entries[i - codex.Categories.Count];
            }

            return pages;
        }

        private static string[] SheetsInProject()
        {
            string[] guids  = AssetDatabase.FindAssets("t:" + nameof(LocalisationSheetAsset));
            string[] sheets = new string[guids.Length];

            for (int i = 0; i < guids.Length; i++)
            {
                sheets[i] = AssetDatabase.LoadAssetAtPath<LocalisationSheetAsset>(AssetDatabase.GUIDToAssetPath(guids[i])).SheetName;
            }

            return sheets;
        }
    }
}
