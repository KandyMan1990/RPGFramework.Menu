using System;
using System.Collections.Generic;
using System.Reflection;
using RPGFramework.Core.Memory;
using RPGFramework.Menu.UI;
using UnityEditor;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Editor
{
    /// <summary>
    /// What a Menu UI Provider's layouts name that the project does not hold — an entry's menu, command, variables, help
    /// key and, on the Item menu's, kinds, the persistent values its save slot shows, and the party's slots and fields its members show — the
    /// elements each menu's UI finds by name that its layout lacks, and an item slot's elements outside the item slot. The UI Builder offers each name from a list, but nothing notices one gone since — a menu renamed, a
    /// variable or key removed, a layout given to another menu, an element renamed, the file edited by hand — and in play
    /// each is a menu that throws as it opens, or a choice that does nothing.
    /// </summary>
    internal static class MenuLayoutContentsCheck
    {
        private const BindingFlags FIELDS = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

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
                CheckMembers(where, instance, names, problems);
                CheckItemSlotElements(where, instance, problems);

                if (ui != null)
                {
                    CheckElements(where, ui, instance, problems);
                }
            }

            if (serialized.FindProperty("m_SaveSlot").objectReferenceValue is VisualTreeAsset slot)
            {
                VisualElement instance = slot.Instantiate();

                CheckSaveSlot($"{slot.name} (the save slot)", instance, names, problems);
                CheckMembers($"{slot.name} (the save slot)", instance, names, problems);
                CheckItemSlotElements($"{slot.name} (the save slot)", instance, problems);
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
                    CheckHelp(which, entry.Help, names, problems);
                }

                if (entry is ItemMenuEntry itemEntry)
                {
                    CheckKinds(which, itemEntry, names, problems);
                }
            }
        }

        /// <summary>
        /// The problems of the elements <paramref name="ui" /> finds in <paramref name="layout" /> by name: each field it
        /// marks with <see cref="LayoutElementAttribute" />, as its code looks the element up.
        /// </summary>
        internal static void CheckElements(string where, Type ui, VisualElement layout, List<string> problems)
        {
            for (Type type = ui; type != null; type = type.BaseType)
            {
                FieldInfo[] fields = type.GetFields(FIELDS);

                for (int i = 0; i < fields.Length; i++)
                {
                    LayoutElementAttribute element = fields[i].GetCustomAttribute<LayoutElementAttribute>(false);

                    if (element == null)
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
                if (elements[i] is SaveSlotText text)
                {
                    CheckValue(where, nameof(SaveSlotText), text.Variable, true, names, problems);
                }
                else if (elements[i] is SaveSlotNumber number)
                {
                    CheckValue(where, nameof(SaveSlotNumber), number.Variable, false, names, problems);
                }
                else if (elements[i] is SaveSlotPlayTime playTime)
                {
                    CheckValue(where, nameof(SaveSlotPlayTime), playTime.Variable, false, names, problems);
                }
            }
        }

        /// <summary>
        /// The problems of the party members a layout shows: each slot one the map's party holds, each element inside a
        /// party slot's member or the member a menu shows, neither inside the other, and each field a number shows one of
        /// the roster's records.
        /// </summary>
        internal static void CheckMembers(string where, VisualElement layout, LayoutNames names, List<string> problems)
        {
            List<VisualElement> elements = layout.Query<VisualElement>().ToList();

            for (int i = 0; i < elements.Count; i++)
            {
                VisualElement element = elements[i];

                if (element is PartyMember member)
                {
                    if (names.HasVariableMap && !HoldsSlot(member.PartySlot, names))
                    {
                        problems.Add($"{where}: a {nameof(PartyMember)} shows slot {member.PartySlot}, which the map's {CoreVariables.PARTY} does not hold");
                    }

                    if (member.GetFirstAncestorOfType<ChosenMember>() != null)
                    {
                        problems.Add($"{where}: a {nameof(PartyMember)} is inside a {nameof(ChosenMember)}: each shows a member of its own, so neither may hold the other");
                    }
                }
                else if (element is ChosenMember && element.GetFirstAncestorOfType<PartyMember>() != null)
                {
                    problems.Add($"{where}: a {nameof(ChosenMember)} is inside a {nameof(PartyMember)}: each shows a member of its own, so neither may hold the other");
                }
                else if (element is IPartyMemberElement)
                {
                    if (element.GetFirstAncestorOfType<PartyMember>() == null && element.GetFirstAncestorOfType<ChosenMember>() == null)
                    {
                        problems.Add($"{where}: a {element.GetType().Name} is not inside a {nameof(PartyMember)} or a {nameof(ChosenMember)}, which gives it the member it shows");
                    }
                    else if (element is PartyMemberNumber number && names.HasVariableMap)
                    {
                        CheckField(where, number.Field, names, problems);
                    }
                }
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
                if (elements[i] is IItemSlotElement)
                {
                    problems.Add($"{where}: an item slot element, {elements[i].GetType().Name}, is outside the item slot's layout, which gives it the item it shows");
                }
            }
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

        // A roster of one record is listed as Roster.Level, any other as Roster[0].Level.
        private static void CheckField(string where, string field, LayoutNames names, List<string> problems)
        {
            if (string.IsNullOrEmpty(field))
            {
                problems.Add($"{where}: a {nameof(PartyMemberNumber)} names no field");
                return;
            }

            string ofFirstRecord = PartyPaths.RosterField(0, field);
            string ofOnlyRecord  = VariablePath.Field(CoreVariables.ROSTER, field);

            if (!names.TryGetPersistentWidth(ofFirstRecord, out VariableWidth _) && !names.TryGetPersistentWidth(ofOnlyRecord, out VariableWidth _))
            {
                problems.Add($"{where}: a {nameof(PartyMemberNumber)} shows {field}, which is no field of the map's {CoreVariables.ROSTER}: name one as scripts do, Level or Stats[2]");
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
        private static void CheckHelp(string which, string help, LayoutNames names, List<string> problems)
        {
            if (help.IndexOf('/') <= 0)
            {
                problems.Add($"{which} has the help key {help}, which does not name its sheet, as Sheet/Key");
            }
            else if (!names.HasKey(help))
            {
                problems.Add($"{which} has the help key {help}, which no sheet holds");
            }
        }

        // Naming both, it lists only its kinds.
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
        private static string Describe(MenuEntry entry, int index)
        {
            return string.IsNullOrEmpty(entry.name) ? $"{index + 1}" : $"'{entry.name}'";
        }
    }
}
