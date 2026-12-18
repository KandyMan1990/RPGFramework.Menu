namespace RPGFramework.Menu
{
    /// <summary>
    /// The rows a category of the codex lists, from whether each of its entries is known, in the database's order: only
    /// those known, packed, or every entry in its place, those not yet known locked.
    /// </summary>
    internal sealed class CodexList
    {
        // Each row's place in the category, and whether it is locked; the first Count are listed.
        private readonly int[]  m_Places;
        private readonly bool[] m_Locked;

        private int m_Count;
        private int m_Found;
        private int m_Total;

        /// <param name="capacity">The most entries any category has.</param>
        internal CodexList(int capacity)
        {
            m_Places = new int[capacity];
            m_Locked = new bool[capacity];
            m_Count  = 0;
            m_Found  = 0;
            m_Total  = 0;
        }

        /// <summary>How many rows are listed.</summary>
        internal int Count => m_Count;

        /// <summary>How many of the category's entries are known.</summary>
        internal int Found => m_Found;

        /// <summary>How many entries the category has.</summary>
        internal int Total => m_Total;

        /// <summary>
        /// Lists the first <paramref name="total" /> of <paramref name="known" />, the category's entries in order; with
        /// <paramref name="showsLocked" />, every one in its place, else only those known.
        /// </summary>
        internal void List(bool[] known, int total, bool showsLocked)
        {
            m_Count = 0;
            m_Found = 0;
            m_Total = total;

            for (int place = 0; place < total; place++)
            {
                if (known[place])
                {
                    m_Found++;
                }
                else if (!showsLocked)
                {
                    continue;
                }

                m_Places[m_Count] = place;
                m_Locked[m_Count] = !known[place];
                m_Count++;
            }
        }

        /// <summary>The place in the category of a listed row's entry.</summary>
        internal int PlaceAt(int row) => m_Places[row];

        /// <summary>The number a listed row shows: its entry's place, counting from 1.</summary>
        internal int NumberAt(int row) => m_Places[row] + 1;

        /// <summary>Whether a listed row's entry is not yet known.</summary>
        internal bool IsLocked(int row) => m_Locked[row];

        /// <summary>
        /// The listed row <paramref name="by" /> known entries on from <paramref name="row" />, a known one's, passing
        /// over those locked and wrapping at either end; the row itself where it is the only one known.
        /// </summary>
        internal int Turn(int row, int by)
        {
            int step = by < 0 ? -1 : 1;
            int left = by < 0 ? -by : by;

            while (left > 0)
            {
                row = (row + step + m_Count) % m_Count;

                if (!m_Locked[row])
                {
                    left--;
                }
            }

            return row;
        }
    }
}
