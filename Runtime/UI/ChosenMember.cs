using RPGFramework.Core.Databases;
using RPGFramework.Core.SaveData;
using RPGFramework.Localisation;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.UI
{
    /// <summary>
    /// The party member a menu shows, such as the Status menu's, holding the <see cref="IPartyMemberElement" />s that
    /// show them: the member the menu opens on, then each one the player moves to. In the Equip menu, its
    /// <see cref="PartyMemberNumberChange" />s show a change tried as well.
    /// </summary>
    [UxmlElement]
    public sealed partial class ChosenMember : VisualElement
    {
        /// <summary>
        /// Whether the menu moves on past the party to the characters who have joined outside it, after the party in
        /// roster order; otherwise the party alone.
        /// </summary>
        [UxmlAttribute]
        public bool IncludesReserve { get; set; }

        private readonly PartyMemberElements m_Elements;

        public ChosenMember()
        {
            m_Elements = new PartyMemberElements(this);
        }

        internal void Show(SavePreview values, int record, ICharacterDatabase characters, ILocalisationService localisation)
        {
            m_Elements.Show(values, null, record, characters, localisation);
        }

        /// <summary>Shows the member as they are, and as <paramref name="trial" /> has them: null for no change tried.</summary>
        internal void Show(SavePreview values, SavePreview trial, int record, ICharacterDatabase characters, ILocalisationService localisation)
        {
            m_Elements.Show(values, trial, record, characters, localisation);
        }
    }
}
