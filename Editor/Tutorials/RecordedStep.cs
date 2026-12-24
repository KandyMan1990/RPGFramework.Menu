using RPGFramework.Menu.Tutorials;

namespace RPGFramework.Menu.Editor
{
    /// <summary>A step an author's own presses came to: a <see cref="TutorialStepKind.GoTo" /> or a <see cref="TutorialStepKind.Press" />.</summary>
    internal sealed class RecordedStep
    {
        internal TutorialStepKind Kind { get; }

        /// <summary>What the cursor went to, or the button pressed.</summary>
        internal string Name { get; }

        /// <summary>How many times the button was pressed.</summary>
        internal int Times { get; }

        internal RecordedStep(TutorialStepKind kind, string name, int times)
        {
            Kind  = kind;
            Name  = name;
            Times = times;
        }
    }
}
