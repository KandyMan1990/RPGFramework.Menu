using NUnit.Framework;

namespace RPGFramework.Menu.Tests.Shops
{
    /// <summary>A ring the Hero can wear in the second or third of their three slots, the third empty, and the Mage in none.</summary>
    internal sealed class WhenAPieceIsTriedInAShop
    {
        private const ulong RING = 0xA1;

        private const int HERO = 0;
        private const int MAGE = 1;

        private FakeEquipService m_EquipService;
        private PieceFitting     m_Fitting;

        [SetUp]
        public void SetUp()
        {
            FakeWornEquipment worn = new FakeWornEquipment(0xB1, 0xB2, 0);

            m_EquipService = new FakeEquipService(HERO, 1, 2);
            m_Fitting      = new PieceFitting(m_EquipService, worn, worn);
        }

        [Test]
        public void ThenAnEmptySlotIsTriedFirst()
        {
            m_Fitting.Try(HERO, RING);

            Assert.That(m_EquipService.Tried, Is.EqualTo(2));
        }

        [Test]
        public void ThenAMemberWhoCannotWearItHasNoSlotForIt()
        {
            Assert.That(m_Fitting.FindSlot(MAGE, RING), Is.EqualTo(PieceFitting.NO_SLOT));
        }

        [Test]
        public void ThenAMemberWhoCannotWearItShowsNoChange()
        {
            Assert.That(m_Fitting.Try(MAGE, RING), Is.Null);
            Assert.That(m_EquipService.Tried, Is.EqualTo(-1), "the ring tried on no one");
        }
    }
}
