using RPGFramework.Hashing;
using RPGFramework.Localisation;
using RPGFramework.Menu.Spoils;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.UI
{
    /// <summary>
    /// The points of a kind a battle gave that are still to count, running down as the member, or the party, gets them: a
    /// member's inside a <see cref="PartyMember" />, the party's anywhere else on a <see cref="SpoilsPage" />.
    /// </summary>
    [UxmlElement]
    public sealed partial class SpoilsGained : Label
    {
        /// <summary>The points' name: <c>Experience</c>, or one of the game's own.</summary>
        [UxmlAttribute, DeclaredSpoilsPoints]
        public string Points { get; set; }

        internal ulong PointsHash => Fnv1a64.Hash(Points);

        internal void Show(ISpoilsTally tally, ILocalisationService localisation)
        {
            text = SpoilsPlace.TryGetRecord(this, out int record)
                       ? MenuFormat.Number(tally.GetLeft(PointsHash, record), localisation)
                       : string.Empty;
        }
    }
}
