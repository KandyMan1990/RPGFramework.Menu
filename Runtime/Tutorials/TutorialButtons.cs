using RPGFramework.Hashing;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Tutorials
{
    /// <summary>
    /// The buttons a tutorial presses, each by its name's hash: Core's Confirm and Cancel, the four directions, and any other
    /// action a menu reads, by the action's name.
    /// </summary>
    internal static class TutorialButtons
    {
        internal const string UP    = "Up";
        internal const string DOWN  = "Down";
        internal const string LEFT  = "Left";
        internal const string RIGHT = "Right";

        private static readonly ulong m_Up    = Fnv1a64.Hash(UP);
        private static readonly ulong m_Down  = Fnv1a64.Hash(DOWN);
        private static readonly ulong m_Left  = Fnv1a64.Hash(LEFT);
        private static readonly ulong m_Right = Fnv1a64.Hash(RIGHT);

        /// <summary>The direction a button is; none for any other button.</summary>
        internal static NavigationMoveEvent.Direction ToDirection(ulong button)
        {
            if (button == m_Up)
            {
                return NavigationMoveEvent.Direction.Up;
            }

            if (button == m_Down)
            {
                return NavigationMoveEvent.Direction.Down;
            }

            if (button == m_Left)
            {
                return NavigationMoveEvent.Direction.Left;
            }

            return button == m_Right ? NavigationMoveEvent.Direction.Right : NavigationMoveEvent.Direction.None;
        }

#if UNITY_EDITOR
        /// <summary>Authoring only. The button a direction is, one of the four.</summary>
        internal static string NameOf(NavigationMoveEvent.Direction direction)
        {
            return direction switch
                   {
                       NavigationMoveEvent.Direction.Up   => UP,
                       NavigationMoveEvent.Direction.Down => DOWN,
                       NavigationMoveEvent.Direction.Left => LEFT,
                       _                                  => RIGHT
                   };
        }
#endif
    }
}
