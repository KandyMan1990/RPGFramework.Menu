using System.Threading.Tasks;
using RPGFramework.Audio;
using RPGFramework.Core;
using RPGFramework.Core.Audio;
using RPGFramework.Core.Input;
using RPGFramework.Core.Memory;
using RPGFramework.Core.PlayerLoop;
using RPGFramework.Core.SaveData;
using RPGFramework.Core.Store;
using RPGFramework.Core.UI;
using RPGFramework.Menu.SharedTypes;
using RPGFramework.Menu.SharedTypes.Constants;

namespace RPGFramework.Menu.SubMenus
{
    /// <summary>
    /// The party menu, its entries its layout's, Save offered only while saving is allowed, party select only while the
    /// party may be changed and two have joined to choose from, Order only with two in the party, the party as the playthrough
    /// holds it, and its clock live while it shows: the play time, or the countdown in its place while it is on screen.
    /// </summary>
    internal sealed partial class PartyMenu : Menu<IPartyMenuUI>, IPartyMenu, IUpdatable
    {
        protected override bool m_HidePreviousUIOnSuspend => true;

        private readonly ISaveEnabledStore  m_SaveEnabledStore;
        private readonly IPartySelectStore  m_PartySelectStore;
        private readonly IPartyStore        m_PartyStore;
        private readonly IHitPointStore     m_HitPointStore;
        private readonly ILocationNameStore m_LocationNameStore;
        private readonly IPlayTimeStore     m_PlayTimeStore;
        private readonly ICountdownStore    m_CountdownStore;
        private readonly ISaveDataService   m_SaveDataService;
        private readonly ClockBlink         m_Blink;

        // The party's slots as Order rearranges them; null until it is first chosen.
        private PartySelection m_Order;

        public PartyMenu(IPartyMenuUI       partyMenuUI,
                         IInputRouter       inputRouter,
                         IMenuModule        menuModule,
                         ISfxPlayer         sfxPlayer,
                         ISystemSoundConfig systemSounds,
                         IVariableMap       variableMap,
                         IMemoryService     memoryService,
                         IChosenMemberStore chosenMember,
                         ISaveEnabledStore  saveEnabledStore,
                         IPartySelectStore  partySelectStore,
                         IPartyStore        partyStore,
                         IHitPointStore     hitPointStore,
                         ILocationNameStore locationNameStore,
                         IPlayTimeStore     playTimeStore,
                         ICountdownStore    countdownStore,
                         ISaveDataService   saveDataService) : base(partyMenuUI,
                                                                   inputRouter,
                                                                   menuModule,
                                                                   sfxPlayer,
                                                                   systemSounds,
                                                                   variableMap,
                                                                   memoryService,
                                                                   chosenMember)
        {
            m_SaveEnabledStore  = saveEnabledStore;
            m_PartySelectStore  = partySelectStore;
            m_PartyStore        = partyStore;
            m_HitPointStore     = hitPointStore;
            m_LocationNameStore = locationNameStore;
            m_PlayTimeStore     = playTimeStore;
            m_CountdownStore    = countdownStore;
            m_SaveDataService   = saveDataService;
            m_Blink             = new ClockBlink();
            m_Order             = null;
        }

        protected override bool CanOpen(ulong menuId)
        {
            if (menuId == MenuIds.Save)
            {
                return m_SaveEnabledStore.IsSaveEnabled;
            }

            return menuId != MenuIds.PartySelect || PartySelection.IsOffered(m_PartyStore, m_PartySelectStore);
        }

        // Order is the only command, and needs two to change places.
        protected override bool CanCarryOut(ulong command)
        {
            int members = 0;

            for (int slot = 0; slot < m_PartyStore.PartySize; slot++)
            {
                if (m_PartyStore.GetRecordInSlot(slot) >= 0)
                {
                    members++;
                }
            }

            return members > 1;
        }

        void IPartyMenu.Order()
        {
            PlaySound(m_SystemSounds.Confirm);

            m_Order = new PartySelection(m_PartyStore, m_HitPointStore, 0, 0);

            ChooseFromParty();
        }

        // Nothing is refused, as a locked member may change places within the party.
        protected override void OnMembersChosen(int[] records)
        {
            bool isSecond = m_Order.Picked >= 0;

            PlaySound(m_SystemSounds.Confirm);

            m_Order.Choose(SlotOf(records[0]));

            if (isSecond)
            {
                m_Order.Write();
                m_MenuUI.ShowParty(m_SaveDataService.PreviewPlaythrough());
            }

            m_MenuUI.MarkSlot(m_Order.Picked);
        }

        private protected override bool PutBackMember()
        {
            if (m_Order == null || !m_Order.PutBack())
            {
                return false;
            }

            m_MenuUI.MarkSlot(-1);

            return true;
        }

        private int SlotOf(int record)
        {
            int slot = 0;

            while (m_Order.RecordAt(slot) != record)
            {
                slot++;
            }

            return slot;
        }

        protected override Task OnEnterComplete()
        {
            m_MenuUI.SetLocationName(m_LocationNameStore.LocationName);
            m_MenuUI.ShowParty(m_SaveDataService.PreviewPlaythrough());

            ShowClock(0f);
            UpdateManager.RegisterUpdatable(this);

            return base.OnEnterComplete();
        }

        protected override Task OnSuspendAsync(bool hideUI)
        {
            UpdateManager.UnregisterUpdatable(this);

            return base.OnSuspendAsync(hideUI);
        }

        // A menu opened over this one may have changed the party or a member's values.
        protected override Task OnResumeAsync()
        {
            m_MenuUI.ShowParty(m_SaveDataService.PreviewPlaythrough());
            ShowClock(0f);
            UpdateManager.RegisterUpdatable(this);

            return base.OnResumeAsync();
        }

        protected override Task OnExitAsync()
        {
            UpdateManager.UnregisterUpdatable(this);

            return base.OnExitAsync();
        }

        void IUpdatable.Update()
        {
            ShowClock(FrameTime.Unscaled);
        }

        // A countdown at zero has stopped, so its colon stays lit.
        private void ShowClock(float deltaTime)
        {
            if (m_CountdownStore.IsShown)
            {
                uint left = m_CountdownStore.Seconds;

                m_MenuUI.SetCountdown(left, left == 0 || m_Blink.Tick(left, deltaTime));
                return;
            }

            uint played = m_PlayTimeStore.PlayTime;

            m_MenuUI.SetPlayTime(played, m_Blink.Tick(played, deltaTime));
        }

        protected override bool HandleAction(ulong action)
        {
            if (action == CoreActions.Cancel)
            {
                PlaySound(m_SystemSounds.Cancel);
                m_MenuModule.PopMenu().FireAndForget();
            }

            return true;
        }
    }
}
