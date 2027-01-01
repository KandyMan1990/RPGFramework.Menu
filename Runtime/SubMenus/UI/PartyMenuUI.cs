using RPGFramework.Core.Databases;
using RPGFramework.Core.Memory;
using RPGFramework.Core.SaveData;
using RPGFramework.Core.Store;
using RPGFramework.Core.UI;
using RPGFramework.Localisation;
using RPGFramework.Menu.UI;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.SubMenus.UI
{
    internal sealed class PartyMenuUI : MenuUI<IPartyMenuUI>, IPartyMenuUI
    {
        private const string PLAY_TIME_LABEL = "PlayTimeLabel";
        private const string LOCATION_LABEL  = "LocationLabel";
        private const string MONEY_LABEL     = "MoneyLabel";
        private const string TEXT            = "text";
        private const string MARKED_CLASS    = "rpg-marked";

        [LayoutElement(PLAY_TIME_LABEL)]
        private Label m_PlayTimeLabel;

        [LayoutElement(LOCATION_LABEL, TEXT)]
        private DynamicLocalisedText m_LocationName;

        // Null where the layout places none, as a game without money does.
        private Label m_MoneyLabel;

        private readonly ICharacterDatabase m_Characters;
        private readonly IStatusDatabase    m_Statuses;
        private readonly IPartyStore        m_Party;

        private SavePreview m_SavePreview;

        public PartyMenuUI(IMenuUIProvider      uiProvider,
                           ILocalisationService localisationService,
                           IMarkupService       markupService,
                           ICharacterDatabase   characters,
                           IStatusDatabase      statuses,
                           IPartyStore          party) : base(uiProvider, localisationService, markupService)
        {
            m_Characters  = characters;
            m_Statuses    = statuses;
            m_Party       = party;
            m_SavePreview = null;
            m_MoneyLabel  = null;
        }

        protected override void HookupUI()
        {
            m_PlayTimeLabel = m_UIInstance.Q<Label>(PLAY_TIME_LABEL);
            m_LocationName  = (DynamicLocalisedText)m_UIInstance.Q(LOCATION_LABEL).GetBinding(TEXT);
            m_MoneyLabel    = m_UIInstance.Q<Label>(MONEY_LABEL);
        }

        protected override void LocaliseUI()
        {
            if (m_SavePreview == null)
            {
                return;
            }

            for (int i = 0; i < m_Members.Length; i++)
            {
                m_Members[i].Show(m_SavePreview, m_Party, m_Characters, m_Statuses, m_LocalisationService);
            }

            if (m_MoneyLabel != null)
            {
                m_MoneyLabel.text = MenuFormat.Number(m_SavePreview.ReadNumber(CoreVariables.MONEY), m_LocalisationService);
            }
        }

        void IPartyMenuUI.ShowParty(SavePreview playthrough)
        {
            m_SavePreview = playthrough;

            Localise();
        }

        void IPartyMenuUI.MarkSlot(int slot)
        {
            for (int i = 0; i < m_Members.Length; i++)
            {
                m_Members[i].EnableInClassList(MARKED_CLASS, m_Members[i].ShowsSlot && m_Members[i].Place == slot);
            }
        }

        void IPartyMenuUI.SetLocationName(ulong keyHash)
        {
            m_LocationName.Hash = keyHash;

            Localise();
        }

        void IPartyMenuUI.SetPlayTime(uint seconds, bool colonLit)
        {
            m_PlayTimeLabel.text = ClockText.PlayTime(seconds, colonLit);
        }

        void IPartyMenuUI.SetCountdown(uint seconds, bool colonLit)
        {
            m_PlayTimeLabel.text = ClockText.Countdown(seconds, colonLit);
        }
    }
}
