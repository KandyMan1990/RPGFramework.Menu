using System;
using System.Collections.Generic;
using RPGFramework.Core.Databases;
using RPGFramework.Core.SaveData;
using RPGFramework.Core.Store;
using RPGFramework.Localisation;
using RPGFramework.Menu.UI;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.SubMenus.UI
{
    internal sealed class ItemMenuUI : MenuUI<IItemMenuUI>, IItemMenuUI
    {
        private const string ITEMS          = "Items";
        private const string PAGE           = "Page";
        private const string PAGES          = "Pages";
        private const string UNUSABLE_CLASS = "rpg-unusable";
        private const string MARKED_CLASS   = "rpg-marked";

        // How little of a row the list's view may cut off with the row still counted as shown, as a scaled panel's
        // heights are not whole.
        private const float ROW_TOLERANCE = 0.01f;

        event Action<int> IItemMenuUI.OnSlotChosen
        {
            add => m_OnSlotChosen += value;
            remove => m_OnSlotChosen -= value;
        }

        private event Action<int> m_OnSlotChosen;

        [LayoutElement(ITEMS)]
        private ScrollView m_Items;

        [LayoutElement(PAGE)]
        private Label m_Page;

        [LayoutElement(PAGES)]
        private Label m_Pages;

        private readonly ICharacterDatabase m_Characters;
        private readonly IPartyStore        m_Party;

        private IInventoryStore      m_Inventory;
        private IItemDatabase        m_Database;
        private MenuEntry[]          m_Commands;
        private ItemListKinds[]      m_Lists;
        private VisualElement[]      m_Rows;
        private VisualElement[]      m_RowLayouts;
        private IItemSlotElement[][] m_SlotElements;
        private ItemDefinition[]     m_Shown;
        private SavePreview          m_Playthrough;
        private int                  m_RowsPerPage;
        private int                  m_PageRow;

        // A row a slot, laid out once: the first rows show the slots listed, in order, and the rest nothing, so a page
        // is always where the list was laid out.
        private int[] m_RowSlots;
        private int   m_ListedCount;

        // Whether the menu can use each slot's item now, by slot, as it was last listed.
        private bool[] m_Usable;

        public ItemMenuUI(IMenuUIProvider      uiProvider,
                          ILocalisationService localisationService,
                          ICharacterDatabase   characters,
                          IPartyStore          party) : base(uiProvider, localisationService)
        {
            m_Items        = null;
            m_Page         = null;
            m_Pages        = null;
            m_Characters   = characters;
            m_Party        = party;
            m_Inventory    = null;
            m_Database     = null;
            m_Commands     = Array.Empty<MenuEntry>();
            m_Lists        = Array.Empty<ItemListKinds>();
            m_Rows         = Array.Empty<VisualElement>();
            m_RowLayouts   = Array.Empty<VisualElement>();
            m_SlotElements = Array.Empty<IItemSlotElement[]>();
            m_Shown        = Array.Empty<ItemDefinition>();
            m_Playthrough  = null;
            m_RowsPerPage  = 0;
            m_PageRow      = 0;
            m_RowSlots     = Array.Empty<int>();
            m_ListedCount  = 0;
            m_Usable       = Array.Empty<bool>();
        }

        int IItemMenuUI.FocusedSlot
        {
            get
            {
                int row = FocusedRow;

                return row >= 0 ? m_RowSlots[row] : -1;
            }
        }

        IReadOnlyList<ItemListKinds> IItemMenuUI.Lists => m_Lists;

        private int FocusedRow => Array.IndexOf(m_Rows, m_UIInstance.focusController.focusedElement as VisualElement);

        // The row the cursor is on, or a member is being chosen from; -1 for neither.
        private int CursorRow
        {
            get
            {
                int focused = FocusedRow;

                return focused >= 0 ? focused : Array.IndexOf(m_Rows, ChoosingFrom);
            }
        }

        void IItemMenuUI.SetItems(IInventoryStore inventory, IItemDatabase items)
        {
            m_Inventory = inventory;
            m_Database  = items;
        }

        void IItemMenuUI.ShowSlots(bool[] listed, bool[] usable)
        {
            int count = 0;

            m_Usable = usable;

            for (int slot = 0; slot < listed.Length; slot++)
            {
                if (listed[slot])
                {
                    m_RowSlots[count++] = slot;
                }
            }

            for (int row = 0; row < m_Rows.Length; row++)
            {
                m_Rows[row].focusable = row < count;

                if (row >= count)
                {
                    m_RowSlots[row] = -1;
                }
            }

            m_ListedCount = count;

            LinkPages();
            Localise();

            int cursor = CursorRow;

            ShowPageOf(cursor >= 0 ? cursor : 0);
        }

        void IItemMenuUI.ShowParty(SavePreview playthrough)
        {
            m_Playthrough = playthrough;

            Localise();
        }

        void IItemMenuUI.SetSlotMarked(int slot, bool marked)
        {
            m_Rows[RowOf(slot)].EnableInClassList(MARKED_CLASS, marked);
        }

        void IItemMenuUI.FocusSlot(int slot)
        {
            m_Rows[RowOf(slot)].Focus();
        }

        void IItemMenuUI.FocusEntry(int entry)
        {
            m_Commands[entry].Focus();
        }

        // It opens on the list, as if Use had been chosen.
        protected override VisualElement GetDefaultFocusedElement() => m_ListedCount > 0 ? m_Rows[0] : base.GetDefaultFocusedElement();

        // A slot's layout is cloned per slot once the UI is hooked up, after the sheets load, so one is cloned to find its
        // sheets, beside those the database's names and descriptions are in.
        protected override string[] GetSheetNames()
        {
            TemplateContainer slot   = m_UIProvider.ItemSlot.Instantiate();
            string[]          layout = new LocalisedTexts(m_UIInstance, slot).SheetNames;
            string[]          items  = m_Database.SheetNames;
            string[]          names  = new string[layout.Length + items.Length];
            int               count  = layout.Length;

            Array.Copy(layout, names, count);

            for (int i = 0; i < items.Length; i++)
            {
                if (Array.IndexOf(names, items[i], 0, count) < 0)
                {
                    names[count++] = items[i];
                }
            }

            string[] sheetNames = new string[count];
            Array.Copy(names, sheetNames, count);

            return sheetNames;
        }

        protected override void HookupUI()
        {
            m_Items = m_UIInstance.Q<ScrollView>(ITEMS);
            m_Page  = m_UIInstance.Q<Label>(PAGE);
            m_Pages = m_UIInstance.Q<Label>(PAGES);

            LinkCommands();
            AddRows();

            m_Items.contentViewport.RegisterCallback<GeometryChangedEvent>(OnListResized);
        }

        protected override void LocaliseUI()
        {
            if (m_Playthrough != null)
            {
                for (int i = 0; i < m_Members.Length; i++)
                {
                    m_Members[i].Show(m_Playthrough, m_Party.RosterSize, m_Characters, m_LocalisationService);
                }
            }

            for (int i = 0; i < m_Rows.Length; i++)
            {
                ShowRow(i);
            }

            ShowPageNumber();
        }

        // A row's help is what its item does; an empty row has none.
        protected override string GetHelp(VisualElement focused)
        {
            int            row  = Array.IndexOf(m_Rows, focused);
            ItemDefinition item = row >= 0 ? m_Shown[row] : null;

            return item != null && m_LocalisationService.TryGet(item.DescriptionKey, out string help) ? help : string.Empty;
        }

        // The commands are a row: left and right move between them, wrapping, and up and down go nowhere. Each lists the
        // kinds it names, every slot for an entry naming none.
        private void LinkCommands()
        {
            m_Commands = m_UIInstance.Query<MenuEntry>().ToList().ToArray();
            m_Lists    = new ItemListKinds[m_Commands.Length];

            m_Selection.LinkRow(m_Commands, true);

            for (int i = 0; i < m_Commands.Length; i++)
            {
                m_Selection.SetNeighbour(m_Commands[i], NavigationMoveEvent.Direction.Up,   null);
                m_Selection.SetNeighbour(m_Commands[i], NavigationMoveEvent.Direction.Down, null);

                m_Lists[i] = m_Commands[i] is ItemMenuEntry entry ? entry.ToListKinds() : new ItemListKinds(Array.Empty<ulong>(), false);
            }
        }

        // One page of every slot until the list is laid out and its page measured. Whatever the layout holds in the list is
        // there for the UI Builder to show, and goes.
        private void AddRows()
        {
            int slots = m_Inventory.SlotCount;

            m_Items.Clear();

            m_Rows         = new VisualElement[slots];
            m_RowLayouts   = new VisualElement[slots];
            m_SlotElements = new IItemSlotElement[slots][];
            m_Shown        = new ItemDefinition[slots];
            m_RowSlots     = new int[slots];

            for (int i = 0; i < slots; i++)
            {
                int               row     = i;
                VisualElement     element = new VisualElement();
                TemplateContainer layout  = m_UIProvider.ItemSlot.Instantiate();

                element.Add(layout);

                m_Selection.RegisterChosen(element, () => m_OnSlotChosen?.Invoke(m_RowSlots[row]));
                element.RegisterCallback<FocusInEvent>(_ => ShowPageOf(row));

                m_Items.Add(element);

                m_Rows[i]         = element;
                m_RowLayouts[i]   = layout;
                m_SlotElements[i] = FindSlotElements(layout);
                m_RowSlots[i]     = i;
            }

            m_ListedCount = slots;
            m_RowsPerPage = slots;

            LinkPages();
        }

        // An empty slot hides what its row holds, keeping its height, as does a row listing no slot; an item the menu
        // cannot use now is greyed.
        private void ShowRow(int row)
        {
            int            slot       = m_RowSlots[row];
            ulong          item       = slot >= 0 ? m_Inventory.GetSlotItem(slot) : 0;
            int            count      = slot >= 0 ? m_Inventory.GetSlotCount(slot) : 0;
            ItemDefinition definition = m_Database.TryGetDefinition(item, out ItemDefinition found) ? found : null;

            m_Shown[row] = definition;

            m_RowLayouts[row].style.visibility = item == 0 ? Visibility.Hidden : Visibility.Visible;
            m_Rows[row].EnableInClassList(UNUSABLE_CLASS, item != 0 && !(slot < m_Usable.Length && m_Usable[slot]));

            IItemSlotElement[] elements = m_SlotElements[row];

            for (int i = 0; i < elements.Length; i++)
            {
                elements[i].Show(definition, count, m_Database, m_LocalisationService);
            }
        }

        // Up and down wrap within a page; left and right go to the same row of the page before or after, wrapping round
        // the pages, or to the last row of a shorter last page. Only the rows listing a slot are linked.
        private void LinkPages()
        {
            int rows  = m_ListedCount;
            int pages = PageCount;

            for (int i = 0; i < rows; i++)
            {
                int page     = i    / m_RowsPerPage;
                int first    = page * m_RowsPerPage;
                int last     = math.min(first + m_RowsPerPage, rows) - 1;
                int place    = i                                     - first;
                int previous = PlaceOn((page + pages - 1) % pages, place);
                int next     = PlaceOn((page         + 1) % pages, place);

                Link(i, NavigationMoveEvent.Direction.Up,    i == first ? last : i - 1);
                Link(i, NavigationMoveEvent.Direction.Down,  i == last ? first : i + 1);
                Link(i, NavigationMoveEvent.Direction.Left,  previous);
                Link(i, NavigationMoveEvent.Direction.Right, next);
            }
        }

        // An empty list is one page, shown as the first of one.
        private int PageCount => math.max(1, PagesOf(m_ListedCount));

        private int PagesOf(int rows) => (rows + m_RowsPerPage - 1) / m_RowsPerPage;

        private int PlaceOn(int page, int place) => math.min(page * m_RowsPerPage + place, m_ListedCount - 1);

        private int RowOf(int slot) => Array.IndexOf(m_RowSlots, slot);

        private void Link(int row, NavigationMoveEvent.Direction direction, int neighbour)
        {
            m_Selection.SetNeighbour(m_Rows[row], direction, neighbour == row ? null : m_Rows[neighbour]);
        }

        // A page is as many rows as the list's view shows, every row one slot layout high. The rows are padded out to whole
        // pages, so the last page too shows from its first row, however few a list's rows are.
        private void OnListResized(GeometryChangedEvent evt)
        {
            float pitch = m_Rows.Length > 1 ? m_Rows[1].layout.y - m_Rows[0].layout.y : m_Rows[0].layout.height;

            if (!(pitch > 0))
            {
                return;
            }

            float shown       = math.floor(m_Items.contentViewport.layout.height / pitch + ROW_TOLERANCE);
            int   rowsPerPage = math.max(1, (int)shown);

            if (rowsPerPage != m_RowsPerPage)
            {
                m_RowsPerPage = rowsPerPage;

                LinkPages();
            }

            m_Items.contentContainer.style.paddingBottom = (PagesOf(m_Rows.Length) * m_RowsPerPage - m_Rows.Length) * pitch;

            int focused = FocusedRow;

            ShowPageOf(focused >= 0 ? focused : m_PageRow);
        }

        // The list shows a page at a time, as the cursor moves onto it, and stays on it while the cursor is on the
        // commands.
        private void ShowPageOf(int row)
        {
            float top = m_Rows[row / m_RowsPerPage * m_RowsPerPage].layout.y;

            m_PageRow = row;

            if (!float.IsNaN(top))
            {
                m_Items.scrollOffset = new Vector2(0, top);
            }

            ShowPageNumber();
        }

        // The page shown and how many there are, in the language's digits.
        private void ShowPageNumber()
        {
            int page = m_PageRow / m_RowsPerPage + 1;

            m_Page.text  = MenuFormat.Number(page,      m_LocalisationService);
            m_Pages.text = MenuFormat.Number(PageCount, m_LocalisationService);
        }

        private static IItemSlotElement[] FindSlotElements(VisualElement layout)
        {
            List<VisualElement> descendants = layout.Query<VisualElement>().ToList();
            int                 count       = 0;

            for (int i = 0; i < descendants.Count; i++)
            {
                if (descendants[i] is IItemSlotElement)
                {
                    count++;
                }
            }

            IItemSlotElement[] elements = new IItemSlotElement[count];
            int                next     = 0;

            for (int i = 0; i < descendants.Count; i++)
            {
                if (descendants[i] is IItemSlotElement element)
                {
                    elements[next++] = element;
                }
            }

            return elements;
        }
    }
}
