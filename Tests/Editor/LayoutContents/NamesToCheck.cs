using System;
using System.Collections.Generic;
using RPGFramework.Battle.SharedTypes;
using RPGFramework.Core.Memory;
using RPGFramework.Menu.Editor;
using RPGFramework.Menu.SharedTypes.Constants;
using RPGFramework.Menu.SubMenus.UI;
using RPGFramework.Menu.UI;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace RPGFramework.Menu.Tests.LayoutContents
{
    /// <summary>
    /// A project's names as the Menu Sample's are: the framework's menus, the title's commands and the Item menu's Use, a
    /// new variable map holding the variables the framework requires, one help key of the party menu's, an
    /// item database declaring two kinds, a Codex Database declaring one category, one quality level, texts with nothing
    /// wrong, enemies giving experience and one other kind of points, and an icon for every status unless one is named. No menu's UI is known unless one is named, so only what a test asks for is checked of a layout's elements.
    /// </summary>
    internal sealed class NamesToCheck
    {
        internal const string HELP = "PartyMenu/SaveHelp";

        internal const string RECOVERY = "Recovery";

        internal const string KEY = "Key";

        internal const string BESTIARY = "Bestiary";

        internal const string QUALITY = "Quality";

        internal const string ABILITY_POINTS = "AbilityPoints";

        private readonly VariableMapAsset m_Map;
        private readonly FakeMenuTexts    m_Texts;
        private readonly LayoutNames      m_Names;

        internal NamesToCheck() : this(null, null)
        {
        }

        /// <param name="menu">A menu whose UI is known.</param>
        /// <param name="ui">The class of its UI.</param>
        internal NamesToCheck(string menu, Type ui) : this(menu, ui, false, false, new string[0], 0)
        {
        }

        /// <param name="itemsHaveNotices">Whether an item has something for the Item menu to say.</param>
        /// <param name="spellsHaveNotices">Whether a spell has something for the Magic menu to say.</param>
        internal NamesToCheck(bool itemsHaveNotices, bool spellsHaveNotices) : this(null, null, itemsHaveNotices, spellsHaveNotices, new string[0], 0)
        {
        }

        /// <param name="statusesWithoutIcon">The statuses that have no icon.</param>
        internal NamesToCheck(string[] statusesWithoutIcon) : this(null, null, false, false, statusesWithoutIcon, 0)
        {
        }

        /// <param name="mostParties">The most parties party select is opened for.</param>
        internal NamesToCheck(int mostParties) : this(null, null, false, false, new string[0], mostParties)
        {
        }

        private NamesToCheck(string menu, Type ui, bool itemsHaveNotices, bool spellsHaveNotices, string[] statusesWithoutIcon, int mostParties)
        {
            Type[] uis = new Type[MenusToCheck.Framework.Length];

            for (int i = 0; i < uis.Length; i++)
            {
                uis[i] = MenusToCheck.Framework[i].Name == menu ? ui : null;
            }

            m_Map = ScriptableObject.CreateInstance<VariableMapAsset>();

            DeclaredMenuCommand[] commands =
            {
                new DeclaredMenuCommand(nameof(IBeginMenu.NewGame), MenuIds.BEGIN),
                new DeclaredMenuCommand(nameof(IBeginMenu.Quit), MenuIds.BEGIN),
                new DeclaredMenuCommand(nameof(IItemMenu.Use), MenuIds.ITEM)
            };

            m_Texts = new FakeMenuTexts(HELP);
            m_Names = new LayoutNames(MenusToCheck.Framework, uis, commands, new[] { m_Map }, new[] { RECOVERY, KEY }, new[] { BESTIARY }, new[] { QUALITY }, m_Texts, itemsHaveNotices, spellsHaveNotices, statusesWithoutIcon, new[] { SpoilsPoints.EXPERIENCE, ABILITY_POINTS }, mostParties);
        }

        internal LayoutNames Names => m_Names;

        internal FakeMenuTexts Texts => m_Texts;

        /// <summary>The problems of a layout of <paramref name="menu" /> holding <paramref name="elements" />.</summary>
        internal List<string> CheckEntries(string menu, params VisualElement[] elements)
        {
            List<string> problems = new List<string>();

            MenuLayoutContentsCheck.CheckEntries(menu, menu, LayoutOf(elements), m_Names, problems);

            return problems;
        }

        /// <summary>The problems of a save slot's layout holding <paramref name="elements" />.</summary>
        internal List<string> CheckSaveSlot(params VisualElement[] elements)
        {
            List<string> problems = new List<string>();

            MenuLayoutContentsCheck.CheckSaveSlot("Slot", LayoutOf(elements), m_Names, problems);

            return problems;
        }

        /// <summary>The problems of the party members a layout holding <paramref name="elements" /> shows.</summary>
        internal List<string> CheckMembers(params VisualElement[] elements) => CheckMembersIn(null, elements);

        /// <summary>The problems of the party members the layout of <paramref name="menu" /> holding <paramref name="elements" /> shows.</summary>
        internal List<string> CheckMembersIn(string menu, params VisualElement[] elements)
        {
            List<string> problems = new List<string>();

            MenuLayoutContentsCheck.CheckMembers("Layout", menu, LayoutOf(elements), m_Names, problems);

            return problems;
        }

        /// <summary>The problems of a menu layout holding <paramref name="elements" /> showing fewer joined members than the roster's records.</summary>
        internal List<string> CheckJoinedCount(params VisualElement[] elements)
        {
            List<string> problems = new List<string>();

            MenuLayoutContentsCheck.CheckJoinedCount("Layout", LayoutOf(elements), m_Names, problems);

            return problems;
        }

        /// <summary>The problems of a layout of the framework's party select UI holding <paramref name="elements" />.</summary>
        internal List<string> CheckPartySelect(params VisualElement[] elements)
        {
            List<string> problems = new List<string>();

            MenuLayoutContentsCheck.CheckPartySelect("Layout", typeof(PartySelectMenuUI), LayoutOf(elements), m_Names, problems);

            return problems;
        }

        /// <summary>The problems of the party menu's layout holding <paramref name="elements" /> and an entry for Order.</summary>
        internal List<string> CheckOrder(params VisualElement[] elements)
        {
            List<string>  problems = new List<string>();
            VisualElement layout   = LayoutOf(elements);

            layout.Add(new MenuEntry { Command = nameof(IPartyMenu.Order) });

            MenuLayoutContentsCheck.CheckOrder("Layout", MenuIds.PARTY, layout, m_Names, problems);

            return problems;
        }

        /// <summary>The problems of a layout of the framework's name entry UI holding <paramref name="elements" />.</summary>
        internal List<string> CheckNameEntry(params VisualElement[] elements)
        {
            List<string> problems = new List<string>();

            MenuLayoutContentsCheck.CheckNameEntry("Layout", typeof(NameEntryMenuUI), LayoutOf(elements), m_Names, problems);

            return problems;
        }

        /// <summary>The problems of the notice in the layout of <paramref name="menu" /> holding <paramref name="elements" />.</summary>
        internal List<string> CheckNotice(string menu, params VisualElement[] elements)
        {
            List<string> problems = new List<string>();

            MenuLayoutContentsCheck.CheckNotice("Layout", menu, LayoutOf(elements), m_Names, problems);

            return problems;
        }

        /// <summary>The problems of what shows a battle's spoils in the layout of <paramref name="menu" /> holding <paramref name="elements" />.</summary>
        internal List<string> CheckSpoils(string menu, params VisualElement[] elements)
        {
            List<string> problems = new List<string>();

            MenuLayoutContentsCheck.CheckSpoils("Layout", menu, typeof(SpoilsMenuUI), LayoutOf(elements), m_Names, problems);

            return problems;
        }

        /// <summary>The problems of the help keys of the codex texts among <paramref name="elements" />.</summary>
        internal List<string> CheckCodexText(params VisualElement[] elements)
        {
            List<string> problems = new List<string>();

            MenuLayoutContentsCheck.CheckCodexTextKeys("Codex", LayoutOf(elements), m_Names, problems);

            return problems;
        }

        /// <summary>The problems of the texts a layout holding <paramref name="elements" /> shows.</summary>
        internal List<string> CheckTexts(params VisualElement[] elements)
        {
            List<string> problems = new List<string>();

            MenuTextsCheck.Check("Layout", LayoutOf(elements), m_Texts, problems);

            return problems;
        }

        internal void Destroy()
        {
            Object.DestroyImmediate(m_Map);
        }

        private static VisualElement LayoutOf(VisualElement[] elements)
        {
            VisualElement layout = new VisualElement();

            for (int i = 0; i < elements.Length; i++)
            {
                layout.Add(elements[i]);
            }

            return layout;
        }
    }
}
