using System;
using System.Collections.Generic;
using RPGFramework.Core.Databases;
using RPGFramework.Core.SaveData;
using RPGFramework.Core.Store;
using RPGFramework.Localisation;
using RPGFramework.Menu.UI;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.SubMenus.UI
{
    internal sealed class EquipMenuUI : MenuUI<IEquipMenuUI>, IEquipMenuUI
    {
        private const string MEMBER         = "Member";
        private const string SLOTS          = "Slots";
        private const string PIECES         = "Pieces";
        private const string PAGE           = "Page";
        private const string PAGES          = "Pages";
        private const string QUESTION_PANEL = "QuestionPanel";
        private const string YES_BUTTON     = "YesBtn";
        private const string NO_BUTTON      = "NoBtn";

        event Action<int> IEquipMenuUI.OnSlotChosen
        {
            add => m_OnSlotChosen += value;
            remove => m_OnSlotChosen -= value;
        }

        event Action<int> IEquipMenuUI.OnPieceChosen
        {
            add => m_OnPieceChosen += value;
            remove => m_OnPieceChosen -= value;
        }

        event Action IEquipMenuUI.OnFocusChanged
        {
            add => m_OnFocusChanged += value;
            remove => m_OnFocusChanged -= value;
        }

        event Action<bool> IEquipMenuUI.OnQuestionAnswered
        {
            add => m_OnQuestionAnswered += value;
            remove => m_OnQuestionAnswered -= value;
        }

        private event Action<int>  m_OnSlotChosen;
        private event Action<int>  m_OnPieceChosen;
        private event Action       m_OnFocusChanged;
        private event Action<bool> m_OnQuestionAnswered;

        [LayoutElement(MEMBER)]
        private ChosenMember m_Member;

        [LayoutElement(SLOTS)]
        private VisualElement m_SlotList;

        [LayoutElement(PIECES)]
        private ScrollView m_Pieces;

        [LayoutElement(PAGE)]
        private Label m_Page;

        [LayoutElement(PAGES)]
        private Label m_Pages;

        [LayoutElement(QUESTION_PANEL, forCommand: nameof(IEquipMenu.RemoveAll))]
        private VisualElement m_QuestionPanel;

        [LayoutElement(YES_BUTTON, forCommand: nameof(IEquipMenu.RemoveAll))]
        private VisualElement m_YesBtn;

        [LayoutElement(NO_BUTTON, forCommand: nameof(IEquipMenu.RemoveAll))]
        private VisualElement m_NoBtn;

        private readonly ICharacterDatabase m_Characters;
        private readonly IPartyStore        m_Party;

        private IEquipmentStore          m_Worn;
        private IEquipmentInventoryStore m_Carried;
        private IEquipmentDatabase       m_Database;
        private SavePreview              m_Playthrough;
        private SavePreview              m_Trial;
        private int                      m_Record;

        private VisualElement[]       m_SlotRows;
        private IEquipSlotElement[][] m_SlotElements;
        private IEquipmentElement[][] m_WornElements;
        private EquipmentDefinition[] m_ShownWorn;

        private VisualElement[]       m_PieceRows;
        private VisualElement[]       m_PieceLayouts;
        private IEquipmentElement[][] m_PieceElements;
        private EquipmentDefinition[] m_ShownPieces;
        private PagedRows             m_PagedRows;

        // A row a slot of the equipment inventory, laid out once: the first rows show the slots listed, in order, and the
        // rest nothing, so a page is always where the list was laid out.
        private int[] m_RowPieces;

        // The element the question was asked from, which the cursor goes back to.
        private VisualElement m_AskedFrom;

        public EquipMenuUI(IMenuUIProvider      uiProvider,
                           ILocalisationService localisationService,
                           ICharacterDatabase   characters,
                           IPartyStore          party) : base(uiProvider, localisationService)
        {
            m_Member        = null;
            m_SlotList      = null;
            m_Pieces        = null;
            m_Page          = null;
            m_Pages         = null;
            m_QuestionPanel = null;
            m_YesBtn        = null;
            m_NoBtn         = null;
            m_Characters    = characters;
            m_Party         = party;
            m_Worn          = null;
            m_Carried       = null;
            m_Database      = null;
            m_Playthrough   = null;
            m_Trial         = null;
            m_Record        = -1;
            m_SlotRows      = Array.Empty<VisualElement>();
            m_SlotElements  = Array.Empty<IEquipSlotElement[]>();
            m_WornElements  = Array.Empty<IEquipmentElement[]>();
            m_ShownWorn     = Array.Empty<EquipmentDefinition>();
            m_PieceRows     = Array.Empty<VisualElement>();
            m_PieceLayouts  = Array.Empty<VisualElement>();
            m_PieceElements = Array.Empty<IEquipmentElement[]>();
            m_ShownPieces   = Array.Empty<EquipmentDefinition>();
            m_PagedRows     = null;
            m_RowPieces     = Array.Empty<int>();
            m_AskedFrom     = null;
        }

        bool IEquipMenuUI.IncludesReserve => m_Member.IncludesReserve;

        int IEquipMenuUI.FocusedSlot => Array.IndexOf(m_SlotRows, m_UIInstance.focusController?.focusedElement as VisualElement);

        int IEquipMenuUI.FocusedPiece
        {
            get
            {
                int row = m_PagedRows.FocusedRow;

                return row >= 0 ? m_RowPieces[row] : -1;
            }
        }

        void IEquipMenuUI.SetEquipment(IEquipmentStore worn, IEquipmentInventoryStore carried, IEquipmentDatabase equipment)
        {
            m_Worn     = worn;
            m_Carried  = carried;
            m_Database = equipment;
        }

        void IEquipMenuUI.ShowMember(SavePreview playthrough, int record)
        {
            m_Playthrough = playthrough;
            m_Trial       = null;
            m_Record      = record;

            Localise();
        }

        // Only the member changes with a trial, so only they are shown again.
        void IEquipMenuUI.ShowTrial(SavePreview trial)
        {
            m_Trial = trial;

            m_Member.Show(m_Playthrough, m_Trial, m_Record, m_Characters, m_LocalisationService);
        }

        void IEquipMenuUI.ListPieces(bool[] listed)
        {
            int count = 0;

            for (int piece = 0; piece < listed.Length; piece++)
            {
                if (listed[piece])
                {
                    m_RowPieces[count++] = piece;
                }
            }

            for (int row = count; row < m_PieceRows.Length; row++)
            {
                m_RowPieces[row] = -1;
            }

            m_PagedRows.List(count);
            Localise();

            int focused = m_PagedRows.FocusedRow;

            m_PagedRows.ShowPageOf(focused >= 0 ? focused : 0);
        }

        void IEquipMenuUI.FocusSlot(int slot)
        {
            m_SlotRows[slot].Focus();
        }

        void IEquipMenuUI.FocusPiece(int piece)
        {
            m_PieceRows[Array.IndexOf(m_RowPieces, piece)].Focus();
        }

        void IEquipMenuUI.AskToRemoveAll()
        {
            m_AskedFrom = m_UIInstance.focusController.focusedElement as VisualElement;

            m_QuestionPanel.style.display = DisplayStyle.Flex;

            m_NoBtn.Focus();
        }

        void IEquipMenuUI.CloseQuestion()
        {
            CloseQuestion();
        }

        protected override VisualElement GetDefaultFocusedElement() => m_SlotRows.Length > 0 ? m_SlotRows[0] : base.GetDefaultFocusedElement();

        // The slots' and the pieces' layouts are cloned once the UI is hooked up, after the sheets load, so one of each is
        // cloned to find its sheets, beside those the database's names and descriptions are in.
        protected override string[] GetSheetNames()
        {
            TemplateContainer slot      = m_UIProvider.EquipSlot.Instantiate();
            TemplateContainer piece     = m_UIProvider.EquipmentSlot.Instantiate();
            string[]          layout    = new LocalisedTexts(m_UIInstance, slot, piece).SheetNames;
            string[]          equipment = m_Database.SheetNames;
            string[]          names     = new string[layout.Length + equipment.Length];
            int               count     = layout.Length;

            Array.Copy(layout, names, count);

            for (int i = 0; i < equipment.Length; i++)
            {
                if (Array.IndexOf(names, equipment[i], 0, count) < 0)
                {
                    names[count++] = equipment[i];
                }
            }

            string[] sheetNames = new string[count];
            Array.Copy(names, sheetNames, count);

            return sheetNames;
        }

        protected override void HookupUI()
        {
            m_Member        = m_UIInstance.Q<ChosenMember>(MEMBER);
            m_SlotList      = m_UIInstance.Q(SLOTS);
            m_Pieces        = m_UIInstance.Q<ScrollView>(PIECES);
            m_Page          = m_UIInstance.Q<Label>(PAGE);
            m_Pages         = m_UIInstance.Q<Label>(PAGES);
            m_QuestionPanel = m_UIInstance.Q(QUESTION_PANEL);
            m_YesBtn        = m_UIInstance.Q(YES_BUTTON);
            m_NoBtn         = m_UIInstance.Q(NO_BUTTON);

            AddSlotRows();
            AddPieceRows();
            LinkEntriesAndSlots();
            HandOverEquipment();

            // A layout without Remove All has no question.
            if (m_QuestionPanel != null)
            {
                m_QuestionPanel.style.display = DisplayStyle.None;

                m_Selection.LinkRow(new[] { m_YesBtn, m_NoBtn }, true);
                m_Selection.RegisterChosen(m_YesBtn, () => Answer(true));
                m_Selection.RegisterChosen(m_NoBtn, () => Answer(false));
            }

            // Focus moves only once FocusInEvent's handlers have run, so the menu, which reads what has it, is told on
            // FocusEvent, sent after; it does not bubble, so the root takes it trickling down.
            m_UIInstance.RegisterCallback<FocusEvent>(_ => m_OnFocusChanged?.Invoke(), TrickleDown.TrickleDown);
        }

        protected override void LocaliseUI()
        {
            if (m_Playthrough != null)
            {
                m_Member.Show(m_Playthrough, m_Trial, m_Record, m_Characters, m_LocalisationService);

                for (int i = 0; i < m_Members.Length; i++)
                {
                    m_Members[i].Show(m_Playthrough, m_Party.RosterSize, m_Characters, m_LocalisationService);
                }
            }

            for (int i = 0; i < m_SlotRows.Length; i++)
            {
                ShowSlot(i);
            }

            for (int i = 0; i < m_PieceRows.Length; i++)
            {
                ShowPiece(i);
            }

            m_PagedRows.ShowPageNumber();
        }

        // A slot's help is what its piece does, a row's what it offers; nothing worn, or an empty row, has none.
        protected override string GetHelp(VisualElement focused)
        {
            int                 slot  = Array.IndexOf(m_SlotRows, focused);
            int                 row   = Array.IndexOf(m_PieceRows, focused);
            EquipmentDefinition piece = slot >= 0 ? m_ShownWorn[slot] : row >= 0 ? m_ShownPieces[row] : null;

            return piece != null && m_LocalisationService.TryGet(piece.DescriptionKey, out string help) ? help : string.Empty;
        }

        // A row a slot of the database, in its order, in the layout's slot list; whatever the layout holds there is for
        // the UI Builder to show, and goes.
        private void AddSlotRows()
        {
            IReadOnlyList<EquipSlotDefinition> slots = m_Database.Slots;

            m_SlotRows     = new VisualElement[slots.Count];
            m_SlotElements = new IEquipSlotElement[slots.Count][];
            m_WornElements = new IEquipmentElement[slots.Count][];
            m_ShownWorn    = new EquipmentDefinition[slots.Count];

            m_SlotList.Clear();

            for (int i = 0; i < slots.Count; i++)
            {
                int               slot    = i;
                VisualElement     element = new VisualElement();
                TemplateContainer layout  = m_UIProvider.EquipSlot.Instantiate();

                element.Add(layout);
                m_SlotList.Add(element);

                m_Selection.RegisterChosen(element, () => m_OnSlotChosen?.Invoke(slot));

                m_SlotRows[i]     = element;
                m_SlotElements[i] = FindElements<IEquipSlotElement>(layout);
                m_WornElements[i] = FindElements<IEquipmentElement>(layout);
            }
        }

        // A row a slot of the equipment inventory, none listed until the menu lists a slot's pieces.
        private void AddPieceRows()
        {
            int pieces = m_Carried.SlotCount;

            m_PieceRows     = new VisualElement[pieces];
            m_PieceLayouts  = new VisualElement[pieces];
            m_PieceElements = new IEquipmentElement[pieces][];
            m_ShownPieces   = new EquipmentDefinition[pieces];
            m_RowPieces     = new int[pieces];

            for (int i = 0; i < pieces; i++)
            {
                int               row     = i;
                VisualElement     element = new VisualElement();
                TemplateContainer layout  = m_UIProvider.EquipmentSlot.Instantiate();

                element.Add(layout);

                m_Selection.RegisterChosen(element, () => m_OnPieceChosen?.Invoke(m_RowPieces[row]));

                m_PieceRows[i]     = element;
                m_PieceLayouts[i]  = layout;
                m_PieceElements[i] = FindElements<IEquipmentElement>(layout);
                m_RowPieces[i]     = -1;
            }

            m_PagedRows = new PagedRows(m_Pieces, m_Page, m_Pages, m_PieceRows, m_Selection, m_LocalisationService);
            m_PagedRows.List(0);
        }

        // The commands are a row, left and right wrapping, above the slots: down from any goes to the first slot, and up
        // from the first slot to the first command. Without commands the slots wrap.
        private void LinkEntriesAndSlots()
        {
            MenuEntry[]   commands = m_UIInstance.Query<MenuEntry>().ToList().ToArray();
            VisualElement first    = m_SlotRows.Length > 0 ? m_SlotRows[0] : null;

            m_Selection.LinkRow(commands, true);
            m_Selection.LinkColumn(m_SlotRows, commands.Length == 0);

            for (int i = 0; i < commands.Length; i++)
            {
                m_Selection.SetNeighbour(commands[i], NavigationMoveEvent.Direction.Up,   null);
                m_Selection.SetNeighbour(commands[i], NavigationMoveEvent.Direction.Down, first);
            }

            if (first != null && commands.Length > 0)
            {
                m_Selection.SetNeighbour(first, NavigationMoveEvent.Direction.Up, commands[0]);
            }
        }

        // What a member wears, shown in their panel, is named through the database the menu loaded.
        private void HandOverEquipment()
        {
            List<PartyMemberEquipment> shown = m_UIInstance.Query<PartyMemberEquipment>().ToList();

            for (int i = 0; i < shown.Count; i++)
            {
                shown[i].Equipment = m_Database;
            }
        }

        private void ShowSlot(int slot)
        {
            ulong               worn       = m_Record >= 0 ? m_Worn.GetEquipped(m_Record, slot) : 0;
            EquipmentDefinition definition = m_Database.TryGetDefinition(worn, out EquipmentDefinition found) ? found : null;
            EquipSlotDefinition shown      = m_Database.Slots[slot];
            IEquipSlotElement[] names      = m_SlotElements[slot];
            IEquipmentElement[] pieces     = m_WornElements[slot];

            m_ShownWorn[slot] = definition;

            for (int i = 0; i < names.Length; i++)
            {
                names[i].Show(shown, m_LocalisationService);
            }

            for (int i = 0; i < pieces.Length; i++)
            {
                pieces[i].Show(definition, 0, m_Database, m_LocalisationService);
            }
        }

        // A row listing no slot hides what it holds, keeping its height.
        private void ShowPiece(int row)
        {
            int                 slot       = m_RowPieces[row];
            ulong               piece      = slot >= 0 ? m_Carried.GetSlotItem(slot) : 0;
            int                 count      = slot >= 0 ? m_Carried.GetSlotCount(slot) : 0;
            EquipmentDefinition definition = m_Database.TryGetDefinition(piece, out EquipmentDefinition found) ? found : null;

            m_ShownPieces[row] = definition;

            m_PieceLayouts[row].style.visibility = piece == 0 ? Visibility.Hidden : Visibility.Visible;

            IEquipmentElement[] elements = m_PieceElements[row];

            for (int i = 0; i < elements.Length; i++)
            {
                elements[i].Show(definition, count, m_Database, m_LocalisationService);
            }
        }

        private void Answer(bool yes)
        {
            CloseQuestion();

            m_OnQuestionAnswered?.Invoke(yes);
        }

        private void CloseQuestion()
        {
            m_QuestionPanel.style.display = DisplayStyle.None;

            m_AskedFrom?.Focus();
            m_AskedFrom = null;
        }

        private static T[] FindElements<T>(VisualElement layout) where T : class
        {
            List<VisualElement> descendants = layout.Query<VisualElement>().ToList();
            int                 count       = 0;

            for (int i = 0; i < descendants.Count; i++)
            {
                if ((descendants[i] as T) != null)
                {
                    count++;
                }
            }

            T[] elements = new T[count];
            int next     = 0;

            for (int i = 0; i < descendants.Count; i++)
            {
                T element = descendants[i] as T;

                if (element != null)
                {
                    elements[next++] = element;
                }
            }

            return elements;
        }
    }
}
