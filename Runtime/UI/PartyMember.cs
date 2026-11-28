using RPGFramework.Core.Databases;
using RPGFramework.Core.Memory;
using RPGFramework.Core.SaveData;
using RPGFramework.Localisation;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.UI
{
    /// <summary>
    /// One slot of the party, holding the <see cref="IPartyMemberElement" />s that show its member: in a save slot, from
    /// the save; in a menu, from the playthrough. Hidden while the slot is empty, keeping its place in the layout.
    /// </summary>
    [UxmlElement]
    public sealed partial class PartyMember : VisualElement
    {
        /// <summary>The party slot shown, 0 the leader.</summary>
        // Not "slot", which UXML keeps for a template's slots and never passes to the element.
        [UxmlAttribute]
        public int PartySlot { get; set; }

        /// <summary>The roster record of the member it last showed; -1 for an empty slot.</summary>
        internal int Record { get; private set; }

        private readonly PartyMemberElements m_Elements;

        public PartyMember()
        {
            m_Elements = new PartyMemberElements(this);
            Record     = -1;
        }

        internal void Show(SavePreview values, ICharacterDatabase characters, ILocalisationService localisation)
        {
            byte stored = values.Read<byte>(PartyPaths.Slot(PartySlot));
            int  record = stored == CoreVariables.EMPTY_PARTY_SLOT ? -1 : stored;

            Record           = record;
            style.visibility = record < 0 ? Visibility.Hidden : Visibility.Visible;

            m_Elements.Show(values, record, characters, localisation);
        }
    }
}
