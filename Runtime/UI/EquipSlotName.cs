using RPGFramework.Core.Databases;
using RPGFramework.Localisation;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.UI
{
    /// <summary>The slot's name, as its definition's key gives it in the player's language.</summary>
    [UxmlElement]
    public sealed partial class EquipSlotName : Label, IEquipSlotElement
    {
        /// <summary>The sheet the slots' names are in, such as <c>Equipment</c>, which the menu loads.</summary>
        [UxmlAttribute, LocalisationSheet]
        public string Sheet
        {
            get => m_Text.Sheet;
            set => m_Text.Sheet = value;
        }

        private readonly DynamicLocalisedText m_Text;

        public EquipSlotName()
        {
            m_Text = new DynamicLocalisedText();

            SetBinding("text", m_Text);
        }

        void IEquipSlotElement.Show(EquipSlotDefinition slot, ILocalisationService localisation)
        {
            m_Text.Hash = slot.NameKey;
        }
    }
}
