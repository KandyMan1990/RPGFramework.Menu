using RPGFramework.Core.Dialogue;
using UnityEngine;

namespace RPGFramework.Menu.Tutorials
{
    /// <summary>One step of a tutorial, holding only what its kind reads.</summary>
    internal sealed class TutorialStep
    {
        internal TutorialStepKind Kind { get; }

        /// <summary>A hash: the key of what the words say, the name of what the cursor goes to, or the button pressed.</summary>
        internal ulong Name { get; }

        /// <summary>Where the words' window opens, in the UI's units.</summary>
        internal Vector2Int Position { get; }

        internal DialogueWindowStyle Style { get; }

        /// <summary>How many times the button is pressed.</summary>
        internal int Times { get; }

        /// <summary>How long it waits.</summary>
        internal float Seconds { get; }

        private TutorialStep(TutorialStepKind kind, ulong name, Vector2Int position, DialogueWindowStyle style, int times, float seconds)
        {
            Kind     = kind;
            Name     = name;
            Position = position;
            Style    = style;
            Times    = times;
            Seconds  = seconds;
        }

        internal static TutorialStep Words(ulong key, Vector2Int position, DialogueWindowStyle style)
        {
            return new TutorialStep(TutorialStepKind.Words, key, position, style, 0, 0f);
        }

        internal static TutorialStep GoTo(ulong name)
        {
            return new TutorialStep(TutorialStepKind.GoTo, name, default, default, 0, 0f);
        }

        internal static TutorialStep Press(ulong button, int times)
        {
            return new TutorialStep(TutorialStepKind.Press, button, default, default, times, 0f);
        }

        internal static TutorialStep Wait(float seconds)
        {
            return new TutorialStep(TutorialStepKind.Wait, 0, default, default, 0, seconds);
        }
    }
}
