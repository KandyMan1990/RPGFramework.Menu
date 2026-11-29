using RPGFramework.Core.Databases;
using RPGFramework.Localisation;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.UI
{
    /// <summary>The item's name, as its definition's key gives it in the player's language; empty for an empty slot.</summary>
    [UxmlElement]
    public sealed partial class ItemName : Label, IItemSlotElement
    {
        /// <summary>The sheet the items' names are in, such as <c>Items</c>, which the menu loads.</summary>
        [UxmlAttribute, LocalisationSheet]
        public string Sheet
        {
            get => m_Text.Sheet;
            set => m_Text.Sheet = value;
        }

        private readonly DynamicLocalisedText m_Text;

        public ItemName()
        {
            m_Text = new DynamicLocalisedText();

            SetBinding("text", m_Text);
        }

        void IItemSlotElement.Show(ItemDefinition item, int count, IItemDatabase items, ILocalisationService localisation)
        {
            m_Text.Hash = item == null ? 0UL : item.NameKey;
        }
    }
}
