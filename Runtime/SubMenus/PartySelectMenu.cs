using System.Threading.Tasks;
using RPGFramework.Audio;
using RPGFramework.Core;
using RPGFramework.Core.Audio;
using RPGFramework.Core.Input;
using RPGFramework.Core.Memory;
using RPGFramework.Core.SaveData;
using RPGFramework.Core.Store;
using RPGFramework.Menu.SharedTypes;

namespace RPGFramework.Menu.SubMenus
{
    /// <summary>
    /// Party select: the party's slots and the reserve as <see cref="PartySelection" /> arranges them, two places chosen in
    /// turn changing places. Cancel puts back a place picked, or else leaves, writing the party, where it may be left.
    /// </summary>
    internal sealed class PartySelectMenu : Menu<IPartySelectMenuUI>, IPartySelectMenu
    {
        protected override bool m_HidePreviousUIOnSuspend => true;

        private readonly IPartyStore       m_PartyStore;
        private readonly IHitPointStore    m_HitPointStore;
        private readonly IPartySelectStore m_PartySelectStore;
        private readonly ISaveDataService  m_SaveDataService;

        private PartySelection m_Selection;
        private SavePreview    m_Playthrough;

        public PartySelectMenu(IPartySelectMenuUI partySelectMenuUI,
                               IInputRouter       inputRouter,
                               IMenuModule        menuModule,
                               ISfxPlayer         sfxPlayer,
                               ISystemSoundConfig systemSounds,
                               IVariableMap       variableMap,
                               IMemoryService     memoryService,
                               IChosenMemberStore chosenMember,
                               IPartyStore        partyStore,
                               IHitPointStore     hitPointStore,
                               IPartySelectStore  partySelectStore,
                               ISaveDataService   saveDataService) : base(partySelectMenuUI,
                                                                          inputRouter,
                                                                          menuModule,
                                                                          sfxPlayer,
                                                                          systemSounds,
                                                                          variableMap,
                                                                          memoryService,
                                                                          chosenMember)
        {
            m_PartyStore       = partyStore;
            m_HitPointStore    = hitPointStore;
            m_PartySelectStore = partySelectStore;
            m_SaveDataService  = saveDataService;
            m_Selection        = null;
            m_Playthrough      = null;

            m_MenuUI.OnPlaceChosen += OnPlaceChosen;
        }

        // Only the menu changes the party while it is open, and only as it leaves, so the members are read once.
        protected override Task OnEnterComplete()
        {
            m_Selection   = new PartySelection(m_PartyStore, m_HitPointStore, m_MenuUI.ReservePlaces);
            m_Playthrough = m_SaveDataService.PreviewPlaythrough();

            ShowPlaces();

            return base.OnEnterComplete();
        }

        protected override bool HandleAction(ulong action)
        {
            if (action != CoreActions.Cancel)
            {
                return true;
            }

            if (m_Selection.PutBack())
            {
                PlaySound(m_SystemSounds.Cancel);
                ShowPlaces();
            }
            else if (m_Selection.CanLeave(m_PartySelectStore.PartyMayBeShort))
            {
                PlaySound(m_SystemSounds.Cancel);
                m_Selection.Write();
                m_MenuModule.PopMenu().FireAndForget();
            }
            else
            {
                PlaySound(m_SystemSounds.Error);
            }

            return true;
        }

        private void OnPlaceChosen(int place)
        {
            if (!m_Selection.Choose(place))
            {
                PlaySound(m_SystemSounds.Error);
                return;
            }

            PlaySound(m_SystemSounds.Confirm);
            ShowPlaces();
        }

        private void ShowPlaces()
        {
            int[] records = new int[m_Selection.PlaceCount];

            for (int place = 0; place < records.Length; place++)
            {
                records[place] = m_Selection.RecordAt(place);
            }

            m_MenuUI.ShowPlaces(m_Playthrough, records, m_Selection.Picked);
        }
    }
}
