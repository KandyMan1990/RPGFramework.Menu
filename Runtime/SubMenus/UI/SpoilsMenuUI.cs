using System;
using System.Collections.Generic;
using RPGFramework.Core.Databases;
using RPGFramework.Core.SaveData;
using RPGFramework.Core.Store;
using RPGFramework.Core.UI;
using RPGFramework.Localisation;
using RPGFramework.Menu.Spoils;
using RPGFramework.Menu.UI;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.SubMenus.UI
{
    internal sealed class SpoilsMenuUI : MenuUI<ISpoilsMenuUI>, ISpoilsMenuUI
    {
        private const string GREW_CLASS = "rpg-grew";

        event Action ISpoilsMenuUI.OnPressed
        {
            add => m_OnPressed += value;
            remove => m_OnPressed -= value;
        }

        private event Action m_OnPressed;

        private readonly ICharacterDatabase m_Characters;
        private readonly IStatusDatabase    m_Statuses;
        private readonly IPartyStore        m_Party;

        // The whole layout's, but for the rows, which are each page's.
        private SpoilsPage[]     m_Pages;
        private SpoilsGained[]   m_Gained;
        private SpoilsToNext[]   m_ToNext;
        private SpoilsRaised[]   m_Raised;
        private SpoilsMoney[]    m_Money;
        private SpoilsRowPlace[] m_Rows;

        private string[]                 m_GoodsSheetNames;
        private ISpoilsTally             m_Tally;
        private SavePreview              m_Before;
        private SavePreview              m_Now;
        private IReadOnlyList<SpoilsRow> m_Goods;
        private int                      m_Page;
        private int                      m_FirstGoods;

        public SpoilsMenuUI(IMenuUIProvider      uiProvider,
                            ILocalisationService localisationService,
                            IMarkupService       markupService,
                            ICharacterDatabase   characters,
                            IStatusDatabase      statuses,
                            IPartyStore          party) : base(uiProvider, localisationService, markupService)
        {
            m_Characters      = characters;
            m_Statuses        = statuses;
            m_Party           = party;
            m_Pages           = Array.Empty<SpoilsPage>();
            m_Gained          = Array.Empty<SpoilsGained>();
            m_ToNext          = Array.Empty<SpoilsToNext>();
            m_Raised          = Array.Empty<SpoilsRaised>();
            m_Money           = Array.Empty<SpoilsMoney>();
            m_Rows            = Array.Empty<SpoilsRowPlace>();
            m_GoodsSheetNames = Array.Empty<string>();
            m_Tally           = null;
            m_Before          = null;
            m_Now             = null;
            m_Goods           = Array.Empty<SpoilsRow>();
            m_Page            = 0;
            m_FirstGoods      = 0;
        }

        int ISpoilsMenuUI.PageCount => m_Pages.Length;

        void ISpoilsMenuUI.SetSheets(string[] sheetNames)
        {
            m_GoodsSheetNames = sheetNames;
        }

        void ISpoilsMenuUI.ShowBefore(SavePreview playthrough, ISpoilsTally tally)
        {
            m_Tally  = tally;
            m_Before = playthrough;
            m_Now    = playthrough;

            ShowNumbers();
            ShowWhoWonNone();
        }

        void ISpoilsMenuUI.ShowNow(SavePreview playthrough)
        {
            m_Now = playthrough;

            ShowNumbers();
        }

        bool ISpoilsMenuUI.ShowsPoints(int page, ulong points, int record)
        {
            for (int i = 0; i < m_Gained.Length; i++)
            {
                if (m_Gained[i].PointsHash == points && IsOn(m_Gained[i], page) && SpoilsPlace.TryGetRecord(m_Gained[i], out int shown) && shown == record)
                {
                    return true;
                }
            }

            return false;
        }

        bool ISpoilsMenuUI.ShowsMoney(int page)
        {
            for (int i = 0; i < m_Money.Length; i++)
            {
                if (IsOn(m_Money[i], page))
                {
                    return true;
                }
            }

            return false;
        }

        int ISpoilsMenuUI.GetRows(int page) => CountRows(page);

        bool ISpoilsMenuUI.IsSkippedWhenEmpty(int page) => m_Pages[page].SkipWhenEmpty;

        void ISpoilsMenuUI.ShowPage(int page, IReadOnlyList<SpoilsRow> goods, int first, bool empty)
        {
            m_Page       = page;
            m_Goods      = goods;
            m_FirstGoods = first;

            for (int i = 0; i < m_Pages.Length; i++)
            {
                m_Pages[i].style.display = i == page ? DisplayStyle.Flex : DisplayStyle.None;
            }

            m_Pages[page].EnableInClassList(SpoilsPlace.WON_NONE_CLASS, empty);
            m_Pages[page].EnableInClassList(SpoilsPage.NO_GOODS_CLASS, goods.Count == 0 && CountRows(page) > 0);

            ShowGoods();

            m_Pages[page].Focus();

            // The first waits for the screen to be revealed.
            if (TakesInput)
            {
                BringIn(m_Pages[page]);
            }
        }

        protected override VisualElement GetDefaultFocusedElement() => m_Pages[m_Page];

        protected override string[] GetSheetNames() => JoinSheetNames(base.GetSheetNames(), m_GoodsSheetNames);

        // Before the layout is first styled, so that a page starts out rather than moving there.
        protected override void AddEntries()
        {
            m_UIInstance.Query<SpoilsPage>().ForEach(page => page.AddToClassList(SpoilsPage.OUT_CLASS));
        }

        private protected override void OnInputEnabled()
        {
            BringIn(m_Pages[m_Page]);
        }

        // The pages are left out of the selection scope, whose cursor would be drawn on them: a page is pressed, not chosen.
        protected override void HookupUI()
        {
            m_Pages  = FindElements<SpoilsPage>(m_UIInstance);
            m_Gained = FindElements<SpoilsGained>(m_UIInstance);
            m_ToNext = FindElements<SpoilsToNext>(m_UIInstance);
            m_Raised = FindElements<SpoilsRaised>(m_UIInstance);
            m_Money  = FindElements<SpoilsMoney>(m_UIInstance);
            m_Rows   = FindRows();

            for (int i = 0; i < m_Pages.Length; i++)
            {
                m_Pages[i].RegisterCallback<NavigationSubmitEvent>(_ => Press());
                m_Pages[i].RegisterCallback<ClickEvent>(_ => Press());
            }
        }

        protected override void LocaliseUI()
        {
            if (m_Tally != null)
            {
                ShowNumbers();
                ShowGoods();
            }
        }

        // Once it has been laid out where it starts: a style changed before then takes effect at once, and nothing moves.
        private static void BringIn(VisualElement page)
        {
            if (page.layout.width > 0f)
            {
                page.RemoveFromClassList(SpoilsPage.OUT_CLASS);
            }
            else
            {
                page.RegisterCallbackOnce<GeometryChangedEvent>(_ => page.RemoveFromClassList(SpoilsPage.OUT_CLASS));
            }
        }

        // The selection scope drops what is pressed while the menu fades or leaves, and a page is not in it.
        private void Press()
        {
            if (TakesInput)
            {
                m_OnPressed?.Invoke();
            }
        }

        private void ShowNumbers()
        {
            for (int i = 0; i < m_Members.Length; i++)
            {
                m_Members[i].Show(m_Now, m_Party, m_Characters, m_Statuses, m_LocalisationService);
                m_Members[i].EnableInClassList(GREW_CLASS, m_Members[i].Record >= 0 && m_Tally.HasGrown(m_Members[i].Record));
            }

            for (int i = 0; i < m_Gained.Length; i++)
            {
                m_Gained[i].Show(m_Tally, m_LocalisationService);
            }

            for (int i = 0; i < m_ToNext.Length; i++)
            {
                m_ToNext[i].Show(m_Tally, m_LocalisationService);
            }

            for (int i = 0; i < m_Raised.Length; i++)
            {
                m_Raised[i].Show(m_Before, m_Now, m_LocalisationService);
            }

            for (int i = 0; i < m_Money.Length; i++)
            {
                m_Money[i].Show(m_Tally, m_LocalisationService);
            }
        }

        // A member shown for other than their points, whose name a page repeats, won none only where it shows some.
        private void ShowWhoWonNone()
        {
            for (int i = 0; i < m_Members.Length; i++)
            {
                SpoilsGained[] shown = FindElements<SpoilsGained>(m_Members[i]);
                bool           won   = shown.Length == 0;

                for (int j = 0; j < shown.Length; j++)
                {
                    won |= m_Members[i].Record >= 0 && m_Tally.GetWon(shown[j].PointsHash, m_Members[i].Record) > 0;
                }

                m_Members[i].EnableInClassList(SpoilsPlace.WON_NONE_CLASS, !won);
            }
        }

        private void ShowGoods()
        {
            int next = m_FirstGoods;

            for (int i = 0; i < m_Rows.Length; i++)
            {
                SpoilsRowPlace row = m_Rows[i];

                if (!IsOn(row.Element, m_Page) || next >= m_Goods.Count)
                {
                    row.Element.Hide();
                    continue;
                }

                row.Element.Show(m_Goods[next], row.Shown, m_LocalisationService);
                next++;
            }
        }

        private int CountRows(int page)
        {
            int rows = 0;

            for (int i = 0; i < m_Rows.Length; i++)
            {
                if (IsOn(m_Rows[i].Element, page))
                {
                    rows++;
                }
            }

            return rows;
        }

        private bool IsOn(VisualElement element, int page) => element.GetFirstAncestorOfType<SpoilsPage>() == m_Pages[page];

        private SpoilsRowPlace[] FindRows()
        {
            SpoilsGoodsRow[] rows   = FindElements<SpoilsGoodsRow>(m_UIInstance);
            SpoilsRowPlace[] places = new SpoilsRowPlace[rows.Length];

            for (int i = 0; i < rows.Length; i++)
            {
                places[i] = new SpoilsRowPlace(rows[i], FindElements<IShopWareElement>(rows[i]));
            }

            return places;
        }

        /// <summary>A row of the layout's and what inside it shows its goods, found once.</summary>
        private readonly struct SpoilsRowPlace
        {
            internal SpoilsGoodsRow     Element { get; }
            internal IShopWareElement[] Shown   { get; }

            internal SpoilsRowPlace(SpoilsGoodsRow element, IShopWareElement[] shown)
            {
                Element = element;
                Shown   = shown;
            }
        }
    }
}
