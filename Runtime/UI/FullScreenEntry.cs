using RPGFramework.Localisation;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.UI
{
    /// <summary>
    /// The Config menu's entry for whether the game fills the screen or is in a window, where the machine lets the game
    /// choose; taken out elsewhere.
    /// </summary>
    [UxmlElement]
    public sealed partial class FullScreenEntry : ValueEntry
    {
        /// <summary>The key, <c>Sheet/Key</c>, of what it shows while the game fills the screen.</summary>
        [UxmlAttribute, LocalisationKey]
        public string On { get; set; }

        /// <summary>The key, <c>Sheet/Key</c>, of what it shows while the game is in a window.</summary>
        [UxmlAttribute, LocalisationKey]
        public string Off { get; set; }

        internal override string[] ValueKeys => new[] { On, Off };
    }
}
