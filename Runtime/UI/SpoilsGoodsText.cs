using RPGFramework.Core.Databases;
using RPGFramework.Core.UI;
using RPGFramework.Localisation;
using UnityEngine.UIElements;

namespace RPGFramework.Menu.UI
{
    /// <summary>
    /// What the goods are, as a menu's help line says it, its colours, buttons and numbers among it: in a
    /// <see cref="SpoilsGoodsRow" />.
    /// </summary>
    [UxmlElement]
    public sealed partial class SpoilsGoodsText : VisualElement, IShopWareElement
    {
        private const string LABEL_CLASS = "rpg-ui-label";
        private const string TEXT_CLASS  = "rpg-spoils-goods-text";

        private readonly MarkupLabel m_Text;

        public SpoilsGoodsText()
        {
            m_Text = new MarkupLabel();

            m_Text.AddToClassList(LABEL_CLASS);
            m_Text.AddToClassList(TEXT_CLASS);

            hierarchy.Add(m_Text);
        }

        void IShopWareElement.Show(ShopRow row, ILocalisationService localisation)
        {
            IGoodsDefinition goods       = row.Goods;
            string           description = goods.DescriptionKey == 0 ? string.Empty : localisation.Get(goods.DescriptionKey);

            m_Text.ShowDescription(description, goods.FirstArgument, goods.SecondArgument);
        }
    }
}
