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
    /// swaps two slots, and Sort orders the inventory in the game's order. The item database is loaded as it opens and
    /// let go as it closes.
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

        // The slot rearranging moves, marked; -1 for none.
        private int m_Marked;

        // The slot the cursor goes back to as Use or Rearrange is chosen.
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
            m_Marked          = -1;
            m_ListSlot        = 0;

            m_MenuUI.OnSlotChosen += OnSlotChosen;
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
            else if (slot >= 0 && FocusCommand(m_Command))
            {
                m_ListSlot = slot;
            }
            else
            {
                m_MenuModule.PopMenu().FireAndForget();
            }

            return true;
        }

        protected override void OnCommand(ulong command)
        {
            PlaySound(m_SystemSounds.Confirm);
            ClearMark();

            if (command == ItemMenuCommands.Sort)
            {
                m_Inventory.Sort(m_Items, m_SortOrder);
                m_MenuUI.ShowSlots();

                m_Command  = ItemMenuCommands.Use;
                m_ListSlot = 0;

                FocusCommand(ItemMenuCommands.Use);
                return;
            }

            m_Command = command;
            m_MenuUI.FocusSlot(m_ListSlot);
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
            m_MenuUI.ShowSlots();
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

        // False where the layout has no entry for the command.
        private bool FocusCommand(ulong command)
        {
            IReadOnlyList<MenuChoice> entries = m_MenuUI.Entries;

            for (int i = 0; i < entries.Count; i++)
            {
                if (entries[i].Command == command)
                {
                    m_MenuUI.FocusEntry(i);
                    return true;
                }
            }

            return false;
        }
    }
}
