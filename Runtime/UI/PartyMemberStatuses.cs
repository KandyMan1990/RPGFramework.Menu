using System.Collections.Generic;
using RPGFramework.Core.Databases;
using RPGFramework.Core.SaveData;
using RPGFramework.Localisation;
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.UI
{
    /// <summary>
    /// The statuses a member has, in the status database's order: each one's icon, and its name beside it in the player's
    /// language once <see cref="Sheet" /> is set. Empty for someone well.
    /// </summary>
    [UxmlElement]
    public sealed partial class PartyMemberStatuses : VisualElement, IPartyMemberElement
    {
        /// <summary>The sheet the statuses' names are in, such as <c>Statuses</c>, which the menu loads; none shows icons alone.</summary>
        [UxmlAttribute, LocalisationSheet]
        public string Sheet
        {
            get => m_Sheet;
            set => SetSheet(value);
        }

        /// <summary>The game's statuses, handed over by the element showing the member.</summary>
        internal IStatusDatabase Statuses { get; set; }

        private const string STATUSES_CLASS = "rpg-member-statuses";

        // One for each status shown at once so far, the rest of them hidden.
        private readonly List<MemberStatus> m_Shown;

        private string m_Sheet;

        public PartyMemberStatuses()
        {
            m_Shown = new List<MemberStatus>();
            m_Sheet = null;

            AddToClassList(STATUSES_CLASS);
        }

        void IPartyMemberElement.Show(SavePreview values, int record, CharacterDefinition character, ILocalisationService localisation)
        {
            int count = 0;

            for (int i = 0; record >= 0 && i < Statuses.Statuses.Count; i++)
            {
                StatusDefinition status = Statuses.Statuses[i];

                if (values.HasStatus(record, status.Status))
                {
                    Show(count, Statuses.GetIcon(status.Status), status.NameKey);
                    count++;
                }
            }

            HideFrom(count);
        }

        /// <summary>Shows a status in place <paramref name="index" />, 0 the first: its icon, null for none, and its name's key.</summary>
        internal void Show(int index, Sprite icon, ulong nameKey)
        {
            if (index == m_Shown.Count)
            {
                Add();
            }

            m_Shown[index].Show(icon, nameKey);
        }

        /// <summary>Hides every status from place <paramref name="index" /> on.</summary>
        internal void HideFrom(int index)
        {
            for (int i = index; i < m_Shown.Count; i++)
            {
                m_Shown[i].Hide();
            }
        }

        // A menu loads the sheets its layout names before it shows anyone, so the first is made here, naming this one.
        private void SetSheet(string sheet)
        {
            m_Sheet = sheet;

            if (m_Shown.Count == 0 && !string.IsNullOrEmpty(sheet))
            {
                Add();
            }

            for (int i = 0; i < m_Shown.Count; i++)
            {
                m_Shown[i].SetSheet(sheet);
            }
        }

        private void Add()
        {
            MemberStatus status = new MemberStatus();

            status.SetSheet(m_Sheet);
            status.Hide();

            m_Shown.Add(status);
            hierarchy.Add(status);
        }
    }
}
