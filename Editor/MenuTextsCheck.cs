using System;
using System.Collections.Generic;
using RPGFramework.Core.Editor.Dialogue;
using RPGFramework.Core.UI;
using RPGFramework.Localisation;
using RPGFramework.Menu.UI;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Editor
{
    /// <summary>
    /// What is wrong with the texts a layout shows, by their keys: a command a menu's text cannot use, a command in text
    /// shown as written, a help line that is no <see cref="MarkupLabel" />, which shows nothing, and a word or a character's
    /// name in a sheet the layout does not load, which shows nothing either. A key no sheet holds is another check's.
    /// </summary>
    internal static class MenuTextsCheck
    {
        private const string HELP_LINE_CLASS = "rpg-help-line";

        internal static void Check(string where, VisualElement layout, IMenuTextValidator texts, List<string> problems)
        {
            List<VisualElement> elements = layout.Query<VisualElement>().ToList();
            List<BindingInfo>   bindings = new List<BindingInfo>();
            HashSet<string>     sheets   = SheetsOf(elements);

            for (int i = 0; i < elements.Count; i++)
            {
                VisualElement element = elements[i];
                MarkupLabel   label   = element as MarkupLabel;
                string[]      helps   = HelpsOf(element);
                string[]      values  = ValuesOf(element);

                if (element.ClassListContains(HELP_LINE_CLASS) && label == null)
                {
                    problems.Add($"{where}: its help line, of the class {HELP_LINE_CLASS}, is a {element.GetType().Name}, so shows nothing: make it a {nameof(MarkupLabel)}");
                }

                for (int j = 0; j < helps.Length; j++)
                {
                    if (!string.IsNullOrEmpty(helps[j]))
                    {
                        CheckMarkup($"{where}: the help '{helps[j]}'", helps[j], sheets, texts, problems);
                    }
                }

                for (int j = 0; j < values.Length; j++)
                {
                    if (!string.IsNullOrEmpty(values[j]))
                    {
                        Add($"{where}: the value '{values[j]}'", texts.PlainProblems(values[j]), problems);
                    }
                }

                bindings.Clear();
                element.GetBindingInfos(bindings);

                for (int j = 0; j < bindings.Count; j++)
                {
                    StaticLocalisedText text = bindings[j].binding as StaticLocalisedText;

                    if (string.IsNullOrEmpty(text?.Key))
                    {
                        continue;
                    }

                    string which = $"{where}: the text '{text.Key}'";

                    if (label != null && bindings[j].bindingId.ToString() == nameof(MarkupLabel.markup))
                    {
                        CheckMarkup(which, text.Key, sheets, texts, problems);
                    }
                    else
                    {
                        Add(which, texts.PlainProblems(text.Key), problems);
                    }
                }
            }
        }

        private static void CheckMarkup(string which, string key, HashSet<string> sheets, IMenuTextValidator texts, List<string> problems)
        {
            string[] shown = texts.KeysShown(key);

            Add(which, texts.Problems(key), problems);

            for (int i = 0; i < shown.Length; i++)
            {
                string sheet = SheetOf(shown[i]);

                if (sheet != null && !sheets.Contains(sheet))
                {
                    problems.Add($"{which} names [{shown[i]}], but the layout does not load the sheet {sheet}, so it shows nothing: give a hidden label's text a {nameof(DynamicLocalisedText)} of that sheet");
                }
            }
        }

        private static void Add(string which, string[] found, List<string> problems)
        {
            for (int i = 0; i < found.Length; i++)
            {
                problems.Add($"{which}, in {found[i]}");
            }
        }

        private static string[] HelpsOf(VisualElement element)
        {
            MenuEntry entry = element as MenuEntry;
            CodexText page  = element as CodexText;

            return entry != null ? new[] { entry.Help }
                 : page != null  ? new[] { page.Help, page.AloneHelp, page.ShowMeHow }
                                 : Array.Empty<string>();
        }

        private static string[] ValuesOf(VisualElement element) => (element as ValueEntry)?.ValueKeys ?? Array.Empty<string>();

        // The sheets a menu loads with its layout: its localised texts', its help's and its values'.
        private static HashSet<string> SheetsOf(List<VisualElement> elements)
        {
            HashSet<string>   sheets   = new HashSet<string>(StringComparer.Ordinal);
            List<BindingInfo> bindings = new List<BindingInfo>();

            for (int i = 0; i < elements.Count; i++)
            {
                string[] helps  = HelpsOf(elements[i]);
                string[] values = ValuesOf(elements[i]);

                for (int j = 0; j < helps.Length; j++)
                {
                    sheets.Add(SheetOf(helps[j]));
                }

                for (int j = 0; j < values.Length; j++)
                {
                    sheets.Add(SheetOf(values[j]));
                }

                bindings.Clear();
                elements[i].GetBindingInfos(bindings);

                for (int j = 0; j < bindings.Count; j++)
                {
                    DynamicLocalisedText chosen = bindings[j].binding as DynamicLocalisedText;

                    sheets.Add(SheetOf((bindings[j].binding as StaticLocalisedText)?.Key));
                    sheets.Add(chosen?.Sheet);
                }
            }

            return sheets;
        }

        // Null for no key, or one that names no sheet.
        private static string SheetOf(string key)
        {
            int slash = key?.IndexOf('/') ?? -1;

            return slash > 0 ? key.Substring(0, slash) : null;
        }
    }
}
