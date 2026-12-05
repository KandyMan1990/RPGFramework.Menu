using System;
using System.Collections.Generic;
using RPGFramework.Core.Databases;
using RPGFramework.Core.SaveData;
using RPGFramework.Core.Spells;
using RPGFramework.Core.Store;
using RPGFramework.Localisation;
using RPGFramework.Menu.UI;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.SubMenus.UI
{
    internal sealed class MagicMenuUI : MenuUI<IMagicMenuUI>, IMagicMenuUI
    {
        private const string MEMBER         = "Member";
        private const string SPELLS         = "Spells";
        private const string PAGE           = "Page";
        private const string PAGES          = "Pages";
        private const string UNUSABLE_CLASS = "rpg-unusable";

        event Action<int> IMagicMenuUI.OnPlaceChosen
        {
            add => m_OnPlaceChosen += value;
            remove => m_OnPlaceChosen -= value;
        }

        private event Action<int> m_OnPlaceChosen;

        [LayoutElement(MEMBER)]
        private ChosenMember m_Member;

        [LayoutElement(SPELLS)]
        private ScrollView m_Spells;

        [LayoutElement(PAGE)]
        private Label m_Page;

        [LayoutElement(PAGES)]
        private Label m_Pages;

        private readonly ICharacterDatabase m_Characters;
        private readonly IPartyStore        m_Party;

        private ISpellProvider        m_Provider;
        private ISpellDatabase        m_Database;
        private int                   m_RowCount;
        private VisualElement[]       m_Rows;
        private VisualElement[]       m_RowLayouts;
        private ISpellSlotElement[][] m_SlotElements;
        private SpellDefinition[]     m_Shown;
        private PagedRows             m_PagedRows;
        private SavePreview           m_Playthrough;
        private int                   m_Record;

        // Whether the member can cast each place's spell now, by place, as it was last listed: the places listed.
        private bool[] m_Castable;

        public MagicMenuUI(IMenuUIProvider      uiProvider,
                           ILocalisationService localisationService,
                           ICharacterDatabase   characters,
                           IPartyStore          party) : base(uiProvider, localisationService)
        {
            m_Member       = null;
            m_Spells       = null;
            m_Page         = null;
            m_Pages        = null;
            m_Characters   = characters;
            m_Party        = party;
            m_Provider     = null;
            m_Database     = null;
            m_RowCount     = 0;
            m_Rows         = Array.Empty<VisualElement>();
            m_RowLayouts   = Array.Empty<VisualElement>();
            m_SlotElements = Array.Empty<ISpellSlotElement[]>();
            m_Shown        = Array.Empty<SpellDefinition>();
            m_PagedRows    = null;
            m_Playthrough  = null;
            m_Record       = -1;
            m_Castable     = Array.Empty<bool>();
        }

        int IMagicMenuUI.FocusedPlace => m_PagedRows.FocusedRow;

        bool IMagicMenuUI.IncludesReserve => m_Member.IncludesReserve;

        // The row the cursor is on, or a member is being chosen from; -1 for neither.
        private int CursorRow
        {
            get
            {
                int focused = m_PagedRows.FocusedRow;

                return focused >= 0 ? focused : Array.IndexOf(m_Rows, ChoosingFrom);
            }
        }

        void IMagicMenuUI.SetSpells(ISpellProvider spells, ISpellDatabase database, int rows)
        {
            m_Provider = spells;
            m_Database = database;
            m_RowCount = rows;
        }

        void IMagicMenuUI.ShowMember(int record, bool[] castable)
        {
            int focused = m_PagedRows.FocusedRow;

            m_Record   = record;
            m_Castable = castable;

            m_PagedRows.List(castable.Length);

            if (focused >= castable.Length)
            {
                m_Rows[focused].Blur();
            }

            Localise();

            int cursor = CursorRow;

            m_PagedRows.ShowPageOf(cursor >= 0 ? cursor : 0);
        }

        void IMagicMenuUI.ShowParty(SavePreview playthrough)
        {
            m_Playthrough = playthrough;

            Localise();
        }

        void IMagicMenuUI.FocusPlace(int place)
        {
            m_Rows[place].Focus();
        }

        protected override VisualElement GetDefaultFocusedElement() => m_PagedRows.Listed > 0 ? m_Rows[0] : base.GetDefaultFocusedElement();

        // A row's layout is cloned per place once the UI is hooked up, after the sheets load, so one is cloned to find its
        // sheets, beside those the database's names and descriptions are in.
        protected override string[] GetSheetNames()
        {
            TemplateContainer row    = m_UIProvider.MagicSlot.Instantiate();
            string[]          layout = new LocalisedTexts(m_UIInstance, row).SheetNames;
            string[]          spells = m_Database.SheetNames;
            string[]          names  = new string[layout.Length + spells.Length];
            int               count  = layout.Length;

            Array.Copy(layout, names, count);

            for (int i = 0; i < spells.Length; i++)
            {
                if (Array.IndexOf(names, spells[i], 0, count) < 0)
                {
                    names[count++] = spells[i];
                }
            }

            string[] sheetNames = new string[count];
            Array.Copy(names, sheetNames, count);

            return sheetNames;
        }

        protected override void HookupUI()
        {
            m_Member = m_UIInstance.Q<ChosenMember>(MEMBER);
            m_Spells = m_UIInstance.Q<ScrollView>(SPELLS);
            m_Page   = m_UIInstance.Q<Label>(PAGE);
            m_Pages  = m_UIInstance.Q<Label>(PAGES);

            AddRows();
        }

        protected override void LocaliseUI()
        {
            if (m_Playthrough != null)
            {
                m_Member.Show(m_Playthrough, m_Record, m_Characters, m_LocalisationService);

                for (int i = 0; i < m_Members.Length; i++)
                {
                    m_Members[i].Show(m_Playthrough, m_Party.RosterSize, m_Characters, m_LocalisationService);
                }
            }

            for (int i = 0; i < m_Rows.Length; i++)
            {
                ShowRow(i);
            }

            m_PagedRows.ShowPageNumber();
        }

        // A row's help is what its spell does; an empty row has none.
        protected override string GetHelp(VisualElement focused)
        {
            int             row   = Array.IndexOf(m_Rows, focused);
            SpellDefinition spell = row >= 0 ? m_Shown[row] : null;

            return spell != null && m_LocalisationService.TryGet(spell.DescriptionKey, out string help) ? help : string.Empty;
        }

        // A row a place of the longest list, none listed until the menu shows a member.
        private void AddRows()
        {
            m_Rows         = new VisualElement[m_RowCount];
            m_RowLayouts   = new VisualElement[m_RowCount];
            m_SlotElements = new ISpellSlotElement[m_RowCount][];
            m_Shown        = new SpellDefinition[m_RowCount];

            for (int i = 0; i < m_RowCount; i++)
            {
                int               place   = i;
                VisualElement     element = new VisualElement();
                TemplateContainer layout  = m_UIProvider.MagicSlot.Instantiate();

                element.Add(layout);

                m_Selection.RegisterChosen(element, () => m_OnPlaceChosen?.Invoke(place));

                m_Rows[i]         = element;
                m_RowLayouts[i]   = layout;
                m_SlotElements[i] = FindSlotElements(layout);
            }

            m_PagedRows = new PagedRows(m_Spells, m_Page, m_Pages, m_Rows, m_Selection, m_LocalisationService);
            m_PagedRows.List(0);
        }

        // An empty place, or a spell the database does not hold, hides what its row holds, keeping its height, as does a
        // row past the member's list; a spell the member cannot cast now is greyed.
        private void ShowRow(int row)
        {
            bool            listed     = row < m_Castable.Length;
            ulong           spell      = listed ? m_Provider.GetSpell(m_Record, row) : 0;
            SpellDefinition definition = m_Database.TryGetDefinition(spell, out SpellDefinition found) ? found : null;
            int             number     = definition != null ? m_Provider.GetNumber(m_Record, row) : 0;

            m_Shown[row] = definition;

            m_RowLayouts[row].style.visibility = definition == null ? Visibility.Hidden : Visibility.Visible;
            m_Rows[row].EnableInClassList(UNUSABLE_CLASS, definition != null && !m_Castable[row]);

            ISpellSlotElement[] elements = m_SlotElements[row];

            for (int i = 0; i < elements.Length; i++)
            {
                elements[i].Show(definition, number, m_LocalisationService);
            }
        }

        private static ISpellSlotElement[] FindSlotElements(VisualElement layout)
        {
            List<VisualElement> descendants = layout.Query<VisualElement>().ToList();
            int                 count       = 0;

            for (int i = 0; i < descendants.Count; i++)
            {
                if ((descendants[i] as ISpellSlotElement) != null)
                {
                    count++;
                }
            }

            ISpellSlotElement[] elements = new ISpellSlotElement[count];
            int                 next     = 0;

            for (int i = 0; i < descendants.Count; i++)
            {
                ISpellSlotElement element = descendants[i] as ISpellSlotElement;

                if (element != null)
                {
                    elements[next++] = element;
                }
            }

            return elements;
        }
    }
}
