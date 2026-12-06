using RPGFramework.Core.Databases;
using RPGFramework.Localisation;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.UI
{
    /// <summary>The piece's name, as its definition's key gives it in the player's language; empty for nothing worn.</summary>
    [UxmlElement]
    public sealed partial class EquipmentName : Label, IEquipmentElement
    {
        /// <summary>The sheet the pieces' names are in, such as <c>Equipment</c>, which the menu loads.</summary>
        [UxmlAttribute, LocalisationSheet]
        public string Sheet
        {
            get => m_Text.Sheet;
            set => m_Text.Sheet = value;
        }

        private readonly DynamicLocalisedText m_Text;

        public EquipmentName()
        {
            m_Text = new DynamicLocalisedText();

            SetBinding("text", m_Text);
        }

        void IEquipmentElement.Show(EquipmentDefinition piece, int count, IEquipmentDatabase equipment, ILocalisationService localisation)
        {
            m_Text.Hash = piece == null ? 0UL : piece.NameKey;
        }
    }
}
