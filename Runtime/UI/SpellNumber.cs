using RPGFramework.Core.Databases;
using RPGFramework.Localisation;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.UI
{
    /// <summary>
    /// The number the place shows, what is left or what a cast costs, written as the game's language writes numbers;
    /// empty for an empty place.
    /// </summary>
    [UxmlElement]
    public sealed partial class SpellNumber : Label, ISpellSlotElement
    {
        void ISpellSlotElement.Show(SpellDefinition spell, int number, ILocalisationService localisation)
        {
            text = spell == null ? string.Empty : MenuFormat.Number(number, localisation);
        }
    }
}
