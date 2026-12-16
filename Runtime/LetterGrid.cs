using Unity.Mathematics;

namespace RPGFramework.Menu
{
    /// <summary>
    /// A page of name entry's letters as its text lays them out: a line a row, a letter a place, and a space a gap the
    /// cursor passes over. Places are numbered along each row in turn, every row as long as the longest.
    /// </summary>
    internal sealed class LetterGrid
    {
        private readonly string[] m_Letters;
        private readonly int      m_Rows;
        private readonly int      m_Columns;

        internal LetterGrid(string text)
        {
            string[]   lines = text.Split('\n');
            string[][] rows  = new string[lines.Length][];

            m_Rows    = lines.Length;
            m_Columns = 0;

            for (int row = 0; row < rows.Length; row++)
            {
                rows[row] = TypedName.LettersOf(lines[row].TrimEnd());
                m_Columns = math.max(m_Columns, rows[row].Length);
            }

            m_Letters = new string[m_Rows * m_Columns];

            for (int place = 0; place < m_Letters.Length; place++)
            {
                string[] row    = rows[RowOf(place)];
                int      column = ColumnOf(place);
                string   letter = column < row.Length ? row[column] : null;

                m_Letters[place] = string.IsNullOrWhiteSpace(letter) ? null : letter;
            }
        }

        internal int Rows => m_Rows;

        internal int Columns => m_Columns;

        /// <summary>How many places it has, gaps among them; none for a page empty in the player's language.</summary>
        internal int Places => m_Letters.Length;

        /// <summary>The letter at a place; null for a gap.</summary>
        internal string LetterAt(int place) => m_Letters[place];

        internal int RowOf(int place) => place / m_Columns;

        internal int ColumnOf(int place) => place % m_Columns;

        /// <summary>
        /// The next place holding a letter from <paramref name="place" />, so many rows and columns at a time; -1 where
        /// there is none before the edge.
        /// </summary>
        internal int Step(int place, int rows, int columns)
        {
            int row    = RowOf(place)    + rows;
            int column = ColumnOf(place) + columns;

            while (row >= 0 && row < m_Rows && column >= 0 && column < m_Columns)
            {
                int next = row * m_Columns + column;

                if (m_Letters[next] != null)
                {
                    return next;
                }

                row    += rows;
                column += columns;
            }

            return -1;
        }

        /// <summary>
        /// The place holding a letter nearest a row and column, on that row where it has any, as another page's place is
        /// kept on this one.
        /// </summary>
        internal int Nearest(int row, int column)
        {
            int nearest  = -1;
            int distance = int.MaxValue;

            for (int place = 0; place < m_Letters.Length; place++)
            {
                int away = math.abs(RowOf(place) - row) * m_Columns + math.abs(ColumnOf(place) - column);

                if (m_Letters[place] != null && away < distance)
                {
                    nearest  = place;
                    distance = away;
                }
            }

            return nearest;
        }
    }
}
