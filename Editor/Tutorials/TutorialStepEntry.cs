using System;
using RPGFramework.Core.Dialogue;
using RPGFramework.Core.Input;
using RPGFramework.Localisation;
using RPGFramework.Menu.Tutorials;
using UnityEngine;

namespace RPGFramework.Menu.Editor
{
    /// <summary>One of a tutorial's steps as an author writes it, each kind reading the fields its drawer shows for it.</summary>
    [Serializable]
    internal sealed class TutorialStepEntry
    {
        internal const string KIND     = nameof(m_Kind);
        internal const string TEXT     = nameof(m_Text);
        internal const string POSITION = nameof(m_Position);
        internal const string STYLE    = nameof(m_Style);
        internal const string GO_TO    = nameof(m_GoTo);
        internal const string BUTTON   = nameof(m_Button);
        internal const string TIMES    = nameof(m_Times);
        internal const string SECONDS  = nameof(m_Seconds);

        [SerializeField, Tooltip("What it does: shows words and waits for the player, moves the cursor to something, presses a button, or waits")]
        private TutorialStepKind m_Kind;

        [SerializeField, LocalisationKey, Tooltip("What the window says")]
        private string m_Text;

        [SerializeField, Tooltip("Where the window's top left corner is, on a screen 1920 by 1080. The window is sized to its text")]
        private Vector2Int m_Position;

        [SerializeField, Tooltip("How the window looks")]
        private DialogueWindowStyle m_Style;

        [SerializeField, Tooltip("What the cursor goes to, a press at a time: a menu's entry, a member, an item, a letter")]
        private string m_GoTo;

        [SerializeField, Tooltip("The button it presses")]
        private string m_Button = CoreActions.CONFIRM;

        [SerializeField, Min(1), Tooltip("How many times it presses it")]
        private int m_Times = 1;

        [SerializeField, Min(0f), Tooltip("The seconds it waits")]
        private float m_Seconds = 1f;

        internal TutorialStepKind Kind => m_Kind;

        internal string Text => m_Text;

        internal Vector2Int Position => m_Position;

        internal DialogueWindowStyle Style => m_Style;

        internal string GoTo => m_GoTo;

        internal string Button => m_Button;

        internal int Times => m_Times;

        internal float Seconds => m_Seconds;
    }
}
