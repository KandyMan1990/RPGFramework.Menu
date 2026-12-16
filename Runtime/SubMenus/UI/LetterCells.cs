using System;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.SubMenus.UI
{
    /// <summary>
    /// A page of name entry's letters as elements, made as its <see cref="LetterGrid" /> lays them out: a row an element
    /// classed <c>rpg-letter-row</c>, and a label classed <c>rpg-letter</c> for each place, a gap an empty one.
    /// </summary>
    internal sealed class LetterCells
    {
        private const string PAGE_CLASS   = "rpg-letter-page";
        private const string ROW_CLASS    = "rpg-letter-row";
        private const string LETTER_CLASS = "rpg-letter";
        private const string LABEL_CLASS  = "rpg-ui-label";

        private readonly LetterGrid    m_Grid;
        private readonly VisualElement m_Root;
        private readonly Label[]       m_Cells;

        internal LetterCells(LetterGrid grid)
        {
            m_Grid  = grid;
            m_Root  = new VisualElement();
            m_Cells = new Label[grid.Places];

            m_Root.AddToClassList(PAGE_CLASS);

            for (int row = 0; row < grid.Rows; row++)
            {
                VisualElement rowOfCells = new VisualElement();

                rowOfCells.AddToClassList(ROW_CLASS);

                for (int column = 0; column < grid.Columns; column++)
                {
                    int   place = row * grid.Columns + column;
                    Label cell  = new Label(grid.LetterAt(place) ?? string.Empty);

                    cell.AddToClassList(LABEL_CLASS);
                    cell.AddToClassList(LETTER_CLASS);
                    rowOfCells.Add(cell);

                    m_Cells[place] = cell;
                }

                m_Root.Add(rowOfCells);
            }
        }

        internal LetterGrid Grid => m_Grid;

        internal VisualElement Root => m_Root;

        /// <summary>The element at a place of the grid; null for -1, no place.</summary>
        internal VisualElement At(int place) => place < 0 ? null : m_Cells[place];

        /// <summary>The place of the grid an element is at; -1 for one that is none of its.</summary>
        internal int PlaceOf(VisualElement element) => Array.IndexOf(m_Cells, element);
    }
}
