#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Tutorials
{
    /// <summary>
    /// Authoring only. How the Game Data window has a tutorial play in the running game, and what it is told as it does: where
    /// the author drags its words, and once it has handed them the menus, what they press.
    /// </summary>
    internal interface ITutorialRehearsal
    {
        /// <summary>
        /// The step it goes straight to, without its pauses or the words before it, and stops at until Confirm: below 0 to
        /// play from the first as the game would, and the number of its steps to take them all and hand the menus over.
        /// </summary>
        int StopAt { get; }

        /// <summary>The author dropped a step's words with their window's top left corner there.</summary>
        void OnWordsMoved(int step, Vector2Int position);

        /// <summary>The author is about to move the cursor of a menu; null for one that names nothing.</summary>
        void OnMoving(ICursorMenu menu);

        /// <summary>The menu has taken the direction the author pressed.</summary>
        void OnMoved(NavigationMoveEvent.Direction direction, ICursorMenu menu);

        /// <summary>The author pressed a button, by its name's hash, which the menu, null for one that names nothing, is about to take.</summary>
        void OnPressed(ulong button, ICursorMenu menu);
    }
}
#endif
