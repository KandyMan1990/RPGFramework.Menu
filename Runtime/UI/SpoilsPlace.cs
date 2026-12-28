using RPGFramework.Battle.SharedTypes;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.UI
{
    /// <summary>Whose points an element of the victory screens shows, by where it stands in the layout.</summary>
    internal static class SpoilsPlace
    {
        /// <summary>The class of a member, or a page, with nothing won to show.</summary>
        internal const string WON_NONE_CLASS = "rpg-won-none";

        /// <summary>
        /// The roster record of the <see cref="PartyMember" /> <paramref name="element" /> is inside, or the party's -1 for one
        /// inside none; false where that member shows no one.
        /// </summary>
        internal static bool TryGetRecord(VisualElement element, out int record)
        {
            PartyMember member = element.GetFirstAncestorOfType<PartyMember>();

            record = member == null ? SpoilsPoints.PARTY : member.Record;

            return member == null || member.Record >= 0;
        }
    }
}
