using RPGFramework.Core.Databases;
using RPGFramework.Core.Memory;
using RPGFramework.Core.SaveData;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.UI
{
    /// <summary>
    /// The style classes an element showing a member wears for how they are, which the style sheet colours: low on HP, with
    /// a status, or knocked out.
    /// </summary>
    internal static class MemberCondition
    {
        internal const string LOW_HP_CLASS      = "rpg-low-hp";
        internal const string HAS_STATUS_CLASS  = "rpg-has-status";
        internal const string KNOCKED_OUT_CLASS = "rpg-knocked-out";

        private const int LOW_HP_SHARE = 4;

        /// <summary>
        /// Gives <paramref name="holder" /> the classes of the member in roster record <paramref name="record" /> of
        /// <paramref name="values" />: none for no one, -1.
        /// </summary>
        internal static void Show(VisualElement holder, SavePreview values, int record, IStatusDatabase statuses)
        {
            if (record < 0)
            {
                Clear(holder);

                return;
            }

            string hitPointsPath    = PartyPaths.RosterField(record, CoreVariables.ROSTER_HP);
            string maxHitPointsPath = PartyPaths.RosterField(record, CoreVariables.ROSTER_MAX_HP);

            Show(holder, values.ReadNumber(hitPointsPath), values.ReadNumber(maxHitPointsPath), HasStatus(values, record, statuses));
        }

        /// <summary>Gives <paramref name="holder" /> the classes of a member with these HP, with a status or without.</summary>
        internal static void Show(VisualElement holder, double hitPoints, double maxHitPoints, bool hasStatus)
        {
            holder.EnableInClassList(LOW_HP_CLASS, hitPoints > 0 && hitPoints * LOW_HP_SHARE < maxHitPoints);
            holder.EnableInClassList(HAS_STATUS_CLASS, hasStatus);
            holder.EnableInClassList(KNOCKED_OUT_CLASS, hitPoints <= 0);
        }

        private static void Clear(VisualElement holder)
        {
            holder.RemoveFromClassList(LOW_HP_CLASS);
            holder.RemoveFromClassList(HAS_STATUS_CLASS);
            holder.RemoveFromClassList(KNOCKED_OUT_CLASS);
        }

        private static bool HasStatus(SavePreview values, int record, IStatusDatabase statuses)
        {
            for (int i = 0; i < statuses.Statuses.Count; i++)
            {
                if (values.HasStatus(record, statuses.Statuses[i].Status))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
