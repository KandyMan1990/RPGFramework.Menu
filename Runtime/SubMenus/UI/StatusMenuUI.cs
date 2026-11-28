using RPGFramework.Core.Databases;
using RPGFramework.Core.SaveData;
using RPGFramework.Localisation;
using RPGFramework.Menu.UI;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.SubMenus.UI
{
    internal sealed class StatusMenuUI : MenuUI<IStatusMenuUI>, IStatusMenuUI
    {
        private const string MEMBER = "Member";

        [LayoutElement(MEMBER)]
        private ChosenMember m_Member;

        private readonly ICharacterDatabase m_Characters;

        private SavePreview m_Playthrough;
        private int         m_Record;

        public StatusMenuUI(IMenuUIProvider uiProvider, ILocalisationService localisationService, ICharacterDatabase characters)
            : base(uiProvider, localisationService)
        {
            m_Member      = null;
            m_Characters  = characters;
            m_Playthrough = null;
            m_Record      = -1;
        }

        bool IStatusMenuUI.IncludesReserve => m_Member.IncludesReserve;

        protected override void HookupUI()
        {
            m_Member = m_UIInstance.Q<ChosenMember>(MEMBER);
        }

        protected override void LocaliseUI()
        {
            if (m_Playthrough != null)
            {
                m_Member.Show(m_Playthrough, m_Record, m_Characters, m_LocalisationService);
            }
        }

        void IStatusMenuUI.ShowMember(SavePreview playthrough, int record)
        {
            m_Playthrough = playthrough;
            m_Record      = record;

            Localise();
        }
    }
}
