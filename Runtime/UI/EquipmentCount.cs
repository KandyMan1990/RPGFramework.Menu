using RPGFramework.Core.Databases;
using RPGFramework.Localisation;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.UI
{
    /// <summary>
    /// How many of the piece the party carries, written as the game's language writes numbers; empty for what a slot
    /// holds.
    /// </summary>
    [UxmlElement]
    public sealed partial class EquipmentCount : Label, IEquipmentElement
    {
        void IEquipmentElement.Show(EquipmentDefinition piece, int count, IEquipmentDatabase equipment, ILocalisationService localisation)
        {
            text = count == 0 ? string.Empty : MenuFormat.Number(count, localisation);
        }
    }
}
