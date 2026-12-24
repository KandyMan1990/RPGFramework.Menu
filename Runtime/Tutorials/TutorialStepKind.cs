namespace RPGFramework.Menu.Tutorials
{
    /// <summary>What a step of a tutorial does. The numbers are written in the tutorials' file.</summary>
    internal enum TutorialStepKind : byte
    {
        /// <summary>Says something in a message window, and waits for the player.</summary>
        Words = 0,

        /// <summary>Moves the cursor to something by its name, a press at a time.</summary>
        GoTo = 1,

        /// <summary>Presses a button, a number of times.</summary>
        Press = 2,

        /// <summary>Waits, beyond the usual pace.</summary>
        Wait = 3
    }
}
