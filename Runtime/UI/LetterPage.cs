using RPGFramework.Localisation;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.UI
{
    /// <summary>
    /// Name entry's entry showing a page of letters, those of the text <see cref="Letters" /> names in the player's
    /// language: a line a row, a letter a place, a space a gap. Left out where that language's text is empty, so a layout
    /// can have a page only some languages fill.
    /// </summary>
    [UxmlElement]
    public sealed partial class LetterPage : MenuEntry
    {
        /// <summary>The key of its letters, <c>Sheet/Key</c>.</summary>
        [UxmlAttribute, LocalisationKey]
        public string Letters { get; set; }
    }
}
