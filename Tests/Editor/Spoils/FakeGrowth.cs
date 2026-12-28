using System.Collections.Generic;
using RPGFramework.Core.Levels;

namespace RPGFramework.Menu.Tests.Spoils
{
    /// <summary>
    /// Experience and a game's own points together, a level every hundred of either, each level saying the text it is told to.
    /// What each roster record has been given is counted apart, the party's at -1.
    /// </summary>
    internal sealed class FakeGrowth : IExperienceService, IGrowthProvider
    {
        private const uint A_LEVEL = 100;

        private readonly ulong                 m_Text;
        private readonly Dictionary<int, uint> m_Experience;
        private readonly Dictionary<int, uint> m_Points;

        /// <param name="text">The key of what a level gained says; 0 for nothing.</param>
        internal FakeGrowth(ulong text)
        {
            m_Text       = text;
            m_Experience = new Dictionary<int, uint>();
            m_Points     = new Dictionary<int, uint>();
        }

        internal uint ExperienceOf(int record) => m_Experience.GetValueOrDefault(record);

        internal uint PointsOf(int record) => m_Points.GetValueOrDefault(record);

        Growth IExperienceService.Give(int record, uint experience) => Give(m_Experience, record, experience);

        uint IExperienceService.GetToNext(int record) => A_LEVEL - ExperienceOf(record) % A_LEVEL;

        string[] IGrowthProvider.SheetNames => new string[0];

        ulong[] IGrowthProvider.OnLevelGained(int record, int level) => new ulong[0];

        Growth IGrowthProvider.AddPoints(int record, ulong points, uint amount) => Give(m_Points, record, amount);

        uint IGrowthProvider.GetToNext(int record, ulong points) => A_LEVEL - PointsOf(record) % A_LEVEL;

        private Growth Give(Dictionary<int, uint> to, int record, uint amount)
        {
            uint before = to.GetValueOrDefault(record);
            uint after  = before + amount;
            int  levels = (int)(after / A_LEVEL - before / A_LEVEL);

            to[record] = after;

            return new Growth(levels, levels > 0 && m_Text != 0 ? new[] { m_Text } : new ulong[0]);
        }
    }
}
