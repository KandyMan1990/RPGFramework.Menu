using NUnit.Framework;
using RPGFramework.Battle.SharedTypes;
using RPGFramework.Core.Store;
using RPGFramework.Hashing;
using RPGFramework.Menu.Spoils;

namespace RPGFramework.Menu.Tests.Spoils
{
    /// <summary>
    /// A hundred and fifty experience for the member in record 2, a level at each hundred teaching something, ten ability
    /// points for the party, and money.
    /// </summary>
    internal sealed class WhenAMemberGrowsAsTheyCount
    {
        private const int   MEMBER         = 2;
        private const int   OF_EXPERIENCE  = 0;
        private const int   OF_ABILITY     = 1;
        private const ulong LEARNT         = 5;
        private const uint  MONEY          = 40;

        private readonly ulong m_Experience = Fnv1a64.Hash(SpoilsPoints.EXPERIENCE);
        private readonly ulong m_Ability    = Fnv1a64.Hash("AbilityPoints");

        private FakeGrowth  m_Growth;
        private IMoneyStore m_Money;
        private SpoilsTally m_Tally;

        private ISpoilsTally Shown => m_Tally;

        [SetUp]
        public void SetUp()
        {
            SpoilsPoints[] points = { new SpoilsPoints(m_Experience, MEMBER, 150), new SpoilsPoints(m_Ability, SpoilsPoints.PARTY, 10) };

            m_Growth = new FakeGrowth(LEARNT);
            m_Money  = new FakeMoney();
            m_Tally  = new SpoilsTally(new BattleSpoils(points, MONEY, new SpoilsGoods[0]), m_Growth, m_Growth, m_Money);
        }

        [Test]
        public void ThenWhatIsShownIsWhatIsStillToCount()
        {
            m_Tally.GivePoints(OF_EXPERIENCE, 60);

            Assert.AreEqual(90, Shown.GetLeft(m_Experience, MEMBER));
            Assert.AreEqual(150, Shown.GetWon(m_Experience, MEMBER));
            Assert.AreEqual(40, Shown.GetToNext(m_Experience, MEMBER));
        }

        [Test]
        public void ThenTheyHaveNotGrownBeforeTheLevel()
        {
            Assert.IsFalse(m_Tally.GivePoints(OF_EXPERIENCE, 99));
            Assert.IsFalse(Shown.HasGrown(MEMBER));
        }

        [Test]
        public void ThenTheyHaveOnceTheyReachIt()
        {
            Assert.IsTrue(m_Tally.GivePoints(OF_EXPERIENCE, 100));
            Assert.IsTrue(Shown.HasGrown(MEMBER));
        }

        [Test]
        public void ThenWhatTheLevelTaughtIsToldOnceAndOfThem()
        {
            m_Tally.GivePoints(OF_EXPERIENCE, 150);

            Assert.IsTrue(m_Tally.TryTakeText(out SpoilsText text));
            Assert.AreEqual(LEARNT, text.Key);
            Assert.AreEqual(MEMBER, text.Record);
            Assert.IsFalse(m_Tally.TryTakeText(out SpoilsText _));
        }

        [Test]
        public void ThenOtherPointsAreTheGamesToGive()
        {
            m_Tally.GivePoints(OF_ABILITY, 10);

            Assert.AreEqual(10, m_Growth.PointsOf(SpoilsPoints.PARTY));
            Assert.AreEqual(0, m_Growth.ExperienceOf(MEMBER));
            Assert.AreEqual(0, Shown.GetLeft(m_Ability, SpoilsPoints.PARTY));
        }

        [Test]
        public void ThenTheMoneyIsThePartys()
        {
            m_Tally.GiveMoney(15);

            Assert.AreEqual(15, m_Money.Money);
            Assert.AreEqual(25, Shown.MoneyLeft);
        }

        [Test]
        public void ThenNobodyElseWonAny()
        {
            Assert.AreEqual(0, Shown.GetWon(m_Experience, 0));
            Assert.AreEqual(0, Shown.GetLeft(m_Experience, 0));
        }
    }
}
