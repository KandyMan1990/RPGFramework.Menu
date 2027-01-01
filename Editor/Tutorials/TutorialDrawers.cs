using System;
using System.Collections.Generic;
using System.Globalization;
using RPGFramework.Core.Editor;
using RPGFramework.Menu.SharedTypes;
using RPGFramework.Menu.Tutorials;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Editor
{
    [CustomPropertyDrawer(typeof(TutorialMenuAttribute))]
    internal sealed class TutorialMenuDrawer : PropertyDrawer
    {
        public override VisualElement CreatePropertyGUI(SerializedProperty property) => new TutorialPicker(property, Offered, null);

        private static List<string> Offered()
        {
            DeclaredMenu[] menus = DeclaredMenus.FindAll();
            List<string>   names = new List<string>(menus.Length);

            for (int i = 0; i < menus.Length; i++)
            {
                if (!TutorialMenus.IsRefused(menus[i].Name))
                {
                    names.Add(menus[i].Name);
                }
            }

            return names;
        }
    }

    [CustomPropertyDrawer(typeof(TutorialCodexEntryAttribute))]
    internal sealed class TutorialCodexEntryDrawer : PropertyDrawer
    {
        private const string NONE = "";

        public override VisualElement CreatePropertyGUI(SerializedProperty property) => new TutorialPicker(property, Offered, null);

        private static List<string> Offered()
        {
            ICodexNames  codex = new CodexNames();
            List<string> names = new List<string>(codex.Entries.Count + 1) { NONE };

            names.AddRange(codex.Entries);

            return names;
        }
    }

    [CustomPropertyDrawer(typeof(TutorialSaveAttribute))]
    internal sealed class TutorialSaveDrawer : PropertyDrawer
    {
        public override VisualElement CreatePropertyGUI(SerializedProperty property) => new TutorialPicker(property, Offered, null);

        private static List<string> Offered()
        {
            IScenarioLibrary scenarios = new ScenarioLibrary();

            return new List<string>(scenarios.FindNames());
        }
    }

    /// <summary>What a tutorial's menu is opened on, drawn as that menu declares it and again as another is picked.</summary>
    [CustomPropertyDrawer(typeof(TutorialArgumentAttribute))]
    internal sealed class TutorialArgumentDrawer : PropertyDrawer
    {
        private const string NOTHING = "";

        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            string             entry = property.propertyPath.Substring(0, property.propertyPath.LastIndexOf('.'));
            SerializedProperty menu  = property.serializedObject.FindProperty($"{entry}.{TutorialEntry.MENU}");
            VisualElement      root  = new VisualElement();

            Show(root, property, menu.stringValue);

            root.TrackPropertyValue(menu, changed => Show(root, property, changed.stringValue));

            return root;
        }

        private static void Show(VisualElement root, SerializedProperty property, string menu)
        {
            IMenuNames menus = new DeclaredMenuNames();

            menus.TryGetArgument(menu, out MenuArgumentType opensOn);

            root.Clear();

            if (opensOn == MenuArgumentType.Number || opensOn == MenuArgumentType.PartyCount)
            {
                root.Add(NumberField(property));
            }
            else if (opensOn != MenuArgumentType.None)
            {
                root.Add(new TutorialPicker(property, () => Offered(opensOn), null));
            }
        }

        private static UnsignedLongField NumberField(SerializedProperty property)
        {
            UnsignedLongField field = new UnsignedLongField(property.displayName) { tooltip = property.tooltip };

            ulong.TryParse(property.stringValue, NumberStyles.None, CultureInfo.InvariantCulture, out ulong number);

            field.AddToClassList(BaseField<ulong>.alignedFieldUssClassName);
            field.SetValueWithoutNotify(number);
            field.RegisterValueChangedCallback(changed =>
            {
                property.stringValue = changed.newValue.ToString(CultureInfo.InvariantCulture);
                property.serializedObject.ApplyModifiedProperties();
            });

            return field;
        }

        private static List<string> Offered(MenuArgumentType opensOn)
        {
            List<string> names = new List<string>(TutorialNamesHeld.ArgumentsInProject(opensOn));

            if (opensOn == MenuArgumentType.CodexEntry)
            {
                names.Insert(0, NOTHING);
            }

            return names;
        }
    }

    /// <summary>A step of a tutorial: its number, as the checks count it, and its kind, then only what that kind reads.</summary>
    [CustomPropertyDrawer(typeof(TutorialStepEntry))]
    internal sealed class TutorialStepDrawer : PropertyDrawer
    {
        private const string PLAY_TO_HERE = "Play it in the running game, taking the steps before this one without their pauses or words, and stop here until Confirm";

        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            SerializedProperty kind   = property.FindPropertyRelative(TutorialStepEntry.KIND);
            VisualElement      root   = new VisualElement();
            VisualElement      fields = new VisualElement();

            root.Add(new PropertyField(kind, StepName(property.propertyPath)));
            root.Add(fields);
            root.Add(new Button(() => PlayTo(property)) { text = "Play To Here", tooltip = PLAY_TO_HERE });

            Show(fields, property, (TutorialStepKind)kind.intValue);

            root.TrackPropertyValue(kind, changed => Show(fields, property, (TutorialStepKind)changed.intValue));

            return root;
        }

        private static string StepName(string path) => $"Step {PlaceIn(path) + 1}";

        // The path of a step ends in its place in the list, "m_Tutorials.Array.data[0].m_Steps.Array.data[3]", counted from 0.
        private static int PlaceIn(string path)
        {
            int    start = path.LastIndexOf('[') + 1;
            string place = path.Substring(start, path.LastIndexOf(']') - start);

            return int.Parse(place, CultureInfo.InvariantCulture);
        }

        private static void PlayTo(SerializedProperty step)
        {
            TutorialDatabaseAsset database = step.serializedObject.targetObject as TutorialDatabaseAsset;
            string                path     = step.propertyPath;
            int                   tutorial = PlaceIn(path.Substring(0, path.LastIndexOf('[')));
            string[]              problems = TutorialPlayback.Ask(database, tutorial, PlaceIn(path));

            for (int i = 0; i < problems.Length; i++)
            {
                Debug.LogError($"{nameof(TutorialStepDrawer)}::{nameof(PlayTo)} {problems[i]}, so it was not played", database);
            }
        }

        private static void Show(VisualElement fields, SerializedProperty step, TutorialStepKind kind)
        {
            fields.Clear();

            switch (kind)
            {
                case TutorialStepKind.Words:
                    Add(fields, step, TutorialStepEntry.TEXT);
                    Add(fields, step, TutorialStepEntry.POSITION);
                    Add(fields, step, TutorialStepEntry.STYLE);
                    break;

                case TutorialStepKind.GoTo:
                    fields.Add(GoToPicker(step.FindPropertyRelative(TutorialStepEntry.GO_TO)));
                    break;

                case TutorialStepKind.Press:
                    fields.Add(new TutorialPicker(step.FindPropertyRelative(TutorialStepEntry.BUTTON), TutorialButtonNames.FindInProject, null));
                    Add(fields, step, TutorialStepEntry.TIMES);
                    break;

                case TutorialStepKind.Wait:
                    Add(fields, step, TutorialStepEntry.SECONDS);
                    break;
            }

            fields.Bind(step.serializedObject);
        }

        private static void Add(VisualElement fields, SerializedProperty step, string field)
        {
            fields.Add(new PropertyField(step.FindPropertyRelative(field)));
        }

        private static TutorialPicker GoToPicker(SerializedProperty goTo)
        {
            CursorNames        names = null;
            Func<List<string>> read  = () =>
            {
                names = CursorNames.FindInProject();

                return names.Labels;
            };

            return new TutorialPicker(goTo, read, label => names.NameOf(label));
        }
    }
}
