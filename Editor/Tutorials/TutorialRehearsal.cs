using System.Collections.Generic;
using RPGFramework.Core.Input;
using RPGFramework.Menu.Tutorials;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Editor
{
    /// <summary>
    /// One tutorial playing for its author: where they drag its words, and what they press once they have the menus, written to
    /// the tutorial in its database as it happens, each undone by itself.
    /// </summary>
    internal sealed class TutorialRehearsal : ITutorialRehearsal
    {
        private readonly TutorialDatabaseAsset m_Database;
        private readonly int                   m_Tutorial;
        private readonly int                   m_StopAt;
        private readonly int                   m_FirstRecorded;
        private readonly TutorialRecorder      m_Recorder;

        /// <param name="database">The database it is written to.</param>
        /// <param name="tutorial">Its place there.</param>
        /// <param name="stopAt">As <see cref="ITutorialRehearsal.StopAt" /> has it.</param>
        /// <param name="recorder">Makes steps of what is pressed.</param>
        internal TutorialRehearsal(TutorialDatabaseAsset database, int tutorial, int stopAt, TutorialRecorder recorder)
        {
            m_Database      = database;
            m_Tutorial      = tutorial;
            m_StopAt        = stopAt;
            m_FirstRecorded = database.Tutorials[tutorial].Steps.Count;
            m_Recorder      = recorder;
        }

        int ITutorialRehearsal.StopAt => m_StopAt;

        void ITutorialRehearsal.OnWordsMoved(int step, Vector2Int position)
        {
            SerializedObject   serialized = new SerializedObject(m_Database);
            SerializedProperty steps      = StepsIn(serialized);

            // One deleted since it began to play.
            if (step >= steps.arraySize)
            {
                return;
            }

            steps.GetArrayElementAtIndex(step).FindPropertyRelative(TutorialStepEntry.POSITION).vector2IntValue = position;

            serialized.ApplyModifiedProperties();
        }

        void ITutorialRehearsal.OnMoving(ICursorMenu menu)
        {
            m_Recorder.OnMoving(menu);
        }

        void ITutorialRehearsal.OnMoved(NavigationMoveEvent.Direction direction, ICursorMenu menu)
        {
            m_Recorder.OnMoved(direction, menu);

            WriteRecorded();
        }

        void ITutorialRehearsal.OnPressed(ulong button, ICursorMenu menu)
        {
            m_Recorder.OnPressed(button, menu);

            WriteRecorded();
        }

        private void WriteRecorded()
        {
            SerializedObject            serialized = new SerializedObject(m_Database);
            SerializedProperty          steps      = StepsIn(serialized);
            IReadOnlyList<RecordedStep> recorded   = m_Recorder.Steps;

            steps.arraySize = m_FirstRecorded + recorded.Count;

            // A step made by lengthening the list starts as the last one's copy, so each field is set, those its kind leaves alone to a new step's.
            for (int i = 0; i < recorded.Count; i++)
            {
                RecordedStep       step    = recorded[i];
                SerializedProperty written = steps.GetArrayElementAtIndex(m_FirstRecorded + i);
                bool               goesTo  = step.Kind == TutorialStepKind.GoTo;

                written.FindPropertyRelative(TutorialStepEntry.KIND).intValue      = (int)step.Kind;
                written.FindPropertyRelative(TutorialStepEntry.TEXT).stringValue   = string.Empty;
                written.FindPropertyRelative(TutorialStepEntry.GO_TO).stringValue  = goesTo ? step.Name : string.Empty;
                written.FindPropertyRelative(TutorialStepEntry.BUTTON).stringValue = goesTo ? CoreActions.CONFIRM : step.Name;
                written.FindPropertyRelative(TutorialStepEntry.TIMES).intValue     = goesTo ? 1 : step.Times;

                written.FindPropertyRelative(TutorialStepEntry.POSITION).vector2IntValue = Vector2Int.zero;
                written.FindPropertyRelative(TutorialStepEntry.STYLE).intValue           = 0;
                written.FindPropertyRelative(TutorialStepEntry.SECONDS).floatValue       = 1f;
            }

            serialized.ApplyModifiedProperties();
        }

        private SerializedProperty StepsIn(SerializedObject serialized)
        {
            return serialized.FindProperty(TutorialDatabaseAsset.TUTORIALS).GetArrayElementAtIndex(m_Tutorial).FindPropertyRelative(TutorialEntry.STEPS);
        }
    }
}
