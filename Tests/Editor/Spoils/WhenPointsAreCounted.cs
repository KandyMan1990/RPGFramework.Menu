using NUnit.Framework;
using RPGFramework.Menu.Spoils;

namespace RPGFramework.Menu.Tests.Spoils
{
    /// <summary>A few points and a great many counting together, a tenth of a second each and two seconds at most.</summary>
    internal sealed class WhenPointsAreCounted
    {
        private const int   FEW     = 0;
        private const int   MANY    = 1;
        private const float EACH    = 0.1f;
        private const float LONGEST = 2f;
        private const float A_FRAME = 1f / 60f;
        private const uint  OF_FEW  = 7;
        private const uint  OF_MANY = 4000000000;

        private SpoilsCount m_Count;

        [SetUp]
        public void SetUp()
        {
            m_Count = new SpoilsCount(new[] { OF_FEW, OF_MANY }, EACH, LONGEST);
        }

        [Test]
        public void ThenNoneIsGivenBeforeAnyTimeHasPassed()
        {
            Assert.AreEqual(0, m_Count.Take(FEW));
            Assert.AreEqual(0, m_Count.Take(MANY));
            Assert.IsFalse(m_Count.IsOver);
        }

        [Test]
        public void ThenTheManyAreHalfGivenHalfWay()
        {
            m_Count.Tick(LONGEST / 2f);

            Assert.AreEqual(OF_MANY / 2, m_Count.Take(MANY));
        }

        [Test]
        public void ThenTheFewAreGivenAtTheirOwnPace()
        {
            m_Count.Tick(EACH * 3.5f);

            Assert.AreEqual(3, m_Count.Take(FEW));
        }

        [Test]
        public void ThenTheFewAreAllGivenLongBeforeTheMany()
        {
            m_Count.Tick(EACH * OF_FEW + A_FRAME);

            Assert.AreEqual(OF_FEW, m_Count.Take(FEW));
            Assert.IsFalse(m_Count.IsOver);
        }

        [Test]
        public void ThenWhatIsGivenIsNotGivenAgain()
        {
            m_Count.Tick(LONGEST / 2f);
            m_Count.Take(MANY);

            Assert.AreEqual(0, m_Count.Take(MANY));
        }

        [Test]
        public void ThenAllOfEachIsGivenByTheEnd()
        {
            uint few  = 0;
            uint many = 0;

            while (!m_Count.IsOver)
            {
                m_Count.Tick(A_FRAME);

                few  += m_Count.Take(FEW);
                many += m_Count.Take(MANY);
            }

            Assert.AreEqual(OF_FEW, few);
            Assert.AreEqual(OF_MANY, many);
        }
    }
}
