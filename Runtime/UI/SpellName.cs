using RPGFramework.Core.Databases;
using RPGFramework.Localisation;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.UI
{
    /// <summary>The spell's name, as its definition's key gives it in the player's language; empty for an empty place.</summary>
    [UxmlElement]
    public sealed partial class SpellName : Label, ISpellSlotElement
    {
        /// <summary>The sheet the spells' names are in, such as <c>Spells</c>, which the menu loads.</summary>
        [UxmlAttribute, LocalisationSheet]
        public string Sheet
        {
            get => m_Text.Sheet;
            set => m_Text.Sheet = value;
        }

        private readonly DynamicLocalisedText m_Text;

        public SpellName()
        {
            m_Text = new DynamicLocalisedText();

            SetBinding("text", m_Text);
        }

        void ISpellSlotElement.Show(SpellDefinition spell, int number, ILocalisationService localisation)
        {
            m_Text.Hash = spell == null ? 0UL : spell.NameKey;
        }
    }
}
