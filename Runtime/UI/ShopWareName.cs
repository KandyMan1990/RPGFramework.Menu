using RPGFramework.Localisation;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.UI
{
    /// <summary>
    /// The goods' name, as their definition's key gives it in the player's language. It names no sheet, as one row may be
    /// an item and the next a piece of equipment: the menu loads those its goods are in.
    /// </summary>
    [UxmlElement]
    public sealed partial class ShopWareName : Label, IShopWareElement
    {
        void IShopWareElement.Show(ShopRow row, ILocalisationService localisation)
        {
            text = localisation.TryGet(row.Goods.NameKey, out string name) ? name : string.Empty;
        }
    }
}
