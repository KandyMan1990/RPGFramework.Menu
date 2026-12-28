using UnityEngine.UIElements;

namespace RPGFramework.Menu.UI
{
    /// <summary>
    /// One page of the victory screens, holding whatever shows what a battle gave: shown alone, in the layout's order, the
    /// next one at a press. Classed <c>rpg-won-none</c> where nothing it shows was won, <c>rpg-no-goods</c> where it lists goods
    /// and there were none, and <c>rpg-page-out</c> until it is shown on a screen the player can see, which a stylesheet moves
    /// or fades it in from by transitions.
    /// </summary>
    [UxmlElement]
    public sealed partial class SpoilsPage : VisualElement
    {
        internal const string NO_GOODS_CLASS = "rpg-no-goods";
        internal const string OUT_CLASS      = "rpg-page-out";

        /// <summary>Whether it is passed over where nothing it shows was won, rather than shown to say so.</summary>
        [UxmlAttribute]
        public bool SkipWhenEmpty { get; set; }

        public SpoilsPage()
        {
            focusable = true;
        }
    }
}
