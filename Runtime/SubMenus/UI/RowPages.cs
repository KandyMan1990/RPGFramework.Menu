using Unity.Mathematics;

namespace RPGFramework.Menu.SubMenus.UI
{
    /// <summary>
    /// A list's rows in pages of as many rows each, the last holding what is left. Up and down wrap within a page; left
    /// and right go to the same place on the page before or after, wrapping round the pages, or to the last row of a
    /// shorter last page.
    /// </summary>
    internal readonly struct RowPages
    {
        // How much of a page's last row the list's view may cut off with the row still counted as shown: Unity draws the view
        // and the rows from whole pixels, so on a small screen a view made for ten rows measures a little less than ten.
        private const float ROW_TOLERANCE = 0.125f;

        private readonly int m_Rows;
        private readonly int m_RowsPerPage;

        internal RowPages(int rows, int rowsPerPage)
        {
            m_Rows        = rows;
            m_RowsPerPage = rowsPerPage;
        }

        /// <summary>How many rows of a height are a page of a list whose view is <paramref name="viewHeight" /> high; one at the least.</summary>
        internal static int CountIn(float viewHeight, float rowHeight)
        {
            float shown = math.floor(viewHeight / rowHeight + ROW_TOLERANCE);

            return math.max(1, (int)shown);
        }

        /// <summary>How many pages there are; an empty list is one.</summary>
        internal int Count => math.max(1, WholePages);

        /// <summary>How many rows would pad the last page out to a whole one.</summary>
        internal int Padding => WholePages * m_RowsPerPage - m_Rows;

        internal int PageOf(int row) => row / m_RowsPerPage;

        internal int FirstOf(int page) => page * m_RowsPerPage;

        internal int Up(int row) => row == FirstOn(row) ? LastOn(row) : row - 1;

        internal int Down(int row) => row == LastOn(row) ? FirstOn(row) : row + 1;

        internal int Left(int row) => PlaceOn((PageOf(row) + Count - 1) % Count, row - FirstOn(row));

        internal int Right(int row) => PlaceOn((PageOf(row) + 1) % Count, row - FirstOn(row));

        private int WholePages => (m_Rows + m_RowsPerPage - 1) / m_RowsPerPage;

        private int FirstOn(int row) => FirstOf(PageOf(row));

        private int LastOn(int row) => math.min(FirstOn(row) + m_RowsPerPage, m_Rows) - 1;

        private int PlaceOn(int page, int place) => math.min(FirstOf(page) + place, m_Rows - 1);
    }
}
