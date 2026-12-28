using RPGFramework.Localisation;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.UI
{
    /// <summary>
    /// How many of the goods the party has, or, in the victory screens, how many were won, written as the game's language
    /// writes numbers; empty for goods bought for a member, as each member's are their own.
    /// </summary>
    [UxmlElement]
    public sealed partial class ShopWareCount : Label, IShopWareElement
    {
        void IShopWareElement.Show(ShopRow row, ILocalisationService localisation)
        {
            text = row.Count < 0 ? string.Empty : MenuFormat.Number(row.Count, localisation);
        }
    }
}
