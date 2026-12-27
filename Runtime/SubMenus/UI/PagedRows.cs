using System;
using RPGFramework.Core.UI;
using RPGFramework.Localisation;
using RPGFramework.Menu.UI;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.SubMenus.UI
{
    /// <summary>
    /// A menu's rows in a list shown a page at a time, a page as many rows as the list's view shows, with the page shown
    /// and how many there are. The first rows are listed, and only they take the cursor, linked as
    /// <see cref="RowPages" /> says; the rest are there to show nothing.
    /// </summary>
    internal sealed class PagedRows
    {
        private readonly ScrollView           m_List;
        private readonly Label                m_Page;
        private readonly Label                m_Pages;
        private readonly SelectionScope       m_Selection;
        private readonly ILocalisationService m_LocalisationService;

        private VisualElement[] m_Rows;

        private int m_Listed;
        private int m_RowsPerPage;

        // The row whose page is shown.
        private int m_PageRow;

        /// <summary>
        /// Puts the rows in the list, all listed and one page until the list is laid out and its page measured. Whatever
        /// the layout holds in the list is there for the UI Builder to show, and goes.
        /// </summary>
        internal PagedRows(ScrollView           list,
                           Label                page,
                           Label                pages,
                           VisualElement[]      rows,
                           SelectionScope       selection,
                           ILocalisationService localisationService)
        {
            m_List                = list;
            m_Page                = page;
            m_Pages               = pages;
            m_Rows                = rows;
            m_Selection           = selection;
            m_LocalisationService = localisationService;
            m_Listed              = rows.Length;
            m_RowsPerPage         = math.max(1, rows.Length);
            m_PageRow             = 0;

            list.Clear();

            AddToList(0);

            list.contentViewport.RegisterCallback<GeometryChangedEvent>(OnListResized);

            Link();
        }

        /// <summary>How many of the first rows are listed.</summary>
        internal int Listed => m_Listed;

        /// <summary>The row the cursor is on; -1 while it is on anything else.</summary>
        internal int FocusedRow => Array.IndexOf(m_Rows, m_List.focusController?.focusedElement as VisualElement);

        /// <summary>
        /// Adds rows after the others, none listed until <see cref="List" /> says so, for a list grown longer than it was
        /// made. The panel lays them out on its next update, which shows the page of the row the cursor is on then.
        /// </summary>
        internal void Add(VisualElement[] rows)
        {
            int             first = m_Rows.Length;
            VisualElement[] all   = new VisualElement[first + rows.Length];

            m_Rows.CopyTo(all, 0);
            rows.CopyTo(all, first);

            m_Rows = all;

            AddToList(first);

            m_List.contentContainer.RegisterCallback<GeometryChangedEvent>(OnListResized);
        }

        /// <summary>Lists the first <paramref name="count" /> rows, which alone take the cursor.</summary>
        internal void List(int count)
        {
            m_Listed = count;

            for (int row = 0; row < m_Rows.Length; row++)
            {
                m_Rows[row].focusable = row < count;
            }

            Link();
        }

        /// <summary>
        /// Shows the page a row is on, as the cursor moves onto it; it stays shown while the cursor is on anything else.
        /// </summary>
        internal void ShowPageOf(int row)
        {
            m_PageRow = row;

            if (m_Rows.Length > 0)
            {
                RowPages pages = Pages;
                float    top   = m_Rows[pages.FirstOf(pages.PageOf(row))].layout.y;

                if (!float.IsNaN(top))
                {
                    m_List.scrollOffset = new Vector2(0, top);
                }
            }

            ShowPageNumber();
        }

        /// <summary>The page shown and how many there are, in the language's digits.</summary>
        internal void ShowPageNumber()
        {
            RowPages pages = Pages;
            int      page  = pages.PageOf(m_PageRow) + 1;

            m_Page.text  = MenuFormat.Number(page,        m_LocalisationService);
            m_Pages.text = MenuFormat.Number(pages.Count, m_LocalisationService);
        }

        private void AddToList(int first)
        {
            for (int i = first; i < m_Rows.Length; i++)
            {
                int row = i;

                m_Rows[i].RegisterCallback<FocusInEvent>(_ => ShowPageOf(row));
                m_List.Add(m_Rows[i]);
            }
        }

        private RowPages Pages => new RowPages(m_Listed, m_RowsPerPage);

        private void Link()
        {
            RowPages pages = Pages;

            for (int row = 0; row < m_Listed; row++)
            {
                Link(row, NavigationMoveEvent.Direction.Up,    pages.Up(row));
                Link(row, NavigationMoveEvent.Direction.Down,  pages.Down(row));
                Link(row, NavigationMoveEvent.Direction.Left,  pages.Left(row));
                Link(row, NavigationMoveEvent.Direction.Right, pages.Right(row));
            }
        }

        private void Link(int row, NavigationMoveEvent.Direction direction, int neighbour)
        {
            m_Selection.SetNeighbour(m_Rows[row], direction, neighbour == row ? null : m_Rows[neighbour]);
        }

        // Every row is one row layout high, but each is drawn from a whole pixel, so two side by side can be a pixel nearer or
        // further apart than they were laid out: the height is taken over them all. The rows are padded out to whole pages, so
        // the last page too shows from its first row, however few a list's rows are.
        private void OnListResized(GeometryChangedEvent evt)
        {
            if (m_Rows.Length == 0)
            {
                return;
            }

            int   last  = m_Rows.Length - 1;
            float pitch = last > 0 ? (m_Rows[last].layout.y - m_Rows[0].layout.y) / last : m_Rows[0].layout.height;

            if (!(pitch > 0))
            {
                return;
            }

            int rowsPerPage = RowPages.CountIn(m_List.contentViewport.layout.height, pitch);

            if (rowsPerPage != m_RowsPerPage)
            {
                m_RowsPerPage = rowsPerPage;

                Link();
            }

            RowPages all = new RowPages(m_Rows.Length, m_RowsPerPage);

            m_List.contentContainer.style.paddingBottom = all.Padding * pitch;

            int focused = FocusedRow;

            ShowPageOf(focused >= 0 ? focused : m_PageRow);
        }
    }
}
