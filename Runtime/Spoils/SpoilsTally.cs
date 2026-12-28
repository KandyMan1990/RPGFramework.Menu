using System.Collections.Generic;
using RPGFramework.Battle.SharedTypes;
using RPGFramework.Core.Levels;
using RPGFramework.Core.Store;
using RPGFramework.Hashing;

namespace RPGFramework.Menu.Spoils
{
    /// <summary>
    /// What a battle gave and how much of it is still to count, for the victory screens to show. Points are asked for by the
    /// hash of their name and a member's roster record, -1 for the party's.
    /// </summary>
    public interface ISpoilsTally
    {
        /// <summary>The money still to count.</summary>
        uint MoneyLeft { get; }

        /// <summary>How many points of a kind were won, counted or not.</summary>
        uint GetWon(ulong points, int record);

        /// <summary>How many points of a kind are still to count.</summary>
        uint GetLeft(ulong points, int record);

        /// <summary>How many more points of a kind it takes to reach whatever comes next, a level for experience; 0 where nothing does.</summary>
        uint GetToNext(ulong points, int record);

        /// <summary>Whether the member in a roster record has gained a level from what has been counted.</summary>
        bool HasGrown(int record);
    }

    /// <summary>
    /// Gives what is counted as it is: experience through Core, any other points through the game's growth provider, money to
    /// the party, keeping who gained a level and what there is to say of it.
    /// </summary>
    internal sealed class SpoilsTally : ISpoilsTally
    {
        private readonly BattleSpoils       m_Spoils;
        private readonly IExperienceService m_Experience;
        private readonly IGrowthProvider    m_Growth;
        private readonly IMoneyStore        m_Money;
        private readonly ulong              m_ExperienceName;
        private readonly uint[]             m_PointsLeft;
        private readonly HashSet<int>       m_Grown;
        private readonly Queue<SpoilsText>  m_Texts;

        private uint m_MoneyLeft;

        internal SpoilsTally(BattleSpoils spoils, IExperienceService experience, IGrowthProvider growth, IMoneyStore money)
        {
            m_Spoils         = spoils;
            m_Experience     = experience;
            m_Growth         = growth;
            m_Money          = money;
            m_ExperienceName = Fnv1a64.Hash(SpoilsPoints.EXPERIENCE);
            m_PointsLeft     = new uint[spoils.Points.Count];
            m_Grown          = new HashSet<int>();
            m_Texts          = new Queue<SpoilsText>();
            m_MoneyLeft      = spoils.Money;

            for (int i = 0; i < m_PointsLeft.Length; i++)
            {
                m_PointsLeft[i] = spoils.Points[i].Amount;
            }
        }

        uint ISpoilsTally.MoneyLeft => m_MoneyLeft;

        uint ISpoilsTally.GetWon(ulong points, int record)
        {
            int won = Find(points, record);

            return won < 0 ? 0 : m_Spoils.Points[won].Amount;
        }

        uint ISpoilsTally.GetLeft(ulong points, int record)
        {
            int won = Find(points, record);

            return won < 0 ? 0 : m_PointsLeft[won];
        }

        uint ISpoilsTally.GetToNext(ulong points, int record)
        {
            return IsExperience(points, record) ? m_Experience.GetToNext(record) : m_Growth.GetToNext(record, points);
        }

        bool ISpoilsTally.HasGrown(int record) => m_Grown.Contains(record);

        /// <summary>The money still to count.</summary>
        internal uint MoneyLeft => m_MoneyLeft;

        /// <summary>How much of one of the battle's points, by its place among them, is still to count.</summary>
        internal uint GetPointsLeft(int won) => m_PointsLeft[won];

        /// <summary>Gives some of one of the battle's points, by its place among them; whether it gained anyone a level.</summary>
        internal bool GivePoints(int won, uint amount)
        {
            SpoilsPoints points = m_Spoils.Points[won];
            Growth       growth = IsExperience(points.Points, points.Record)
                                      ? m_Experience.Give(points.Record, amount)
                                      : m_Growth.AddPoints(points.Record, points.Points, amount);

            m_PointsLeft[won] -= amount;

            for (int i = 0; i < growth.Texts.Count; i++)
            {
                m_Texts.Enqueue(new SpoilsText(growth.Texts[i], points.Record));
            }

            if (growth.Levels == 0)
            {
                return false;
            }

            m_Grown.Add(points.Record);

            return true;
        }

        internal void GiveMoney(uint amount)
        {
            m_Money.AddMoney(amount);
            m_MoneyLeft -= amount;
        }

        /// <summary>The next thing to tell the player, in the order it came, each once; false for nothing more.</summary>
        internal bool TryTakeText(out SpoilsText text) => m_Texts.TryDequeue(out text);

        private bool IsExperience(ulong points, int record) => points == m_ExperienceName && record != SpoilsPoints.PARTY;

        private int Find(ulong points, int record)
        {
            for (int i = 0; i < m_Spoils.Points.Count; i++)
            {
                if (m_Spoils.Points[i].Points == points && m_Spoils.Points[i].Record == record)
                {
                    return i;
                }
            }

            return -1;
        }
    }
}
