using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RPGFramework.Audio;
using RPGFramework.Battle.SharedTypes;
using RPGFramework.Battle.SharedTypes.Stores;
using RPGFramework.Core;
using RPGFramework.Core.Audio;
using RPGFramework.Core.Input;
using RPGFramework.Core.Levels;
using RPGFramework.Core.Memory;
using RPGFramework.Core.PlayerLoop;
using RPGFramework.Core.SaveData;
using RPGFramework.Core.Shops;
using RPGFramework.Core.Store;
using RPGFramework.Menu.SharedTypes;
using RPGFramework.Menu.SharedTypes.Constants;
using RPGFramework.Menu.Spoils;
using UnityEngine;

namespace RPGFramework.Menu.SubMenus
{
    /// <summary>
    /// The victory screens: what a battle gave, taken from its store as they open, so it is given once. The goods are given
    /// then, and the points and money a page shows as they count: a press starts the count, or finishes one running, and with
    /// nothing left to count goes on, to more goods, the next page and at last back to where the battle was started. What a
    /// level taught is said in the layout's notice as the count ends. The goods won are read as the screens open and let go
    /// as they close.
    /// </summary>
    internal sealed class SpoilsMenu : Menu<ISpoilsMenuUI>, ISpoilsMenu, IUpdatable
    {
        protected override bool m_HidePreviousUIOnSuspend => true;

        private readonly IBattleSpoilsStore m_Store;
        private readonly IShopService       m_Shops;
        private readonly IExperienceService m_Experience;
        private readonly IGrowthProvider    m_Growth;
        private readonly IMoneyStore        m_Money;
        private readonly ISaveDataService   m_SaveDataService;
        private readonly SpoilsConfig       m_Config;

        private BattleSpoils m_Spoils;
        private SpoilsTally  m_Tally;
        private SpoilsPages  m_Pages;
        private GoodsWon     m_Won;
        private SpoilsRow[]  m_Goods;

        // The count running, null for none, and which of the battle's points it counts, the money after them.
        private SpoilsCount   m_Count;
        private int[]         m_Counted;
        private ISfxReference m_CountSound;

        public SpoilsMenu(ISpoilsMenuUI      spoilsMenuUI,
                          IInputRouter       inputRouter,
                          IMenuModule        menuModule,
                          ISfxPlayer         sfxPlayer,
                          ISystemSoundConfig systemSounds,
                          IVariableMap       variableMap,
                          IMemoryService     memoryService,
                          IChosenMemberStore chosenMember,
                          IBattleSpoilsStore store,
                          IShopService       shops,
                          IExperienceService experience,
                          IGrowthProvider    growth,
                          IMoneyStore        money,
                          ISaveDataService   saveDataService,
                          SpoilsConfig       config) : base(spoilsMenuUI,
                                                            inputRouter,
                                                            menuModule,
                                                            sfxPlayer,
                                                            systemSounds,
                                                            variableMap,
                                                            memoryService,
                                                            chosenMember)
        {
            m_Store           = store;
            m_Shops           = shops;
            m_Experience      = experience;
            m_Growth          = growth;
            m_Money           = money;
            m_SaveDataService = saveDataService;
            m_Config          = config;
            m_Spoils          = null;
            m_Tally           = null;
            m_Pages           = null;
            m_Won             = null;
            m_Goods           = Array.Empty<SpoilsRow>();
            m_Count           = null;
            m_Counted         = Array.Empty<int>();
            m_CountSound      = null;

            m_MenuUI.OnEntriesFound += OnLaidOut;
            m_MenuUI.OnPressed      += OnPressed;
        }

        // Before the UI enters, which loads the sheets the goods are in with its layout's.
        protected override async Task OnEnterAsync(Dictionary<string, object> args)
        {
#if UNITY_EDITOR
            if (!m_Store.HasSpoils)
            {
                throw new InvalidOperationException($"The {MenuIds.SPOILS} menu was opened with nothing in {nameof(IBattleSpoilsStore)}: a battle leaves what it gave there, and only the module router opens the menu, where there is something in it");
            }
#endif

            m_Spoils = m_Store.Take();
            m_Tally  = new SpoilsTally(m_Spoils, m_Experience, m_Growth, m_Money);

            m_Won = new GoodsWon(m_Spoils.Goods, m_Shops.Providers);

            await m_Won.LoadAsync();

            m_Goods = m_Won.Give();

            List<string> sheetNames = new List<string>();

            m_Won.AddSheetNames(sheetNames);
            GoodsWon.AddNames(sheetNames, m_Growth.SheetNames);

            m_MenuUI.SetSheets(sheetNames.ToArray());

            await base.OnEnterAsync(args);
        }

        protected override Task OnEnterComplete()
        {
            UpdateManager.RegisterUpdatable(this);

            return base.OnEnterComplete();
        }

        // After the UI has gone, as its rows show the goods' icons.
        protected override Task OnExitAsync()
        {
            UpdateManager.UnregisterUpdatable(this);

            StopCountSound();

            m_Won.Unload();

            return base.OnExitAsync();
        }

        void IUpdatable.Update()
        {
            if (m_Count != null)
            {
                m_Count.Tick(Time.unscaledDeltaTime);

                GiveCounted();
            }
        }

        // Cancel does nothing, as there is nowhere to go back to.
        protected override bool HandleAction(ulong action) => true;

        // Before the UI shows. The members are as they were until what no page shows is given.
        private void OnLaidOut()
        {
            m_MenuUI.ShowBefore(m_SaveDataService.PreviewPlaythrough(), m_Tally);

            m_Pages = new SpoilsPages(ReadPages(), m_Goods.Length);

            GiveUnshown();

            m_MenuUI.ShowNow(m_SaveDataService.PreviewPlaythrough());

            TurnPage();
        }

        private void OnPressed()
        {
            PlaySound(m_SystemSounds.Confirm);

            if (m_Count != null)
            {
                m_Count.Finish();

                GiveCounted();
            }
            else if (HasAnyToCount(m_Pages.Page))
            {
                StartCount();
            }
            else
            {
                SayThen(GoOn);
            }
        }

        private void GoOn()
        {
            if (!TurnPage())
            {
                m_MenuModule.LeaveShown(MenuOutcomes.SPOILS_TAKEN);
            }
        }

        private bool TurnPage()
        {
            if (!m_Pages.Next())
            {
                return false;
            }

            if (m_MenuUI.GetRows(m_Pages.Page) > 0 && m_Goods.Length > 0)
            {
                PlaySound(m_Config.GoodsSound);
            }

            m_MenuUI.ShowPage(m_Pages.Page, m_Goods, m_Pages.FirstGoods, m_Pages.IsEmpty);

            return true;
        }

        private void StartCount()
        {
            m_Counted = FindCounted(m_Pages.Page);

            uint[] amounts = new uint[m_Counted.Length + 1];

            for (int i = 0; i < m_Counted.Length; i++)
            {
                amounts[i] = m_Tally.GetPointsLeft(m_Counted[i]);
            }

            amounts[m_Counted.Length] = m_MenuUI.ShowsMoney(m_Pages.Page) ? m_Tally.MoneyLeft : 0;

            m_Count = new SpoilsCount(amounts, m_Config.SecondsAPoint, m_Config.LongestCountSeconds);

            PlayCountSoundAsync(m_Count).FireAndForget();
        }

        private void GiveCounted()
        {
            bool given = false;
            bool grew  = false;

            for (int i = 0; i < m_Counted.Length; i++)
            {
                uint points = m_Count.Take(i);

                if (points > 0)
                {
                    given =  true;
                    grew  |= m_Tally.GivePoints(m_Counted[i], points);
                }
            }

            uint money = m_Count.Take(m_Counted.Length);

            if (money > 0)
            {
                given = true;
                m_Tally.GiveMoney(money);
            }

            // The members are read afresh from a copy of the playthrough, so only when something has changed.
            if (given)
            {
                m_MenuUI.ShowNow(m_SaveDataService.PreviewPlaythrough());
            }

            if (grew)
            {
                PlaySound(m_Config.GrewSound);
            }

            if (m_Count.IsOver)
            {
                m_Count = null;

                StopCountSound();
                SayThen(null);
            }
        }

        // One notice after another, each closing into the next.
        private void SayThen(Action said)
        {
            if (m_Tally.TryTakeText(out SpoilsText text))
            {
                ShowNotice(text.Key, text.Record, 0, 0, () => SayThen(said));
            }
            else
            {
                said?.Invoke();
            }
        }

        // A sound may still be loading when its count ends, and then never sounds.
        private async Task PlayCountSoundAsync(SpoilsCount count)
        {
            if (m_Config.CountSound == 0)
            {
                return;
            }

            ISfxReference sound = await m_SfxPlayer.PlayAsync(m_Config.CountSound);

            if (m_Count == count)
            {
                m_CountSound = sound;
            }
            else
            {
                m_SfxPlayer.Stop(sound);
            }
        }

        private void StopCountSound()
        {
            m_Count = null;

            if (m_CountSound != null)
            {
                m_SfxPlayer.Stop(m_CountSound);
                m_CountSound = null;
            }
        }

        private SpoilsPageContents[] ReadPages()
        {
            SpoilsPageContents[] pages = new SpoilsPageContents[m_MenuUI.PageCount];

            for (int i = 0; i < pages.Length; i++)
            {
                int  rows  = m_MenuUI.GetRows(i);
                bool empty = !HasAnyToCount(i) && (rows == 0 || m_Goods.Length == 0);

                pages[i] = new SpoilsPageContents(rows, empty, m_MenuUI.IsSkippedWhenEmpty(i));
            }

            return pages;
        }

        private bool HasAnyToCount(int page)
        {
            return (m_MenuUI.ShowsMoney(page) && m_Tally.MoneyLeft > 0) || FindCounted(page).Length > 0;
        }

        // Which of the battle's points, by their places among them, a page has still to count.
        private int[] FindCounted(int page)
        {
            int[] counted = new int[m_Spoils.Points.Count];
            int   count   = 0;

            for (int i = 0; i < counted.Length; i++)
            {
                if (m_Tally.GetPointsLeft(i) > 0 && m_MenuUI.ShowsPoints(page, m_Spoils.Points[i].Points, m_Spoils.Points[i].Record))
                {
                    counted[count++] = i;
                }
            }

            Array.Resize(ref counted, count);

            return counted;
        }

        private void GiveUnshown()
        {
            for (int i = 0; i < m_Spoils.Points.Count; i++)
            {
                if (m_Tally.GetPointsLeft(i) > 0 && !IsShown(m_Spoils.Points[i]))
                {
                    m_Tally.GivePoints(i, m_Tally.GetPointsLeft(i));
                }
            }

            if (m_Tally.MoneyLeft > 0 && !IsMoneyShown())
            {
                m_Tally.GiveMoney(m_Tally.MoneyLeft);
            }
        }

        private bool IsShown(SpoilsPoints points)
        {
            for (int i = 0; i < m_MenuUI.PageCount; i++)
            {
                if (m_MenuUI.ShowsPoints(i, points.Points, points.Record))
                {
                    return true;
                }
            }

            return false;
        }

        private bool IsMoneyShown()
        {
            for (int i = 0; i < m_MenuUI.PageCount; i++)
            {
                if (m_MenuUI.ShowsMoney(i))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
