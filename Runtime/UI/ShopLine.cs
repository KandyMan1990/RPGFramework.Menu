using UnityEngine.UIElements;

namespace RPGFramework.Menu.UI
{
    /// <summary>
    /// One of the shopkeeper's lines in the Shop menu, shown while its moment lasts: a refusal's, and the thanks for a
    /// trade, until the cursor moves. A layout holds those it wants.
    /// </summary>
    [UxmlElement]
    public sealed partial class ShopLine : Label
    {
        /// <summary>When it is said.</summary>
        [UxmlAttribute]
        public ShopMoment Moment { get; set; }

        internal void Show(ShopMoment moment)
        {
            style.display = Moment == moment ? DisplayStyle.Flex : DisplayStyle.None;
        }
    }
}
