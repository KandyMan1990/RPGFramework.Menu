using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RPGFramework.Audio;
using RPGFramework.Core;
using RPGFramework.Core.Audio;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Input;
using RPGFramework.Core.Memory;
using RPGFramework.Core.SaveData;
using RPGFramework.Core.Store;
using RPGFramework.Menu.SharedTypes;

namespace RPGFramework.Menu.SubMenus
{
    /// <summary>
    /// The Item menu: the party's items, opened on the list as if Use had been chosen. Use chooses an item, Rearrange
    /// swaps two slots, and Sort orders the inventory in the game's order. Each entry lists the items of the kinds it
    /// names, every slot for none. The item database is loaded as it opens and let go as it closes.
    /// </summary>
    internal sealed class ItemMenu : Menu<IItemMenuUI>, IItemMenu
    {
        protected override bool m_HidePreviousUIOnSuspend => true;

        private readonly IItemDatabaseLoader m_ItemsLoader;
        private readonly IInventoryStore     m_Inventory;
        private readonly IItemSortOrder      m_SortOrder;
        private readonly ISaveDataService    m_SaveDataService;

        private IItemDatabase m_Items;

        // Use or Rearrange: what choosing a slot does.
        private ulong m_Command;

        // The entry whose list is shown, by its place among the UI's entries; -1 for every slot, the layout having no Use.
        private int m_List;

        // Whether each slot is listed.
        private bool[] m_Listed;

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
                        ISaveDataService    saveDataService) : base(itemMenuUI,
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
            m_Items           = null;
            m_Command         = ItemMenuCommands.Use;
            m_List            = -1;
            m_Listed          = Array.Empty<bool>();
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

        // Choosing Use or Rearrange lists what its entry names, and with nothing listed the cursor stays on it. Sort lists
        // what Use names, the cursor going back to Use.
        protected override void OnCommand(ulong command, int entry)
        {
            ClearMark();

            if (command == ItemMenuCommands.Sort)
            {
                PlaySound(m_SystemSounds.Confirm);

                int use = EntryOf(ItemMenuCommands.Use);

                m_Inventory.Sort(m_Items, m_SortOrder);
                ShowList(use);

                m_Command  = ItemMenuCommands.Use;
                m_ListSlot = FirstListed();

                if (use >= 0)
                {
                    m_MenuUI.FocusEntry(use);
                }

                return;
            }

            ShowList(entry);

            int slot = m_ListSlot >= 0 && m_Listed[m_ListSlot] ? m_ListSlot : FirstListed();

            if (slot < 0)
            {
                PlaySound(m_SystemSounds.Error);
                return;
            }

            PlaySound(m_SystemSounds.Confirm);

            m_Command  = command;
            m_ListSlot = slot;
            m_MenuUI.FocusSlot(slot);
        }

        // It opens on the list as if Use had been chosen: what the first entry naming it lists, on the first slot.
        private void OnEntriesFound()
        {
            ShowList(EntryOf(ItemMenuCommands.Use));

            m_Command  = ItemMenuCommands.Use;
            m_ListSlot = FirstListed();
        }

        // Using an item is item 241's, so for now every one is refused. Rearranging marks a slot, then swaps it with the
        // next chosen, unless the two hold the same: the marked slot itself, or two empty ones.
        private void OnSlotChosen(int slot)
        {
            if (m_Command != ItemMenuCommands.Rearrange)
            {
                PlaySound(m_SystemSounds.Error);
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

        private void ClearMark()
        {
            if (m_Marked < 0)
            {
                return;
            }

            m_MenuUI.SetSlotMarked(m_Marked, false);
            m_Marked = -1;
        }

        // Lists the slots holding what an entry names, every slot for none.
        private void ShowList(int entry)
        {
            int           slots = m_Inventory.SlotCount;
            ItemListKinds kinds = entry >= 0 ? m_MenuUI.Lists[entry] : default;

            if (m_Listed.Length != slots)
            {
                m_Listed = new bool[slots];
            }

            for (int i = 0; i < slots; i++)
            {
                m_Listed[i] = entry < 0 || kinds.Lists(m_Inventory.GetSlotItem(i), m_Items);
            }

            m_List = entry;
            m_MenuUI.ShowSlots(m_Listed);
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
