using RPGFramework.Core.Databases;
using RPGFramework.Localisation;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.UI
{
    /// <summary>The icon of the item's kind, as its database gives it; none for an empty slot.</summary>
    [UxmlElement]
    public sealed partial class ItemIcon : Image, IItemSlotElement
    {
        void IItemSlotElement.Show(ItemDefinition item, int count, IItemDatabase items, ILocalisationService localisation)
        {
            sprite = item == null ? null : items.GetKindIcon(item.Kind);
        }
    }
}
