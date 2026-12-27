using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RPGFramework.Audio;
using RPGFramework.Core;
using RPGFramework.Core.Audio;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Input;
using RPGFramework.Core.Items;
using RPGFramework.Core.Memory;
using RPGFramework.Core.SaveData;
using RPGFramework.Core.Store;
using RPGFramework.Hashing;
using RPGFramework.Menu.SharedTypes;

namespace RPGFramework.Menu.SubMenus
{
    /// <summary>
    /// The Item menu: the party's items, opened on the list as if Use had been chosen. Use uses an item, on whom it
    /// targets, Rearrange swaps two slots, and Sort orders the inventory in the game's order. Each entry lists the items
    /// of the kinds it names, every slot for none. The item database is loaded as it opens and let go as it closes.
    /// </summary>
    internal sealed partial class ItemMenu : Menu<IItemMenuUI>, IItemMenu
    {
        protected override bool m_HidePreviousUIOnSuspend => true;

        private readonly IItemDatabaseLoader m_ItemsLoader;
        private readonly IInventoryStore     m_Inventory;
        private readonly IItemSortOrder      m_SortOrder;
        private readonly ISaveDataService    m_SaveDataService;
        private readonly IItemUseService     m_UseService;

        private IItemDatabase m_Items;

        // The hash of Use's name, which the menu opens as if chosen.
        private readonly ulong m_Use;

        // Whether choosing a slot rearranges rather than uses.
        private bool m_Rearranging;

        // The entry whose list is shown, by its place among the UI's entries; -1 for every slot, the layout having no Use.
        private int m_List;

        // Whether each slot is listed, and whether the menu can use its item now.
        private bool[] m_Listed;
        private bool[] m_Usable;

        // The item a member is being chosen for, and its slot; null and -1 for none.
        private ItemDefinition m_Using;
        private int            m_UsingSlot;

        // The slot rearranging moves, marked; -1 for none.
        private int m_Marked;

        // The slot the cursor goes back to as Use or Rearrange is chosen, while it is listed.
        private int m_ListSlot;

        public ItemMenu(IItemMenuUI         itemMenuUI,
                        IInputRouter        inputRouter,
                        IMenuModule         menuModule,
                        ISfxPlayer          sfxPlayer,
                        ISystemSoundConfig  systemSounds,
                        IVariableMap        variableMap,
                        IMemoryService      memoryService,
                        IChosenMemberStore  chosenMember,
                        IItemDatabaseLoader itemsLoader,
                        IInventoryStore     inventory,
                        IItemSortOrder      sortOrder,
                        ISaveDataService    saveDataService,
                        IItemUseService     useService) : base(itemMenuUI,
                                                                    inputRouter,
                                                                    menuModule,
                                                                    sfxPlayer,
                                                                    systemSounds,
                                                                    variableMap,
                                                                    memoryService,
                                                                    chosenMember)
        {
            m_ItemsLoader     = itemsLoader;
            m_Inventory       = inventory;
            m_SortOrder       = sortOrder;
            m_SaveDataService = saveDataService;
            m_UseService      = useService;
            m_Items           = null;
            m_Use             = Fnv1a64.Hash(nameof(IItemMenu.Use));
            m_Rearranging     = false;
            m_List            = -1;
            m_Listed          = Array.Empty<bool>();
            m_Usable          = Array.Empty<bool>();
            m_Using           = null;
            m_UsingSlot       = -1;
            m_Marked          = -1;
            m_ListSlot        = -1;

            m_MenuUI.OnEntriesFound += OnEntriesFound;
            m_MenuUI.OnSlotChosen   += OnSlotChosen;
        }

        // Before the UI enters, which loads the sheets the database names with its layout's.
        protected override async Task OnEnterAsync(Dictionary<string, object> args)
        {
            m_Items = await m_ItemsLoader.LoadAsync();

            m_MenuUI.SetItems(m_Inventory, m_Items);

            await base.OnEnterAsync(args);
        }

        protected override Task OnEnterComplete()
        {
            m_MenuUI.ShowParty(m_SaveDataService.PreviewPlaythrough());

            return base.OnEnterComplete();
        }

        // After the UI has gone, as its rows show the database's icons.
        protected override Task OnExitAsync()
        {
            m_Items.Dispose();
            m_Items = null;

            return base.OnExitAsync();
        }

        // A mark is cleared first; on the list, the cursor goes back to its command; on the commands, the menu closes.
        protected override bool HandleAction(ulong action)
        {
            if (action != CoreActions.Cancel)
            {
                return true;
            }

            PlaySound(m_SystemSounds.Cancel);

            int slot = m_MenuUI.FocusedSlot;

            if (m_Marked >= 0)
            {
                ClearMark();
            }
            else if (slot >= 0 && m_List >= 0)
            {
                m_ListSlot = slot;
                m_MenuUI.FocusEntry(m_List);
            }
            else
            {
                m_MenuModule.PopMenu().FireAndForget();
            }

            return true;
        }

        void IItemMenu.Use(int entry)
        {
            ChooseList(entry, false);
        }

        void IItemMenu.Rearrange(int entry)
        {
            ChooseList(entry, true);
        }

        // Sort lists what Use names, the cursor going back to Use.
        void IItemMenu.Sort()
        {
            ClearMark();
            PlaySound(m_SystemSounds.Confirm);

            int use = EntryOf(m_Use);

            m_Inventory.Sort(m_Items, m_SortOrder);
            ShowList(use);

            m_Rearranging = false;
            m_ListSlot    = FirstListed();

            if (use >= 0)
            {
                m_MenuUI.FocusEntry(use);
            }
        }

        // Choosing Use or Rearrange lists what its entry names, and with nothing listed the cursor stays on it.
        private void ChooseList(int entry, bool rearranging)
        {
            ClearMark();
            ShowList(entry);

            int slot = m_ListSlot >= 0 && m_Listed[m_ListSlot] ? m_ListSlot : FirstListed();

            if (slot < 0)
            {
                PlaySound(m_SystemSounds.Error);
                return;
            }

            PlaySound(m_SystemSounds.Confirm);

            m_Rearranging = rearranging;
            m_ListSlot    = slot;
            m_MenuUI.FocusSlot(slot);
        }

        // It opens on the list as if Use had been chosen: what the first entry naming it lists, on the first slot.
        private void OnEntriesFound()
        {
            ShowList(EntryOf(m_Use));

            m_Rearranging = false;
            m_ListSlot    = FirstListed();
        }

        // Rearranging marks a slot, then swaps it with the next chosen, unless the two hold the same: the marked slot
        // itself, or two empty ones.
        private void OnSlotChosen(int slot)
        {
            if (ChoosingMembers)
            {
                return;
            }

            if (!m_Rearranging)
            {
                ChooseItem(slot);
                return;
            }

            if (m_Marked < 0)
            {
                PlaySound(m_SystemSounds.Confirm);

                m_Marked = slot;
                m_MenuUI.SetSlotMarked(slot, true);
                return;
            }

            if (m_Inventory.GetSlotItem(slot) == m_Inventory.GetSlotItem(m_Marked))
            {
                PlaySound(m_SystemSounds.Error);
                return;
            }

            PlaySound(m_SystemSounds.Confirm);

            m_Inventory.SwapSlots(m_Marked, slot);

            ClearMark();
            ShowList(m_List);
        }

        // An empty slot, or an item the menu cannot use now, is refused, the item saying why where it has the words; an item
        // with no target is used at once; any other opens the choice of whom, on the first member it would change where it
        // finds its target.
        private void ChooseItem(int slot)
        {
            if (!m_Items.TryGetDefinition(m_Inventory.GetSlotItem(slot), out ItemDefinition item))
            {
                PlaySound(m_SystemSounds.Error);
                return;
            }

            if (!m_Usable[slot])
            {
                PlaySound(m_SystemSounds.Error);
                ShowNotice(item.RefusedTextKey, -1, item.FirstArgument, item.SecondArgument, null);
                return;
            }

            if (item.Target == ItemTarget.None)
            {
                Use(item, slot, Array.Empty<int>());
                return;
            }

            if (!m_MenuUI.ShowsAMember)
            {
                PlaySound(m_SystemSounds.Error);
                return;
            }

            PlaySound(m_SystemSounds.Confirm);

            m_Using     = item;
            m_UsingSlot = slot;

            ChooseMembers(item.Target == ItemTarget.All, item.FindsTarget ? FirstChanged(item) : -1);
        }

        protected override void OnMembersChosen(int[] records)
        {
            Use(m_Using, m_UsingSlot, records);
        }

        // Changing no one is refused, the cursor staying where it is. Otherwise one is taken and its effect's sound plays;
        // an outcome leaves the menu, and else the list and the party show what changed, the cursor staying on the member
        // while any of the item is left, or going back to the list. Either way the item says what came of it, where it has
        // the words.
        private void Use(ItemDefinition item, int slot, int[] records)
        {
            ItemUseResult result = m_UseService.Use(item, records);
            int           usedOn = item.Target == ItemTarget.One ? records[0] : -1;

            if (!result.Used)
            {
                PlaySound(m_SystemSounds.Error);
                ShowNotice(item.NoEffectTextKey, usedOn, result.FirstAmount, result.SecondAmount, null);
                return;
            }

            ulong sound = m_Items.GetEffectSound(item.Effect);

            PlaySound(sound != 0 ? sound : m_SystemSounds.Confirm);

            if (result.Outcome != 0)
            {
                m_MenuModule.LeaveUncovered(result.Outcome).FireAndForget();
                return;
            }

            ShowList(m_List);
            m_MenuUI.ShowParty(m_SaveDataService.PreviewPlaythrough());

            if (item.Target == ItemTarget.None || m_Inventory.GetItemCount(item.Item) == 0)
            {
                EndMemberChoice();
                FocusList(slot);
            }

            ShowNotice(item.UsedTextKey, usedOn, result.FirstAmount, result.SecondAmount, null);
        }

        // The first member shown whom the item would change; -1 for none, the cursor then starting on the first.
        private int FirstChanged(ItemDefinition item)
        {
            int[] records = m_MenuUI.GetShownRecords();

            for (int i = 0; i < records.Length; i++)
            {
                if (m_UseService.Changes(item, records[i]))
                {
                    return records[i];
                }
            }

            return -1;
        }

        // After a use: the slot's row while it is still listed, else the first listed, else the entry whose list it is.
        private void FocusList(int slot)
        {
            int focus = m_Listed[slot] ? slot : FirstListed();

            if (focus >= 0)
            {
                m_MenuUI.FocusSlot(focus);
            }
            else if (m_List >= 0)
            {
                m_MenuUI.FocusEntry(m_List);
            }
        }

        private void ClearMark()
        {
            if (m_Marked < 0)
            {
                return;
            }

            m_MenuUI.SetSlotMarked(m_Marked, false);
            m_Marked = -1;
        }

        // Lists the slots holding what an entry names, every slot for none, greying what the menu cannot use now.
        private void ShowList(int entry)
        {
            int           slots = m_Inventory.SlotCount;
            ItemListKinds kinds = entry >= 0 ? m_MenuUI.Lists[entry] : default;

            if (m_Listed.Length != slots)
            {
                m_Listed = new bool[slots];
                m_Usable = new bool[slots];
            }

            for (int i = 0; i < slots; i++)
            {
                ulong item = m_Inventory.GetSlotItem(i);

                m_Listed[i] = entry < 0 || kinds.Lists(item, m_Items);
                m_Usable[i] = m_Items.TryGetDefinition(item, out ItemDefinition definition) && m_UseService.CanUseInMenu(definition);
            }

            m_List = entry;
            m_MenuUI.ShowSlots(m_Listed, m_Usable);
        }

        private int FirstListed() => Array.IndexOf(m_Listed, true);

        // The first entry naming the command; -1 where the layout has none.
        private int EntryOf(ulong command)
        {
            IReadOnlyList<MenuChoice> entries = m_MenuUI.Entries;

            for (int i = 0; i < entries.Count; i++)
            {
                if (entries[i].Command == command)
                {
                    return i;
                }
            }

            return -1;
        }
    }
}
