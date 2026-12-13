using RPGFramework.Localisation;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.UI
{
    /// <summary>The icon of the goods' kind, as their provider gives it.</summary>
    [UxmlElement]
    public sealed partial class ShopWareIcon : Image, IShopWareElement
    {
        void IShopWareElement.Show(ShopRow row, ILocalisationService localisation)
        {
            sprite = row.Provider.GetKindIcon(row.Goods.Kind);
        }
    }
}
