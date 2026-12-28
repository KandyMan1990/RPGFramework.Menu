using RPGFramework.Localisation;
using RPGFramework.Menu.Spoils;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.UI
{
    /// <summary>
    /// One kind of goods a battle gave, through the shop slot's own elements for its icon, its name and how many, and
    /// <see cref="SpoilsGoodsText" />: a <see cref="SpoilsPage" /> lists as many at once as it has of these, a press showing
    /// the next. Taken out of the page while there is nothing for it to show, and classed <c>rpg-no-room</c> where the party
    /// could not take them all.
    /// </summary>
    [UxmlElement]
    public sealed partial class SpoilsGoodsRow : VisualElement
    {
        internal const string NO_ROOM_CLASS = "rpg-no-room";

        internal void Show(SpoilsRow row, IShopWareElement[] elements, ILocalisationService localisation)
        {
            for (int i = 0; i < elements.Length; i++)
            {
                elements[i].Show(row.Goods, localisation);
            }

            EnableInClassList(NO_ROOM_CLASS, !row.AllFit);

            style.display = DisplayStyle.Flex;
        }

        internal void Hide()
        {
            style.display = DisplayStyle.None;
        }
    }
}
