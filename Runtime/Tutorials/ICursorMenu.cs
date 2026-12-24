using UnityEngine.UIElements;

namespace RPGFramework.Menu.Tutorials
{
    /// <summary>A menu whose cursor a tutorial can move to something by name: every menu deriving <c>Menu</c>.</summary>
    internal interface ICursorMenu
    {
        /// <summary>
        /// The next press on the way from the cursor to what is named <paramref name="name" />, a hash; none where it is there
        /// already. False where no presses lead to it.
        /// </summary>
        bool TryFindStep(ulong name, out NavigationMoveEvent.Direction direction);
    }
}
