using System;
using RPGFramework.Core.Databases;
using RPGFramework.Hashing;
using RPGFramework.Localisation;
using RPGFramework.Menu.UI;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.SubMenus.UI
{
    internal sealed class CodexMenuUI : MenuUI<ICodexMenuUI>, ICodexMenuUI
    {
        private const string LIST         = "Codex";
        private const string PAGE         = "Page";
        private const string PAGES        = "Pages";
        private const string FOUND        = "Found";
        private const string TOTAL        = "Total";
        private const string LOCKED_CLASS = "rpg-codex-locked";

        event Action<int> ICodexMenuUI.OnRowChosen
        {
            add => m_OnRowChosen += value;
            remove => m_OnRowChosen -= value;
        }

        private event Action<int> m_OnRowChosen;

        [LayoutElement(LIST)]
        private ScrollView m_List;

        [LayoutElement(PAGE)]
        private Label m_Page;

        [LayoutElement(PAGES)]
        private Label m_Pages;

        [LayoutElement(FOUND)]
        private Label m_Found;

        [LayoutElement(TOTAL)]
        private Label m_Total;

        private ICodexDatabase        m_Codex;
        private int                   m_RowCount;
        private CodexMenuEntry[]      m_Categories;
        private ulong[]               m_CategoryNames;
        private bool[]                m_ShowsLocked;
        private VisualElement[]       m_Rows;
        private VisualElement[]       m_RowLayouts;
        private ICodexSlotElement[][] m_SlotElements;
        private PagedRows             m_PagedRows;

        // What each row shows, its first m_Listed in use, and the entry whose category it is, whose help the rows show.
        private CodexRow[] m_Shown;
        private int        m_Listed;
        private int        m_Listing;
        private int        m_FoundCount;
        private int        m_TotalCount;

        public CodexMenuUI(IMenuUIProvider uiProvider, ILocalisationService localisationService) : base(uiProvider, localisationService)
        {
            m_List          = null;
            m_Page          = null;
            m_Pages         = null;
            m_Found         = null;
            m_Total         = null;
            m_Codex         = null;
            m_RowCount      = 0;
            m_Categories    = Array.Empty<CodexMenuEntry>();
            m_CategoryNames = Array.Empty<ulong>();
            m_ShowsLocked   = Array.Empty<bool>();
            m_Rows          = Array.Empty<VisualElement>();
            m_RowLayouts    = Array.Empty<VisualElement>();
            m_SlotElements  = Array.Empty<ICodexSlotElement[]>();
            m_PagedRows     = null;
            m_Shown         = Array.Empty<CodexRow>();
            m_Listed        = 0;
            m_Listing       = -1;
            m_FoundCount    = 0;
            m_TotalCount    = 0;
        }

        int ICodexMenuUI.FocusedRow => m_PagedRows.FocusedRow;

        ulong ICodexMenuUI.GetCategory(int entry) => m_CategoryNames[entry];

        bool ICodexMenuUI.ShowsLocked(int entry) => m_ShowsLocked[entry];

        void ICodexMenuUI.SetCodex(ICodexDatabase codex, int rows)
        {
            m_Codex    = codex;
            m_RowCount = rows;
        }

        void ICodexMenuUI.ShowRows(int entry, CodexRow[] rows, int count, int found, int total)
        {
            Array.Copy(rows, m_Shown, count);

            m_Listed     = count;
            m_Listing    = entry;
            m_FoundCount = found;
            m_TotalCount = total;

            m_PagedRows.List(count);
            Localise();
            m_PagedRows.ShowPageOf(0);
        }

        void ICodexMenuUI.FocusRow(int row)
        {
            m_Rows[row].Focus();
        }

        void ICodexMenuUI.FocusEntry(int entry)
        {
            m_Categories[entry].Focus();
        }

        // A row's layout is cloned per row once the UI is hooked up, after the sheets load, so one is cloned to find its
        // sheets, beside those the codex's titles and names are in.
        protected override string[] GetSheetNames()
        {
            TemplateContainer slot = m_UIProvider.CodexSlot.Instantiate();

            return JoinSheetNames(new LocalisedTexts(m_UIInstance, slot).SheetNames, m_Codex.SheetNames);
        }

        protected override void HookupUI()
        {
            m_List  = m_UIInstance.Q<ScrollView>(LIST);
            m_Page  = m_UIInstance.Q<Label>(PAGE);
            m_Pages = m_UIInstance.Q<Label>(PAGES);
            m_Found = m_UIInstance.Q<Label>(FOUND);
            m_Total = m_UIInstance.Q<Label>(TOTAL);

            LinkCategories();
            AddRows();
        }

        protected override void LocaliseUI()
        {
            for (int i = 0; i < m_Rows.Length; i++)
            {
                ShowRow(i);
            }

            m_Found.text = MenuFormat.Number(m_FoundCount, m_LocalisationService);
            m_Total.text = MenuFormat.Number(m_TotalCount, m_LocalisationService);

            m_PagedRows.ShowPageNumber();
        }

        // A row's help is that of the entry whose category it lists.
        protected override string GetHelp(VisualElement focused)
        {
            string help = Array.IndexOf(m_Rows, focused) >= 0 ? m_Categories[m_Listing].Help : null;

            return string.IsNullOrEmpty(help) ? string.Empty : m_LocalisationService.Get(help);
        }

        // The entries are a row: left and right move between them, wrapping, and up and down go nowhere. Each lists the
        // category it names.
        private void LinkCategories()
        {
            m_Categories    = m_UIInstance.Query<CodexMenuEntry>().ToList().ToArray();
            m_CategoryNames = new ulong[m_Categories.Length];
            m_ShowsLocked   = new bool[m_Categories.Length];

            m_Selection.LinkRow(m_Categories, true);

            for (int i = 0; i < m_Categories.Length; i++)
            {
                m_Selection.SetNeighbour(m_Categories[i], NavigationMoveEvent.Direction.Up,   null);
                m_Selection.SetNeighbour(m_Categories[i], NavigationMoveEvent.Direction.Down, null);

                m_CategoryNames[i] = Fnv1a64.Hash(m_Categories[i].Category);
                m_ShowsLocked[i]   = m_Categories[i].ShowsLocked;
            }
        }

        private void AddRows()
        {
            m_Rows         = new VisualElement[m_RowCount];
            m_RowLayouts   = new VisualElement[m_RowCount];
            m_SlotElements = new ICodexSlotElement[m_RowCount][];
            m_Shown        = new CodexRow[m_RowCount];

            for (int i = 0; i < m_RowCount; i++)
            {
                int               row     = i;
                VisualElement     element = new VisualElement();
                TemplateContainer layout  = m_UIProvider.CodexSlot.Instantiate();

                element.Add(layout);

                m_Selection.RegisterChosen(element, () => m_OnRowChosen?.Invoke(row));

                m_Rows[i]         = element;
                m_RowLayouts[i]   = layout;
                m_SlotElements[i] = FindElements<ICodexSlotElement>(layout);
            }

            m_PagedRows = new PagedRows(m_List, m_Page, m_Pages, m_Rows, m_Selection, m_LocalisationService);
        }

        // A row listing nothing hides what it holds, keeping its height; an entry not yet known is locked, so a layout can
        // show what stands in for it.
        private void ShowRow(int row)
        {
            bool listed = row < m_Listed;

            m_RowLayouts[row].style.visibility = listed ? Visibility.Visible : Visibility.Hidden;

            if (!listed)
            {
                return;
            }

            CodexRow            shown    = m_Shown[row];
            ICodexSlotElement[] elements = m_SlotElements[row];

            m_Rows[row].EnableInClassList(LOCKED_CLASS, shown.Locked);

            for (int i = 0; i < elements.Length; i++)
            {
                if (shown.Locked)
                {
                    elements[i].ShowLocked(shown.Number, m_LocalisationService);
                }
                else
                {
                    elements[i].Show(shown.Entry, shown.State, shown.Number, m_Codex, m_LocalisationService);
                }
            }
        }
    }
}
