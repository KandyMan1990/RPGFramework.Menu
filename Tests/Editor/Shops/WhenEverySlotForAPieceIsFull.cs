using NUnit.Framework;

namespace RPGFramework.Menu.Tests.Shops
{
    /// <summary>A ring the Hero can wear in the second or third of their three slots, wearing something in each.</summary>
    internal sealed class WhenEverySlotForAPieceIsFull
    {
        private const ulong RING = 0xA1;
        private const int   HERO = 0;

        private FakeEquipService m_EquipService;

        [SetUp]
        public void SetUp()
        {
            FakeWornEquipment worn = new FakeWornEquipment(0xB1, 0xB2, 0xB3);

            m_EquipService = new FakeEquipService(HERO, 1, 2);

            new PieceFitting(m_EquipService, worn, worn).Try(HERO, RING);
        }

        [Test]
        public void ThenTheFirstIsTried()
        {
            Assert.That(m_EquipService.Tried, Is.EqualTo(1));
        }
    }
}
