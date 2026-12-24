namespace RPGFramework.Menu.Tutorials
{
    /// <summary>The game's tutorials, by the hashes of their names.</summary>
    internal interface ITutorialDatabase
    {
        /// <summary>How long a tutorial waits before each press, and before each of its words.</summary>
        float SecondsBetweenPresses { get; }

        /// <summary>False for a name no tutorial has.</summary>
        bool TryGetDefinition(ulong tutorial, out TutorialDefinition definition);

        /// <summary>The hash of the name of the tutorial belonging to a codex entry, by that entry's; 0 where none does.</summary>
        ulong FindFor(ulong codexEntry);
    }
}
