using RPGFramework.Core.SaveData;
using RPGFramework.Localisation;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.UI
{
    /// <summary>
    /// A number the member's record holds as a change tried would leave it, written as the game's language writes numbers
    /// and classed <c>rpg-raised</c> where it is higher than now or <c>rpg-lowered</c> where lower; with no change tried,
    /// the number as it is. Placed where a menu shows a change: in the Equip menu's <see cref="ChosenMember" />, or a
    /// <see cref="PartyMember" /> of the Shop menu's. Beside a <see cref="PartyMemberNumber" /> of the same field, it is the
    /// number a change would make.
    /// </summary>
    [UxmlElement]
    public sealed partial class PartyMemberNumberChange : Label, IPartyMemberChangeElement
    {
        internal const string RAISED_CLASS  = "rpg-raised";
        internal const string LOWERED_CLASS = "rpg-lowered";

        /// <summary>The field of the member's <c>Roster</c> record shown, as scripts name it: <c>Attack</c>, <c>Stats[2]</c>.</summary>
        [UxmlAttribute]
        public string Field { get; set; }

        void IPartyMemberChangeElement.Show(SavePreview values, SavePreview trial, int record, ILocalisationService localisation)
        {
            RemoveFromClassList(RAISED_CLASS);
            RemoveFromClassList(LOWERED_CLASS);

            if (record < 0)
            {
                text = string.Empty;
                return;
            }

            string path   = PartyPaths.RosterField(record, Field);
            double now    = values.ReadNumber(path);
            double shown  = trial != null ? trial.ReadNumber(path) : now;
            string change = ClassOf(now, shown);

            if (change.Length > 0)
            {
                AddToClassList(change);
            }

            text = MenuFormat.Number(shown, localisation);
        }

        /// <summary>The class a number shown in place of another takes: raised, lowered, or none where the two are equal.</summary>
        internal static string ClassOf(double now, double shown)
        {
            if (shown > now)
            {
                return RAISED_CLASS;
            }

            return shown < now ? LOWERED_CLASS : string.Empty;
        }
    }
}
