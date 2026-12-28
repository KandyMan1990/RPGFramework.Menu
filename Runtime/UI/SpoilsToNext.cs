using RPGFramework.Hashing;
using RPGFramework.Localisation;
using RPGFramework.Menu.Spoils;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.UI
{
    /// <summary>
    /// How many more points of a kind the member needs for whatever comes next, a level for experience, falling as they count;
    /// empty where nothing does. Inside a <see cref="PartyMember" />, or the party's anywhere else on a
    /// <see cref="SpoilsPage" />.
    /// </summary>
    [UxmlElement]
    public sealed partial class SpoilsToNext : Label
    {
        /// <summary>The points' name: <c>Experience</c>, or one of the game's own.</summary>
        [UxmlAttribute, DeclaredSpoilsPoints]
        public string Points { get; set; }

        internal void Show(ISpoilsTally tally, ILocalisationService localisation)
        {
            uint next = SpoilsPlace.TryGetRecord(this, out int record) ? tally.GetToNext(Fnv1a64.Hash(Points), record) : 0;

            text = next == 0 ? string.Empty : MenuFormat.Number(next, localisation);
        }
    }
}
