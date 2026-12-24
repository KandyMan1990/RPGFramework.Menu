using System;
using RPGFramework.Hashing;
using RPGFramework.Menu.Tutorials;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.Tests.Tutorials.Fakes
{
    /// <summary>One column of named rows with a cursor on it, moved by the test.</summary>
    internal sealed class FakeCursorMenu : ICursorMenu
    {
        private string[] m_Rows;
        private int      m_Cursor;

        internal FakeCursorMenu(params string[] rows)
        {
            m_Rows   = rows;
            m_Cursor = 0;
        }

        internal void PutCursorOn(int row)
        {
            m_Cursor = row;
        }

        /// <summary>The rows come to show something else, the cursor staying where it is.</summary>
        internal void ShowPage(params string[] rows)
        {
            m_Rows = rows;
        }

        bool ICursorMenu.TryFindStep(ulong name, out NavigationMoveEvent.Direction direction)
        {
            int row = Array.FindIndex(m_Rows, shown => Fnv1a64.Hash(shown) == name);

            direction = row == m_Cursor || row < 0 ? NavigationMoveEvent.Direction.None
                        : row < m_Cursor           ? NavigationMoveEvent.Direction.Up
                                                     : NavigationMoveEvent.Direction.Down;

            return row >= 0;
        }
    }
}
