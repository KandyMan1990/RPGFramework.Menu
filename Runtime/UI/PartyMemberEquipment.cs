using RPGFramework.Core.Databases;
using RPGFramework.Core.SaveData;
using RPGFramework.Localisation;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.UI
{
    /// <summary>
    /// The name of what the member wears in one slot, as the equipment database's key gives it in the player's language;
    /// empty for nothing worn. Shown by the menus that load the database, the Status and Equip menus.
    /// </summary>
    [UxmlElement]
    public sealed partial class PartyMemberEquipment : Label, IPartyMemberElement
    {
        /// <summary>The slot shown, by its place in the equipment database: 0 the first.</summary>
        // Not "slot", which UXML keeps for a template's slots and never passes to the element.
        [UxmlAttribute]
        public int EquipSlot { get; set; }

        /// <summary>The sheet the pieces' names are in, such as <c>Equipment</c>, which the menu loads.</summary>
        [UxmlAttribute, LocalisationSheet]
        public string Sheet
        {
            get => m_Text.Sheet;
            set => m_Text.Sheet = value;
        }

        /// <summary>The database the piece is found in, handed over by the menu that loaded it.</summary>
        internal IEquipmentDatabase Equipment { get; set; }

        private readonly DynamicLocalisedText m_Text;

        public PartyMemberEquipment()
        {
            m_Text = new DynamicLocalisedText();

            SetBinding("text", m_Text);
        }

        void IPartyMemberElement.Show(SavePreview values, int record, CharacterDefinition character, ILocalisationService localisation)
        {
            ulong piece = record >= 0 ? values.Read<ulong>(PartyPaths.Equipment(record, EquipSlot)) : 0;

            m_Text.Hash = Equipment.TryGetDefinition(piece, out EquipmentDefinition definition) ? definition.NameKey : 0;
        }
    }
}
