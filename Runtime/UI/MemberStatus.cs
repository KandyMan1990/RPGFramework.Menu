using RPGFramework.Localisation;
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.UI
{
    /// <summary>One of the statuses a <see cref="PartyMemberStatuses" /> shows: its icon, and its name where a sheet is named.</summary>
    internal sealed class MemberStatus : VisualElement
    {
        private const string STATUS_CLASS = "rpg-member-status";
        private const string ICON_CLASS   = "rpg-member-status-icon";
        private const string NAME_CLASS   = "rpg-member-status-name";
        private const string LABEL_CLASS  = "rpg-ui-label";
        private const string TEXT         = "text";

        private readonly Image                m_Icon;
        private readonly Label                m_Name;
        private readonly DynamicLocalisedText m_Text;

        internal MemberStatus()
        {
            m_Icon = new Image();
            m_Name = new Label();
            m_Text = new DynamicLocalisedText();

            AddToClassList(STATUS_CLASS);
            m_Icon.AddToClassList(ICON_CLASS);
            m_Name.AddToClassList(LABEL_CLASS);
            m_Name.AddToClassList(NAME_CLASS);

            Add(m_Icon);
        }

        internal void SetSheet(string sheet)
        {
            m_Text.Sheet = sheet;

            if (string.IsNullOrEmpty(sheet))
            {
                m_Name.ClearBinding(TEXT);
                m_Name.RemoveFromHierarchy();
            }
            else if (m_Name.parent == null)
            {
                m_Name.SetBinding(TEXT, m_Text);
                Add(m_Name);
            }
        }

        internal void Show(Sprite icon, ulong nameKey)
        {
            m_Icon.sprite        = icon;
            m_Icon.style.display = icon == null ? DisplayStyle.None : DisplayStyle.Flex;
            m_Text.Hash          = nameKey;
            style.display        = DisplayStyle.Flex;
        }

        internal void Hide()
        {
            style.display = DisplayStyle.None;
        }
    }
}
