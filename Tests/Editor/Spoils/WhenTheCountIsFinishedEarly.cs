using NUnit.Framework;
using RPGFramework.Menu.Spoils;

namespace RPGFramework.Menu.Tests.Spoils
{
    /// <summary>Points a quarter counted as the player presses Confirm.</summary>
    internal sealed class WhenTheCountIsFinishedEarly
    {
        private const uint POINTS = 100;

        private SpoilsCount m_Count;
        private uint        m_Given;

        [SetUp]
        public void SetUp()
        {
            m_Count = new SpoilsCount(new[] { POINTS }, 1f, 2f);

            m_Count.Tick(0.5f);

            m_Given = m_Count.Take(0);

            m_Count.Finish();
        }

        [Test]
        public void ThenItIsOver()
        {
            Assert.IsTrue(m_Count.IsOver);
        }

        [Test]
        public void ThenTheRestIsGivenAtOnce()
        {
            Assert.AreEqual(25, m_Given);
            Assert.AreEqual(75, m_Count.Take(0));
        }

        [TestCase(0f, 2f)]
        [TestCase(1f, 0f)]
        public void ThenACountOfNoSecondsIsOverAsItStarts(float secondsAPoint, float longest)
        {
            SpoilsCount atOnce = new SpoilsCount(new[] { POINTS }, secondsAPoint, longest);

            Assert.IsTrue(atOnce.IsOver);
            Assert.AreEqual(POINTS, atOnce.Take(0));
        }
    }
}
