using System;
using System.Collections.Generic;
using RPGFramework.Localisation;
using UnityEngine;

namespace RPGFramework.Menu.Editor
{
    /// <summary>One of the game's tutorials as an author writes it.</summary>
    [Serializable]
    internal sealed class TutorialEntry
    {
        internal const string NAME        = nameof(m_Name);
        internal const string MENU        = nameof(m_Menu);
        internal const string CODEX_ENTRY = nameof(m_CodexEntry);
        internal const string STEPS       = nameof(m_Steps);

        [SerializeField, Tooltip("What opens the tutorial names it by, such as Equipping; its hash is what the game holds")]
        private string m_Name;

        [SerializeField, TutorialMenu, Tooltip("The menu it opens and plays")]
        private string m_Menu;

        [SerializeField, TutorialArgument, Tooltip("What its menu is opened on")]
        private string m_OpenedOn;

        [SerializeField, TutorialCodexEntry, Tooltip("The codex entry it belongs to, whose page offers to play it, and which playing it makes known. None for a tutorial the codex does not show")]
        private string m_CodexEntry;

        [SerializeField, TutorialSave, Tooltip("The scenario it plays on, in place of the player's own playthrough, which is put back as it ends")]
        private string m_Save;

        [SerializeField, LocalisationSheet, Tooltip("The sheets its words are in, and any word or name they put in is in")]
        private string[] m_Sheets = Array.Empty<string>();

        [SerializeField, Tooltip("What it does, in order. The last steps back out of every menu, as it is over when its own closes")]
        private TutorialStepEntry[] m_Steps = Array.Empty<TutorialStepEntry>();

        internal string Name => m_Name;

        internal string Menu => m_Menu;

        internal string OpenedOn => m_OpenedOn;

        internal string CodexEntry => m_CodexEntry;

        internal string Save => m_Save;

        internal IReadOnlyList<string> Sheets => m_Sheets;

        internal IReadOnlyList<TutorialStepEntry> Steps => m_Steps;
    }
}
