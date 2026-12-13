using Unity.Mathematics;

namespace RPGFramework.Menu
{
    /// <summary>How many of something the player is choosing to buy or sell: from one to the most they can.</summary>
    internal sealed class ShopQuantity
    {
        private const int FEWEST = 1;

        private readonly int m_Most;

        private int m_Count;

        internal ShopQuantity(int most)
        {
            m_Most  = most;
            m_Count = FEWEST;
        }

        internal int Count => m_Count;

        /// <summary>Changes how many by <paramref name="by" />, as far as it can go; whether it changed.</summary>
        internal bool Step(int by)
        {
            int count = math.clamp(m_Count + by, FEWEST, m_Most);

            if (count == m_Count)
            {
                return false;
            }

            m_Count = count;

            return true;
        }
    }
}
