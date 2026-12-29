using RPGFramework.Core.Input;
using RPGFramework.Menu.Editor;
using RPGFramework.Menu.SharedTypes;
using RPGFramework.Menu.SharedTypes.Constants;
using RPGFramework.Menu.Tests.LayoutContents;
using RPGFramework.Menu.Tests.Tutorials.Fakes;
using RPGFramework.Menu.Tutorials;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Tests.Tutorials
{
    /// <summary>
    /// A Tutorial Database of one tutorial with nothing wrong, a step of each kind, as an author writes it in its inspector, in
    /// a project holding everything it names and the shop <see cref="SHOP" />.
    /// </summary>
    internal sealed class TutorialToCheck
    {
        internal const string NAME    = "Equipping";
        internal const string TEXT    = "Lessons/Welcome";
        internal const string SHEET   = "Lessons";
        internal const string GO_TO   = "Potion";
        internal const string SHOP    = "GeneralStore";
        internal const string COUNTER = "Counter";
        internal const string ENTRY   = "HowToEquip";
        internal const float  PACE    = 0.75f;
        internal const float  SECONDS = 1.5f;
        internal const int    TIMES   = 3;

        internal const int WORDS = 0;
        internal const int GOING = 1;
        internal const int PRESS = 2;
        internal const int WAIT  = 3;

        private readonly TutorialDatabaseAsset m_Database;
        private readonly FakeMenuTexts         m_Texts;
        private readonly FakeScenarios         m_Scenarios;
        private readonly IMenuNames            m_Menus;

        internal TutorialToCheck()
        {
            m_Database  = ScriptableObject.CreateInstance<TutorialDatabaseAsset>();
            m_Texts     = new FakeMenuTexts();
            m_Scenarios = new FakeScenarios();
            m_Menus     = new DeclaredMenuNames(Declared());

            SerializedObject database = new SerializedObject(m_Database);

            database.FindProperty("m_TimeBetweenPresses").floatValue        = PACE;
            database.FindProperty(TutorialDatabaseAsset.TUTORIALS).arraySize = 1;
            database.ApplyModifiedPropertiesWithoutUndo();

            Set(TutorialEntry.NAME, NAME);
            Set(TutorialEntry.MENU, MenuIds.ITEM);
            Set("m_Save", FakeScenarios.NAME);
            Set(TutorialEntry.CODEX_ENTRY, ENTRY);
            SetSheets(SHEET);
            SetSteps(TutorialStepKind.Words, TutorialStepKind.GoTo, TutorialStepKind.Press, TutorialStepKind.Wait);

            SetStep(WORDS, TutorialStepEntry.TEXT, TEXT);
            SetStep(GOING, TutorialStepEntry.GO_TO, GO_TO);
            SetStep(PRESS, TutorialStepEntry.BUTTON, CoreActions.CANCEL);

            SerializedObject steps = new SerializedObject(m_Database);

            Step(steps, WORDS).FindPropertyRelative(TutorialStepEntry.POSITION).vector2IntValue = Position;
            Step(steps, WORDS).FindPropertyRelative(TutorialStepEntry.STYLE).intValue           = 1;
            steps.ApplyModifiedPropertiesWithoutUndo();

            SetTimes(TIMES);
            SetSeconds(SECONDS);
        }

        internal static Vector2Int Position => new Vector2Int(480, 120);

        internal FakeMenuTexts Texts => m_Texts;

        internal byte[] Save => m_Scenarios.Save;

        internal string[] Problems => TutorialExport.Problems(m_Database, Held());

        internal byte[] Write() => TutorialExport.Write(m_Database, m_Menus, m_Scenarios);

        /// <summary>Sets one of the tutorial's fields.</summary>
        internal void Set(string field, string value)
        {
            SerializedObject database = new SerializedObject(m_Database);

            Tutorial(database).FindPropertyRelative(field).stringValue = value;
            database.ApplyModifiedPropertiesWithoutUndo();
        }

        internal void SetSheets(params string[] sheets)
        {
            SerializedObject   database = new SerializedObject(m_Database);
            SerializedProperty listed   = Tutorial(database).FindPropertyRelative("m_Sheets");

            listed.arraySize = sheets.Length;

            for (int i = 0; i < sheets.Length; i++)
            {
                listed.GetArrayElementAtIndex(i).stringValue = sheets[i];
            }

            database.ApplyModifiedPropertiesWithoutUndo();
        }

        internal void SetSteps(params TutorialStepKind[] kinds)
        {
            SerializedObject   database = new SerializedObject(m_Database);
            SerializedProperty steps    = Tutorial(database).FindPropertyRelative("m_Steps");

            steps.arraySize = kinds.Length;

            for (int i = 0; i < kinds.Length; i++)
            {
                steps.GetArrayElementAtIndex(i).FindPropertyRelative(TutorialStepEntry.KIND).intValue = (int)kinds[i];
            }

            database.ApplyModifiedPropertiesWithoutUndo();
        }

        internal void SetStep(int step, string field, string value)
        {
            SerializedObject database = new SerializedObject(m_Database);

            Step(database, step).FindPropertyRelative(field).stringValue = value;
            database.ApplyModifiedPropertiesWithoutUndo();
        }

        internal void SetTimes(int times)
        {
            SerializedObject database = new SerializedObject(m_Database);

            Step(database, PRESS).FindPropertyRelative(TutorialStepEntry.TIMES).intValue = times;
            database.ApplyModifiedPropertiesWithoutUndo();
        }

        internal void SetSeconds(float seconds)
        {
            SerializedObject database = new SerializedObject(m_Database);

            Step(database, WAIT).FindPropertyRelative(TutorialStepEntry.SECONDS).floatValue = seconds;
            database.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Adds the same tutorial again.</summary>
        internal void Repeat() => RepeatAs(NAME);

        /// <summary>Adds the same tutorial again, by another name.</summary>
        internal void RepeatAs(string name)
        {
            SerializedObject   database  = new SerializedObject(m_Database);
            SerializedProperty tutorials = database.FindProperty(TutorialDatabaseAsset.TUTORIALS);

            tutorials.InsertArrayElementAtIndex(0);
            tutorials.GetArrayElementAtIndex(1).FindPropertyRelative(TutorialEntry.NAME).stringValue = name;
            database.ApplyModifiedPropertiesWithoutUndo();
        }

        internal void Destroy()
        {
            Object.DestroyImmediate(m_Database);
        }

        private TutorialNamesHeld Held()
        {
            const string LAYOUT = "Packages/com.rpgframework.menu/Tests/Editor/Tutorials/EntriesToGoTo.uxml";

            CursorNames cursor = new CursorNames();

            cursor.AddAll("Items", new[] { GO_TO });
            cursor.AddLayout(MenuIds.PARTY, AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(LAYOUT), new FakeLetters());

            return new TutorialNamesHeld(m_Menus,
                                         _ => new[] { SHOP },
                                         cursor,
                                         new[] { CoreActions.CONFIRM, CoreActions.CANCEL },
                                         new[] { ENTRY },
                                         new[] { FakeScenarios.NAME },
                                         sheet => sheet == SHEET || sheet == "Items",
                                         m_Texts);
        }

        // The framework's own, and a game's opened on a number.
        private static DeclaredMenu[] Declared()
        {
            DeclaredMenu[] menus = new DeclaredMenu[MenusToCheck.Framework.Length + 1];

            MenusToCheck.Framework.CopyTo(menus, 0);
            menus[menus.Length - 1] = new DeclaredMenu(COUNTER, typeof(IMenu), MenuArgumentType.Number);

            return menus;
        }

        private static SerializedProperty Tutorial(SerializedObject database)
        {
            return database.FindProperty(TutorialDatabaseAsset.TUTORIALS).GetArrayElementAtIndex(0);
        }

        private static SerializedProperty Step(SerializedObject database, int step)
        {
            return Tutorial(database).FindPropertyRelative("m_Steps").GetArrayElementAtIndex(step);
        }
    }
}
