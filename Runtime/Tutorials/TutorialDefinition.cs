namespace RPGFramework.Menu.Tutorials
{
    /// <summary>One of the game's tutorials: the menu it opens, the save it plays on and what it does there.</summary>
    internal sealed class TutorialDefinition
    {
        /// <summary>The hash of its name, which whatever plays it gives.</summary>
        internal ulong Tutorial { get; }

        /// <summary>The hash of the name of the menu it opens.</summary>
        internal ulong Menu { get; }

        /// <summary>What that menu is opened on, as <c>MenuArgs</c> holds it.</summary>
        internal ulong Argument { get; }

        /// <summary>The hash of the name of the codex entry it belongs to; 0 for none.</summary>
        internal ulong CodexEntry { get; }

        /// <summary>The save it plays on, a save file's bytes.</summary>
        internal byte[] Save { get; }

        /// <summary>The sheets its words need, by their names' hashes.</summary>
        internal ulong[] Sheets { get; }

        internal TutorialStep[] Steps { get; }

#if UNITY_EDITOR
        /// <summary>Authoring only. How the Game Data window has it play; null as the game plays it.</summary>
        internal ITutorialRehearsal Rehearsal { get; set; }
#endif

        internal TutorialDefinition(ulong tutorial, ulong menu, ulong argument, ulong codexEntry, byte[] save, ulong[] sheets, TutorialStep[] steps)
        {
            Tutorial   = tutorial;
            Menu       = menu;
            Argument   = argument;
            CodexEntry = codexEntry;
            Save       = save;
            Sheets     = sheets;
            Steps      = steps;

#if UNITY_EDITOR
            Rehearsal = null;
#endif
        }
    }
}
