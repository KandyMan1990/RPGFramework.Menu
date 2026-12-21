using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RPGFramework.Audio;
using RPGFramework.Core;
using RPGFramework.Core.Audio;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Equipment;
using RPGFramework.Core.Input;
using RPGFramework.Core.Memory;
using RPGFramework.Core.SaveData;
using RPGFramework.Core.Shops;
using RPGFramework.Core.Store;
using RPGFramework.Hashing;
using RPGFramework.Menu.SharedTypes;
using RPGFramework.Menu.SharedTypes.Stores;
using RPGFramework.Menu.UI;
using Unity.Mathematics;

namespace RPGFramework.Menu.SubMenus
{
    /// <summary>
    /// The Shop menu: the shop its argument names, opened on its commands with what it sells listed. Buy lists its wares
    /// and Sell everything the party carries, each keeping its own cursor while the shop is open. A row asks how many, or,
    /// for goods bought for a member, whom for, and trades them by the shop's rules. A piece of equipment the cursor is on
    /// in Buy is tried on each member shown. The shop database is read as it opens, as are the goods the shop sells or the
    /// party carries, let go as it closes.
    /// </summary>
    internal sealed partial class ShopMenu : Menu<IShopMenuUI>, IShopMenu
    {
        protected override bool m_HidePreviousUIOnSuspend => true;

        private const int NO_MEMBER = -1;

        private readonly IShopDatabaseLoader      m_ShopsLoader;
        private readonly IShopService             m_Shops;
        private readonly IMenuArgsStore           m_ArgsStore;
        private readonly IMoneyStore              m_Money;
        private readonly ISaveDataService         m_SaveDataService;
        private readonly IEquipmentDatabaseLoader m_EquipmentLoader;
        private readonly IEquipService            m_EquipService;
        private readonly IEquipmentStore          m_Worn;

        // The hash of Buy's name, whose list the menu opens with.
        private readonly ulong m_Buy;

        private IShopDatabase  m_Database;
        private ShopDefinition m_Shop;

        // The kinds of goods read as the shop opened, for it to let go of.
        private IGoodsProvider[] m_Loaded;

        // What a piece is tried on by; null in a shop selling none, which reads no equipment database for it.
        private IEquipmentDatabase m_Equipment;
        private PieceFitting       m_Fitting;

        // What is listed, whether it is what the party sells, and the entry it was listed by; -1 for none, the layout having
        // no Buy.
        private IReadOnlyList<ShopRow> m_Rows;
        private bool                   m_Selling;
        private int                    m_ListEntry;

        // The row the cursor was last on in each list.
        private int m_BuyingRow;
        private int m_SellingRow;

        // The row chosen and, once how many is asked, the member it is for and how many; -1 and null for none.
        private int          m_Chosen;
        private int          m_For;
        private ShopQuantity m_HowMany;

        // Whether a member is being chosen for the row chosen: the choice ending by itself is Cancel, which the base takes.
        private bool m_AskingWhom;

        // What has just been said, a refusal or the thanks for a trade, until the cursor moves; null for nothing.
        private ShopMoment? m_Said;

        public ShopMenu(IShopMenuUI              shopMenuUI,
                        IInputRouter             inputRouter,
                        IMenuModule              menuModule,
                        ISfxPlayer               sfxPlayer,
                        ISystemSoundConfig       systemSounds,
                        IVariableMap             variableMap,
                        IMemoryService           memoryService,
                        IChosenMemberStore       chosenMember,
                        IShopDatabaseLoader      shopsLoader,
                        IShopService             shops,
                        IMenuArgsStore           argsStore,
                        IMoneyStore              money,
                        ISaveDataService         saveDataService,
                        IEquipmentDatabaseLoader equipmentLoader,
                        IEquipService            equipService,
                        IEquipmentStore          worn) : base(shopMenuUI,
                                                              inputRouter,
                                                              menuModule,
                                                              sfxPlayer,
                                                              systemSounds,
                                                              variableMap,
                                                              memoryService,
                                                              chosenMember)
        {
            m_ShopsLoader     = shopsLoader;
            m_Shops           = shops;
            m_ArgsStore       = argsStore;
            m_Money           = money;
            m_SaveDataService = saveDataService;
            m_EquipmentLoader = equipmentLoader;
            m_EquipService    = equipService;
            m_Worn            = worn;
            m_Buy             = Fnv1a64.Hash(nameof(IShopMenu.Buy));
            m_Database        = null;
            m_Shop            = null;
            m_Loaded          = Array.Empty<IGoodsProvider>();
            m_Equipment       = null;
            m_Fitting         = null;
            m_Rows            = Array.Empty<ShopRow>();
            m_Selling         = false;
            m_ListEntry       = -1;
            m_BuyingRow       = 0;
            m_SellingRow      = 0;
            m_Chosen          = -1;
            m_For             = NO_MEMBER;
            m_HowMany         = null;
            m_AskingWhom      = false;
            m_Said            = null;

            m_MenuUI.OnEntriesFound    += OnEntriesFound;
            m_MenuUI.OnCursorMoved     += OnMoved;
            m_MenuUI.OnFocusChanged    += OnFocusChanged;
            m_MenuUI.OnRowChosen       += OnRowChosen;
            m_MenuUI.OnQuantityStepped += OnQuantityStepped;
            m_MenuUI.OnQuantityChosen  += OnQuantityChosen;
        }

        // Before the UI enters, which loads the sheets the goods are in with its layout's and makes a row for each of the
        // longest list's.
        protected override async Task OnEnterAsync(Dictionary<string, object> args)
        {
            ulong shop = m_ArgsStore.Args.Argument;

            m_Database = await m_ShopsLoader.LoadAsync();
            m_Database.TryGetDefinition(shop, out m_Shop);

#if UNITY_EDITOR
            if (m_Shop == null)
            {
                throw new InvalidOperationException($"The Shop menu was opened on {shop:X16}, which no shop of the game's shop database has for its name's hash: whatever opens it sets the shop in IMenuArgsStore first, a field's OPEN_MENU or a menu before it pushes the Shop menu");
            }
#endif

            await LoadGoods();
            await LoadFitting();

            m_MenuUI.SetShop(m_Shop.NameKey, SheetNames(), LongestList());

            await base.OnEnterAsync(args);
        }

        // After the UI has gone, as its rows show the goods' icons.
        protected override Task OnExitAsync()
        {
            for (int i = 0; i < m_Loaded.Length; i++)
            {
                m_Loaded[i].Unload();
            }

            m_Equipment?.Dispose();

            m_Loaded    = Array.Empty<IGoodsProvider>();
            m_Equipment = null;
            m_Fitting   = null;

            return base.OnExitAsync();
        }

        protected override bool HandleAction(ulong action)
        {
            if (action == CoreActions.Cancel)
            {
                Back();
            }

            return true;
        }

        void IShopMenu.Buy(int entry)
        {
            Open(false, entry);
        }

        void IShopMenu.Sell(int entry)
        {
            Open(true, entry);
        }

        void IShopMenu.Leave()
        {
            PlaySound(m_SystemSounds.Confirm);
            m_MenuModule.PopMenu().FireAndForget();
        }

        // Before the UI shows: its wares are listed as if Buy had been chosen, the cursor on the commands. The party is
        // shown first, as who it shows is who goods can be bought for.
        private void OnEntriesFound()
        {
            m_ListEntry = FindBuy();

            m_MenuUI.ShowParty(m_SaveDataService.PreviewPlaythrough());
            m_MenuUI.ShowMoney(m_Money.Money);

            ShowList();
            Say();
        }

        private void OnMoved()
        {
            m_Said = null;
        }

        // The party shows who could have the goods the cursor is on, and what a piece would change, and goes on doing so
        // while one of them, or how many, is chosen.
        private void OnFocusChanged()
        {
            if (m_AskingWhom && !ChoosingMembers)
            {
                m_AskingWhom = false;
                m_Said       = null;
            }

            if (!ChoosingMembers && m_HowMany == null)
            {
                int row = m_MenuUI.FocusedRow;

                if (row >= 0)
                {
                    KeepCursor(row);
                }

                bool buying = row >= 0 && !m_Selling;

                m_MenuUI.ShowCannotHave(buying ? CannotHave(m_Rows[row]) : Array.Empty<int>());
                m_MenuUI.ShowTrials(buying ? TryOn(m_Rows[row]) : Array.Empty<SavePreview>());
            }

            Say();
        }

        // Goods bought for a member ask whom for, the cursor on the first who can have one; any others, how many.
        private void OnRowChosen(int row)
        {
            if (ChoosingMembers || m_HowMany != null)
            {
                return;
            }

            ShopRow chosen = m_Rows[row];

            if (!chosen.Offered)
            {
                Refuse(m_Selling ? ShopMoment.NotTaken : WhyNotBought(chosen));
                return;
            }

            m_Chosen = row;

            PlaySound(m_SystemSounds.Confirm);

            if (!m_Selling && IsForMember(chosen))
            {
                m_AskingWhom = true;
                m_Said       = null;
                ChooseMembers(false, FirstWhoCanHave(chosen));
            }
            else
            {
                AskHowMany(NO_MEMBER);
            }
        }

        protected override void OnMembersChosen(int[] records)
        {
            ShopRow chosen = m_Rows[m_Chosen];
            int     member = records[0];

            if (m_Shops.GetMostToBuy(m_Shop.Shop, chosen.Goods, member) < 1)
            {
                Refuse(HasRoom(chosen, member) ? ShopMoment.NotEnoughMoney : ShopMoment.NoUse);
                return;
            }

            if (chosen.Provider.Purchase == GoodsPurchase.MemberThenHowMany)
            {
                PlaySound(m_SystemSounds.Confirm);
                StopAskingWhom();
                AskHowMany(member);
                return;
            }

            if (!Trade(member, 1))
            {
                return;
            }

            // It stays open while another of them could have one too and the party can pay for it.
            if (m_Rows[m_Chosen].Offered)
            {
                m_MenuUI.ShowCannotHave(CannotHave(m_Rows[m_Chosen]));
                return;
            }

            StopAskingWhom();
        }

        private void StopAskingWhom()
        {
            m_AskingWhom = false;
            EndMemberChoice();
        }

        private void AskHowMany(int member)
        {
            ShopRow chosen = m_Rows[m_Chosen];
            int     most   = m_Selling
                ? m_Shops.GetMostToSell(m_Shop.Shop, chosen.Goods)
                : m_Shops.GetMostToBuy(m_Shop.Shop, chosen.Goods, member);

            m_For     = member;
            m_HowMany = new ShopQuantity(most);
            m_Said    = null;

            m_MenuUI.AskHowMany(m_Chosen, m_HowMany.Count, Total);
        }

        private void OnQuantityStepped(int by)
        {
            if (m_HowMany.Step(by))
            {
                PlaySound(m_SystemSounds.Cursor);
                m_MenuUI.ShowHowMany(m_HowMany.Count, Total);
            }
        }

        private void OnQuantityChosen()
        {
            if (!Trade(m_For, m_HowMany.Count))
            {
                return;
            }

            CloseHowMany();
        }

        // The cursor goes back to the row, or the last one where the row has gone, or the command where they all have.
        private void CloseHowMany()
        {
            m_HowMany = null;
            m_MenuUI.CloseHowMany();

            if (m_Rows.Count > 0)
            {
                m_MenuUI.FocusRow(math.min(m_Chosen, m_Rows.Count - 1));
            }
            else if (m_ListEntry >= 0)
            {
                m_MenuUI.FocusEntry(m_ListEntry);
            }
        }

        // Buys or sells so many of the row chosen, and shows the list, the party and its money as they are then. Whether it
        // did: a game's own rules may refuse what its most allowed.
        private bool Trade(int member, int count)
        {
            IGoodsDefinition goods = m_Rows[m_Chosen].Goods;
            bool traded = m_Selling
                ? m_Shops.Sell(m_Shop.Shop, goods, count)
                : m_Shops.Buy(m_Shop.Shop, goods, member, count);

            if (!traded)
            {
                PlaySound(m_SystemSounds.Error);
                return false;
            }

            PlaySound(m_Database.TradeSound != 0 ? m_Database.TradeSound : m_SystemSounds.Confirm);

            m_MenuUI.ShowParty(m_SaveDataService.PreviewPlaythrough());
            m_MenuUI.ShowMoney(m_Money.Money);

            ShowList();

            m_Said = ShopMoment.Traded;
            Say();

            return true;
        }

        // Nothing to list keeps the cursor on the command.
        private void Open(bool selling, int entry)
        {
            m_Selling   = selling;
            m_ListEntry = entry;

            ShowList();

            if (m_Rows.Count == 0)
            {
                if (selling)
                {
                    Refuse(ShopMoment.NothingToSell);
                }
                else
                {
                    PlaySound(m_SystemSounds.Error);
                }

                return;
            }

            PlaySound(m_SystemSounds.Confirm);

            m_Said = null;
            m_MenuUI.FocusRow(math.min(selling ? m_SellingRow : m_BuyingRow, m_Rows.Count - 1));
        }

        // How many goes back to its row, a row to the command its list came from, and a command out of the shop.
        private void Back()
        {
            PlaySound(m_SystemSounds.Cancel);

            m_Said = null;

            if (m_HowMany != null)
            {
                CloseHowMany();
            }
            else if (m_MenuUI.FocusedRow >= 0 && m_ListEntry >= 0)
            {
                m_MenuUI.FocusEntry(m_ListEntry);
            }
            else
            {
                m_MenuModule.PopMenu().FireAndForget();
            }
        }

        private void Refuse(ShopMoment why)
        {
            PlaySound(m_SystemSounds.Error);

            m_Said = why;
            Say();
        }

        // What was just said, or else what the cursor is on.
        private void Say()
        {
            m_MenuUI.ShowLine(m_Said ?? Moment);
        }

        private ShopMoment Moment
        {
            get
            {
                if (m_HowMany != null)
                {
                    return m_Selling ? ShopMoment.SellingHowMany : ShopMoment.BuyingHowMany;
                }

                if (ChoosingMembers)
                {
                    return ShopMoment.ChoosingMember;
                }

                if (m_MenuUI.FocusedRow < 0)
                {
                    return ShopMoment.Welcome;
                }

                return m_Selling ? ShopMoment.Selling : ShopMoment.Buying;
            }
        }

        private long Total => (long)m_Rows[m_Chosen].Price * m_HowMany.Count;

        // What the shop sells now, or the party carries now.
        private void ShowList()
        {
            ShopList list = new ShopList(m_Shops, m_VariableMap, m_MemoryService, m_Shop.Shop, m_MenuUI.GetShownRecords());

            if (m_Selling)
            {
                list.AddCarried();
            }
            else
            {
                for (int i = 0; i < m_Shop.Wares.Count; i++)
                {
                    ShopWare ware = m_Shop.Wares[i];

                    list.AddWare(ware.Source, ware.Goods, ware.ShownWhen);
                }
            }

            m_Rows = list.Rows;
            m_MenuUI.ShowRows(m_Rows);
        }

        private void KeepCursor(int row)
        {
            if (m_Selling)
            {
                m_SellingRow = row;
            }
            else
            {
                m_BuyingRow = row;
            }
        }

        private static bool IsWorn(ShopRow row) => row.Goods.Source == GoodsSources.Equipment;

        private static bool IsForMember(ShopRow row) => row.Provider.Purchase != GoodsPurchase.HowMany;

        private static bool HasRoom(ShopRow row, int member) => row.Provider.GetRoom(row.Goods.Name, member) > 0;

        // No room is said before no money, as more money would not help.
        private ShopMoment WhyNotBought(ShopRow row)
        {
            bool forMember = IsForMember(row);
            bool room      = forMember ? CannotHave(row).Length < m_MenuUI.GetShownRecords().Length : HasRoom(row, NO_MEMBER);

            if (room)
            {
                return ShopMoment.NotEnoughMoney;
            }

            return forMember ? ShopMoment.NoUse : ShopMoment.NoRoom;
        }

        // The members shown who cannot wear a piece, or with no room for goods bought for one of them; nobody for any others.
        private int[] CannotHave(ShopRow row)
        {
            bool worn = IsWorn(row);

            if (!worn && !IsForMember(row))
            {
                return Array.Empty<int>();
            }

            int[] members = m_MenuUI.GetShownRecords();
            int   count   = 0;

            for (int i = 0; i < members.Length; i++)
            {
                bool can = worn ? m_Fitting.FindSlot(members[i], row.Goods.Name) != PieceFitting.NO_SLOT : HasRoom(row, members[i]);

                if (!can)
                {
                    members[count++] = members[i];
                }
            }

            Array.Resize(ref members, count);

            return members;
        }

        // Each member shown as a piece would leave them, null for one who cannot wear it; none for other goods, or where the
        // layout shows no change.
        private SavePreview[] TryOn(ShopRow row)
        {
            if (!IsWorn(row) || !m_MenuUI.ShowsChanges)
            {
                return Array.Empty<SavePreview>();
            }

            int[]         members = m_MenuUI.GetShownRecords();
            SavePreview[] trials  = new SavePreview[members.Length];

            for (int i = 0; i < members.Length; i++)
            {
                trials[i] = m_Fitting.Try(members[i], row.Goods.Name);
            }

            return trials;
        }

        // The first member shown who has room for one; -1 for none, the cursor then starting on the first.
        private int FirstWhoCanHave(ShopRow row)
        {
            int[] members = m_MenuUI.GetShownRecords();

            for (int i = 0; i < members.Length; i++)
            {
                if (HasRoom(row, members[i]))
                {
                    return members[i];
                }
            }

            return NO_MEMBER;
        }

        // Only the kinds of goods the shop sells or the party carries: whatever it carries later was bought here, of a kind
        // the shop sells.
        private async Task LoadGoods()
        {
            IReadOnlyList<IGoodsProvider> providers = m_Shops.Providers;
            IGoodsProvider[]              needed    = new IGoodsProvider[providers.Count];
            int                           count     = 0;

            for (int i = 0; i < providers.Count; i++)
            {
                if (Sells(providers[i].Source) || providers[i].GetCarried().Length > 0)
                {
                    needed[count++] = providers[i];
                }
            }

            Array.Resize(ref needed, count);

            for (int i = 0; i < needed.Length; i++)
            {
                await needed[i].LoadAsync();
            }

            m_Loaded = needed;
        }

        // A database of its own, as the one the pieces' provider reads is the provider's.
        private async Task LoadFitting()
        {
            if (!Sells(GoodsSources.Equipment))
            {
                return;
            }

            m_Equipment = await m_EquipmentLoader.LoadAsync();
            m_Fitting   = new PieceFitting(m_EquipService, m_Worn, m_Equipment);
        }

        private bool Sells(ulong source)
        {
            for (int i = 0; i < m_Shop.Wares.Count; i++)
            {
                if (m_Shop.Wares[i].Source == source)
                {
                    return true;
                }
            }

            return false;
        }

        // Each sheet the goods' text is in, once.
        private string[] SheetNames()
        {
            List<string> names = new List<string>();

            for (int i = 0; i < m_Loaded.Length; i++)
            {
                string[] sheetNames = m_Loaded[i].SheetNames;

                for (int j = 0; j < sheetNames.Length; j++)
                {
                    if (!names.Contains(sheetNames[j]))
                    {
                        names.Add(sheetNames[j]);
                    }
                }
            }

            return names.ToArray();
        }

        private int LongestList()
        {
            int carried = 0;

            for (int i = 0; i < m_Loaded.Length; i++)
            {
                carried += m_Loaded[i].GetCarried().Length;
            }

            return math.max(m_Shop.Wares.Count, carried);
        }

        private int FindBuy()
        {
            IReadOnlyList<MenuChoice> entries = m_MenuUI.Entries;

            for (int i = 0; i < entries.Count; i++)
            {
                if (entries[i].Command == m_Buy)
                {
                    return i;
                }
            }

            return -1;
        }
    }
}
