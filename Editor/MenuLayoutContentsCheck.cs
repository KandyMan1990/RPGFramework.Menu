using System;
using System.Collections.Generic;
using System.Reflection;
using RPGFramework.Battle.SharedTypes;
using RPGFramework.Core.Memory;
using RPGFramework.Menu.SharedTypes;
using RPGFramework.Menu.SharedTypes.Constants;
using RPGFramework.Menu.SubMenus.UI;
using RPGFramework.Menu.UI;
using Unity.Mathematics;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Editor
{
    /// <summary>
    /// What a Menu UI Provider's layouts name that the project does not hold — an entry's menu, command, variables, help
    /// key and, on the Item menu's, kinds, a menu opened on something an entry cannot give it, on the Codex menu's, a category and its page's help, the persistent values its save slot shows, and the party's slots and fields its members show — the
    /// elements each menu's UI finds by name that its layout lacks, the notice an item's or a spell's words need, what its texts cannot show
    /// (<see cref="MenuTextsCheck" />), and an item slot's elements outside the item slot, as a
    /// spell slot's outside the magic slot, an equip slot's outside the equip slot, a piece's outside both of the Equip
    /// menu's slots, a codex slot's outside the codex slot and the Codex menu and the victory screens' outside theirs. The UI
    /// Builder offers each name from a list, but nothing notices one gone since — a menu renamed, a
    /// variable or key removed, a layout given to another menu, an element renamed, the file edited by hand — and in play
    /// each is a menu that throws as it opens, or a choice that does nothing.
    /// </summary>
    internal static class MenuLayoutContentsCheck
    {
        private const BindingFlags FIELDS = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

        // Every kana's UTF-8 size, and nearly every Chinese character's: the most a letter of a name needs.
        private const int LETTER_BYTES = 3;

        internal static void Check(MenuUIProvider provider, LayoutNames names, List<string> problems)
        {
            SerializedObject   serialized = new SerializedObject(provider);
            SerializedProperty layouts    = serialized.FindProperty("m_Layouts");

            for (int i = 0; i < layouts.arraySize; i++)
            {
                string          menu   = MenuLayoutsCheck.Name(layouts, i);
                VisualTreeAsset layout = MenuLayoutsCheck.Layout(layouts, i) as VisualTreeAsset;

                // A layout no menu declares is the structural check's to report; its commands would all be wrong here.
                if (layout == null || !names.IsMenu(menu))
                {
                    continue;
                }

                string        where    = $"{layout.name} ({menu})";
                VisualElement instance = layout.Instantiate();
                Type          ui       = names.UIOf(menu);

                CheckEntries(where, menu, instance, names, problems);
                CheckMembers(where, menu, instance, names, problems);
                CheckJoinedCount(where, instance, names, problems);
                CheckPartySelect(where, ui, instance, names, problems);
                CheckOrder(where, menu, instance, names, problems);
                CheckNameEntry(where, ui, instance, names, problems);
                CheckCodexCategories(where, ui, instance, problems);
                CheckCodexTextKeys(where, instance, names, problems);
                CheckItemSlotElements(where, instance, problems);
                CheckSpellSlotElements(where, instance, problems);
                CheckEquipSlotElements(where, instance, problems);
                CheckEquipmentElements(where, instance, problems);
                CheckShopSlotElements(where, instance, problems);
                CheckWornEquipment(where, menu, instance, problems);
                CheckShopLines(where, menu, instance, problems);
                CheckSpoils(where, menu, ui, instance, names, problems);
                CheckNotice(where, menu, instance, names, problems);
                MenuTextsCheck.Check(where, instance, names.Texts, problems);

                if (menu != MenuIds.CODEX)
                {
                    CheckCodexSlotElements(where, instance, problems);
                }

                if (ui != null)
                {
                    CheckElements(where, ui, instance, problems);
                }
            }

            VisualTreeAsset slot      = serialized.FindProperty("m_SaveSlot").objectReferenceValue as VisualTreeAsset;
            VisualTreeAsset itemSlot  = serialized.FindProperty("m_ItemSlot").objectReferenceValue as VisualTreeAsset;
            VisualTreeAsset magicSlot = serialized.FindProperty("m_MagicSlot").objectReferenceValue as VisualTreeAsset;
            VisualTreeAsset equipSlot = serialized.FindProperty("m_EquipSlot").objectReferenceValue as VisualTreeAsset;
            VisualTreeAsset pieceSlot = serialized.FindProperty("m_EquipmentSlot").objectReferenceValue as VisualTreeAsset;
            VisualTreeAsset shopSlot  = serialized.FindProperty("m_ShopSlot").objectReferenceValue as VisualTreeAsset;
            VisualTreeAsset codexSlot = serialized.FindProperty("m_CodexSlot").objectReferenceValue as VisualTreeAsset;

            if (slot != null)
            {
                string        where    = $"{slot.name} (the save slot)";
                VisualElement instance = slot.Instantiate();

                MenuTextsCheck.Check(where, instance, names.Texts, problems);
                CheckSaveSlot(where, instance, names, problems);
                CheckMembers(where, null, instance, names, problems);
                CheckItemSlotElements(where, instance, problems);
                CheckSpellSlotElements(where, instance, problems);
                CheckEquipSlotElements(where, instance, problems);
                CheckEquipmentElements(where, instance, problems);
                CheckShopSlotElements(where, instance, problems);
                CheckCodexSlotElements(where, instance, problems);
                CheckWornEquipment(where, null, instance, problems);
                CheckShopLines(where, null, instance, problems);
                CheckSpoils(where, null, null, instance, names, problems);
            }

            if (itemSlot != null)
            {
                string        where    = $"{itemSlot.name} (the item slot)";
                VisualElement instance = itemSlot.Instantiate();

                MenuTextsCheck.Check(where, instance, names.Texts, problems);
                CheckSpellSlotElements(where, instance, problems);
                CheckEquipSlotElements(where, instance, problems);
                CheckEquipmentElements(where, instance, problems);
                CheckShopSlotElements(where, instance, problems);
                CheckCodexSlotElements(where, instance, problems);
            }

            if (magicSlot != null)
            {
                string        where    = $"{magicSlot.name} (the magic slot)";
                VisualElement instance = magicSlot.Instantiate();

                MenuTextsCheck.Check(where, instance, names.Texts, problems);
                CheckItemSlotElements(where, instance, problems);
                CheckEquipSlotElements(where, instance, problems);
                CheckEquipmentElements(where, instance, problems);
                CheckShopSlotElements(where, instance, problems);
                CheckCodexSlotElements(where, instance, problems);
            }

            if (equipSlot != null)
            {
                string        where    = $"{equipSlot.name} (the equip slot)";
                VisualElement instance = equipSlot.Instantiate();

                MenuTextsCheck.Check(where, instance, names.Texts, problems);
                CheckItemSlotElements(where, instance, problems);
                CheckSpellSlotElements(where, instance, problems);
                CheckShopSlotElements(where, instance, problems);
                CheckCodexSlotElements(where, instance, problems);
            }

            if (pieceSlot != null)
            {
                string        where    = $"{pieceSlot.name} (the equipment slot)";
                VisualElement instance = pieceSlot.Instantiate();

                MenuTextsCheck.Check(where, instance, names.Texts, problems);
                CheckItemSlotElements(where, instance, problems);
                CheckSpellSlotElements(where, instance, problems);
                CheckEquipSlotElements(where, instance, problems);
                CheckShopSlotElements(where, instance, problems);
                CheckCodexSlotElements(where, instance, problems);
            }

            if (shopSlot != null)
            {
                string        where    = $"{shopSlot.name} (the shop slot)";
                VisualElement instance = shopSlot.Instantiate();

                MenuTextsCheck.Check(where, instance, names.Texts, problems);
                CheckItemSlotElements(where, instance, problems);
                CheckSpellSlotElements(where, instance, problems);
                CheckEquipSlotElements(where, instance, problems);
                CheckEquipmentElements(where, instance, problems);
                CheckCodexSlotElements(where, instance, problems);
            }

            if (codexSlot != null)
            {
                string        where    = $"{codexSlot.name} (the codex slot)";
                VisualElement instance = codexSlot.Instantiate();

                MenuTextsCheck.Check(where, instance, names.Texts, problems);
                CheckItemSlotElements(where, instance, problems);
                CheckSpellSlotElements(where, instance, problems);
                CheckEquipSlotElements(where, instance, problems);
                CheckEquipmentElements(where, instance, problems);
                CheckShopSlotElements(where, instance, problems);
            }
        }

        /// <summary>The problems of the entries in <paramref name="layout" />, the layout of <paramref name="menu" />.</summary>
        internal static void CheckEntries(string where, string menu, VisualElement layout, LayoutNames names, List<string> problems)
        {
            List<MenuEntry> entries = layout.Query<MenuEntry>().ToList();

            for (int i = 0; i < entries.Count; i++)
            {
                MenuEntry entry    = entries[i];
                string    which    = $"{where}: the entry {Describe(entry, i)}";
                bool      opens    = !string.IsNullOrEmpty(entry.Opens);
                bool      commands = !string.IsNullOrEmpty(entry.Command);

                if (opens && !names.IsMenu(entry.Opens))
                {
                    problems.Add($"{which} opens '{entry.Opens}', which no menu declares");
                }

                MenuArgumentType argument = opens ? names.ArgumentOf(entry.Opens) : MenuArgumentType.None;

                // The codex and party select may be opened on nothing.
                if (argument != MenuArgumentType.None && argument != MenuArgumentType.CodexEntry && argument != MenuArgumentType.PartyCount)
                {
                    problems.Add($"{which} opens '{entry.Opens}', which is opened on {OpenedOn(argument)}, but an entry cannot give one: open it from a field's script with OPEN_MENU, or from a menu of your own, which sets IMenuArgsStore before it pushes it");
                }

                if (commands && !names.Declares(menu, entry.Command))
                {
                    problems.Add($"{which} names the command '{entry.Command}', which {menu} does not declare with [MenuCommand]");
                }

                if (opens && commands)
                {
                    problems.Add($"{which} both opens a menu and names a command: choosing it opens the menu, and the command never runs");
                }

                if (entry.ChoosesMember && !opens)
                {
                    problems.Add($"{which} chooses a party member but opens no menu to show them in");
                }
                else if (entry.ChoosesMember && layout.Q<PartyMember>() == null)
                {
                    problems.Add($"{which} chooses a party member, but the layout has no {nameof(PartyMember)} to choose");
                }

                if (entry.When != null && names.HasVariableMap)
                {
                    for (int j = 0; j < entry.When.Length; j++)
                    {
                        string problem = names.ProblemWithWhen(entry.When[j]);

                        if (problem != null)
                        {
                            problems.Add($"{which} {problem}");
                        }
                    }
                }

                if (!string.IsNullOrEmpty(entry.Help))
                {
                    CheckKey(which, "help", entry.Help, names, problems);
                }

                ItemMenuEntry itemEntry = entry as ItemMenuEntry;

                if (itemEntry != null)
                {
                    CheckKinds(which, itemEntry, names, problems);
                }

                CodexMenuEntry codexEntry = entry as CodexMenuEntry;

                if (codexEntry != null)
                {
                    CheckCategory(which, codexEntry, names, problems);
                }

                CheckDisplay(which, entry, names, problems);
            }
        }

        /// <summary>
        /// The problems of the elements <paramref name="ui" /> finds in <paramref name="layout" /> by name: each field it
        /// marks with <see cref="LayoutElementAttribute" />, as its code looks the element up. One needed only for a command
        /// is checked only where an entry of the layout names that command.
        /// </summary>
        internal static void CheckElements(string where, Type ui, VisualElement layout, List<string> problems)
        {
            List<MenuEntry> entries = layout.Query<MenuEntry>().ToList();

            for (Type type = ui; type != null; type = type.BaseType)
            {
                FieldInfo[] fields = type.GetFields(FIELDS);

                for (int i = 0; i < fields.Length; i++)
                {
                    LayoutElementAttribute element = fields[i].GetCustomAttribute<LayoutElementAttribute>(false);

                    if (element == null || (element.ForCommand != null && !NamesCommand(entries, element.ForCommand)))
                    {
                        continue;
                    }

                    if (string.IsNullOrEmpty(element.BoundProperty))
                    {
                        CheckElement(where, ui, element.Name, fields[i].FieldType, layout, problems);
                    }
                    else
                    {
                        CheckBinding(where, ui, element.Name, element.BoundProperty, fields[i].FieldType, layout, problems);
                    }
                }
            }
        }

        /// <summary>The problems of the values a save slot's layout shows.</summary>
        internal static void CheckSaveSlot(string where, VisualElement slot, LayoutNames names, List<string> problems)
        {
            if (!names.HasVariableMap)
            {
                return;
            }

            List<VisualElement> elements = slot.Query<VisualElement>().ToList();

            for (int i = 0; i < elements.Count; i++)
            {
                SaveSlotText     text     = elements[i] as SaveSlotText;
                SaveSlotNumber   number   = elements[i] as SaveSlotNumber;
                SaveSlotPlayTime playTime = elements[i] as SaveSlotPlayTime;

                if (text != null)
                {
                    CheckValue(where, nameof(SaveSlotText), text.Variable, true, names, problems);
                }
                else if (number != null)
                {
                    CheckValue(where, nameof(SaveSlotNumber), number.Variable, false, names, problems);
                }
                else if (playTime != null)
                {
                    CheckValue(where, nameof(SaveSlotPlayTime), playTime.Variable, false, names, problems);
                }
            }
        }

        /// <summary>
        /// The problems of the party members the layout of <paramref name="menu" /> shows, null for a save slot: each slot
        /// one the map's party holds, each place among those who have joined one its roster holds, or of the reserve one it
        /// could leave out of the party, counting one or the other, never both, each element inside a
        /// party member or the member a menu shows, neither inside the other, each number a change would make where a menu
        /// shows one, each field a number shows one of the roster's records, and statuses shown by their icons alone each
        /// with one.
        /// </summary>
        internal static void CheckMembers(string where, string menu, VisualElement layout, LayoutNames names, List<string> problems)
        {
            List<VisualElement> elements = layout.Query<VisualElement>().ToList();

            for (int i = 0; i < elements.Count; i++)
            {
                VisualElement     element = elements[i];
                PartyMember       member  = element as PartyMember;
                PartyMemberNumber number  = element as PartyMemberNumber;

                PartyMemberStatuses statuses = element as PartyMemberStatuses;

                if (member != null)
                {
                    if (member.Joined && member.Reserve)
                    {
                        problems.Add($"{where}: a {nameof(PartyMember)} is both joined and reserve, counting everyone who has joined and those outside the party at once");
                    }
                    else if (names.HasVariableMap)
                    {
                        CheckPlace(where, member, names, problems);
                    }

                    if (member.Party != 0 && (menu != MenuIds.PARTY_SELECT || member.Joined || member.Reserve))
                    {
                        problems.Add($"{where}: a {nameof(PartyMember)} is given party {member.Party}, which only a slot of a party in party select's layout has: every other menu shows the party being played");
                    }

                    if (member.GetFirstAncestorOfType<ChosenMember>() != null)
                    {
                        problems.Add($"{where}: a {nameof(PartyMember)} is inside a {nameof(ChosenMember)}: each shows a member of its own, so neither may hold the other");
                    }
                }
                else if ((element as ChosenMember) != null && element.GetFirstAncestorOfType<PartyMember>() != null)
                {
                    problems.Add($"{where}: a {nameof(ChosenMember)} is inside a {nameof(PartyMember)}: each shows a member of its own, so neither may hold the other");
                }
                else if ((element as IPartyMemberElement) != null)
                {
                    if (element.GetFirstAncestorOfType<PartyMember>() == null && element.GetFirstAncestorOfType<ChosenMember>() == null)
                    {
                        problems.Add($"{where}: a {element.GetType().Name} is not inside a {nameof(PartyMember)} or a {nameof(ChosenMember)}, which gives it the member it shows");
                    }
                    else if (number != null && names.HasVariableMap)
                    {
                        CheckField(where, nameof(PartyMemberNumber), number.Field, names, problems);
                    }
                    else if (statuses != null && string.IsNullOrEmpty(statuses.Sheet) && names.StatusesWithoutIcon.Count > 0)
                    {
                        problems.Add($"{where}: a {nameof(PartyMemberStatuses)} names no sheet, so it shows icons alone, and the Status Database gives {string.Join(", ", names.StatusesWithoutIcon)} none");
                    }
                }
                else if ((element as IPartyMemberChangeElement) != null)
                {
                    PartyMemberNumberChange change = element as PartyMemberNumberChange;
                    bool                    inShop = menu == MenuIds.SHOP && element.GetFirstAncestorOfType<PartyMember>() != null;

                    if (!inShop && element.GetFirstAncestorOfType<ChosenMember>() == null)
                    {
                        problems.Add($"{where}: a {element.GetType().Name} is not inside a {nameof(ChosenMember)}, or a {nameof(PartyMember)} of the Shop menu's, the members shown a change tried");
                    }
                    else if (change != null && names.HasVariableMap)
                    {
                        CheckField(where, nameof(PartyMemberNumberChange), change.Field, names, problems);
                    }
                }
            }
        }

        /// <summary>
        /// A menu layout whose joined party members are fewer than the roster's records: a member who joined after the last
        /// shown could never be chosen. A save slot is not checked, as nobody is chosen there.
        /// </summary>
        internal static void CheckJoinedCount(string where, VisualElement layout, LayoutNames names, List<string> problems)
        {
            if (!names.HasVariableMap)
            {
                return;
            }

            List<PartyMember> members = layout.Query<PartyMember>().ToList();
            int               joined  = 0;

            for (int i = 0; i < members.Count; i++)
            {
                if (members[i].Joined)
                {
                    joined++;
                }
            }

            int records = RosterRecords(names);

            if (joined > 0 && joined < records)
            {
                problems.Add($"{where}: it shows {joined} joined {nameof(PartyMember)}s, fewer than the {records} records of the map's {CoreVariables.ROSTER}, so a member who joined after the last shown could never be chosen");
            }
        }

        /// <summary>
        /// A layout of the framework's party select UI, <paramref name="ui" />, whose places are the party's slots and the
        /// reserve's, as a game's own UI may place them otherwise: a member for each of the map's
        /// slots, each once, in every party it shows, as many parties as anything opens it for, none who has joined, and the
        /// reserve's places numbered from 0, each once, as many as the roster could leave out of the party, its leader always
        /// in it; fewer, and a member past the last could never be chosen.
        /// </summary>
        internal static void CheckPartySelect(string where, Type ui, VisualElement layout, LayoutNames names, List<string> problems)
        {
            if (ui != typeof(PartySelectMenuUI))
            {
                return;
            }

            List<PartyMember> members  = layout.Query<PartyMember>().ToList();
            int               reserves = 0;
            int               parties  = 1;

            for (int i = 0; i < members.Count; i++)
            {
                if (members[i].Reserve)
                {
                    reserves++;
                }
                else
                {
                    parties = math.max(parties, members[i].Party + 1);
                }
            }

            if (parties < names.MostParties)
            {
                problems.Add($"{where}: it has places for {(parties == 1 ? "one party" : $"{parties} parties")}, and something opens it for {names.MostParties}: give it a {nameof(PartyMember)} for each slot of each, with its party's number");
            }

            int    slots        = names.HasVariableMap ? PartySlots(names) : 0;
            bool[] slotShown    = new bool[slots * parties];
            bool[] reserveShown = new bool[reserves];

            for (int i = 0; i < members.Count; i++)
            {
                PartyMember member = members[i];

                if (member.Joined)
                {
                    if (!member.Reserve)
                    {
                        problems.Add($"{where}: a joined {nameof(PartyMember)} is in party select's layout, whose places are the party's slots and the reserve's");
                    }
                }
                else if (member.Reserve)
                {
                    CheckReserveShownOnce(where, member.Place, reserveShown, problems);
                }
                else if (member.Party < 0)
                {
                    problems.Add($"{where}: a {nameof(PartyMember)} is given party {member.Party}; they are numbered from 0");
                }
                else if (member.Place >= 0 && member.Place < slots)
                {
                    int place = member.Party * slots + member.Place;

                    if (slotShown[place])
                    {
                        problems.Add($"{where}: two {nameof(PartyMember)}s show slot {member.Place}{OfParty(member.Party, parties)}");
                    }

                    slotShown[place] = true;
                }
            }

            for (int i = 0; i < slotShown.Length; i++)
            {
                if (!slotShown[i])
                {
                    problems.Add($"{where}: no {nameof(PartyMember)} shows slot {i % slots} of the map's {CoreVariables.PARTY}{OfParty(i / slots, parties)}, so whoever is there could never be moved");
                }
            }

            int outOfParty = names.HasVariableMap ? RosterRecords(names) - 1 : 0;

            if (reserves < outOfParty)
            {
                problems.Add($"{where}: it has {reserves} reserve places, fewer than the {outOfParty} the map's {CoreVariables.ROSTER} could leave out of the party, so a member past the last could never be chosen");
            }
        }

        /// <summary>
        /// The party menu's layout with an entry for Order, which has the player choose from the party's own slots: a member
        /// for each, as whoever is in one not shown could never be moved.
        /// </summary>
        internal static void CheckOrder(string where, string menu, VisualElement layout, LayoutNames names, List<string> problems)
        {
            if (menu != MenuIds.PARTY || !names.HasVariableMap || !HasCommand(layout, nameof(IPartyMenu.Order)))
            {
                return;
            }

            List<PartyMember> members = layout.Query<PartyMember>().ToList();
            int               slots   = PartySlots(names);

            for (int slot = 0; slot < slots; slot++)
            {
                bool shown = false;

                for (int i = 0; i < members.Count; i++)
                {
                    shown |= members[i].ShowsSlot && members[i].Place == slot;
                }

                if (!shown)
                {
                    problems.Add($"{where}: no {nameof(PartyMember)} shows slot {slot} of the map's {CoreVariables.PARTY}, so Order could never move whoever is there");
                }
            }
        }

        private static bool HasCommand(VisualElement layout, string command)
        {
            List<MenuEntry> entries = layout.Query<MenuEntry>().ToList();

            for (int i = 0; i < entries.Count; i++)
            {
                if (entries[i].Command == command)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// A layout of the framework's name entry UI, <paramref name="ui" />: letters to pick or a field to type in, each page
        /// of letters shown by its entry and naming its letters, an entry confirming the name, without which nobody could
        /// leave, and a longest name the map's names have the bytes for.
        /// </summary>
        internal static void CheckNameEntry(string where, Type ui, VisualElement layout, LayoutNames names, List<string> problems)
        {
            if (ui != typeof(NameEntryMenuUI))
            {
                return;
            }

            List<MenuEntry> entries = layout.Query<MenuEntry>().ToList();
            int             pages   = 0;

            for (int i = 0; i < entries.Count; i++)
            {
                LetterPage page  = entries[i] as LetterPage;
                bool       shows = entries[i].Command == nameof(INameEntryMenu.ShowPage);
                string     which = $"{where}: the entry {Describe(entries[i], i)}";

                if (page == null)
                {
                    if (shows)
                    {
                        problems.Add($"{which} names the command {nameof(INameEntryMenu.ShowPage)} but is no {nameof(LetterPage)}, so it has no letters to show");
                    }

                    continue;
                }

                pages++;

                if (!shows)
                {
                    problems.Add($"{which} is a {nameof(LetterPage)} that does not name the command {nameof(INameEntryMenu.ShowPage)}, so choosing it never shows its letters");
                }

                if (string.IsNullOrEmpty(page.Letters))
                {
                    problems.Add($"{which} is a {nameof(LetterPage)} that names no letters");
                }
                else
                {
                    CheckKey(which, "letters", page.Letters, names, problems);
                }
            }

            if (pages == 0 && !NamesCommand(entries, nameof(INameEntryMenu.Type)))
            {
                problems.Add($"{where}: it has no {nameof(LetterPage)} and no entry names the command {nameof(INameEntryMenu.Type)}, so there is no way to make a name");
            }

            if (!NamesCommand(entries, nameof(INameEntryMenu.Confirm)))
            {
                problems.Add($"{where}: no entry names the command {nameof(INameEntryMenu.Confirm)}, the only way to leave name entry");
            }

            NamePlaces places = layout.Q<NamePlaces>();

            if (places != null && names.HasVariableMap)
            {
                CheckLongestName(where, places.Longest, names, problems);
            }
        }

        /// <summary>
        /// The problems of the item slot elements in <paramref name="layout" />, which is not the item slot's: only that
        /// layout's are handed the item they show. An item's name naming no sheet is Localisation's check to report, as
        /// any dynamic text's is.
        /// </summary>
        internal static void CheckItemSlotElements(string where, VisualElement layout, List<string> problems)
        {
            List<VisualElement> elements = layout.Query<VisualElement>().ToList();

            for (int i = 0; i < elements.Count; i++)
            {
                if ((elements[i] as IItemSlotElement) != null)
                {
                    problems.Add($"{where}: an item slot element, {elements[i].GetType().Name}, is outside the item slot's layout, which gives it the item it shows");
                }
            }
        }

        /// <summary>
        /// The problems of the spell slot elements in <paramref name="layout" />, which is not the magic slot's: only that
        /// layout's are handed the spell they show.
        /// </summary>
        internal static void CheckSpellSlotElements(string where, VisualElement layout, List<string> problems)
        {
            List<VisualElement> elements = layout.Query<VisualElement>().ToList();

            for (int i = 0; i < elements.Count; i++)
            {
                if ((elements[i] as ISpellSlotElement) != null)
                {
                    problems.Add($"{where}: a spell slot element, {elements[i].GetType().Name}, is outside the magic slot's layout, which gives it the spell it shows");
                }
            }
        }

        /// <summary>
        /// The problems of the equip slot elements in <paramref name="layout" />, which is not the equip slot's: only that
        /// layout's are handed the slot they show.
        /// </summary>
        internal static void CheckEquipSlotElements(string where, VisualElement layout, List<string> problems)
        {
            List<VisualElement> elements = layout.Query<VisualElement>().ToList();

            for (int i = 0; i < elements.Count; i++)
            {
                if ((elements[i] as IEquipSlotElement) != null)
                {
                    problems.Add($"{where}: an equip slot element, {elements[i].GetType().Name}, is outside the equip slot's layout, which gives it the slot it shows");
                }
            }
        }

        /// <summary>
        /// The problems of the equipment elements in <paramref name="layout" />, which is neither the equip slot's nor the
        /// equipment slot's: only theirs are handed the piece they show.
        /// </summary>
        internal static void CheckEquipmentElements(string where, VisualElement layout, List<string> problems)
        {
            List<VisualElement> elements = layout.Query<VisualElement>().ToList();

            for (int i = 0; i < elements.Count; i++)
            {
                if ((elements[i] as IEquipmentElement) != null)
                {
                    problems.Add($"{where}: an equipment element, {elements[i].GetType().Name}, is outside the equip slot's and the equipment slot's layouts, which give it the piece it shows");
                }
            }
        }

        /// <summary>
        /// The problems of the codex slot elements in <paramref name="layout" />, which is neither the codex slot's nor the
        /// Codex menu's: only theirs are handed the entry they show.
        /// </summary>
        internal static void CheckCodexSlotElements(string where, VisualElement layout, List<string> problems)
        {
            List<VisualElement> elements = layout.Query<VisualElement>().ToList();

            for (int i = 0; i < elements.Count; i++)
            {
                if ((elements[i] as ICodexSlotElement) != null)
                {
                    problems.Add($"{where}: a codex slot element, {elements[i].GetType().Name}, is outside the codex slot's layout, which gives it the entry it shows");
                }
            }
        }

        /// <summary>
        /// The problems of the shop slot elements in <paramref name="layout" />, which is not the shop slot's: only that
        /// layout's are handed the goods they show, and those in a row of the victory screens'.
        /// </summary>
        internal static void CheckShopSlotElements(string where, VisualElement layout, List<string> problems)
        {
            List<VisualElement> elements = layout.Query<VisualElement>().ToList();

            for (int i = 0; i < elements.Count; i++)
            {
                if ((elements[i] as IShopWareElement) != null && elements[i].GetFirstAncestorOfType<SpoilsGoodsRow>() == null)
                {
                    problems.Add($"{where}: a shop slot element, {elements[i].GetType().Name}, is outside the shop slot's layout, which gives it the goods it shows, or a {nameof(SpoilsGoodsRow)}, which does too");
                }
            }
        }

        /// <summary>
        /// A shopkeeper's line in the layout of <paramref name="menu" />, null for a save slot, where nothing says what is
        /// happening: only the Shop menu does, so anywhere else it would always show.
        /// </summary>
        internal static void CheckShopLines(string where, string menu, VisualElement layout, List<string> problems)
        {
            if (menu != MenuIds.SHOP && layout.Q<ShopLine>() != null)
            {
                problems.Add($"{where}: a {nameof(ShopLine)} is in a layout other than the Shop menu's, which alone shows one at its moment");
            }
        }

        /// <summary>
        /// The problems of what shows a battle's spoils in the layout of <paramref name="menu" />, null for a save slot: only
        /// the victory screens' shows any; there, each is on a page, no page inside another, each names points a battle gives,
        /// a member's where they are a member's, and a page shows a member once. Shown by <paramref name="ui" />, the
        /// framework's, it needs a page and a notice.
        /// </summary>
        internal static void CheckSpoils(string where, string menu, Type ui, VisualElement layout, LayoutNames names, List<string> problems)
        {
            List<VisualElement> elements = layout.Query<VisualElement>().ToList();

            for (int i = 0; i < elements.Count; i++)
            {
                VisualElement element = elements[i];

                if (!ShowsSpoils(element))
                {
                    continue;
                }

                bool isPage = (element as SpoilsPage) != null;
                bool onPage = element.GetFirstAncestorOfType<SpoilsPage>() != null;

                if (menu != MenuIds.SPOILS)
                {
                    problems.Add($"{where}: a {element.GetType().Name} is in a layout other than the {MenuIds.SPOILS} menu's, which alone shows what a battle gave");
                }
                else if (isPage && onPage)
                {
                    problems.Add($"{where}: a {nameof(SpoilsPage)} is inside another, where one is shown at a time");
                }
                else if (!isPage && !onPage)
                {
                    problems.Add($"{where}: a {element.GetType().Name} is outside a {nameof(SpoilsPage)}, which shows it and counts it");
                }
                else
                {
                    CheckSpoilsElement(where, element, names, problems);
                }
            }

            if (menu != MenuIds.SPOILS)
            {
                return;
            }

            CheckSpoilsMembers(where, layout, problems);

            if (ui != typeof(SpoilsMenuUI))
            {
                return;
            }

            if (layout.Q<SpoilsPage>() == null)
            {
                problems.Add($"{where}: it has no {nameof(SpoilsPage)}, so nothing could be shown and nobody could leave");
            }

            if (layout.Q<MenuNotice>() == null)
            {
                problems.Add($"{where}: it has no {nameof(MenuNotice)}, which says what a level brought, a spell learnt: put one last in the layout, outside its pages");
            }
        }

        /// <summary>
        /// A layout of <paramref name="menu" /> with no notice, where an item or a spell of the project's has something for the
        /// menu to say.
        /// </summary>
        internal static void CheckNotice(string where, string menu, VisualElement layout, LayoutNames names, List<string> problems)
        {
            if (names.SaysAnything(menu) && layout.Q<MenuNotice>() == null)
            {
                string who = menu == MenuIds.ITEM ? "an item" : "a spell";

                problems.Add($"{where}: it has no {nameof(MenuNotice)}, and {who} has a text to show in one: put one last in the layout, or take the text off");
            }
        }

        /// <summary>
        /// What a member wears named in the layout of <paramref name="menu" />, null for a save slot, where nothing loads
        /// the equipment database it is named through: only the Status and Equip menus do.
        /// </summary>
        internal static void CheckWornEquipment(string where, string menu, VisualElement layout, List<string> problems)
        {
            if (menu == MenuIds.STATUS || menu == MenuIds.EQUIP || layout.Q<PartyMemberEquipment>() == null)
            {
                return;
            }

            problems.Add($"{where}: a {nameof(PartyMemberEquipment)} is in a layout whose menu loads no equipment database to name the piece through; only the Status and Equip menus do");
        }

        private static bool ShowsSpoils(VisualElement element)
        {
            return (element as SpoilsPage) != null
                   || (element as SpoilsGained) != null
                   || (element as SpoilsToNext) != null
                   || (element as SpoilsRaised) != null
                   || (element as SpoilsMoney) != null
                   || (element as SpoilsGoodsRow) != null
                   || (element as SpoilsGoodsText) != null;
        }

        private static void CheckSpoilsElement(string where, VisualElement element, LayoutNames names, List<string> problems)
        {
            SpoilsGained gained   = element as SpoilsGained;
            SpoilsToNext toNext   = element as SpoilsToNext;
            SpoilsRaised raised   = element as SpoilsRaised;
            bool         ofMember = element.GetFirstAncestorOfType<PartyMember>() != null;

            if (gained != null)
            {
                CheckSpoilsPoints(where, nameof(SpoilsGained), gained.Points, ofMember, names, problems);
            }
            else if (toNext != null)
            {
                CheckSpoilsPoints(where, nameof(SpoilsToNext), toNext.Points, ofMember, names, problems);
            }
            else if (raised != null && !ofMember)
            {
                problems.Add($"{where}: a {nameof(SpoilsRaised)} is not inside a {nameof(PartyMember)}, whose number it compares");
            }
            else if (raised != null && names.HasVariableMap)
            {
                CheckField(where, nameof(SpoilsRaised), raised.Field, names, problems);
            }
            else if ((element as SpoilsGoodsText) != null && element.GetFirstAncestorOfType<SpoilsGoodsRow>() == null)
            {
                problems.Add($"{where}: a {nameof(SpoilsGoodsText)} is outside a {nameof(SpoilsGoodsRow)}, which gives it the goods it describes");
            }
        }

        private static void CheckSpoilsPoints(string where, string element, string points, bool ofMember, LayoutNames names, List<string> problems)
        {
            if (string.IsNullOrEmpty(points))
            {
                problems.Add($"{where}: a {element} names no points");
            }
            else if (!names.IsSpoilsPoints(points))
            {
                problems.Add($"{where}: a {element} shows the points '{points}', which no enemy database declares");
            }
            else if (points == SpoilsPoints.EXPERIENCE && !ofMember)
            {
                problems.Add($"{where}: a {element} shows {SpoilsPoints.EXPERIENCE} outside a {nameof(PartyMember)}, but it is always a member's, never the party's");
            }
        }

        private static void CheckSpoilsMembers(string where, VisualElement layout, List<string> problems)
        {
            List<SpoilsPage> pages = layout.Query<SpoilsPage>().ToList();

            for (int i = 0; i < pages.Count; i++)
            {
                List<PartyMember> members = pages[i].Query<PartyMember>().ToList();

                for (int j = 1; j < members.Count; j++)
                {
                    if (IsShownBefore(members, j))
                    {
                        problems.Add($"{where}: page {i + 1} shows the {nameof(PartyMember)} in place {members[j].Place} twice");
                    }
                }
            }
        }

        private static bool IsShownBefore(List<PartyMember> members, int member)
        {
            PartyMember shown = members[member];

            for (int i = 0; i < member; i++)
            {
                if (members[i].Place == shown.Place && members[i].Joined == shown.Joined && members[i].Reserve == shown.Reserve)
                {
                    return true;
                }
            }

            return false;
        }

        private static bool NamesCommand(List<MenuEntry> entries, string command)
        {
            for (int i = 0; i < entries.Count; i++)
            {
                if (entries[i].Command == command)
                {
                    return true;
                }
            }

            return false;
        }

        private static string OfParty(int party, int parties) => parties == 1 ? string.Empty : $" in party {party}";

        private static void CheckReserveShownOnce(string where, int place, bool[] shown, List<string> problems)
        {
            if (place < 0 || place >= shown.Length)
            {
                problems.Add($"{where}: a {nameof(PartyMember)} shows reserve place {place}; party select's are numbered from 0, {shown.Length} of them here");
            }
            else if (shown[place])
            {
                problems.Add($"{where}: two {nameof(PartyMember)}s show reserve place {place}");
            }
            else
            {
                shown[place] = true;
            }
        }

        private static void CheckPlace(string where, PartyMember member, LayoutNames names, List<string> problems)
        {
            if (member.Reserve)
            {
                int outOfParty = RosterRecords(names) - 1;

                if (member.Place < 0 || member.Place >= outOfParty)
                {
                    problems.Add($"{where}: a reserve {nameof(PartyMember)} shows place {member.Place}, past the {outOfParty} the map's {CoreVariables.ROSTER} could leave out of the party, its leader always in it");
                }

                return;
            }

            if (!member.Joined)
            {
                if (!HoldsSlot(member.Place, names))
                {
                    problems.Add($"{where}: a {nameof(PartyMember)} shows slot {member.Place}, which the map's {CoreVariables.PARTY} does not hold");
                }

                return;
            }

            int records = RosterRecords(names);

            if (member.Place < 0 || member.Place >= records)
            {
                problems.Add($"{where}: a joined {nameof(PartyMember)} shows place {member.Place}, past the {records} records of the map's {CoreVariables.ROSTER}");
            }
        }

        private static void CheckLongestName(string where, int longest, LayoutNames names, List<string> problems)
        {
            int bytes = ChosenNameBytes(names);

            if (longest < 1)
            {
                problems.Add($"{where}: its {nameof(NamePlaces)} has a longest name of {longest}, so no letter could be typed");
            }
            else if (longest * LETTER_BYTES > bytes)
            {
                problems.Add($"{where}: its {nameof(NamePlaces)} has a longest name of {longest}, which at {LETTER_BYTES} bytes a letter, a kana's size, does not fit the {bytes} bytes of the map's {CoreVariables.CHOSEN_NAMES}: give their {CoreVariables.CHOSEN_NAME} more, or the layout fewer letters");
            }
        }

        // How many bytes the map keeps a chosen name in. One record is listed as ChosenNames.Name[0], any other as
        // ChosenNames[0].Name[0].
        private static int ChosenNameBytes(LayoutNames names)
        {
            int bytes = 0;

            while (HoldsNameByte(bytes, names))
            {
                bytes++;
            }

            return bytes;
        }

        private static bool HoldsNameByte(int index, LayoutNames names)
        {
            string field         = VariablePath.Element(CoreVariables.CHOSEN_NAME, index);
            string ofFirstRecord = VariablePath.Field(CoreVariables.CHOSEN_NAMES, 0, field);
            string ofOnlyRecord  = VariablePath.Field(CoreVariables.CHOSEN_NAMES, field);

            return names.TryGetPersistentWidth(ofFirstRecord, out VariableWidth _) || names.TryGetPersistentWidth(ofOnlyRecord, out VariableWidth _);
        }

        // How many slots the map's party has.
        private static int PartySlots(LayoutNames names)
        {
            int slots = 0;

            while (HoldsSlot(slots, names))
            {
                slots++;
            }

            return slots;
        }

        // A party of one is listed as the map lists any single value, by its name alone.
        private static bool HoldsSlot(int slot, LayoutNames names)
        {
            if (slot < 0)
            {
                return false;
            }

            bool listed     = names.TryGetPersistentWidth(PartyPaths.Slot(slot), out VariableWidth _);
            bool partyOfOne = slot == 0 && names.TryGetPersistentWidth(CoreVariables.PARTY, out VariableWidth _);

            return listed || partyOfOne;
        }

        // How many records the map's roster has, each listed with its Joined; a roster of one as Roster.Joined.
        private static int RosterRecords(LayoutNames names)
        {
            if (names.TryGetPersistentWidth(VariablePath.Field(CoreVariables.ROSTER, CoreVariables.ROSTER_JOINED), out VariableWidth _))
            {
                return 1;
            }

            int records = 0;

            while (names.TryGetPersistentWidth(PartyPaths.Joined(records), out VariableWidth _))
            {
                records++;
            }

            return records;
        }

        // A roster of one record is listed as Roster.Level, any other as Roster[0].Level.
        private static void CheckField(string where, string element, string field, LayoutNames names, List<string> problems)
        {
            if (string.IsNullOrEmpty(field))
            {
                problems.Add($"{where}: a {element} names no field");
                return;
            }

            string ofFirstRecord = PartyPaths.RosterField(0, field);
            string ofOnlyRecord  = VariablePath.Field(CoreVariables.ROSTER, field);

            if (!names.TryGetPersistentWidth(ofFirstRecord, out VariableWidth _) && !names.TryGetPersistentWidth(ofOnlyRecord, out VariableWidth _))
            {
                problems.Add($"{where}: a {element} shows {field}, which is no field of the map's {CoreVariables.ROSTER}: name one as scripts do, Level or Stats[2]");
            }
        }

        // As Q<T>(name) finds it: the first element so named that is of the type.
        private static void CheckElement(string where, Type ui, string name, Type type, VisualElement layout, List<string> problems)
        {
            List<VisualElement> named = layout.Query(name).ToList();

            for (int i = 0; i < named.Count; i++)
            {
                if (type.IsInstanceOfType(named[i]))
                {
                    return;
                }
            }

            problems.Add(named.Count == 0
                             ? $"{where}: there is no {type.Name} named {name}, which {ui.Name} finds by name"
                             : $"{where}: {name} is a {named[0].GetType().Name}, where {ui.Name} finds a {type.Name}");
        }

        // As Q(name).GetBinding(property) finds it: the first element so named, of any type.
        private static void CheckBinding(string where, Type ui, string name, string property, Type binding, VisualElement layout, List<string> problems)
        {
            VisualElement element = layout.Q(name);

            if (element == null)
            {
                problems.Add($"{where}: there is no element named {name}, whose {property} {ui.Name} reads through its binding");
                return;
            }

            Binding found = element.GetBinding(property);

            if (!binding.IsInstanceOfType(found))
            {
                string bound = found == null ? "is not bound" : $"is bound by a {found.GetType().Name}";

                problems.Add($"{where}: {name}'s {property} {bound}, where {ui.Name} reads a {binding.Name}");
            }
        }

        // As a localised text's key is checked: the sheet a missing one names is not shipped, and loading it would throw.
        private static void CheckKey(string which, string attribute, string key, LayoutNames names, List<string> problems)
        {
            if (key.IndexOf('/') <= 0)
            {
                problems.Add($"{which} has the {attribute} key {key}, which does not name its sheet, as Sheet/Key");
            }
            else if (!names.HasKey(key))
            {
                problems.Add($"{which} has the {attribute} key {key}, which no sheet holds");
            }
        }

        /// <summary>
        /// The problems of the Codex menu's entries in <paramref name="layout" />, shown by <paramref name="ui" />: each is
        /// a category, the menu opening on the first's.
        /// </summary>
        internal static void CheckCodexCategories(string where, Type ui, VisualElement layout, List<string> problems)
        {
            if (ui != typeof(CodexMenuUI))
            {
                return;
            }

            List<MenuEntry> entries = layout.Query<MenuEntry>().ToList();

            if (entries.Count == 0)
            {
                problems.Add($"{where}: it has no {nameof(CodexMenuEntry)}, so there is no category to list");
            }

            for (int i = 0; i < entries.Count; i++)
            {
                if ((entries[i] as CodexMenuEntry) == null)
                {
                    problems.Add($"{where}: the entry {Describe(entries[i], i)} is no {nameof(CodexMenuEntry)}, where every entry of the Codex menu lists a category");
                }
            }
        }

        /// <summary>The problems of the keys each <see cref="CodexText" /> in <paramref name="layout" /> names.</summary>
        internal static void CheckCodexTextKeys(string where, VisualElement layout, LayoutNames names, List<string> problems)
        {
            List<CodexText> texts = layout.Query<CodexText>().ToList();

            for (int i = 0; i < texts.Count; i++)
            {
                if (!string.IsNullOrEmpty(texts[i].Help))
                {
                    CheckKey($"{where}: its {nameof(CodexText)}", "help", texts[i].Help, names, problems);
                }

                if (!string.IsNullOrEmpty(texts[i].AloneHelp))
                {
                    CheckKey($"{where}: its {nameof(CodexText)}", "alone-help", texts[i].AloneHelp, names, problems);
                }

                if (!string.IsNullOrEmpty(texts[i].ShowMeHow))
                {
                    CheckKey($"{where}: its {nameof(CodexText)}", "show-me-how", texts[i].ShowMeHow, names, problems);
                }
            }
        }

        private static void CheckCategory(string which, CodexMenuEntry entry, LayoutNames names, List<string> problems)
        {
            if (string.IsNullOrEmpty(entry.Category))
            {
                problems.Add($"{which} names no category, so lists nothing");
            }
            else if (!names.IsCodexCategory(entry.Category))
            {
                problems.Add($"{which} names the category '{entry.Category}', which the Codex Database does not declare");
            }
        }

        // Naming both, it lists only its kinds.
        // What each of the Config menu's display entries offers, and the text of each value it shows in words.
        private static void CheckDisplay(string which, MenuEntry entry, LayoutNames names, List<string> problems)
        {
            ResolutionEntry resolution = entry as ResolutionEntry;
            FrameRateEntry  frameRate  = entry as FrameRateEntry;
            GraphicsEntry   graphics   = entry as GraphicsEntry;
            string[]        keys       = (entry as ValueEntry)?.ValueKeys ?? Array.Empty<string>();

            if (resolution != null)
            {
                CheckValues(which, "sizes", resolution.Sizes, size => ResolutionEntry.TryRead(size, out Vector2Int _), "a width and a height above zero, as 1280x720", problems);
            }
            else if (frameRate != null)
            {
                CheckValues(which, "rates", frameRate.Rates, IsRateSomewhere, $"a number of frames a second, {FrameRateEntry.VSYNC}, {FrameRateEntry.DISPLAY} or {FrameRateEntry.UNLIMITED}", problems);
            }
            else if (graphics != null)
            {
                CheckValues(which, "levels", graphics.Levels, names.IsQualityLevel, "one of the project's quality levels", problems);
            }

            for (int i = 0; i < keys.Length; i++)
            {
                if (string.IsNullOrEmpty(keys[i]))
                {
                    problems.Add($"{which} has no key for one of the values it shows");
                }
                else
                {
                    CheckKey(which, "value", keys[i], names, problems);
                }
            }
        }

        // The display's own can be told on a player's machine, whatever this one says.
        private static bool IsRateSomewhere(string rate) => rate == FrameRateEntry.DISPLAY || FrameRateEntry.TryRead(rate, 0, out ushort _);

        private static void CheckValues(string which, string attribute, string[] values, Predicate<string> isRight, string right, List<string> problems)
        {
            if (values.Length == 0)
            {
                problems.Add($"{which} offers nothing: its {attribute} is empty");
            }

            for (int i = 0; i < values.Length; i++)
            {
                if (!isRight(values[i]))
                {
                    problems.Add($"{which} has '{values[i]}' in its {attribute}, which is not {right}");
                }
            }
        }

        private static void CheckKinds(string which, ItemMenuEntry entry, LayoutNames names, List<string> problems)
        {
            bool only   = entry.Kinds       != null && entry.Kinds.Length       > 0;
            bool except = entry.ExceptKinds != null && entry.ExceptKinds.Length > 0;

            if (only && except)
            {
                problems.Add($"{which} names both kinds and except-kinds: it lists only its kinds, and except-kinds is ignored");
            }

            CheckKindNames(which, "kinds", entry.Kinds, names, problems);
            CheckKindNames(which, "except-kinds", entry.ExceptKinds, names, problems);
        }

        // Among several names Unity keeps an empty one, which a row of the UI Builder's list left at None writes.
        private static void CheckKindNames(string which, string attribute, string[] kinds, LayoutNames names, List<string> problems)
        {
            if (kinds == null)
            {
                return;
            }

            for (int i = 0; i < kinds.Length; i++)
            {
                if (string.IsNullOrEmpty(kinds[i]))
                {
                    problems.Add($"{which} has an empty name in its {attribute}, a row left at None");
                }
                else if (!names.IsItemKind(kinds[i]))
                {
                    problems.Add($"{which} names the kind '{kinds[i]}' in its {attribute}, which the item database does not declare");
                }
            }
        }

        private static void CheckValue(string where, string element, string path, bool readsHash, LayoutNames names, List<string> problems)
        {
            if (string.IsNullOrEmpty(path))
            {
                problems.Add($"{where}: a {element} names no variable");
            }
            else if (!names.TryGetPersistentWidth(path, out VariableWidth width))
            {
                problems.Add($"{where}: a {element} shows {path}, which is no persistent value of the variable map: name one as the map lists it — Money, Items[3], Roster[0].Level, or Hero.Level for a single record");
            }
            else if (readsHash && width != VariableWidth.ULong)
            {
                problems.Add($"{where}: a {element} shows {path}, a {width}, but reads a localisation key's hash, a ULong");
            }
        }

        // By its name, or its place among the layout's entries; not its text, which a binding writes and the layout may not
        // hold.
        internal static string Describe(MenuEntry entry, int index)
        {
            return string.IsNullOrEmpty(entry.name) ? $"{index + 1}" : $"'{entry.name}'";
        }

        private static string OpenedOn(MenuArgumentType argument)
        {
            switch (argument)
            {
                case MenuArgumentType.Number:
                    return "a number";
                case MenuArgumentType.Character:
                    return "a character";
                default:
                    return "a shop";
            }
        }
    }
}
