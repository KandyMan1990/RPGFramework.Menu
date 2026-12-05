using System.Collections.Generic;
using RPGFramework.Core.Databases;
using RPGFramework.Core.SaveData;
using RPGFramework.Localisation;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.UI
{
    /// <summary>
    /// The <see cref="IPartyMemberElement" />s inside an element that shows one member — a <see cref="PartyMember" />'s
    /// slot, or a <see cref="ChosenMember" />'s — each handed the member's record and definition.
    /// </summary>
    internal sealed class PartyMemberElements
    {
        private readonly VisualElement m_Holder;

        private IPartyMemberElement[] m_Elements;

        internal PartyMemberElements(VisualElement holder)
        {
            m_Holder   = holder;
            m_Elements = null;
        }

        /// <summary>Shows roster record <paramref name="record" /> of <paramref name="values" />; -1 for none.</summary>
        internal void Show(SavePreview values, int record, ICharacterDatabase characters, ILocalisationService localisation)
        {
            CharacterDefinition character = null;

            if (record >= 0)
            {
                ulong characterName = values.Read<ulong>(PartyPaths.Character(record));

                characters.TryGetDefinition(characterName, out character);
            }

            m_Elements ??= FindElements();

            for (int i = 0; i < m_Elements.Length; i++)
            {
                m_Elements[i].Show(values, record, character, localisation);
            }
        }

        // The layout is fixed once made, so its elements are found once; counting them first would take the same walk.
        private IPartyMemberElement[] FindElements()
        {
            List<VisualElement>       descendants = m_Holder.Query<VisualElement>().ToList();
            List<IPartyMemberElement> elements    = new List<IPartyMemberElement>();

            for (int i = 0; i < descendants.Count; i++)
            {
                IPartyMemberElement element = descendants[i] as IPartyMemberElement;

                if (element != null)
                {
                    elements.Add(element);
                }
            }

            return elements.ToArray();
        }
    }
}
