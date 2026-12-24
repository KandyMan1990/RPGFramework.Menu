using RPGFramework.Core.Databases;

namespace RPGFramework.Menu.Tests.Shops
{
    /// <summary>Goods of one kind at the prices given, with no text and no icon.</summary>
    internal sealed class FakeGoods : IGoodsDefinition
    {
        private readonly ulong m_Source;
        private readonly ulong m_Name;
        private readonly uint  m_Price;
        private readonly uint  m_SellPrice;

        internal FakeGoods(ulong source, ulong name, uint price, uint sellPrice)
        {
            m_Source    = source;
            m_Name      = name;
            m_Price     = price;
            m_SellPrice = sellPrice;
        }

        ulong IGoodsDefinition.Source => m_Source;

        ulong IGoodsDefinition.Name => m_Name;

        ulong IGoodsDefinition.NameKey => 0;

        ulong IGoodsDefinition.DescriptionKey => 0;

        ulong IGoodsDefinition.Kind => 0;

        long IGoodsDefinition.FirstArgument => 0;

        long IGoodsDefinition.SecondArgument => 0;

        uint IGoodsDefinition.Price => m_Price;

        uint IGoodsDefinition.SellPrice => m_SellPrice;
    }
}
