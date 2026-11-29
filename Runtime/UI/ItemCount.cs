using RPGFramework.Core.Databases;
using RPGFramework.Localisation;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.UI
{
    /// <summary>How many of the item the party has, written as the game's language writes numbers; empty for an empty slot.</summary>
    [UxmlElement]
    public sealed partial class ItemCount : Label, IItemSlotElement
    {
        void IItemSlotElement.Show(ItemDefinition item, int count, IItemDatabase items, ILocalisationService localisation)
        {
            text = count == 0 ? string.Empty : MenuFormat.Number(count, localisation);
        }
    }
}
