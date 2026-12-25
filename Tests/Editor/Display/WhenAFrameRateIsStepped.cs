using NUnit.Framework;
using RPGFramework.Core.Display;

namespace RPGFramework.Menu.Tests.Display
{
    internal sealed class WhenAFrameRateIsStepped
    {
        private ushort[] m_Rates;

        [SetUp]
        public void SetUp()
        {
            m_Rates = new ushort[] { FrameRates.VSYNC, 30, 60, FrameRates.UNLIMITED };
        }

        [Test]
        public void ThenRightIsTheNextHigher()
        {
            Assert.AreEqual(30, DisplayChoices.StepRate(m_Rates, FrameRates.VSYNC, 1));
            Assert.AreEqual(FrameRates.UNLIMITED, DisplayChoices.StepRate(m_Rates, 60, 1));
        }

        [Test]
        public void ThenLeftIsTheNextLower()
        {
            Assert.AreEqual(60, DisplayChoices.StepRate(m_Rates, FrameRates.UNLIMITED, -1));
        }

        [Test]
        public void ThenItStopsAtTheEnds()
        {
            Assert.AreEqual(FrameRates.VSYNC, DisplayChoices.StepRate(m_Rates, FrameRates.VSYNC, -1));
            Assert.AreEqual(FrameRates.UNLIMITED, DisplayChoices.StepRate(m_Rates, FrameRates.UNLIMITED, 1));
        }

        [Test]
        public void ThenOneKeptFromAFasterDisplayStepsToTheNearest()
        {
            Assert.AreEqual(60, DisplayChoices.StepRate(m_Rates, 144, -1));
            Assert.AreEqual(FrameRates.UNLIMITED, DisplayChoices.StepRate(m_Rates, 144, 1));
        }
    }
}
