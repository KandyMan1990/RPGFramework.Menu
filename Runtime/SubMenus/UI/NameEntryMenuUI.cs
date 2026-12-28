using System;
using System.Collections.Generic;
using RPGFramework.Core.Databases;
using RPGFramework.Core.SaveData;
using RPGFramework.Core.UI;
using RPGFramework.Hashing;
using RPGFramework.Localisation;
using RPGFramework.Menu.UI;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.SubMenus.UI
{
    /// <summary>
    /// Name entry's letters, a page at a time, beside its entries: past either end of a row of letters the cursor goes to
    /// the entry it was last on, and left or right from an entry back to the letter it was last on, so the layout can have
    /// the entries on either side.
    /// </summary>
    internal sealed class NameEntryMenuUI : MenuUI<INameEntryMenuUI>, INameEntryMenuUI
    {
        event Action<string> INameEntryMenuUI.OnLetterChosen
        {
            add => m_OnLetterChosen += value;
            remove => m_OnLetterChosen -= value;
        }

        event Action<string> INameEntryMenuUI.OnNameTyped
        {
            add => m_OnNameTyped += value;
            remove => m_OnNameTyped -= value;
        }

        event Action INameEntryMenuUI.OnTypingPutBack
        {
            add => m_OnTypingPutBack += value;
            remove => m_OnTypingPutBack -= value;
        }

        bool INameEntryMenuUI.CanType => NameField.CanType;

        string INameEntryMenuUI.DefaultName => string.IsNullOrEmpty(m_Character.NameKey) ? string.Empty : m_LocalisationService.Get(m_Character.NameKey);

        int INameEntryMenuUI.LongestName => m_Name.Longest;

        IReadOnlyList<int> INameEntryMenuUI.Pages => m_Pages;

        private const string NAME         = "Name";
        private const string LETTERS      = "Letters";
        private const string TYPING_PANEL = "TypingPanel";
        private const string NAME_FIELD   = "NameField";
        private const string MARKED_CLASS = "rpg-marked";

        private event Action<string> m_OnLetterChosen;
        private event Action<string> m_OnNameTyped;
        private event Action         m_OnTypingPutBack;

        [LayoutElement(NAME)]
        private NamePlaces m_Name;

        [LayoutElement(LETTERS)]
        private VisualElement m_Letters;

        [LayoutElement(TYPING_PANEL, forCommand: nameof(INameEntryMenu.Type))]
        private VisualElement m_TypingPanel;

        [LayoutElement(NAME_FIELD, forCommand: nameof(INameEntryMenu.Type))]
        private TextField m_NameField;

        // Null where the layout has no Type.
        private NameField m_Field;

        // Null where the layout shows no one.
        private ChosenMember m_Member;

        private SavePreview         m_Playthrough;
        private int                 m_Record;
        private CharacterDefinition m_Character;

        // The layout's entries in its order, those shown, and each page's entry with its letters beside it.
        private MenuEntry[]   m_LayoutEntries;
        private MenuEntry[]   m_ShownEntries;
        private int[]         m_Pages;
        private LetterCells[] m_Cells;

        // The page shown, and the row and column of the letter and the entry the cursor was last on.
        private int           m_Page;
        private int           m_Row;
        private int           m_Column;
        private VisualElement m_LastEntry;

        private readonly IStatusDatabase m_Statuses;

        public NameEntryMenuUI(IMenuUIProvider      uiProvider,
                               ILocalisationService localisationService,
                               IMarkupService       markupService,
                               IStatusDatabase      statuses) : base(uiProvider, localisationService, markupService)
        {
            m_Statuses      = statuses;
            m_Name          = null;
            m_Letters       = null;
            m_TypingPanel   = null;
            m_NameField     = null;
            m_Field         = null;
            m_Member        = null;
            m_Playthrough   = null;
            m_Record        = -1;
            m_Character     = null;
            m_LayoutEntries = Array.Empty<MenuEntry>();
            m_ShownEntries  = Array.Empty<MenuEntry>();
            m_Pages         = Array.Empty<int>();
            m_Cells         = Array.Empty<LetterCells>();
            m_Page          = 0;
            m_Row           = 0;
            m_Column        = 0;
            m_LastEntry     = null;
        }

        void INameEntryMenuUI.SetCharacter(SavePreview playthrough, int record, CharacterDefinition character)
        {
            m_Playthrough = playthrough;
            m_Record      = record;
            m_Character   = character;
        }

        void INameEntryMenuUI.ShowName(string[] letters)
        {
            m_Name.Show(letters);
        }

        void INameEntryMenuUI.OpenField(string name)
        {
            m_Field.Open(name);
        }

        void INameEntryMenuUI.ShowPage(int entry)
        {
            VisualElement focused   = m_UIInstance.focusController.focusedElement as VisualElement;
            bool          onALetter = m_Cells[m_Page].PlaceOf(focused) >= 0;

            ShowPage(Array.IndexOf(m_Pages, entry));

            if (onALetter)
            {
                LastLetter().Focus();
            }
        }

        void INameEntryMenuUI.FocusConfirm()
        {
            ulong confirm = Fnv1a64.Hash(nameof(INameEntryMenu.Confirm));

            for (int i = 0; i < m_ShownEntries.Length; i++)
            {
                if (m_ShownEntries[i].ToChoice().Command == confirm)
                {
                    m_ShownEntries[i].Focus();
                }
            }
        }

        // Each page's letters are read as the UI is hooked up, and the character's own name as the menu starts from it.
        protected override string[] GetSheetNames()
        {
            List<LetterPage> pages = m_UIInstance.Query<LetterPage>().ToList();
            bool             named = !string.IsNullOrEmpty(m_Character.NameKey);
            string[]         names = new string[pages.Count + (named ? 1 : 0)];

            for (int i = 0; i < pages.Count; i++)
            {
                names[i] = SheetOf(pages[i].Letters);
            }

            if (named)
            {
                names[pages.Count] = SheetOf(m_Character.NameKey);
            }

            return JoinSheetNames(base.GetSheetNames(), names);
        }

        protected override void HookupUI()
        {
            m_Name          = m_UIInstance.Q<NamePlaces>(NAME);
            m_Letters       = m_UIInstance.Q<VisualElement>(LETTERS);
            m_TypingPanel   = m_UIInstance.Q<VisualElement>(TYPING_PANEL);
            m_NameField     = m_UIInstance.Q<TextField>(NAME_FIELD);
            m_Member        = m_UIInstance.Q<ChosenMember>();
            m_LayoutEntries = m_UIInstance.Query<MenuEntry>().ToList().ToArray();

            MakeField();
            MakePages();

            m_Selection.LinkColumn(m_ShownEntries, true);
            m_LastEntry = m_ShownEntries[0];

            // A language whose letters are too many to pick from has no page, and its names are typed.
            if (m_Pages.Length > 0)
            {
                ShowPage(0);

                m_UIInstance.RegisterCallback<FocusInEvent>(OnFocusMoved);
            }
        }

        protected override void LocaliseUI()
        {
            m_Member?.Show(m_Playthrough, m_Record, m_Character, m_Statuses, m_LocalisationService);
        }

        protected override VisualElement GetDefaultFocusedElement() => m_Pages.Length > 0 ? LastLetter() : m_LastEntry;

        private void MakeField()
        {
            m_Field = null;

            if (m_TypingPanel == null)
            {
                return;
            }

            m_Field = new NameField(m_TypingPanel, m_NameField);

            m_Field.Typed   += typed => m_OnNameTyped?.Invoke(typed);
            m_Field.PutBack += () => m_OnTypingPutBack?.Invoke();
        }

        // A page empty in the player's language is taken out of the cursor's way, its entry hidden.
        private void MakePages()
        {
            LetterCells[] cells   = new LetterCells[m_LayoutEntries.Length];
            int           pages   = 0;
            int           entries = 0;

            for (int i = 0; i < m_LayoutEntries.Length; i++)
            {
                LetterPage page = m_LayoutEntries[i] as LetterPage;

                if (page == null)
                {
                    entries++;
                    continue;
                }

                LetterGrid grid = new LetterGrid(m_LocalisationService.Get(page.Letters));

                if (grid.Places == 0)
                {
                    page.style.display = DisplayStyle.None;
                    continue;
                }

                cells[i] = MakeCells(grid);
                pages++;
                entries++;
            }

            m_Pages        = new int[pages];
            m_Cells        = new LetterCells[pages];
            m_ShownEntries = new MenuEntry[entries];

            int nextPage  = 0;
            int nextEntry = 0;

            for (int i = 0; i < m_LayoutEntries.Length; i++)
            {
                if (cells[i] != null)
                {
                    m_Pages[nextPage]   = i;
                    m_Cells[nextPage++] = cells[i];
                }

                if (cells[i] != null || (m_LayoutEntries[i] as LetterPage) == null)
                {
                    m_ShownEntries[nextEntry++] = m_LayoutEntries[i];
                }
            }
        }

        // Up and down stop at the page's edges; past either end of a row are the entries.
        private LetterCells MakeCells(LetterGrid grid)
        {
            LetterCells cells = new LetterCells(grid);

            for (int place = 0; place < grid.Places; place++)
            {
                string letter = grid.LetterAt(place);

                if (letter == null)
                {
                    continue;
                }

                VisualElement cell = cells.At(place);

                m_Selection.RegisterChosen(cell, () => m_OnLetterChosen?.Invoke(letter));
                m_Selection.SetName(cell, Fnv1a64.Hash(letter));
                m_Selection.SetNeighbour(cell, NavigationMoveEvent.Direction.Up,    cells.At(grid.Step(place, -1, 0)));
                m_Selection.SetNeighbour(cell, NavigationMoveEvent.Direction.Down,  cells.At(grid.Step(place, 1, 0)));
                m_Selection.SetNeighbour(cell, NavigationMoveEvent.Direction.Left,  cells.At(grid.Step(place, 0, -1)));
                m_Selection.SetNeighbour(cell, NavigationMoveEvent.Direction.Right, cells.At(grid.Step(place, 0, 1)));
            }

            m_Letters.Add(cells.Root);

            return cells;
        }

        private void ShowPage(int page)
        {
            m_Page = page;

            for (int i = 0; i < m_Cells.Length; i++)
            {
                m_Cells[i].Root.style.display = i == page ? DisplayStyle.Flex : DisplayStyle.None;
                m_LayoutEntries[m_Pages[i]].EnableInClassList(MARKED_CLASS, i == page);
            }

            LinkEntriesToLetter();
            LinkLettersToEntry();
        }

        private void OnFocusMoved(FocusInEvent evt)
        {
            VisualElement focused = evt.target as VisualElement;
            LetterCells   cells   = m_Cells[m_Page];
            int           place   = cells.PlaceOf(focused);

            // A letter standing in for the place on a page that lacks it leaves the place as it was, so turning back returns
            // to it.
            if (place >= 0 && place != cells.Grid.Nearest(m_Row, m_Column))
            {
                m_Row    = cells.Grid.RowOf(place);
                m_Column = cells.Grid.ColumnOf(place);

                LinkEntriesToLetter();
            }
            else if (Array.IndexOf(m_ShownEntries, focused) >= 0)
            {
                m_LastEntry = focused;

                LinkLettersToEntry();
            }
        }

        private void LinkEntriesToLetter()
        {
            VisualElement letter = LastLetter();

            for (int i = 0; i < m_ShownEntries.Length; i++)
            {
                m_Selection.SetNeighbour(m_ShownEntries[i], NavigationMoveEvent.Direction.Left,  letter);
                m_Selection.SetNeighbour(m_ShownEntries[i], NavigationMoveEvent.Direction.Right, letter);
            }
        }

        private void LinkLettersToEntry()
        {
            LetterCells cells = m_Cells[m_Page];
            LetterGrid  grid  = cells.Grid;

            for (int place = 0; place < grid.Places; place++)
            {
                if (grid.LetterAt(place) == null)
                {
                    continue;
                }

                if (grid.Step(place, 0, -1) < 0)
                {
                    m_Selection.SetNeighbour(cells.At(place), NavigationMoveEvent.Direction.Left, m_LastEntry);
                }

                if (grid.Step(place, 0, 1) < 0)
                {
                    m_Selection.SetNeighbour(cells.At(place), NavigationMoveEvent.Direction.Right, m_LastEntry);
                }
            }
        }

        // The letter the cursor was last on, or the one nearest its place on the page shown.
        private VisualElement LastLetter()
        {
            LetterCells cells = m_Cells[m_Page];

            return cells.At(cells.Grid.Nearest(m_Row, m_Column));
        }
    }
}
