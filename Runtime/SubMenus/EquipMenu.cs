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
using RPGFramework.Core.Store;
using RPGFramework.Menu.SharedTypes;

namespace RPGFramework.Menu.SubMenus
{
    /// <summary>
    /// The Equip menu: what a party member wears, a row a slot, opened on the member the party menu's entry chose and
    /// moving to the previous or next member, and of the reserve after it where the layout includes it. The list holds
    /// what the member could wear in the slot the cursor is on; choosing the slot takes the cursor into it, each piece
    /// tried on the member as the cursor lands on it, and choosing a piece puts it on. Delete empties a slot, and Remove
    /// All and Optimise are commands where the layout offers them. The equipment database is loaded as it opens and let go
    /// as it closes.
    /// </summary>
    internal sealed partial class EquipMenu : Menu<IEquipMenuUI>, IEquipMenu
    {
        protected override bool m_HidePreviousUIOnSuspend => true;

        private readonly IEquipmentDatabaseLoader m_EquipmentLoader;
        private readonly IEquipmentStore          m_Worn;
        private readonly IEquipmentInventoryStore m_Carried;
        private readonly IEquipService            m_EquipService;
        private readonly IEquipmentOptimiser      m_Optimiser;
        private readonly IPartyStore              m_PartyStore;
        private readonly ISaveDataService         m_SaveDataService;

        private IEquipmentDatabase m_Equipment;
        private MemberOrder        m_Order;

        // The member shown, by their place in the order.
        private int m_Member;

        // The slot whose list is shown, by its place in the database.
        private int m_Slot;

        // Whether each slot of the equipment inventory is listed: a piece the member could put on in the slot now.
        private bool[] m_Listed;

        // Whether a piece is tried on the member, and whether Remove All's question is open.
        private bool m_Trying;
        private bool m_Asking;

        public EquipMenu(IEquipMenuUI             equipMenuUI,
                         IInputRouter             inputRouter,
                         IMenuModule              menuModule,
                         ISfxPlayer               sfxPlayer,
                         ISystemSoundConfig       systemSounds,
                         IVariableMap             variableMap,
                         IMemoryService           memoryService,
                         IChosenMemberStore       chosenMember,
                         IEquipmentDatabaseLoader equipmentLoader,
                         IEquipmentStore          worn,
                         IEquipmentInventoryStore carried,
                         IEquipService            equipService,
                         IEquipmentOptimiser      optimiser,
                         IPartyStore              partyStore,
                         ISaveDataService         saveDataService) : base(equipMenuUI,
                                                                          inputRouter,
                                                                          menuModule,
                                                                          sfxPlayer,
                                                                          systemSounds,
                                                                          variableMap,
                                                                          memoryService,
                                                                          chosenMember)
        {
            m_EquipmentLoader = equipmentLoader;
            m_Worn            = worn;
            m_Carried         = carried;
            m_EquipService    = equipService;
            m_Optimiser       = optimiser;
            m_PartyStore      = partyStore;
            m_SaveDataService = saveDataService;
            m_Equipment       = null;
            m_Order           = null;
            m_Member          = 0;
            m_Slot            = 0;
            m_Listed          = Array.Empty<bool>();
            m_Trying          = false;
            m_Asking          = false;

            m_MenuUI.OnEntriesFound     += OnEntriesFound;
            m_MenuUI.OnSlotChosen       += OnSlotChosen;
            m_MenuUI.OnPieceChosen      += OnPieceChosen;
            m_MenuUI.OnFocusChanged     += OnFocusChanged;
            m_MenuUI.OnQuestionAnswered += OnQuestionAnswered;
        }

        // Before the UI enters, which loads the sheets the database names with its layout's and makes a row a slot.
        protected override async Task OnEnterAsync(Dictionary<string, object> args)
        {
            m_Equipment = await m_EquipmentLoader.LoadAsync();

            m_MenuUI.SetEquipment(m_Worn, m_Carried, m_Equipment);

            await base.OnEnterAsync(args);
        }

        // After the UI has gone, as its rows show the database's icons.
        protected override Task OnExitAsync()
        {
            m_Equipment.Dispose();
            m_Equipment = null;

            return base.OnExitAsync();
        }

        protected override bool HandleAction(ulong action)
        {
            if (action == CoreActions.Cancel)
            {
                Back();
            }
            else if (action == MenuActions.Delete)
            {
                Empty();
            }
            else if ((action == MenuActions.PreviousMember || action == MenuActions.NextMember) && !m_Asking &&
                     m_MenuUI.FocusedPiece < 0 && m_Order.Count > 1)
            {
                m_Member = action == MenuActions.NextMember ? m_Order.Next(m_Member) : m_Order.Previous(m_Member);

                PlaySound(m_SystemSounds.Cursor);
                ShowMember();
                ListPieces();
            }

            return true;
        }

        void IEquipMenu.RemoveAll()
        {
            if (m_Asking)
            {
                return;
            }

            int wearer = Wearer;

            if (wearer < 0 || !m_EquipService.CanRemoveAll(m_Equipment, wearer))
            {
                PlaySound(m_SystemSounds.Error);
                return;
            }

            PlaySound(m_SystemSounds.Confirm);

            m_Asking = true;
            m_MenuUI.AskToRemoveAll();
        }

        void IEquipMenu.Optimise()
        {
            if (m_Asking)
            {
                return;
            }

            int wearer = Wearer;

            if (wearer < 0 || !m_Optimiser.Optimise(m_Equipment, wearer))
            {
                PlaySound(m_SystemSounds.Error);
                return;
            }

            PlaySound(m_SystemSounds.Confirm);
            ShowMember();
            ListPieces();
        }

        // Before the UI shows: it opens on the member the entry chose, or the first, the list the first slot's.
        private void OnEntriesFound()
        {
            m_Order = new MemberOrder(m_PartyStore, m_MenuUI.IncludesReserve);

            int chosen = m_Order.PlaceOf(m_ChosenMember.Record);

            m_Member = chosen < 0 ? 0 : chosen;
            m_Slot   = 0;

            ShowMember();
            ListPieces();
        }

        // A slot taking the cursor lists what could go in it; a piece taking it is tried on, and anything else ends the
        // trial.
        private void OnFocusChanged()
        {
            if (m_Asking)
            {
                return;
            }

            int slot  = m_MenuUI.FocusedSlot;
            int piece = m_MenuUI.FocusedPiece;

            if (slot >= 0)
            {
                ListFor(slot);
            }

            if (piece >= 0)
            {
                m_Trying = true;
                m_MenuUI.ShowTrial(m_EquipService.Preview(Wearer, m_Slot, m_Carried.GetSlotItem(piece)));
            }
            else if (m_Trying)
            {
                m_Trying = false;
                m_MenuUI.ShowTrial(null);
            }
        }

        // A slot with nothing to list keeps the cursor.
        private void OnSlotChosen(int slot)
        {
            if (m_Asking)
            {
                return;
            }

            ListFor(slot);

            int first = Array.IndexOf(m_Listed, true);

            if (first < 0)
            {
                PlaySound(m_SystemSounds.Error);
                return;
            }

            PlaySound(m_SystemSounds.Confirm);
            m_MenuUI.FocusPiece(first);
        }

        // The slot's own sound plays as the piece goes on, and the cursor goes back to the slot; an empty row is refused.
        private void OnPieceChosen(int piece)
        {
            if (m_Asking)
            {
                return;
            }

            ulong chosen = m_Carried.GetSlotItem(piece);

            if (chosen == 0 || !m_EquipService.Equip(m_Equipment, Wearer, m_Slot, chosen))
            {
                PlaySound(m_SystemSounds.Error);
                return;
            }

            ulong sound = m_Equipment.Slots[m_Slot].Sound;

            PlaySound(sound != 0 ? sound : m_SystemSounds.Confirm);
            ShowMember();
            ListPieces();

            m_MenuUI.FocusSlot(m_Slot);
        }

        private void OnQuestionAnswered(bool yes)
        {
            m_Asking = false;

            if (!yes)
            {
                PlaySound(m_SystemSounds.Cancel);
                return;
            }

            m_EquipService.RemoveAll(m_Equipment, Wearer);

            PlaySound(m_SystemSounds.Confirm);
            ShowMember();
            ListPieces();
        }

        // The question closes; from the list the cursor goes back to its slot; anywhere else the menu closes.
        private void Back()
        {
            PlaySound(m_SystemSounds.Cancel);

            if (m_Asking)
            {
                m_Asking = false;
                m_MenuUI.CloseQuestion();
            }
            else if (m_MenuUI.FocusedPiece >= 0)
            {
                m_MenuUI.FocusSlot(m_Slot);
            }
            else
            {
                m_MenuModule.PopMenu().FireAndForget();
            }
        }

        // Delete on a slot takes off what it holds, where it may be empty and what comes off has room to go back.
        private void Empty()
        {
            int slot = m_MenuUI.FocusedSlot;

            if (m_Asking || slot < 0)
            {
                return;
            }

            int wearer = Wearer;

            if (wearer < 0 || !m_EquipService.Remove(m_Equipment, wearer, slot))
            {
                PlaySound(m_SystemSounds.Error);
                return;
            }

            PlaySound(m_SystemSounds.Cancel);
            ShowMember();
            ListPieces();
        }

        private void ListFor(int slot)
        {
            if (slot == m_Slot)
            {
                return;
            }

            m_Slot = slot;

            ListPieces();
        }

        // The pieces the member could put on in the slot now, by the rules and the game's provider.
        private void ListPieces()
        {
            int slots  = m_Carried.SlotCount;
            int wearer = Wearer;

            if (m_Listed.Length != slots)
            {
                m_Listed = new bool[slots];
            }

            for (int i = 0; i < slots; i++)
            {
                ulong piece = m_Carried.GetSlotItem(i);

                m_Listed[i] = wearer >= 0 && piece != 0 && m_EquipService.CanEquip(m_Equipment, wearer, m_Slot, piece);
            }

            m_MenuUI.ListPieces(m_Listed);
        }

        // The member as they are now, with no trial.
        private void ShowMember()
        {
            m_Trying = false;
            m_MenuUI.ShowMember(m_SaveDataService.PreviewPlaythrough(), Wearer);
        }

        // The roster record of the member shown; -1 with nobody in the party.
        private int Wearer => m_Order.Count > 0 ? m_Order.RecordAt(m_Member) : -1;
    }
}
