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
    /// The Status menu: one party member's values as the playthrough holds them, on the screen the game lays out, opened
    /// on the member the party menu's entry chose and moving to the previous or next member of the party, and of the
    /// reserve after it where the layout includes it.
    /// </summary>
    internal sealed class StatusMenu : Menu<IStatusMenuUI>, IStatusMenu
    {
        protected override bool m_HidePreviousUIOnSuspend => true;

        private readonly IPartyStore      m_PartyStore;
        private readonly ISaveDataService m_SaveDataService;

        private MemberOrder m_Order;
        private SavePreview m_Playthrough;
        private int         m_Place;

        public StatusMenu(IStatusMenuUI      statusMenuUI,
                          IInputRouter       inputRouter,
                          IMenuModule        menuModule,
                          ISfxPlayer         sfxPlayer,
                          ISystemSoundConfig systemSounds,
                          IVariableMap       variableMap,
                          IMemoryService     memoryService,
                          IChosenMemberStore chosenMember,
                          IPartyStore        partyStore,
                          ISaveDataService   saveDataService) : base(statusMenuUI,
                                                                     inputRouter,
                                                                     menuModule,
                                                                     sfxPlayer,
                                                                     systemSounds,
                                                                     variableMap,
                                                                     memoryService,
                                                                     chosenMember)
        {
            m_PartyStore      = partyStore;
            m_SaveDataService = saveDataService;
            m_Order           = null;
            m_Playthrough     = null;
            m_Place           = 0;
        }

        // Nothing changes the party while the menu is open, so the playthrough is read once. It opens on the member the
        // entry chose, or the first.
        protected override Task OnEnterComplete()
        {
            m_Order       = new MemberOrder(m_PartyStore, m_MenuUI.IncludesReserve);
            m_Playthrough = m_SaveDataService.PreviewPlaythrough();

            int chosen = m_Order.PlaceOf(m_ChosenMember.Record);

            m_Place = chosen < 0 ? 0 : chosen;

            ShowMember();

            return base.OnEnterComplete();
        }

        protected override bool HandleAction(ulong action)
        {
            if (action == CoreActions.Cancel)
            {
                PlaySound(m_SystemSounds.Cancel);
                m_MenuModule.PopMenu().FireAndForget();
            }
            else if ((action == MenuActions.PreviousMember || action == MenuActions.NextMember) && m_Order.Count > 1)
            {
                m_Place = action == MenuActions.NextMember ? m_Order.Next(m_Place) : m_Order.Previous(m_Place);

                PlaySound(m_SystemSounds.Cursor);
                ShowMember();
            }

            return true;
        }

        private void ShowMember()
        {
            m_MenuUI.ShowMember(m_Playthrough, m_Order.Count > 0 ? m_Order.RecordAt(m_Place) : -1);
        }
    }
}
