using System.Collections.Generic;
using System.Threading.Tasks;
using RPGFramework.Core.Databases;
using RPGFramework.Core.SaveData;
using RPGFramework.Core.UI;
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

        private readonly ICharacterDatabase       m_Characters;
        private readonly IStatusDatabase          m_Statuses;
        private readonly IEquipmentDatabaseLoader m_EquipmentLoader;

        private SavePreview m_Playthrough;
        private int         m_Record;

        // Loaded only where the layout names what a member wears; null otherwise.
        private IEquipmentDatabase m_Equipment;

        public StatusMenuUI(IMenuUIProvider          uiProvider,
                            ILocalisationService     localisationService,
                            IMarkupService           markupService,
                            ICharacterDatabase       characters,
                            IStatusDatabase          statuses,
                            IEquipmentDatabaseLoader equipmentLoader) : base(uiProvider, localisationService, markupService)
        {
            m_Member          = null;
            m_Characters      = characters;
            m_Statuses        = statuses;
            m_EquipmentLoader = equipmentLoader;
            m_Playthrough     = null;
            m_Record          = -1;
            m_Equipment       = null;
        }

        bool IStatusMenuUI.IncludesReserve => m_Member.IncludesReserve;

        // Before the member is shown, the equipment database where the layout names what they wear.
        protected override async Task OnEnterAsync(Dictionary<string, object> args)
        {
            List<PartyMemberEquipment> shown = m_UIInstance.Query<PartyMemberEquipment>().ToList();

            if (shown.Count > 0)
            {
                m_Equipment = await m_EquipmentLoader.LoadAsync();

                for (int i = 0; i < shown.Count; i++)
                {
                    shown[i].Equipment = m_Equipment;
                }
            }

            await base.OnEnterAsync(args);
        }

        protected override async Task OnExitAsync()
        {
            await base.OnExitAsync();

            m_Equipment?.Dispose();
            m_Equipment = null;
        }

        protected override void HookupUI()
        {
            m_Member = m_UIInstance.Q<ChosenMember>(MEMBER);
        }

        protected override void LocaliseUI()
        {
            if (m_Playthrough != null)
            {
                m_Member.Show(m_Playthrough, m_Record, m_Characters, m_Statuses, m_LocalisationService);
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
