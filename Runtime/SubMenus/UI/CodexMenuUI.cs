using System;
using System.Threading.Tasks;
using RPGFramework.Core.Databases;
using RPGFramework.Core.UI;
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
        private const string LOCKED_CLASS  = "rpg-codex-locked";
        private const string UNREAD_CLASS  = "rpg-codex-unread";
        private const string READING_CLASS = "rpg-codex-reading";
        private const string ALONE_CLASS   = "rpg-codex-alone";

        event Action ICodexMenuUI.OnShown
        {
            add => m_OnShown += value;
            remove => m_OnShown -= value;
        }

        event Action<int> ICodexMenuUI.OnRowChosen
        {
            add => m_OnRowChosen += value;
            remove => m_OnRowChosen -= value;
        }

        event Action<int> ICodexMenuUI.OnPageTurned
        {
            add => m_OnPageTurned += value;
            remove => m_OnPageTurned -= value;
        }

        event Action<ulong> ICodexMenuUI.OnLinkFollowed
        {
            add => m_OnLinkFollowed += value;
            remove => m_OnLinkFollowed -= value;
        }

        event Action<ulong> ICodexMenuUI.OnTutorialChosen
        {
            add => m_OnTutorialChosen += value;
            remove => m_OnTutorialChosen -= value;
        }

        event Action ICodexMenuUI.OnPageFinished
        {
            add => m_OnPageFinished += value;
            remove => m_OnPageFinished -= value;
        }

        private event Action        m_OnShown;
        private event Action<int>   m_OnRowChosen;
        private event Action<int>   m_OnPageTurned;
        private event Action<ulong> m_OnLinkFollowed;
        private event Action<ulong> m_OnTutorialChosen;
        private event Action        m_OnPageFinished;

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

        // The page: the codex slot elements outside the list, each also as the element it is, and the first that is a
        // CodexText, which takes the cursor to be read; what it shows, and whether that is anything, as a category may list
        // nothing.
        private ICodexSlotElement[] m_PageParts;
        private VisualElement[]     m_PagePartElements;
        private CodexText           m_Text;
        private CodexRow            m_PageShown;
        private bool                m_HasPage;

        // Where the page was read, and whether on its own, as a tutorial was begun from it; only while that plays.
        private CodexPlace m_LeftAt;
        private bool       m_LeftAlone;
        private bool       m_LeftReading;

        // What each row shows, its first m_Listed in use, and the entry whose category it is, whose help the rows show.
        private CodexRow[] m_Shown;
        private int        m_Listed;
        private int        m_Listing;
        private int        m_FoundCount;
        private int        m_TotalCount;

        public CodexMenuUI(IMenuUIProvider uiProvider, ILocalisationService localisationService, IMarkupService markupService) : base(uiProvider, localisationService, markupService)
        {
            m_List             = null;
            m_Page             = null;
            m_Pages            = null;
            m_Found            = null;
            m_Total            = null;
            m_Codex            = null;
            m_RowCount         = 0;
            m_Categories       = Array.Empty<CodexMenuEntry>();
            m_CategoryNames    = Array.Empty<ulong>();
            m_ShowsLocked      = Array.Empty<bool>();
            m_Rows             = Array.Empty<VisualElement>();
            m_RowLayouts       = Array.Empty<VisualElement>();
            m_SlotElements     = Array.Empty<ICodexSlotElement[]>();
            m_PagedRows        = null;
            m_PageParts        = Array.Empty<ICodexSlotElement>();
            m_PagePartElements = Array.Empty<VisualElement>();
            m_Text             = null;
            m_PageShown        = default;
            m_HasPage          = false;
            m_LeftAt           = default;
            m_LeftAlone        = false;
            m_LeftReading      = false;
            m_Shown            = Array.Empty<CodexRow>();
            m_Listed           = 0;
            m_Listing          = -1;
            m_FoundCount       = 0;
            m_TotalCount       = 0;
        }

        int ICodexMenuUI.FocusedRow => m_PagedRows.FocusedRow;

        ulong ICodexMenuUI.GetCategory(int entry) => m_CategoryNames[entry];

        bool ICodexMenuUI.ShowsLocked(int entry) => m_ShowsLocked[entry];

        bool ICodexMenuUI.CanRead => m_Text != null;

        private bool IsAlone => m_UIInstance.ClassListContains(ALONE_CLASS);

        bool ICodexMenuUI.Reading => m_Text != null && m_Text.focusController?.focusedElement == m_Text;

        CodexPlace ICodexMenuUI.Place => m_Text.Place;

        void ICodexMenuUI.SetCodex(ICodexDatabase codex, int rows)
        {
            m_Codex    = codex;
            m_RowCount = rows;
        }

        void ICodexMenuUI.ShowRows(int entry, CodexRow[] rows, int count, int found, int total, int row)
        {
            Array.Copy(rows, m_Shown, count);

            m_Listed     = count;
            m_Listing    = entry;
            m_FoundCount = found;
            m_TotalCount = total;

            m_PagedRows.List(count);

            SetPage(count > 0, count > 0 ? rows[row] : default);
            Localise();
            m_PagedRows.ShowPageOf(row);
        }

        void ICodexMenuUI.ShowUnread(bool[] rows, bool[] entries)
        {
            for (int i = 0; i < rows.Length; i++)
            {
                m_Rows[i].EnableInClassList(UNREAD_CLASS, rows[i]);
            }

            for (int i = 0; i < entries.Length; i++)
            {
                m_Categories[i].EnableInClassList(UNREAD_CLASS, entries[i]);
            }
        }

        void ICodexMenuUI.FocusRow(int row)
        {
            m_Rows[row].Focus();
        }

        void ICodexMenuUI.FocusEntry(int entry)
        {
            m_Categories[entry].Focus();
        }

        void ICodexMenuUI.Read(int row, CodexPlace place)
        {
            m_PagedRows.ShowPageOf(row);

            Read(m_Shown[row], place, false);
        }

        void ICodexMenuUI.ReadAlone(CodexRow page, CodexPlace place)
        {
            Read(page, place, true);
        }

        // A row's layout is cloned per row once the UI is hooked up, after the sheets load, so one is cloned to find its
        // sheets, beside those the codex's titles and names are in, the page's two helps and the line that plays a tutorial.
        protected override string[] GetSheetNames()
        {
            TemplateContainer slot   = m_UIProvider.CodexSlot.Instantiate();
            string[]          sheets = JoinSheetNames(new LocalisedTexts(m_UIInstance, slot).SheetNames, m_Codex.SheetNames);
            CodexText         text   = m_UIInstance.Q<CodexText>();

            if (text == null)
            {
                return sheets;
            }

            sheets = WithSheetOf(sheets, text.Help);
            sheets = WithSheetOf(sheets, text.AloneHelp);

            return WithSheetOf(sheets, text.ShowMeHow);
        }

        private static string[] WithSheetOf(string[] sheets, string key)
        {
            return string.IsNullOrEmpty(key) ? sheets : JoinSheetNames(sheets, new[] { SheetOf(key) });
        }

        protected override void HookupUI()
        {
            m_List  = m_UIInstance.Q<ScrollView>(LIST);
            m_Page  = m_UIInstance.Q<Label>(PAGE);
            m_Pages = m_UIInstance.Q<Label>(PAGES);
            m_Found = m_UIInstance.Q<Label>(FOUND);
            m_Total = m_UIInstance.Q<Label>(TOTAL);

            LinkCategories();
            FindPage();
            AddRows();
        }

        // The page lost the cursor, and so was left, as the tutorial hid the menu.
        protected override Task OnResumeAsync()
        {
            if (m_LeftReading)
            {
                m_LeftReading = false;

                Read(m_PageShown, m_LeftAt, m_LeftAlone);
            }

            return Task.CompletedTask;
        }

        protected override void OnEnterComplete()
        {
            m_OnShown?.Invoke();
        }

        protected override void LocaliseUI()
        {
            for (int i = 0; i < m_Rows.Length; i++)
            {
                ShowRow(i);
            }

            ShowPage();

            m_Found.text = MenuFormat.Number(m_FoundCount, m_LocalisationService);
            m_Total.text = MenuFormat.Number(m_TotalCount, m_LocalisationService);

            m_PagedRows.ShowPageNumber();
        }

        // A row's help is that of the entry whose category it lists, and the page's its own.
        protected override MenuHelp GetHelp(VisualElement focused)
        {
            string help = focused == m_Text                  ? m_Text.HelpFor(IsAlone)
                        : Array.IndexOf(m_Rows, focused) >= 0 ? m_Categories[m_Listing].Help
                                                              : null;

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

        // Found before the rows are added, so none of theirs is among them. The page's text is no part of the selection:
        // it takes the cursor only to be read, the pointer passing over it, and a direction pressed on it is its own.
        private void FindPage()
        {
            m_PageParts        = FindElements<ICodexSlotElement>(m_UIInstance);
            m_PagePartElements = new VisualElement[m_PageParts.Length];
            m_Text             = m_UIInstance.Q<CodexText>();

            for (int i = 0; i < m_PageParts.Length; i++)
            {
                m_PagePartElements[i] = m_PageParts[i] as VisualElement;
            }

            if (m_Text == null)
            {
                return;
            }

            m_Text.focusable = false;
            m_Text.RegisterCallback<NavigationMoveEvent>(OnPageMoved, TrickleDown.TrickleDown);
            m_Text.RegisterCallback<NavigationSubmitEvent>(_ => OnPageSubmitted());
            m_Text.RegisterCallback<FocusOutEvent>(_ => StopReading());

            m_Text.LinkPointedAt += RaiseOnCursorMoved;
            m_Text.LinkClicked   += FollowLink;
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
                element.RegisterCallback<FocusInEvent>(_ => ShowPageOf(m_Shown[row]));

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

            m_Selection.SetName(m_Rows[row], listed ? m_Shown[row].Entry.Entry : 0);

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
                    elements[i].Show(shown, m_Codex, m_LocalisationService);
                }
            }
        }

        // The page follows the row the cursor is on.
        private void ShowPageOf(CodexRow row)
        {
            SetPage(true, row);
            ShowPage();
        }

        // The pictures of the page left go before the next is shown, as the two may show the same one; a page shown again,
        // as its row is chosen, keeps its own.
        private void SetPage(bool hasPage, CodexRow page)
        {
            if (m_HasPage && m_PageShown.Entry != page.Entry)
            {
                m_Codex.ReleasePictures(m_PageShown.Entry);
            }

            m_HasPage   = hasPage;
            m_PageShown = page;
        }

        // Nothing listed, it shows nothing. A page longer than any before it has new labels to read.
        private void ShowPage()
        {
            for (int i = 0; i < m_PageParts.Length; i++)
            {
                m_PagePartElements[i].style.visibility = m_HasPage ? Visibility.Visible : Visibility.Hidden;

                if (!m_HasPage || m_PageShown.Locked)
                {
                    m_PageParts[i].ShowLocked(m_PageShown.Number, m_LocalisationService);
                }
                else
                {
                    m_PageParts[i].Show(m_PageShown, m_Codex, m_LocalisationService);
                }

                m_MarkupService.Attach(m_PagePartElements[i]);
            }
        }

        private void Read(CodexRow page, CodexPlace place, bool alone)
        {
            ShowPageOf(page);

            m_UIInstance.AddToClassList(READING_CLASS);
            m_UIInstance.EnableInClassList(ALONE_CLASS, alone);

            m_Text.focusable = true;
            m_Text.Focus();
            m_Text.Open(place);

            // A link leaves the cursor on the page, whose help may be the other one now.
            ShowHelp();
        }

        // On its own, a page with no link to follow is read on to its end, and then finished with.
        private void OnPageSubmitted()
        {
            if (m_Text.LeadsTo != 0 || m_Text.Tutorial != 0)
            {
                FollowLink();
            }
            else if (IsAlone && !m_Text.ScrollOn())
            {
                m_OnPageFinished?.Invoke();
            }
        }

        private void FollowLink()
        {
            ulong entry    = m_Text.LeadsTo;
            ulong tutorial = m_Text.Tutorial;

            if (entry != 0)
            {
                m_OnLinkFollowed?.Invoke(entry);
            }
            else if (tutorial != 0)
            {
                m_LeftAt      = m_Text.Place;
                m_LeftAlone   = IsAlone;
                m_LeftReading = true;

                m_OnTutorialChosen?.Invoke(tutorial);
            }
        }

        private void MoveOnPage(int by)
        {
            if (m_Text.Move(by))
            {
                RaiseOnCursorMoved();
            }
        }

        // Up and down go to the next link in view or scroll a line, left and right turn the page; the scroll view's own
        // scroll, a page at a time, never runs.
        private void OnPageMoved(NavigationMoveEvent evt)
        {
            switch (evt.direction)
            {
                case NavigationMoveEvent.Direction.Up:
                    MoveOnPage(-1);
                    break;
                case NavigationMoveEvent.Direction.Down:
                    MoveOnPage(1);
                    break;
                case NavigationMoveEvent.Direction.Left:
                    m_OnPageTurned?.Invoke(-1);
                    break;
                case NavigationMoveEvent.Direction.Right:
                    m_OnPageTurned?.Invoke(1);
                    break;
            }

            evt.StopPropagation();
        }

        // However the cursor leaves the page — back to its row, or to whatever the pointer enters.
        private void StopReading()
        {
            m_UIInstance.RemoveFromClassList(READING_CLASS);
            m_UIInstance.RemoveFromClassList(ALONE_CLASS);

            m_Text.focusable = false;
            m_Text.Close();
        }
    }
}
