namespace RPGFramework.Menu.Spoils
{
    /// <summary>One page of the victory screens, as the player turns to it.</summary>
    internal readonly struct SpoilsPageContents
    {
        /// <summary>How many goods it lists at once; 0 for none.</summary>
        internal int Rows { get; }

        /// <summary>Whether nothing it shows was won.</summary>
        internal bool IsEmpty { get; }

        /// <summary>Whether it is passed over where it is empty, as its layout says.</summary>
        internal bool IsSkippedWhenEmpty { get; }

        internal SpoilsPageContents(int rows, bool isEmpty, bool isSkippedWhenEmpty)
        {
            Rows               = rows;
            IsEmpty            = isEmpty;
            IsSkippedWhenEmpty = isSkippedWhenEmpty;
        }
    }

    /// <summary>
    /// What the victory screens show next: more goods, where the page lists fewer at once than were won, or the next page.
    /// With every page passed over the last is shown all the same, as there is nothing behind the screens to go back to.
    /// </summary>
    internal sealed class SpoilsPages
    {
        private const int NONE = -1;

        private readonly SpoilsPageContents[] m_Pages;
        private readonly int                  m_Goods;

        private int m_Page;
        private int m_FirstGoods;

        /// <param name="pages">The layout's pages, in its order.</param>
        /// <param name="goods">How many kinds of goods were won.</param>
        internal SpoilsPages(SpoilsPageContents[] pages, int goods)
        {
            m_Pages      = pages;
            m_Goods      = goods;
            m_Page       = NONE;
            m_FirstGoods = 0;
        }

        /// <summary>The page shown; -1 before the first.</summary>
        internal int Page => m_Page;

        /// <summary>The first of the goods the page lists now.</summary>
        internal int FirstGoods => m_FirstGoods;

        /// <summary>Whether nothing the page shows was won.</summary>
        internal bool IsEmpty => m_Pages[m_Page].IsEmpty;

        /// <summary>Goes on to whatever is shown next; false once everything has been.</summary>
        internal bool Next()
        {
            if (HasMoreGoods())
            {
                m_FirstGoods += m_Pages[m_Page].Rows;

                return true;
            }

            int next = FindNext();

            if (next == NONE)
            {
                return false;
            }

            m_Page       = next;
            m_FirstGoods = 0;

            return true;
        }

        private bool HasMoreGoods()
        {
            return m_Page != NONE && m_Pages[m_Page].Rows > 0 && m_FirstGoods + m_Pages[m_Page].Rows < m_Goods;
        }

        private int FindNext()
        {
            for (int i = m_Page + 1; i < m_Pages.Length; i++)
            {
                if (!m_Pages[i].IsEmpty || !m_Pages[i].IsSkippedWhenEmpty)
                {
                    return i;
                }
            }

            return m_Page == NONE ? m_Pages.Length - 1 : NONE;
        }
    }
}
