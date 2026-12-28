using RPGFramework.Core.SaveData;
using RPGFramework.Localisation;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.UI
{
    /// <summary>
    /// How much a number of the member's has gone up since the victory screens opened, whatever a level raises in the game,
    /// written <c>+2</c>; empty while it has not. Inside a <see cref="PartyMember" /> on a <see cref="SpoilsPage" />, beside a
    /// <see cref="PartyMemberNumber" /> of the same field, which shows what it is now.
    /// </summary>
    [UxmlElement]
    public sealed partial class SpoilsRaised : Label
    {
        private const string SIGN = "+";

        /// <summary>The field of the member's <c>Roster</c> record compared, as scripts name it: <c>Attack</c>, <c>Stats[2]</c>.</summary>
        [UxmlAttribute]
        public string Field { get; set; }

        /// <summary>Shows what the member has gained in <paramref name="now" /> over <paramref name="before" />.</summary>
        internal void Show(SavePreview before, SavePreview now, ILocalisationService localisation)
        {
            text = SpoilsPlace.TryGetRecord(this, out int record)
                       ? Write(Raised(before, now, record), localisation)
                       : string.Empty;
        }

        private double Raised(SavePreview before, SavePreview now, int record)
        {
            string path = PartyPaths.RosterField(record, Field);

            return now.ReadNumber(path) - before.ReadNumber(path);
        }

        /// <summary>A rise as the game's language writes it, its sign before it; nothing for no rise.</summary>
        internal static string Write(double raised, ILocalisationService localisation)
        {
            return raised > 0 ? SIGN + MenuFormat.Number(raised, localisation) : string.Empty;
        }
    }
}
