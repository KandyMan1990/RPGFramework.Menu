using RPGFramework.Core.Databases;
using RPGFramework.Core.SaveData;
using RPGFramework.Localisation;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.UI
{
    /// <summary>
    /// The party member a menu shows, such as the Status menu's, holding the <see cref="IPartyMemberElement" />s that
    /// show them: the member the menu opens on, then each one the player moves to.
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
            m_Elements.Show(values, record, characters, localisation);
        }
    }
}
