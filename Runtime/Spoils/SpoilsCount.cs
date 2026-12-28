using Unity.Mathematics;

namespace RPGFramework.Menu.Spoils
{
    /// <summary>
    /// A victory screen's numbers running down together, each over seconds of its own, so that a few points are soon counted and
    /// a great many take no longer than the longest, and how much of each is given by now.
    /// </summary>
    internal sealed class SpoilsCount
    {
        private readonly uint[]  m_Amounts;
        private readonly uint[]  m_Given;
        private readonly float[] m_Seconds;
        private readonly float   m_Longest;

        private float m_Elapsed;

        /// <summary>
        /// Each amount taking <paramref name="secondsAPoint" /> for every one of its points, and at most
        /// <paramref name="longest" /> altogether.
        /// </summary>
        internal SpoilsCount(uint[] amounts, float secondsAPoint, float longest)
        {
            m_Amounts = amounts;
            m_Given   = new uint[amounts.Length];
            m_Seconds = new float[amounts.Length];
            m_Longest = 0f;
            m_Elapsed = 0f;

            for (int i = 0; i < amounts.Length; i++)
            {
                m_Seconds[i] = math.min(amounts[i] * secondsAPoint, longest);
                m_Longest    = math.max(m_Longest, m_Seconds[i]);
            }
        }

        /// <summary>Whether all of each is given.</summary>
        internal bool IsOver => m_Elapsed >= m_Longest;

        internal void Tick(float deltaTime)
        {
            m_Elapsed = math.min(m_Elapsed + deltaTime, m_Longest);
        }

        internal void Finish()
        {
            m_Elapsed = m_Longest;
        }

        /// <summary>How much more of an amount is given since it was last asked for.</summary>
        internal uint Take(int amount)
        {
            float seconds = m_Seconds[amount];
            uint  byNow   = m_Elapsed >= seconds ? m_Amounts[amount] : (uint)((double)m_Amounts[amount] * m_Elapsed / seconds);
            uint  more    = byNow - m_Given[amount];

            m_Given[amount] = byNow;

            return more;
        }
    }
}
