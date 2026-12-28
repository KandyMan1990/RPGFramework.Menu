using System.Collections.Generic;
using RPGFramework.Core.Databases;
using RPGFramework.Core.SaveData;
using RPGFramework.Localisation;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.UI
{
    /// <summary>
    /// The <see cref="IPartyMemberElement" />s inside an element that shows one member — a <see cref="PartyMember" />'s
    /// slot, or a <see cref="ChosenMember" />'s — each handed the member's record and definition, and the
    /// <see cref="IPartyMemberChangeElement" />s, each handed a change tried as well. The element itself is given the
    /// <see cref="MemberCondition" />'s style classes.
    /// </summary>
    internal sealed class PartyMemberElements
    {
        private readonly VisualElement m_Holder;

        private IPartyMemberElement[]       m_Elements;
        private IPartyMemberChangeElement[] m_Changes;

        internal PartyMemberElements(VisualElement holder)
        {
            m_Holder   = holder;
            m_Elements = null;
            m_Changes  = null;
        }

        /// <summary>
        /// Shows roster record <paramref name="record" /> of <paramref name="values" />, -1 for none, and as
        /// <paramref name="trial" /> has them: null for no change tried.
        /// </summary>
        internal void Show(SavePreview values, SavePreview trial, int record, ICharacterDatabase characters, IStatusDatabase statuses, ILocalisationService localisation)
        {
            CharacterDefinition character = null;

            if (record >= 0)
            {
                ulong characterName = values.Read<ulong>(PartyPaths.Character(record));

                characters.TryGetDefinition(characterName, out character);
            }

            Show(values, trial, record, character, statuses, localisation);
        }

        /// <summary>
        /// Shows <paramref name="character" /> in roster record <paramref name="record" />, -1 for a character no record
        /// holds.
        /// </summary>
        internal void Show(SavePreview values, SavePreview trial, int record, CharacterDefinition character, IStatusDatabase statuses, ILocalisationService localisation)
        {
            if (m_Elements == null)
            {
                FindElements(statuses);
            }

            MemberCondition.Show(m_Holder, values, record, statuses);

            for (int i = 0; i < m_Elements.Length; i++)
            {
                m_Elements[i].Show(values, record, character, localisation);
            }

            for (int i = 0; i < m_Changes.Length; i++)
            {
                m_Changes[i].Show(values, trial, record, localisation);
            }
        }

        // The layout is fixed once made, so its elements are found once; counting them first would take the same walk.
        private void FindElements(IStatusDatabase statuses)
        {
            List<VisualElement>             descendants = m_Holder.Query<VisualElement>().ToList();
            List<IPartyMemberElement>       elements    = new List<IPartyMemberElement>();
            List<IPartyMemberChangeElement> changes     = new List<IPartyMemberChangeElement>();

            for (int i = 0; i < descendants.Count; i++)
            {
                IPartyMemberElement       element = descendants[i] as IPartyMemberElement;
                IPartyMemberChangeElement change  = descendants[i] as IPartyMemberChangeElement;
                PartyMemberStatuses       shown   = descendants[i] as PartyMemberStatuses;

                if (shown != null)
                {
                    shown.Statuses = statuses;
                }

                if (element != null)
                {
                    elements.Add(element);
                }
                else if (change != null)
                {
                    changes.Add(change);
                }
            }

            m_Elements = elements.ToArray();
            m_Changes  = changes.ToArray();
        }
    }
}
