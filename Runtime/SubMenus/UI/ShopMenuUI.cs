using System;
using System.Collections.Generic;
using RPGFramework.Core.Databases;
using RPGFramework.Core.SaveData;
using RPGFramework.Core.Store;
using RPGFramework.Core.UI;
using RPGFramework.Localisation;
using RPGFramework.Menu.UI;
using Unity.Mathematics;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.SubMenus.UI
{
    internal sealed class ShopMenuUI : MenuUI<IShopMenuUI>, IShopMenuUI
    {
        private const string SHOP_NAME         = "ShopName";
        private const string MONEY_LABEL       = "MoneyLabel";
        private const string WARES             = "Wares";
        private const string PAGE              = "Page";
        private const string PAGES             = "Pages";
        private const string QUANTITY_PANEL    = "QuantityPanel";
        private const string QUANTITY          = "Quantity";
        private const string TOTAL             = "Total";
        private const string TEXT              = "text";
        private const string UNUSABLE_CLASS    = "rpg-unusable";
        private const string CANNOT_HAVE_CLASS = "rpg-cannot-have";

        // What left and right change how many by, and what up and down do.
        private const int STEP     = 1;
        private const int BIG_STEP = 10;

        event Action<int> IShopMenuUI.OnRowChosen
        {
            add => m_OnRowChosen += value;
            remove => m_OnRowChosen -= value;
        }

        event Action<int> IShopMenuUI.OnQuantityStepped
        {
            add => m_OnQuantityStepped += value;
            remove => m_OnQuantityStepped -= value;
        }

        event Action IShopMenuUI.OnQuantityChosen
        {
            add => m_OnQuantityChosen += value;
            remove => m_OnQuantityChosen -= value;
        }

        event Action IShopMenuUI.OnFocusChanged
        {
            add => m_OnFocusChanged += value;
            remove => m_OnFocusChanged -= value;
        }

        private event Action<int> m_OnRowChosen;
        private event Action<int> m_OnQuantityStepped;
        private event Action      m_OnQuantityChosen;
        private event Action      m_OnFocusChanged;

        [LayoutElement(SHOP_NAME, TEXT)]
        private DynamicLocalisedText m_ShopName;

        [LayoutElement(MONEY_LABEL)]
        private Label m_MoneyLabel;

        [LayoutElement(WARES)]
        private ScrollView m_Wares;

        [LayoutElement(PAGE)]
        private Label m_Page;

        [LayoutElement(PAGES)]
        private Label m_Pages;

        [LayoutElement(QUANTITY_PANEL)]
        private VisualElement m_QuantityPanel;

        [LayoutElement(QUANTITY)]
        private Label m_Quantity;

        [LayoutElement(TOTAL)]
        private Label m_Total;

        private readonly ICharacterDatabase m_Characters;
        private readonly IStatusDatabase    m_Statuses;
        private readonly IPartyStore        m_Party;

        private MenuEntry[] m_Commands;
        private ShopLine[]  m_Lines;

        // More are made as more are listed, as the party may come to carry more than it did.
        private readonly List<Row> m_Rows;

        private PagedRows              m_PagedRows;
        private IReadOnlyList<ShopRow> m_Listed;
        private SavePreview            m_Playthrough;
        private bool                   m_ShowsChanges;

        // Each member as a change tried would leave them, null for none.
        private SavePreview[] m_Trials;

        private ulong                  m_NameKey;
        private string[]               m_GoodsSheetNames;
        private int                    m_FirstRows;
        private uint                   m_Money;

        // The row how many of which is asked; -1 for none.
        private int m_AskedRow;

        public ShopMenuUI(IMenuUIProvider      uiProvider,
                          ILocalisationService localisationService,
                          IMarkupService       markupService,
                          ICharacterDatabase   characters,
                          IStatusDatabase      statuses,
                          IPartyStore          party) : base(uiProvider, localisationService, markupService)
        {
            m_ShopName        = null;
            m_MoneyLabel      = null;
            m_Wares           = null;
            m_Page            = null;
            m_Pages           = null;
            m_QuantityPanel   = null;
            m_Quantity        = null;
            m_Total           = null;
            m_Characters      = characters;
            m_Statuses        = statuses;
            m_Party           = party;
            m_Commands        = Array.Empty<MenuEntry>();
            m_Lines           = Array.Empty<ShopLine>();
            m_Rows            = new List<Row>();
            m_PagedRows       = null;
            m_Listed          = Array.Empty<ShopRow>();
            m_Playthrough     = null;
            m_ShowsChanges    = false;
            m_Trials          = Array.Empty<SavePreview>();
            m_NameKey         = 0;
            m_GoodsSheetNames = Array.Empty<string>();
            m_FirstRows       = 0;
            m_Money           = 0;
            m_AskedRow        = -1;
        }

        int IShopMenuUI.FocusedRow => m_PagedRows.FocusedRow;

        bool IShopMenuUI.ShowsChanges => m_ShowsChanges;

        void IShopMenuUI.SetShop(ulong nameKey, string[] sheetNames, int rows)
        {
            m_NameKey         = nameKey;
            m_GoodsSheetNames = sheetNames;
            m_FirstRows       = rows;
        }

        void IShopMenuUI.ShowRows(IReadOnlyList<ShopRow> rows)
        {
            int focused = m_PagedRows.FocusedRow;

            m_Listed = rows;

            if (rows.Count > m_Rows.Count)
            {
                m_PagedRows.Add(MakeRows(rows.Count - m_Rows.Count));
            }

            m_PagedRows.List(rows.Count);

            if (focused >= rows.Count)
            {
                m_Rows[focused].Element.Blur();
            }

            Localise();

            m_PagedRows.ShowPageOf(math.max(0, CursorRow));
        }

        void IShopMenuUI.ShowMoney(uint money)
        {
            m_Money           = money;
            m_MoneyLabel.text = MenuFormat.Number(money, m_LocalisationService);
        }

        void IShopMenuUI.ShowParty(SavePreview playthrough)
        {
            m_Playthrough = playthrough;

            Localise();
        }

        void IShopMenuUI.ShowCannotHave(int[] records)
        {
            for (int i = 0; i < m_Members.Length; i++)
            {
                m_Members[i].EnableInClassList(CANNOT_HAVE_CLASS, Array.IndexOf(records, m_Members[i].Record) >= 0);
            }
        }

        void IShopMenuUI.ShowTrials(SavePreview[] trials)
        {
            int place = 0;

            for (int i = 0; i < m_Members.Length; i++)
            {
                SavePreview trial = null;

                if (m_Members[i].Record >= 0 && trials.Length > 0)
                {
                    trial = trials[place++];
                }

                if (trial != null || m_Trials[i] != null)
                {
                    m_Trials[i] = trial;
                    ShowMember(i);
                }
            }
        }

        void IShopMenuUI.ShowLine(ShopMoment moment)
        {
            for (int i = 0; i < m_Lines.Length; i++)
            {
                m_Lines[i].Show(moment);
            }
        }

        // Until it is closed nothing else takes the cursor, so a pointer passing over the list cannot carry it off.
        void IShopMenuUI.AskHowMany(int row, int count, long total)
        {
            m_AskedRow = row;

            ShowHowMany(count, total);

            m_QuantityPanel.style.display = DisplayStyle.Flex;
            m_QuantityPanel.Focus();

            for (int i = 0; i < m_Rows.Count; i++)
            {
                m_Rows[i].Element.focusable = false;
            }

            SetCommandsTakeCursor(false);
        }

        void IShopMenuUI.ShowHowMany(int count, long total)
        {
            ShowHowMany(count, total);
        }

        void IShopMenuUI.CloseHowMany()
        {
            m_AskedRow = -1;

            m_QuantityPanel.style.display = DisplayStyle.None;

            m_PagedRows.List(m_Listed.Count);

            SetCommandsTakeCursor(true);
        }

        void IShopMenuUI.FocusRow(int row)
        {
            m_Rows[row].Element.Focus();
        }

        void IShopMenuUI.FocusEntry(int entry)
        {
            m_Commands[entry].Focus();
        }

        // A layout without commands opens on what the shop sells.
        protected override VisualElement GetDefaultFocusedElement()
        {
            VisualElement first = m_Listed.Count > 0 ? m_Rows[0].Element : null;

            return base.GetDefaultFocusedElement() ?? first;
        }

        // A row's layout is cloned per row once the UI is hooked up, after the sheets load, so one is cloned to find its
        // sheets, beside those the goods' names and descriptions are in.
        protected override string[] GetSheetNames()
        {
            TemplateContainer row = m_UIProvider.ShopSlot.Instantiate();

            return JoinSheetNames(new LocalisedTexts(m_UIInstance, row).SheetNames, m_GoodsSheetNames);
        }

        protected override void HookupUI()
        {
            m_ShopName      = (DynamicLocalisedText)m_UIInstance.Q(SHOP_NAME).GetBinding(TEXT);
            m_MoneyLabel    = m_UIInstance.Q<Label>(MONEY_LABEL);
            m_Wares         = m_UIInstance.Q<ScrollView>(WARES);
            m_Page          = m_UIInstance.Q<Label>(PAGE);
            m_Pages         = m_UIInstance.Q<Label>(PAGES);
            m_QuantityPanel = m_UIInstance.Q(QUANTITY_PANEL);
            m_Quantity      = m_UIInstance.Q<Label>(QUANTITY);
            m_Total         = m_UIInstance.Q<Label>(TOTAL);
            m_Commands      = m_UIInstance.Query<MenuEntry>().ToList().ToArray();
            m_Lines         = m_UIInstance.Query<ShopLine>().ToList().ToArray();
            m_ShowsChanges  = FindElements<IPartyMemberChangeElement>(m_UIInstance).Length > 0;
            m_Trials        = new SavePreview[m_Members.Length];

            m_ShopName.Hash = m_NameKey;

            LinkCommands();

            m_PagedRows = new PagedRows(m_Wares, m_Page, m_Pages, MakeRows(math.max(1, m_FirstRows)), m_Selection, m_LocalisationService);
            m_PagedRows.List(0);

            // It has no neighbours, so a direction pressed on it is left to it.
            m_QuantityPanel.style.display = DisplayStyle.None;
            m_QuantityPanel.RegisterCallback<NavigationMoveEvent>(OnQuantityMoved);
            m_Selection.RegisterChosen(m_QuantityPanel, () => m_OnQuantityChosen?.Invoke());

            // As in the Equip menu: what has the focus is settled only once FocusInEvent's handlers have run, and
            // FocusEvent, sent after, does not bubble.
            m_UIInstance.RegisterCallback<FocusEvent>(_ => m_OnFocusChanged?.Invoke(), TrickleDown.TrickleDown);
        }

        protected override void LocaliseUI()
        {
            m_MoneyLabel.text = MenuFormat.Number(m_Money, m_LocalisationService);

            if (m_Playthrough != null)
            {
                for (int i = 0; i < m_Members.Length; i++)
                {
                    ShowMember(i);
                }
            }

            for (int i = 0; i < m_Rows.Count; i++)
            {
                ShowRow(i);
            }

            m_PagedRows.ShowPageNumber();
        }

        // A row's help is what its goods are, and stays while how many of them is asked.
        protected override MenuHelp GetHelp(VisualElement focused)
        {
            int row = focused == m_QuantityPanel ? m_AskedRow : RowOf(focused);

            if (row < 0 || row >= m_Listed.Count)
            {
                return string.Empty;
            }

            IGoodsDefinition goods = m_Listed[row].Goods;

            if (goods.DescriptionKey == 0)
            {
                return string.Empty;
            }

            return new MenuHelp(m_LocalisationService.Get(goods.DescriptionKey), goods.FirstArgument, goods.SecondArgument);
        }

        // The row the cursor is on, or how many of which or whom for is asked; -1 for none.
        private int CursorRow
        {
            get
            {
                int focused = m_PagedRows.FocusedRow;

                if (focused >= 0)
                {
                    return focused;
                }

                return m_AskedRow >= 0 ? m_AskedRow : RowOf(ChoosingFrom);
            }
        }

        private int RowOf(VisualElement element)
        {
            for (int i = 0; i < m_Rows.Count; i++)
            {
                if (m_Rows[i].Element == element)
                {
                    return i;
                }
            }

            return -1;
        }

        // The commands are a row above the list, left and right wrapping; up and down, which went to another, go nowhere.
        private void LinkCommands()
        {
            m_Selection.LinkRow(m_Commands, true);

            for (int i = 0; i < m_Commands.Length; i++)
            {
                m_Selection.SetNeighbour(m_Commands[i], NavigationMoveEvent.Direction.Up,   null);
                m_Selection.SetNeighbour(m_Commands[i], NavigationMoveEvent.Direction.Down, null);
            }
        }

        private void SetCommandsTakeCursor(bool take)
        {
            for (int i = 0; i < m_Commands.Length; i++)
            {
                m_Commands[i].focusable = take;
            }
        }

        private VisualElement[] MakeRows(int count)
        {
            VisualElement[] made = new VisualElement[count];

            for (int i = 0; i < count; i++)
            {
                int               row     = m_Rows.Count;
                VisualElement     element = new VisualElement();
                TemplateContainer layout  = m_UIProvider.ShopSlot.Instantiate();

                element.Add(layout);

                m_Selection.RegisterChosen(element, () => m_OnRowChosen?.Invoke(row));

                m_Rows.Add(new Row(element, layout, FindElements<IShopWareElement>(layout)));
                made[i] = element;
            }

            return made;
        }

        private void ShowMember(int index)
        {
            m_Members[index].Show(m_Playthrough, m_Trials[index], m_Party, m_Characters, m_Statuses, m_LocalisationService);
        }

        // A row past the list hides what it holds, keeping its height.
        private void ShowRow(int index)
        {
            Row  row    = m_Rows[index];
            bool listed = index < m_Listed.Count;

            row.Layout.style.visibility = listed ? Visibility.Visible : Visibility.Hidden;
            row.Element.EnableInClassList(UNUSABLE_CLASS, listed && !m_Listed[index].Offered);

            m_Selection.SetName(row.Element, listed ? m_Listed[index].Goods.Name : 0);

            if (!listed)
            {
                return;
            }

            for (int i = 0; i < row.Elements.Length; i++)
            {
                row.Elements[i].Show(m_Listed[index], m_LocalisationService);
            }
        }

        private void ShowHowMany(int count, long total)
        {
            m_Quantity.text = MenuFormat.Number(count, m_LocalisationService);
            m_Total.text    = MenuFormat.Number(total, m_LocalisationService);
        }

        private void OnQuantityMoved(NavigationMoveEvent evt)
        {
            switch (evt.direction)
            {
                case NavigationMoveEvent.Direction.Left:
                    m_OnQuantityStepped?.Invoke(-STEP);
                    break;
                case NavigationMoveEvent.Direction.Right:
                    m_OnQuantityStepped?.Invoke(STEP);
                    break;
                case NavigationMoveEvent.Direction.Up:
                    m_OnQuantityStepped?.Invoke(BIG_STEP);
                    break;
                case NavigationMoveEvent.Direction.Down:
                    m_OnQuantityStepped?.Invoke(-BIG_STEP);
                    break;
            }
        }

        /// <summary>One row of the list: the element that takes the cursor, the row layout in it, and what shows its goods.</summary>
        private sealed class Row
        {
            internal readonly VisualElement      Element;
            internal readonly VisualElement      Layout;
            internal readonly IShopWareElement[] Elements;

            internal Row(VisualElement element, VisualElement layout, IShopWareElement[] elements)
            {
                Element  = element;
                Layout   = layout;
                Elements = elements;
            }
        }
    }
}
