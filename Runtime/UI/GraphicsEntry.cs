using System;
using RPGFramework.Localisation;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.UI
{
    /// <summary>
    /// The Config menu's entry for how the game's graphics look, one of the project's quality levels: a console's Performance
    /// and Quality, or a computer's Low, Medium and High. Taken out where the platform has fewer than two of
    /// <see cref="Levels" />, so one layout may name every platform's.
    /// </summary>
    [UxmlElement]
    public sealed partial class GraphicsEntry : ValueEntry
    {
        /// <summary>
        /// The quality levels it offers, by the names the project gives them, in this order — comma-separated in the layout,
        /// <c>Performance, Quality</c>. Those the platform does not have are left out.
        /// </summary>
        [UxmlAttribute, DeclaredQualityLevel]
        public string[] Levels { get; set; }

        /// <summary>The sheet holding what each level is called, the level's name its key.</summary>
        [UxmlAttribute, LocalisationSheet]
        public string Sheet { get; set; }

        internal override string[] ValueKeys => Array.ConvertAll(Levels, KeyOf);

        public GraphicsEntry()
        {
            Levels = Array.Empty<string>();
        }

        /// <summary>The key of what the player calls <paramref name="level" />.</summary>
        internal string KeyOf(string level) => $"{Sheet}/{level}";
    }
}
