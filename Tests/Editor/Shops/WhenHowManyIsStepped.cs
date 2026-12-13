using NUnit.Framework;

namespace RPGFramework.Menu.Tests.Shops
{
    /// <summary>How many of something the party can buy fifteen of, asked from one.</summary>
    internal sealed class WhenHowManyIsStepped
    {
        private ShopQuantity m_Quantity;

        [SetUp]
        public void SetUp()
        {
            m_Quantity = new ShopQuantity(15);
        }

        [Test]
        public void ThenItStartsAtOne()
        {
            Assert.That(m_Quantity.Count, Is.EqualTo(1));
        }

        [Test]
        public void ThenItStopsAtOne()
        {
            Assert.That(m_Quantity.Step(-1), Is.False);
        }

        [Test]
        public void ThenItStopsAtTheMost()
        {
            m_Quantity.Step(14);

            Assert.That(m_Quantity.Step(1), Is.False);
        }

        [Test]
        public void ThenATenPastTheMostIsTheMost()
        {
            m_Quantity.Step(10);
            m_Quantity.Step(10);

            Assert.That(m_Quantity.Count, Is.EqualTo(15));
        }
    }
}
