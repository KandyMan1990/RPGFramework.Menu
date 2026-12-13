using RPGFramework.Localisation;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.UI
{
    /// <summary>
    /// What one costs, or what the shop gives for one, written as the game's language writes numbers; empty for goods the
    /// shop does not take.
    /// </summary>
    [UxmlElement]
    public sealed partial class ShopWarePrice : Label, IShopWareElement
    {
        void IShopWareElement.Show(ShopRow row, ILocalisationService localisation)
        {
            text = row.Price == 0 ? string.Empty : MenuFormat.Number(row.Price, localisation);
        }
    }
}
