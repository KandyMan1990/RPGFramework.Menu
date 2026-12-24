using UnityEngine.UIElements;

namespace RPGFramework.Menu.UI
{
    /// <summary>
    /// A Codex menu's entry listing one category of the codex, as its database declares it: only the entries known, packed,
    /// or with <see cref="ShowsLocked" /> every entry in its place, those not yet known locked, as a numbered bestiary shows
    /// the gaps.
    /// </summary>
    [UxmlElement]
    public sealed partial class CodexMenuEntry : MenuEntry
    {
        /// <summary>The category it lists, such as <c>Bestiary</c>.</summary>
        [UxmlAttribute, DeclaredCodexCategory]
        public string Category { get; set; }

        /// <summary>Whether it lists every entry in its place, those not yet known locked, rather than only those known.</summary>
        [UxmlAttribute]
        public bool ShowsLocked { get; set; }

        // Every category's entry runs the same command.
        private protected override string Purpose => Category;
    }
}
